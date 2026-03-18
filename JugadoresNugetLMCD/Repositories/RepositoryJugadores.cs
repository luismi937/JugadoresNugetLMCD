using JugadoresNugetLMCD.Models;
using System.Xml.Linq;

namespace JugadoresNugetLMCD.Repositories
{
    public class RepositoryJugadores
    {
        private XDocument document;

        public RepositoryJugadores()
        {
            string resourceName = "JugadoresNugetLMCD.Jugadores.xml";
            Stream stream = this.GetType().Assembly.GetManifestResourceStream(resourceName);
            this.document = XDocument.Load(stream);
        }

        public List<Jugadores> GetJugadores()
        {
            var consulta = from datos in this.document.Descendants("jugador")
                           select datos;

            List<Jugadores> jugadores = new List<Jugadores>();

            foreach (var tag in consulta)
            {
                Jugadores jugador = new Jugadores
                {
                    Numero = int.Parse(tag.Element("numero").Value),
                    Nombre = tag.Element("nombre").Value,
                    Posicion = tag.Element("posicion").Value,
                    Edad = int.Parse(tag.Element("edad").Value),
                    Imagen = tag.Element("imagen").Value
                };

                jugadores.Add(jugador);
            }

            return jugadores;
        }
    }
}
