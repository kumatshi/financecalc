using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static Random random = new Random();

    // Игровые параметры
    static int playerHealth = 100;
    static int enemyHealth = 100;

    // Память ИИ (самообучение)
    static List<ActionOutcome> aiMemory = new List<ActionOutcome>();

    static void Main()
    {
        Console.WriteLine("Добро пожаловать в игру! Сражайтесь с врагом с самообучающимся ИИ.");
        Console.WriteLine("Ваши действия: [1] Атака, [2] Защита, [3] Восстановление.");

        while (playerHealth > 0 && enemyHealth > 0)
        {
            Console.WriteLine($"\nВаше здоровье: {playerHealth}, Здоровье врага: {enemyHealth}");

            int playerAction = GetPlayerAction();
            int enemyAction = GetAiAction();

            ExecuteTurn(playerAction, enemyAction);
        }

        Console.WriteLine(playerHealth > 0 ? "Вы победили!" : "Вы проиграли!");
        Console.WriteLine("Спасибо за игру!");
    }

    static int GetPlayerAction()
    {
        while (true)
        {
            Console.Write("Выберите действие (1 - Атака, 2 - Защита, 3 - Восстановление): ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int action) && action >= 1 && action <= 3)
            {
                return action;
            }
            Console.WriteLine("Неверный ввод. Попробуйте еще раз.");
        }
    }

    static int GetAiAction()
    {
        // ИИ выбирает действие на основе памяти
        if (aiMemory.Count > 0)
        {
            var bestAction = aiMemory.GroupBy(a => a.Action)
                                      .OrderByDescending(g => g.Average(a => a.SuccessRate))
                                      .FirstOrDefault()?.Key;

            if (bestAction.HasValue && random.NextDouble() < 0.8) // 80% вероятность выбора лучшего действия
            {
                return bestAction.Value;
            }
        }

        // Случайное действие, если нет данных
        return random.Next(1, 4);
    }

    static void ExecuteTurn(int playerAction, int enemyAction)
    {
        Console.WriteLine($"Вы выбрали: {ActionName(playerAction)}");
        Console.WriteLine($"Враг выбрал: {ActionName(enemyAction)}");

        int playerDamage = 0, enemyDamage = 0;

        // Логика взаимодействия
        if (playerAction == 1 && enemyAction != 2) // Атака против не-защиты
            enemyDamage = random.Next(15, 25);
        if (enemyAction == 1 && playerAction != 2) // Атака ИИ против не-защиты
            playerDamage = random.Next(15, 25);

        if (playerAction == 3) // Восстановление игрока
            playerHealth += random.Next(10, 20);
        if (enemyAction == 3) // Восстановление ИИ
            enemyHealth += random.Next(10, 20);

        // Обновляем здоровье
        playerHealth -= playerDamage;
        enemyHealth -= enemyDamage;

        Console.WriteLine(playerDamage > 0 ? $"Враг нанес вам {playerDamage} урона." : "Враг промахнулся!");
        Console.WriteLine(enemyDamage > 0 ? $"Вы нанесли врагу {enemyDamage} урона." : "Вы не нанесли урона.");

        // Память ИИ
        aiMemory.Add(new ActionOutcome
        {
            Action = enemyAction,
            SuccessRate = enemyDamage > 0 ? 1 : 0 // Успех атаки (1 = успешное действие, 0 = неудача)
        });

        // Ограничиваем здоровье
        playerHealth = Math.Min(playerHealth, 100);
        enemyHealth = Math.Min(enemyHealth, 100);
    }

    static string ActionName(int action)
    {
        return action switch
        {
            1 => "Атака",
            2 => "Защита",
            3 => "Восстановление",
            _ => "Неизвестное действие"
        };
    }

    // Класс для хранения данных об ИИ
    class ActionOutcome
    {
        public int Action { get; set; }
        public double SuccessRate { get; set; }
    }
}
