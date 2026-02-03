class Catalogo
{ 
    private List<Jogo> jogos = new List<Jogo>();    

    public void AdicionarJogo(Jogo jogo)
    {
        jogos.Add(jogo);
    }

    public void ListarJogos()
    {
        foreach (var jogo in jogos)
        {
            Console.WriteLine($"Nome: {jogo.Nome}, Gênero: {jogo.Genero}, Preço: R${jogo.Preco:F2}");
        }
    }
}