using Microsoft.Office.Server.Search;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Search.Administration.CommandLine;

internal class ExistingSearchAppValidator : ParameterValidator
{
	internal override string Validate(Field[] fields)
	{
		string text = base.Validate(fields);
		if (text == null && (SPPersistedObject)(object)SearchServiceApplication.GetApplicationByName(fields[0].Value) == (SPPersistedObject)null)
		{
			text = StringResourceManager.GetString(LocStringId.InvalidSearchAppName);
		}
		return text;
	}
}
