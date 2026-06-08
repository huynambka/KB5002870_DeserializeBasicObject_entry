using System;
using System.Security.Permissions;
using System.Web;
using System.Web.Configuration;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002660 RID: 9824
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileNavigation : SPMobileComponent
	{
		// Token: 0x170072D9 RID: 29401
		// (get) Token: 0x06017CED RID: 97517 RVA: 0x00906E80 File Offset: 0x00905080
		// (set) Token: 0x06017CEE RID: 97518 RVA: 0x00906E88 File Offset: 0x00905088
		public virtual string Text
		{
			get
			{
				return this.m_Text;
			}
			set
			{
				this.m_Text = value;
			}
		}

		// Token: 0x170072DA RID: 29402
		// (get) Token: 0x06017CEF RID: 97519 RVA: 0x00906E91 File Offset: 0x00905091
		protected HttpCapabilitiesBase Capability
		{
			get
			{
				return this.Page.Request.Browser;
			}
		}

		// Token: 0x170072DB RID: 29403
		// (get) Token: 0x06017CF0 RID: 97520 RVA: 0x00906EA3 File Offset: 0x009050A3
		// (set) Token: 0x06017CF1 RID: 97521 RVA: 0x00906EAB File Offset: 0x009050AB
		public virtual string AccessKey
		{
			get
			{
				return this.m_AccessKey;
			}
			set
			{
				this.m_AccessKey = value;
			}
		}

		// Token: 0x170072DC RID: 29404
		// (get) Token: 0x06017CF2 RID: 97522 RVA: 0x00906EB4 File Offset: 0x009050B4
		// (set) Token: 0x06017CF3 RID: 97523 RVA: 0x00906EE4 File Offset: 0x009050E4
		public virtual string AccessKeySymbol
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_AccessKeySymbol))
				{
					this.m_AccessKeySymbol = "[" + this.AccessKey + "]";
				}
				return this.m_AccessKeySymbol;
			}
			set
			{
				this.m_AccessKeySymbol = value;
			}
		}

		// Token: 0x170072DD RID: 29405
		// (get) Token: 0x06017CF4 RID: 97524 RVA: 0x00906EF0 File Offset: 0x009050F0
		public virtual string TextWithAccessKey
		{
			get
			{
				if (!string.IsNullOrEmpty(this.AccessKey) && this.Capability != null && this.Capability.SupportsAccesskeyAttribute)
				{
					return this.AccessKeySymbol + " " + this.Text;
				}
				return this.Text;
			}
		}

		// Token: 0x06017CF5 RID: 97525 RVA: 0x00906F3C File Offset: 0x0090513C
		protected virtual MobileControl AddAccessKey(MobileControl navigation)
		{
			if (navigation != null && this.Capability != null && this.Capability.SupportsAccesskeyAttribute)
			{
				navigation.CustomAttributes.Add("AccessKey", this.AccessKey);
			}
			return navigation;
		}

		// Token: 0x170072DE RID: 29406
		// (get) Token: 0x06017CF6 RID: 97526 RVA: 0x00906F6E File Offset: 0x0090516E
		protected virtual bool DisplayNavigation
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400F315 RID: 62229
		private string m_Text = string.Empty;

		// Token: 0x0400F316 RID: 62230
		private string m_AccessKey = string.Empty;

		// Token: 0x0400F317 RID: 62231
		private string m_AccessKeySymbol = string.Empty;
	}
}
