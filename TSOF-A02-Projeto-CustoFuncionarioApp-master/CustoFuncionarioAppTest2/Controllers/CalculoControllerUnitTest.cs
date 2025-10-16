using Microsoft.VisualStudio.TestTools.UnitTesting;
using CustoFuncionarioApp.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustoFuncionarioApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CustoFuncionarioApp.Controllers.Tests
{
    [TestClass()]
    public class CalculoControllerUnitTest
    {
        private CalculoController controller;

        [TestInitialize]
        private void setup(Custo custo)
        {
            controller = new CalculoController();
        }

        [TestMethod()]
        public void RelatorioTest(Custo custo)
        {
            var obtido = controller.Relatorio(custo) as ViewResult;

            Assert.IsNotNull(obtido);
        }
    }
}