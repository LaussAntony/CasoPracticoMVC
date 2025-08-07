using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CapaEntidad;
using CapaDatos;
using System.Web.Services;
using System.Web.Script.Services;
using Capa.Entidad;

namespace CapaCasoPracticoMVC.Controllers
{
    public partial class HomeController : Controller
    {
        public ActionResult Index() //Vista Lista de productos
        {
            DateTime fechaInicio = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime fechaFin = new DateTime(DateTime.Now.Year, DateTime.Now.Month,
                DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));

            fnListaInventarioProductos(fechaInicio, fechaFin, "0", "");
            return View(); //MUESTRA LA VISTA DE PANTALLA
            //return ListarMov_INVENTARIO(); 
        }

        public ActionResult MOV_INVENTARIO()
        {
            return View();
        }

        [HttpGet]
        public JsonResult ListarMov_INVENTARIO() //MUESTRA DATOS DE CONEXION TABLA SQL PRUEBA
        {
            List<MOV_INVENTARIO> oLista = new List<MOV_INVENTARIO>();
            oLista = new CN_MOV_INVENTARIO().Listar();
            return Json(oLista, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult fnListaInventarioProductos(DateTime fechaInicio, DateTime fechaFin, string tipoMovimiento, string nroDocumento)
        {

            var CD_Inventario = new CD_Inventario();
            string result = "";
            try
            {
                result = CD_Inventario.fnListaInventario(fechaInicio, fechaFin, tipoMovimiento, nroDocumento);

                Console.WriteLine(result);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    iTipoResultado = 0,
                    sMensajeError = "Error: " + ex.Message
                });
            }

            return Json(new
            {
                iTipoResultado = 1,
                sValor1 = result,
                sMensajeError = ""
            });
        }

        [HttpPost]
        public JsonResult ActualizarRegistro(int id, string compania, string direccion, string tipo)
        {
            var CD_Inventario = new CD_Inventario();
            string result = "";
            try
            {

                result = CD_Inventario.fnActualizarInventario(id, compania, direccion, tipo);

                return Json(new
                {
                    iTipoResultado = 1,
                    sValor1 = result,
                    sMensajeError = ""
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    iTipoResultado = 0,
                    sMensajeError = "Error: " + ex.Message
                });
            }
        }

        [HttpPost]
        public JsonResult fnGuardarInventarioProducto(string nombre, string compania, string direccion, string tipo, string serie, string correlativo)
        {
            var CD_Inventario = new CD_Inventario();
            string result = "";
            try
            {

                result = CD_Inventario.fnGuardarInventario(nombre, compania, direccion, tipo, serie, correlativo);

                return Json(new
                {
                    iTipoResultado = 1,
                    sValor1 = result,
                    sMensajeError = ""
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    iTipoResultado = 0,
                    sMensajeError = "Error: " + ex.Message
                });
            }
        }

        [HttpPost]
        public JsonResult fnEliminarRegistro(int id)
        {
            var CD_Inventario = new CD_Inventario();
            string result = "";
            try
            {

                result = CD_Inventario.fnEliminarInventario(id);

                return Json(new
                {
                    iTipoResultado = 1,
                    sValor1 = result,
                    sMensajeError = ""
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    iTipoResultado = 0,
                    sMensajeError = "Error: " + ex.Message
                });
            }
        }
    }
}