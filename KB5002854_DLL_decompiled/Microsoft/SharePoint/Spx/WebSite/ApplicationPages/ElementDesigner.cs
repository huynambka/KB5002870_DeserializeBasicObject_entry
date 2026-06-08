using System.Collections;
using System.ComponentModel.Design;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.Design;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public sealed class ElementDesigner : IControlDesignerTag, IControlDesignerView
{
	private const string ControlUserDataKey = "EZWeb_ElementDesigner";

	private IDesignerHost designerHost;

	private Page page;

	private Control control;

	private ControlDesigner controlDesigner;

	private string outerHtml;

	bool IControlDesignerTag.IsDirty => false;

	DesignerRegion IControlDesignerView.ContainingRegion => null;

	IDesigner IControlDesignerView.NamingContainerDesigner => null;

	bool IControlDesignerView.SupportsRegions => false;

	internal ControlDesigner Designer => controlDesigner;

	internal Control Control => control;

	event ViewEventHandler IControlDesignerView.ViewEvent
	{
		add
		{
		}
		remove
		{
		}
	}

	internal ElementDesigner(Control initControl, IDesignerHost designerHost, Page page, string outerHtml)
	{
		this.designerHost = designerHost;
		this.page = page;
		control = initControl;
		this.outerHtml = outerHtml;
		if (control != null && control != null)
		{
			IDictionary userData = ((IControlDesignerAccessor)initControl).UserData;
			if (userData != null)
			{
				userData["EZWeb_ElementDesigner"] = this;
			}
		}
	}

	string IControlDesignerTag.GetAttribute(string name)
	{
		return null;
	}

	string IControlDesignerTag.GetContent()
	{
		return null;
	}

	string IControlDesignerTag.GetOuterContent()
	{
		return outerHtml;
	}

	void IControlDesignerTag.RemoveAttribute(string name)
	{
	}

	void IControlDesignerTag.SetAttribute(string name, string value)
	{
	}

	void IControlDesignerTag.SetContent(string content)
	{
	}

	void IControlDesignerTag.SetDirty(bool dirty)
	{
	}

	Rectangle IControlDesignerView.GetBounds(DesignerRegion region)
	{
		return default(Rectangle);
	}

	void IControlDesignerView.Invalidate(Rectangle rectangle)
	{
	}

	void IControlDesignerView.SetFlags(ViewFlags viewFlags, bool setFlag)
	{
	}

	void IControlDesignerView.Update()
	{
	}

	void IControlDesignerView.SetRegionContent(EditableDesignerRegion region, string content)
	{
	}

	internal static ElementDesigner GetElementDesigner(Control controlAccessor)
	{
		return (ElementDesigner)((IControlDesignerAccessor)controlAccessor).UserData["EZWeb_ElementDesigner"];
	}

	internal void Initialize()
	{
		controlDesigner = designerHost.GetDesigner(Control) as ControlDesigner;
		page.Controls.Add(Control);
		controlDesigner.OnSetParent();
	}
}
