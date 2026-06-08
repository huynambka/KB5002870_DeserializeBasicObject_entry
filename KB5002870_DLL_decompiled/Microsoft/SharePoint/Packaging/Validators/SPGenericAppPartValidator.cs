using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Packaging.Validators;

internal class SPGenericAppPartValidator : IAppPartValidator
{
	public bool IsValid(SPAppPart appPart, out string[] validationErrors)
	{
		List<string> list = new List<string>(4);
		bool result = true;
		if (appPart.AppPartId == Guid.Empty)
		{
			result = false;
			string item = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPartConfigInvalidId", appPart.AppPartId);
			list.Add(item);
		}
		validationErrors = list.ToArray();
		return result;
	}
}
