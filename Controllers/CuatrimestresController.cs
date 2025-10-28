using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Proyecto_1.DAL;
using Proyecto_1.Models;

namespace Proyecto_1.Controllers
{
    public class CuatrimestresController : Controller
    {
        // GET: Cuatrimestres
        public ActionResult Index()
        {
            return View();
        }

        // GET: Cuatrimestres/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Cuatrimestres/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Cuatrimestres/Create
        [HttpPost]
        public ActionResult Create(clsCuatrimestres cuatrimestres)
        {
            //Metodo para crear un cuatrimestres

            //Se validar que siempre este una sesion activa
            if (Session["DocenteUsuario"] == null)
            {
                return Json(new { success = false, mensaje = "Sesión expirada. Por favor, inicie sesión nuevamente." });
            }

            try
            {
                DalCuatri dal = new DalCuatri();
                //Resgistra el cuatrimetres
                int crear = dal.CrearCurso(cuatrimestres);

                //Validar si se realiza o no. 
                if (crear > 0)
                {
                    return Json(new { success = true, mensaje = "Cuatrimestre creado correctamente." });
                }
                else
                {
                    return Json(new { success = false, mensaje = "Error al crear el cuatrimestre." });
                }
            }
            catch (Exception e)
            {
                return Json(new { success = false, mensaje = "Error interno: " + e.Message });
            }
        }

        // GET: Cuatrimestres/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Cuatrimestres/Edit/5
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

        // GET: Cuatrimestres/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Cuatrimestres/Delete/5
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
