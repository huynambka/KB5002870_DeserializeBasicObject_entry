using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AboutUsWebPart : WebPart
{
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		((WebPart)this).RenderWebPart(output);
		SPWeb web = SPContext.Current.Web;
		if (!CommunityUtils.IsCommunitySiteFeatureActivated(web))
		{
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteEncodedText(StringResourceManager.GetString((LocStringId)8147));
			output.RenderEndTag();
			return;
		}
		DateTime dateTime = ((!web.AllProperties.ContainsKey(CommunitiesConstants.CommunityEstablishedDateKey)) ? web.Created : ((DateTime)web.AllProperties[CommunitiesConstants.CommunityEstablishedDateKey]));
		output.AddAttribute("class", "ms-metadata ms-comm-aboutUsEstablishedLabel");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteEncodedText(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8136), new object[1] { SPUtility.FormatDate(web, dateTime, (SPDateFormat)1) }));
		output.RenderEndTag();
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}
}
