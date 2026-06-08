using System;
using System.ComponentModel;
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
public class RichImageField : BaseRichUrlField
{
	private int displayHeight;

	private int displayWidth;

	private string mylclDefaultAssetImageLocation;

	protected override string DefaultTemplateName => "RichImageField";

	protected override Type ExpectedSPFieldClassType => typeof(ImageField);

	public override object Value
	{
		get
		{
			return ChildSelectorControl.Value;
		}
		set
		{
			ChildSelectorControl.Value = value as ImageFieldValue;
		}
	}

	[Browsable(true)]
	[Category("Rendition Properties")]
	public int DisplayHeight
	{
		get
		{
			return displayHeight;
		}
		set
		{
			displayHeight = value;
		}
	}

	[Browsable(true)]
	[Category("Rendition Properties")]
	public int DisplayWidth
	{
		get
		{
			return displayWidth;
		}
		set
		{
			displayWidth = value;
		}
	}

	[Browsable(true)]
	[Category("Rendition Properties")]
	[DefaultValue(-1)]
	public int RenditionId { get; set; }

	[Browsable(true)]
	public bool AllowHyperlinks
	{
		get
		{
			return base.ValidationContext.AllowHyperlinks;
		}
		set
		{
			base.ValidationContext.AllowHyperlinks = value;
		}
	}

	[Browsable(true)]
	public string DefaultAssetImageLocation
	{
		get
		{
			return mylclDefaultAssetImageLocation;
		}
		set
		{
			mylclDefaultAssetImageLocation = value;
		}
	}

	protected override Type ExpectedEditControlClassType => typeof(RichImageSelector);

	public RichImageField()
	{
		RenditionId = -1;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (((BaseFieldControl)this).IsValid && ((FieldMetadata)this).Field is ImageField imageField)
		{
			HtmlValidationContext htmlValidationContext = base.ValidationContext;
			htmlValidationContext.SetDefaultImageValueConstraints();
			ImageFieldValue imageFieldValue = ((BaseFieldControl)this).Value as ImageFieldValue;
			if (imageFieldValue == null)
			{
				imageFieldValue = new ImageFieldValue();
			}
			bool tagsWereDropped = false;
			bool urlsWereDropped = false;
			ImageFieldValue imageFieldValue2 = htmlValidationContext.ValidateImageValue(imageFieldValue, out tagsWereDropped, out urlsWereDropped);
			if (tagsWereDropped || urlsWereDropped)
			{
				((BaseFieldControl)this).IsValid = false;
				((BaseFieldControl)this).ErrorMessage = htmlValidationContext.AllowedTagsImageSettingsMessage;
			}
			else if (string.IsNullOrEmpty(imageFieldValue2.ToString()) && ((SPField)imageField).Required)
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
				ULS.SendTraceTag(926442344u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "{0} OSafe validation failed by dropping tags[{1}] or urls[{2}] or emptyRequiredValue[{3}]. TagSettings[{4}] URLSettings[{5}].", base.tracingIdentifier, tagsWereDropped.ToString(CultureInfo.InvariantCulture), urlsWereDropped.ToString(CultureInfo.InvariantCulture), (string.IsNullOrEmpty(imageFieldValue2.ToString()) && ((SPField)imageField).Required).ToString(CultureInfo.InvariantCulture), htmlValidationContext.AllowedTagsSettingsMessage, HtmlValidationContext.ValidSiteSettingMessage);
			}
		}
	}

	protected override void PopulateEditControlFields(object editControl)
	{
		RichImageSelector richImageSelector = editControl as RichImageSelector;
		richImageSelector.Field = this;
		if (richImageSelector != null)
		{
			richImageSelector.DefaultAssetImageLocation = DefaultAssetImageLocation;
		}
		base.PopulateEditControlFields((object)richImageSelector);
	}
}
