using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileAttachmentsField : SPMobileBaseFieldControl
{
	public SPFieldAttachments AttachmentsField => Field as SPFieldAttachments;

	protected override string TextLengthLimitKey => "mobile_attachmentsfieldtextlimit";

	protected override string SubControlNumberLimitKey => "mobile_attachmentsfieldnumberlimit";

	protected override bool IsEllipsisRenderingText => Value != null;

	protected override Control CreateControlForDisplay()
	{
		if (Convert.ToBoolean(ItemFieldValue, CultureInfo.InvariantCulture) && ListItem != null && Field != null)
		{
			Control control = new SPMobileControlContainer();
			SPAttachmentCollection attachments = ListItem.Attachments;
			string urlPrefix = attachments.UrlPrefix;
			int num = 0;
			foreach (string item in attachments)
			{
				if (NeedEllipsisRendering && num >= SubControlNumberLimit)
				{
					if (control.Controls.Count > 0)
					{
						LiteralText literalText = new LiteralText();
						literalText.Text = FieldValueSeparator;
						literalText.BreakAfter = false;
						control.Controls.Add(literalText);
					}
					LiteralText literalText2 = new LiteralText();
					literalText2.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileEllipsisSymbol");
					literalText2.BreakAfter = false;
					control.Controls.Add(literalText2);
					break;
				}
				num++;
				if (control.Controls.Count > 0)
				{
					LiteralText literalText3 = new LiteralText();
					literalText3.Text = FieldValueSeparator;
					literalText3.BreakAfter = false;
					control.Controls.Add(literalText3);
				}
				string text2 = item;
				if (NeedEllipsisRendering)
				{
					text2 = GetEllipsisString(item);
				}
				string url = SPHttpUtility.UrlPathEncode(urlPrefix + item, allowHashParameter: true, encodeUnicodeCharacters: true);
				url = SPMobileUtility.AppendMobileQueryString(url, redirectToMobilePage: true);
				if (SPMobileUtility.GetViewerForTheFile(url) != null)
				{
					url = SPMobileUtility.AppendSourceQueryString(url, SPMobileUtility.GetCurrentUrl());
				}
				Link link = new Link();
				link.Text = text2;
				link.NavigateUrl = SPHttpUtility.HtmlUrlAttributeEncode(url);
				link.BreakAfter = false;
				Link child = link;
				control.Controls.Add(child);
			}
			return control;
		}
		return null;
	}
}
