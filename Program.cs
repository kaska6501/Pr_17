//*******************************************************************************************************************
//* Практическая_17                                                                                                 *
//* Выполнила: Абдурахманова Х.Р., группа 2ИСП                                                                      *
//* Задание: Политическая организация страны. Наследование                                                          *
//*******************************************************************************************************************
using System;

namespace Pr_17
{
    internal class Program
    {
        abstract class Politic //класс 
        {
            internal string countryName; //название страны
            internal string name; //название социального клапана
            internal string group; //партия
            internal uint populationThen; //количество последователей на момент публикации
            internal uint populationNow; //количество последователей сейчас
            internal bool vote; //проголосовал ли пользователь за эту партию

            public Politic()
            {
                Console.WriteLine("Это конструктор абстрактного класса.");
            }

            public abstract void PrintInfo(); //абстрактный метод для вывода информации

            //индивидуальные методы 
            protected long Difference() //расчет разницы
            {
                return Math.Abs((long)populationThen - (long)populationNow);
            }

            protected double DifferenceInPercentages(uint biggest) //расчет разницы в процентах
            {
                double differenceinpercentages = (Difference() * 100) / biggest;
                return Math.Round(differenceinpercentages, 2);
            }

            public virtual string ShortSummary() //виртуальный метод
            {
                return $"{group} | {populationThen} -> {populationNow}";
            }

            ~Politic() //деструктор
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Сработал деструктор родительского класса.");
                Console.ForegroundColor = ConsoleColor.Blue;
            }
        }

        class Media : Politic //наследник
        {
            internal string magazineName; //название газеты
            internal ushort publicationDate; //дата публикации материала

            public Media() : base()
            {
                base.countryName = "Лалаленд";
                base.name = "СМИ";
                base.group = "Дарки";
                base.populationThen = 100;
                base.populationNow = 35;
                base.vote = true;
                publicationDate = 1990;
                magazineName = "ПроПолитику";

            }

            ~Media()
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Сработал деструктор наследника.");
                Console.ForegroundColor = ConsoleColor.Blue;
            }

            protected int GetAge() //индивидуальный метод наследника
            {
                int currentYear = DateTime.Now.Year;
                return currentYear - publicationDate;
            }

            public override void PrintInfo() //реализация абстрактного метода в наследнике
            {
                Console.WriteLine($"В {publicationDate} году в стране {countryName} в газете {magazineName} " +
                    $"была опубликована компрометирующая статья о партии {group}. Количество жителей страны, проголосовавших за эту партию в {publicationDate - 1} году " +
                    $"составляло {populationThen} человек. В этом году количество проголосовавших составляет {populationNow} человек. С момента публикации прошло {GetAge()} лет.");
                if (populationThen == 0 && populationNow == 0)
                    Console.WriteLine("Видимо, и без статьи партия была никому неинтересна((");
                else if (populationThen > populationNow)
                    Console.WriteLine($"Это меньше, чем в {publicationDate - 1} на {Difference()} " +
                $"человек - кол-во проголосовавших уменьшилось на {DifferenceInPercentages(populationThen)}%.");
                else if (populationThen < populationNow)
                    Console.WriteLine($"Это больше, чем в {publicationDate - 1} на {Difference()} " +
                $"человек - кол-во проголосовавших увеличилось на {DifferenceInPercentages(populationNow)}%.");
                else Console.WriteLine("Ничего не изменилось(");
            }

            //метод для изменения данных
            public void InputInfo(string nameOfCountry, string nameOfValve, string groupName,
                uint firstPopulation, uint secondPopulation, ushort dateOfPublication, string nameOfMagazine, bool yesOrNo)
            {
                countryName = nameOfCountry;
                name = nameOfValve;
                group = groupName;
                populationThen = firstPopulation;
                populationNow = secondPopulation;
                publicationDate = dateOfPublication;
                magazineName = nameOfMagazine;
                vote = yesOrNo;
            }
            public override string ShortSummary() //переопределение метода
            {
                return base.ShortSummary() + $" | За {GetAge()} лет! | ";
            }
        }

        static void HandleError(Exception ex) //вывод сообщения об ошибке
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ошибка: " + ex.Message);
            Console.ForegroundColor = ConsoleColor.Blue;
        }

        static void FormatErrorMessage() //вывод сообщения об ошибке при вводе значения если формат значения не соответсвует требуемуму
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("\tПрограмма не поняла что вы написали, придется использовать базовое значение: ");
            Console.ForegroundColor = ConsoleColor.Blue;
        }

        static string StringInput(string str, string defaultInput) // метод для корректного ввода строки
        {
            if (String.IsNullOrWhiteSpace(str))
            {
                FormatErrorMessage();
                Console.WriteLine(defaultInput);
                return defaultInput;
            }
            else return str;
        }

        static void Main(string[] args)
        {
            try
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("Здравствуйте! ");
                string repeatAnswer = "";
                ushort dateOfPublication;
                uint firstPopulation;
                uint secondPopulation;
                bool yesOrNo;
                do
                {
                    Media firstTry = new Media(); //обьект с базовыми значениями
                    //пользователь вводит данные
                    Console.WriteLine("Пожалуйста, введите данные: ");
                    Console.Write("\tНазвание страны: ");
                    string nameOfCountry = StringInput(Console.ReadLine(), firstTry.countryName);
                    Console.Write("\tНазвание социального клапана: ");
                    string nameOfValve = StringInput(Console.ReadLine(), firstTry.name);
                    Console.Write("\tНазвание СМИ, в котором была опубликована статья: ");
                    string nameOfMagazine = StringInput(Console.ReadLine(), firstTry.magazineName);
                    Console.Write("\tНазвание партии: ");
                    string groupName = StringInput(Console.ReadLine(), firstTry.group);
                    Console.Write("\tГод публикации: ");
                    ushort defaultInput = firstTry.publicationDate;
                    if (!UInt16.TryParse(Console.ReadLine(), out dateOfPublication) || dateOfPublication > 2026 || dateOfPublication < 1970)
                    {
                        FormatErrorMessage();
                        dateOfPublication = defaultInput;
                        Console.WriteLine(dateOfPublication);
                    }
                    uint defaultUint = firstTry.populationThen;
                    Console.Write("\tКоличество проголосовавших до публикации статьи: ");
                    if (!UInt32.TryParse(Console.ReadLine(), out firstPopulation))
                    {
                        FormatErrorMessage();
                        firstPopulation = defaultUint;
                        Console.WriteLine(firstPopulation);
                    }
                    defaultUint = firstTry.populationNow;
                    Console.Write("\tКоличество проголосовавших на последних выборах: ");
                    if (!UInt32.TryParse(Console.ReadLine(), out secondPopulation))
                    {
                        FormatErrorMessage();
                        secondPopulation = defaultUint;
                        Console.WriteLine(secondPopulation);
                    }
                    Console.Write("\tВы проголосовали за эту партию? Введите да/нет: ");
                    string defaultBool = "да";
                    string voteInput = StringInput(Console.ReadLine(), defaultBool);
                    voteInput = voteInput.ToLower();
                    if ((voteInput != "да") && (voteInput != "нет"))
                    {
                        FormatErrorMessage();
                        voteInput = defaultBool;
                    }
                    if (voteInput == "да")
                    {
                        yesOrNo = true;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\tПравильный выбор!");
                        Console.ForegroundColor = ConsoleColor.Blue;
                    }
                    else
                    {
                        yesOrNo = false;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\tАй-ай-ай!");
                        Console.ForegroundColor = ConsoleColor.Blue;
                    }

                    firstTry.InputInfo(nameOfCountry, nameOfValve, groupName,
                    firstPopulation, secondPopulation, dateOfPublication, nameOfMagazine, yesOrNo);//обновляем поля
                    firstTry.PrintInfo(); //вывод информации
                    Console.WriteLine($"Короче говоря: {firstTry.ShortSummary()}");
                    Console.WriteLine("Введите 'да' если хотите повторить программу, иначе - 'нет'. "); //многократное выполнение программы
                    repeatAnswer = Console.ReadLine();
                    repeatAnswer = repeatAnswer.ToLower();
                    while ((repeatAnswer != "да") && (repeatAnswer != "нет"))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Неподходящее значение!");
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write("Попробуйте еще раз: ");
                        repeatAnswer = Console.ReadLine();
                        repeatAnswer = repeatAnswer.ToLower();
                    }
                    if (repeatAnswer == "нет") Console.Write("До свидания! Нажмите любую клавишу, чтобы выйти из программы.");
                    else if (repeatAnswer == "да") Console.Clear();
                }
                while (repeatAnswer == "да");
                Console.ReadKey();
            }
            //ошибки
            catch (FormatException fex)
            {
                HandleError(fex);
            }
            catch (StackOverflowException sofex)
            {
                HandleError(sofex);
            }
            catch (IndexOutOfRangeException ioorex)
            {
                HandleError(ioorex);
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
        }
    }
}
