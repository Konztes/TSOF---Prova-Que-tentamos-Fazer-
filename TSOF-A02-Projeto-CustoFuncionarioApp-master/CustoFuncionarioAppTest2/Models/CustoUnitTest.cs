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
        [DataRow(1518.00, 7.5)]
        public void getINSS_AliquotaTest(double SalarioBruto, double esperado)
        {
            var obtido = _custo.getINSS_Aliquota(SalarioBruto);

            Assert.AreEqual(esperado, obtido);
        }

        [TestMethod()]
        [DataRow(1518.00, 7.5, 11385.00)]
        public double getINSS_ValorTest(double SalarioBruto, double esperado)
        {
            var obtido = _custo.getINSS_Valor(SalarioBruto);

            Assert.AreEqual(esperado, obtido);
        }

        [TestMethod()]
        [DataRow(1518, 121.44)]
        public void getFGTSTest(double SalarioBruto, double esperado)
        {
            var obtido = _custo.getFGTS(SalarioBruto);

            Assert.AreEqual(esperado, obtido);
        }

        [TestMethod()]
        [DataRow(1518, 1265)]
        public void get13oSalarioTest(double SalarioBruto, double esperado)
        {
            var obtido = _custo.get13oSalario(SalarioBruto);

            Assert.AreEqual(esperado, obtido);
        }

        [TestMethod()]
        [DataRow(1518, 1012)]
        public void getFeriasTest(double SalarioBruto, double esperado)
        {
            var obtido = _custo.getFerias(SalarioBruto);

            Assert.AreEqual(esperado, obtido);
        }

        [TestMethod()]
        [DataRow(1000, 10000)]
        public void getPercentualDespesaTest(double valorDespesa, double esperado)
        {
            var obtido = _custo.getPercentualDespesa(valorDespesa);

            Assert.AreEqual(esperado, obtido);
        }
    }
}