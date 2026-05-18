namespace Task_5
{
    internal class EnemyBuilder : CharacterBuilderInterface
    {
        private Character hero = new Character();

        public CharacterBuilderInterface SetHeight(int height)
        {
            hero.Height = height;
            return this;
        }

        public CharacterBuilderInterface SetBodyType(string type)
        {
            hero.BodyType = type;
            return this;
        }

        public CharacterBuilderInterface SetHairColor(string hairColor)
        {
            hero.HairColor = hairColor;
            return this;
        }

        public CharacterBuilderInterface SetEyeColor(string eyeColor)
        {
            hero.EyeColor = eyeColor;
            return this;
        }

        public CharacterBuilderInterface SetWeapon(string weapon)
        {
            hero.Weapon = weapon;
            return this;
        }

        public Character Build()
        {
            return hero;
        }
    }
}
