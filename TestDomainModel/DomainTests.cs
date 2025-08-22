using DomainModel;
using Microsoft.Practices.EnterpriseLibrary.Validation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using ValidationResult = System.ComponentModel.DataAnnotations.ValidationResult;

namespace TestDomainModel
{
    [TestClass]
    [ExcludeFromCodeCoverage]
    public class DomainTests
    {
        [TestMethod]
        public void TestNullDomainName()
        {
            Domain domain = new Domain();
            domain.Name = null;

            ValidationResults validationResult = Validation.Validate(domain);
            Assert.IsFalse(validationResult.IsValid);
        }

        [TestMethod]
        public void TestDomainNameTooShort()
        {
            Domain domain = new Domain() {Name = "aa" };

            ValidationResults validationResult = Validation.Validate(domain);
            Assert.IsFalse(validationResult.IsValid);

            //var context = new ValidationContext(domain, serviceProvider: null, items: null);
            //var results = new List<ValidationResult>();

            //Assert.IsFalse(Validator.TryValidateObject(domain, context, results));
        }

        [TestMethod]
        public void TestDomainNameTooLong()
        {
            Domain domain = new Domain() {Name = new string('a', 51)};

            ValidationResults validationResult = Validation.Validate(domain);
            Assert.IsFalse(validationResult.IsValid);
        }

        [TestMethod]
        public void TestCorrectDomainName()
        {
            Domain domain = new Domain() {Name = "Random domain" };

            ValidationResults validationResult = Validation.Validate(domain);
            Assert.IsTrue(validationResult.IsValid);
        }

    }
}
