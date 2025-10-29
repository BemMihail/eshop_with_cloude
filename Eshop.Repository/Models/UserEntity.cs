using System;
using System.Collections.Generic;

namespace Eshop.Repository.Models
{
	public class User
	{
		public Guid Id { get; set; } = Guid.NewGuid();
		public string Username { get; set; } = null!;
		public string Email { get; set; } = null!;
		public string PasswordHash { get; set; } = null!;
        public string Role { get; set; } = "User";
        public Cart? Cart { get; set; }
    }
}