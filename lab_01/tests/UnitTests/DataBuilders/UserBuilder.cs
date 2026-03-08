using BlitzFlug.Repositories;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;

namespace BlitzFlug.Models
{
    public class UserBuilder
    {
        private IUserRepository<User> _db;

        private Int64 _id;
        private string _role;
        private string _email;
        private string _password;
        private string _firstName;
        private string _lastName;
        private DateTime _regDate;

        public UserBuilder(IUserRepository<User> db)
        {
            this._db = db;

            this._role = string.Empty;
            this._email = string.Empty;
            this._password = string.Empty;
            this._firstName = string.Empty;
            this._lastName = string.Empty;
            this._regDate = DateTime.Now;
        }

        public UserBuilder WithId(Int64 id)
        {
            this._id = id;
            return this;
        }

        public UserBuilder WithRole(string role)
        {
            this._role = role;
            return this;
        }

        public UserBuilder WithEmail(string email)
        {
            this._email = email;
            return this;
        }

        public UserBuilder WithPassword(string password)
        {
            this._password = password;
            return this;
        }

        public UserBuilder WithFirstName(string firstName)
        {
            this._firstName = firstName;
            return this;
        }

        public UserBuilder WithLastName(string lastName)
        {
            this._lastName = lastName;
            return this;
        }

        public UserBuilder WithRegDate(DateTime regDate)
        {
            this._regDate = regDate;
            return this;
        }

        public User Build()
        {
            return new User(this._db) { Id = this._id, Role = this._role, Email = this._email,
                            Password = this._password, FirstName = this._firstName, 
                            LastName = this._lastName, RegDate = this._regDate };
        }
    }
}
