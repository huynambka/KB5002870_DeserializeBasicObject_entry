using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class LongConverter : PCSTypeConverter<LongConverter>
{
	private LongConverter()
	{
	}

	internal override BaseValue Convert(TextConverter textConv, ref Property property, object inputValue)
	{
		object inputValue2 = Convert(textConv, GetConversionType(property), inputValue);
		return Convert(inputValue2);
	}

	internal override BaseValue Convert(object inputValue)
	{
		LongValue result = null;
		if (inputValue != null && long.TryParse(inputValue.ToString(), out var result2))
		{
			result = new LongValue(result2);
		}
		return result;
	}

	internal override bool IsValid(Property property)
	{
		switch (property.Type)
		{
		case PropertyType.ConsTypeEng96:
		case PropertyType.ContourTypeEng96:
		case PropertyType.LinkEng96:
		case PropertyType.TaskTypeEng96:
		case PropertyType.IndicatorEng96:
		case PropertyType.ExIdEng96:
		case PropertyType.BlankExIdEng96:
		case PropertyType.WGUserEng96:
		case PropertyType.RateTableEng96:
		case PropertyType.RscTypeEng96:
		case PropertyType.Enum1Eng96:
		case PropertyType.Enum2Eng96:
		case PropertyType.Enum3Eng96:
		case PropertyType.TaskStatusEng96:
		case PropertyType.DemReqEng96:
		case PropertyType.EVMethEng96:
		case PropertyType.BookingEng96:
		case PropertyType.MultiCurrencyEng96:
		case PropertyType.NumTypesEng96:
			return true;
		default:
			return false;
		}
	}
}
