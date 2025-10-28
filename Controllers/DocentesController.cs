using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Proyecto_1.Models;
using Proyecto_1.DAL;
using System.Threading.Tasks;

namespace Proyecto_1.Controllers
{
    public class DocentesController : Controller
    {
        // GET: Docentes
        public ActionResult Index()
        {
            // Verificar si la sesión del docente existe
            if (Session["DocenteId"] == null)
            {
                return RedirectToAction("Create", "Loggin");
            }

            try
            {
                DalDocentes dal = new DalDocentes();
                //Se llama al metodo para listar y se pasa el parametro "listar"
                List<clsDocente> lista = dal.IndexDocentes("listar");

                // Pasar el nombre del docente logueado al ViewBag
                ViewBag.UsuarioDocente = Session["DocenteUsuario"];

                return View(lista);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar los docentes: " + ex.Message;
                return View(new List<clsDocente>());
            }
        }

        // GET: Docentes/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Docentes/Create
        public ActionResult Create()
        {
            clsDocente models = new clsDocente();
            return View(models);
        }

        // POST: Docentes/Create
        [HttpPost]
        public ActionResult Create(clsDocente models)
        {
            //Metodo para crear un docentes.
            try
            {
                // Se crea una instancia de la capa de acceso a datos (dal)
                DalDocentes dal = new DalDocentes();

                // Se llama al método que valida si el usuario ya existe en la base de datos
                int validarUsuario = dal.validarUsuario(models.Usuario);

                if(validarUsuario == -1)
                {
                    return Json(new { success = false, mensaje = "El usuario ya existe." });
                }

                //Validar si el correo existe
                int validarCorreo = dal.validarCorreo(models.Email);

                if (validarCorreo == -1)
                {
                    return Json(new { success = false, mensaje = "El correo ya está registrado." });
                }

                //Crea el docente
                int crearDocente = dal.CrearDocente(models);

                if(crearDocente > 0)
                {
                    return Json(new { success = true, mensaje = "Docente creado correctamente." });
                }
                else
                {
                    return Json(new { success = false, mensaje = "Error al crear el docente." });
                }
            }
            catch (Exception e)
            {
                return Json(new { success = false, mensaje = "Error interno: " + e.Message });
            }
        }

        [HttpPost]
        public JsonResult ValidarUsuario(string Usuario)
        {
            // Metodo encargado de validar datos de los docentes (Usuario)

            DalDocentes dal = new DalDocentes();
            int resultado = dal.validarUsuario(Usuario);

            // El SP devuelve -1 si ya existe, 1 si está disponible
            bool disponible = resultado != -1;
            // Se devuelve un objeto JSON con el resultado (true = disponible, false = no disponible)
            return Json(new { disponible = disponible });
        }

        [HttpPost]
        public JsonResult ValidarCorreo(string Email)
        {
            // Metodo encargado de validar datos de los docentes (correo)

            DalDocentes dal = new DalDocentes();
            int resultado = dal.validarCorreo(Email);

            bool disponible = resultado != -1;
            // Se devuelve un objeto JSON con el resultado (true = disponible, false = no disponible)
            return Json(new { disponible = disponible });
        }

        // GET: Docentes/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Docentes/Edit/5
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

        // GET: Docentes/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Docentes/Delete/5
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
