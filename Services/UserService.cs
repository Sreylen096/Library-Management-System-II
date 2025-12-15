using ProjectLibrary.Repositories;
using ProjectLibrary.Models;
using System;
using System.Collections.Generic;

namespace ProjectLibrary.Services
{
    public class UserService
    {
        private readonly UserRepository _userRepository;

        public UserService()
        {
            _userRepository = new UserRepository();
        }

        public List<User> GetAllUsers()
        {
            return _userRepository.GetAllUsers();
        }

        public User GetUserByID(int userId)
        {
            return _userRepository.GetUserByID(userId);
        }

        public bool AddUser(User user)
        {
            if (string.IsNullOrEmpty(user.UserName) || string.IsNullOrEmpty(user.Password))
            {
                throw new ArgumentException("Username and password are required.");
            }

            return _userRepository.AddUser(user);
        }

        public bool UpdateUser(User user)
        {
            if (user.UserID <= 0)
            {
                throw new ArgumentException("Invalid user ID.");
            }

            return _userRepository.UpdateUser(user);
        }

        public bool DeleteUser(int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid user ID.");
            }

            return _userRepository.DeleteUser(userId);
        }

        public bool ValidateUser(string username, string password)
        {
            //if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            //{
            //    //throw new ArgumentException("Username and password are required.");
            //    Helper.ShowError("Please input username and password !!!", "Error");
            //}

            return _userRepository.ValidateUser(username, password);
        }
    }
}
