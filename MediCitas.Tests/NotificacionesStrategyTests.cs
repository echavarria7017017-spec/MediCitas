using System;
using System.IO;
using Xunit;
using MediCitas.Patterns;

namespace MediCitas.Tests
{
    public class NotificacionesStrategyTests
    {
        [Fact]
        public void CP01_NotificarPaciente_ConSmtpEmail_DebeEnviarPorCorreo()
        {
            // Arrange
            var sw = new StringWriter();
            Console.SetOut(sw);
            var gestor = new GestorNotificacionesCita(new SmtpEmailStrategy());

            // Act
            gestor.NotificarPaciente("paciente@mail.com", "Cita 10:00 AM");
            var salida = sw.ToString().Trim();

            // Assert
            Assert.Contains("[EMAIL SMTP] Para: paciente@mail.com", salida);
            Assert.Contains("Recordatorio/Confirmación MediCitas: Cita 10:00 AM", salida);
        }

        [Fact]
        public void CP02_NotificarPaciente_ConWhatsApp_DebeEnviarPorWhatsApp()
        {
            // Arrange
            var sw = new StringWriter();
            Console.SetOut(sw);
            var gestor = new GestorNotificacionesCita(new WhatsAppStrategy());

            // Act
            gestor.NotificarPaciente("+18095551234", "Cita mañana 3:00 PM");
            var salida = sw.ToString().Trim();

            // Assert
            Assert.Contains("[WHATSAPP] Para: +18095551234", salida);
            Assert.Contains("Recordatorio/Confirmación MediCitas: Cita mañana 3:00 PM", salida);
        }

        [Fact]
        public void CP03_CambiarEstrategia_EnTiempoDeEjecucion_DebeActualizarCanal()
        {
            // Arrange
            var sw = new StringWriter();
            Console.SetOut(sw);
            var gestor = new GestorNotificacionesCita(new SmtpEmailStrategy());

            // Act
            gestor.CambiarEstrategia(new WhatsAppStrategy());
            gestor.NotificarPaciente("+18095559999", "Consulta General");
            var salida = sw.ToString().Trim();

            // Assert
            Assert.Contains("[WHATSAPP]", salida);
        }

        [Fact]
        public void CP04_NotificarPaciente_DestinatarioVacio_DebeLanzarExcepcion()
        {
            // Arrange
            var gestor = new GestorNotificacionesCita(new SmtpEmailStrategy());

            // Act & Assert
            Assert.Throws<ArgumentException>(() => { gestor.NotificarPaciente("", "Cita confirmada"); return true; });
        }

        [Fact]
        public void CP05_GestorNotificaciones_EstrategiaNula_DebeLanzarExcepcion()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new GestorNotificacionesCita(null!));
        }

        [Fact]
        public void CP06_NotificarPaciente_DetalleVacio_DebeLanzarExcepcion()
        {
            // Arrange
            var gestor = new GestorNotificacionesCita(new SmtpEmailStrategy());

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
            {
                gestor.NotificarPaciente("paciente@mail.com", "   ");
                return true;
            });
        }

        [Fact]
        public void CP07_CambiarEstrategiaNula_DebeLanzarExcepcion()
        {
            // Arrange
            var gestor = new GestorNotificacionesCita(new SmtpEmailStrategy());

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => gestor.CambiarEstrategia(null!));
        }

        [Fact]
        public void CP08_NotificarPaciente_DestinatarioConEspacios_DebeRecortarEspacios()
        {
            // Arrange
            var sw = new StringWriter();
            Console.SetOut(sw);
            var gestor = new GestorNotificacionesCita(new SmtpEmailStrategy());

            // Act
            gestor.NotificarPaciente("  paciente@mail.com  ", "Cita 11:00 AM");
            var salida = sw.ToString().Trim();

            // Assert
            Assert.Contains("[EMAIL SMTP] Para: paciente@mail.com | Mensaje: Recordatorio/Confirmación MediCitas: Cita 11:00 AM", salida);
            // Assert
            Assert.Contains("[EMAIL SMTP] Para: paciente@mail.com | Mensaje: Recordatorio/Confirmación MediCitas: Cita 11:00 AM", salida);
        } // <-- Aquí termina CP08

        [Fact]
        public void CP09_NotificarPaciente_EstrategiaWhatsApp_DebeIncluirDestinoYMensaje()
        {
            // Arrange
            var sw = new StringWriter();
            Console.SetOut(sw);
            var gestor = new GestorNotificacionesCita(new WhatsAppStrategy());

            // Act
            gestor.NotificarPaciente("8095551234", "Cita 02:30 PM");
            var salida = sw.ToString().Trim();

            // Assert
            Assert.Contains("8095551234", salida);
            Assert.Contains("Cita 02:30 PM", salida);
        } 
    } 
}
    
