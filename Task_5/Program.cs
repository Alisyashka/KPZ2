using System.Reflection.Emit;

namespace Task_5
{
    internal class MainProgram
    {
        internal static void Main()
        {
            HeroBuilder heroBuilder = new HeroBuilder();
            CharacterDirector heroDirector = new CharacterDirector(heroBuilder);

            Character hero = heroDirector.CreateHero();
            hero.ShowInfo();

            EnemyBuilder enemyBuilder = new EnemyBuilder();
            CharacterDirector director = new CharacterDirector(enemyBuilder);

            Character enemy = director.CreateEnemy();
            enemy.ShowInfo();
        }
    }
}