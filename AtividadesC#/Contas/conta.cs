
//class conta
//{
//    private List<Titular> titulares = new List<Titular>();

//    public conta(int numero, double saldo, int senha, int agencia, int limite)
//    {
//      Numeroconta = numero;
//      Saldo = saldo;
//      Senha = senha;
//      Agencia = agencia;
//      Limite = limite;
//    }

//    public int Numeroconta { get; }
//    public double Saldo { get; }
//    public int Senha { get; }
//    public int Agencia { get; }
//    public int Limite { get; }

//    public void AdicionarTitular(Titular titular)
//    {
//        titulares.Add(titular);
//    }

//    public void ExibirDetalhesTitular()
//    {
//        foreach (var Titular in titulares)
//        {
//            Console.WriteLine($" Nome: {Titular.NomeTitular}");
//            Console.WriteLine($" CPF: {Titular.CPF}");
//            Console.WriteLine($" Profissão: {Titular.Profissao}");
  
//        }
//    }

//    public void exibirsaldo()
//    {
//        Console.WriteLine($"saldo: {Saldo}");
//    }

//    public void exibirdetalhes()
//    {
//        Console.WriteLine($"número da conta: {Numeroconta}");
//        Console.WriteLine($"saldo: {Saldo}");
//        Console.WriteLine($"agência: {Agencia}");
//        Console.WriteLine($"limite: {Limite}");
//    }
//}