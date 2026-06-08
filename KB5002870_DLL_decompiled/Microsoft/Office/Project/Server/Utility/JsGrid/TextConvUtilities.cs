using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal static class TextConvUtilities
{
	public static ConversionType? GetConversionType(string fieldSQLName, IEnumerable<string> tableSQLNames, IEnumerable<Entity> entities)
	{
		if (entities != null)
		{
			foreach (Entity entity in entities)
			{
				foreach (string tableSQLName in tableSQLNames)
				{
					Property property = entity.GetProperty(tableSQLName + '.' + fieldSQLName);
					if (property != null)
					{
						return GetConversionType((int)property.Type);
					}
				}
			}
		}
		return null;
	}

	private static ConversionType? GetConversionType(int type)
	{
		ConversionType? result = null;
		try
		{
			result = (ConversionType)Enum.ToObject(typeof(ConversionType), type);
			return result;
		}
		catch (InvalidCastException)
		{
		}
		catch (ArgumentException)
		{
		}
		return result;
	}
}
