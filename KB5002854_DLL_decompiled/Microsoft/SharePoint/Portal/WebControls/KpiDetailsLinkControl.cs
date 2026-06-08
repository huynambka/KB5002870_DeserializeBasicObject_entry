using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class KpiDetailsLinkControl : WebControl, INamingContainer, IValidator
{
	private AssetUrlSelector urlSelector;

	private InputFormCustomValidator detailLinkValidator;

	public string DetailsLinkUrl
	{
		get
		{
			EnsureChildControls();
			return urlSelector.AssetUrl;
		}
		set
		{
			EnsureChildControls();
			urlSelector.AssetUrl = value;
		}
	}

	string IValidator.ErrorMessage
	{
		get
		{
			EnsureChildControls();
			return detailLinkValidator.ErrorMessage;
		}
		set
		{
		}
	}

	bool IValidator.IsValid
	{
		get
		{
			EnsureChildControls();
			return detailLinkValidator.IsValid;
		}
		set
		{
		}
	}

	protected override void CreateChildControls()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		urlSelector = new AssetUrlSelector();
		urlSelector.ButtonType = ButtonType.Image;
		((Control)(object)urlSelector).ID = "TextBoxDetailPage";
		Controls.Add((Control)(object)urlSelector);
		detailLinkValidator = new InputFormCustomValidator();
		detailLinkValidator.ID = "DetailLinkValidator";
		detailLinkValidator.ServerValidate += ValidateDetailLink;
		Controls.Add(detailLinkValidator);
		base.CreateChildControls();
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		EnsureChildControls();
		((Control)(object)urlSelector).RenderControl(writer);
		writer.Write("<table class=\"ms-authoringcontrols\" width=\"100%\" border=\"0\">\r\n    <tr>\r\n        <td colspan=\"2\">");
		writer.WriteEncodedText(StringResourceManager.GetString((LocStringId)2384));
		writer.Write("</td>\r\n    </tr>\r\n    <tr>\r\n        <td class=\"ms-formspacer\"><img src=\"/_layouts/images/trans.gif\" style=\"width:10px;border-width:0px;\" alt=\"\" /></td>\r\n        <td>");
		writer.WriteEncodedText(StringResourceManager.GetString((LocStringId)2385));
		writer.Write("</td>\r\n    </tr>\r\n    <tr>\r\n        <td align=\"center\">");
		writer.WriteEncodedText(StringResourceManager.GetString((LocStringId)2386));
		writer.Write("</td><td><span dir=\"ltr\">");
		writer.WriteEncodedText(StringResourceManager.GetString((LocStringId)2387));
		writer.Write("</span></td>\r\n    </tr>\r\n</table>");
		detailLinkValidator.RenderControl(writer);
	}

	private void ValidateDetailLink(object sender, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (sender == null)
		{
			throw new ArgumentNullException("sender");
		}
		if (string.IsNullOrEmpty(urlSelector.AssetUrl))
		{
			args.IsValid = true;
			return;
		}
		args.IsValid = KPIHelper.isValidUrl(urlSelector.AssetUrl);
		if (!args.IsValid)
		{
			((InputFormCustomValidator)sender).ErrorMessage = StringResourceManager.GetString((LocStringId)2482);
		}
	}

	void IValidator.Validate()
	{
		EnsureChildControls();
		detailLinkValidator.Validate();
	}
}
