

/*Tópicos primitivos, value vs reference, conversões, escopo, var vs tipo explícito*/

// Cheatsheet rápido
/*
Value types: int, double, bool, char, struct — armazenados na stack (cópia ao atribuir).
Reference types: string, class, array, object — armazenam referência; várias variáveis apontam pro mesmo objeto.
Conversões: implicit (int -> long), explicit/cast (double -> int), Convert.*, int.TryParse.
Escopo: variáveis válidas apenas dentro do bloco { ... }.

var x = 5; é inferência — o compilador deduz o tipo no compile time.
*/

using System;

int a = 5;
int b = a;
b = 10;
// a === 5; b == 10


double Trinta = 34;
char simples = 30;
bool ws = true;

int n = 20; double y = x;
int z = (int)3.7; //observe truncamento
int.TryParse("123", out int n);


//✅ EXEMPLO 1 - STRUCTS VS CLASSES - CRIEI CERTO
struct Ponto
{
    public int X;
    public int Y;
}
class Pontoref
{
    public int X;
    public int Y;
}

var p1 = new Ponto { X = 1, Y = 2 };
var p2 = p1;   // cópia
p2.X = 99;
// p1.X continua 1

var r1 = new PontoRef { X = 1, Y = 2};
var r2 = r1;
r2.X = 99;
// r1.X vira 99 (mesmo objeto)



// EXEMPLO 2 - MOEDA
struct MOEDA
{
    public int Dolar; // era double, pois int é para numero
    public int Euro;
}

class MOEDAref
{
    public int Dolar;
    public int Euro;
}

var d1 = new MOEDA { Dolar = 1, Euro = 1.23};
var e2 = d1;
e2.Dolar = 1;
//d1.x é 1 dolar

var r1 = new MOEDAref { Dolar = 1, Euro = 1.23};
var r2 = r1;
r2.X = 99;
// r1.X vira 99
Console.WriteLine($"{r2}");


struct Produto
{
    public int iphone;
    public int samsung;
}

class PontoRef
{
    public int iphone;
    public int samsung;
}













// Reference type
var arr1 = new int[] {1,2,3};
var arr2 = arr1;
arr2[0] = 9; 