namespace SmartBook.Domain.Dtos.Clientes.Request
{
    public record CrearClienteRequest
    {
        public string Identificacion { get; set; }
        public string Nombres { get; set; }
        public string Email { get; set; }
        public string Celular { get; set; }
        public DateTime FechaNacimiento { get; set; }

       
        public bool EsEdadValida()
        {
            var edad = DateTime.Now.Year - FechaNacimiento.Year;
            if (DateTime.Now.DayOfYear < FechaNacimiento.DayOfYear) edad--;

            return edad >= 14;
        }
    }
}
