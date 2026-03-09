
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class SizeRecord
{
    public string Standard { get; set; }
    public float Value { get; set; }

    public SizeRecord(string standard, float value)
    {
        Standard = standard;
        Value = value;
    }
}