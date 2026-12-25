using Xunit;

namespace ExamTests
{
    public class ExamLogicTests
    {
        [Fact]
        public void TryParsePositive_ValidNumber_ReturnsTrueAndValue()
        {
            bool ok = ExamLogic.TryParsePositive(" 15 ", out int value);

            Assert.True(ok);
            Assert.Equal(15, value);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("0")]
        [InlineData("-5")]
        [InlineData("abc")]
        [InlineData("1,5")]
        public void TryParsePositive_InvalidInput_ReturnsFalse(string input)
        {
            bool ok = ExamLogic.TryParsePositive(input, out _);

            Assert.False(ok);
        }

        [Theory]
        [InlineData("199.90", 199.90)]
        [InlineData("199,90", 199.90)]
        [InlineData("5", 5)]
        public void TryParseSum_TwoDecimalsOrLess_ReturnsTrueAndValue(string input, double expected)
        {
            bool ok = ExamLogic.TryParseSum(input, out decimal value);

            Assert.True(ok);
            Assert.Equal((decimal)expected, value);
        }

        [Theory]
        [InlineData("")]
        [InlineData("0")]
        [InlineData("-10")]
        [InlineData("10.123")]
        [InlineData("abc")]
        public void TryParseSum_InvalidInput_ReturnsFalse(string input)
        {
            bool ok = ExamLogic.TryParseSum(input, out _);

            Assert.False(ok);
        }

        [Fact]
        public void TryDivide_ValidNumbersAndZero()
        {
            Assert.True(ExamLogic.TryDivide(10, 4, out double result));
            Assert.Equal(2.5, result);

            Assert.False(ExamLogic.TryDivide(10, 0, out double zeroResult));
            Assert.Equal(0, zeroResult);
        }

        [Fact]
        public void NormalizeAddress_IgnoresCaseAndExtraSpaces()
        {
            string first = ExamLogic.NormalizeAddress("  Ломоносова,   29 ");
            string second = ExamLogic.NormalizeAddress("ломоносова, 29");

            Assert.Equal("ломоносова, 29", first);
            Assert.Equal(first, second);
        }

        [Theory]
        [InlineData("+79001234567", true)]
        [InlineData("89001234567", true)]
        [InlineData("+7900123456", false)]
        [InlineData("8 900 123-45-67", false)]
        [InlineData("9001234567", false)]
        public void IsValidPhone_ChecksFormat(string input, bool expected)
        {
            bool result = ExamLogic.IsValidPhone(input);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void AddItem_RejectsEmptyAndDuplicateIgnoringCase()
        {
            ExamLogic logic = new ExamLogic();

            Assert.True(logic.AddItem("  Бег "));
            Assert.False(logic.AddItem("бег"));
            Assert.False(logic.AddItem("   "));

            Assert.Single(logic.Items);
            Assert.Equal("Бег", logic.Items[0]);
        }

        [Fact]
        public void Counter_DecreaseAtZero_DoesNothing()
        {
            ExamLogic logic = new ExamLogic();
            logic.Increase();
            logic.Increase();
            Assert.Equal(2, logic.Counter);

            logic.Decrease();
            logic.Decrease();
            logic.Decrease();

            Assert.Equal(0, logic.Counter);
        }

        [Fact]
        public void TryAddWater_ValidAndInvalidInput()
        {
            ExamLogic logic = new ExamLogic();

            Assert.True(logic.TryAddWater("500"));
            Assert.Equal(500, logic.Total);

            Assert.False(logic.TryAddWater("abc"));
            Assert.False(logic.TryAddWater("0"));
            Assert.False(logic.TryAddWater("-100"));
            Assert.Equal(500, logic.Total);
        }

        [Fact]
        public void Water_PercentRecalculatedWhenGoalChanges()
        {
            ExamLogic logic = new ExamLogic();
            logic.TryAddWater("500");
            Assert.Equal(25, logic.GetPercent());

            int totalBefore = logic.Total;
            logic.SetGoal(1000);

            Assert.Equal(50, logic.GetPercent());
            Assert.Equal(totalBefore, logic.Total);

            logic.SetGoal(0);
            Assert.Equal(1000, logic.Goal);
        }
    }
}
