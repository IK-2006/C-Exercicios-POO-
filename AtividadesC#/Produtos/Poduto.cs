//using System.ComponentModel.Design;

//class Produto
//{
//    public string Nome { get; set; }
//    public string Marca { get; set; }

//    private int _estoque;
//    public int Estoque
//    {
//        get => _estoque;
//        set
//        {
//            if (value < 0)
//                Console.WriteLine("O valor inserido nao pode ser menor que 0");
//            else
//                _estoque = value;
//        }
//    }

//    private double _preco;
//    public double Preco
//    {
//        get => _preco;
//        set
//        {
//            if (value < 0)
//                    Console.WriteLine("O valor inserido nao pode ser menor que 0");
//            else
//                _preco = value;
//        }
//    }

//    public string Informacoes => $"Preço: {Preco} Estoque: {Estoque}";
//}