using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class BaseRichUrlField : BaseRichField
{
	private BaseRichSelector mylclSelectorControl;

	protected virtual BaseRichSelector ChildSelectorControl
	{
		get
		{
			if (mylclSelectorControl == null)
			{
				if (ExpectedEditControlClassType.Equals(typeof(RichImageSelector)))
				{
					mylclSelectorControl = new RichImageSelector();
				}
				else
				{
					mylclSelectorControl = new RichLinkSelector();
				}
				mylclSelectorControl.ID = "DefaultDataHolderSelectorControl";
			}
			return mylclSelectorControl;
		}
	}

	[Browsable(true)]
	public bool AllowExternalUrls
	{
		get
		{
			return !base.ValidationContext.RestrictUrlsToSiteCollection;
		}
		set
		{
			if (value)
			{
				base.ValidationContext.RestrictUrlsToSiteCollection = false;
				base.ValidationContext.GuidOfThisSiteCollection = Guid.Empty;
			}
			else
			{
				base.ValidationContext.RestrictUrlsToSiteCollection = true;
			}
		}
	}

	public override string Text => ChildSelectorControl.Value.ToString();

	protected override void PopulateEditControlFields(object editControl)
	{
		if (editControl is BaseRichSelector baseRichSelector)
		{
			baseRichSelector.Value = ((BaseFieldControl)this).Value as HtmlTagValue;
			if (base.ValidationContext.RestrictUrlsToSiteCollection)
			{
				base.ValidationContext.GuidOfThisSiteCollection = BaseRichField.DefaultValidSiteId(((TemplateBasedControl)this).Web.Site);
			}
			baseRichSelector.DefaultAssetLocation = base.DefaultAssetLocation;
			mylclSelectorControl = baseRichSelector;
		}
	}
}
