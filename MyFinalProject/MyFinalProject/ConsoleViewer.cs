using System;
using MyFinalProject;

namespace MyFinalProject
{
    public class ConsoleViewer : IGame
    {
        public static int size = 9;
        public static int numberOfBombs = 10;

        private static Cell[,] cells = new Cell[size, size];

        public Bomb[] bombs = new Bomb[numberOfBombs];


        public int n = 0;

        public void CreateBomb()
        {

            while (n < numberOfBombs)
            {
                Random r = new Random();
                int i = r.Next(size);
                int j = r.Next(size);
                Bomb b = new Bomb(i, j, n + 1);
                bool addNew = true;
                for (int a = 0; a < n; a++)
                {

                    if (b == bombs[a])
                    {
                        addNew = false;
                        continue;
                    }
                }

                if (addNew)
                {
                    bombs[n] = b;
                    n = n + 1;
                }

            }
        }


        

        public void FillCells()
        {
            for (int a = 0; a < numberOfBombs; a++)
            {

                int i = bombs[a].I;
                int j = bombs[a].J;

                cells[i, j] = bombs[a];
            }


            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (cells[i, j] == null)
                    {
                        int amount = 0;

                        for (int i1 = i - 1; i1 <= i + 1; i1++)
                        {
                            for (int j1 = j-1; j1 <= j + 1; j1++)
                            {
                                if (i1 >= 0 && j1 >= 0 && i1 < size && j1 < size && cells[i1, j1] is Bomb)
                                {
                                    amount = amount +1;
                                }
                            }
                        }


                        if (amount == 0)
                        {
                            cells[i, j] = new Empty(i, j);
                        }
                        else
                        {
                            cells[i, j] = new Figure(i, j, amount);
                        }
                    }
                }

            }
        }

        public void Print()
        {
            

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write("\u2588");  
                }
                Console.WriteLine();
            }

            /*
            Console.WriteLine();
            Console.WriteLine();

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    GetCellByСoordinates(i, j).PrintOpen();
                }
                Console.WriteLine();
            }
            */

        }


        public Cell GetCellByСoordinates(int row, int column)
        {
            return cells[row, column];
        }

        
        public int all = size*size-numberOfBombs;
        List<Cell> cellOpen = new List<Cell>();

        

        public ResultOfOpen Open(int i, int j)
        {
            Cell c = GetCellByСoordinates(i, j);

            if (c is Bomb)
            {
                int l = Console.CursorLeft;
                int t = Console.CursorTop;
                Console.SetCursorPosition(j, i);
                GetCellByСoordinates(i, j).PrintOpen();
                Console.SetCursorPosition(l, t);
                return ResultOfOpen.GameOver;
            }
            else if (c is Figure)
            {
                Console.CursorVisible = false;
                int l = Console.CursorLeft;
                int t = Console.CursorTop;
                Console.SetCursorPosition(j, i);
                c.PrintOpen();
                //Thread.Sleep(10);
                Console.SetCursorPosition(l, t-4);
                Console.WriteLine("                                       ");
                Console.WriteLine("                                       ");
                Console.WriteLine("                                       ");
                Console.WriteLine("                                       ");
                Console.SetCursorPosition(l, t - 4);


                if (cellOpen.Contains(c))
                {
                    //Console.WriteLine("Було відкрито");  
                }
                else
                {
                    cellOpen.Add(c);
                }

                if (cellOpen.Count == all)
                {
                    return ResultOfOpen.Win;
                }
                else
                {
                    return ResultOfOpen.Ok;
                }
                
            }

            else if (c is Empty)
            {
                Console.CursorVisible = false;
                int l = Console.CursorLeft;
                int t = Console.CursorTop;
                Console.SetCursorPosition(j, i);
                c.PrintOpen();
                //Thread.Sleep(10);


                if (cellOpen.Contains(c))
                {
                    //Console.WriteLine("Було відкрито");
                }
                else
                {
                    cellOpen.Add(c);
                    OpenOtherEmpty(i, j);
                }



                Console.SetCursorPosition(l, t - 4);
                Console.WriteLine("                                       ");
                Console.WriteLine("                                       ");
                Console.WriteLine("                                       ");
                Console.WriteLine("                                       ");
                Console.SetCursorPosition(l, t - 4);

                if (cellOpen.Count == all)
                {
                    return ResultOfOpen.Win;
                }
                else
                {
                    return ResultOfOpen.Ok;
                }
            }

            return ResultOfOpen.Error;
        }


        public void OpenOtherEmpty(int i, int j)
        {
            for (int i1 = i - 1; i1 <= i + 1; i1++)
            {
                for (int j1 = j - 1; j1 <= j + 1; j1++)
                {
                    
                    if (i1 >= 0 && j1 >= 0 && i1 < size && j1 < size)
                    {
                        Cell cell = GetCellByСoordinates(i1, j1);

                        if (cell is Empty)
                        {

                            if (cellOpen.Contains(cell))
                            {

                            }
                            else
                            {

                                cellOpen.Add(cell);

                                Console.SetCursorPosition(j1, i1);
                                cell.PrintOpen();
                                //Thread.Sleep(10);

                                OpenOtherEmpty(i1, j1);
                            }
                        }
                        else if(cell is Figure)
                        {

                            if (cellOpen.Contains(cell))
                            {

                            }
                            else
                            {

                                cellOpen.Add(cell);

                                Console.SetCursorPosition(j1, i1);
                                cell.PrintOpen();
                                //Thread.Sleep(10);

                            }
                        }

                    }
                }
            }

        }


    }

 }