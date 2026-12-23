using System.Text.RegularExpressions;

bool f = true;

while (f)
{
    Console.Write("Выберите желаемое задание\n1 - задание№1\n2 - задание№2\n3 - задание№3\n4 - задание№4\n5 - задание№5\n6 - задание№6\n0 - выход\nЗадание: ");
    int.TryParse(Console.ReadLine(), out int choice);
    switch (choice)
    {
        case 1:
            {
                Console.WriteLine("Вы выбрали перечень заданий из текстового файла");
                Console.WriteLine("1-ое задание");
                Console.WriteLine("Введите номер телефона (9 цифр с учетом оператора)\nШаблон для ввода номера: 375-**-***-****");
                string s = Console.ReadLine();
                Regex reg = new Regex(@"^375-\d{2}-\d{3}-\d{4}$");

                if (reg.IsMatch(s))
                {
                    Console.WriteLine($"Ваш номер: {s}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("2-ое задание");
                Console.WriteLine("Введите ваш регистрационного номера автомобиля");
                string s1 = Console.ReadLine();
                Regex reg1 = new Regex(@"^\d{4} \w{2}-(7|8)$");

                if (reg1.IsMatch(s1))
                {
                    Console.WriteLine($"Ваш номер: {s1}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("3-ее задание");
                Console.WriteLine("Введите дату в формате: дд.мм.гггг");
                string s2 = Console.ReadLine();
                Regex reg2 = new Regex(@"^\d{2}\.\d{2}\.\d{4}$");
                
                if (reg2.IsMatch(s2))
                {
                    Console.WriteLine($"Ваша дата: {s2}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("4-ое задание");
                Console.WriteLine("Введите время в формате: чч:мм");
                string s3 = Console.ReadLine();
                Regex reg3 = new Regex(@"^\d{2}\:\d{2}$");

                if (reg3.IsMatch(s3))
                {
                    Console.WriteLine($"Ваше время: {s3}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("5-ое задание");
                Console.WriteLine("Введите целое число(со знаком или без)");
                string s4 = Console.ReadLine();
                Regex reg4 = new Regex(@"^[+-]?\d+$");

                if (reg4.IsMatch(s4))
                {
                    Console.WriteLine($"Ваше число: {s4}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("6-ое задание");
                Console.WriteLine("Введите вещественное число(со знаком и без, с дробной частью и без, с целой частью и без)");
                string s5 = Console.ReadLine();
                Regex reg5 = new Regex(@"^[+-]?(?:\d+(?:\.\d*)?|\.\d+)$");

                if (reg5.IsMatch(s5))
                {
                    Console.WriteLine($"Ваше число: {s5}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                /*
                Вопрос: ЧЕМ ОТЛИЧАЮТСЯ МЕТОДЫ IsMach, Match, Matches?  (найти несколько отличительных признаков)
                Ответ:
                
                IsMach - возвращает true. Сравнивает строку с регуляркой.
                Match - возвращает объект класса Match - один найденыный первый фрагмен текста, совпавших с шаблоном
                Matches - возвращает объект класса MathCollection - коллекцию всех фрагментов заданной строки, совпавших с шаблоном. Он многократно запускает Match

                Вопрос: Какой метод удаляет из строки заданный шаблон текста?
                Ответ: Метод Replace(1-ый параметр откуда, после шаблон регулярки, после "". : первый параметр — входная строка, второй — шаблон регулярного выражения, третий — строка замены. Возвращает новую строку.
                 */

                break;
            }

        case 2:
            {
                Console.WriteLine("Вы выбрали 2-ое задание");
                Console.WriteLine("1 регулярное выражение\nВведите свой почтовый адресс РБ");

                string s1 = "";
                string line1;

                while(!string.IsNullOrEmpty(line1 = Console.ReadLine()))
                {
                    s1 += line1 + "\n";
                }
                s1 = s1.Trim();

                Regex reg1 = new Regex(
                   @"^[a-яА-ЯёЁ]{1,25}\, [a-яА-ЯёЁ]{1,16}\, [a-яА-ЯёЁ]{1,25}$\n" 
                 + @"^ул\. [a-яА-ЯёЁ]{1,25}\, д\. \d{1,1000}\, (?:корп\. \d{1,100}\,)?кв\. \d{1,1000}$\n"
                 + @"^[a-яА-ЯёЁ]{1,25}$\n"
                 + @"(?:^[a-яА-ЯёЁ]{1,25}$\n)?" 
                 + @"(?:^[a-яА-ЯёЁ]{1,25}$\n)?" 
                 + @"^\d{6}$", RegexOptions.Multiline);

                if (reg1.IsMatch(s1))
                {
                    Console.WriteLine($"Ваш адресс: {s1}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("2 регулярное выражение\nВведите электронный адресс");
                string s2 = Console.ReadLine();
                Regex reg2 = new Regex(@"^\w+@(gmail|email|yandex|yahoo)\.(com|ru)$", RegexOptions.IgnoreCase);

                if (reg2.IsMatch(s2))
                {
                    Console.WriteLine($"Ваш электронный адресс: {s2}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("3 регулярное выражение\nВведите гос. номер авто РБ");
                string s3 = Console.ReadLine();
                Regex reg3 = new Regex(@"^\d{4} \w{2}-[0-8]$");

                if (reg3.IsMatch(s3))
                {
                    Console.WriteLine($"Ваш номер: {s3}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("4 регулярное выражение\nВведите дату в полном формате");
                string s4 = Console.ReadLine();
                Regex reg4 = new Regex(@"^\d{1,2} день\ - \d{1,2} месяц\ - \d{0,4} год$");

                if (reg4.IsMatch(s4))
                {
                    Console.WriteLine($"Ваша дата: {s4}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("5 регулярное выражение\nВведите время в полном формате");
                string s5 = Console.ReadLine();
                Regex reg5 = new Regex(@"^\d{2}часов\:\d{2}минут\:\d{2}секунд$");

                if (reg5.IsMatch(s5))
                {
                    Console.WriteLine($"Ваше время: {s5}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("6 регулярное выражение\nВведите логин");
                string s6 = Console.ReadLine();
                Regex reg6 = new Regex(@"^[А-ЯЁ][а-яё]{2,30} [А-ЯЁ]{1}\. [А-ЯЁ]{1}\.$");

                if (reg6.IsMatch(s6))
                {
                    Console.WriteLine($"Ваш логин: {s6}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("7 регулярное выражение\nВведите пароль");
                string s7 = Console.ReadLine();
                Regex reg7 = new Regex(@"^[A-Z][A-Za-z0-1]{8,}$");

                if (reg7.IsMatch(s7))
                {
                    Console.WriteLine($"Ваш пароль: {s7}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("8 регулярное выражение\nВведите личный номер паспорта");
                string s8 = Console.ReadLine();
                Regex reg8 = new Regex(@"^\d{7}(A|B|C|H|K|E|M){1}\d{3}(PB|BA|BI){1}[0-9]{1}$");

                if (reg8.IsMatch(s8))
                {
                    Console.WriteLine($"Ваш номер: {s8}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("9 регулярное выражение\nВведите номер любого моб. оператора");
                string s9 = Console.ReadLine();
                Regex reg9 = new Regex(@"^\+375 (29|44|25|33){1} \d{3} \d{4}$");

                if (reg9.IsMatch(s9))
                {
                    Console.WriteLine($"Ваш номер оператора: {s9}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("10 регулярное выражение\nВведите номер телефона");
                string s10 = Console.ReadLine();
                Regex reg10 = new Regex(@"^\+?(375|80){1} \((29|44|25|33){1}\) \d{3}-\d{4}$");

                if (reg10.IsMatch(s10))
                {
                    Console.WriteLine($"Ваш номер телефона: {s10}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("11 регулярное выражение\nВведите цену товара ($, руб, byn)");
                string s11 = Console.ReadLine();
                Regex reg11 = new Regex(@"^\d+(\.\d{1,5})? ?(\$|руб|byn){1}$", RegexOptions.IgnoreCase);

                if (reg11.IsMatch(s11))
                {
                    Console.WriteLine($"Цена товара: {s11}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("12 регулярное выражение\nВведите IP-адрес");
                string s12 = Console.ReadLine();
                Regex reg12 = new Regex(@"^((25[0-5]|2[0-4]\d|1\d\d|[1-9]\d|\d)\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]\d|\d)\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]\d|\d)\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]\d|\d)|[0-9A-F]{1,4}\:[0-9A-F]{1,4}\:[0-9A-F]{1,4}\:[0-9A-F]{1,4}\:[0-9A-F]{1,4}\:[0-9A-F]{1,4}\:[0-9A-F]{1,4}\:[0-9A-F]{1,4})$");

                if (reg12.IsMatch(s12))
                {
                    Console.WriteLine($"Ваш IP-адрес: {s12}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("13 регулярное выражение\nВведите правильный html тег");
                string s13 = Console.ReadLine();
                Regex reg13 = new Regex(@"^<[^>]+>$");

                if (reg13.IsMatch(s13))
                {
                    Console.WriteLine($"Ваш html тег: {s13}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("14 регулярное выражение\nВведите URL-адрес");
                string s14 = Console.ReadLine();
                Regex reg14 = new Regex(@"^https?://(www\.)?[a-zA-Z0-9-]+\.[a-zA-Z]{2,}(/[\w\-\./?%&=]*)?$");

                if (reg14.IsMatch(s14))
                {
                    Console.WriteLine($"Ваш URL-адрес: {s14}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("15 регулярное выражение\nВведите номер банковской карты");
                string s15 = Console.ReadLine();
                Regex reg15 = new Regex(@"^\d{4}-?\d{4}-?\d{4}-?\d{4}$");

                if (reg15.IsMatch(s15))
                {
                    Console.WriteLine($"Номер карты: {s15}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("16 регулярное выражение\nВведите логин с вариантами");
                string s16 = Console.ReadLine();
                Regex reg16 = new Regex(@"^[А-ЯЁ][а-яё]{2,30} [А-ЯЁ]{1}\. [А-ЯЁ]{1}\.$");

                if (reg16.IsMatch(s16))
                {
                    Console.WriteLine($"Ваш логин: {s16}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("17 регулярное выражение\nВведите пароль с вариантами");
                string s17 = Console.ReadLine();
                Regex reg17 = new Regex(@"^[A-Z][A-Za-z0-1]{8,}$");

                if (reg17.IsMatch(s17))
                {
                    Console.WriteLine($"Ваш пароль: {s17}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("18 регулярное выражение\nВведите размер одежды(европейский)");
                string s18 = Console.ReadLine();
                Regex reg18 = new Regex(@"^EU ?(32|34|36|38|40|42|44|46|48|50|52|54|56)$");

                if (reg18.IsMatch(s18))
                {
                    Console.WriteLine($"Ваш размер одежды: {s18}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("19 регулярное выражение\nВведите размер одежды и обуви в русском варианте");
                string s19 = Console.ReadLine();
                Regex reg19 = new Regex(@"^(одежда: (32|34|36|38|40|42|44|46|48|50|52)\, обувь: (35|36|37|38|39|40)|одежда: (44|46|48|50|52|54|56)\, обувь: (39|40|41|42|43|44|45|46))$", RegexOptions.IgnoreCase);

                if (reg19.IsMatch(s19))
                {
                    Console.WriteLine($"Результат размер: {s19}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                Console.WriteLine("20 регулярное выражение\nВведите штрих-код");
                string s20 = Console.ReadLine();
                Regex reg20 = new Regex(@"^\d{3}-?\d{4}-?\d{5}-?\d{1}$");

                if (reg20.IsMatch(s20))
                {
                    Console.WriteLine($"Ваш штрих-код: {s20}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                break;
            }

        case 3:
            {
                Console.WriteLine("Вы выбрали 3-ее задание");

                Console.WriteLine("Введите ваш регистрационного номера автомобиля");
                string s1 = Console.ReadLine();
                Regex reg1 = new Regex(@"^\d{4} \w{2}-(1|2|3|4|5|6|7|8)$");

                if (reg1.IsMatch(s1))
                {
                    Console.WriteLine($"Ваш номер: {s1}");
                }
                else
                {
                    Console.WriteLine("Что-то пошло не так");
                }

                break;
            }

        case 4:
            {
                Console.WriteLine("Вы выбрали 4-ое задание");

                string text = "Информационная система безопасности зафиксировала подозрительную активность на главном коммутаторе. Легитимный корпоративный сервер (производства Cisco) отправляет пакеты со своего постоянного глобального адреса 00:1A:2B:3C:4D:5E (бит U/L равен 0). Однако в этот же момент сетевой сканер обнаружил в сегменте устройство-двойник, чей MAC-адрес был изменен злоумышленником вручную на 02:1A:2B:3C:4D:5E. Обратите внимание: второй символ изменился с 0 на 2 (в двоичном виде это выставило бит U/L в значение 1, что прямо указывает на локально администрируемый адрес). Одновременно с этим зафиксирован резкий всплеск сетевого флуда. Неизвестный хост рассылает широковещательные запросы на адрес FF:FF:FF:FF:FF:FF, чтобы забить таблицу коммутации. Параллельно сетевой плеер в комнате отдыха транслирует потоковое видео, используя групповой Multicast-адрес 01:00:5E:00:00:01 (здесь первый байт заканчивается на единицу, что включает бит I/G для массовой рассылки). Администратору необходимо срочно заблокировать порт нарушителя.";

                Regex r1 = new Regex(@"\b[0-9A-F]{2}\:[0-9A-F]{2}\:[0-9A-F]{2}\:[0-9A-F]{2}\:[0-9A-F]{2}\:[0-9A-F]{2}\b");
                MatchCollection match = r1.Matches(text);
                foreach(Match x in match)
                {
                    Console.WriteLine(x.ToString());
                }

                break;
            }
        case 5:
            {
                Console.WriteLine("Вы выбрали 5-ое задание");

                string text = "Сотрудники ГАИ зафиксировали несколько нарушений на трассе М1. \r\nВ 14:30 был остановлен автомобиль с номером 1234 AB-7, превысивший скорость. \r\nЧуть позже в кювет съехал внедорожник 5678 CE-1. \r\nТакже в сводку попал грузовик 9012 IK-5 и такси 3456 OP-3. \r\n\r\nВнимание, розыск! Угнан автомобиль 7777 XX-3. \r\nТакже в базе числятся недействительные номера: 1233 AB-7 (слишком мало цифр), \r\n1234 AB-7 (слишком много цифр), 1234 A-7 (одна буква вместо двух) \r\nи 1234 AB-8 (несуществующий регион 8). \r\n\r\nПо ошибке в протокол записали номер 1111 АБ-2 (использованы кириллические буквы). \r\nПросьба проверить машину 8888 MP-7.";
                Regex reg1 = new Regex(@"(?<numbers>\d{4}) (?<letters>\w{2})-(?<region>[0-8])");

                MatchCollection main = reg1.Matches(text);

                int count = 0;
                foreach(Match x in main)
                {
                    if(x.Length != 0)
                    {
                        Console.WriteLine("\ntheMatch: {0}", x.ToString());
                        Console.WriteLine("numbers: {0}", x.Groups["numbers"]);
                        Console.WriteLine("lettrs: {0}", x.Groups["letters"]);
                        Console.WriteLine("region: {0}", x.Groups["region"]);
                        count++;    
                    }
                }
                Console.WriteLine($"Всего номеров: {count}");

                break;
            }

        case 0:
            {
                Console.WriteLine("Выход из программы");
                f = false;
                break;
            }

        default:
            {
                Console.WriteLine("Такого значения нету\nПопробуйте еще раз");
                break;
            }
    }
}
