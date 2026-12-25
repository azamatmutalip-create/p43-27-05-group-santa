static class SantaDraw
{
    // Жеребьёвка по уже перемешанному списку: каждый дарит следующему, последний — первому.
    public static Dictionary<string, string> MakeDraw(List<string> names)
    {
        Dictionary<string, string> draw = new Dictionary<string, string>();
        for (int i = 0; i < names.Count; i++)
        {
            string giver = names[i];
            string receiver = names[(i + 1) % names.Count];   // у последнего следующий — первый
            draw[giver] = receiver;
        }
        return draw;
    }

    // Честная ли жеребьёвка: никто не дарит сам себе, каждый участник дарит один подарок
    // и получает один подарок. Участники — все, кто есть среди ключей и среди значений.
    public static bool IsFair(Dictionary<string, string> draw)
    {
        // Сколько подарков получил каждый.
        Dictionary<string, int> received = new Dictionary<string, int>();

        foreach (KeyValuePair<string, string> pair in draw)
        {
            if (pair.Key == pair.Value)
                return false;                       // дарит сам себе

            if (!received.ContainsKey(pair.Value))
                received[pair.Value] = 0;
            received[pair.Value]++;
        }

        // Каждый получатель должен получить ровно один подарок и сам тоже дарить (быть ключом).
        foreach (KeyValuePair<string, int> pair in received)
        {
            if (pair.Value != 1)
                return false;                       // получил не один подарок
            if (!draw.ContainsKey(pair.Key))
                return false;                       // получает, но никому не дарит
        }

        // Каждый, кто дарит (ключ), должен что-то получать.
        foreach (string giver in draw.Keys)
        {
            if (!received.ContainsKey(giver))
                return false;                       // дарит, но ничего не получает
        }

        return true;
    }
}