using System;
using System.Globalization;
using Microsoft.Office.Server.Search;

namespace Microsoft.Search.Administration.CommandLine;

internal abstract class ParameterValidator
{
	protected int m_numberOfFields = 1;

	internal virtual string Validate(Field[] fields)
	{
		if (fields == null)
		{
			throw new ArgumentException("fields");
		}
		string result = null;
		if (fields.Length != m_numberOfFields)
		{
			result = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.CommandLine_Validator_FieldCountIncorrect), new object[2] { m_numberOfFields, fields.Length });
		}
		return result;
	}

	internal virtual object ValidatedValue(string strIn)
	{
		string strFailureMessage = null;
		object result = ValidatedValue(strIn, ref strFailureMessage);
		if (strFailureMessage != null)
		{
			throw new FormatException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Exception_Validators_cs1), new object[1] { strFailureMessage }));
		}
		return result;
	}

	internal virtual object ValidatedValue(string strIn, ref string strFailureMessage)
	{
		return strIn;
	}
}
