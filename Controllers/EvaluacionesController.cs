using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Antlr.Runtime.Misc;
using Proyecto_1.DAL;
using Proyecto_1.Models;

namespace Proyecto_1.Controllers
{
    public class EvaluacionesController : Controller
    {
        // GET: Evaluaciones
        public ActionResult Index()
        {
            if (Session["DocenteId"] == null)
            {
                return RedirectToAction("Index", "Loggin");
            }
            return View();
        }

        // GET: Evaluaciones/BuscarEstudiantes (AJAX)
        [HttpGet]
        public JsonResult BuscarEstudiantes(string termino)
        {
            // Este método busca estudiantes en la base de datos según un término ingresado (por ejemplo, parte del nombre o identificación).
            try
            {
                // Si el término está vacío, nulo o tiene menos de 3 caracteres, no realiza la búsqueda.
                if (string.IsNullOrWhiteSpace(termino) || termino.Length < 3)
                {
                    return Json(new List<object>(), JsonRequestBehavior.AllowGet);
                }

                DalEstudientes dal = new DalEstudientes();

                // Ejecuta la búsqueda de estudiantes según el término recibido.
                var estudiantes = dal.BuscadorEstudiantes(termino);

                // Proyecta la lista de estudiantes para devolver solo los campos necesarios al cliente.
                var resultado = estudiantes.Select(e => new
                {
                    IdEstudiante = e.IdEstudiante,
                    Identificacion = e.Identificacion,
                    Nombre = e.Nombre,
                    Apellidos = e.Apellidos,
                    Email = e.Email,
                }).ToList();

                // Retorna la lista como JSON para ser consumida por AJAX.
                return Json(resultado, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // En caso de error, devuelve el mensaje como JSON.
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Evaluaciones/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Evaluaciones/Create
        public ActionResult Create(int idEstudiante)
        {
            // Muestra la vista para crear una nueva evaluación de un estudiante específico.

            // Verifica si la sesión del docente está activa
            if (Session["DocenteId"]== null)
            {
                return RedirectToAction("Create","Loggin");
            }

            // Se obtiene la información del estudiante y sus cursos asociados
            DalEstudientes dalEst = new DalEstudientes();
            var estudiante = dalEst.ObtenerCursosEstudiante(idEstudiante);

            if(estudiante == null)
            {
                return Json(new { success = false, mensaje = "No se encontro el curso asociado" });
            }

            // Obtiene los cursos del estudiante
            var cursos = dalEst.ObtenerCursosEstudiante(idEstudiante);
            // Envía los datos necesarios a la vista mediante ViewBag
            ViewBag.IdEstudiante = idEstudiante;
            ViewBag.Estudiante = estudiante;
            ViewBag.ComboCursos = cursos;
            return View();
        }

        // POST: Evaluaciones/Create
        [HttpPost]
        public ActionResult Create(clsEvaluaciones evaluaciones)
        {
            // Registra una nueva evaluación en la base de datos

            if (Session["DocenteId"]== null)
            {
                return RedirectToAction("Create", "Loggin");
            }

            try
            {
                //Validaciones generales 
                if (evaluaciones.IdMatricula <= 0)
                {
                    return Json(new { success = false, mensaje = "Debe seleccionar un curso" });
                }

                if (evaluaciones.Nota < 0 || evaluaciones.Nota > 10)
                {
                    return Json(new { success = false, mensaje = "La nota debe estar entre 0 y 10" });
                }

                if (!string.IsNullOrEmpty(evaluaciones.Observaciones) && evaluaciones.Observaciones.Length > 500)
                {
                    return Json(new { success = false, mensaje = "Las observaciones no pueden exceder 500 caracteres" });
                }

                if (!string.IsNullOrEmpty(evaluaciones.TipoParticipacion))
                {
                    var tiposValidos = new[] { "Alta", "Media", "Baja" };
                    if (!tiposValidos.Contains(evaluaciones.TipoParticipacion))
                    {
                        return Json(new { success = false, mensaje = "Tipo de participación no válido" });
                    }
                }

                DalEvaluaciones dalEval = new DalEvaluaciones();

                // Verifica si ya existe una evaluación para esa matrícula
                if (dalEval.ExisteEvaluacion(evaluaciones.IdMatricula))
                {
                    return Json(new { success = false, mensaje = "Ya existe una evaluación para este estudiante en este curso." });
                }

                // Verifica que la matrícula pertenezca al estudiante
                var buscar = dalEval.buscarMatriculaDEstudiante(evaluaciones.IdMatricula, evaluaciones.IdEstudiante);

                if(buscar.IdEstudiante == 0 && buscar.IdMatricula == 0)
                {
                    return Json(new { success = false, mensaje = "La matrícula no es válida para este estudiante" });
                }

                // Calcular estado automáticamente según la nota
                evaluaciones.Estado = evaluaciones.Nota >= 7 ? "Aprobado" : "Reprobado";
                evaluaciones.FechaEvaluacion = DateTime.Now;
                evaluaciones.FechaModificacion = null; 

                // Guardar evaluación
                int resultado = dalEval.CrearEvaluacion(evaluaciones);

                // Retorna respuesta JSON
                if (resultado > 0)
                {
                    return Json(new {
                        success = true,mensaje = $"Evaluación registrada correctamente. Estado: {evaluaciones.Estado}",
                        idEvaluacion =resultado, evaluacion = new
                        {
                            nota = evaluaciones.Nota,
                            estado = evaluaciones.Estado,
                            tipoParticipacion = evaluaciones.TipoParticipacion
                        }
                    });
                }
                else
                {
                    return Json(new { success = false, mensaje = "Error al guardar la evaluación" });
                }
            }
            catch (Exception e)
            {
                return Json(new { success = false, mensaje = "Error interno: " + e.Message });
            }
        }

        // GET: Evaluaciones/Edit/5
        public ActionResult Edit(int id)  
        {
            if (Session["DocenteId"] == null)
            {
                return RedirectToAction("Create", "Loggin");
            }

            DalEvaluaciones dalEval = new DalEvaluaciones();
            var evaluacion = dalEval.buacarEvaluacionID(id);

            if (evaluacion == null || evaluacion.IdEvaluacion == 0)
            {
                return Json(new { success = false, mensaje = "Información de la evaluación no encontrada" });
            }

            DalEstudientes dalEst = new DalEstudientes();
            var estudiante = dalEst.ObtenerCursosEstudiante(evaluacion.IdEstudiante);

            if (estudiante == null)
            {
                return Json(new { success = false, mensaje = "Información del estudiante no encontrada" });
            }

            var cursos = dalEst.ObtenerCursosEstudiante(evaluacion.IdEstudiante);

            ViewBag.IdEstudiante = evaluacion.IdEstudiante;
            ViewBag.Estudiante = estudiante;
            ViewBag.ComboCursos = cursos;

            return View(evaluacion);
        }

        // POST: Evaluaciones/Edit/5
        [HttpPost]
        public ActionResult Edit(clsEvaluaciones evaluaciones)
        {
            if (Session["DocenteId"] == null)
            {
                return RedirectToAction("Create", "Loggin");
            }

            try
            {
                DalEvaluaciones dalEval = new DalEvaluaciones();

                if (evaluaciones.IdMatricula <= 0)
                {
                    return Json(new { success = false, mensaje = "Debe seleccionar un curso" });
                }
                    

                if (evaluaciones.Nota < 0 || evaluaciones.Nota > 10)
                {
                    return Json(new { success = false, mensaje = "La nota debe estar entre 0 y 10" });
                }
                    

                if (!string.IsNullOrEmpty(evaluaciones.Observaciones) && evaluaciones.Observaciones.Length > 500)
                {
                    return Json(new { success = false, mensaje = "Las observaciones no pueden exceder 500 caracteres" });
                }
                   

                if (!string.IsNullOrEmpty(evaluaciones.TipoParticipacion))
                {
                    var tiposValidos = new[] { "Alta", "Media", "Baja" };
                    if (!tiposValidos.Contains(evaluaciones.TipoParticipacion))
                    {
                        return Json(new { success = false, mensaje = "Tipo de participación no válido" });
                    }
                       
                }

                if (!dalEval.ExisteEvaluacion(evaluaciones.IdMatricula))
                {
                    return Json(new { success = false, mensaje = "No existe la evaluación para este estudiante en este curso." });
                }

                var buscar = dalEval.buscarMatriculaDEstudiante(evaluaciones.IdMatricula, evaluaciones.IdEstudiante);

                if (buscar.IdEstudiante == 0 && buscar.IdMatricula == 0)
                {
                    return Json(new { success = false, mensaje = "La matrícula no es válida para este estudiante" });
                }

                // Actualiza campos antes de guardar cambios
                evaluaciones.IdMatricula = buscar.IdMatricula;
                evaluaciones.IdEstudiante = buscar.IdEstudiante;
                evaluaciones.Estado = evaluaciones.Nota >= 7 ? "Aprobado" : "Reprobado";
                evaluaciones.FechaEvaluacion = buscar.FechaMatricula;
                evaluaciones.FechaModificacion = DateTime.Now;

         
                int resultado = dalEval.EditarEvaluacion(evaluaciones);

                if (resultado > 0)
                {
                    return Json(new
                    {
                        success = true, mensaje = $"Evaluación modificada correctamente. Estado: {evaluaciones.Estado}",
                        evaluacion = new
                        {
                            idEvaluacion = evaluaciones.IdEvaluacion,
                            idEstudiante = evaluaciones.IdEstudiante,
                            nota = evaluaciones.Nota,
                            estado = evaluaciones.Estado,
                            tipoParticipacion = evaluaciones.TipoParticipacion
                        }
                    });
                }
                else
                {
                    return Json(new { success = false, mensaje = "Error al actualizar la evaluación" });
                }
            }
            catch (Exception e)
            {
                return Json(new { success = false, mensaje = "Error interno: " + e.Message });
            }

        }

        // GET: Evaluaciones/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Evaluaciones/Delete/5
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
