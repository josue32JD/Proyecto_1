using Antlr.Runtime.Misc;
using Proyecto_1.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Proyecto_1.DAL
{
    public class DalCursos
    {
        public int CrearCurso(clsCurso curso)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@Nombre" , "@Descripcion" , "@Activo" };
            return sistema.EXECUTENONQUERY("PA_CrearCurso", parametros, curso.Nombre, curso.Descripcion, curso.Activo);
        }

        public class Combo
        {
            public string Value { get; set; }
            public string Text { get; set; }

        }

        public List<Combo> DropDownCursos()
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] Params = { "@operacion" };

            List<Combo> Datos = new List<Combo>();

            DataTable Table = sistema.GetTable("PA_CrearComboCursos", Params, "CTE");

            foreach (DataRow Row in Table.Rows)
            {
                Combo Model = new Combo();
                Model.Value = Convert.ToString(Row[0]);
                Model.Text = Convert.ToString(Row[1]);
                Datos.Add(Model);
            }
            return Datos;
        }

        public clsCurso buacarCursoID(int Id)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Id" };

            DataTable table = sistema.GetTable("PA_BuscarCursoID", parametros, Id);

            clsCurso cls = new clsCurso();
            foreach (DataRow row in table.Rows)
            {
                cls.IdCurso = Convert.ToInt32(row[0]);
                cls.Nombre = Convert.ToString(row[1]);
                cls.Descripcion = Convert.ToString(row[2]);
                cls.Activo = Convert.ToBoolean(row[3]);
            }
            return cls;
        }
    }
}