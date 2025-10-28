using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Proyecto_1.Models;
using Proyecto_1.DAL;
using System.Configuration;
using System.Net.NetworkInformation;
using Newtonsoft.Json;

namespace Proyecto_1.Controllers
{
    public class LogginController : Controller
    {
        // Rutas de archivos JSON usados para la gestión de intentos y configuración
        private readonly string ruta = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/IntentosLoggin.json");
        private readonly string rutaConfig = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/LoginConfig.json");

        // GET: Loggin
        public ActionResult Index()
        {
            return View();
        }

        // GET: Loggin/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Loggin/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Loggin/Create
        [HttpPost]
        public ActionResult Create(string Usuario, string Contrasena)
        {
       
            try
            {
                // Cargar configuración desde JSON
                // El archivo LoginConfig.json contiene los parámetros:
                clsControlIntentosLoginConfig configuracion = clsControlIntentosLoginConfig.Cargar(rutaConfig);
                int maxIntentos = configuracion.MaxIntentos;
                int minutosBloqueo = configuracion.MinutosBloqueo;

                // Cargar lista de intentos desde archivo JSON
                List<clsIntentosLogin> intentos = CargarIntentos();
                clsIntentosLogin intentoUsuario = null;

                // Buscar si el usuario ya tiene intentos registrados
                foreach (var intento in intentos)
                {
                    if (intento.Usuario.Equals(Usuario, StringComparison.OrdinalIgnoreCase))
                    {
                        intentoUsuario =intento;
                        break;
                    }
                }

                // Verificar bloqueo temporal
                if (intentoUsuario != null && intentoUsuario.Bloqueado)
                {
                    if (intentoUsuario.FechaDesbloqueo.HasValue && DateTime.Now < intentoUsuario.FechaDesbloqueo.Value)
                    {
                        int minutosRestantes = (int)(intentoUsuario.FechaDesbloqueo.Value - DateTime.Now).TotalMinutes;
                        return Json(new { success = false, mensaje = $"Usuario bloqueado. Espere un tiempo", bloqueado = true });
                    }
                    else
                    {
                        // desbloquear automáticamente
                        intentoUsuario.Bloqueado = false;
                        intentoUsuario.IntentosFallidos = 0;
                        intentoUsuario.FechaDesbloqueo = null;
                        GuardarIntetonsUsuario(intentos);
                    }
                }

                // Validar si el usuario existe en BD
                DalDocentes dalD = new DalDocentes();
                var existe = dalD.datosDocenteUsuario(Usuario);
                if (existe.Usuario == null)
                {
                    return Json(new { success = false, mensaje = "Usuario no registrado." });
                }

                DalLoggin dal = new DalLoggin();
                // Validar las credenciales del usuario (usuario y contraseña)
                var credenciales = dal.ValidarCredenciales(Usuario, Contrasena);

                // Si las credenciales no son correctas, aumentar el contador de intentos fallidos
                if (credenciales == null)
                {
                    if (intentoUsuario == null)
                    {
                        intentoUsuario = new clsIntentosLogin { Usuario = Usuario, IntentosFallidos = 1, Bloqueado = false };
                        intentos.Add(intentoUsuario);
                    }
                    else
                    {
                        intentoUsuario.IntentosFallidos++;
                    }

                    // Si el número de intentos supera el máximo permitido, se bloquea temporalmente
                    if (intentoUsuario.IntentosFallidos >= maxIntentos)
                    {
                        intentoUsuario.Bloqueado = true;
                        intentoUsuario.FechaDesbloqueo = DateTime.Now.AddMinutes(minutosBloqueo);
                        GuardarIntetonsUsuario(intentos);
                        return Json(new { success = false, mensaje = "Cuenta bloqueada temporalmente.", bloqueado = true });
                    }

                    GuardarIntetonsUsuario(intentos);
                    int intentosRestantes = maxIntentos - intentoUsuario.IntentosFallidos;
                    return Json(new { success = false, mensaje = $"Contraseña incorrecta. Le quedan {intentosRestantes} intento(s).", bloqueado = false });
                }

                // Guardar el número actualizado de intentos
                if (intentoUsuario != null)
                {
                    intentoUsuario.IntentosFallidos = 0;
                    intentoUsuario.Bloqueado = false;
                    intentoUsuario.FechaDesbloqueo = null;
                    GuardarIntetonsUsuario(intentos);
                }

                // Crear variables de sesión para mantener los datos del docente autenticado
                Session["DocenteId"] = credenciales.IdDocente;
                Session["DocenteUsuario"] = credenciales.Usuario;
                Session["DocenteNombre"] = credenciales.Nombre;
                Session["DocenteApellidos"] = credenciales.Apellidos;
                Session["DocenteEmail"] = credenciales.Email;
                Session["FechaLogin"] = DateTime.Now;

                // Retornar respuesta exitosa con la redirección al módulo de estudiantes
                return Json(new { success = true, mensaje = "Bienvenido " + credenciales.Nombre, redirectUrl = Url.Action("Index", "Estudiantes") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = "Error: " + ex.Message });
            }
        }

        public List<clsIntentosLogin> CargarIntentos()
        {
            if (!System.IO.File.Exists(ruta))
            {
                // Si no existe el archivo, retornamos lista vacía
                return new List<clsIntentosLogin>();
            }

            string contenido = System.IO.File.ReadAllText(ruta);
            if (string.IsNullOrEmpty(contenido))
            {
                // Si el archivo está vacío, retornamos lista vacía
                return new List<clsIntentosLogin>();
            }

            // Si existe contenido, Se deserializa
            return JsonConvert.DeserializeObject<List<clsIntentosLogin>>(contenido);
        }

        private void GuardarIntetonsUsuario (List<clsIntentosLogin> lista)
        {
            string json = JsonConvert.SerializeObject(lista, Formatting.Indented);
            System.IO.File.WriteAllText(ruta, json);
        }

        // GET: Loggin/CerrarSesion
        public ActionResult CerrarSesion()
        {
            // Limpiar toda la sesión
            Session.Clear();
            Session.Abandon();

            // Eliminar TODAS las cookies activas
            if (Request.Cookies != null)
            {
                foreach (string cookieName in Request.Cookies.AllKeys)
                {
                    HttpCookie cookie = new HttpCookie(cookieName);
                    cookie.Expires = DateTime.Now.AddDays(-1);
                    cookie.Value = string.Empty;
                    cookie.Path = "/";
                    Response.Cookies.Add(cookie);
                }
            }

            // Redirigir al login
            return RedirectToAction("Create", "Loggin");
        }



    // GET: Loggin/Edit/5
    public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Loggin/Edit/5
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

        // GET: Loggin/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Loggin/Delete/5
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
