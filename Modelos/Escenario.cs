using System.Collections.Generic;
using OpenTK.Graphics;
using System.Linq;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
namespace MiProyectoOpenTK.Modelos
{
    public class Escenario : ObjetoGrafico
    {

        public Dictionary<string, Objeto> Objetos { get; set; } = new Dictionary<string, Objeto>();
        public Color4 Color { get; set; }

        public Escenario() { }

        public Escenario(Dictionary<string, Objeto> objetos)
        {
            Objetos = objetos;
        }

        public void AddObjeto(string key, Objeto objeto)
        {
            Objetos.Add(key, objeto);
        }

        public void RemoveObjeto(string key)
        {
            Objetos.Remove(key);
        }

        public Objeto GetObjeto(string key)
        {
            return Objetos[key];
        }

        public override void Dibujar()
        {
            foreach (var objeto in Objetos.Values)
            {
                objeto.Dibujar();
            }
        }

        public override void Posicionar(Vertice posicion)
        {
            foreach (var objeto in Objetos.Values)
            {
                objeto.Posicionar(posicion);
            }
        }


        public override void Escalar(Vertice escala)
        {
            foreach (var objeto in Objetos.Values)
            {
                objeto.Escalar(escala);
            }
        }

        public override void Rotar(Vertice rotacion, Vertice? centro = null)
        {
            foreach (var objeto in Objetos.Values)
            {
                objeto.Rotar(rotacion, centro);
            }
        }
        public override void Reflejar(Vertice ejes)
        {
            foreach (var objeto in Objetos.Values)
            {
                objeto.Reflejar(ejes);
            }
        }
        public override Vertice CalcularCentro()
        {
            var vertices = Objetos.Values
                .SelectMany(objeto => objeto.Partes.Values)
                .SelectMany(parte => parte.Caras.Values)
                .SelectMany(cara => cara.Vertices.Values)
                .ToList();

            if (vertices.Count == 0) return new Vertice();

            return new Vertice(
                vertices.Average(v => v.X),
                vertices.Average(v => v.Y),
                vertices.Average(v => v.Z)
            );
        }

        public override void AgregarObjeto(string key, ObjetoGrafico objeto)
        {
            if (objeto is Objeto obj)
            {
                AddObjeto(key, obj);
            }
        }
    }
}