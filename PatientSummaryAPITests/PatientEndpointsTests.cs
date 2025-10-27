using Microsoft.VisualStudio.TestTools.UnitTesting;
using PatientSummaryApi.Data;
using PatientSummaryApi.Endpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Diagnostics;
using PatientSummaryApi.Models;

namespace PatientSummaryApi.Tests
{
    [TestClass]
    public class PatientEndpointsTests
    {
        private PatientData GetSampleData()
        {
            return new PatientData
            {
                Patients =
                [
                    new() { Id = 1, NHSNumber = "12345Test", Name = "David Jones", DateOfBirth = new DateTime(1980-01-01), GPPractice = "North" },
                    new() { Id = 2 ,NHSNumber = "12345Test1", Name = "Alice Cooper", DateOfBirth = new DateTime(1960-02-02), GPPractice = "South" },
                    new() { Id = 3, NHSNumber = "1212345Test2", Name = "James Brown", DateOfBirth = new DateTime(1990-03-03), GPPractice = "North" },
                    new() { Id = 4, NHSNumber = "1212345Test3", Name = "Batman & Robin", DateOfBirth = new DateTime(2000-12-31), GPPractice = "London" }
                ]
            };
        }

        private async Task<IResult> InvokeLoadAllPatientsAsync(PatientData data, string? gp, string? search, int? delay)
        {
            var method = typeof(PatientEndpoints).GetMethod("LoadAllPatientsAsync", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            return await (Task<IResult>)method.Invoke(null, [data, gp, search, delay]);
        }

        private async Task<IResult> InvokeLoadPatientByIdAsync(PatientData data, int id, int? delay)
        {
            var method = typeof(PatientEndpoints).GetMethod("LoadPatientByIdAsync", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            return await (Task<IResult>)method.Invoke(null, new object[] { data, id, delay });
        }

        [TestMethod]
        public async Task LoadAllPatientsAsync_ReturnsAll_WhenNoFilters()
        {
            var result = await InvokeLoadAllPatientsAsync(GetSampleData(), null, null, null);
            var ok = result as Ok<List<PatientModel>>;
            Assert.IsNotNull(ok);
            Assert.AreEqual(4, ok.Value?.Count);
        }

        [TestMethod]
        public async Task LoadAllPatientsAsync_FiltersByGPPractice()
        {
            var result = await InvokeLoadAllPatientsAsync(GetSampleData(), "North", null, null);
            var ok = result as Ok<List<PatientModel>>;
            Assert.IsNotNull(ok);
            Assert.AreEqual(2, ok.Value?.Count);
            Assert.IsTrue(ok.Value?.All(p => p.GPPractice == "North"));
        }

        [TestMethod]
        public async Task LoadAllPatientsAsync_FiltersBySearch()
        {
            var result = await InvokeLoadAllPatientsAsync(GetSampleData(), null, "David", null);
            var ok = result as Ok<List<PatientModel>>;
            Assert.IsNotNull(ok);
            Assert.AreEqual(1, ok.Value?.Count);
            Assert.AreEqual("David Jones", ok.Value?[0].Name);
        }

        [TestMethod]
        public async Task LoadAllPatientsAsync_ReturnsNotFound_WhenNoMatch()
        {
            var result = await InvokeLoadAllPatientsAsync(GetSampleData(), "Unknown GP", null, null);
            Assert.IsInstanceOfType(result, typeof(NotFound<string>));
        }

        [TestMethod]
        public async Task LoadAllPatientsAsync_ReturnsNotFound_WhenPatientsListIsNull()
        {
            var data = new PatientData { Patients = null };
            var result = await InvokeLoadAllPatientsAsync(data, null, null, null);
            Assert.IsInstanceOfType(result, typeof(NotFound<string>));
        }

        [TestMethod]
        public async Task LoadAllPatientsAsync_RespectsMaxDelay()
        {
            var stopwatch = Stopwatch.StartNew();
            var result = await InvokeLoadAllPatientsAsync(GetSampleData(), null, null, 500000);
            stopwatch.Stop();

            Assert.IsInstanceOfType(result, typeof(Ok<List<PatientModel>>));
            Assert.IsTrue(stopwatch.ElapsedMilliseconds >= 300000);
        }

        [TestMethod]
        public async Task LoadPatientByIdAsync_ReturnsPatient_WhenFound()
        {
            var result = await InvokeLoadPatientByIdAsync(GetSampleData(), 3, null);
            var ok = result as Ok<PatientModel>;
            Assert.IsNotNull(ok);
            Assert.AreEqual("James Brown", ok.Value?.Name);
        }

        [TestMethod]
        public async Task LoadPatientByIdAsync_ReturnsNotFound_WhenMissing()
        {
            var result = await InvokeLoadPatientByIdAsync(GetSampleData(), 99, null);
            Assert.IsInstanceOfType(result, typeof(NotFound<string>));
        }

        [TestMethod]
        public async Task LoadPatientByIdAsync_RespectsMaxDelay()
        {
            var stopwatch = Stopwatch.StartNew();
            var result = await InvokeLoadPatientByIdAsync(GetSampleData(), 1, 500000);
            stopwatch.Stop();

            Assert.IsInstanceOfType(result, typeof(Ok<PatientModel>));
            Assert.IsTrue(stopwatch.ElapsedMilliseconds >= 300000);
        }
    }
}

