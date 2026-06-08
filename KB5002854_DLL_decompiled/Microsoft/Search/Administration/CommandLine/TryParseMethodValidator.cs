using System;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Server.Search;

namespace Microsoft.Search.Administration.CommandLine;

internal class TryParseMethodValidator : NonEmptyValidator
{
	private Type typeToParse;

	private MethodInfo tryParseMethodInfo;

	internal TryParseMethodValidator(Type typeToParse)
		: base(1)
	{
		if (typeToParse == null)
		{
			throw new ArgumentNullException("typeToParse");
		}
		try
		{
			tryParseMethodInfo = typeToParse.GetMethod("TryParse", BindingFlags.Static | BindingFlags.Public, null, new Type[2]
			{
				typeof(string),
				Type.GetType(typeToParse.FullName + "&", throwOnError: true)
			}, null);
		}
		catch (Exception inner)
		{
			throw new InvalidProgramException("Type '" + typeToParse.FullName + "' does not have a 'TryParse' method.", inner);
		}
		this.typeToParse = typeToParse;
	}

	internal override string Validate(Field[] fields)
	{
		string text = base.Validate(fields);
		if (text == null)
		{
			object obj = null;
			if (!(bool)tryParseMethodInfo.Invoke(null, new object[2]
			{
				fields[0].Value,
				obj
			}))
			{
				return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidValueErrorText), new object[1] { fields[0].Value });
			}
		}
		return text;
	}
}
