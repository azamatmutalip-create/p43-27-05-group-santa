static class GiftChain
{
    // Цепочка подарков, начиная со start: start, потом тот, кому он дарит, и так далее,
    // пока не вернёмся к start. Сам start в конце не повторяется. Жеребьёвка честная.
    public static List<string> Chain(Dictionary<string, string> draw, string start)
    {
        List<string> chain = new List<string>();
        chain.Add(start);

        string current = draw[start];
        while (current != start)
        {
            chain.Add(current);
            current = draw[current];
        }

        return chain;
    }
}