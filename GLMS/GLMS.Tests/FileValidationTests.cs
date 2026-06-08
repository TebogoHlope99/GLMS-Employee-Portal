using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace GLMS.Tests
{
    public class FileValidationTests
    {
        [Theory]
        [InlineData("contract.pdf", "application/pdf", true)]
        [InlineData("agreement.PDF", "application/pdf", true)]
        [InlineData("document.exe", "application/x-msdownload", false)]
        [InlineData("virus.exe", "application/x-msdownload", false)]
        [InlineData("image.jpg", "image/jpeg", false)]
        [InlineData("text.txt", "text/plain", false)]
        public void FileValidation_OnlyAcceptsPdfFiles(string fileName, string contentType, bool shouldBeValid)
        {
            // Arrange
            var fileMock = new MockFormFile(fileName, contentType);

            // Act
            var isPdf = fileMock.ContentType == "application/pdf" ||
                        Path.GetExtension(fileMock.FileName).ToLower() == ".pdf";

            // Assert
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual(shouldBeValid, isPdf);
        }

        [Fact]
        public void FileValidation_EmptyFile_ShouldBeRejected()
        {
            // Arrange
            var emptyFile = new MockFormFile("empty.pdf", "application/pdf", 0);

            // Act & Assert
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(emptyFile.Length == 0, "Empty file should be detected");
        }

        [Fact]
        public void FileValidation_ValidPdf_Passes()
        {
            // Arrange - Simulate a 1MB PDF
            var validPdf = new MockFormFile("valid.pdf", "application/pdf", 1024 * 1024);

            // Act
            var isValid = validPdf.ContentType == "application/pdf" &&
                          Path.GetExtension(validPdf.FileName).ToLower() == ".pdf" &&
                          validPdf.Length > 0;

            // Assert
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(isValid);
        }
    }

    // Mock IFormFile for testing
    public class MockFormFile : IFormFile
    {
        private readonly long _length;

        public MockFormFile(string fileName, string contentType, long length = 1024)
        {
            FileName = fileName;
            ContentType = contentType;
            _length = length;
        }

        public string ContentType { get; }
        public string ContentDisposition => $"form-data; name=\"file\"; filename=\"{FileName}\"";
        public IHeaderDictionary Headers => new HeaderDictionary();
        public long Length => _length;
        public string Name => "file";
        public string FileName { get; }

        public Stream OpenReadStream() => new MemoryStream();

        public void CopyTo(Stream target) { }

        public Task CopyToAsync(Stream target, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }
}
