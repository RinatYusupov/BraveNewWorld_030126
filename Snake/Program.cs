using System;
using System.IO;

namespace BraveNewWorld_030126
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "map.txt");
            char[,] map = ReadMap(filePath);
            int[,] snakeElementsPositions = SetStartPosition(map);
            ConsoleKeyInfo pressedKey;
            bool isWork = true;

            Console.WindowWidth = 120;
            Console.WindowHeight = 50;
            Console.CursorVisible = false;

            DrawMap(map);
            DrawSnake(snakeElementsPositions);

            while (isWork)
            {
                pressedKey = Console.ReadKey();
                Console.Clear();
                DrawMap(map);

                int[] direction = GetDirection(pressedKey, snakeElementsPositions);
                bool isCanMove = IsCanMove(snakeElementsPositions, direction, map);

                if (isCanMove)
                    snakeElementsPositions = GetNextPositions(snakeElementsPositions, direction, map);
                else
                    isWork = false;

                DrawSnake(snakeElementsPositions);
                ShowInfo(pressedKey, direction, snakeElementsPositions);
            }

            Console.Clear();
            Console.WriteLine("GAME OVER");
            Console.ReadKey();
        }

        static void ShowInfo(ConsoleKeyInfo pressedKey, int[] direction, int[,] elementsPositions)
        {
            Console.SetCursorPosition(0, 11);
            int snakeLength = elementsPositions.GetLength(0);
            Console.Write("pressedKey - " + pressedKey.Key + "\n\n" +
                "direction X - " + direction[0] + "\n" +
                "direction Y - " + direction[1] + "\n\n" +
                "elements amount - " + snakeLength + "\n\n");

            for (int i = 0; i < snakeLength; i++)
            {
                int indexShift = 1;
                Console.Write($"element {i + 1} coordinate X - " + elementsPositions[snakeLength - i - indexShift, 0] + "\n" +
                              $"element {i + 1} coordinate Y - " + elementsPositions[snakeLength - i - indexShift, 1] + "\n\n");
            }
        }

        static void DrawSnake(int[,] elementsPositions, char snakeBodyElementSymbol = 'o', ConsoleColor headColor = ConsoleColor.Red, ConsoleColor bodyColor = ConsoleColor.Green)
        {
            ConsoleColor defaultColor = Console.ForegroundColor;
            Console.ForegroundColor = headColor;
            int snakeHeadIndex = elementsPositions.GetLength(0) - 1;
            int snakeElementPositionX = 0;
            int snakeElementPositionY = 1;
            int cursorPositionX = elementsPositions[snakeHeadIndex, snakeElementPositionX];
            int cursorPositionY = elementsPositions[snakeHeadIndex, snakeElementPositionY];
            Console.SetCursorPosition(cursorPositionX, cursorPositionY);
            Console.Write(snakeBodyElementSymbol);
            Console.ForegroundColor = defaultColor;
            int snakeLength = elementsPositions.GetLength(0);

            if (snakeLength > 1)
            {
                Console.ForegroundColor = bodyColor;

                int indexShift = 1;
                int snakeFirstBodyElement = snakeHeadIndex - indexShift;

                for (int i = snakeFirstBodyElement; i >= 0; i--)
                {
                    Console.SetCursorPosition(elementsPositions[i, 0], elementsPositions[i, 1]);
                    Console.Write(snakeBodyElementSymbol);
                }

                Console.ForegroundColor = defaultColor;
            }
        }

        static int[,] EnlargeLength(int[,] elementsPositions)
        {
            int snakeLength = elementsPositions.GetLength(0);
            int lengthShift = 1;
            int[,] buffer = new int[snakeLength + lengthShift, 2];

            for (int i = 0; i < snakeLength; i++)
            {
                buffer[i, 0] = elementsPositions[i, 0];
                buffer[i, 1] = elementsPositions[i, 1];
            }

            return buffer;
        }

        static int[,] ReduceLength(int[,] elementsPositions)
        {
            int lengthShift = 1;
            int newLength = elementsPositions.GetLength(0) - lengthShift;
            int[,] newCoordinates = new int[newLength, 2];
            int snakeHead = newCoordinates.GetLength(0) - lengthShift;
            int positionShift = 2;

            for (int i = 0; i < snakeHead; i++)
            {
                newCoordinates[i, 0] = elementsPositions[i + positionShift, 0];
                newCoordinates[i, 1] = elementsPositions[i + positionShift, 1];
            }

            return newCoordinates;
        }

        static int[,] GetNextPositions(int[,] elementsPositions, int[] direction, char[,] map, char enlarger = '+', char reducer = '-', char freeSpace = ' ')
        {
            if (map[direction[0], direction[1]] == enlarger)
            {
                elementsPositions = EnlargeLength(elementsPositions);
                map[direction[0], direction[1]] = freeSpace;
            }
            else if (map[direction[0], direction[1]] == reducer)
            {
                elementsPositions = ReduceLength(elementsPositions);
                map[direction[0], direction[1]] = freeSpace;
            }
            else
            {
                int snakeLength = elementsPositions.GetLength(0);

                if (snakeLength > 1)
                {
                    int lengthShift = 1;

                    for (int i = 0; i < snakeLength - lengthShift; i++)
                    {
                        elementsPositions[i, 0] = elementsPositions[i + lengthShift, 0];
                        elementsPositions[i, 1] = elementsPositions[i + lengthShift, 1];
                    }
                }
            }

            int indexShift = 1;
            int snakeHeadPositionIndex = elementsPositions.GetLength(0) - indexShift;
            elementsPositions[snakeHeadPositionIndex, 0] = direction[0];
            elementsPositions[snakeHeadPositionIndex, 1] = direction[1];

            return elementsPositions;
        }

        static bool IsSelfCrossing(int[] direction, int[,] snakeElementsPositions)
        {
            int rowsExclusion = 1;
            int rowsCount = snakeElementsPositions.GetLength(0) - rowsExclusion;

            for (int i = 0; i < rowsCount; i++)
            {
                if (snakeElementsPositions[i, 0] == direction[0] && snakeElementsPositions[i, 1] == direction[1])
                    return false;
            }

            return true;
        }

        static int[] GetDirection(ConsoleKeyInfo pressedKey, int[,] elementsPositions)
        {
            int snakeLength = elementsPositions.GetLength(0);
            int indexShift = 1;
            int snakeHeadPositionIndex = snakeLength - indexShift;
            int nextPositionX = elementsPositions[snakeHeadPositionIndex, 0];
            int nextPositionY = elementsPositions[snakeHeadPositionIndex, 1];

            ConsoleKey moveUp = ConsoleKey.UpArrow;
            ConsoleKey moveDown = ConsoleKey.DownArrow;
            ConsoleKey moveLeft = ConsoleKey.LeftArrow;
            ConsoleKey moveRight = ConsoleKey.RightArrow;

            if (pressedKey.Key == moveUp)
                nextPositionY--;
            if (pressedKey.Key == moveDown)
                nextPositionY++;
            if (pressedKey.Key == moveLeft)
                nextPositionX--;
            if (pressedKey.Key == moveRight)
                nextPositionX++;

            return new int[] { nextPositionX, nextPositionY };
        }

        static bool IsDirectionAchievable(int[,] snakeElementsPositions, int[] direction, char[,] map, char wall = '#')
        {
            bool isDirectionNotWall = map[direction[0], direction[1]] != wall;
            bool isDirectionNotSelfCrossing;
            int snakeLength = snakeElementsPositions.GetLength(0);

            if (snakeLength > 1)
                isDirectionNotSelfCrossing = IsSelfCrossing(direction, snakeElementsPositions);
            else
                isDirectionNotSelfCrossing = true;

            return isDirectionNotWall && isDirectionNotSelfCrossing;
        }

        static bool IsOneElementOnly(int[,] snakeElementsPositions)
        {
            int snakeLength = snakeElementsPositions.GetLength(0);

            return snakeLength == 1;
        }

        static bool IsReducerOnDirection(int[] direction, char[,] map, char reducer = '-')
        {
            return map[direction[0], direction[1]] == reducer;
        }

        static bool IsCanMove(int[,] snakeElementsPositions, int[] direction, char[,] map)
        {
            bool isDirectionAchievable = IsDirectionAchievable(snakeElementsPositions, direction, map);

            if (!isDirectionAchievable)
                return false;

            bool isOneElementOnly = IsOneElementOnly(snakeElementsPositions);

            if (isOneElementOnly)
            {
                bool isReducerOnDirection = IsReducerOnDirection(direction, map);

                if (isReducerOnDirection)
                    return false;
            }

            return true;
        }

        static int[,] SetStartPosition(char[,] map, char freeSpace = ' ')
        {
            Random random = new Random();
            int lengthShift = 1;
            int minimumPositionX = 1;
            int maximumPositionX = map.GetLength(0) - lengthShift;
            int minimumPositionY = 1;
            int maximumPositionY = map.GetLength(1) - lengthShift;
            int positionX = random.Next(minimumPositionX, maximumPositionX + 1);
            int positionY = random.Next(minimumPositionY, maximumPositionY + 1);

            while (map[positionX, positionY] != freeSpace)
            {
                positionX = random.Next(minimumPositionX, maximumPositionX + 1);
                positionY = random.Next(minimumPositionY, maximumPositionY + 1);
            }

            return new int[,] { { positionX, positionY } };
        }

        static void DrawMap(char[,] map)
        {
            for (int y = 0; y < map.GetLength(1); y++)
            {
                for (int x = 0; x < map.GetLength(0); x++)
                {
                    Console.Write(map[x, y]);
                }

                Console.Write("\n");
            }
        }

        static char[,] ReadMap(string filePath)
        {
            string[] file = File.ReadAllLines(filePath);
            char[,] map = new char[GetMaxLengthOfLine(file), file.Length];

            for (int x = 0; x < map.GetLength(0); x++)
                for (int y = 0; y < map.GetLength(1); y++)
                    map[x, y] = file[y][x];

            return map;
        }

        static int GetMaxLengthOfLine(string[] lines)
        {
            int maxLength = lines[0].Length;

            for (int i = 0; i < lines.Length; i++)
                if (lines[i].Length > maxLength)
                    maxLength = lines[i].Length;

            return maxLength;
        }
    }
}