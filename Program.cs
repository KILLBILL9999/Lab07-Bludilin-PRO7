// ===== Вопрос из теории =====
// ChangeName меняет объект снаружи, потому что в метод передаётся копия ссылки,
// а она указывает на тот же самый объект. Меняем объект через копию - меняется он сам.
// ReplaceHero не заменяет объект снаружи, потому что внутри метода меняется только
// копия ссылки: она начинает указывать на новый объект, а наша переменная - нет.

// ===== Шаг 2: DoubleValue и Swap =====
int x = 5;
Console.WriteLine($"До DoubleValue: x = {x}");
DoubleValue(ref x);
Console.WriteLine($"После DoubleValue: x = {x}");

int first = 3, second = 7;
Console.WriteLine($"До Swap: first = {first}, second = {second}");
Swap(ref first, ref second);
Console.WriteLine($"После Swap: first = {first}, second = {second}");

// ===== Шаг 3: TryDivide =====
Console.WriteLine();
if (TryDivide(10, 2, out int divResult))
    Console.WriteLine($"10 / 2 = {divResult}");
else
    Console.WriteLine("Деление не удалось");

if (TryDivide(10, 0, out divResult))
    Console.WriteLine($"10 / 0 = {divResult}");
else
    Console.WriteLine($"Деление на ноль невозможно (result = {divResult})");

// ===== Шаг 3: частное и остаток =====
if (TryDivRem(17, 5, out int quotient, out int remainder))
    Console.WriteLine($"17 / 5: частное = {quotient}, остаток = {remainder}");

if (!TryDivRem(17, 0, out quotient, out remainder))
    Console.WriteLine($"17 / 0: невозможно (частное = {quotient}, остаток = {remainder})");

// ===== Шаг 4: in =====
Console.WriteLine();
CharacterStats stats = new CharacterStats { Health = 100, Damage = 25, Armor = 10 };
PrintStats(in stats);

// ===== Шаг 5: необязательные параметры и именованные аргументы =====
Console.WriteLine();
// 1) минимальный набор аргументов
Console.WriteLine(FormatCharacter("Наруто", 10));
// 2) один именованный аргумент
Console.WriteLine(FormatCharacter("Саске", 12, characterClass: "Мститель"));
// 3) другой порядок через имена параметров
Console.WriteLine(FormatCharacter(level: 15, showStats: true, name: "Какаши"));

void DoubleValue(ref int number)
{
    number = number * 2;
}

// Ответ: с обычными параметрами метод меняет только копии чисел, а сами
// переменные остаются прежними. Чтобы поменять именно их, нужен ref.
void Swap(ref int a, ref int b)
{
    int temp = a;
    a = b;
    b = temp;
}

bool TryDivide(int a, int b, out int result)
{
    if (b == 0)
    {
        result = 0;
        return false;
    }

    result = a / b;
    return true;
}

// out, потому что метод сам записывает два результата, а до вызова
// в переменных ничего не нужно. bool сообщает, получилось ли деление.
bool TryDivRem(int dividend, int divisor, out int quotient, out int remainder)
{
    if (divisor == 0)
    {
        quotient = 0;
        remainder = 0;
        return false;
    }

    quotient = dividend / divisor;
    remainder = dividend % divisor;
    return true;
}

// Ответ на вопрос из теории: Print(in int value) { value = 10; } не компилируется,
// потому что in значит "только читать". Компилятор не даёт менять такой параметр.
// in выбран, потому что структуру нужно только вывести, а копировать её не хочется.
void PrintStats(in CharacterStats stats)
{
    Console.WriteLine($"HP: {stats.Health}");
    Console.WriteLine($"Урон: {stats.Damage}");
    Console.WriteLine($"Броня: {stats.Armor}");
}

// name и level обязательные, остальные необязательные (стоят после обязательных).
string FormatCharacter(string name, int level, string characterClass = "Воин", bool showStats = false)
{
    string result = $"{name} (ур. {level}), класс: {characterClass}";
    if (showStats)
        result += ", характеристики: HP 100, Урон 25";
    return result;
}

struct CharacterStats
{
    public int Health;
    public int Damage;
    public int Armor;
}