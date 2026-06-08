using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal abstract class PCSTypeConverter<T> where T : PCSTypeConverter<T>
{
	private static T m_instance = (T)Activator.CreateInstance(typeof(T), nonPublic: true);

	internal static T Instance => m_instance;

	internal virtual BaseValue Convert(TextConverter textConv, ref Property property, object inputValue)
	{
		throw new NotImplementedException();
	}

	internal abstract BaseValue Convert(object inputValue);

	protected virtual object Convert(TextConverter textConv, ConversionType convType, object inputValue)
	{
		if (textConv == null)
		{
			return inputValue;
		}
		if (!textConv.TryParse(convType, inputValue.ToString(), out var result))
		{
			ObjectDeserializer.Deserialize(convType, inputValue.ToString(), out result);
		}
		return result;
	}

	protected virtual ConversionType GetConversionType(Property property)
	{
		return (ConversionType)property.Type;
	}

	internal virtual bool IsValid(Property property)
	{
		throw new NotImplementedException();
	}
}
