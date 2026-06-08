using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.MobileControls.Adapters;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002651 RID: 9809
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileChtmlFormAdapter : ChtmlFormAdapter, ISPMobileHead
	{
		// Token: 0x06017CBA RID: 97466 RVA: 0x009062D8 File Offset: 0x009044D8
		public void AddHeadElementMarkup(string headElement)
		{
			if (string.IsNullOrEmpty(headElement))
			{
				return;
			}
			if (this.m_extraHeadElements == null)
			{
				this.m_extraHeadElements = new StringBuilder();
			}
			this.m_extraHeadElements.Append(headElement);
		}

		// Token: 0x06017CBB RID: 97467 RVA: 0x00906303 File Offset: 0x00904503
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override bool RenderExtraHeadElements(HtmlMobileTextWriter writer)
		{
			base.RenderExtraHeadElements(writer);
			if (writer != null && this.m_extraHeadElements != null)
			{
				writer.WriteLine(this.m_extraHeadElements.ToString());
			}
			return true;
		}

		// Token: 0x0400F307 RID: 62215
		private StringBuilder m_extraHeadElements;
	}
}
