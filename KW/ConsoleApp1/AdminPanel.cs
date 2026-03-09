
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class AdminPanel
{
    private readonly SizeTable _table;

    public AdminPanel(SizeTable table)
    {
        _table = table;
    }

    public void AddSizeTable(string standard, List<float> values)
    {
        if (!_table.Sizes.ContainsKey(standard))
        {
            _table.Sizes.Add(standard, values);
            Console.WriteLine($"Стандарт '{standard}' додано.");
        }
    }

    public void EditSizeTable(string standard, List<float> newValues)
    {
        if (_table.Sizes.ContainsKey(standard))
        {
            _table.Sizes[standard] = newValues;
            Console.WriteLine($"Стандарт '{standard}' оновлено.");
        }
    }

    public void RemoveSizeTable(string standard)
    {
        if (_table.Sizes.ContainsKey(standard))
        {
            _table.Sizes.Remove(standard);
            Console.WriteLine($"Стандарт '{standard}' видалено.");
        }
    }
}