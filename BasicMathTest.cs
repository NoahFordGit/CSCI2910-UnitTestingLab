using Xunit;

namespace ApiAiBlazorLab.Tests
{
    public class BasicMathTests
    {
        [Fact]
        public void AddNumbers_ReturnsSum()
        {
            int a = 2;
            int b = 3;

            int result = a + b;

            Assert.Equal(5, result);
        }
    }
}
