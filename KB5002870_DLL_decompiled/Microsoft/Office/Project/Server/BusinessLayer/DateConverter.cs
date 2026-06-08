using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class DateConverter : PCSTypeConverter<DateConverter>
{
	private DateConverter()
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
		DateValue result = null;
		if (inputValue != null)
		{
			result = ((!long.TryParse(inputValue.ToString(), out var result2)) ? new DateValue(inputValue.ToString(), 0L) : new DateValue(null, result2));
		}
		return result;
	}

	protected override object Convert(TextConverter textConv, ConversionType convType, object inputValue)
	{
		DateTime result = default(DateTime);
		bool flag = false;
		if (textConv == null)
		{
			DateTime? dateTime = inputValue as DateTime?;
			if (dateTime.HasValue)
			{
				flag = true;
				result = dateTime.Value;
			}
		}
		else
		{
			MissingTimeAction missingTimeAction = ((convType != ConversionType.FinishDate) ? MissingTimeAction.DefaultStart : MissingTimeAction.DefaultFinish);
			flag = inputValue != null && textConv.Date.TryParse(inputValue.ToString(), missingTimeAction, out result);
		}
		if (flag)
		{
			return GeneralConvert.WinProjDateFromDateTime(result);
		}
		if (inputValue == null)
		{
			return string.Empty;
		}
		return inputValue.ToString();
	}

	internal override bool IsValid(Property property)
	{
		PropertyType type = property.Type;
		if (type == PropertyType.DateEng96 || type == PropertyType.FinishDateEng96)
		{
			return true;
		}
		return false;
	}

	private static Property ConvertToTextProperty(Property property)
	{
		return property.WinprojPid switch
		{
			188744963 => new Property(property.Type, 188744965, property.DatabaseColumnName), 
			188744964 => new Property(property.Type, 188744966, property.DatabaseColumnName), 
			_ => property, 
		};
	}
}
