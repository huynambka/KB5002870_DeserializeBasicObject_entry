using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class DoubleConverter : PCSTypeConverter<DoubleConverter>
{
	private DoubleConverter()
	{
	}

	internal override BaseValue Convert(TextConverter textConv, ref Property property, object inputValue)
	{
		double result = 0.0;
		object obj = Convert(textConv, GetConversionType(property), inputValue);
		if (obj != null && double.TryParse(obj.ToString(), out result))
		{
			if (property.Type == PropertyType.CostEng96)
			{
				result *= 100.0;
			}
			else if (property.Type == PropertyType.UnitsEng96)
			{
				result /= 10000.0;
			}
		}
		return Convert(result);
	}

	internal override BaseValue Convert(object inputValue)
	{
		DoubleValue result = null;
		if (inputValue != null && double.TryParse(inputValue.ToString(), out var result2))
		{
			result = new DoubleValue(result2);
		}
		return result;
	}

	internal override bool IsValid(Property property)
	{
		switch (property.Type)
		{
		case PropertyType.PriorityEng96:
		case PropertyType.PercentEng96:
		case PropertyType.WorkEng96:
		case PropertyType.CostEng96:
		case PropertyType.WorkRateEng96:
		case PropertyType.CostRateEng96:
		case PropertyType.UnitsEng96:
		case PropertyType.AccrualEng96:
		case PropertyType.NumberEng96:
		case PropertyType.DoubleEng96:
		case PropertyType.WordEng96:
		case PropertyType.LongEng96:
		case PropertyType.R8PctEng96:
		case PropertyType.SimpleRateEng96:
		case PropertyType.TSMaterialWork:
			return true;
		default:
			return false;
		}
	}
}
