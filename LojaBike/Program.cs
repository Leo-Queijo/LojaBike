using LojaBike;

Console.WriteLine("*****************SISTEMA DA LOJA DE BIKE ELETRICA **********************");
Console.WriteLine();

//INSTANCIAR OBJETO DA CLASSE BIKE

Bike bike = new Bike();

Console.Write("Modelo Bike:");
bike.Modelo = Console.ReadLine();

Console.Write("Capacidade da Bateria: ");
bike.Bateria = double.Parse(Console.ReadLine());

Console.Write("Peso do Ciclista:");
bike.PesoCiclista = Convert.ToDouble(Console.ReadLine());

Console.Write("Quantidade de Cargas Estimadas por Mês:");
bike.RecargaMes = int.Parse(Console.ReadLine());


//EXIBIR NA TELA O RESULTADO

Console.WriteLine("\n ------RELATÓRIO DE DESEMPENHO DA BIKE");
Console.WriteLine($"Nome Bicicleta: {bike.Modelo.ToUpper()}");
Console.WriteLine($"Autonomia Estimada: ^{bike.CalcularAutonomia():F1}Km por Carga");
Console.WriteLine($"Consumo Mensal: ^{bike.CalcularConsumoMensal():F2}KWH");
Console.WriteLine($"Calculo Mensal: ^{bike.CalcularCustoMensal():N2}");
Console.WriteLine($"A bike é Econômica: ^{bike.ModeloEconomico()}");