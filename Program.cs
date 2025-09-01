using System;
using System.Collections.Generic;

// --- Основной движок игры ---
/* 
Вам предстоит реализсать фуницию нанесения
урона для игры
Есть дна тига персонамей с определ
значениями харектеристик.
Воин: сила 5, магия О, здоровье: 100
Маг: сила 1, магия 2, зворовые 50
Есть 3 типа орумия. У арумия есть формула
урона, которая может зааисеть от характеристи
втакующего персонана.
•
Мессила, урон = сила"3
Волшебный поссс урон = магия*2 + 2
Жезл дурана: наносит случайный урон
ротивнику от О до 10 (все включительно).
сли жезлом владеет маг, то характе
мага (сила, магия) меняются мех
случайным образом.
Нувмо написать функцию InficiDamage, ноторая
= 0. API этой
нации можно придумать на свой вкус Но при
исании кода и яыборе контракте этой
функции нужно учитывать следуся
типы персонамей и оружия в будущем будут
сильно расширяться
над проектом работают не
API классая догмен быть удобным для
Нужно ревлизовать описанные выше требова
Для этого вы можете создашать любые
вополенительные методы или нлассы, а төк же как
угодно изменіть существующий код.
Стартовый код
using System;

public class GameLogic
{
    private Random random = new Random();

    public void InflictDamage(int strength, int magic, ref int health)
    {
        int damage;
        if (strength == magic)
        {
            int random = random.Next(0, 11);
            if (random % 2 == 0)
            {
                damage = strength * 2 + 2;
            }
            else
            {
                damage = magic * 2 + 2;
            }
        }
        else
        {
            damage = (strength + magic - strength % magic) * 2;
        }
        health = Math.Max(0, health - damage);
    }
}
*/

public class GameEngine
{
    private readonly ICharacterSelector _characterSelector;
    private readonly IWeaponSelector _weaponSelector;
    private readonly Random _random = new Random();

    public GameEngine(ICharacterSelector characterSelector, IWeaponSelector weaponSelector)
    {
        _characterSelector = characterSelector;
        _weaponSelector = weaponSelector;
    }

    public void InfectDamage(int strength, int magic, ref int health)
    {
        // === Приветствие и правила ===
        ShowWelcome();

        // --- Выбор персонажа ---
        Character character = _characterSelector.Select();
        Console.WriteLine($"✅ Выбран персонаж: {character.Name}\n");

        // --- Выбор оружия ---
        Weapon weapon = _weaponSelector.Select();
        Console.WriteLine($"✅ Выбрано оружие: {weapon.Name}\n");

        // --- Атака и расчёт урона ---
        int damage = character.CalculateDamage(strength, magic);
        Console.WriteLine($"💥 {character.Name} атакует с помощью {weapon.Name}!");

        // --- Нанесение урона ---
        int previousHealth = health;
        health = Math.Max(0, health - damage);

        Console.WriteLine($"\n💔 Нанесён урон: {damage}");
        Console.WriteLine($"❤️ Здоровье: {previousHealth} → {health}");
        Console.WriteLine(health == 0 ? "💀 Враг повержен!" : "🛡️ Враг продолжает сражаться!");
    }

    private void ShowWelcome()
    {
        Console.WriteLine("🔥 ДОБРО ПОЖАЛОВАТЬ В ИГРУ: 'МАГИЯ И МЕЧ'! 🔥");
        Console.WriteLine("===========================================");
        Console.WriteLine("Правила:");
        Console.WriteLine("— Выберите персонажа и оружие.");
        Console.WriteLine("— Если ничего не ввести — выбор будет случайным.");
        Console.WriteLine("— Урон зависит от типа персонажа.");
        Console.WriteLine("— Здоровье не может быть ниже 0.");
        Console.WriteLine("===========================================\n");
    }
}

// --- Абстракции ---
public interface ICharacterSelector
{
    Character Select();
}

public interface IWeaponSelector
{
    Weapon Select();
}

// --- Персонаж ---
public abstract class Character
{
    public string Name { get; }

    protected Character(string name) => Name = name;

    public abstract int CalculateDamage(int strength, int magic);
}

// --- Оружие ---
public class Weapon
{
    public string Name { get; }

    public Weapon(string name) => Name = name;
}

// --- Конкретные персонажи ---
public class Warrior : Character
{
    public Warrior() : base("Воин") { }

    public override int CalculateDamage(int strength, int magic)
    {
        int effectiveMagic = magic == 0 ? 1 : magic;
        return (strength + magic) * strength / effectiveMagic + 4;
    }
}

public class Mage : Character
{
    public Mage() : base("Маг") { }

    public override int CalculateDamage(int strength, int magic)
    {
        return magic * 2 + 2;
    }
}

public class Archer : Character
{
    public Archer() : base("Лучник") { }

    public override int CalculateDamage(int strength, int magic)
    {
        return (int)(strength * 1.5 + magic * 0.8 + 3);
    }
}

public class Knight : Character
{
    public Knight() : base("Рыцарь") { }

    public override int CalculateDamage(int strength, int magic)
    {
        return strength + (magic > 5 ? 5 : 0) + 3; // Магия слабо помогает
    }
}

// --- Конкретные оружия ---
public static class Weapons
{
    public static readonly Weapon Sword = new Weapon("Меч");
    public static readonly Weapon Axe = new Weapon("Топор");
    public static readonly Weapon Staff = new Weapon("Посох");
    public static readonly Weapon Bow = new Weapon("Лук");
}

// --- Интерактивные селекторы ---
public class ConsoleCharacterSelector : ICharacterSelector
{
    private readonly List<Character> _characters;
    private readonly Random _random;

    public ConsoleCharacterSelector()
    {
        _characters = new List<Character>
        {
            new Warrior(),
            new Mage(),
            new Archer(),
            new Knight()
        };
        _random = new Random();
    }

    public Character Select()
    {
        Console.WriteLine("🧙‍♂️ ВЫБЕРИТЕ ПЕРСОНАЖА:");
        for (int i = 0; i < _characters.Count; i++)
        {
            Console.WriteLine($"{i + 1} — {_characters[i].Name}");
        }
        Console.Write("Введите номер (или нажмите Enter для случайного): ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= _characters.Count)
        {
            return _characters[choice - 1];
        }
        else
        {
            return _characters[_random.Next(_characters.Count)];
        }
    }
}

public class ConsoleWeaponSelector : IWeaponSelector
{
    private readonly List<Weapon> _weapons;
    private readonly Random _random;

    public ConsoleWeaponSelector()
    {
        _weapons = new List<Weapon>
        {
            Weapons.Sword,
            Weapons.Axe,
            Weapons.Staff,
            Weapons.Bow
        };
        _random = new Random();
    }

    public Weapon Select()
    {
        Console.WriteLine("⚔️ ВЫБЕРИТЕ ОРУЖИЕ:");
        for (int i = 0; i < _weapons.Count; i++)
        {
            Console.WriteLine($"{i + 1} — {_weapons[i].Name}");
        }
        Console.Write("Введите номер (или нажмите Enter для случайного): ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= _weapons.Count)
        {
            return _weapons[choice - 1];
        }
        else
        {
            return _weapons[_random.Next(_weapons.Count)];
        }
    }
}

// --- Точка входа ---
class Program
{
    static void Main()
    {
        // Легко заменить селекторы в будущем (например, на AI или файл)
        var characterSelector = new ConsoleCharacterSelector();
        var weaponSelector = new ConsoleWeaponSelector();

        var game = new GameEngine(characterSelector, weaponSelector);
        int health = 100;

        game.InfectDamage(strength: 7, magic: 9, ref health);

        Console.WriteLine("\n\nНажмите любую клавишу, чтобы выйти...");
        Console.ReadKey();
    }
}