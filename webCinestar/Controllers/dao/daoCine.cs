using System;
using Microsoft.Extensions.Configuration;
using webCinestar.Controllers.db;
using webCinestar.Models;

namespace webCinestar.Controllers.dao
{
    public class daoCine
    {
        private readonly IConfiguration _configuration;
        clsDB clsDB;

        public daoCine(IConfiguration configuration)
        {
            _configuration = configuration;
            string cadenaConnection = _configuration.GetConnectionString("cnCineStar");
            this.clsDB = new clsDB(cadenaConnection);
        }
        
        

        internal List<Cine> getVerCines()
        {
            clsDB.Sentencia("sp_getCines");
            return new Cine().getList(clsDB.getRegistros());
        }

        internal Cine getCine(int idCine)
        {
            clsDB.Sentencia("sp_getCine " + idCine);
            Cine Cine = new Cine();
            Cine.setRegistro(clsDB.getRegistro());
            return Cine;
        }

        internal dynamic getCineTarifas(int idCine)
        {
            
            clsDB.Sentencia("sp_getCineTarifas " + idCine);
            return new CineTarifa().getList(clsDB.getRegistros());
        }

        internal dynamic getCinePeliculas(int idCine)
        {
            clsDB.Sentencia("sp_getCinePeliculas " + idCine);
            return new CinePelicula().getList(clsDB.getRegistros());
        }

        
    }
}
