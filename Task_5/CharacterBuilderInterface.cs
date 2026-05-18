namespace Task_5
{
    internal interface CharacterBuilderInterface
    {
        public CharacterBuilderInterface SetHeight(int height);
        public CharacterBuilderInterface SetBodyType(string type);
        public CharacterBuilderInterface SetHairColor(string hairColor);
        public CharacterBuilderInterface SetEyeColor(string eyeColor);
        public CharacterBuilderInterface SetWeapon(string weapon);
        public Character Build();
    }
}
