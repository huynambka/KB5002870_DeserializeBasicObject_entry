using System;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200157D RID: 5501
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileMessagingAccount
	{
		// Token: 0x170044B9 RID: 17593
		// (get) Token: 0x0600E0DA RID: 57562 RVA: 0x0058BD4A File Offset: 0x00589F4A
		public Guid AccountId
		{
			get
			{
				if (this.m_PersistedAccount != null)
				{
					return this.m_PersistedAccount.ServiceId;
				}
				if (this.m_Id == Guid.Empty)
				{
					this.m_Id = Guid.NewGuid();
				}
				return this.m_Id;
			}
		}

		// Token: 0x170044BA RID: 17594
		// (get) Token: 0x0600E0DB RID: 57563 RVA: 0x0058BD89 File Offset: 0x00589F89
		// (set) Token: 0x0600E0DC RID: 57564 RVA: 0x0058BDAB File Offset: 0x00589FAB
		public string ServiceName
		{
			get
			{
				if (this.m_PersistedAccount != null)
				{
					return this.m_PersistedAccount.ServiceName;
				}
				return this.m_ServiceName;
			}
			set
			{
				if (this.m_PersistedAccount != null)
				{
					this.m_PersistedAccount.ServiceName = value;
					return;
				}
				this.m_ServiceName = value;
			}
		}

		// Token: 0x170044BB RID: 17595
		// (get) Token: 0x0600E0DD RID: 57565 RVA: 0x0058BDCF File Offset: 0x00589FCF
		// (set) Token: 0x0600E0DE RID: 57566 RVA: 0x0058BDF4 File Offset: 0x00589FF4
		public string ServiceUrl
		{
			get
			{
				if (this.m_PersistedAccount != null)
				{
					return this.m_PersistedAccount.ServiceUrl;
				}
				return this.m_ServiceUrl;
			}
			set
			{
				if (this.m_PersistedAccount != null)
				{
					this.m_PersistedAccount.ServiceUrl = value;
					return;
				}
				string text = string.Empty;
				if (!string.IsNullOrEmpty(value))
				{
					SPOmsUtil.ValidateServiceUrl(value);
					text = value;
				}
				this.m_ServiceUrl = text;
			}
		}

		// Token: 0x170044BC RID: 17596
		// (get) Token: 0x0600E0DF RID: 57567 RVA: 0x0058BE39 File Offset: 0x0058A039
		// (set) Token: 0x0600E0E0 RID: 57568 RVA: 0x0058BE5C File Offset: 0x0058A05C
		internal string RedirectedUrl
		{
			get
			{
				if (this.m_PersistedAccount != null)
				{
					return this.m_PersistedAccount.RedirectedUrl;
				}
				return this.m_RedirectedUrl;
			}
			set
			{
				if (this.m_PersistedAccount != null)
				{
					this.m_PersistedAccount.RedirectedUrl = value;
					return;
				}
				string text = string.Empty;
				if (!string.IsNullOrEmpty(value))
				{
					SPOmsUtil.ValidateServiceUrl(value);
					text = value;
				}
				this.m_RedirectedUrl = text;
			}
		}

		// Token: 0x170044BD RID: 17597
		// (get) Token: 0x0600E0E1 RID: 57569 RVA: 0x0058BEA1 File Offset: 0x0058A0A1
		// (set) Token: 0x0600E0E2 RID: 57570 RVA: 0x0058BEC3 File Offset: 0x0058A0C3
		public string UserId
		{
			get
			{
				if (this.m_PersistedAccount != null)
				{
					return this.m_PersistedAccount.UserId;
				}
				return this.m_UserId;
			}
			set
			{
				if (this.m_PersistedAccount != null)
				{
					this.m_PersistedAccount.UserId = value;
					return;
				}
				this.m_UserId = value;
			}
		}

		// Token: 0x170044BE RID: 17598
		// (get) Token: 0x0600E0E3 RID: 57571 RVA: 0x0058BEE7 File Offset: 0x0058A0E7
		// (set) Token: 0x0600E0E4 RID: 57572 RVA: 0x0058BF09 File Offset: 0x0058A109
		public SecureString Password
		{
			get
			{
				if (this.m_PersistedAccount != null)
				{
					return this.m_PersistedAccount.Password;
				}
				return this.m_Password;
			}
			set
			{
				if (this.m_PersistedAccount != null)
				{
					this.m_PersistedAccount.Password = value;
					return;
				}
				this.m_Password = value;
			}
		}

		// Token: 0x170044BF RID: 17599
		// (get) Token: 0x0600E0E5 RID: 57573 RVA: 0x0058BF2D File Offset: 0x0058A12D
		public SPMobileMessageUserInfo UserInfo
		{
			get
			{
				if (!(this.m_PersistedAccount != null))
				{
					return this.m_UserInfo;
				}
				if (!string.IsNullOrEmpty(this.m_PersistedAccount.ServiceInfoXml))
				{
					return new SPMobileMessageUserInfo(this.m_PersistedAccount.ServiceInfoXml);
				}
				return null;
			}
		}

		// Token: 0x170044C0 RID: 17600
		// (get) Token: 0x0600E0E6 RID: 57574 RVA: 0x0058BF68 File Offset: 0x0058A168
		public SPMobileMessageServiceProvider ServiceProvider
		{
			get
			{
				if (!(this.m_PersistedAccount != null))
				{
					return this.m_ServiceProvider;
				}
				if (!string.IsNullOrEmpty(this.m_PersistedAccount.ServiceInfoXml))
				{
					return new SPMobileMessageServiceProvider(this.m_PersistedAccount.ServiceInfoXml);
				}
				return null;
			}
		}

		// Token: 0x170044C1 RID: 17601
		// (get) Token: 0x0600E0E7 RID: 57575 RVA: 0x0058BFA3 File Offset: 0x0058A1A3
		// (set) Token: 0x0600E0E8 RID: 57576 RVA: 0x0058BFAB File Offset: 0x0058A1AB
		public SPMobileSoapFormat SoapFormat
		{
			get
			{
				return this.m_SoapFormat;
			}
			set
			{
				this.m_SoapFormat = value;
			}
		}

		// Token: 0x170044C2 RID: 17602
		// (get) Token: 0x0600E0E9 RID: 57577 RVA: 0x0058BFB4 File Offset: 0x0058A1B4
		// (set) Token: 0x0600E0EA RID: 57578 RVA: 0x0058BFD6 File Offset: 0x0058A1D6
		public DateTime LastUpdate
		{
			get
			{
				if (this.m_PersistedAccount != null)
				{
					return this.m_PersistedAccount.LastUpdate;
				}
				return this.m_LastUpdate;
			}
			set
			{
				if (this.m_PersistedAccount != null)
				{
					this.m_PersistedAccount.LastUpdate = value;
					return;
				}
				this.m_LastUpdate = value;
			}
		}

		// Token: 0x170044C3 RID: 17603
		// (get) Token: 0x0600E0EB RID: 57579 RVA: 0x0058BFFA File Offset: 0x0058A1FA
		public SPWebApplication Parent
		{
			get
			{
				if (this.m_PersistedAccount != null)
				{
					return this.m_PersistedAccount.Parent as SPWebApplication;
				}
				return null;
			}
		}

		// Token: 0x0600E0EC RID: 57580 RVA: 0x0058C01C File Offset: 0x0058A21C
		public SPMobileMessagingAccount()
		{
		}

		// Token: 0x0600E0ED RID: 57581 RVA: 0x0058C041 File Offset: 0x0058A241
		public SPMobileMessagingAccount(string serviceName, string serviceUrl, string userId, SecureString password)
			: this()
		{
			this.ServiceName = serviceName;
			this.ServiceUrl = serviceUrl;
			this.UserId = userId;
			this.Password = password;
		}

		// Token: 0x0600E0EE RID: 57582 RVA: 0x0058C066 File Offset: 0x0058A266
		public SPMobileMessagingAccount(string serviceName, string serviceUrl, string userId, SecureString password, SPMobileMessageServiceProvider serviceProvider, SPMobileMessageUserInfo userInfo)
			: this(serviceName, serviceUrl, userId, password)
		{
			this.m_ServiceProvider = serviceProvider;
			this.m_UserInfo = userInfo;
		}

		// Token: 0x0600E0EF RID: 57583 RVA: 0x0058C083 File Offset: 0x0058A283
		internal SPMobileMessagingAccount(SPOutboundMobileServiceAccount account)
		{
			this.m_PersistedAccount = account;
		}

		// Token: 0x0600E0F0 RID: 57584 RVA: 0x0058C0AF File Offset: 0x0058A2AF
		internal SPMobileMessagingAccount(SPMobileMessagingAccount account)
			: this(account.ServiceName, account.ServiceUrl, account.UserId, account.Password, account.ServiceProvider, account.UserInfo)
		{
		}

		// Token: 0x0600E0F1 RID: 57585 RVA: 0x0058C0DB File Offset: 0x0058A2DB
		public bool IsValidAccount()
		{
			return !string.IsNullOrEmpty(this.ServiceUrl);
		}

		// Token: 0x0600E0F2 RID: 57586 RVA: 0x0058C0EC File Offset: 0x0058A2EC
		public bool UpdateServiceProvider()
		{
			this.RedirectedUrl = string.Empty;
			SPMobileMessageWebService spmobileMessageWebService = new SPMobileMessageWebService(this);
			SPMobileMessageServiceProvider spmobileMessageServiceProvider = spmobileMessageWebService.GetServiceInfo();
			if (spmobileMessageServiceProvider != null && spmobileMessageServiceProvider.IsValid && SPOmsUtil.TryValidateServiceUrl(spmobileMessageServiceProvider.ServiceUrl) && !this.ServiceUrl.Equals(spmobileMessageServiceProvider.ServiceUrl, StringComparison.OrdinalIgnoreCase))
			{
				this.RedirectedUrl = spmobileMessageServiceProvider.ServiceUrl;
				spmobileMessageWebService = new SPMobileMessageWebService(this);
				spmobileMessageServiceProvider = spmobileMessageWebService.GetServiceInfo();
			}
			if (spmobileMessageServiceProvider == null || !spmobileMessageServiceProvider.IsValid)
			{
				return false;
			}
			if (this.m_PersistedAccount != null)
			{
				this.m_PersistedAccount.ServiceInfoXml = spmobileMessageServiceProvider.Xml;
			}
			else
			{
				this.m_ServiceProvider = spmobileMessageServiceProvider;
			}
			return true;
		}

		// Token: 0x0600E0F3 RID: 57587 RVA: 0x0058C190 File Offset: 0x0058A390
		public bool UpdateUserInfo()
		{
			SPMobileMessageWebService spmobileMessageWebService = new SPMobileMessageWebService(this);
			SPMobileMessageUserInfo userInfo = spmobileMessageWebService.GetUserInfo(SPMobileMessageUserInfo.BuildUserInfoRequest(this.UserId, this.Password));
			if (!userInfo.IsValid || userInfo.DeliveryCode != SPMobileMessageDeliveryCode.Succeeded)
			{
				return false;
			}
			if (this.m_PersistedAccount != null)
			{
				this.m_PersistedAccount.UserInfoXml = userInfo.Xml;
			}
			else
			{
				this.m_UserInfo = userInfo;
			}
			return true;
		}

		// Token: 0x0600E0F4 RID: 57588 RVA: 0x0058C1FC File Offset: 0x0058A3FC
		public bool CheckServiceUpdate(DateTime lastUpdate)
		{
			if (this.ServiceProvider == null)
			{
				return false;
			}
			if (lastUpdate > this.LastUpdate)
			{
				this.UpdateServiceProvider();
				if (this.ServiceProvider == null || !this.ServiceProvider.IsValid)
				{
					return false;
				}
				this.LastUpdate = lastUpdate.ToUniversalTime();
			}
			return true;
		}

		// Token: 0x0600E0F5 RID: 57589 RVA: 0x0058C250 File Offset: 0x0058A450
		internal void Update()
		{
			if (this.m_PersistedAccount == null)
			{
				throw new SPException("Only account initialized by a SPOutboundMobileServiceAccount object can be persisted!");
			}
			this.m_PersistedAccount.Update(this);
			if (this.m_PersistedAccount.Parent != null)
			{
				this.m_PersistedAccount.Parent.Update();
			}
		}

		// Token: 0x0600E0F6 RID: 57590 RVA: 0x0058C2A8 File Offset: 0x0058A4A8
		internal bool TryUpdate()
		{
			if (this.m_PersistedAccount == null)
			{
				throw new SPException("Only account initialized by a SPOutboundMobileServiceAccount object can be persisted!");
			}
			bool flag = true;
			try
			{
				this.m_PersistedAccount.Update(this);
				if (this.m_PersistedAccount.Parent != null)
				{
					this.m_PersistedAccount.Parent.Update();
				}
			}
			catch (SPUpdatedConcurrencyException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600E0F7 RID: 57591 RVA: 0x0058C318 File Offset: 0x0058A518
		internal bool IsEqual(SPOutboundMobileServiceAccount account)
		{
			return this.m_PersistedAccount != null && this.m_PersistedAccount.Id == account.Id;
		}

		// Token: 0x04008D6E RID: 36206
		private string m_ServiceName;

		// Token: 0x04008D6F RID: 36207
		private Guid m_Id = Guid.Empty;

		// Token: 0x04008D70 RID: 36208
		private string m_ServiceUrl;

		// Token: 0x04008D71 RID: 36209
		private string m_RedirectedUrl;

		// Token: 0x04008D72 RID: 36210
		private string m_UserId;

		// Token: 0x04008D73 RID: 36211
		private SecureString m_Password;

		// Token: 0x04008D74 RID: 36212
		private SPMobileMessageUserInfo m_UserInfo;

		// Token: 0x04008D75 RID: 36213
		private SPMobileMessageServiceProvider m_ServiceProvider;

		// Token: 0x04008D76 RID: 36214
		private SPOutboundMobileServiceAccount m_PersistedAccount;

		// Token: 0x04008D77 RID: 36215
		private SPMobileSoapFormat m_SoapFormat = SPMobileSoapFormat.Document;

		// Token: 0x04008D78 RID: 36216
		private DateTime m_LastUpdate = OmsWebServiceSpec.InitialServiceUpdateTime;
	}
}
