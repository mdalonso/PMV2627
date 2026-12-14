using UnityEngine;
using System.Collections;

public class BlinkEffect : MonoBehaviour
{
    Renderer _renderizador;

    void Awake()
    {
        _renderizador = GetComponent<Renderer>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Blink());
    }

    IEnumerator Blink()
    {
        int contador = 0;
        while (true)
        {
            _renderizador.enabled = !_renderizador.enabled;
            if (_renderizador.enabled) contador++;
            yield return new WaitForSeconds(0.5f);
            if (contador >= 10) yield break;
        }
    }
   
  
}
