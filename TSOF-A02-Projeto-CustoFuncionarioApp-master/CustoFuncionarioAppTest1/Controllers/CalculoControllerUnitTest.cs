using Microsoft.VisualStudio.TestTools.UnitTesting;
using CustoFuncionarioApp.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using CustoFuncionarioApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CustoFuncionarioApp.Controllers.Tests
{
    [TestClass()]
    public class CalculoControllerUnitTest
    {
        private CalculoController _controller;

        [TestInitialize]
        public void setup()
        {
            _controller = new CalculoController();
        }

        [TestMethod()]
        public void RelatorioTest()
        {
            var obtido = _controller.Relatorio() as ViewResult;

            Assert.IsNotNull(obtido);
        }
    }
}