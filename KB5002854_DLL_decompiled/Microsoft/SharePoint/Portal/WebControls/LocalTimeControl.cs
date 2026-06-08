using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LocalTimeControl : WebControl, IDesignTimeHtmlProvider
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		CssRegistration.Register("Themable/portal.css");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(Page);
		UserProfile userProfile = ((Page is IPersonalPage) ? ((IPersonalPage)Page).Profile : profilePropertyLoader?.ProfileLoaded);
		if (userProfile != null)
		{
			UserProfileValueCollection userProfileValueCollection = userProfile["SPS-TimeZone"];
			if (userProfileValueCollection.PrivacyCheck(MySitePublicWebPartPage.GetEffectivePrivacy(Page)))
			{
				SPTimeZone timeZone = (SPTimeZone)userProfileValueCollection.Value;
				Render(output, timeZone);
			}
		}
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		StringWriter stringWriter = new StringWriter();
		Render(new HtmlTextWriter(stringWriter), SPContext.Current.Web.RegionalSettings.TimeZone);
		return stringWriter.ToString();
	}

	private static void Render(HtmlTextWriter output, SPTimeZone timeZone)
	{
		if (timeZone == null)
		{
			output.Write("<div><br/></div>");
			return;
		}
		string text = timeZone.UTCToLocalTime(DateTime.UtcNow).ToShortTimeString();
		string description = timeZone.Description;
		string format = StringResourceManager.GetString((LocStringId)8069);
		format = string.Format(CultureInfo.CurrentCulture, format, new object[2] { text, description });
		output.Write("<div title='" + HttpEncodingUtility.HtmlAttributeEncode(format) + "'>");
		output.Write(SPHttpUtility.HtmlEncode(text));
		output.Write("</div>");
	}
}
