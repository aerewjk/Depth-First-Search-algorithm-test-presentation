using System.ComponentModel;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace labinyth_graph_test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            int[,] map =
            {
                {0, 1, 0, 0, 0, 0, 0, 0, 0},
                {0, 1, 0, 1, 1, 1, 0, 1, 0},
                {0, 1, 0, 0, 0, 1, 0, 1, 0},
                {0, 0, 0, 1, 1, 1, 0, 1, 1},
                {0, 1, 1, 1, 0, 0, 0, 1, 0},
                {0, 0, 0, 1, 0, 1, 0, 1, 0},
                {0, 1, 1, 1, 0, 1, 0, 1, 0},
                {0, 1, 0, 1, 0, 1, 1, 1, 0},
                {0, 0, 0, 1, 0, 0, 0, 0, 0},
            }; // представляет собой карту. Можно добавлять новые объекты, главное, чтобы длина всех строк и высота всех столбцов была между собой равна (т.е. карта должна представлять собой прямоугольник или квадрат
                //0 - свободная клетка, 1 - стена
            int[] finishPosition = [2, 7]; //Задать координату сыра (отсчет ведется от 0;0)
            int[] startPosition = [0, 0];

            int[] mapsize = GetMapLength(map); //Получение данных о размерах массива
            //Получаем длину и ширину массива
            int ySize = mapsize[0]; 
            int xSize = mapsize[1];
            //Console.WriteLine($"Length = {xSize}"); 
            //Console.WriteLine($"Height = {ySize}");
            bool[,] visited = new bool[ySize, xSize ]; //Создание дополнительного массива, в нем хранятся уже посещенные клетки
            char[,] charsMap = new char[ySize, xSize];//Создание массива, в котором в форме символов хранятся все объекты
            bool isFounded = false; //Флаг, контролирует, найден ли сыр

            CopyVisibleMap();
            ShowVisibleMap(startPosition[0], startPosition[1]);
            Console.WriteLine("Press Enter to start search >>");
            Console.ReadLine();
            Console.Clear();
            if (map[startPosition[1], startPosition[0]] != 1)
            {
                Explore(startPosition[0], startPosition[1]);
            }
            else { Console.WriteLine("Mouse cant start in the wall"); }

                Console.ReadLine();

            void Explore(int x, int y)
            {
                visited[y, x] = true;
                
                Console.SetCursorPosition(0, 0);

                ShowVisibleMap(x, y);
                if (x == finishPosition[0] && y == finishPosition[1]) { Console.WriteLine("Cheese has been founded!"); isFounded = true; return; } //Если находит сыр, то останавливает проход по лабиринту

                Thread.Sleep(350);
                
                if (x >= 0 && x <= xSize-1 && y-1 >= 0 && y-1 <= ySize-1 && !isFounded)//ВВЕРХ
                {
                    if (!visited[y-1, x])
                    {
                        if (map[y-1, x] != 1)
                        {
                            Explore(x, y-1);
                            
                        }
                    }
                } //ВВЕРХ

                if (x+1 >= 0 && x+1 <= xSize - 1 && y >= 0 && y <= ySize - 1 && !isFounded) //ВПРАВО
                {
                    if (!visited[y, x+1])
                    {
                        if (map[y, x+1] != 1)
                        {
                            Explore(x+1, y);
                        }
                    }
                } //ВПРАВО

                if (x >= 0 && x <= xSize - 1 && y+1 >= 0 && y+1 <= ySize - 1 && !isFounded) //ВНИЗ
                {
                    if (!visited[y+1, x])
                    {
                        if (map[y+1, x] != 1)
                        {
                            Explore(x, y+1);
                        }
                    }
                } //ВНИЗ

                if (x-1 >= 0 && x-1 <= xSize - 1 && y >= 0 && y <= ySize - 1 && !isFounded) //ВЛЕВО
                {
                    if (!visited[y, x-1])
                    {
                        if (map[y, x-1] != 1)
                        {
                            Explore(x-1, y);
                        }
                    }
                } //ВЛЕВО
            } //Основная функция. Рекурсивно запускается и проходит по матрице
            int[] GetMapLength(int[,] map)
            {
                int rows = map.GetLength(0);
                int columns = map.GetLength(1);
                return [rows, columns];
            } //Получает длину и ширину карты для настройки
            void CopyVisibleMap()
            {
                for (int i = 0; i < map.GetLength(0); i++)
                {
                    for (int j = 0; j < map.GetLength(1); j++)
                    {
                        charsMap[i, j] = Convert.ToChar(map[i, j]);
                    }
                }
            } //Создает копию введенной карты, но в формате char для того, чтобы ее можно было красиво нарисовать 
            void ShowVisibleMap(int xMouse, int yMouse)
            {
               
                for (int i = 0; i < visited.GetLength(0); i++)
                {
                    for (int j = 0; j < visited.GetLength(1); j++)
                    {
                        
                        if (i == yMouse && j == xMouse) //Если координата, которая сейчас отрисовывается - та, на которой находится алгоритм
                        { Console.Write(" @ ", 5); } //Отрисовка мыши

                        else
                        if (i == finishPosition[1] && j == finishPosition[0]) //Если сейчас отрисовывается координата, на которой должен быть сыр
                        { Console.Write(" * ", 5); } //Отрисовка цели
                        else
                        if (visited[i, j] == true)
                        { Console.Write(" . ", 5); }
                        else
                        if (charsMap[i, j] == 0)
                        { Console.Write("   ", 5); } //Отрисовка пустого поля

                        else
                        if (charsMap[i, j] == 1)
                        { Console.Write(" # ", 5); } //Отрисовка стен
                        
                        
                        
                        


                    }
                    Console.WriteLine();
                }
                Console.WriteLine(); // переход на новую строку после каждой строки массива
            } //Выводиот на экран показанную карту
        }
    }
        
}