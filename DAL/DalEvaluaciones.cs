using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Proyecto_1.Models;

namespace Proyecto_1.DAL
{
    public class DalEvaluaciones
    {
        public int CrearEvaluacion (clsEvaluaciones evaluaciones)
        {
            //Se puede cambiar de metodo ;)
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdMatricula", "@Nota", "@TipoParticipacion", 
                "@Observaciones", "@Estado", "@FechaEvaluacion","@FechaModificacion"};
            return sistema.ExecuteScalarInt("Pa_CrearEvaluacion", parametros, evaluaciones.IdMatricula,
                evaluaciones.Nota, evaluaciones.TipoParticipacion, evaluaciones.Observaciones, evaluaciones.Estado,
                evaluaciones.FechaEvaluacion, evaluaciones.FechaModificacion);
        }

        public clsEvaluaciones buacarEvaluacionID(int Id)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Id" };

            DataTable table = sistema.GetTable("PA_BuscarPorIDEvaluaciones", parametros, Id);

            clsEvaluaciones cls = new clsEvaluaciones();
            foreach (DataRow row in table.Rows)
            {
                cls.IdEvaluacion = Convert.ToInt32(row[0]);
                cls.Nota = Convert.ToDecimal(row[1]);
                cls.TipoParticipacion = Convert.ToString(row[2]);
                cls.Observaciones = Convert.ToString(row[3]);
                cls.Estado = Convert.ToString(row[4]);
                cls.FechaEvaluacion = Convert.ToDateTime(row[5]);
                cls.FechaModificacion = row[6] != DBNull.Value ? Convert.ToDateTime(row[6]) : (DateTime?)null;
                cls.IdMatricula = Convert.ToInt32(row[7]);
                cls.IdEstudiante = Convert.ToInt32(row[8]); 
            }
            return cls;
        }

        public clsMatricula buscarMatriculaDEstudiante (int idMatricula, int idestudiante)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Id", "@IdEstudiante" };

            DataTable table = sistema.GetTable("PA_BuscarMatriculaIdEstudiante", parametros, idMatricula, idestudiante);

            clsMatricula cls = new clsMatricula();
            foreach (DataRow row in table.Rows)
            {
                cls.IdMatricula = Convert.ToInt32(row[0]);
                cls.IdEstudiante = Convert.ToInt32(row[1]);
                cls.IdCursoCuatrimestre = Convert.ToInt32(row[2]);
                cls.FechaMatricula = Convert.ToDateTime(row[3]);

            }
            return cls;
        }

        public bool ExisteEvaluacion(int idMatricula)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdMatricula" };

            DataTable tabla = sistema.GetTable("PA_ValidarMatricula", parametros, idMatricula);

            if (tabla != null && tabla.Rows.Count > 0)
            {
                return Convert.ToInt32(tabla.Rows[0][0]) > 0;
            }

            return false;
        }

        //Metodo para editar la evaluación
        public int EditarEvaluacion(clsEvaluaciones editar)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] param = { "@IdEvaluacion", "@IdMatricula", "@Nota", "@TipoParticipacion", "@Observaciones", "@Estado", "@FechaEvaluacion", "@FechaModificacion" };
            return sistema.EXECUTENONQUERY("PA_EditarEvaluacion", param, editar.IdEvaluacion,editar.IdMatricula,
               editar.Nota, editar.TipoParticipacion, editar.Observaciones, editar.Estado,editar.FechaEvaluacion
              , editar.FechaModificacion);
        }
    }
}

