using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class AspxText : AspxControl
{
	private string _value;

	internal string Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	internal AspxText(AspxControl parentControl, string value, ConverterLogLocation logLocation)
		: base(parentControl, AspxControlType.Text, string.Empty, logLocation)
	{
		Value = value;
	}

	internal override AspxControl Clone(AspxControl parentControl, AspxDocument ownerDocument, Browser browser)
	{
		AspxText aspxText = new AspxText(parentControl, Value, base.LogLocation);
		CopyControlStateTo(aspxText, ownerDocument, browser);
		return aspxText;
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteStringOrNull(_value);
	}

	internal override void Deserialize(EnhancedBinaryReader reader, Solution solution, View view)
	{
		base.Deserialize(reader, solution, view);
		_value = reader.ReadStringOrNull();
	}
}
