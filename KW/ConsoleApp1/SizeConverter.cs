
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class SizeConverter
{
    private readonly SizeTable _table;

    public SizeConverter(SizeTable table)
    {
        _table = table;
    }

    public float Convert(string category, float value, string fromStandard, string toStandard)
    {
        if (_table.Category != category)
            throw new Exception("Категорія не знайдена у таблиці.");

        return _table.GetEquivalentSize(fromStandard, toStandard, value);
    }
}