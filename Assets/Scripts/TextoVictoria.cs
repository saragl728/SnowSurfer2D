using UnityEngine;
using TMPro;

public class TextoVictoria : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI texto;

    /// <summary>
    /// Lista de mensajes que pueden aparecer
    /// </summary>
    string[] mensajesVictoria = { "Eso es todo, amigos.", "Eres la monda.", "Se ha quedado buena tarde.", "Shuuuu...", "Un pin pa' ti." };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int indice = Random.Range(0, mensajesVictoria.Length);  //posición aleatoria del array
        texto.text = mensajesVictoria[indice];  //cambia el contenido del texto
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
