using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace SmartBook.Application.Services
{
    public class EmailService
    {
        private readonly string _host;
        private readonly int _port;
        private readonly string _correo;
        private readonly string _password;

        public EmailService(IConfiguration config)
        {
            _host = config["EmailSettings:Host"];
            _port = int.Parse(config["EmailSettings:Port"]);
            _correo = config["EmailSettings:Correo"];
            _password = config["EmailSettings:Password"];
        }

        public async Task EnviarCorreoHtmlAsync(string destino, string asunto, string html)
        {
            var mensaje = new MailMessage(
                from: new MailAddress(_correo, "SmartBook • CDI CECAR"),
                to: new MailAddress(destino)
            );

            mensaje.Subject = asunto;
            mensaje.Body = html;
            mensaje.IsBodyHtml = true;

            using var smtp = new SmtpClient(_host, _port)
            {
                Credentials = new NetworkCredential(_correo, _password),
                EnableSsl = true
            };

            await smtp.SendMailAsync(mensaje);
        }

        public string GenerarHtmlBienvenida(string nombreUsuario, string enlaceVerificacion)
        {
            return $@"
            <html>
            <body style='font-family: Arial; background:#f5f5f5; padding:20px;'>
                <div style='max-width:600px; margin:auto; background:white; padding:20px; border-radius:10px;'>

                    <img src='https://www.cecar.edu.co/images/graduados/casa-club/cecar.png'
                         style='width:150px; display:block; margin:auto;' />

                    <h2 style='text-align:center; color:#003366;'>¡Bienvenido a SmartBook!</h2>

                    <p>Hola <b>{nombreUsuario}</b>,</p>

                    <p>
                        Gracias por registrarte en <b>SmartBook</b>, el sistema de inventario del 
                        <b>Centro de Idiomas – CECAR</b>.
                    </p>

                    <p>Para activar tu cuenta haz clic en el botón:</p>

                    <div style='text-align:center; margin:25px 0;'>
                        <a href='{enlaceVerificacion}' 
                           style='background:#003366; color:white; padding:12px 22px;
                           text-decoration:none; border-radius:5px; font-size:16px;'>
                           Verificar mi cuenta
                        </a>
                    </div>

                    <hr />

                    <p style='font-size:12px; color:#666; text-align:center;'>
                        SmartBook • Centro de Idiomas • CECAR
                    </p>
                </div>
            </body>
            </html>";
        }

        public async Task EnviarCorreoBienvenida(string destino, string nombre, string enlace)
        {
            string html = GenerarHtmlBienvenida(nombre, enlace);
            await EnviarCorreoHtmlAsync(destino, "Verificación de Cuenta – SmartBook CDI", html);
        }
    }
}