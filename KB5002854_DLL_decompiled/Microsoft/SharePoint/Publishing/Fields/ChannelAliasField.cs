using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ChannelAliasField : SPFieldText
{
	private const int MaximumChannelAliasLength = 20;

	private static Regex alphanumericTextMatcher = new Regex("^[0-9a-zA-Z]+$", RegexOptions.Compiled);

	public ChannelAliasField(SPFieldCollection fields, string typeName)
		: base(fields, typeName)
	{
	}

	public override string GetValidatedString(object value)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (!alphanumericTextMatcher.IsMatch(value.ToString()) || value.ToString().Length > 20)
		{
			string formattedString = Resources.GetFormattedString("ErrorMobileInvalidChannelAliasFormat", 20);
			throw new SPFieldValidationException(formattedString);
		}
		return ((SPField)this).GetValidatedString(value);
	}
}
