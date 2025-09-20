using System;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using MiProyectoOpenTK.Modelos;
using MiProyectoOpenTK.Utilidades;
using MiProyectoOpenTK.Objetos;

namespace MiProyectoOpenTK
{
    class Game : GameWindow
    {
        private Escenario escenario = new Escenario();
        private Controladores controles = null!; // Inicializada en OnLoad

        public Game(int width, int height, string title) : base(width, height, GraphicsMode.Default, title)
        {
        }

        // Inicialización: se ejecuta una vez al crear la ventana
        protected override void OnLoad(EventArgs e)
        {
            GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
            GL.Enable(EnableCap.DepthTest);
            escenario = new Escenario();

            string nombrePC1 = "MiComputadora1";
            var objetoPC1 = new Computadora();
            objetoPC1.Posicionar(new Vertice(-2, 0, 0));
            Serializador.SerializarObjeto(objetoPC1, nombrePC1);


            var pc1Cargada = Serializador.DeserializarObjeto(nombrePC1);
            escenario.AddObjeto("pc1", pc1Cargada);


            /* var pc2Cargada = Serializador.DeserializarObjeto(nombrePC1);
            pc2Cargada.Posicionar(new Vertice(4, 0, 0)); 
            escenario.AddObjeto("pc2", pc2Cargada);*/

            controles = new Controladores(escenario);
            controles.MostrarAyuda(); // Mostrar controles en consola
            base.OnLoad(e);
            
            
        }

        // Renderizado: dibuja en pantalla cada frame
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            // Configurar vista 3D
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();
            var perspective = Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, Width / (float)Height, 0.1f, 100.0f);
            GL.LoadMatrix(ref perspective);

            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();
            GL.Translate(0.0, 0.0, -8.0);


            escenario.Dibujar();

            SwapBuffers();
            base.OnRenderFrame(e);
        }

        // Actualización: procesa lógica del juego cada frame
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            var input = Keyboard.GetState();

            if (input.IsKeyDown(Key.Escape))
            {
                Exit();
            }

            // Procesar controles con el sistema de controles
            controles.ProcesarInput(input);

            base.OnUpdateFrame(e);
        }

        // Redimensionado: ajusta viewport cuando cambia el tamaño de ventana
        protected override void OnResize(EventArgs e)
        {
            GL.Viewport(0, 0, Width, Height);
            base.OnResize(e);
        }
    }
}