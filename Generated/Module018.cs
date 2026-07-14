using System.Collections.Generic;

namespace GeneratedModules
{
    // Auto-generated module 018 for Wiki
    public class Module018
    {
        public string Tag = "wiki-018";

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
