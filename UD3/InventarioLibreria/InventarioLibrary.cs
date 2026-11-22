using System;
using System.Collections.Generic;

namespace InventarioLibrary
{
    //Enum que define el tipo de coleccionable
    public enum TipoObjeto
    {
        Moneda,//Monedas  
        Gema,//Gemas
        Vida,//Salud
        Poder//Potenciadores
    }

    //Struct con constructor que representa los datos de un coleccionable
    public struct ObjetoColeccionable
    {
        public TipoObjeto Tipo { get; }//Su tipo
        public int Valor { get; }//Su valor
        public string Nombre { get; } //Su nombre

        public ObjetoColeccionable(TipoObjeto tipo, int valor, string nombre)
        {
            //Inicializamos las propiedades del struct con los valores pasados al constructor
            Tipo = tipo;
            Valor = valor;
            Nombre = nombre;
        }
    }

    //Gestionaremos el inventario con una clase que contenga un diccionario que asocie el tipo de elemento coleccionable (CollectibleType) y su cantidad
    public class Inventario
    {
        //tipo de coleccionable y cantidad: Ejemplo: Monedas: 10, Gemas: 5, Salud: 3, Potenciadores: 2
        private Dictionary<TipoObjeto, int> _inventario = new Dictionary<TipoObjeto, int>();

        //Añadir un nuevo elemento al diccionario, si ya existe, sumamos su valor al existente
        public void Add(ObjetoColeccionable datos)
        {
            //Si el tipo ya existe en el diccionario, sumamos su valor al existente, si no, lo añadimos con su valor
            //Ejemplo, encontramos un coleccionable que son 6 monedas, si ya tenemos 10 monedas, sumamos 6 y ahora tenemos 16 monedas
            if (_inventario.ContainsKey(datos.Tipo))
            {
                _inventario[datos.Tipo] += datos.Valor;
            }
            else
            {
                _inventario[datos.Tipo] = datos.Valor;
            }
        }
        //Consumir un elemento del inventario
        public bool Consumir(TipoObjeto tipo, int cantidad)
        {
            //Si el tipo existe en el diccionario y la cantidad es suficiente, restamos la cantidad consumida y devolvemos true, si no, devolvemos false
            if (_inventario.ContainsKey(tipo) && _inventario[tipo] >= cantidad)
            {
                _inventario[tipo] -= cantidad;
                return true;
            }
            return false;

        }
        //Averiguar la cantidad de un tipo de coleccionable en el inventario
        public int GetCantidad(TipoObjeto tipo)
        {
            //Si el tipo existe en el diccionario, devolvemos su cantidad, si no, devolvemos 0
            return _inventario.TryGetValue(tipo, out int valor) ? valor : 0;
        }

        //Sobreescribimos el metodo ToString para mostrar el inventario de forma legible
        public override string ToString()
        {
            string result = "Inventario:\n";

            foreach (var item in _inventario)
            {
                result += $"{item.Key}: {item.Value}\n";
            }
            return result;
        }
    }
}
