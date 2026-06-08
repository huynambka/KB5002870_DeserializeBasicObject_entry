using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class DurationConverter : PCSTypeConverter<DurationConverter>
{
	private DurationConverter()
	{
	}

	internal override BaseValue Convert(TextConverter textConv, ref Property property, object inputValue)
	{
		object obj = Convert(textConv, GetConversionType(property), inputValue);
		if (obj is string)
		{
			property = ConvertToTextProperty(property);
		}
		return Convert(obj);
	}

	internal override BaseValue Convert(object inputValue)
	{
		DurationValue result = null;
		if (inputValue != null)
		{
			result = ((!(inputValue is Tuple<int, DurationFormatType> { Item1: var item } tuple) || !long.TryParse(item.ToString(), out var result2)) ? new DurationValue(inputValue.ToString(), 0L, 21) : new DurationValue(null, result2, (short)tuple.Item2));
		}
		return result;
	}

	protected override object Convert(TextConverter textConv, ConversionType convType, object inputValue)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		DurationFormatType type = DurationFormatType.Days;
		bool flag = false;
		if (textConv == null)
		{
			RelTime? val = inputValue as RelTime?;
			if (val.HasValue)
			{
				inputValue = val.Value.Units;
			}
			type = DurationFormatType.Days;
			flag = inputValue != null && int.TryParse(inputValue.ToString(), out result);
		}
		else
		{
			flag = inputValue != null && textConv.Duration.TryParse(inputValue.ToString(), out result, out var _, out type);
		}
		if (flag)
		{
			return new Tuple<int, DurationFormatType>(result, type);
		}
		if (inputValue == null)
		{
			return string.Empty;
		}
		return inputValue.ToString();
	}

	internal override bool IsValid(Property property)
	{
		switch (property.Type)
		{
		case PropertyType.DurationEng96:
		case PropertyType.DurOffset:
		case PropertyType.ElapedDurEng96:
			return true;
		default:
			return false;
		}
	}

	private static Property ConvertToTextProperty(Property property)
	{
		int winprojPid = property.WinprojPid;
		if (winprojPid == 188744968)
		{
			return new Property(property.Type, 188744967, property.DatabaseColumnName);
		}
		return property;
	}
}
