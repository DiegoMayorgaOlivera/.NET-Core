using System.ComponentModel.DataAnnotations;

namespace FBTarjeta.Models
{
    public class TarjetaCredito
    {
        public int Id { get; set; }

        [Required]
        public required string Titular { get; set; }

        [Required]
        public required string NumeroTarjeta { get; set; }

        [Required]
        public required string FechaExpiracion { get; set; }

        [Required]
        public required string Cvv { get; set; }
    }
}
