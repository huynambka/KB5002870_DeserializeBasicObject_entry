using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A73 RID: 2675
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPWebServer
	{
		// Token: 0x0600719D RID: 29085 RVA: 0x00349958 File Offset: 0x00347B58
		internal SPWebServer(Guid gId)
		{
			SPServer spserver = SPFarm.Local.Servers[gId];
			SPWebService value = SPFarm.Local.Services.GetValue<SPWebService>(SPConstants.AdminObjectName);
			SPAdministrationWebApplication value2 = value.WebApplications.GetValue<SPAdministrationWebApplication>();
			this.m_gId = spserver.Id;
			this.m_sName = spserver.Name;
			this.m_sHostName = spserver.Name;
			Uri responseUri = value2.GetResponseUri(SPUrlZone.Default);
			this.m_lAdminPort = responseUri.Port;
			this.m_bSsl = responseUri.Scheme == Uri.UriSchemeHttps;
		}

		// Token: 0x170020A8 RID: 8360
		// (get) Token: 0x0600719E RID: 29086 RVA: 0x003499EB File Offset: 0x00347BEB
		public string Name
		{
			get
			{
				return this.m_sName;
			}
		}

		// Token: 0x170020A9 RID: 8361
		// (get) Token: 0x0600719F RID: 29087 RVA: 0x003499F3 File Offset: 0x00347BF3
		public string Address
		{
			get
			{
				return this.m_sHostName;
			}
		}

		// Token: 0x170020AA RID: 8362
		// (get) Token: 0x060071A0 RID: 29088 RVA: 0x003499FB File Offset: 0x00347BFB
		public int AdminPort
		{
			get
			{
				return this.m_lAdminPort;
			}
		}

		// Token: 0x170020AB RID: 8363
		// (get) Token: 0x060071A1 RID: 29089 RVA: 0x00349A03 File Offset: 0x00347C03
		public Guid Id
		{
			get
			{
				return this.m_gId;
			}
		}

		// Token: 0x170020AC RID: 8364
		// (get) Token: 0x060071A2 RID: 29090 RVA: 0x00349A0C File Offset: 0x00347C0C
		public Uri AdminPortUrl
		{
			get
			{
				if (this.m_uAdminPortUrl == null)
				{
					string text;
					if (this.m_bSsl)
					{
						text = "https://";
					}
					else
					{
						text = "http://";
					}
					text += this.m_sHostName;
					text += ':';
					text += this.m_lAdminPort;
					this.m_uAdminPortUrl = new Uri(text);
				}
				return this.m_uAdminPortUrl;
			}
		}

		// Token: 0x040041E9 RID: 16873
		private Guid m_gId;

		// Token: 0x040041EA RID: 16874
		private string m_sName;

		// Token: 0x040041EB RID: 16875
		private string m_sHostName;

		// Token: 0x040041EC RID: 16876
		private int m_lAdminPort;

		// Token: 0x040041ED RID: 16877
		private bool m_bSsl;

		// Token: 0x040041EE RID: 16878
		private Uri m_uAdminPortUrl;
	}
}
