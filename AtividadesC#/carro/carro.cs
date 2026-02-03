//class carro
//{
//    public string Modelo { get; set; }
//    public string Fabricante { get; set; }
//    private int _ano;

//    public int Ano
//    {
//        get => _ano;
//        set
//        {
//            if (value < 1960 || value > 2023)
//            {
//                Console.WriteLine("Ano errado");
//            }
//            else
//            {
//                _ano = value;
//            }
//        }
//    }
//    public string Cor { get; set; }
//    public int Placa { get; set; }
//    public string DescricaoDetalhada => $"Modelo:{Modelo} - Fabricante:{Fabricante} Ano:{Ano} - Cor:{Cor} - Placa:{Placa}";

//    public void acelerar()
//    {
//        Console.WriteLine("O carro está acelerando");
//    }
//    public void frear()
//    {
//        Console.WriteLine("o carro está freando.");
//    }

//    public void buzinar()
//    {
//        Console.WriteLine("O carro está buzinando");
//    }
//}