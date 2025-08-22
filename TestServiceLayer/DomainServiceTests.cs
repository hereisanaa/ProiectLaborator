using DataMapper;
using DataMapper.SqlServerDAO;
using DomainModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using ServiceLayer.ServiceImplementation;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace TestServiceLayer
{
    [TestClass]
    [ExcludeFromCodeCoverage]
    public class DomainServiceTests
    {
        private IDAOFactory daoFactoryMock;
        private IDomainDataServices domainDataServicesMock;
        private DomainServiceImplementation domainService;
        private Domain domain;
        private IEnumerable<Domain> domains;
        private Domain CreateMockEntity()
        {
            return MockRepository.GenerateMock<Domain>();
        }

        [TestInitialize]
        public void SetUp()
        {
            daoFactoryMock = MockRepository.GenerateMock<IDAOFactory>();
            domainDataServicesMock = MockRepository.GenerateMock<IDomainDataServices>();

            daoFactoryMock.Stub(df => df.DomainDataServices).Return(domainDataServicesMock);
            DAOFactoryMethod.CurrentDAOFactory = daoFactoryMock;

            domainService = new DomainServiceImplementation();
            domain = CreateMockEntity();
            domains = new[] { CreateMockEntity(), CreateMockEntity(), domain };

        }

        //[TestMethod]
        //public void TestNotNullDomainAdd()
        //{
        //    mockContext = MockRepository.GenerateMock<LibraryContext>();
        //    mockSet = MockRepository.GenerateMock<DbSet<Domain>>();
        //    mockDataServices = new DataServices<Domain>(mockContext);

        //    mockContext.Stub(c => c.Set<Domain>()).Return(mockSet);

        //    mockContext.Stub(c => c.SaveChanges()).Return(0);

        //    var result = mockDataServices.Add(CreateMockEntity());

        //    mockSet.AssertWasCalled(s => s.Add(Arg<Domain>.Is.Anything));
        //    mockContext.AssertWasCalled(c => c.SaveChanges());
        //    Assert.IsTrue(result);
        //}

        //[TestMethod]
        //public void TestNullDomainAdd()
        //{
        //    mockContext.Stub(c => c.SaveChanges()).Return(0);

        //    var result = mockDataServices.Add(null);

        //    Assert.IsFalse(result);
        //}

        //[TestMethod]
        //public void TestGetExistingEntity()
        //{

        //    var entity = new Domain();
        //    mockSet.Stub(s => s.Find(Arg<int>.Is.Anything)).Return(entity);

        //    var result = mockDataServices.Get(1);

        //    Assert.IsNotNull(result);
        //    Assert.AreSame(entity, result);
        //}

        //[TestMethod]
        //public void TestGetNotExistingEntity()
        //{
        //    mockSet.Stub(s => s.Find(Arg<int>.Is.Anything)).Return(null);

        //    var result = mockDataServices.Get(1);

        //    Assert.IsNull(result);
        //}

        [TestMethod]
        public void TestNotNullAddDomain()
        {
            domainDataServicesMock.Expect(dd => dd.Add(Arg<Domain>.Is.Anything)).Return(true);
            var result = domainService.AddDomain(domain);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void TestNullAddDomain()
        {
            domainDataServicesMock.Expect(dd => dd.Add(Arg<Domain>.Is.Null)).Return(false);
            var result = domainService.AddDomain(null);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void TestGetExistingEntity()
        {
            domainDataServicesMock.Expect(dd => dd.Get(Arg<int>.Is.Anything)).Return(domain);
            var result = domainService.GetDomainById(1);

            Assert.AreEqual(domain, result);
        }

        [TestMethod]
        public void TestGetNotExistingEntity()
        {
            domainDataServicesMock.Expect(dd => dd.Get(Arg<int>.Is.Anything)).Return(null);

            var result = domainService.GetDomainById(1);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void TestRemoveExistingEntity()
        {
            domainDataServicesMock.Expect(dd => dd.Remove(Arg<Domain>.Is.Anything)).Return(true);
            var result = domainService.RemoveDomain(domain);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void TestRemoveNotExistingEntity()
        {
            domainDataServicesMock.Expect(dd => dd.Remove(Arg<Domain>.Is.Anything)).Return(false);

            var result = domainService.RemoveDomain(domain);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void TesUpdateExistingEntity()
        {
            domainDataServicesMock.Expect(dd => dd.Update(Arg<Domain>.Is.Anything)).Return(true);
            var result = domainService.UpdateDomain(domain);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void TestUpdateNotExistingEntity()
        {
            domainDataServicesMock.Expect(dd => dd.Update(Arg<Domain>.Is.Anything)).Return(false);

            var result = domainService.UpdateDomain(domain);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void TestGetAllExistingEntities()
        {
            domainDataServicesMock.Expect(dd => dd.GetAll()).Return(domains);

            var result = domainService.GetAllDomains();

            Assert.AreEqual(result, domains);
        }
    }
}
