using OpenTK.Graphics;

namespace MiProyectoOpenTK.Modelos
{
    public class U : Objeto
    {
        public U()
        {
            CrearFormaU();
        }

        private void CrearFormaU()
        {
            // Columna izquierda - vertical, lado izquierdo
            var parteIzquierda = new Parte();
            CrearPrisma(parteIzquierda, new Vertice(-0.75f, 0.5f, 0f), new Vertice(0.5f, 2f, 0.5f), Color4.Red);
            AddParte("izquierda", parteIzquierda);

            // Columna derecha - vertical, lado derecho  
            var parteDerecha = new Parte();
            CrearPrisma(parteDerecha, new Vertice(0.75f, 0.5f, 0f), new Vertice(0.5f, 2f, 0.5f), Color4.Blue);
            AddParte("derecha", parteDerecha);

            // Base horizontal - conecta las columnas en la parte inferior
            var parteBase = new Parte();
            CrearPrisma(parteBase, new Vertice(0f, -0.75f, 0f), new Vertice(2f, 0.5f, 0.5f), Color4.Green);
            AddParte("base", parteBase);
        }

        private void CrearPrisma(Parte parte, Vertice centro, Vertice tamano, Color4 color)
        {
            float x = centro.X, y = centro.Y, z = centro.Z;
            float w = tamano.X / 2, h = tamano.Y / 2, d = tamano.Z / 2;

            // Cara frontal
            var caraFrontal = new Cara();
            caraFrontal.AddVertice("v1", new Vertice(-w, -h, d));
            caraFrontal.AddVertice("v2", new Vertice(w, -h, d));
            caraFrontal.AddVertice("v3", new Vertice(w, h, d));
            caraFrontal.AddVertice("v4", new Vertice(-w, h, d));
            caraFrontal.Color = color;
            caraFrontal.Posicionar(centro); // Posicionar relativo al centro
            parte.AddCara("frontal", caraFrontal);

            // Cara trasera
            var caraTrasera = new Cara();
            caraTrasera.AddVertice("v1", new Vertice(-w, -h, -d));
            caraTrasera.AddVertice("v2", new Vertice(-w, h, -d));
            caraTrasera.AddVertice("v3", new Vertice(w, h, -d));
            caraTrasera.AddVertice("v4", new Vertice(w, -h, -d));
            caraTrasera.Color = new Color4(color.R * 0.8f, color.G * 0.8f, color.B * 0.8f, color.A);
            caraTrasera.Posicionar(centro);
            parte.AddCara("trasera", caraTrasera);

            // Cara superior
            var caraSuperior = new Cara();
            caraSuperior.AddVertice("v1", new Vertice(-w, h, -d));
            caraSuperior.AddVertice("v2", new Vertice(-w, h, d));
            caraSuperior.AddVertice("v3", new Vertice(w, h, d));
            caraSuperior.AddVertice("v4", new Vertice(w, h, -d));
            caraSuperior.Color = new Color4(color.R * 0.7f, color.G * 0.7f, color.B * 0.7f, color.A);
            caraSuperior.Posicionar(centro);
            parte.AddCara("superior", caraSuperior);

            // Cara inferior
            var caraInferior = new Cara();
            caraInferior.AddVertice("v1", new Vertice(-w, -h, -d));
            caraInferior.AddVertice("v2", new Vertice(w, -h, -d));
            caraInferior.AddVertice("v3", new Vertice(w, -h, d));
            caraInferior.AddVertice("v4", new Vertice(-w, -h, d));
            caraInferior.Color = new Color4(color.R * 0.9f, color.G * 0.9f, color.B * 0.9f, color.A);
            caraInferior.Posicionar(centro);
            parte.AddCara("inferior", caraInferior);

            // Cara derecha
            var caraDerecha = new Cara();
            caraDerecha.AddVertice("v1", new Vertice(w, -h, -d));
            caraDerecha.AddVertice("v2", new Vertice(w, h, -d));
            caraDerecha.AddVertice("v3", new Vertice(w, h, d));
            caraDerecha.AddVertice("v4", new Vertice(w, -h, d));
            caraDerecha.Color = new Color4(color.R * 0.6f, color.G * 0.6f, color.B * 0.6f, color.A);
            caraDerecha.Posicionar(centro);
            parte.AddCara("derecha", caraDerecha);

            // Cara izquierda
            var caraIzquierda = new Cara();
            caraIzquierda.AddVertice("v1", new Vertice(-w, -h, -d));
            caraIzquierda.AddVertice("v2", new Vertice(-w, -h, d));
            caraIzquierda.AddVertice("v3", new Vertice(-w, h, d));
            caraIzquierda.AddVertice("v4", new Vertice(-w, h, -d));
            caraIzquierda.Color = new Color4(color.R * 0.5f, color.G * 0.5f, color.B * 0.5f, color.A);
            caraIzquierda.Posicionar(centro);
            parte.AddCara("izquierda", caraIzquierda);
        }
    }
}