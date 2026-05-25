using System.ComponentModel.DataAnnotations;

namespace Web_Vehiculo.Models
{
    public class VehiculoModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        public string Marca { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        public string Modelo { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        [MaxLength(7, ErrorMessage = "El número máximo de caracteres es 7")]
        public string Placa { get; set; }

        [Display(Name = "Año de Fabricación")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string Anio_Fabricación { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        public string Kilometraje { get; set; }
    }
}
