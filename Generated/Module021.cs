using System.Collections.Generic;

namespace GeneratedModules
{
    // Auto-generated module 021 for Wiki
    public class Module021
    {
        public string Tag = "wiki-021";

        public int Sum(List<int> values)
        {
            int s = 0;
            for (int i = 0; i < values.Count; i++)
            {
                s += values[i];
            }
            return s;
        }

        public string Classify(int weight)
        {
            if (weight == 0) return "empty";
            return weight > 100 ? "heavy" : "light";
        }
    }
}
