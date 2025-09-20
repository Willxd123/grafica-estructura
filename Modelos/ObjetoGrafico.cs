namespace MiProyectoOpenTK.Modelos
{
    public abstract class ObjetoGrafico
    {
        public abstract void Dibujar();
        public abstract void Posicionar(Vertice posicion);
        public abstract void Escalar(Vertice escala);
        public abstract void Rotar(Vertice rotacion, Vertice? centro = null);
        public abstract void Reflejar(Vertice ejes);
        
        public abstract Vertice CalcularCentro();

        public virtual void AgregarObjeto(string key, ObjetoGrafico objeto)
        {
           
           
        }
        
    }
}