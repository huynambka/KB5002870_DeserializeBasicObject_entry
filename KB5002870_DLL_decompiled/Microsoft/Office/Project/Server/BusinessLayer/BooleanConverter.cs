using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class BooleanConverter : PCSTypeConverter<BooleanConverter>
{
	private BooleanConverter()
	{
	}

	internal override BaseValue Convert(TextConverter textConv, ref Property property, object inputValue)
	{
		object inputValue2 = Convert(textConv, GetConversionType(property), inputValue);
		return Convert(inputValue2);
	}

	internal override BaseValue Convert(object inputValue)
	{
		BooleanValue result = null;
		if (inputValue != null && bool.TryParse(inputValue.ToString(), out var result2))
		{
			result = new BooleanValue(result2);
		}
		return result;
	}

	protected override ConversionType GetConversionType(Property property)
	{
		if (property.WinprojPid == 188744960)
		{
			return ConversionType.TaskMode;
		}
		return base.GetConversionType(property);
	}

	internal override bool IsValid(Property property)
	{
		switch (property.Type)
		{
		case PropertyType.BoolEng96:
		case PropertyType.YesNoEng96:
			return true;
		default:
			return false;
		}
	}
}
