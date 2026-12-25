static class WishCounter
{
    // Сколько раз встретилось каждое пожелание: ключ — подарок, значение — количество.
    public static Dictionary<string, int> CountWishes(List<string> wishes)
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();
        foreach (string wish in wishes)
        {
            if (counts.ContainsKey(wish))
                counts[wish]++;
            else
                counts[wish] = 1;
        }
        return counts;
    }
}