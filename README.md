===================================

# En
### What is this project?

![alt text](images/Анимация.gif)

This is a basic implementation of the Depth-First Search (DFS) algorithm, written in C# using fundamental tools.
The project allows for changing the levels (mazes) that the algorithm must navigate, and the code is fully documented. It features an ASCII-style visualization of the maze and the algorithm's progress through it.

### Installation:
#### If you simply want to see the algorithm in action using a pre-defined maze:
- Download the .zip file from the [Latest Release](https://github.com/aerewjk/Depth-First-Search-algorithm-test-presentation/releases/tag/v1.0.0).
- Run the .exe file.

#### If you want to define your own maze, set a target destination, or use this algorithm for your own purposes:
Run the following command in your cmd within your desired directory:
```
git clone https://github.com/aerewjk/Depth-First-Search-algorithm-test-presentation
```
- Open the file ```labirynth_graph_test/Program.cs``` in any IDE (or even a text editor like Notepad, if necessary).
- Locate the matrix shown below; it represents the maze map.

    ![alt text](images/<Снимок экрана 2026-12-12 152619.png>)
- Modify the maze map. Want more space? Simply add more empty cells! The map can be of any length or width (as long as the matrix remains a square or a rectangle - meaning all rows must have the same length, and all columns must have the same height). Use ```0``` for an empty cell and ```1``` for a wall.
- Edit the ```finishPosition``` coordinates (in [x, y] format) to change the location of the "cheese" (the target). Note that the coordinate system begins at [0, 0]. (P.S. If you set the cheese spawn location outside the map, the mouse will traverse every reachable cell in the maze before stopping, having realized there is nothing to find. This is a hidden mode of the algorithm that simply forces the mouse to visit every accessible cell—it might come in handy!)
  
    ![alt text](images/image-1.png)
- Edit ```startPosition``` using the format [x, y] to change the mouse's spawn location. Remember that the coordinate system begins at [0, 0].
  
    ![alt text](images/image-2.png)

====================================

The included test maze.
>>>>>>> 8a5ef02b8e4e93c3bd0e0f75b7f1f6bf2c8fcfe1

![alt text](images/image.png)

Legend:
```
# - wall
@ - mouse
* - cheese (the mouse's target)
```

====================================

# Ru
### Что это за проект?
![alt text](images/Анимация.gif)
Это - базовая реализация алгоритма поиска в глубину (DFS), реализованного на C# с использованием базовых инструментов.
Представлена возможность менять уровни, которые алгоритму необходимо пройти, код задокументирован. Имеется отображение лабиринта и прогресса его прохождения в стиле ASCII

### Установка:
#### Если вы хотите просто проверить работу алгоритма на уже заданном лабиринте:
  - Скачать .zip из последнего [Release](https://github.com/aerewjk/Depth-First-Search-algorithm-test-presentation/releases/tag/v1.0.0)
  - Запустить .exe файл
    
#### Если вы хотите непосредственно задать алгоритму лабиринт, точку-цель, или хотите получить этот алгоритм в свое свободное пользование:
Выполните в cmd, внутри необходимой папки команду
```
git clone https://github.com/aerewjk/Depth-First-Search-algorithm-test-presentation
```
- Откройте файл ```labirynth_graph_test/Program.cs``` в любой IDE (Или даже в блокноте, если придется)
- Найдите эту матрицу. Она представляет собой карту лабиринта.
  
  ![alt text](images/<Снимок экрана 2026-12-12 152619.png>)
- Изменяйте карту лабиринта.  Хотите добавить больше пространства? Просто добавьте новых пустых клеток! Она может быть любой длины и ширины (главное, чтобы матрица по итогу оставалась квадратом или прямоугольником, т.е. длины строк должны быть равны между собой, и высоты столбцов - тоже). Ставьте 0 в месте, где хотите увидеть пустую клетку, ставьте 1 в тех местах, где хотите увидеть стены.
- Редактируйте координаты в ```finishPosition``` в формате [x, y] для изменения координат спавна сыра. Учтите, что отсчет начинается с [0;0] (PS. Если указать спавн сыра за картой, то мышь пройдет каждую клетку лабиринта, до которой сможет дотянуться, и потом остановится, поняв, что искать нечего. Это скрытый режим алгоритма, который просто заставит ее пройтись по каждой доступной клетке. Может пригодиться)
  
  ![alt text](images/image-1.png)
- Редактируйте ```startPosition``` в формате [x, y] для того, чтобы изменить место спавна мыши. Учтите, что отсчет начинается в [0;0]
  
  ![alt text](images/image-2.png)

====================================

Тестовый лабиринт, идущий в комплекте.

![alt text](images/image.png)

Обозначения:
```
# - стена
@ - мышь
* - сыр (цель мыши)
```

====================================

