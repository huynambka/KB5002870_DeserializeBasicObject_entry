using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design.WebControls;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class SPSiteMapPathDesigner : SiteMapPathDesigner
{
	private SiteMapPath _siteMapPath;

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override string GetDesignTimeHtml()
	{
		string text = null;
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		SiteMapPath siteMapPath = (SiteMapPath)base.ViewControl;
		try
		{
			SiteMapProvider siteMapProvider = SiteMap.Providers[_siteMapPath.SiteMapProvider];
			if (siteMapProvider != null)
			{
				siteMapPath.Provider = siteMapProvider;
				ICompositeControlDesignerAccessor compositeControlDesignerAccessor = siteMapPath;
				compositeControlDesignerAccessor.RecreateChildControls();
				siteMapPath.Visible = true;
				siteMapPath.RenderControl(writer);
				text = stringWriter.ToString();
			}
			else
			{
				text = base.GetDesignTimeHtml();
			}
		}
		catch (Exception e)
		{
			text = GetErrorDesignTimeHtml(e);
		}
		if (text == null || text.Length == 0)
		{
			text = base.GetEmptyDesignTimeHtml();
		}
		return text;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override void Initialize(IComponent component)
	{
		base.Initialize(component);
		_siteMapPath = component as SiteMapPath;
		if (_siteMapPath == null)
		{
			throw new ArgumentException();
		}
	}
}
