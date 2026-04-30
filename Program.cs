namespace ClassificaSpotify
{
    internal class Program
    {
        static void Punto4(List<string> artisti)
        {
            List<string> numArtisti = new List<string>();
            string[] split;
            for (int i = 1; i < artisti.Count; i++)
            {
                if (numArtisti.Contains(artisti[i]))
                {
                    split = artisti[i].Split('|');
                    if (!numArtisti.Contains(split[2]))
                    {
                        numArtisti.Add(split[2]);
                    }
                }                
            }
            foreach(string s in numArtisti)
            {
                Console.WriteLine(s);
            }
        }
        static void Punto3(List<string> brani) 
        {
            string file3 = "super_streams.txt";
            
            using (StreamWriter sw = new StreamWriter(file3))
            {            
                          

                foreach (string str in brani)
                {
                    
                    if (Convert.ToInt64(str.Split('|')[4]) > 3000000000)
                    {
                        sw.WriteLine(str);
                    }
                }
            }            
            
        }
        static void Punto2(string artista, List<string> brani)
        {
            string file2 = "titoli_artista.txt";

            using (StreamWriter sw = new StreamWriter(file2))
            {
                foreach (string line in brani)
                {
                    if (brani.Contains(artista))
                    {
                        sw.WriteLine(line);
                    }
                }
            }

        }
        static void Main(string[] args)
        {
            List<string>classifica = new List<string>();
            int anno;
            List<string> artista = new List<string>();
            List<string> nome = new List<string>();
            List<int> stream = new List<int>();
            string file = "classifica.txt";
            List<string> Classifica2 = new List<string>();            
            string[] ArraySplittato;
            using (StreamReader sr = new StreamReader(file))
            {
                sr.ReadLine();
                string riga;
                riga = sr.ReadLine();
                while (riga != null)
                {                                                

                    ArraySplittato = riga.Split('|');

                    anno = (Convert.ToInt32(ArraySplittato[3]));
                    if (anno >= 2000)
                    {
                        Classifica2.Add(riga);
                    }
                    riga = sr.ReadLine();
                }
            }
            foreach(string i in Classifica2)
            {
                Console.WriteLine(i);
            }
            Punto2("The weekend",Classifica2);
            Punto3(Classifica2);
            Punto4(Classifica2);
        }
    }
}
