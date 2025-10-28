using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Proyecto_1.DAL;
using Proyecto_1.Models;

namespace Proyecto_1.Controllers
{
    public class CursosController : Controller
    {
        // GET: Cursos
        public ActionResult Index()
        {
            return View();
        }

        // GET: Cursos/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Cursos/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Cursos/Create
        [HttpPost]
        public ActionResult Create(clsCurso curso)
        { 
            //Metodo para crear un curso

            //Se validar que siempre este loguado.
            if (Session["DocenteUsuario"] == null)
            {
                return RedirectToAction("Create", "Loggin");
            }

            try
            {
                DalCursos dal = new DalCursos();

                //Crea un curso
                int crear = dal.CrearCurso(curso);  

                if(crear > 0)
                {
                    return Json(new { success = true, mensaje = "Curso creado correctamente" });
                }
                else
                {
                    return Json(new { success = false, mensaje = "Error al crear curso" });
                }
            }
            catch (Exception e)
            {
                return Json(new { success = false, mensaje = "Error interno: " + e.Message });
            }
        }

        // GET: Cursos/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Cursos/Edit/5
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

        // GET: Cursos/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Cursos/Delete/5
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
