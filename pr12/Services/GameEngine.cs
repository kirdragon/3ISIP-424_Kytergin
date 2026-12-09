using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using pr12.Models;

namespace pr12.Services
{
    public enum GameState
    {
        Combat,
        ItemChoice,
        GameOver
    }

    public class GameEngine
    {
        private readonly GameRandom random;
        private readonly EnemyFactory enemyFactory;
        private readonly ItemFactory itemFactory;
        private readonly CombatService combat;

        public Player Player { get; private set; }
        public int Turn { get; private set; }
        public GameState State { get; private set; }
        public List<Enemy> Enemies { get; private set; }
        public Item PendingItem { get; private set; }
        public ObservableCollection<string> Log { get; private set; }

        public event Action Changed;

        public GameEngine()
        {
            random = new GameRandom();
            enemyFactory = new EnemyFactory(random);
            itemFactory = new ItemFactory(random);
            combat = new CombatService(random);

            Player = new Player();
            Enemies = new List<Enemy>();
            Log = new ObservableCollection<string>();
            Turn = 1;
            State = GameState.Combat;
        }

        public void Start()
        {
            AddLog("Вы спускаетесь в подземелье. Впереди — случайные комнаты.");
            NextTurn();
        }

        private void NextTurn()
        {
            Enemies.Clear();
            PendingItem = null;

            if (!Player.IsAlive)
            {
                GameOver();
                return;
            }

            if (Turn % 10 == 0)
            {
                Enemy boss = enemyFactory.CreateBoss();
                Enemies.Add(boss);
                State = GameState.Combat;
                AddLog("Этаж " + Turn + ": перед вами " + boss.Name + " (" + boss.MaxHealth + " HP).");
            }
            else if (random.Chance(0.5))
            {
                Item item = itemFactory.CreateLoot();

                if (item.Type == ItemType.Potion)
                {
                    Player.HealFull();
                    AddLog("Этаж " + Turn + ": сундук. Внутри зелье — здоровье восстановлено полностью.");
                    Turn++;
                    NextTurn();
                    return;
                }

                PendingItem = item;
                State = GameState.ItemChoice;
                AddLog("Этаж " + Turn + ": сундук. Найдено: " + item.ShortInfo + ".");
            }
            else
            {
                List<Enemy> group = enemyFactory.CreateGroup();
                Enemies.AddRange(group);
                State = GameState.Combat;
                AddLog("Этаж " + Turn + ": враги — " + string.Join(", ", group.Select(e => e.Name)) + ".");
            }

            Notify();
        }

        public void PlayerAttack(Enemy target)
        {
            if (State != GameState.Combat || target == null || !target.IsAlive)
            {
                return;
            }

            if (Player.IsFrozen)
            {
                Player.IsFrozen = false;
                AddLog("Вы заморожены и пропускаете ход.");
                EnemiesTurn(false);
                return;
            }

            int damage = combat.AttackEnemy(Player, target);
            AddLog("Вы атаковали " + target.Name + " на " + damage + ". У врага осталось " + target.Health + " HP.");

            if (!target.IsAlive)
            {
                AddLog(target.Name + " повержен.");
            }

            if (Enemies.All(e => !e.IsAlive))
            {
                AddLog("Комната зачищена.");
                Turn++;
                NextTurn();
                return;
            }

            EnemiesTurn(false);
        }

        public void PlayerDefend()
        {
            if (State != GameState.Combat)
            {
                return;
            }

            if (Player.IsFrozen)
            {
                Player.IsFrozen = false;
                AddLog("Вы заморожены и пропускаете ход.");
                EnemiesTurn(false);
                return;
            }

            AddLog("Вы встаёте в защиту.");
            EnemiesTurn(true);
        }

        public void TakeItem()
        {
            if (State != GameState.ItemChoice || PendingItem == null)
            {
                return;
            }

            if (PendingItem.Type == ItemType.Weapon)
            {
                Player.Weapon = PendingItem;
            }
            else
            {
                Player.Armor = PendingItem;
            }

            AddLog("Вы взяли: " + PendingItem.ShortInfo + ".");
            PendingItem = null;
            Turn++;
            NextTurn();
        }

        public void DiscardItem()
        {
            if (State != GameState.ItemChoice || PendingItem == null)
            {
                return;
            }

            AddLog("Вы выбросили: " + PendingItem.ShortInfo + ".");
            PendingItem = null;
            Turn++;
            NextTurn();
        }

        private void EnemiesTurn(bool playerDefended)
        {
            foreach (Enemy enemy in Enemies.Where(e => e.IsAlive).ToList())
            {
                EnemyAttackResult result = combat.EnemyAttack(enemy, Player, playerDefended);

                if (result.Dodged)
                {
                    AddLog("Вы уклонились от атаки " + enemy.Name + ".");
                    continue;
                }

                string message = enemy.Name + " наносит " + result.Damage + " урона";

                if (result.Critical)
                {
                    message += " (крит)";
                }

                if (result.Frozen)
                {
                    message += ", вы заморожены";
                }

                AddLog(message + ".");

                if (!Player.IsAlive)
                {
                    break;
                }
            }

            if (!Player.IsAlive)
            {
                GameOver();
                return;
            }

            Notify();
        }

        private void GameOver()
        {
            State = GameState.GameOver;
            AddLog("Вы погибли на этаже " + Turn + ".");
            Notify();
        }

        private void AddLog(string message)
        {
            Log.Add(message);
        }

        private void Notify()
        {
            Action handler = Changed;
            if (handler != null)
            {
                handler();
            }
        }
    }
}
