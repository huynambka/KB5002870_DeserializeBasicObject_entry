using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design.WebControls;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023DA RID: 9178
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class SPSiteMapPathDesigner : SiteMapPathDesigner
	{
		// Token: 0x060168B9 RID: 92345 RVA: 0x0089FA28 File Offset: 0x0089DC28
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public override string GetDesignTimeHtml()
		{
			string text = null;
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			SiteMapPath siteMapPath = (SiteMapPath)base.ViewControl;
			try
			{
				SiteMapProvider siteMapProvider = SiteMap.Providers[this._siteMapPath.SiteMapProvider];
				if (siteMapProvider != null)
				{
					siteMapPath.Provider = siteMapProvider;
					ICompositeControlDesignerAccessor compositeControlDesignerAccessor = siteMapPath;
					compositeControlDesignerAccessor.RecreateChildControls();
					siteMapPath.Visible = true;
					siteMapPath.RenderControl(htmlTextWriter);
					text = stringWriter.ToString();
				}
				else
				{
					text = base.GetDesignTimeHtml();
				}
			}
			catch (Exception ex)
			{
				text = base.GetErrorDesignTimeHtml(ex);
			}
			if (text == null || text.Length == 0)
			{
				text = base.GetEmptyDesignTimeHtml();
			}
			return text;
		}

		// Token: 0x060168BA RID: 92346 RVA: 0x0089FAD4 File Offset: 0x0089DCD4
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this._siteMapPath = component as SiteMapPath;
			if (this._siteMapPath == null)
			{
				throw new ArgumentException();
			}
		}

		// Token: 0x0400E6A1 RID: 59041
		private SiteMapPath _siteMapPath;
	}
}
