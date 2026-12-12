
# Eng
### What is this project?
![alt text](images/Анимация.gif)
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
  - Adjust the parameters in the ```Explore(0,0)``` method call (replace ```0,0``` with your desired starting coordinates for the "mouse"—using an x,y format, where the origin is 0,0).

===================================

![alt text](images/image.png)

The included test maze:
```
# - wall
@ - mouse
* - cheese (the mouse's target)
```

===================================

# Ru
### Что это за проект?
![alt text](images/Анимация.gif)
Это - базовая реализация алгоритма поиска в глубину (DFS), реализованного на C# с использованием базовых инструментов.
Представлена возможность менять уровни, которые алгоритму необходимо пройти, код задокументирован. Имеется отображение лабиринта и прогресса его прохождения в стиле ASCII

### Установка:
#### Если вы хотите просто проверить работу алгоритма на уже заданном лабиринте:
  - Скачать .zip из последнего Releases
  - Запустить .exe файл
    
#### Если вы хотите непосредственно задать алгоритму лабиринт, точку-цель, или хотите получить этот алгоритм в свое пользование:
```
git clone https://github.com/aerewjk/Depth-First-Search-algorithm-test-presentation
```
- Откройте файл Program.cs
- Найдите эту матрицу Она представляет собой карту лабиринта.
![alt text](images/<Снимок экрана 2026-12-12 152619.png>)
- Изменяйте карту лабиринта. Она может быть любой длины и ширины (главное, чтобы матрица по итогу оставалась квадратом или прямоугольником, т.е. длины строк должны быть равны между собой, и высоты столбцов - тоже). Ставьте 0 в новых пустых клетках, ставьте 1 в тех местах, где хотите увидеть стены.
- Редактируйте координаты в finishPosition в формате [x, y] для изменения координат сыра. Учтите, что отсчет начинается с [0;0]
![alt text](images/image-1.png)
- Редактируйте startPosition в формате [x, y] для того, чтобы изменить место спавна мыши. Учтите, что отсчет начинается в [0;0]
![alt text](images/image-2.png)

====================================

![alt text](images/image.png)

Тестовый лабиринт, идущий в комплекте.
```
# - стена
@ - мышь
* - сыр (цель мыши)
```

====================================

