using System;

namespace Sistema_de_Agencia_de_Viajes.Libreria
{
    public class ValidaDatos
    {
        // Valida que un valor sea entero positivo
        public string esEntero(string nombreVar, string valorVar)
        {
            if (string.IsNullOrWhiteSpace(valorVar))
            {
                return "Ingrese " + nombreVar;
            }
            else
            {
                int valorInt;
                if (int.TryParse(valorVar, out valorInt))
                {
                    if (valorInt > 0)
                    {
                        // Esta Ok.
                        return "";
                    }
                    else
                    {
                        return "Ingrese " + nombreVar + " mayor a 0";
                    }
                }
                else
                {
                    return "Ingrese " + nombreVar + " numérico entero";
                }
            }
        }

        // Valida que un texto esté dentro de un conjunto de opciones válidas
        public string esTextoValido(string nombreVar, string valorVar, string[] opcionesValidas)
        {
            if (string.IsNullOrWhiteSpace(valorVar) || valorVar == "Seleccione")
                return "Debe seleccionar una opción válida para " + nombreVar;

            foreach (string opcion in opcionesValidas)
            {
                if (valorVar.Equals(opcion, StringComparison.OrdinalIgnoreCase))
                    return ""; // esta Ok.
            }

            return "La opción seleccionada para " + nombreVar + " no es válida.";
        }
    }
}