using System;
string subject = "Программирование";

foreach (char letter in subject)
{
 Console.WriteLine(letter);
}

Console.WriteLine($"Всего букв: {subject.Length}");


int[] grades = { 4, 5, 3, 5, 4 };
int sum = 0;

foreach (int grade in grades)
{
 Console.WriteLine(grade);
 sum += grade;
}

Console.WriteLine($"Сумма оценок: {sum}");
Console.WriteLine($"Средний балл: {(double)sum / grades.Length}");


string[] students = { "Аня", "Ярослав", "Вика" };
int count = 0;

foreach (string student in students)
{
 Console.WriteLine(student);
 count++;
}

Console.WriteLine($"Всего учеников: {count}");


int[] points = { 10, 20, 15 };

for (int i = 0; i < points.Length; i++)
{
 points[i] = points[i] + 5;
}

foreach (int point in points)
{
 Console.WriteLine(point);
}


string[] students2 = { "Аня", "Борис", "Вика" };
int number = 1;

foreach (string student in students2)
{
 Console.WriteLine($"{number}. {student}");
 number++;
}


// Самостоятельная задача А

int[] numbersA = { 3, 8, 1, 6, 4 };
int sumA = 0;

foreach (int a in numbersA)
{
 Console.WriteLine(a);
 sumA += a;
}

Console.WriteLine($"Сумма: {sumA}");


// Самостоятельная задача Г

int[] gradesG = { 4, 5, 3, 5, 4, 2 };
int max = gradesG[0];

foreach (int g in gradesG)
{
 if (g > max)
 {
 max = g;
 }
}

Console.WriteLine($"Наибольшая оценка: {max}");


// Индивидуальный вариант 1

int[] temps = { 12, 15, 14, 10, 9, 13, 16 };
int sumTemp = 0;

foreach (int t in temps)
{
 sumTemp += t;
}

double averageTemp = (double)sumTemp / temps.Length;

Console.WriteLine($"Средняя температура за неделю: {averageTemp}");


// Индивидуальный вариант 2

string[] members = { "Олег", "Мария", "Денис", "Ирина" };
int num = 1;

foreach (string member in members)
{
 Console.WriteLine($"{num}. {member}");
 num++;
}