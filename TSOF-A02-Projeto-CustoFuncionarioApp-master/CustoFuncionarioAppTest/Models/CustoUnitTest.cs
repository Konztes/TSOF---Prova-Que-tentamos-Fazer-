using Microsoft.VisualStudio.TestTools.UnitTesting;
using CustoFuncionarioApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustoFuncionarioApp.Models.Tests
{
    [TestClass()]
    public class CustoUnitTest
    {
        private Custo _custo;

        [TestInitialize]
        public void setup()
        {
            _custo = new Custo();
        }

        [TestMethod()]
        [DataRow(1518, 7.5)]
        public void getINSS_AliquotaTest(decimal esperado)
        {
            var obtido = _custo.getINSS_Aliquota();

            Assert.AreEqual(obtido, esperado);
        }
    }
}