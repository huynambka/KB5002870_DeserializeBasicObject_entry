using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002649 RID: 9801
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileErrorLabel : MobileControl
	{
		// Token: 0x170072B7 RID: 29367
		// (get) Token: 0x06017C91 RID: 97425 RVA: 0x009054AE File Offset: 0x009036AE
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

		// Token: 0x06017C92 RID: 97426 RVA: 0x009054D4 File Offset: 0x009036D4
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
					text = SPResource.GetString("SafeModeFailedInitialize", new object[0]);
				}
				else
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string @string = SPResource.GetString("MobileRedirectUrlNotFoundError", new object[0]);
					text = string.Format(invariantCulture, @string, new object[] { sourceQueryString });
				}
			}
			this.TextViewControl.Text = text;
			this.Controls.Add(this.TextViewControl);
		}

		// Token: 0x170072B8 RID: 29368
		// (get) Token: 0x06017C93 RID: 97427 RVA: 0x00905567 File Offset: 0x00903767
		protected virtual TextView TextViewControl
		{
			get
			{
				if (this.m_TextView == null)
				{
					this.m_TextView = new TextView();
				}
				return this.m_TextView;
			}
		}

		// Token: 0x0400F2F3 RID: 62195
		private string m_Message;

		// Token: 0x0400F2F4 RID: 62196
		private TextView m_TextView;
	}
}
