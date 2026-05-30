using System;
using System.Collections.Generic;
using System.Linq;

namespace _4
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("        ЛАБОРАТОРНАЯ РАБОТА №4: КЛАССЫ            ");
                Console.WriteLine("==================================================");
                Console.WriteLine("Выберите вариант (1-14) или 0 для выхода:");
                Console.WriteLine("1  - Phone (телефон)");
                Console.WriteLine("2  - Person (человек)");
                Console.WriteLine("3  - Матрица");
                Console.WriteLine("4  - Reader (читатель)");
                Console.WriteLine("5  - Tiles (кафель)");
                Console.WriteLine("6  - Children (ребёнок)");
                Console.WriteLine("7  - Куб");
                Console.WriteLine("8  - Счётчик");
                Console.WriteLine("9  - Время");
                Console.WriteLine("10 - Треугольник");
                Console.WriteLine("11 - Студент");
                Console.WriteLine("12 - Компьютерное железо");
                Console.WriteLine("13 - Бегун");
                Console.WriteLine("14 - Пирамида");
                Console.WriteLine("0  - Выход");
                Console.WriteLine("--------------------------------------------------");
                Console.Write("Ваш выбор: ");

                string input = Console.ReadLine();
                if (!int.TryParse(input, out int variant)) continue;
                if (variant == 0) break;
                if (variant < 1 || variant > 14)
                {
                    Console.WriteLine("Неверный выбор. Нажмите любую клавишу...");
                    Console.ReadKey();
                    continue;
                }

                Console.Clear();
                Random rnd = new Random();

                switch (variant)
                {
                    case 1: DemoPhone(); break;
                    case 2: DemoPerson(); break;
                    case 3: DemoMatrix(); break;
                    case 4: DemoReader(); break;
                    case 5: DemoTiles(); break;
                    case 6: DemoChildren(); break;
                    case 7: DemoCube(); break;
                    case 8: DemoCounter(); break;
                    case 9: DemoTime(); break;
                    case 10: DemoTriangle(); break;
                    case 11: DemoStudent(); break;
                    case 12: DemoHardware(); break;
                    case 13: DemoRunner(); break;
                    case 14: DemoPyramid(); break;
                }

                Console.WriteLine("\n--------------------------------------------------");
                Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
                Console.ReadKey();
            }
        }

        class Phone
        {
            public string number;
            public string model;
            public double weight;

            public Phone(string number, string model, double weight)
            {
                this.number = number;
                this.model = model;
                this.weight = weight;
            }

            public void receiveCall(string name)
            {
                Console.WriteLine($"Звонит {name}");
            }

            public string getNumber()
            {
                return number;
            }

            public void sendMessage(params string[] numbers)
            {
                Console.Write("Отправить сообщение на номера: ");
                foreach (string num in numbers)
                    Console.Write(num + " ");
                Console.WriteLine();
            }
        }

        static void DemoPhone()
        {
            Phone p1 = new Phone("+79123456789", "iPhone 13", 174.0);
            Phone p2 = new Phone("+79222334455", "Samsung S21", 189.0);
            Phone p3 = new Phone("+79331234567", "Xiaomi Mi11", 196.0);

            Console.WriteLine("Телефон 1: номер=" + p1.number + ", модель=" + p1.model + ", вес=" + p1.weight);
            Console.WriteLine("Телефон 2: номер=" + p2.number + ", модель=" + p2.model + ", вес=" + p2.weight);
            Console.WriteLine("Телефон 3: номер=" + p3.number + ", модель=" + p3.model + ", вес=" + p3.weight);

            p1.receiveCall("Иван");
            Console.WriteLine("Номер телефона 1: " + p1.getNumber());

            p2.receiveCall("Мария");
            Console.WriteLine("Номер телефона 2: " + p2.getNumber());

            p3.receiveCall("Пётр");
            Console.WriteLine("Номер телефона 3: " + p3.getNumber());

            p1.sendMessage(p2.number, p3.number);
        }

        class Person
        {
            public string fullName;
            public int age;

            public Person() { fullName = "Неизвестно"; age = 0; }
            public Person(string fullName, int age) { this.fullName = fullName; this.age = age; }

            public void move() { Console.WriteLine($"{fullName} идёт."); }
            public void talk() { Console.WriteLine($"{fullName} говорит."); }
        }

        static void DemoPerson()
        {
            Person p1 = new Person();
            Person p2 = new Person("Иванов Иван Иванович", 25);
            Console.WriteLine("Объект 1 (конструктор без параметров): " + p1.fullName + ", " + p1.age);
            Console.WriteLine("Объект 2 (с параметрами): " + p2.fullName + ", " + p2.age);
            p1.move(); p1.talk();
            p2.move(); p2.talk();
        }

        class Matrix
        {
            double[,] data;
            int rows, cols;
            public Matrix(int rows, int cols)
            {
                this.rows = rows;
                this.cols = cols;
                data = new double[rows, cols];
            }
            public void FillRandom(double min, double max, Random rnd)
            {
                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                        data[i, j] = min + rnd.NextDouble() * (max - min);
            }
            public Matrix Add(Matrix other)
            {
                if (rows != other.rows || cols != other.cols)
                    throw new Exception("Размеры матриц не совпадают");
                Matrix result = new Matrix(rows, cols);
                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                        result.data[i, j] = data[i, j] + other.data[i, j];
                return result;
            }
            public Matrix MultiplyByNumber(double num)
            {
                Matrix result = new Matrix(rows, cols);
                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                        result.data[i, j] = data[i, j] * num;
                return result;
            }
            public void Print()
            {
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                        Console.Write(data[i, j].ToString("F2") + "\t");
                    Console.WriteLine();
                }
            }
        }

        static void DemoMatrix()
        {
            Random rnd = new Random();
            Matrix m1 = new Matrix(2, 3);
            Matrix m2 = new Matrix(2, 3);
            m1.FillRandom(1, 5, rnd);
            m2.FillRandom(1, 5, rnd);
            Console.WriteLine("Матрица A:");
            m1.Print();
            Console.WriteLine("Матрица B:");
            m2.Print();
            Console.WriteLine("A + B:");
            m1.Add(m2).Print();
            Console.WriteLine("A * 2.5:");
            m1.MultiplyByNumber(2.5).Print();
        }

        class Reader
        {
            public string fio;
            public int ticketNumber;
            public string faculty;
            public string birthDate;
            public string phone;
            public void takeBook(string bookName)
            {
                Console.WriteLine($"{fio} взял книгу: {bookName}");
            }
            public void returnBook(string bookName)
            {
                Console.WriteLine($"{fio} вернул книгу: {bookName}");
            }
        }

        static void DemoReader()
        {
            Reader[] readers = new Reader[3];
            readers[0] = new Reader { fio = "Петров В.В.", ticketNumber = 123, faculty = "ФИТ", birthDate = "12.05.1990", phone = "89111234567" };
            readers[1] = new Reader { fio = "Иванова А.С.", ticketNumber = 456, faculty = "ФМФ", birthDate = "23.11.1995", phone = "89221234567" };
            readers[2] = new Reader { fio = "Сидоров П.А.", ticketNumber = 789, faculty = "ФЭУ", birthDate = "03.03.1993", phone = "89331234567" };

            Console.WriteLine("Список читателей:");
            foreach (var r in readers)
                Console.WriteLine($"{r.fio}, билет №{r.ticketNumber}, {r.faculty}, {r.birthDate}, {r.phone}");

            readers[0].takeBook("Энциклопедия");
            readers[1].takeBook("Программирование на C#");
            readers[2].returnBook("Три толстяка");
        }

        class Tiles
        {
            public string brand;
            public double size_h;
            public double size_w;
            public double price;
            public void getData()
            {
                Console.WriteLine($"Бренд: {brand}, Высота: {size_h}, Ширина: {size_w}, Цена: {price}");
            }
        }

        static void DemoTiles()
        {
            Tiles tile1 = new Tiles { brand = "Ceramica", size_h = 30, size_w = 30, price = 500 };
            Tiles tile2 = new Tiles { brand = "Italon", size_h = 45, size_w = 45, price = 1200 };
            Console.WriteLine("Плитка 1:");
            tile1.getData();
            Console.WriteLine("Плитка 2:");
            tile2.getData();
        }

        class Children
        {
            string name;
            string surname;
            int age;

            public void SetData(string name, string surname, int age)
            {
                this.name = name;
                this.surname = surname;
                this.age = age;
            }
            public void Display()
            {
                Console.WriteLine($"{surname} {name}, возраст: {age}");
            }
        }

        static void DemoChildren()
        {
            Children ch1 = new Children();
            Children ch2 = new Children();
            ch1.SetData("Анна", "Петрова", 7);
            ch2.SetData("Максим", "Иванов", 10);
            ch1.Display();
            ch2.Display();
        }

        class Cube
        {
            double side;
            public Cube(double side) { this.side = side; }
            public double FaceArea() { return side * side; }
            public double Volume() { return side * side * side; }
            public void GetState()
            {
                Console.WriteLine($"Сторона куба: {side}, площадь грани: {FaceArea()}, объём: {Volume()}");
            }
        }

        static void DemoCube()
        {
            Cube cube = new Cube(5);
            cube.GetState();
        }

        class Counter
        {
            int current;
            int min;
            int max;
            public Counter(int min, int max, int start)
            {
                this.min = min;
                this.max = max;
                current = (start >= min && start <= max) ? start : min;
            }
            public Counter() : this(0, 100, 0) { }
            public void Increment()
            {
                if (current < max) current++;
                else Console.WriteLine("Достигнут максимум!");
            }
            public void Decrement()
            {
                if (current > min) current--;
                else Console.WriteLine("Достигнут минимум!");
            }
            public int GetValue() { return current; }
        }

        static void DemoCounter()
        {
            Counter c = new Counter(0, 20, 15);
            Console.WriteLine("Начальное значение: " + c.GetValue());
            c.Increment(); Console.WriteLine("После +1: " + c.GetValue());
            c.Increment(); Console.WriteLine("После +1: " + c.GetValue());
            c.Decrement(); Console.WriteLine("После -1: " + c.GetValue());
        }

        class Time
        {
            int hour, minute, second;
            public Time(int h, int m, int s)
            {
                SetTime(h, m, s);
            }
            public void SetTime(int h, int m, int s)
            {
                if (h < 0 || h > 23) throw new ArgumentException("Часы от 0 до 23");
                if (m < 0 || m > 59) throw new ArgumentException("Минуты от 0 до 59");
                if (s < 0 || s > 59) throw new ArgumentException("Секунды от 0 до 59");
                hour = h; minute = m; second = s;
            }
            public void AddHours(int h) { hour = (hour + h) % 24; }
            public void AddMinutes(int m) { minute += m; if (minute >= 60) { hour += minute / 60; minute %= 60; hour %= 24; } }
            public void AddSeconds(int s) { second += s; if (second >= 60) { minute += second / 60; second %= 60; if (minute >= 60) { hour += minute / 60; minute %= 60; hour %= 24; } } }
            public void Show() { Console.WriteLine($"{hour:D2}:{minute:D2}:{second:D2}"); }
        }

        static void DemoTime()
        {
            try
            {
                Time t = new Time(10, 30, 45);
                Console.Write("Исходное время: "); t.Show();
                t.AddHours(2);
                Console.Write("+2 часа: "); t.Show();
                t.AddMinutes(45);
                Console.Write("+45 минут: "); t.Show();
                t.AddSeconds(30);
                Console.Write("+30 секунд: "); t.Show();
            }
            catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.Message); }
        }

        class Triangle
        {
            double a, b, c;
            public Triangle(double a, double b, double c)
            {
                if (a + b <= c || a + c <= b || b + c <= a) throw new Exception("Некорректные стороны");
                this.a = a; this.b = b; this.c = c;
            }
            public double Perimeter() { return a + b + c; }
            public double Area()
            {
                double p = Perimeter() / 2;
                return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
            }
            public (double x, double y) Centroid()
            {
                double xc = (b * b + c * c - a * a) / (2 * c);
                double yc = Math.Sqrt(b * b - xc * xc);
                double x = (0 + c + xc) / 3;
                double y = (0 + 0 + yc) / 3;
                return (x, y);
            }
            public void GetState()
            {
                Console.WriteLine($"Стороны: a={a}, b={b}, c={c}");
                Console.WriteLine($"Периметр: {Perimeter():F2}, Площадь: {Area():F2}");
                var cent = Centroid();
                Console.WriteLine($"Точка пересечения медиан: ({cent.x:F2}, {cent.y:F2})");
            }
        }

        static void DemoTriangle()
        {
            try
            {
                Triangle t = new Triangle(3, 4, 5);
                t.GetState();
            }
            catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.Message); }
        }

        class Student
        {
            public string lastName, firstName, middleName;
            public string groupNumber;
            public string faculty;
            public int course;
            public string phone;
            public void PrintGroupStudents(Student[] students, string faculty, string group)
            {
                Console.WriteLine($"Студенты факультета {faculty}, группа {group}:");
                foreach (var s in students)
                    if (s.faculty == faculty && s.groupNumber == group)
                        Console.WriteLine($"{s.lastName} {s.firstName} {s.middleName}");
            }
        }

        static void DemoStudent()
        {
            Student[] students = new Student[4];
            students[0] = new Student { lastName = "Иванов", firstName = "Иван", middleName = "Иванович", faculty = "ФИТ", groupNumber = "101", course = 1, phone = "111" };
            students[1] = new Student { lastName = "Петрова", firstName = "Анна", middleName = "Сергеевна", faculty = "ФИТ", groupNumber = "101", course = 1, phone = "222" };
            students[2] = new Student { lastName = "Сидоров", firstName = "Пётр", middleName = "Алексеевич", faculty = "ФМФ", groupNumber = "205", course = 2, phone = "333" };
            students[3] = new Student { lastName = "Кузнецова", firstName = "Елена", middleName = "Владимировна", faculty = "ФИТ", groupNumber = "102", course = 1, phone = "444" };

            students[0].PrintGroupStudents(students, "ФИТ", "101");
        }

        class Component
        {
            public string type;
            public string brand;
            public string model;
            public int power;
            public double price;
            public override string ToString()
            {
                return $"{type} {brand} {model}, мощн.{power}, цена {price}";
            }
        }

        static void DemoHardware()
        {
            List<Component> comps = new List<Component>
            {
                new Component { type="Видеокарта", brand="NVIDIA", model="RTX 3060", power=120, price=40000 },
                new Component { type="Процессор", brand="Intel", model="i5-12400", power=200, price=18000 },
                new Component { type="ОЗУ", brand="Kingston", model="16GB", power=30, price=6000 },
                new Component { type="БП", brand="Corsair", model="750W", power=150, price=12000 },
                new Component { type="Материнская плата", brand="ASUS", model="B660", power=80, price=10000 },
                new Component { type="Охлаждение", brand="CoolerMaster", model="Hyper212", power=40, price=4000 }
            };

            var mostPowerful = comps.OrderByDescending(c => c.power).First();
            var cheapest = comps.OrderBy(c => c.price).First();

            Console.WriteLine("Самый мощный компонент: " + mostPowerful);
            Console.WriteLine("Самый дешёвый компонент: " + cheapest);
        }

        class Runner
        {
            public string name;
            public double height;
            public double weight;
            public int steps;
            public int heartbeat;
            public double calories;
            public double DistanceKm()
            {
                double avgStepLen = height * 0.45;
                return steps * avgStepLen / 1000.0;
            }
        }

        static void DemoRunner()
        {
            Runner r = new Runner { name = "Алексей", height = 1.75, weight = 70, steps = 5000, heartbeat = 120, calories = 300 };
            Console.WriteLine($"Бегун {r.name}, рост {r.height} м, шагов {r.steps}");
            Console.WriteLine($"Пробежал {r.DistanceKm():F2} км");
        }

        class QuadPyramid
        {
            double a;
            double h;
            public QuadPyramid(double a, double h) { this.a = a; this.h = h; }
            public double BaseArea() { return a * a; }
            public double SurfaceArea()
            {
                double slantHeight = Math.Sqrt(h * h + (a / 2) * (a / 2));
                double lateralArea = 4 * (0.5 * a * slantHeight);
                return BaseArea() + lateralArea;
            }
            public double Volume() { return (1.0 / 3) * BaseArea() * h; }
            public void GetState()
            {
                Console.WriteLine($"Сторона основания: {a}, высота: {h}");
                Console.WriteLine($"Площадь поверхности: {SurfaceArea():F2}");
                Console.WriteLine($"Объём: {Volume():F2}");
            }
        }

        static void DemoPyramid()
        {
            QuadPyramid pyramid = new QuadPyramid(4, 6);
            pyramid.GetState();
        }
    }
}