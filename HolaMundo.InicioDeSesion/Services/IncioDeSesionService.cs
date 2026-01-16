using System;
using System.Collections.Generic;
using System.Text;

namespace HolaMundo.InicioDeSesion.Services
{
    public class IncioDeSesionService
    {
        public bool IniciarSesion(string usuario, string contrasena)
        {
            if (usuario == "admin" && contrasena == "password123")
            {
                return true;
            }
            return false;
        }
    }
}
