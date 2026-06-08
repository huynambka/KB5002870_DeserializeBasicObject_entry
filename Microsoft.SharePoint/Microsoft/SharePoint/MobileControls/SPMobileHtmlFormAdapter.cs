using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.MobileControls.Adapters;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002650 RID: 9808
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileHtmlFormAdapter : HtmlFormAdapter, ISPMobileHead
	{
		// Token: 0x06017CB6 RID: 97462 RVA: 0x009061E6 File Offset: 0x009043E6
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

		// Token: 0x06017CB7 RID: 97463 RVA: 0x00906211 File Offset: 0x00904411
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

		// Token: 0x06017CB8 RID: 97464 RVA: 0x00906238 File Offset: 0x00904438
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Render(HtmlMobileTextWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			bool flag = base.Control.Action.Length == 0;
			string text = string.Empty;
			if (SPMobileUtility.IsFileUploadSupported(this.Device))
			{
				SPMobileForm spmobileForm = base.Control as SPMobileForm;
				if (spmobileForm != null && !string.IsNullOrEmpty(spmobileForm.EncType))
				{
					text = spmobileForm.EncType;
				}
			}
			if (flag || !string.IsNullOrEmpty(text))
			{
				SPHtmlMobileFormTextWriter sphtmlMobileFormTextWriter = new SPHtmlMobileFormTextWriter(writer.InnerWriter, this.Page.Device, flag, text);
				base.Render(sphtmlMobileFormTextWriter);
				return;
			}
			base.Render(writer);
		}

		// Token: 0x0400F306 RID: 62214
		private StringBuilder m_extraHeadElements;
	}
}
