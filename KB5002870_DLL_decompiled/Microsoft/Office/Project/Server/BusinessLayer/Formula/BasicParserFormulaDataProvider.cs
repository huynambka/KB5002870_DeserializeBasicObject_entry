using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class BasicParserFormulaDataProvider : IParserFormulaDataProvider
{
	public int GetField(int entityId, string name)
	{
		try
		{
			return System.Convert.ToInt32(name.Substring(4));
		}
		catch (FormatException innerException)
		{
			throw new ParseException("The field reference has an invalid format", innerException);
		}
	}

	public int GetFieldType(Guid entityUid, string name)
	{
		return 0;
	}

	public virtual int GetEntityTypeFromPropId(int propId)
	{
		return -1;
	}
}
