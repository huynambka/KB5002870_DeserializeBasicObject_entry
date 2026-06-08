using System;
using System.Globalization;

namespace Microsoft.OData.Edm.Csdl;

public class CsdlLocation : EdmLocation
{
	public string Source { get; private set; }

	public int LineNumber { get; private set; }

	public int LinePosition { get; private set; }

	internal CsdlLocation(int number, int position)
		: this(null, number, position)
	{
	}

	internal CsdlLocation(string source, int number, int position)
	{
		Source = source;
		LineNumber = number;
		LinePosition = position;
	}

	public override string ToString()
	{
		return "(" + Convert.ToString(LineNumber, CultureInfo.InvariantCulture) + ", " + Convert.ToString(LinePosition, CultureInfo.InvariantCulture) + ")";
	}
}
