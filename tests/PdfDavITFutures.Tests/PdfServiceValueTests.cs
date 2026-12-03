using System;
using PdfDavITFutures.Service;
using Xunit;

namespace PdfDavITFutures.Tests
{
    public class PdfServiceValueTests
    {
        [Fact]
        public void Tirecheck_ComputesValue_AsPerDayTimesDays()
        {
            var doi = new DateTime(2023,1,1);
            var deadline = doi.AddDays(30);
            var svc = new PdfService(doi, deadline, "100", "3", "0", Company.Tirecheck, Currency.EUR, PaymentType.Daily, "", "Service");
            Assert.Equal(100m, svc.PerDay);
            Assert.Equal(3, svc.NumberOfDays);
            Assert.Equal(300m, svc.Value);
        }

        [Fact]
        public void ITKontrakt_ComputesValue_AsPerHourTimesHours()
        {
            var doi = new DateTime(2023,1,1);
            var deadline = doi.AddDays(30);
            var svc = new PdfService(doi, deadline, "50", "0", "4", Company.ITKontrakt, Currency.PLN, PaymentType.Hourly, "", "Service");
            Assert.Equal(50m, svc.PerHour);
            Assert.Equal(4, svc.NumberOfHours);
            Assert.Equal(200m, svc.Value);
        }
        [Fact]
        public void Vitalograph_ComputesValue_AsPerDayTimesDays()
        {
            var doi = new DateTime(2015,6,1);
            var deadline = doi.AddDays(30);
            var svc = new PdfService(doi, deadline, "350", "20", "0", Company.Vitalograph, Currency.EUR, PaymentType.Daily, "", "Service");
            Assert.Equal(350m, svc.PerDay);
            Assert.Equal(20, svc.NumberOfDays);
            Assert.Equal(7000m, svc.Value);
        }

        [Fact]
        public void CreditSuisse_ComputesValue_AsPerHourTimesHours()
        {
            var doi = new DateTime(2021,4,1);
            var deadline = doi.AddDays(30);
            var svc = new PdfService(doi, deadline, "160", "0", "168", Company.CreditSuisse, Currency.PLN, PaymentType.Hourly, "", "Service");
            Assert.Equal(160m, svc.PerHour);
            Assert.Equal(168, svc.NumberOfHours);
            Assert.Equal(26880m, svc.Value);
        }

        [Fact]
        public void Tyrecheck_SetsFlatValueDirectly_WithoutMultiplyingDaysOrHours()
        {
            var doi = new DateTime(2023, 5, 1);
            var deadline = doi.AddDays(30);
            var svc = new PdfService(doi, deadline, "4250.50", "20", "160", Company.Tyrecheck, Currency.EUR, PaymentType.Single, "INV-7", "Consulting");
            Assert.Equal(4250.50m, svc.Value);
            Assert.Equal(0m, svc.PerDay);
            Assert.Equal(0m, svc.PerHour);
            Assert.Equal(0, svc.NumberOfDays);
            Assert.Equal(0, svc.NumberOfHours);
            Assert.Equal("INV-7", svc.TxtInvoiceNo);
            Assert.Equal("Consulting", svc.ServiceName);
        }

        [Fact]
        public void NullCompany_DefaultsToTyrecheck_AndRespectsDailyPaymentType()
        {
            var doi = new DateTime(2024, 3, 15);
            var deadline = doi.AddDays(14);
            var svc = new PdfService(doi, deadline, "400", "5", "40", null, Currency.EUR, PaymentType.Daily, "INV-9", "Architecture");
            Assert.Equal(Company.Tyrecheck, svc.Company);
            Assert.Equal(400m, svc.PerDay);
            Assert.Equal(5, svc.NumberOfDays);
            Assert.Equal(2000m, svc.Value);
            Assert.Equal(0m, svc.PerHour);
            Assert.Equal(0, svc.NumberOfHours);
        }

        [Fact]
        public void Coltech_OverridesHourlyPaymentType_AndComputesDailyValue()
        {
            var doi = new DateTime(2024, 6, 1);
            var deadline = doi.AddDays(30);
            var svc = new PdfService(doi, deadline, "500", "18", "144", Company.Coltech, Currency.GBP, PaymentType.Hourly, "INV-10", "DevOps");
            Assert.Equal(Company.Coltech, svc.Company);
            Assert.Equal(Currency.GBP, svc.Currency);
            Assert.Equal(500m, svc.PerDay);
            Assert.Equal(18, svc.NumberOfDays);
            Assert.Equal(9000m, svc.Value);
            Assert.Equal(0m, svc.PerHour);
            Assert.Equal(0, svc.NumberOfHours);
        }
    }
}
