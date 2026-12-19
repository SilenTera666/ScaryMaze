using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace ScaryMazeProject
{
    public sealed class Maze
    {
        // Layout prototype
        private readonly string[] Layout =
        {
            "###############",
            "#P..D....#.E.W#",
            "#.#.###..#.####",
            "#.#...A#.#....#",
            "#...#..#.####.#",
            "###.#.##.#D#..#",
            "#D#.#....G....#",
            "#.#...##.###..#",
            "#.#.D..#.A.#D.#",
            "#..G...#.#....#",
            "###############"
        };

        // 
        public List<Entity> Entities { get; } = new List<Entity>();
        public Player? Player { get; private set; } = null;
        public int Rows => Layout.Length;
        public int Cols => Layout[0].Length;
        public bool IsFinished { get; private set; }

        // Building the maze
        public Maze()
        {
            for(int r = 0; r < Rows; r++)
            for(int c = 0; c < Cols; c++)
                {
                    Entity? item = Layout[r][c] switch
                    {
                        '#' => new Item(r, c, ItemType.Wall),
                        'G' => new Ghost(r, c),
                        'D' => new Item(r, c, ItemType.Diamond),
                        'A' => new Item(r, c, ItemType.Apple),
                        'W' => new Item(r, c, ItemType.Award),
                        'E' => new Item(r, c, ItemType.Door),
                        _ => null
                    };

                    if(item != null)
                    {
                        Entities.Add(item);
                    }

                    if (Layout[r][c] == 'P')
                    {
                        Player = new Player(r, c);
                    }
                }

            if(Player == null)
            {
                throw new InvalidOperationException("No new player");
            }

            Player.OverEvent += GameOver;
            Player.WinnerEvent += GameWinner;
        }

        public void GameOver()
        {
            IsFinished = true;
        }

        public void GameWinner()
        {
            IsFinished = true;
        }

        public void RemoveEntity(int row, int column)
        {
            // ? : The variable is a nullable reference type
            // Entity can have an object
            // if not, it is a null value
            Player player = new Player(row, column);

            Entity? next = null;

            foreach (Entity entity in Entities)
            {
                if (entity.Row == row && entity.Column == column)
                {
                    next = entity;
                    break;
                }
            }

            Item door = new Item(row, column, ItemType.Door);
            Item apple = new Item(row, column, ItemType.Apple);
            Item diamond = new Item(row, column, ItemType.Diamond);

            //if next apple, diamond, door

            if (next == apple)
            {
                Player.State.EatApple(player);
                Entities.Remove(next);
            }
            else if (next == diamond)
            {
                Player.State.TakeDiamond(player);
                Entities.Remove(next);
            }
            else if(next == door)
            {
                Player.OpenDoor(next);
                Entities.Remove(next);
            }
            else if(next is Ghost)
            {
                Player.State.HitGhost(player);
            }
        }
    }
}
