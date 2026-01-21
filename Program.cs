using System;
using System.IO;
using System.Text;

public class Program
{
    // 빠른 입력용 스캐너
    private sealed class FastScanner
    {
        private readonly Stream _stream;
        private readonly byte[] _buffer = new byte[1 << 16];
        private int _idx, _size;

        public FastScanner(Stream stream) => _stream = stream;

        private int ReadByte()
        {
            if (_idx >= _size)
            {
                _size = _stream.Read(_buffer, 0, _buffer.Length);
                _idx = 0;
                if (_size == 0) return -1;
            }
            return _buffer[_idx++];
        }

        public int NextInt()
        {
            int c;
            do c = ReadByte();
            while (c <= 32 && c != -1);

            int sign = 1;
            if (c == '-')
            {
                sign = -1;
                c = ReadByte();
            }

            int val = 0;
            while (c > 32 && c != -1)
            {
                val = val * 10 + (c - '0');
                c = ReadByte();
            }
            return val * sign;
        }

        public string NextString()
        {
            int c;
            do c = ReadByte();
            while (c <= 32 && c != -1);

            var sb = new StringBuilder();
            while (c > 32 && c != -1)
            {
                sb.Append((char)c);
                c = ReadByte();
            }
            return sb.ToString();
        }
    }

    public static void Main()
    {
        var fs = new FastScanner(Console.OpenStandardInput());
        int n = fs.NextInt();

        // 나이: 1~200
        StringBuilder[] bucket = new StringBuilder[201];

        for (int i = 0; i < n; i++)
        {
            int age = fs.NextInt();
            string name = fs.NextString();

            bucket[age] ??= new StringBuilder();
            bucket[age].Append(age).Append(' ').Append(name).Append('\n');
        }

        var output = new StringBuilder();
        for (int age = 1; age <= 200; age++)
        {
            if (bucket[age] != null)
                output.Append(bucket[age]);
        }

        Console.Write(output.ToString());
    }
}
