using UnityEngine;

/// <summary>Registro encontrado entre os containers, apresentado nas legendas.</summary>
public sealed class DocumentoCarga : InteragivelCenario
{
    [SerializeField] private string titulo = "Registro de carga";
    [TextArea(2, 6)] [SerializeField] private string conteudo;
    public void Configurar(string novoTitulo, string novoConteudo)
    {
        titulo = novoTitulo;
        conteudo = novoConteudo;
    }
    public override string ObterTextoInteracao() => "[E] Ler " + titulo;
    public override void Interagir()
    {
        if (!PodeInteragir) return;
        CargaNarrativa.Atual?.MostrarLegenda(titulo + ": " + conteudo, 7f);
    }
}
