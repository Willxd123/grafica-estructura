using System.Collections.Generic;
using OpenTK.Graphics;
using System.Linq;
namespace MiProyectoOpenTK.Modelos
{
    public class Objeto : ObjetoGrafico
    {
        public Dictionary<string, Parte> Partes { get; set; } = new Dictionary<string, Parte>();
        public Color4 Color { get; set; }

        public Objeto(Dictionary<string, Parte> partes)
        {
            Partes = partes;
        }

        public Objeto() { }

        public void AddParte(string key, Parte parte)
        {
            Partes.Add(key, parte);
        }

        public void RemoveParte(string key)
        {
            Partes.Remove(key);
        }

        public Parte GetParte(string key)
        {
            return Partes[key];
        }

        public override void Dibujar()
        {
            foreach (var parte in Partes.Values)
            {
                parte.Dibujar();
            }
        }

        public override void Posicionar(Vertice posicion)
        {
            foreach (var parte in Partes.Values)
            {
                parte.Posicionar(posicion);
            }
        }

        public override void Escalar(Vertice escala)
        {
            foreach (var parte in Partes.Values)
            {
                parte.Escalar(escala);
            }
        }

        public override void Rotar(Vertice rotacion, Vertice? centro = null)
        {
            foreach (var parte in Partes.Values)
            {
                parte.Rotar(rotacion, centro);
            }
        }
        public override void Reflejar(Vertice ejes)
        {
            foreach (var parte in Partes.Values)
            {
                parte.Reflejar(ejes);
            }
        }
        public override Vertice CalcularCentro()
        {
            var vertices = Partes.Values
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
    }
}