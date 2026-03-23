using webCinestar.Controllers.db;
using webCinestar.Models;

namespace webCinestar.Controllers.dao
{
    public class daoPelicula
    {
        private readonly IConfiguration _configuration;
        clsDB clsDB;

        public daoPelicula(IConfiguration configuration)
        {
            _configuration = configuration;
            string cadenaConnection = _configuration.GetConnectionString("cnCineStar");
            this.clsDB = new clsDB(cadenaConnection);
        }

        internal Pelicula getVerPelicula(int idPelicula)
        {
            clsDB.Sentencia("sp_getPelicula " + idPelicula);
            return new Pelicula( clsDB.getRegistro() );
        }

        internal List<Pelicula> getVerPeliculas(int id)
        {
            clsDB.Sentencia("sp_getPeliculas " + id);
            return new Pelicula().getList(clsDB.getRegistros());
        }
    }
}
