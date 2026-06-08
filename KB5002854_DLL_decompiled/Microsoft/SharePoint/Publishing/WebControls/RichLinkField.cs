using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RichLinkField : BaseRichUrlField
{
	protected override string DefaultTemplateName => "RichLinkField";

	protected override Type ExpectedSPFieldClassType => typeof(LinkField);

	public override object Value
	{
		get
		{
			return ChildSelectorControl.Value;
		}
		set
		{
			ChildSelectorControl.Value = value as LinkFieldValue;
		}
	}

	protected override Type ExpectedEditControlClassType => typeof(RichLinkSelector);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (((BaseFieldControl)this).IsValid && ((FieldMetadata)this).Field is LinkField linkField)
		{
			HtmlValidationContext htmlValidationContext = base.ValidationContext;
			htmlValidationContext.SetDefaultLinkValueConstraints();
			LinkFieldValue linkFieldValue = ((BaseFieldControl)this).Value as LinkFieldValue;
			if (linkFieldValue == null)
			{
				linkFieldValue = new LinkFieldValue();
			}
			bool tagsWereDropped = false;
			bool urlsWereDropped = false;
			LinkFieldValue linkFieldValue2 = htmlValidationContext.ValidateLinkValue(linkFieldValue, out tagsWereDropped, out urlsWereDropped);
			if (tagsWereDropped || urlsWereDropped)
			{
				((BaseFieldControl)this).IsValid = false;
				((BaseFieldControl)this).ErrorMessage = htmlValidationContext.AllowedTagsLinkSettingsMessage;
			}
			else if (string.IsNullOrEmpty(linkFieldValue2.ToString()) && ((SPField)linkField).Required)
			{
				((BaseFieldControl)this).IsValid = false;
				((BaseFieldControl)this).ErrorMessage = Resources.GetString("FieldControlsValidationRequiredContent");
			}
			else
			{
				((BaseFieldControl)this).IsValid = true;
				((BaseFieldControl)this).ErrorMessage = string.Empty;
			}
			if (!((BaseFieldControl)this).IsValid)
			{
				ULS.SendTraceTag(926442345u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "{0} OSafe validation failed by dropping tags[{1}] or urls[{2}] or emptyRequiredValue[{3}]. TagSettings[{4}] URLSettings[{5}].", base.tracingIdentifier, tagsWereDropped.ToString(CultureInfo.InvariantCulture), urlsWereDropped.ToString(CultureInfo.InvariantCulture), (string.IsNullOrEmpty(linkFieldValue2.ToString()) && ((SPField)linkField).Required).ToString(CultureInfo.InvariantCulture), htmlValidationContext.AllowedTagsSettingsMessage, HtmlValidationContext.ValidSiteSettingMessage);
			}
		}
	}
}
