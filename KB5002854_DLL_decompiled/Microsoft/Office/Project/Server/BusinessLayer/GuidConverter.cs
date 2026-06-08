using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class GuidConverter : PCSTypeConverter<GuidConverter>
{
	private GuidConverter()
	{
	}

	internal override BaseValue Convert(TextConverter textConv, ref Property property, object inputValue)
	{
		object inputValue2 = Convert(textConv, GetConversionType(property), inputValue);
		return Convert(inputValue2);
	}

	internal override BaseValue Convert(object inputValue)
	{
		GuidValue result = null;
		if (inputValue != null && Guid.TryParse(inputValue.ToString(), out var result2))
		{
			result = new GuidValue(result2);
		}
		return result;
	}

	internal override bool IsValid(Property property)
	{
		PropertyType type = property.Type;
		if (type == PropertyType.UidEng96 || type == PropertyType.GuidEng96)
		{
			return true;
		}
		return false;
	}
}
