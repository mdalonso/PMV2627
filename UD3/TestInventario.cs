using UnityEngine;
using InventarioLibrary;

public class TestInventario : MonoBehaviour
{
    Inventario miInventario = new Inventario();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ObjetoColeccionable objetoGema = new ObjetoColeccionable(TipoObjeto.Gema, 5, "Gema de Fuego");
        ObjetoColeccionable objetoMoneda = new ObjetoColeccionable(TipoObjeto.Moneda, 100, "Moneda de Oro");
        ObjetoColeccionable objetoPoder = new ObjetoColeccionable(TipoObjeto.Poder, 8, "Poder Infernal");
        ObjetoColeccionable objetoVida = new ObjetoColeccionable(TipoObjeto.Vida, 2, "Poción de Vida");
        miInventario.Add(objetoGema);
        miInventario.Add(objetoMoneda);
        miInventario.Add(objetoPoder);
        miInventario.Add(objetoVida);

        Debug.Log(miInventario.ToString());
    }

    // Update is called once per frame
    void Update()
    {

    }
}

