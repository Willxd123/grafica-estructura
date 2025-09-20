using OpenTK.Input;
using MiProyectoOpenTK.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MiProyectoOpenTK
{
    public class Controladores
    {
        // Modos de transformación
        public enum ModoTransformacion
        {
            Escenario,
            Objeto,
            Parte
        }

        private ModoTransformacion modoActual = ModoTransformacion.Escenario;
        private int objetoSeleccionado = 0;
        private int parteSeleccionada = 0;
        
        private KeyboardState estadoAnterior;
        private Escenario escenario;

        public Controladores(Escenario escenario)
        {
            this.escenario = escenario;
            this.estadoAnterior = Keyboard.GetState();
        }

        public void ProcesarInput(KeyboardState input)
        {
            // Cambiar modo con TAB
            if (input.IsKeyDown(Key.L) && !estadoAnterior.IsKeyDown(Key.Tab))
            {
                CambiarModo();
            }

            // Seleccionar objeto/parte con números 1-9
            for (int i = 1; i <= 9; i++)
            {
                Key tecla = (Key)Enum.Parse(typeof(Key), $"Number{i}");
                if (input.IsKeyDown(tecla) && !estadoAnterior.IsKeyDown(tecla))
                {
                    SeleccionarElemento(i - 1);
                }
            }

            // Controladores de posición: Q,W,E,R,T,Y
            float velocidadPosicion = 0.1f;
            if (input.IsKeyDown(Key.E)) AplicarTransformacion("posicion", new Vertice(-velocidadPosicion, 0, 0));
            if (input.IsKeyDown(Key.R)) AplicarTransformacion("posicion", new Vertice(velocidadPosicion, 0, 0));
            if (input.IsKeyDown(Key.T)) AplicarTransformacion("posicion", new Vertice(0, -velocidadPosicion, 0));
            if (input.IsKeyDown(Key.Y)) AplicarTransformacion("posicion", new Vertice(0, velocidadPosicion, 0));
            if (input.IsKeyDown(Key.U)) AplicarTransformacion("posicion", new Vertice(0, 0, -velocidadPosicion));
            if (input.IsKeyDown(Key.I)) AplicarTransformacion("posicion", new Vertice(0, 0, velocidadPosicion));

            // Controladores de rotación: A,S,D,F,G,H
            float velocidadRotacion = 2.0f;
            if (input.IsKeyDown(Key.A)) AplicarTransformacion("rotacion", new Vertice(-velocidadRotacion, 0, 0));
            if (input.IsKeyDown(Key.S)) AplicarTransformacion("rotacion", new Vertice(velocidadRotacion, 0, 0));
            if (input.IsKeyDown(Key.D)) AplicarTransformacion("rotacion", new Vertice(0, -velocidadRotacion, 0));
            if (input.IsKeyDown(Key.F)) AplicarTransformacion("rotacion", new Vertice(0, velocidadRotacion, 0));
            if (input.IsKeyDown(Key.G)) AplicarTransformacion("rotacion", new Vertice(0, 0, -velocidadRotacion));
            if (input.IsKeyDown(Key.H)) AplicarTransformacion("rotacion", new Vertice(0, 0, velocidadRotacion));

            // Controladores de escala: Z,X (más/menos)
            if (input.IsKeyDown(Key.Z)) AplicarTransformacion("escala", new Vertice(1.01f, 1.01f, 1.01f));
            if (input.IsKeyDown(Key.X)) AplicarTransformacion("escala", new Vertice(0.99f, 0.99f, 0.99f));

            // Reflexión con teclas especiales
            if (input.IsKeyDown(Key.Number0) && !estadoAnterior.IsKeyDown(Key.Number0))
            {
                AplicarTransformacion("reflexion", new Vertice(0, 1,0)); // Reflejar X
            }
             if (input.IsKeyDown(Key.K) && !estadoAnterior.IsKeyDown(Key.Number0))
            {
                AplicarTransformacion("reflexion", new Vertice(1, 0,0)); // Reflejar X
            }


            estadoAnterior = input;
        }

        private void CambiarModo()
        {
            modoActual = (ModoTransformacion)(((int)modoActual + 1) % 3);
            Console.WriteLine($"Modo cambiado a: {modoActual}");
            MostrarInfo();
        }

        private void SeleccionarElemento(int indice)
        {
            switch (modoActual)
            {
                case ModoTransformacion.Objeto:
                    var objetos = escenario.Objetos.Keys.ToList();
                    if (indice < objetos.Count)
                    {
                        objetoSeleccionado = indice;
                        Console.WriteLine($"Objeto seleccionado: {objetos[objetoSeleccionado]}");
                    }
                    break;

                case ModoTransformacion.Parte:
                    var objetosDisponibles = escenario.Objetos.Keys.ToList();
                    if (objetoSeleccionado < objetosDisponibles.Count)
                    {
                        var nombreObjeto = objetosDisponibles[objetoSeleccionado];
                        var partes = escenario.GetObjeto(nombreObjeto).Partes.Keys.ToList();
                        if (indice < partes.Count)
                        {
                            parteSeleccionada = indice;
                            Console.WriteLine($"Parte seleccionada: {partes[parteSeleccionada]} del objeto {nombreObjeto}");
                        }
                    }
                    break;
            }
        }

        private void AplicarTransformacion(string tipo, Vertice valor)
        {
            switch (modoActual)
            {
                case ModoTransformacion.Escenario:
                    AplicarAEscenario(tipo, valor);
                    break;

                case ModoTransformacion.Objeto:
                    AplicarAObjeto(tipo, valor);
                    break;

                case ModoTransformacion.Parte:
                    AplicarAParte(tipo, valor);
                    break;
            }
        }

        private void AplicarAEscenario(string tipo, Vertice valor)
        {
            switch (tipo)
            {
                case "posicion":
                    escenario.Posicionar(valor);
                    break;
                case "rotacion":
                    escenario.Rotar(valor);
                    break;
                case "escala":
                    escenario.Escalar(valor);
                    break;
                case "reflexion":
                    escenario.Reflejar(valor);
                    break;
            }
        }

        private void AplicarAObjeto(string tipo, Vertice valor)
        {
            var objetos = escenario.Objetos.Keys.ToList();
            if (objetoSeleccionado < objetos.Count)
            {
                var nombreObjeto = objetos[objetoSeleccionado];
                var objeto = escenario.GetObjeto(nombreObjeto);

                switch (tipo)
                {
                    case "posicion":
                        objeto.Posicionar(valor);
                        break;
                    case "rotacion":
                        objeto.Rotar(valor);
                        break;
                    case "escala":
                        objeto.Escalar(valor);
                        break;
                    case "reflexion":
                        objeto.Reflejar(valor);
                        break;
                }
            }
        }

        private void AplicarAParte(string tipo, Vertice valor)
        {
            var objetos = escenario.Objetos.Keys.ToList();
            if (objetoSeleccionado < objetos.Count)
            {
                var nombreObjeto = objetos[objetoSeleccionado];
                var objeto = escenario.GetObjeto(nombreObjeto);
                var partes = objeto.Partes.Keys.ToList();

                if (parteSeleccionada < partes.Count)
                {
                    var nombreParte = partes[parteSeleccionada];
                    var parte = objeto.GetParte(nombreParte);

                    switch (tipo)
                    {
                        case "posicion":
                            parte.Posicionar(valor);
                            break;
                        case "rotacion":
                            parte.Rotar(valor);
                            break;
                        case "escala":
                            parte.Escalar(valor);
                            break;
                        case "reflexion":
                            parte.Reflejar(valor);
                            break;
                    }
                }
            }
        }

        private void MostrarInfo()
        {
            Console.WriteLine($"\n=== MODO: {modoActual} ===");
            Console.WriteLine("Controles:");
            Console.WriteLine("TAB - Cambiar modo (Escenario/Objeto/Parte)");
            Console.WriteLine("1-9 - Seleccionar elemento");
            Console.WriteLine("Q/W - Posición X- / X+");
            Console.WriteLine("E/R - Posición Y- / Y+");
            Console.WriteLine("T/Y - Posición Z- / Z+");
            Console.WriteLine("A/S - Rotación X- / X+");
            Console.WriteLine("D/F - Rotación Y- / Y+");
            Console.WriteLine("G/H - Rotación Z- / Z+");
            Console.WriteLine("Z/X - Escala + / -");
            Console.WriteLine("0 - Reflejar en X");

            switch (modoActual)
            {
                case ModoTransformacion.Objeto:
                    var objetos = escenario.Objetos.Keys.ToList();
                    Console.WriteLine($"Objetos disponibles: {string.Join(", ", objetos)}");
                    if (objetos.Count > 0)
                        Console.WriteLine($"Objeto actual: {objetos[Math.Min(objetoSeleccionado, objetos.Count - 1)]}");
                    break;

                case ModoTransformacion.Parte:
                    var objetosDisp = escenario.Objetos.Keys.ToList();
                    if (objetosDisp.Count > 0 && objetoSeleccionado < objetosDisp.Count)
                    {
                        var nombreObj = objetosDisp[objetoSeleccionado];
                        var partes = escenario.GetObjeto(nombreObj).Partes.Keys.ToList();
                        Console.WriteLine($"Partes del objeto {nombreObj}: {string.Join(", ", partes)}");
                        if (partes.Count > 0)
                            Console.WriteLine($"Parte actual: {partes[Math.Min(parteSeleccionada, partes.Count - 1)]}");
                    }
                    break;
            }
            Console.WriteLine();
        }

        public void MostrarAyuda()
        {
            MostrarInfo();
        }
    }
}