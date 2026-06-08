using System;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppRegEditNewPage : AppRegPageBase
{
	protected TextBox TxtTitle;

	protected TextBox TxtDescription;

	protected TextBox TxtRedirectUri;

	protected CustomValidator CustValRedirectUri;

	internal static Uri ValidateAppUri(ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		string value = args.Value;
		value = value.Trim();
		if (value.Length == 0)
		{
			args.IsValid = true;
			return null;
		}
		args.IsValid = false;
		if (!Uri.TryCreate(value, UriKind.Absolute, out var result))
		{
			return null;
		}
		if (result.Scheme != Uri.UriSchemeHttp && result.Scheme != Uri.UriSchemeHttps)
		{
			return null;
		}
		args.IsValid = true;
		return result;
	}

	protected void CustValRedirectUri_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		ValidateAppUri(args);
	}
}
