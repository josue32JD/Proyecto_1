using Proyecto_1.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Proyecto_1.Controllers
{
    public class EstadisticasController : Controller
    {
        // GET: Estadisticas
        public ActionResult Index()
        {
            if(Session["DocenteId"] == null)
            {
                return RedirectToAction("Create", "Loggin");
            }

            CargarCombos();
            return View();
        }

        // GET: Estadisticas/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Estadisticas/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Estadisticas/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // POST: Obtener estadísticas por AJAX
        [HttpPost]
        public JsonResult ObtenerEstadisticas(int idCuatrimestre, int idCurso)
        {
            if (Session["DocenteId"] == null)
            {
                return Json(new { success = false, mensaje = "Sesión expirada" });
            }

            try
            {
                DalEstadisticas dalEst = new DalEstadisticas();
                // Se obtienen las estadísticas del curso y cuatrimestre seleccionados
                var estadisticas = dalEst.ObtenerEstadisticas(idCuatrimestre, idCurso);

                // Se devuelve la información en formato JSON para el cliente (AJAX)
                return Json(new {success = true, data = estadisticas});
            }
            catch (Exception e)
            {
                // Si ocurre un error, se devuelve el mensaje correspondiente
                return Json(new { success = false, mensaje = "Error: " + e.Message });
            }
        }

        private void CargarCombos()
        {
            // Combo Cursos
            DalCursos dalCursos = new DalCursos();
            // Se obtiene la lista de cursos en formato para un DropDownList
            var cursos = dalCursos.DropDownCursos();

            // Se guarda la lista en ViewBag para que esté disponible en la vista
            ViewBag.ComboCursos = cursos.Select(c => new SelectListItem
            {
                Value = c.Value,
                Text = c.Text
            }).ToList();

            // Combo Cuatrimestres 
            DalCuatri dalCuatri = new DalCuatri();
            ViewBag.ComboCuatris = dalCuatri.DropDownCuatris().Select(c => new SelectListItem
            {
                Value = c.Value,
                Text = c.Text
            }).ToList();
        }

        // GET: Estadisticas/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Estadisticas/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Estadisticas/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Estadisticas/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
