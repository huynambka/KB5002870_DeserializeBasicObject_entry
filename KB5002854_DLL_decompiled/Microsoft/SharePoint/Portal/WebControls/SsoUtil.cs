using System.Globalization;
using System.Web.UI;
using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class SsoUtil
{
	public static void RenderCredentialCollectionLink(HtmlTextWriter writer, SecureStoreCredentialsNotFoundException e)
	{
		string text = ((e.CredentialManagementUrl != null) ? e.CredentialManagementUrl.ToString() : string.Empty);
		string value = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2186), new object[2] { text, e.TargetApplicationId });
		writer.Write(value);
	}
}
