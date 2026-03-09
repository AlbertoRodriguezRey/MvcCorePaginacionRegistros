using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MvcCorePaginacionRegistros.Data;
using MvcCorePaginacionRegistros.Models;

#region VISTAS Y PROCEDIMIENTOS ALMACENADOS
//create view V_DEPARTAMENTOS_INDIVIDUAL
//as
//    select ROW_NUMBER() over (order by DEPT_NO) as POSICION
//    , DEPT_NO, DNOMBRE, LOC from DEPT
//go
//select * from V_DEPARTAMENTOS_INDIVIDUAL
//where POSICION=1
//    create procedure SP_GRUPO_DEPARTAMENTOS
//(@posicion int)
//as
//    select DEPT_NO, DNOMBRE, LOC from V_DEPARTAMENTOS_INDIVIDUAL
//    where POSICION >= @posicion and POSICION < (@posicion + 2)
//go
//exec SP_GRUPO_DEPARTAMENTOS 1
#endregion

namespace MvcCorePaginacionRegistros.Repositories
{
    public class RepositoryHospital
    {
        private HospitalContext context;

        public RepositoryHospital(HospitalContext context)
        {
            this.context = context;
        }

        public async Task<List<Departamento>> GetGrupoDepartamentosAsync(int posicion)
        {
            string sql = "SP_GRUPO_DEPARTAMENTOS @posicion";
            SqlParameter pamPosicion = new SqlParameter("@posicion", posicion);
            var consulta = this.context.Departamentos.FromSqlRaw(sql, pamPosicion);
            return await consulta.ToListAsync();
        }
    }
}
