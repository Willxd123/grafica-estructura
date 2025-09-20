using System;
using System.Collections.Generic;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK;
using System.Linq;
namespace MiProyectoOpenTK.Modelos
{
    
    public class Cara : ObjetoGrafico
    {
        public Dictionary<string, Vertice> Vertices { get; set; } = new Dictionary<string, Vertice>();
        public Vertice Centro { get; set; } = new Vertice();
        public Color4 Color { get; set; }

        // Propiedades para las transformaciones
        private Vertice _posicion = new Vertice(0, 0, 0);
        private Vertice _escala = new Vertice(1, 1, 1);
        private Vertice _rotacion = new Vertice(0, 0, 0);
        private Vertice _centroRotacion = new Vertice(0, 0, 0);
        private Vertice _reflexion = new Vertice(0, 0, 0);

        public Cara() { }

        public Cara(Dictionary<string, Vertice> vertices, Color4 color)
        {
            Vertices = vertices;
            Color = color;
        }

        public void AddVertice(string key, Vertice vertice)
        {
            Vertices.Add(key, vertice);
        }

        public void RemoveVertice(string key)
        {
            Vertices.Remove(key);
        }

        public Vertice GetVertice(string key)
        {
            return Vertices[key];
        }

        public override void Dibujar()
        {
            GL.PushMatrix();

            Vector3 centroVector = new Vector3(_centroRotacion.X, _centroRotacion.Y, _centroRotacion.Z);
            Vector3 posicionVector = new Vector3(_posicion.X, _posicion.Y, _posicion.Z);

            var matrizTransformacion =
                Matrix4.CreateTranslation(posicionVector) *
                Matrix4.CreateTranslation(centroVector) *
                Matrix4.CreateRotationY(MathHelper.DegreesToRadians(_rotacion.X)) *
                Matrix4.CreateRotationX(MathHelper.DegreesToRadians(-_rotacion.Y)) *
                Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(-_rotacion.Z)) *
                Matrix4.CreateScale(_escala.X * (_reflexion.X != 0 ? -1 : 1),
                                   _escala.Y * (_reflexion.Y != 0 ? -1 : 1),
                                   _escala.Z * (_reflexion.Z != 0 ? -1 : 1)) *
                Matrix4.CreateTranslation(-centroVector);

            // Aplicar la matriz de transformación
            GL.MultMatrix(ref matrizTransformacion);

            // Dibujar la cara
            GL.Begin(PrimitiveType.Polygon);
            GL.Color4(Color);
            foreach (var vertice in Vertices.Values)
            {
                GL.Vertex3(vertice.X, vertice.Y, vertice.Z);
            }
            GL.End();

            GL.PopMatrix();
        }

        public override void Posicionar(Vertice posicion)
        {
            _posicion.X += posicion.X;
            _posicion.Y += posicion.Y;
            _posicion.Z += posicion.Z;
        }

        public override void Escalar(Vertice escala)
        {
            _escala.X *= escala.X;
            _escala.Y *= escala.Y;
            _escala.Z *= escala.Z;
        }

        public override void Rotar(Vertice rotacion, Vertice? centro = null)
        {
            _rotacion.X += rotacion.X;
            _rotacion.Y += rotacion.Y;
            _rotacion.Z += rotacion.Z;

            if (centro != null)
            {
                _centroRotacion.X = centro.X;
                _centroRotacion.Y = centro.Y;
                _centroRotacion.Z = centro.Z;
            }
        }

        public override void Reflejar(Vertice ejes)
        {
            if (ejes.X != 0) _reflexion.X = _reflexion.X == 0 ? 1 : 0;
            if (ejes.Y != 0) _reflexion.Y = _reflexion.Y == 0 ? 1 : 0;
            if (ejes.Z != 0) _reflexion.Z = _reflexion.Z == 0 ? 1 : 0;
        }

        public override Vertice CalcularCentro()
        {
            if (Vertices.Count == 0) return new Vertice();

            return new Vertice(
                Vertices.Values.Average(v => v.X),
                Vertices.Values.Average(v => v.Y),
                Vertices.Values.Average(v => v.Z)
            );
        }
    }
}