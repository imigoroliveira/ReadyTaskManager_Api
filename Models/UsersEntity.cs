using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ready_taskmanager_API.Models
{
    [Table("users")]
    public class UserEntity
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("usuario")]
        [MaxLength(100)]
        public string Usuario { get; set; } = string.Empty;

        [Required]
        [Column("email")]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Column("senha")]
        [MaxLength(255)]
        public string Senha { get; set; } = string.Empty;

        // Relacionamento 1:N
        public ICollection<TaskEntity> Tasks { get; set; } = new List<TaskEntity>();
    }
}