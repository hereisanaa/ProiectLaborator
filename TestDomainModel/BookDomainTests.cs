using DomainModel;
using Microsoft.Practices.EnterpriseLibrary.Validation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics.CodeAnalysis;

namespace TestDomainModel
{
    [TestClass]
    [ExcludeFromCodeCoverage]
    public class BookDomainTests
    {
        [TestMethod]
        public void TestDomainIdBelowOne()
        {
            BookDomain bookDomain = new BookDomain() { DomainId = 0};

            ValidationResults validationResult = Validation.Validate(bookDomain);
            Assert.IsFalse(validationResult.IsValid);
        }

        [TestMethod]
        public void TestDomainIdAboveOne()
        {
            BookDomain bookDomain = new BookDomain() { DomainId = 2 };

            ValidationResults validationResult = Validation.Validate(bookDomain);
            Assert.IsFalse(validationResult.IsValid);
        }

        [TestMethod]
        public void TestBookIdBelowOne()
        {
            BookDomain bookDomain = new BookDomain() { BookId = 0 };

            ValidationResults validationResult = Validation.Validate(bookDomain);
            Assert.IsFalse(validationResult.IsValid);
        }

        [TestMethod]
        public void TestBookIdAboveOne()
        {
            BookDomain bookDomain = new BookDomain() { BookId = 2 };

            ValidationResults validationResult = Validation.Validate(bookDomain);
            Assert.IsFalse(validationResult.IsValid);
        }
    }
}
