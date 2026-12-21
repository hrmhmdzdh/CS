//Find The Binary
//Create a function FindBinaryString(string segment, string xml, string binary)
// that passes in a binary string (binary),
// and returns a binary string expressing the desired segment (segment)
// after it has been manipulated according to a defined multiplier.
// The segment is defined in an XML string (xml). Each value has a size of 1 byte.
// If any of the elements/attributes in the XML are non-existent,
// or the binary does not contain both start and end segment values,
// return 0 as a 1 byte binary string.

using System;
using System.Xml.Linq;
using System.Linq;

class Program
{
    static void Main()
    {
        string xml = @"
        <scalings>
            <scaling name=""SegmentOne"" outmult=""x*2"" />
        </scalings>
        <segments>
            <segment name=""SegmentOne"" scaling=""SegmentOne"" start=""2"" end=""5"" />
        </segments>";

        Console.Write("Enter binary: ");
        string binary = Console.ReadLine();

        Console.WriteLine(FindBinaryString("SegmentOne", xml, binary));
    }

    static string FindBinaryString(string segment, string xml, string binary)
    {
        const string error = "00000000";

        XElement root = XElement.Parse("<root>" + xml + "</root>");

        var selectedSegment = root.Descendants("segment")
            .FirstOrDefault(s => (string)s.Attribute("name") == segment);

        if (selectedSegment == null)
            return error;

        var scaling = root.Descendants("scaling")
            .FirstOrDefault(s => (string)s.Attribute("name") ==
                                 (string)selectedSegment.Attribute("scaling"));

        if (scaling == null)
            return error;

        string multiplier = (string)scaling.Attribute("outmult");

        if (!int.TryParse((string)selectedSegment.Attribute("start"), out int start)
            || !int.TryParse((string)selectedSegment.Attribute("end"), out int end)
            || multiplier == null)
            return error;

        if (!multiplier.StartsWith("x*") ||
            !int.TryParse(multiplier.Substring(2), out int factor))
            return error;

        if (binary.Length % 8 != 0)
            return error;

        int[] numbers = new int[binary.Length / 8];

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = Convert.ToInt32(binary.Substring(i * 8, 8), 2);
        }

        int startIndex = Array.IndexOf(numbers, start);
        int endIndex = Array.IndexOf(numbers, end);

        if (startIndex == -1 || endIndex == -1 || endIndex < startIndex)
            return error;

        string result = "";

        for (int i = startIndex; i <= endIndex; i++)
        {
            int value = numbers[i] * factor;
            result += Convert.ToString(value, 2).PadLeft(8, '0');
        }

        return result;
    }
}