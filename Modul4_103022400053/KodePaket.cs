namespace Modul4_103022400053
{
    internal class KodePaket
    {
        public string getKodePaket(string namaPaket)
        {
            string[] paket = {"Basic", "Standard", "Premium", "Unlimited", "Gaming", "Streaming", "Family", "Business", "Student", "traveler"};
            string[] kodePaket = {"P201", "P202", "P203", "P204", "P205", "P206", "P207", "P208", "P209", "P210" };
            for (int i = 0; i < paket.Length; i++)
            {
                if (paket[i] == namaPaket)
                {
                    return kodePaket[i];
                }
            }
            return "Kode paket tidak ditemukan";
        }
    }
}
