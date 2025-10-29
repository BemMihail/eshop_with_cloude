using System;
using System.Collections.Generic;

// Чтобы было меньше скобок в файле, проще namespace сделать не блочным (ИМХО)
// namespace Eshop.Repository.Models; (c ";")
namespace Eshop.Repository.Models
{
    public class Cart
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        // Все ссылочные типы по-умолчанию null, чуть проще было бы объявить свойство так:
        // public User? User { get; set; } - User?, "?" просто сигналит, что ты знаешь, что здесь может быть null
        public User User { get; set; } = null!;
        // Избегание null в коллекциях - очень хорошо))
        // Сейчас в последних версиях можно new List<CartItem>() упростить до []
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}