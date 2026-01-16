using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HolaMundo.InicioDeSesion.Services
{
    public class IncioDeSesionService
    {
        public async Task<bool> IniciarSesion(string usuario, string contrasena)
        {
            await Task.Delay(2000); // Simula una operación asincrónica, como una llamada a una API
            if (usuario == "admin" && contrasena == "password123")
            {
                return true;
            }
            return false;
        }
    }
}
