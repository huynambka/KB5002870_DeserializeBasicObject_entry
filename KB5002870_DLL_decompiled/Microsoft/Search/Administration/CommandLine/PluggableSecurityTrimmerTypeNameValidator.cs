using System;
using System.Globalization;
using Microsoft.Office.Server.Search;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Search.Administration.CommandLine;

internal class PluggableSecurityTrimmerTypeNameValidator : NonEmptyValidator
{
	internal override string Validate(Field[] fields)
	{
		string text = base.Validate(fields);
		if (text == null)
		{
			string value = fields[0].Value;
			Type type = null;
			try
			{
				type = Type.GetType(value, throwOnError: true);
			}
			catch
			{
				return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.stsadm_InvalidTrimmerType), new object[1] { fields[0].Value });
			}
			if (!typeof(ISecurityTrimmer2).IsAssignableFrom(type))
			{
				return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.stsadm_MissingTrimmerInterface), new object[1] { fields[0].Value });
			}
		}
		return text;
	}
}
