using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Proyecto_1.Models;
using Proyecto_1.DAL;

namespace Proyecto_1.Controllers
{
    public class EstudiantesController : Controller
    {
        // GET: Estudiantes
        public ActionResult Index()
        {
            if (Session["DocenteUsuario"] == null)
            {
                return RedirectToAction("Create","Loggin");
            }

            try
            {
                DalEstudientes estudientes = new DalEstudientes();
                // Se obtiene la lista de estudiantes desde la base de datos
                List<clsEstudientes> listar = estudientes.IndexEstudiantes("Listar");

                // Guarda el nombre del docente logueado en el ViewBag para mostrarlo en la vista
                ViewBag.SesionProfe = Session["DocenteUsuario"];

                // Retorna la vista con la lista de estudiantes
                return View(listar);
            }
            catch(Exception e)
            {
                ViewBag.Error = "Error al cargar los docentes: " + e.Message;
                return View(new List<clsEstudientes>());
            }
        }

        public ActionResult Details(int id)
        {
            if (Session["DocenteUsuario"]== null)
            {
                return RedirectToAction("Create", "Loggin");
            }
            try
            {
                DalEstudientes dal = new DalEstudientes();

                // Obtener datos del estudiante
                clsEstudientes estudiante = dal.BuscarPorID(id);

                if (estudiante == null)
                {
                    return Json(new { success = false, mensaje = "No se encontro la ID" });
                }

                // Obtiene los cursos matriculados del estudiante
                List<clsCursoMatriculadoV> cursos = dal.ObtenerCursosEstudiante(id);

                // Crea un ViewModel con todos los datos combinados
                clsDetallesEstudiante viewModel = new clsDetallesEstudiante
                {
                    IdEstudiante = estudiante.IdEstudiante,
                    Identificacion = estudiante.Identificacion,
                    Nombre = estudiante.Nombre,
                    Apellidos = estudiante.Apellidos,
                    FechaNacimiento = estudiante.FechaNacimiento,
                    Provincia = estudiante.Provincia,
                    Canton = estudiante.Canton,
                    Distrito = estudiante.Distrito,
                    Email = estudiante.Email,
                    Activo = estudiante.Activo,
                    CursosMatriculados = cursos
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Log del error
                return RedirectToAction("Index");
            }
        }

        // GET: Estudiantes/Create
        public ActionResult Create()
        {
            // Se llaman los metodos 
            DropDownCuatris();
            DropDownCursos();   
            return View();
        }

        [HttpPost]
        public ActionResult Create(clsEstudientes estudiante, int[] IdCursos)
        {
            // Se verifica la sesion 
            if (Session["DocenteUsuario"] == null)
            {
                return Json(new { success = false, mensaje = "Sesión expirada. Por favor, inicie sesión nuevamente." });
            }

            try
            {
                DalEstudientes dalEst = new DalEstudientes();

                // Validaciones

                // Verifica si la identificación ya está registrada
                if (dalEst.ValidarIdentificacionDuplicada(estudiante.Identificacion) == -1)
                {
                    return Json(new { success = false, mensaje = "Identificación repetida, ingrese otra" });
                }

                // Valida la longitud de la identificación (9 dígitos exactos)
                if (estudiante.Identificacion.Length != 9)
                {
                    return Json(new { success = false, mensaje = "La identificación debe tener exactamente 9 dígitos" });
                }

                // Verifica si el correo ya existe en la base de datos
                if (dalEst.ValidarCorreoDuplicado(estudiante.Email) == -1)
                {
                    return Json(new { success = false, mensaje = "Correo ya registrado, ingrese otro" });
                }

                // --- Creación del estudiante ---
                // Inserta el estudiante en la base de datos y obtiene su ID generado
                int idEstudiante = dalEst.CrearEstudiante(estudiante);

                // Validar con el ID generado
                if (idEstudiante <= 0)
                {
                    return Json(new { success = false, mensaje = "Error al registrar estudiante" });
                }

                // --- Asociación de cursos con cuatrimestres ---
                DalCursosCuatrimestres dalCursoCuatri = new DalCursosCuatrimestres();
                DalMatricula dalMat = new DalMatricula();

                // Recorrer todos los cursos seleccionados
                foreach (var idCurso in IdCursos)
                {
                    clsCursosCuatrimestrescs cursoCuatri = new clsCursosCuatrimestrescs
                    {
                        // Crea el objeto curso-cuatrimestre
                        IdCurso = idCurso,
                        IdCuatrimestre = estudiante.IdCuatrimestre
                    };

                    // Crear y devuekve el id creado CursoCuatrimestre
                    int idCursoCuatri = dalCursoCuatri.CrearCursoCuatri(cursoCuatri);

                    if (idCursoCuatri <= 0)
                    {
                        return Json(new { success = false, mensaje = "Error al asociar curso y cuatrimestre." });
                    }
                        
                    // Crear matrícula
                    clsMatricula matricula = new clsMatricula
                    {
                        IdEstudiante = idEstudiante,
                        IdCursoCuatrimestre = idCursoCuatri,
                        FechaMatricula = DateTime.Now
                    };

                    // Inserta la matrícula en la base de datos
                    int crearMatricula = dalMat.CrearMatricula(matricula);
                    if (crearMatricula <= 0)
                    {
                        return Json(new { success = false, mensaje = "Error al crear la matrícula." });
                    }
                }

                return Json(new { success = true, mensaje = "Estudiante registrado correctamente con todos los cursos seleccionados." });
            }
            catch (Exception e)
            {
                return Json(new { success = false, mensaje = "Error interno: " + e.Message });
            }
        }

        [HttpPost]
        public JsonResult ValidarIdentificacion (string Identificacion)
        {
            DalEstudientes dal = new DalEstudientes();
            int resultado = dal.ValidarIdentificacionDuplicada(Identificacion);

            bool disponible = resultado != -1;
            return Json(new { disponible = disponible });
        }

        [HttpPost]
        public JsonResult ValidarCorreo(string Email)
        {
            DalEstudientes dal = new DalEstudientes();
            int resultado = dal.ValidarCorreoDuplicado(Email);

            bool disponible = resultado != -1;
            return Json(new { disponible = disponible});
        }

        public void DropDownCursos()
        {
            DalCursos dal = new DalCursos();
            var cursos = dal.DropDownCursos();

            var combo = cursos.Select(c => new SelectListItem
            {
                Value = c.Value,
                Text = c.Text
            }).ToList();

            ViewBag.ComboCursos = combo;
        }

        public void DropDownCuatris()
        {
            List<SelectListItem> combo = new List<SelectListItem>();

            DalCuatri Model = new DalCuatri();

            combo = (from c in Model.DropDownCuatris()
                     select new SelectListItem
                     {
                         Value = c.Value,
                         Text = c.Text

                     }).ToList();

            ViewBag.ComboCuatris = combo;
        }

        // GET: Estudiantes/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Estudiantes/Edit/5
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

        // GET: Estudiantes/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Estudiantes/Delete/5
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
