using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001357 RID: 4951
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPDataRetrievalServicesSettings
	{
		// Token: 0x0600C5F4 RID: 50676 RVA: 0x004FC563 File Offset: 0x004FA763
		internal SPDataRetrievalServicesSettings(SPWeb spweb)
		{
			this.m_Application = spweb.Site.WebApplication;
			if (this.m_Application.InheritDataRetrievalSettings)
			{
				this.m_Application = SPAdministrationWebApplication.GetInstanceLocalToFarm(this.m_Application.Farm);
			}
		}

		// Token: 0x17003BB7 RID: 15287
		// (get) Token: 0x0600C5F5 RID: 50677 RVA: 0x004FC59F File Offset: 0x004FA79F
		public bool ServicesEnabled
		{
			get
			{
				return this.m_Application.DataRetrievalProvider.Enabled;
			}
		}

		// Token: 0x17003BB8 RID: 15288
		// (get) Token: 0x0600C5F6 RID: 50678 RVA: 0x004FC5B1 File Offset: 0x004FA7B1
		public int MaxResponseSize
		{
			get
			{
				return this.m_Application.DataRetrievalProvider.MaximumResponseSize;
			}
		}

		// Token: 0x17003BB9 RID: 15289
		// (get) Token: 0x0600C5F7 RID: 50679 RVA: 0x004FC5C3 File Offset: 0x004FA7C3
		public bool UpdateAllowed
		{
			get
			{
				return this.m_Application.DataRetrievalProvider.UpdateAllowed;
			}
		}

		// Token: 0x17003BBA RID: 15290
		// (get) Token: 0x0600C5F8 RID: 50680 RVA: 0x004FC5D5 File Offset: 0x004FA7D5
		public int RequestTimeout
		{
			get
			{
				return this.m_Application.DataRetrievalProvider.RequestTimeout;
			}
		}

		// Token: 0x17003BBB RID: 15291
		// (get) Token: 0x0600C5F9 RID: 50681 RVA: 0x004FC5E7 File Offset: 0x004FA7E7
		public bool DataSourceControlEnabled
		{
			get
			{
				return this.m_Application.DataRetrievalProvider.DataSourceControlEnabled;
			}
		}

		// Token: 0x17003BBC RID: 15292
		// (get) Token: 0x0600C5FA RID: 50682 RVA: 0x004FC5FC File Offset: 0x004FA7FC
		public string[] EnabledOleDbProviders
		{
			get
			{
				Collection<string> oleDbProviders = this.m_Application.DataRetrievalProvider.OleDbProviders;
				string[] array = new string[oleDbProviders.Count];
				oleDbProviders.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04007488 RID: 29832
		private SPWebApplication m_Application;
	}
}
