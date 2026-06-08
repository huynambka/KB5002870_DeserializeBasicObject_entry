using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UserAgentSubstringsField : SPFieldMultiLineText
{
	public UserAgentSubstringsField(SPFieldCollection fields, string typeName)
		: base(fields, typeName)
	{
	}

	public override string GetValidatedString(object value)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		string pattern = "\r\n";
		if (Regex.Split(value.ToString(), pattern).Length > Microsoft.SharePoint.Publishing.Mobile.Constants.MaximumNumberOfUserAgentSubstringsPerChannel)
		{
			string formattedString = Resources.GetFormattedString("ErrorMobileDeviceChannelsMaximumUserAgentSubstringCountExceeded", Microsoft.SharePoint.Publishing.Mobile.Constants.MaximumNumberOfUserAgentSubstringsPerChannel);
			throw new SPFieldValidationException(formattedString);
		}
		return ((SPFieldMultiLineText)this).GetValidatedString(value);
	}
}
