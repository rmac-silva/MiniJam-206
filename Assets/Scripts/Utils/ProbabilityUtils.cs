using UnityEngine;
public static class ProbabilityUtils
{

    public static T GetWeightedRandom<T>(T[] elements, float[] probabilities)
    {
        // 1. Calculate the sum of all probabilities
        float total = 0;
        foreach (float p in probabilities) total += p;

        // 2. Pick a random number between 0 and the total
        float randomPoint = Random.value * total;

        // 3. Loop through probabilities and subtract them from the random point
        for (int i = 0; i < probabilities.Length; i++)
        {
            if (randomPoint < probabilities[i])
            {
                return elements[i];
            }
            randomPoint -= probabilities[i];
        }

        return elements[elements.Length - 1]; // Fallback
    }
}