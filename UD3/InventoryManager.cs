using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI displayText;

    private List<Item> inventario = new List<Item>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventario.Add(new Item("Espada", "Arma", 150));
        inventario.Add(new Item("Poción de Vida", "Poción", 50));
        inventario.Add(new Item("Arco", "Arma", 120));
        inventario.Add(new Item("Escudo", "Armadura", 100));
        inventario.Add(new Item("Poción de Maná", "Poción", 55));
        inventario.Add(new Item("Espada larga", "Arma", 200));
        inventario.Add(new Item("Cota de malla", "Armadura", 100));
        inventario.Add(new Item("Poción de inmortalidad temporal", "Poción", 85));
        inventario.Add(new Item("Daga", "Arma", 75));
        inventario.Add(new Item("Casco", "Armadura", 100));
        inventario.Add(new Item("Piedra", "Arma", 50));
        inventario.Add(new Item("Poción Venenosa", "Poción", 80));

        MostrarInventario(inventario);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            FiltrarPociones();
        }

        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            MostrarInventario(inventario);
        }
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
           Tipos();
        }
        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            OrdenarPorValor();
        }
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            AgruparPorTipo();
        }
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            SumarArmaduras();
        }

    }

    private void MostrarInventario(IEnumerable<Item> items)
    {
        displayText.text = "";
        foreach (var item in items)
        {
            displayText.text += $"{item.ToString()}\n";
        }
    }

    public void FiltrarPociones()
    {
        var pociones = inventario.Where(i => i.Type == "Poción");
        MostrarInventario(pociones);
    }

    public void Tipos()
    {
        List<string> tiposUnicos = inventario.Select(item => item.Type).Distinct().ToList();

        displayText.text = "--- TIPOS DE OBJETOS ---\n";
        foreach (var tipo in tiposUnicos)
        {
            displayText.text += $"{tipo}\n";
        }
        
    }

    public void OrdenarPorValor()
    {
        var sorted = inventario.OrderByDescending(i => i.Value);
        MostrarInventario(sorted);
    }

    public void AgruparPorTipo()
    {
        var grupos = inventario.GroupBy(i => i.Type);
        displayText.text = "";
        foreach (var grupo in grupos)
        {
            displayText.text += $"--- {grupo.Key} ---\n";
            foreach (var item in grupo)
            {
                displayText.text += $"{item}\n";
            }
        }
    }

    public void SumarArmaduras()
    {
        int totalArmaduras = inventario.Where(item => item.Type == "Armadura").Sum(item => item.Value);
        displayText.text = "Valor total de todas las armaduras: " + totalArmaduras;
    }


}
