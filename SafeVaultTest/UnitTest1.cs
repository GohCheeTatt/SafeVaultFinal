using NUnit.Framework;
using SafeVaultFinal.Data;
using SafeVaultFinal.Services;
using SafeVaultFinal.Models;
using SafeVaultFinal.Utils;
using System.Data;

namespace SafeVault.Tests
{
    public class TestSecurityFixes
    {
        private UserRepository repo;
        private AuthenticationService auth;

        [SetUp]
        public void Setup()
        {
            repo = new UserRepository("Data Source=:memory:");
            auth = new AuthenticationService();
        }

        [Test]
        public void TestSQLInjectionPrevention()
        {
            string payload = "admin'; DROP TABLE Users; --";

            var user = new AuthUser
            {
                Username = InputSanitizer.Sanitize(payload),
                Email = "evil@example.com",
                PasswordHash = auth.HashPassword("test123"),
                Role = Role.User
            };

            repo.InsertUser(user);

            Assert.DoesNotThrow(() => repo.GetUser("admin"));
        }

        [Test]
        public void TestXSSSanitization()
        {
            string script = "<script>alert('xss')</script>";
            string cleaned = InputSanitizer.Sanitize(script);

            Assert.IsFalse(cleaned.Contains("<script"));
        }
    }
}
