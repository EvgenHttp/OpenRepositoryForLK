namespace CrossesAndCircles.Cli;

internal class ForRember
{
    public void FirstFieldViewImplementation()
    {
        bool stop = false;
        // Создадим цикл который будет создавать поле и ждать Стоп-Слова
        do
        {
            //Реализация игрового поля при помощи метода

            List<string> playingField = new List<string>();

            int count = 1;
            while (count != 16)
            {
                string meaningNet = "|   |";
                string partitionNet = "+---+";

                if (count <= 3 | count > 6 & count <= 9 | count > 12)
                {
                    playingField.Add(meaningNet);
                }
                if (count > 3 & count <= 6 | count > 9 & count <= 12)
                {
                    playingField.Add(partitionNet);
                }
                count++;
            }

            string stroka = null;
            count = 1;
            foreach (var playIndex in playingField)
            {

                stroka += playIndex;

                if (count % 3 == 0)
                {
                    Console.WriteLine(stroka);

                    stroka = null;

                }

                count++;
            }
            Console.WriteLine(playingField);
            // Реализация выхода из программы-цикла Стоп-Словом
            Console.WriteLine("Для выхода введите: exit");
            string stop_word = Console.ReadLine();
            if (stop_word == "exit")
            {
                stop = true;
            }
        }
        while (stop);
    }
}
