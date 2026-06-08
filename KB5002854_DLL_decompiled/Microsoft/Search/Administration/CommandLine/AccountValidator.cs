using System.Globalization;
using System.Security.Principal;
using Microsoft.Office.Server.Search;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Search.Administration.CommandLine;

internal class AccountValidator : NonEmptyValidator
{
	internal override string Validate(Field[] fields)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		string text = base.Validate(fields);
		if (text == null)
		{
			string value = fields[0].Value;
			IdentityType identityType;
			try
			{
				identityType = SearchAdminUtils.GetIdentityType(value);
			}
			catch (IdentityNotMappedException)
			{
				return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidValueErrorText), new object[1] { value });
			}
			if ((int)SPServer.LocalServerRole != 3 && (int)identityType != 3)
			{
				return StringResourceManager.GetString(LocStringId.SearchServiceInstance_NonBuiltinAccount);
			}
		}
		return text;
	}
}
