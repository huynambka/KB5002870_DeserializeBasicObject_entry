using Microsoft.Office.Server.Search;

namespace Microsoft.Search.Administration.CommandLine;

internal class NonEmptyValidator : ParameterValidator
{
	internal NonEmptyValidator()
	{
	}

	internal NonEmptyValidator(int numberOfFields)
	{
		m_numberOfFields = numberOfFields;
	}

	internal override string Validate(Field[] fields)
	{
		string text = base.Validate(fields);
		if (text == null)
		{
			foreach (Field field in fields)
			{
				string value = field.Value;
				if (value != null && value.Trim().Length == 0)
				{
					text = StringResourceManager.GetString(LocStringId.MissingValueErrorText);
					break;
				}
			}
		}
		return text;
	}
}
