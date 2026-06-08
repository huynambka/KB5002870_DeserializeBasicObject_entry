using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Search.Administration.CommandLine;

internal class LocationValidator : RegexValidator
{
	internal LocationValidator()
		: base("^[a-zA-Z]:(\\\\[a-zA-Z0-9-._ ]+)+\\\\?$", RegexValidationType.Legal)
	{
	}

	internal override string Validate(Field[] fields)
	{
		string text = base.Validate(fields);
		if (text == null)
		{
			string value = fields[0].Value;
			value = value.Trim();
			SearchAdminUtils.ValidateApplicationPath(value, int.Parse("60000000"));
		}
		return text;
	}
}
