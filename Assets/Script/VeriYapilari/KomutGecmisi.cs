using System;

namespace ChronoSnake.VeriYapilari
{
    public interface IEditorCommand
    {
        void Uygula();
        void GeriAl();
    }

    // Iki ArrayStack ile Command tabanli Geri Al / Ileri Al (Undo / Redo) yoneticisi.
    // Saf C# (Unity bagimliligi yok). Tum yigin islemleri O(1).
    public sealed class KomutGecmisi
    {
        private readonly ArrayStack<IEditorCommand> geriAlYigini;
        private readonly ArrayStack<IEditorCommand> ileriAlYigini;

        public int GeriAlSayisi => geriAlYigini.Sayi;
        public int IleriAlSayisi => ileriAlYigini.Sayi;
        public bool GeriAlinabilirMi => !geriAlYigini.BosMu;
        public bool IleriAlinabilirMi => !ileriAlYigini.BosMu;
        public bool KapasiteDoluMu => geriAlYigini.DoluMu;

        public KomutGecmisi(int kapasite = 200)
        {
            if (kapasite <= 0)
                throw new ArgumentOutOfRangeException(nameof(kapasite), "Kapasite en az 1 olmali.");

            geriAlYigini = new ArrayStack<IEditorCommand>(kapasite);
            ileriAlYigini = new ArrayStack<IEditorCommand>(kapasite);
        }

        public bool Uygula(IEditorCommand komut)
        {
            if (komut == null || geriAlYigini.DoluMu)
                return false;

            komut.Uygula();
            geriAlYigini.Ekle(in komut);
            ileriAlYigini.Temizle(); // Yeni hamle geldigi icin ileri alma gecmisi sifirlanir.
            return true;
        }

        public bool GeriAl()
        {
            if (!geriAlYigini.Cikar(out IEditorCommand komut))
                return false;

            komut.GeriAl();
            ileriAlYigini.Ekle(in komut);
            return true;
        }

        public bool IleriAl()
        {
            if (!ileriAlYigini.Cikar(out IEditorCommand komut))
                return false;

            komut.Uygula();
            geriAlYigini.Ekle(in komut);
            return true;
        }

        public void Temizle()
        {
            geriAlYigini.Temizle();
            ileriAlYigini.Temizle();
        }
    }
}