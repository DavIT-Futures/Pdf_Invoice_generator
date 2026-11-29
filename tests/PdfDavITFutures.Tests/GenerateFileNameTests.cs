using System;
using PdfDavITFutures.Service;
using Xunit;

namespace PdfDavITFutures.Tests
{
    public class GenerateFileNameTests
    {
        [Theory]
        [InlineData(2023, 1, 1, Company.Tyrecheck, "2023-01E - Tyrecheck.pdf")]
        [InlineData(2023, 12, 31, Company.Tirecheck, "2023-12E - Tirecheck.pdf")]
        [InlineData(2020, 2, 5, Company.ITKontrakt, "2020-02 - ITKontrakt.pdf")]
        [InlineData(2021, 3, 7, Company.Intive, "2021-03-07 - sale [sprzedaz] - Intive.pdf")]
        [InlineData(2022, 5, 10, Company.Cododile, "2022-05-10 - sale [sprzedaz] - Cododile.pdf")]
        [InlineData(2022, 6, 15, Company.PaulRyan, "2022-06-15 - sale [sprzedaz] - Paul Ryan.pdf")]
        [InlineData(2023, 8, 20, Company.SII, "2023-08-20 - sale [sprzedaz] - SII.pdf")]
        [InlineData(2023, 9, 25, Company.Coltech, "2023-09-25 - sale [sprzedaz] - Coltech.pdf")]
        [InlineData(2024, 10, 30, Company.IgGroup, "2024-10-30 - sale [sprzedaz] - IgKnowhow.pdf")]
        [InlineData(2024, 11, 1, Company.IgGroupBenefit, "2024-11-01 - sale [sprzedaz] - IgKnowhow 2.pdf")]
        [InlineData(2021, 4, 12, Company.CreditSuisse, "2021-04-12 - sale [sprzedaz] - Credit Suisse.pdf")]
        [InlineData(2020, 8, 18, Company.Qiagen, "2020-08-18 - sale [sprzedaz] - Qiagen.pdf")]
        [InlineData(2015, 6, 30, Company.Vitalograph, "2015-06E - Vitalograph.pdf")]
        [InlineData(2014, 3, 31, Company.AmcsGroup, "2014-03E - AMCS Group.pdf")]
        [InlineData(2012, 11, 28, Company.ExorigoProService, "2012-11-28 - sale [sprzedaz] - Exorigo ProService.pdf")]
        [InlineData(2019, 7, 15, Company.Focis, "2019-07-15 - sale [sprzedaz] - Focis.pdf")]
        public void GenerateFileName_ReturnsExpected(int year, int month, int day, Company company, string expected)
        {
            var date = new DateTime(year, month, day);
            var res = PdfHelpers.GenerateFileName(date, company);
            Assert.Equal(expected, res);
        }

        [Fact]
        public void GenerateFileName_UnknownCompanyEnumValue_ReturnsDefaultFallbackFilename()
        {
            var date = new DateTime(2026, 4, 7);
            var res = PdfHelpers.GenerateFileName(date, (Company)999);
            Assert.Equal("2026-04-07 - invoice.pdf", res);
        }
    }
}
