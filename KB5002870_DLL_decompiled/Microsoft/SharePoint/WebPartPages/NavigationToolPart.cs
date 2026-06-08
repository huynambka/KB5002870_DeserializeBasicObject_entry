using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class NavigationToolPart : ToolPart
{
	private SPMenuCollection.MenuName _parentMenuName;

	private System.Web.UI.WebControls.WebParts.WebPart _parentWebPart;

	private bool _addSeparator;

	public NavigationToolPart(SPMenuCollection.MenuName ParentMenuName)
	{
		_parentMenuName = ParentMenuName;
		Title = SPMenuCollection.GetTitle(ParentMenuName);
		ChromeType = PartChromeType.None;
	}

	internal NavigationToolPart(SPMenuCollection.MenuName ParentMenuName, bool AddSeparator)
		: this(ParentMenuName)
	{
		_addSeparator = AddSeparator;
	}

	internal NavigationToolPart(SPMenuCollection.MenuName ParentMenuName, System.Web.UI.WebControls.WebParts.WebPart ParentWebPart)
		: this(ParentMenuName)
	{
		_parentWebPart = ParentWebPart;
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		if (_addSeparator)
		{
			output.Write("<div style='width:100%' class='UserDottedLine' ></div>");
		}
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-bold", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Span);
		output.Write(SPHttpUtility.HtmlEncode(Title));
		output.RenderEndTag();
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (_parentMenuName == SPMenuCollection.MenuName.WebPart && _parentWebPart != null)
		{
			SPWebPartManager sPWebPartManager = WebPartManager.GetCurrentWebPartManager(Page) as SPWebPartManager;
			Menu menu = null;
			if (_parentWebPart.Zone != null)
			{
				SPAttachedProperty sPAttachedProperty = sPWebPartManager?.AttachedProperties.Get(_parentWebPart, SPChrome.ChromeSettingsLabel);
				SPChromeSettings spChromeSettings = ((sPAttachedProperty == null) ? null : ((SPChromeSettings)sPAttachedProperty.Value));
				SPChrome sPChrome = ((WebPartZone)_parentWebPart.Zone).WebPartChrome as SPChrome;
				menu = sPChrome.GetMenu(_parentWebPart, spChromeSettings, dontUseDefaultMenu: true);
			}
			else
			{
				SPChrome.SPChromeHelper sPChromeHelper = new SPChrome.SPChromeHelper(null, sPWebPartManager, base.Web, designTimeHtml: false);
				menu = sPChromeHelper.GetMenu(_parentWebPart, null, dontUseDefaultMenu: true);
			}
			menu.RenderAsNavigation(output, _parentWebPart);
		}
		else
		{
			SPMenuCollection.Render(_parentMenuName, output, renderPopup: false, base.WebPartManager as SPWebPartManager, null);
		}
		output.RenderEndTag();
		RenderChildren(output);
	}

	public override void ApplyChanges()
	{
	}
}
