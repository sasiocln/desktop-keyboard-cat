using System;

namespace KeyboardCat
{
    internal sealed class CatCoat
    {
        public readonly string Id, Name;
        internal readonly Lazy<CoatDrawing> Drawing;

        private CatCoat(string id, string name)
        {
            Id = id; Name = name;
            if (id != "black") Drawing = new Lazy<CoatDrawing>(() => new CoatDrawing(id));
        }

        public static readonly CatCoat Black = new CatCoat("black","Чёрный");
        public static readonly CatCoat Ragdoll = new CatCoat("ragdoll","Рэгдолл");
        public static readonly CatCoat White = new CatCoat("white","Белый");
        public static readonly CatCoat Calico = new CatCoat("calico","Калико");
        public static readonly CatCoat Siamese = new CatCoat("siamese","Сиамский");
        public static readonly CatCoat Sphynx = new CatCoat("sphynx","Сфинкс");
        public static readonly CatCoat Dog = new CatCoat("dog","Собака");
        public static readonly CatCoat[] All = {Black,Ragdoll,White,Calico,Siamese,Sphynx,Dog};
    }
}
