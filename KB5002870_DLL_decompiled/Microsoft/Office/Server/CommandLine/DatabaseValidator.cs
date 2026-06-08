using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.Server.CommandLine;

internal class DatabaseValidator : ParameterValidator
{
	public DatabaseValidator()
	{
		m_numberOfFields = 4;
	}

	public override string Validate(Field[] fields)
	{
		string text = base.Validate(fields);
		if (text == null)
		{
			text = SspUtility.ValidateNewDatabase(SspUtility.MakeConnectionString(fields[0].Value, fields[1].Value, fields[2].Value, fields[3].Value));
		}
		return text;
	}
}
