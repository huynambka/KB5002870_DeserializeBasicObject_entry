using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class StringConverter : PCSTypeConverter<StringConverter>
{
	private StringConverter()
	{
	}

	internal override BaseValue Convert(object inputValue)
	{
		StringValue result = null;
		if (inputValue is string data)
		{
			result = new StringValue(data);
		}
		return result;
	}

	internal static bool IsValidString(object data)
	{
		if (data is string)
		{
			return true;
		}
		return false;
	}
}
