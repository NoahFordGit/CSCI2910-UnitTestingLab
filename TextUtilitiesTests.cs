using Xunit;
using ApiAiBlazorLab;

namespace ApiAiBlazorLab.Tests
{
    public class TextUtilitiesTests
    {
        [Fact]
        public void NullResponse()
        {
            string result = ApiAiBlazorLab.TextUtilities.NormalizeFact(null);

            Assert.Equal("No fact available.", result);
        }

        [Fact]
        public void EmptyResponse()
        {
            string result = ApiAiBlazorLab.TextUtilities.NormalizeFact("");

            Assert.Equal("No fact available.", result);
        }

        [Fact]
        public void MissingPeriodResponse()
        {
            string text = "no period string";
            string result = ApiAiBlazorLab.TextUtilities.NormalizeFact(text);

            Assert.Equal(text + ".", result);
        }

        [Fact]
        public void ExistingPeriodResponse()
        {
            string text = "period string.";
            string result = ApiAiBlazorLab.TextUtilities.NormalizeFact(text);

            Assert.Equal(text, result);
        }

        [Fact]
        public void ExtraWhiteSpaceReponse()
        {
            string text = "         Whi   te   s p a    c e    .    ";
            string result = ApiAiBlazorLab.TextUtilities.NormalizeFact(text);

            Assert.Equal(text.Trim(), result);
        }
    }
}
