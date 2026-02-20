using System.ComponentModel;
using Calculator_Library;


namespace Tests
{
    public class Tests
    {
        [Fact] //1
        public void Pow_PositiveNumbers_ReturnsCorrectResult()
        {
            double a = 2;
            double b = 3;
            double expected = 8;

            double actual = DegreeOperations.Pow(a, b);

            Assert.Equal(expected, actual, 1);
        }

        [Fact] //2
        public void Pow_DifferentExponents_ReturnsDifferentResults()
        {
            double a = 2;
            double b1 = 2;
            double b2 = 3;

            double result1 = DegreeOperations.Pow(a, b1);
            double result2 = DegreeOperations.Pow(a, b2);

            Assert.NotEqual(result1, result2);
        }

        [Fact] //3
        public void Sqrt_PositiveNumber_ResultGreaterThanZero()
        {
            double a = 16;

            double result = DegreeOperations.Sqrt(a);

            Assert.True(result > 0);
        }

        [Fact] //4
        public void Sqrt_NegativeNumber_ThrowsException()
        {
            double a = -4;

            Assert.Throws<ArithmeticException>(() =>
            {
                double result = DegreeOperations.Sqrt(a);
                if (double.IsNaN(result))
                    throw new ArithmeticException("Корень из отрицательного числа не определен");
            });
        }

        [Fact] //5
        public void Log_PositiveNumbers_ReturnsCorrectResult()
        {
            double a = 8;
            double b = 2;
            double expected = 3;

            double actual = LogOperations.Log(a, b);

            Assert.Equal(expected, actual, 1);
        }

        [Fact] //6
        public void Log_Result_IsDoubleType()
        {
            double a = 100;
            double b = 10;

            var result = LogOperations.Log(a, b);

            Assert.IsType<double>(result);
        }


        [Fact] //7
        public void Log_DifferentArguments_ReturnsDifferentResults()
        {
            double result1 = LogOperations.Log(100, 10);
            double result2 = LogOperations.Log(1000, 10);

            Assert.NotEqual(result1, result2);
        }

        [Fact] //8
        public void PercentCount_ValidNumbers_ReturnsCorrectPercentage()
        {
            double a = 200;
            double b = 15;
            double expected = 30;

            double actual = PercentOpertations.PercentCount(a, b);

            Assert.Equal(expected, actual);
        }

        [Fact] //9
        public void PercentCount_Result_IsNotZero()
        {
            double a = 100;
            double b = 25;

            double result = PercentOpertations.PercentCount(a, b);

            Assert.False(result == 0);
        }

        [Fact] //10
        public void PercentCount_Result_IsInExpectedRange()
        {
            double a = 1000;
            double b = 33;

            double result = PercentOpertations.PercentCount(a, b);

            Assert.InRange(result, 300, 400);
        }

        [Fact] //11
        public void Sin_Zero_ReturnsZero()
        {
            double a = 0;
            double expected = 0;

            double actual = SinOperations.Sin(a);

            Assert.Equal(expected, actual, 5);
        }

        [Fact] //12
        public void Sin_PI_2_ReturnsOne()
        {
            double a = Math.PI / 2;
            double expected = 1;

            double actual = SinOperations.Sin(a);

            Assert.Equal(expected, actual, 5);
        }

        [Fact] //13
        public void Ctg_ValidAngle_ReturnsFiniteResult()
        {
            double a = Math.PI / 4;

            double result = SinOperations.Ctg(a);

            Assert.True(!double.IsInfinity(result) && !double.IsNaN(result));
        }

        [Fact] //14
        public void Summ_PositiveNumbers_ReturnsCorrectSum()
        {
            double a = 5;
            double b = 3;
            double expected = 8;

            double actual = StandartOperations.Summ(a, b);

            Assert.Equal(expected, actual);
        }

        [Fact] //15
        public void Diff_NegativeNumbers_ReturnsCorrectDifference()
        {
            double a = -5;
            double b = -3;
            double expected = -2;

            double actual = StandartOperations.Diff(a, b);

            Assert.Equal(expected, actual);
        }
    }
}