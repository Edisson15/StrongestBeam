using System;

namespace StrongestBeam
{
    public class Beam
    {
        private string _structure;
        public string Structure
        {
            get => _structure;
            set => _structure = ValidateStructure(value);
        }

        public Beam(string structure)
        {
            Structure = structure;
        }

        private string ValidateStructure(string structure)
        {
            if (structure == null)
                throw new Exception("La viga no puede estar vacía.");

            structure = structure.Trim();
            if (structure.Length == 0)
                throw new Exception("La viga no puede estar vacía.");

            char first = structure[0];
            if (first != '%' && first != '&' && first != '#')
                throw new Exception("La viga está mal construida!");

            if (structure.Length == 1)
                return structure;

            foreach (char c in structure)
            {
                if (c != '%' && c != '&' && c != '#' && c != '=' && c != '*')
                    throw new Exception("La viga está mal construida!");
            }

            if (structure.Contains("**"))
                throw new Exception("La viga está mal construida!");

            for (int i = 1; i < structure.Length; i++)
            {
                if (structure[i] == '*')
                {
                    if (structure[i - 1] == '%' || structure[i - 1] == '&' || structure[i - 1] == '#' || structure[i - 1] == '*')
                        throw new Exception("La viga está mal construida!");
                }
            }

            return structure;
        }

        private int GetBaseResistance()
        {
            char b = Structure[0];
            return b switch
            {
                '%' => 10,
                '&' => 30,
                '#' => 90,
                _ => 0
            };
        }
        private int CalculateWeight()
        {
            int total = 0;
            int seqCount = 0; 

            for (int i = 1; i < Structure.Length; i++)
            {
                char c = Structure[i];

                if (c == '=')
                {
                    seqCount++;
                    total += 1; 
                }
                else if (c == '*')
                {
                    if (seqCount == 0)
                        throw new Exception("La viga está mal construida!");

                    int connWeight = seqCount * 2;
                    total += connWeight;

                    seqCount = 0;
                }
                else
                {
                    throw new Exception("La viga está mal construida!");
                }
            }

            return total;
        }

        public override string ToString()
        {
            int resistance = GetBaseResistance();
            int weight = CalculateWeight();

            if (weight <= resistance)
                return "La viga soporta el peso!";
            else
                return "La viga NO soporta el peso!";
        }
    }
}