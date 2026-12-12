# Eng
### What is this project?
This is a basic implementation of a Depth-First Search (DFS) algorithm, written in C# using standard tools.
The project allows for the modification of maze layouts, and the code is fully documented. It includes a visualization of the maze and the algorithm's progress using ASCII characters.

### Installation:
#### If you simply want to test the algorithm on the provided maze:
- Download the ZIP file from the latest releases.
- Run the .exe file.
#### If you wish to define your own maze and set a target destination:
- Download the source code.
- Open the .sln project file in Visual Studio or any other IDE that supports C#.
- Edit the matrix to change the maze layout.
- Modify the finish coordinates to change the location of the "cheese" (the target).
- Adjust the parameters in the `Explore(0,0)` method call (replace `0,0` with your desired starting coordinates for the "mouse"—using an x,y format, where the origin is 0,0).
===================================

![alt text](image.png)

The included test maze:
```
# - wall
@ - mouse
* - cheese (the mouse's target)
```

===================================

# Ru
### Что это за проект?
Это - базовая реализация алгоритма поиска в глубину (DFS), реализованного на C# с использованием базовых инструментов.
Представлена возможность менять уровни, которые алгоритму необходимо пройти, код задокументирован. Имеется отображение лабиринта и прогресса его прохождения в стиле ASCII

### Установка:
#### Если вы хотите просто проверить работу алгоритма на уже заданном лабиринте:
    - Скачать Zip из последнего Releases
    - Запустить .exe файл
#### Если вы хотите непосредственно задать алгоритму лабиринт, точку-цель, то:
    - Скачайте исходный код
    - Запустите .sln проекта в Visual Studio или любом другом IDE, поддерживающем C#
    - Редактируйте Матрицу для изменения лабиринта
    - Редактируйте координаты в finishPosition для изменения координат сыра
    - Редактируйте передаваемые значения в вызове Explore(0,0) (подставьте вместо 0,0 нужные координаты старта мыши в формате x,y, отсчет начинается с 0,0)
====================================

![alt text](image.png)

Тестовый лабиринт, идущий в комплекте.
```
# - стена
@ - мышь
* - сыр (цель мыши)
```

====================================

