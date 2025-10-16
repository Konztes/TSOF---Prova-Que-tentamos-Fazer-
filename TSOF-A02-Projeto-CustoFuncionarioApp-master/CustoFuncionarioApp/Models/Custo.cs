namespace CustoFuncionarioApp.Models
{
    public class Custo
    {
        public double SalarioBruto { get; set; }
        public double PlanoSaude { get; set; }
        public double SeguroVida { get; set; }
        public double OutrosBeneficios { get; set; }

        /*
            Calculado com base no salário:
            Até R$ 1.412,00	---> 7,5%
            De R$ 1.412,01 até R$ 2.666,68	---> 9%
            De R$ 2.666,69 até R$ 4.000,03	---> 12%
            De R$ 4.000,04 até R$ 7.786,02	---> 14%
            Acima disso, desconto fixo de R$ 908,85 ---> 0%
         */
        public double getINSS_Aliquota(double SalarioBruto)
        {
            if (SalarioBruto <= 1518.00) return 7.5;
            if (SalarioBruto > 1518.01 && SalarioBruto <= 2793.88) return 9;
            if (SalarioBruto > 2793.89 && SalarioBruto <= 4190.83) return 12;
            if (SalarioBruto > 4190.84 && SalarioBruto <= 8157.41) return 14;
            return 0;
        }

        public double getINSS_Valor(double SalarioBruto)
        {
            return this.SalarioBruto * this.getINSS_Aliquota(SalarioBruto);
        }

        // Calculado como sendo 8% sobre o salário
        public double getFGTS(double SalarioBruto)
        {
            return this.SalarioBruto * 0.08;
        }

        public double get13oSalario(double SalarioBruto)
        {
            return (this.SalarioBruto / 12) * 10;
        }

        // Salário base + 1/3
        public double getFerias(double SalarioBruto)
        {
            return this.SalarioBruto + this.SalarioBruto / 3;
        }

        // Calcula o percentual que um custo representa em relação ao custo total
        // Exemplo: De todos os custos, qtos % são referentes a FGTS?
        public double getPercentualDespesa(double valorDespesa)
        {
            return (valorDespesa / this.getCustoTotal()) * 100;
        }

        public double getCustoTotal()
        {
            return this.SalarioBruto +
                   this.getINSS_Valor(SalarioBruto) +
                   this.getFGTS(SalarioBruto) +
                   this.get13oSalario(SalarioBruto) +
                   this.getFerias(SalarioBruto) +
                   this.PlanoSaude +
                   this.SeguroVida +
                   this.OutrosBeneficios;
        }
    }
}
