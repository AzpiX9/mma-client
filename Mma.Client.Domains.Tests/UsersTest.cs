using Mma.Client.Domains.objects;

namespace Mma.Client.Domains.Tests;

[TestFixture]
    public class UsersTests
    {
        [Test]
        public void should_CreateUser_WithDefaultValues()
        {
            // Arrange
            string idUser = "123";

            // Act
            var user = new Users(idUser);

            // Assert
            Assert.That(user.IdUser, Is.EqualTo("123"));
            Assert.That(user.NomFull, Is.EqualTo("John Doe"));
            Assert.That(user.EMail,  Is.EqualTo("j.doe@helmo.be"));
        }

        [Test]
        public void should_AllowIdUserModification()
        {
            // Arrange
            var user = new Users("123");

            // Act
            user.IdUser = "456";

            // Assert
            Assert.That(user.IdUser, Is.EqualTo("456"));
        }

        [Test]
        public void should_UseProvidedFullName()
        {
            // Arrange
            var user = new Users("123", "Alice Smith");

            // Assert
            Assert.That(user.NomFull, Is.EqualTo("Alice Smith"));
        }

        [Test]
        public void should_DefaultToJohnDoe_WhenFullNameIsNull()
        {
            // Arrange
            //var user = new Users("123", null);

            // Assert
            //Assert.That("John Doe", Is.EqualTo(user.NomFull));
        }

        [Test]
        public void should_SetEmail_WhenEmailIsValid()
        {
            // Arrange
            var user = new Users("123");
            string validEmail = "test@example.com";

            // Act
            user.EMail = validEmail;

            // Assert
            Assert.That(validEmail, Is.EqualTo(user.EMail));
        }

        [Test]
        public void should_NotChangeEmail_WhenEmailIsInvalid()
        {
            // Arrange
            var user = new Users("123");
            string invalidEmail = "invalid-email";

            // Act
            user.EMail = invalidEmail;

            // Assert
            Assert.That(user.EMail, Is.EqualTo("j.doe@helmo.be"));
        }


    }
