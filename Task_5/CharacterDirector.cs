namespace Task_5
{
    internal class CharacterDirector
    {
        private CharacterBuilderInterface builder;

        public CharacterDirector(CharacterBuilderInterface builder)
        {
            this.builder = builder;
        }

        public Character CreateHero()
        {
            return builder
                .SetHeight(190)
                .SetBodyType("Athletic")
                .SetHairColor("Blonde")
                .SetEyeColor("Blue")
                .SetWeapon("Holy Sword")
                .Build();
        }

        public Character CreateEnemy()
        {
            return builder
                .SetHeight(200)
                .SetBodyType("Massive")
                .SetHairColor("Black")
                .SetEyeColor("Red")
                .SetWeapon("Dark Axe")
                .Build();
        }
    }
}