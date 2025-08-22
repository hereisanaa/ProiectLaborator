using DomainModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestDomainModel
{
    [TestClass]
    [ExcludeFromCodeCoverage]
    public class BookTests
    {
        private Book book;
        private List<BookDomain> bookDomains;

        [TestInitialize]
        public void SetUp()
        {
            bookDomains = new List<BookDomain>();

            book = new Book() { Title = "Random title", BookDomains = bookDomains };
        }

        [TestMethod]
        public void TestNullBooTitle()
        {
            book.Title = null;

            var context = new ValidationContext(book, serviceProvider: null, items: null);
            var results = new List<ValidationResult>();

            Assert.IsFalse(Validator.TryValidateObject(book, context, results));
        }

        [TestMethod]
        public void TestBookTitleTooShort()
        {
            book.Title = "aa";

            var context = new ValidationContext(book, serviceProvider: null, items: null);
            var results = new List<ValidationResult>();

            Assert.IsFalse(Validator.TryValidateObject(book, context, results, validateAllProperties: true));
        }

        [TestMethod]
        public void TestBookTitleTooLong()
        {
            book.Title = new string('a', 101);
            var context = new ValidationContext(book, serviceProvider: null, items: null);
            var results = new List<ValidationResult>();

            Assert.IsFalse(Validator.TryValidateObject(book, context, results, validateAllProperties: true));
        }

        [TestMethod]
        public void TestCorrectBookTitle()
        {
            var context = new ValidationContext(book, serviceProvider: null, items: null);
            var results = new List<ValidationResult>();

            Assert.IsTrue(Validator.TryValidateObject(book, context, results, validateAllProperties: true));
        }

        [TestMethod]
        public void TestBookWithoutDomain()
        {
            book.BookDomains = null;

            var context = new ValidationContext(book, serviceProvider: null, items: null);
            var results = new List<ValidationResult>();

            Assert.IsFalse(Validator.TryValidateObject(book, context, results, validateAllProperties: true));
        }

    }
}
