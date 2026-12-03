// Вопрос из теории: ChangeName меняет объект, потому что копия ссылки
// указывает на тот же объект. ReplaceHero не меняет, потому что внутри
// метода меняется только копия ссылки, а наша переменная остаётся прежней.

// Шаг 2
int x = 5;
Console.WriteLine($"До DoubleValue: x = {x}");
DoubleValue(ref x);
Console.WriteLine($"После DoubleValue: x = {x}");

int first = 3, second = 7;
Console.WriteLine($"До Swap: first = {first}, second = {second}");
Swap(ref first, ref second);
Console.WriteLine($"После Swap: first = {first}, second = {second}");

// Шаг 3
Console.WriteLine();
if (TryDivide(10, 2, out int divResult))
    Console.WriteLine($"10 / 2 = {divResult}");
else
    Console.WriteLine("Деление не удалось");

if (TryDivide(10, 0, out divResult))
    Console.WriteLine($"10 / 0 = {divResult}");
else
    Console.WriteLine($"Деление на ноль невозможно (result = {divResult})");

if (TryDivRem(17, 5, out int quotient, out int remainder))
    Console.WriteLine($"17 / 5: частное = {quotient}, остаток = {remainder}");

if (!TryDivRem(17, 0, out quotient, out remainder))
    Console.WriteLine($"17 / 0: невозможно (частное = {quotient}, остаток = {remainder})");

// Шаг 4
Console.WriteLine();
CharacterStats stats = new CharacterStats { Health = 100, Damage = 25, Armor = 10 };
PrintStats(in stats);

// Шаг 5
Console.WriteLine();
Console.WriteLine(FormatCharacter("Наруто", 10));
Console.WriteLine(FormatCharacter("Саске", 12, characterClass: "Мститель"));
Console.WriteLine(FormatCharacter(level: 15, showStats: true, name: "Какаши"));

// Итоговая задача
Console.WriteLine();
Console.WriteLine("=== Итоговая задача ===");

CharacterStats naruto = new CharacterStats { Health = 100, Damage = 25, Armor = 10 };
int enemyHp = 80;

PrintInfo("Наруто", in naruto);
PrintInfo("Наруто", in naruto, detailed: true);

int hit = CalcDamage(naruto.Damage, 5);
Console.WriteLine($"Урон по врагу: {hit}");

TakeDamage(ref enemyHp, hit);
Console.WriteLine($"Здоровье врага: {enemyHp}");

if (TryUseSkill(30, out int effect))
    Console.WriteLine($"Умение сработало, эффект = {effect}");

if (!TryUseSkill(10, out effect))
    Console.WriteLine($"Умение не сработало, эффект = {effect}");

// Самостоятельные задания
Console.WriteLine();
Console.WriteLine("=== Самостоятельные задания ===");

string favorite1 = "Кофе";
string favorite2 = "Чай";
Console.WriteLine($"Избранное до: {favorite1}, {favorite2}");
SwapProducts(ref favorite1, ref favorite2);
Console.WriteLine($"Избранное после: {favorite1}, {favorite2}");

int cardBalance = 500;
if (TryWithdraw(cardBalance, 200, out int newBalance))
    Console.WriteLine($"Списание 200: успех, остаток = {newBalance}");

if (!TryWithdraw(cardBalance, 1000, out newBalance))
    Console.WriteLine($"Списание 1000: неуспешно, остаток = {newBalance}");

int money = 1000;
AddBonus(ref money, 10);
Console.WriteLine($"После бонуса: {money}");
Console.WriteLine($"Комиссия с 200: {CalcFee(200, 5)}");

if (TryTransfer(money, 200, out int fee))
    Console.WriteLine($"Перевод 200 прошёл, комиссия = {fee}");

if (!TryTransfer(money, 5000, out fee))
    Console.WriteLine($"Перевод 5000 не прошёл, комиссия = {fee}");

PrintBalance("Иван", money);
PrintBalance("Иван", money, currency: "руб.");

void DoubleValue(ref int number)
{
    number = number * 2;
}

// Ответ: с обычными параметрами меняются только копии, поэтому нужен ref.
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

// Ответ: Print(in int value) не компилируется, потому что in - только для чтения.
void PrintStats(in CharacterStats stats)
{
    Console.WriteLine($"HP: {stats.Health}");
    Console.WriteLine($"Урон: {stats.Damage}");
    Console.WriteLine($"Броня: {stats.Armor}");
}

string FormatCharacter(string name, int level, string characterClass = "Воин", bool showStats = false)
{
    string result = $"{name} (ур. {level}), класс: {characterClass}";
    if (showStats)
        result += ", характеристики: HP 100, Урон 25";
    return result;
}

// ref, потому что нужно изменить саму переменную здоровья.
void TakeDamage(ref int health, int amount)
{
    health -= amount;
}

// Обычные параметры и return, потому что нужен один результат.
int CalcDamage(int attack, int armor)
{
    return attack - armor;
}

// out, потому что нужно вернуть успех и величину эффекта.
bool TryUseSkill(int mana, out int effect)
{
    if (mana < 20)
    {
        effect = 0;
        return false;
    }

    effect = 15;
    return true;
}

// in, потому что характеристики только читаем. detailed необязательный.
void PrintInfo(string name, in CharacterStats stats, bool detailed = false)
{
    if (detailed)
        Console.WriteLine($"{name}: HP {stats.Health}, Урон {stats.Damage}, Броня {stats.Armor}");
    else
        Console.WriteLine($"{name}: HP {stats.Health}");
}

void SwapProducts(ref string productA, ref string productB)
{
    string temp = productA;
    productA = productB;
    productB = temp;
}

bool TryWithdraw(int balance, int amount, out int rest)
{
    if (amount > balance)
    {
        rest = balance;
        return false;
    }

    rest = balance - amount;
    return true;
}

// ref, потому что меняем саму переменную баланса.
void AddBonus(ref int balance, int percent)
{
    balance += balance * percent / 100;
}

// Обычные параметры и return, потому что нужен один результат.
int CalcFee(int amount, int percent)
{
    return amount * percent / 100;
}

// out, потому что нужно вернуть успех и комиссию.
bool TryTransfer(int balance, int amount, out int feeResult)
{
    feeResult = 0;
    int feeValue = CalcFee(amount, 5);

    if (balance < amount + feeValue)
        return false;

    feeResult = feeValue;
    return true;
}

// Необязательный параметр currency, по умолчанию рубли.
void PrintBalance(string owner, int balance, string currency = "₽")
{
    Console.WriteLine($"{owner}: {balance} {currency}");
}

struct CharacterStats
{
    public int Health;
    public int Damage;
    public int Armor;
}