using System.Data;

namespace Microsoft.SharePoint.Administration;

internal struct RUMColl
{
	public delegate object TryParseTypeOrDefaultValue(string value);

	public string name;

	public SqlDbType dbType;

	public object defaultValue;

	public TryParseTypeOrDefaultValue tryParseTypeOrDefaultValue;

	internal RUMColl(string aName, SqlDbType adbType, object aDefaultValue, TryParseTypeOrDefaultValue aTryParseTypeOrDefaultValue)
	{
		name = aName;
		dbType = adbType;
		defaultValue = aDefaultValue;
		tryParseTypeOrDefaultValue = aTryParseTypeOrDefaultValue;
	}
}
