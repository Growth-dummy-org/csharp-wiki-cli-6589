using System.Collections.Generic;

namespace GeneratedModules
{
    // Auto-generated module 023 for Wiki
    public class Module023
    {
        public string Tag = "wiki-023";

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
