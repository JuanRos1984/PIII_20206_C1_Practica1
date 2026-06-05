using System;
using System.Collections.Generic;
using System.Text;

namespace FitLab.Ordenes
{
    public class OrdenRepository
    {
        private static readonly List<Orden> _ordenes = new();

        public void Guardar(Orden orden)
        {
            orden.Id = _ordenes.Count + 1;
            _ordenes.Add(orden);
        }

        public Orden? Obtener(int id)
        {
            return _ordenes.FirstOrDefault(o => o.Id == id);
        }

        public List<Orden> ObtenerTodas()
        {
            return new List<Orden>(_ordenes);
        }

        public void Limpiar()
        {
            _ordenes.Clear();
        }
    }
}
