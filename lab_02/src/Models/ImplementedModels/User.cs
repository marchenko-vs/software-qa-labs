using BlitzFlug.Data;
using BlitzFlug.Repositories;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;

namespace BlitzFlug.Models
{
    public class User
    {
        private IUserRepository<User> _db;

        [Key]
        public Int64 Id { get; set; }
        [Required]
        public string Role { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        [Required]
        public DateTime RegDate { get; set; }
        public List<Order> Orders { get; set; } = new();

        public User()
        {
            this.Role = "customer";
            this.Email = string.Empty;
            this.Password = string.Empty;
            this.FirstName = string.Empty;
            this.LastName = string.Empty;
            this.RegDate = DateTime.Now;

            var factory = new MsSqlRepositoryFactory();
            //this._db = factory.CreateUserRepository();
        }

        public User(IUserRepository<User> db)
        {
            this.Role = "customer";
            this.Email = string.Empty;
            this.Password = string.Empty;
            this.FirstName = string.Empty;
            this.LastName = string.Empty;
            this.RegDate = DateTime.Now;

            this._db = db;
        }

        public User(BlitzFlugContext context)
        {
            this.Role = "customer";
            this.RegDate = DateTime.Now;
            _db = new UserRepository(context);
        }

        private bool Verify(string email, string password)
        {
            string savedPasswordHash = _db.ReadByEmail(email).Password;

            byte[] hashBytes = Convert.FromBase64String(savedPasswordHash);
            byte[] salt = new byte[16];
            Array.Copy(hashBytes, 0, salt, 0, 16);
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000);
            byte[] hash1 = pbkdf2.GetBytes(20);

            for (int i = 0; i < 20; i++)
            {
                if (hashBytes[i + 16] != hash1[i])
                {
                    return false;
                }
            }

            return true;
        }

        public void Register(string email, string password)
        {
            if (null != _db.ReadByEmail(email))
            {
                throw new ExistingUserException(String.Format("Пользователь {0} уже зарегистрирован", email));
            }

            this.Email = email;
            this.Password = Security.Encrypt(password);

            _db.Create(this);
            _db.Save();
        }

        public void Login(string email, string password)
        { 
            if (null == _db.ReadByEmail(email))
            {
                throw new NotExistingUserException(String.Format("Пользователь {0} не найден", email));
            }

            if (false == this.Verify(email, password))
            {
                throw new IncorrectPasswordException(String.Format("Введен неверный пароль", email));
            }
        }

        public void ChangeProfile(User user)
        {
            var singletonUser = SingletonUser.GetInstance();
            var currentUser = user.GetCurrentUser(singletonUser.UserInfo.Email);

            if (null == currentUser)
                throw new NotLoggedInException("Ошибка аутентификации");

            user.Id = currentUser.Id;
            user = _db.Read(user.Id);

            if (string.IsNullOrEmpty(user.Email))
                user.Email = currentUser.Email;

            try
            {
                _db.Update(user);
                _db.Save();
            }
            catch (Exception)
            {
                throw new ExistingUserException(String.Format("Почта {0} уже используется", this.Email));
            }
        }

        public void Update(User user)
        {
            var existingUser = _db.Read(user.Id);

            if (existingUser == null)
                throw new Exception();

            if (!string.IsNullOrEmpty(user.Email))
                existingUser.Email = user.Email;
            if (!string.IsNullOrEmpty(user.FirstName))
                existingUser.FirstName = user.FirstName;
            if (!string.IsNullOrEmpty(user.LastName))
                existingUser.LastName = user.LastName;
            if (!string.IsNullOrEmpty(user.Password))
                existingUser.Password = Security.Encrypt(user.Password);

            try
            {
                _db.Update(existingUser);
                _db.Save();
            }
            catch (Exception)
            {
                throw new ExistingUserException(String.Format("Почта {0} уже используется", this.Email));
            }
        }

        public Int64? GetCurrentId(string email)
        {
            return _db.ReadByEmail(email)?.Id;
        }

        public User? GetCurrentUser(string email)
        {
            return _db.ReadByEmail(email);
        }

        public List<User> GetAllUsers()
        {
            return _db.ReadAll().ToList();
        }

        public void DeleteUser()
        {
            _db.Delete(this.Id);
            _db.Save();
        }

        public User? GetById()
        {
            return _db.Read(this.Id);
        }
    }
}
