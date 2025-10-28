using Proyecto_1.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Proyecto_1.DAL
{
    public class DalCursosCuatrimestres
    {
        public int CrearCursoCuatri(clsCursosCuatrimestrescs cursoCuatri)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdCurso", "@IdCuatrimestre" };
            return sistema.ExecuteScalarInt("PA_CrearCursosCuatrimestre", parametros, cursoCuatri.IdCurso, cursoCuatri.IdCuatrimestre);
        }

        public clsCursosCuatrimestrescs BuscarPorID(int Id)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Id" };

            DataTable table = sistema.GetTable("PA_BuscarCuatriCursoID", parametros, Id);

            clsCursosCuatrimestrescs cls = new clsCursosCuatrimestrescs();
            foreach (DataRow row in table.Rows)
            {
                cls.IdCursoCuatrimestre = Convert.ToInt32(row[0]);
                cls.IdCurso = Convert.ToInt32(row[1]);
                cls.IdCuatrimestre = Convert.ToInt32(row[2]);
            }
            return cls;
        }
    }
}
