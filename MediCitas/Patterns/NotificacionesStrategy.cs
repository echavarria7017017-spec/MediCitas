using System;

namespace MediCitas.Patterns
{
    public interface INotificacionStrategy
    {
        void EnviarMensaje(string destinatario, string mensaje);
    }

    public class SmtpEmailStrategy : INotificacionStrategy
    {
        public void EnviarMensaje(string destinatario, string mensaje)
        {
            Console.WriteLine($"[EMAIL SMTP] Para: {destinatario} | Mensaje: {mensaje}");
        }
    }

    public class WhatsAppStrategy : INotificacionStrategy
    {
        public void EnviarMensaje(string destinatario, string mensaje)
        {
            Console.WriteLine($"[WHATSAPP] Para: {destinatario} | Mensaje: {mensaje}");
        }
    }

    public class GestorNotificacionesCita
    {
        private INotificacionStrategy _estrategia;

        public GestorNotificacionesCita(INotificacionStrategy estrategiaInicial)
        {
            _estrategia = estrategiaInicial ?? throw new ArgumentNullException(nameof(estrategiaInicial), "La estrategia no puede ser nula.");
        }

        public void CambiarEstrategia(INotificacionStrategy nuevaEstrategia)
        {
            _estrategia = nuevaEstrategia ?? throw new ArgumentNullException(nameof(nuevaEstrategia), "La nueva estrategia no puede ser nula.");
        }

        public void NotificarPaciente(string destinatario, string detalleCita)
        {
            ValidarParametrosNotificacion(destinatario, detalleCita);

            string mensaje = ConstruirMensaje(detalleCita);
            _estrategia.EnviarMensaje(destinatario.Trim(), mensaje);
        }

        private static string ConstruirMensaje(string detalleCita)
        {
            return $"Recordatorio/Confirmación MediCitas: {detalleCita.Trim()}";
        }

        private static void ValidarParametrosNotificacion(string destinatario, string detalleCita)
        {
            if (string.IsNullOrWhiteSpace(destinatario))
                throw new ArgumentException("El destinatario no puede estar vacío.", nameof(destinatario));

            if (string.IsNullOrWhiteSpace(detalleCita))
                throw new ArgumentException("El detalle de la cita no puede estar vacío.", nameof(detalleCita));
        }
    }
}