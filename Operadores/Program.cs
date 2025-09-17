int a, b, c, media, resultado;

Console.WriteLine("Digite sua primeira nota");
a = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Digite sua segunda nota");
b = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Digite sua terceira nota");
c = Convert.ToInt16(Console.ReadLine());

media = a + b + c;

resultado = media / 3;

Console.WriteLine($"Sua média foi igual a {resultado}");





double celsius, Fahrenheit;


Console.WriteLine("Escreva quantos graus celcius esta fazendo");
celsius = Convert.ToInt16(Console.ReadLine());

Fahrenheit = (celsius * 9 / 5) + 32;

Console.WriteLine($"Seu resultado em Fahrenheit é {Fahrenheit}");





int lado1, area;

Console.WriteLine("Fale o lado do quadrado");
lado1 = Convert.ToInt16(Console.ReadLine());

area = lado1 * lado1;

Console.WriteLine($"Sua area é igual a {area}");



//desisti de escrever aqui ja :)

double bah, altura, r;

Console.WriteLine("Fala a base do triangulo favo");
bah = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("fala a altura do triangulo favo");
altura = Convert.ToInt16(Console.ReadLine());

r = (bah * altura) / 2;

Console.WriteLine($"o resultas dessa bomba é {r}");




const double PI = 3.14159;
double raio, con;

Console.WriteLine("fale o raio de um circulo");
raio = Convert.ToInt16(Console.ReadLine());

con = (PI * raio * raio);

Console.WriteLine($"a area desse circulo é {con}");





double largura, rargura, resus;

Console.WriteLine("fale a largura de um retangulo");
largura = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("fale a altura de um retangulo");
rargura = Convert.ToInt16(Console.ReadLine());

resus = largura + rargura;

Console.WriteLine($"o resultas é {resus}");
