using Newtonsoft.Json;
using System.IO;
using MiProyectoOpenTK.Modelos;

namespace MiProyectoOpenTK.Utilidades
{
    public static class Serializador
    {
        public static void SerializarObjeto(Objeto objeto, string nombreArchivo)
        {
            string json = JsonConvert.SerializeObject(objeto, Formatting.Indented);
            File.WriteAllText($"ObjetosSerializados/{nombreArchivo}.json", json);
        }
        
        
        public static Objeto DeserializarObjeto(string nombreArchivo)
        {
            string json = File.ReadAllText($"ObjetosSerializados/{nombreArchivo}.json");
            return JsonConvert.DeserializeObject<Objeto>(json) ?? new Objeto();
        }
    }
}