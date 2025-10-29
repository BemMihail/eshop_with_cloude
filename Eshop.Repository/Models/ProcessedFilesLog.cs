using System;

namespace Eshop.Repository.Models
{
    public class ProcessedFilesLog
    {
        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public DateTime ProcessedAt { get; set; }
    }
}