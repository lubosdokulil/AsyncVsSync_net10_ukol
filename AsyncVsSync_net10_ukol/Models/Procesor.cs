namespace AsyncVsSync_net10_ukol.Models
{
    public class Procesor
    {
        public void PracujTvrde(int milisekundy)     //ŠPATNĚ: Synchronní metoda, která zblokuje celé vlákno
        {
            //Thread.Sleep uspí vlákno na danou dobu.
            //V prohlížeči to znamená, že se přestane vykreslovat UI.
            System.Threading.Thread.Sleep(milisekundy);
        }
        public async Task PracujChytreAsync(int milisekundy)    //SPRÁVNĚ: Asynchronní metoda, která uvolní vlákno
        {
            //Task.Delay vytvoří úkol "čekání", ale vlákno procesoru uvolní pro jinou práci.
            await Task.Delay(milisekundy);
        }
    }
}
