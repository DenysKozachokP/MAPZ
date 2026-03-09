
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class Category
{
    public string Name { get; set; }
    public List<string> Standards { get; set; }

    public Category(string name, List<string> standards)
    {
        Name = name;
        Standards = standards;
    }

    public bool IsValidStandard(string standard)
    {
        return Standards.Contains(standard);
    }
}