using System.Collections.Generic;
using OpenTK.Graphics;
using System.Linq;
namespace MiProyectoOpenTK.Modelos
{
    public class Parte : ObjetoGrafico
    {
        public Dictionary<string, Cara> Caras { get; set; } = new Dictionary<string, Cara>();
        public Color4 Color { get; set; }

        public Parte() { }

        public Parte(Dictionary<string, Cara> caras)
        {
            Caras = caras;
        }

        public void AddCara(string key, Cara cara)
        {
            Caras.Add(key, cara);
        }

        public void RemoveCara(string key)
        {
            Caras.Remove(key);
        }

        public Cara GetCara(string key)
        {
            return Caras[key];
        }

        public override void Dibujar()
        {
            foreach (var cara in Caras.Values)
            {
                cara.Dibujar();
            }
        }

        public override void Posicionar(Vertice posicion)
        {
            foreach (var cara in Caras.Values)
            {
                cara.Posicionar(posicion);
            }
        }

        public override void Escalar(Vertice escala)
        {
            foreach (var cara in Caras.Values)
            {
                cara.Escalar(escala);
            }
        }

        public override void Rotar(Vertice rotacion, Vertice? centro = null)
        {
            foreach (var cara in Caras.Values)
            {
                cara.Rotar(rotacion, centro);
            }
        }
        public override void Reflejar(Vertice ejes)
        {
            foreach (var cara in Caras.Values)
            {
                cara.Reflejar(ejes);
            }
        }
        public override Vertice CalcularCentro()
        {
            var vertices = Caras.Values
                .SelectMany(cara => cara.Vertices.Values)
                .ToList();

            if (vertices.Count == 0) return new Vertice();

            return new Vertice(
                vertices.Average(v => v.X),
                vertices.Average(v => v.Y),
                vertices.Average(v => v.Z)
            );
        }
    }
}