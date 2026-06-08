using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025A1 RID: 9633
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileErrorLabel : global::System.Web.UI.WebControls.Label
	{
		// Token: 0x170070F1 RID: 28913
		// (get) Token: 0x060178AB RID: 96427 RVA: 0x008F6E4C File Offset: 0x008F504C
		protected virtual string Message
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Message))
				{
					this.m_Message = SPMobileUtility.GetErrorMessage(this.Context);
				}
				return this.m_Message;
			}
		}

		// Token: 0x060178AC RID: 96428 RVA: 0x008F6E74 File Offset: 0x008F5074
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			string text = this.Message;
			if (string.IsNullOrEmpty(text))
			{
				string sourceQueryString = SPMobileUtility.GetSourceQueryString();
				if (string.IsNullOrEmpty(sourceQueryString))
				{
					text = SPResource.GetString(CultureInfo.CurrentUICulture, "SafeModeFailedInitialize", new object[0]);
				}
				else
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileRedirectUrlNotFoundError", new object[0]);
					text = string.Format(invariantCulture, @string, new object[] { sourceQueryString });
				}
			}
			this.TextViewControl.Text = text;
			this.Controls.Add(this.TextViewControl);
		}

		// Token: 0x170070F2 RID: 28914
		// (get) Token: 0x060178AD RID: 96429 RVA: 0x008F6F11 File Offset: 0x008F5111
		protected virtual Microsoft.SharePoint.Mobile.Controls.Label TextViewControl
		{
			get
			{
				if (this.m_TextView == null)
				{
					this.m_TextView = new Microsoft.SharePoint.Mobile.Controls.Label();
				}
				return this.m_TextView;
			}
		}

		// Token: 0x0400F230 RID: 62000
		private string m_Message;

		// Token: 0x0400F231 RID: 62001
		private Microsoft.SharePoint.Mobile.Controls.Label m_TextView;
	}
}
