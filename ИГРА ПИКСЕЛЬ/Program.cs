using System;
using System.Collections.Generic;
using System.Text;

using System;
using System.Collections.Generic;
using System.Text;

bool running = true;
while (running)
{
    Console.Write("\x1b[2J\x1b[3J\x1b[H"); // стирает весь экран
    Methods.Menu();

    char s = Console.ReadKey(true).KeyChar; // Срабатывает автоматически, true = цифра не рисуется

    switch (s)
    {
        case '1':
            Console.Write("\x1b[2J\x1b[3J\x1b[H");

            break;


        case '2':
            break;

        case '3':
            break;

        case '4':
            Console.Write("\x1b[2J\x1b[3J\x1b[H"); // Стираем меню перед показом кейсов
            Methods.CasesMenu();
            Console.ReadKey(true); // Ждём нажатия любой кнопки, чтобы экран не закрылся сразу
            break;

        case '5':
            break;

        case '6':
            break;

        case '7':
            break;

        case '8':
            running = false; // Выход из игры
            break;


    }
}






