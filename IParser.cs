using System;
using System.Collections.Generic;
using System.Text;

namespace MarkNinjaTool;

internal interface IParser
{
    public void Decode(string inputFilePath, string outputFilePath);
    public void Encode(string inputFilePath, string outputFilePath);
}
