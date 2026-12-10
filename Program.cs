
Console.WriteLine(">>> КВЕСТ-КОМНАТА «ВЫХОД ЕСТЬ» <<<");

while (true)
{
    Console.Write("Как вас зовут? ");
    string name = Console.ReadLine();

    Console.Write("Введите дату и время бронирования: ");
    string date = Console.ReadLine();

    string quest = "";
    string address = ""; 
    int basePrice = 0;
    
    while (basePrice == 0)
    {
        Console.WriteLine("Выберите квест:");
        Console.WriteLine("1. Побег из лаборатории (2000 руб.)");
        Console.WriteLine("2. Тайна пиратского корабля (2500 руб.)");
        Console.WriteLine("3. Проклятие старого особняка (3000 руб.)");
        Console.Write("Ваш выбор (1-3): ");
        string number = Console.ReadLine();

        switch (number)
        {
            case "1":
                quest = "Побег из лаборатории";
                basePrice = 2000;
                address = "ул. Горького 10"; 
                break;
            case "2":
                quest = "Тайна пиратского корабля";
                basePrice = 2500;
                address = "ул. Ленина 54";   
                break;
            case "3":
                quest = "Проклятие старого особняка";
                basePrice = 3000;
                address = "ул. Гагарина 82"; 
                break;
            default:
                Console.WriteLine("Такого квеста нет, попробуйте ещё раз.");
                break;
        }
    }

    int players;
    while (true)
    {
        Console.Write("Сколько вас будет? (цена фиксирована до 6 чел., от 7 чел. доплата 300 руб.): ");
        players = int.Parse(Console.ReadLine());

        if (players >= 2 && players <= 12) 
            break;

        Console.WriteLine("Нужно число от 2 до 12. Попробуйте ещё раз.");
    }

    int extra = 0;
    if (players > 6)
    {
        extra = (players - 6) * 300;
    }

    int total = basePrice + extra;

    Console.WriteLine(">>> ВАША БРОНЬ <<<");
    Console.WriteLine($"Клиент: {name}");
    Console.WriteLine($"Дата: {date}");
    Console.WriteLine($"Квест: {quest}");
    Console.WriteLine($"Адрес: {address}"); 
    Console.WriteLine($"Участников: {players}");
    Console.WriteLine($"Сумма к оплате: {total} руб.");

    string answer = "";
    while (answer != "Да" && answer != "Нет")
    {
        Console.Write("Бронируем квест? (Да/Нет): ");
        answer = Console.ReadLine();

        switch (answer)
        {
            case "Да":
                Console.WriteLine("Квест успешно забронирован.");
                break;
            case "Нет":
                Console.WriteLine("Бронь отменена.");
                break;
            default:
                Console.WriteLine("Напишите Да или Нет.");
                break;
        }
    }

    if (answer == "Да")
    {
        Console.WriteLine(">>> ИТОГОВАЯ БРОНЬ <<<");
        Console.WriteLine($"Имя: {name}");
        Console.WriteLine($"Дата: {date}");
        Console.WriteLine($"Квест: {quest}");
        Console.WriteLine($"Адрес: {address}"); 
        Console.WriteLine($"Участников: {players}");
        Console.WriteLine($"Стоимость: {total} руб.");
        Console.WriteLine("Ждём вас за 10 минут до начала!");
        break;
    }

    Console.Write("Хотите выбрать другой квест? (Да/Нет): ");
    string retry = Console.ReadLine()!;
    if (retry != "Да")
    {
        Console.WriteLine("Всего доброго!");
        break;
    }
}