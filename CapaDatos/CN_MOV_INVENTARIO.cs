using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaDatos
{
    public class CN_MOV_INVENTARIO
    {
        private CD_Inventario objCapaDato = new CD_Inventario();

        public List<MOV_INVENTARIO> Listar()
        {
            // aqui puedo agregar mas logica 
            return objCapaDato.Listar();
        }

    }
}
