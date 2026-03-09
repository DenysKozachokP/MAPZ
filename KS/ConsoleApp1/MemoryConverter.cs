using System;

public class MemoryConverter
{
    public double BytesToBits(double b)
    {
        return b * 8;
    }

    public double BytesToKB(double b)
    {
        return b / 1024;
    }

    public double BytesToMB(double b)
    {
        return b / (1024 * 1024);
    }

    public double BytesToGB(double b)
    {
        return b / (1024 * 1024 * 1024);
    }

    public double BitsToBytes(double bits)
    {
        return bits / 8;
    }

    public double KBToBytes(double kb)
    {
        return kb * 1024;
    }

    public double MBToBytes(double mb)
    {
        return mb * 1024 * 1024;
    }

    public double GBToBytes(double gb)
    {
        return gb * 1024 * 1024 * 1024;
    }
}
