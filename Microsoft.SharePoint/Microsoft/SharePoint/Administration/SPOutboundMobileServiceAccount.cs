using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.MobileMessage;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200094F RID: 2383
	[Guid("F6B639C5-D4B9-4552-88F0-149216BB354D")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPOutboundMobileServiceAccount : SPPersistedUpgradableObject
	{
		// Token: 0x17001BF1 RID: 7153
		// (get) Token: 0x060062D8 RID: 25304 RVA: 0x002E7140 File Offset: 0x002E5340
		public Guid ServiceId
		{
			get
			{
				if (this.m_ServiceId == Guid.Empty)
				{
					this.m_ServiceId = Guid.NewGuid();
				}
				return this.m_ServiceId;
			}
		}

		// Token: 0x17001BF2 RID: 7154
		// (get) Token: 0x060062D9 RID: 25305 RVA: 0x002E7165 File Offset: 0x002E5365
		// (set) Token: 0x060062DA RID: 25306 RVA: 0x002E716D File Offset: 0x002E536D
		public string ServiceName
		{
			get
			{
				return this.m_ServiceName;
			}
			set
			{
				this.m_ServiceName = value;
			}
		}

		// Token: 0x17001BF3 RID: 7155
		// (get) Token: 0x060062DB RID: 25307 RVA: 0x002E7176 File Offset: 0x002E5376
		// (set) Token: 0x060062DC RID: 25308 RVA: 0x002E7180 File Offset: 0x002E5380
		public string ServiceUrl
		{
			get
			{
				return this.m_ServiceUrl;
			}
			set
			{
				string text = string.Empty;
				if (!string.IsNullOrEmpty(value))
				{
					SPOmsUtil.ValidateServiceUrl(value);
					text = value;
				}
				this.m_ServiceUrl = text;
			}
		}

		// Token: 0x17001BF4 RID: 7156
		// (get) Token: 0x060062DD RID: 25309 RVA: 0x002E71AA File Offset: 0x002E53AA
		// (set) Token: 0x060062DE RID: 25310 RVA: 0x002E71B4 File Offset: 0x002E53B4
		internal string RedirectedUrl
		{
			get
			{
				return this.m_RedirectedUrl;
			}
			set
			{
				string text = string.Empty;
				if (!string.IsNullOrEmpty(value))
				{
					SPOmsUtil.ValidateServiceUrl(value);
					text = value;
				}
				this.m_RedirectedUrl = text;
			}
		}

		// Token: 0x17001BF5 RID: 7157
		// (get) Token: 0x060062DF RID: 25311 RVA: 0x002E71DE File Offset: 0x002E53DE
		// (set) Token: 0x060062E0 RID: 25312 RVA: 0x002E71E6 File Offset: 0x002E53E6
		public string UserId
		{
			get
			{
				return this.m_UserId;
			}
			set
			{
				this.m_UserId = value;
			}
		}

		// Token: 0x17001BF6 RID: 7158
		// (get) Token: 0x060062E1 RID: 25313 RVA: 0x002E71EF File Offset: 0x002E53EF
		// (set) Token: 0x060062E2 RID: 25314 RVA: 0x002E721B File Offset: 0x002E541B
		public SecureString Password
		{
			get
			{
				if (this.m_PasswordToUpdate != null)
				{
					return this.m_PasswordToUpdate;
				}
				if (!(this.m_Password == null))
				{
					return this.m_Password.SecureStringValue;
				}
				return null;
			}
			set
			{
				this.SetPassword(value);
			}
		}

		// Token: 0x17001BF7 RID: 7159
		// (get) Token: 0x060062E3 RID: 25315 RVA: 0x002E7225 File Offset: 0x002E5425
		// (set) Token: 0x060062E4 RID: 25316 RVA: 0x002E722D File Offset: 0x002E542D
		public string UserInfoXml
		{
			get
			{
				return this.m_UserInfoXml;
			}
			set
			{
				this.m_UserInfoXml = value;
			}
		}

		// Token: 0x17001BF8 RID: 7160
		// (get) Token: 0x060062E5 RID: 25317 RVA: 0x002E7236 File Offset: 0x002E5436
		// (set) Token: 0x060062E6 RID: 25318 RVA: 0x002E723E File Offset: 0x002E543E
		public string ServiceInfoXml
		{
			get
			{
				return this.m_ServiceInfoXml;
			}
			set
			{
				this.m_ServiceInfoXml = value;
			}
		}

		// Token: 0x17001BF9 RID: 7161
		// (get) Token: 0x060062E7 RID: 25319 RVA: 0x002E7247 File Offset: 0x002E5447
		// (set) Token: 0x060062E8 RID: 25320 RVA: 0x002E724F File Offset: 0x002E544F
		public DateTime LastUpdate
		{
			get
			{
				return this.m_LastUpdate;
			}
			set
			{
				this.m_LastUpdate = value;
			}
		}

		// Token: 0x060062E9 RID: 25321 RVA: 0x002E7258 File Offset: 0x002E5458
		public string GetProperty(string propertyName)
		{
			return base.Properties[propertyName] as string;
		}

		// Token: 0x060062EA RID: 25322 RVA: 0x002E726B File Offset: 0x002E546B
		public void SetProperty(string propertyName, string propertyValue)
		{
			base.Properties[propertyName] = propertyValue;
		}

		// Token: 0x060062EB RID: 25323 RVA: 0x002E727C File Offset: 0x002E547C
		public SPOutboundMobileServiceAccount()
		{
			this.Status = SPObjectStatus.Online;
		}

		// Token: 0x060062EC RID: 25324 RVA: 0x002E72E4 File Offset: 0x002E54E4
		public SPOutboundMobileServiceAccount(string name, SPWebApplication parent)
			: base((name != null) ? name : Guid.NewGuid().ToString("D"), parent)
		{
			this.Status = SPObjectStatus.Online;
		}

		// Token: 0x060062ED RID: 25325 RVA: 0x002E7364 File Offset: 0x002E5564
		public override void Update()
		{
			ULS.SendTraceTag(846082155U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPOutboundMobileServiceAccount.Update({0})", new object[] { this.Name }) });
			if (this.m_UpdatePassword)
			{
				this.m_Password.UpdateSecureStringValue(this.m_PasswordToUpdate);
				this.m_UpdatePassword = false;
			}
			base.Update();
			ULS.SendTraceTag(846082156U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPOutboundMobileServiceAccount.Update" });
		}

		// Token: 0x060062EE RID: 25326 RVA: 0x002E73FE File Offset: 0x002E55FE
		public void Update(SPMobileMessagingAccount account)
		{
			this.CopyFrom(account);
			this.Update();
		}

		// Token: 0x060062EF RID: 25327 RVA: 0x002E7410 File Offset: 0x002E5610
		public void CopyFrom(SPMobileMessagingAccount account)
		{
			if (account.IsEqual(this))
			{
				return;
			}
			this.ServiceName = string.Empty;
			this.ServiceUrl = string.Empty;
			this.UserId = string.Empty;
			this.Password = SPSecureString.FromString(string.Empty);
			this.ServiceInfoXml = string.Empty;
			this.UserInfoXml = string.Empty;
			if (account.ServiceName != null)
			{
				this.ServiceName = account.ServiceName;
			}
			if (account.ServiceUrl != null)
			{
				this.ServiceUrl = account.ServiceUrl;
			}
			if (account.UserId != null)
			{
				this.UserId = account.UserId;
			}
			if (account.Password != null)
			{
				this.Password = account.Password;
			}
			if (account.ServiceProvider != null)
			{
				this.ServiceInfoXml = account.ServiceProvider.Xml;
			}
			if (account.UserInfo != null)
			{
				this.UserInfoXml = account.UserInfo.Xml;
			}
		}

		// Token: 0x060062F0 RID: 25328 RVA: 0x002E74F0 File Offset: 0x002E56F0
		private bool SetPassword(SecureString password)
		{
			SecureString password2 = this.Password;
			if (password2 == null || !SPSecureString.Equals(password2, password))
			{
				this.SetSecurePassword(password);
				return true;
			}
			return false;
		}

		// Token: 0x060062F1 RID: 25329 RVA: 0x002E751C File Offset: 0x002E571C
		private void SetSecurePassword(SecureString password)
		{
			if (this.m_Password == null)
			{
				this.m_Password = new SPEncryptedString("ESOfMobileAccount - " + this.ServiceId.ToString(), this);
			}
			this.m_PasswordToUpdate = password;
			this.m_UpdatePassword = true;
		}

		// Token: 0x04003B29 RID: 15145
		[Persisted]
		private Guid m_ServiceId;

		// Token: 0x04003B2A RID: 15146
		[Persisted]
		private string m_ServiceName = "";

		// Token: 0x04003B2B RID: 15147
		[Persisted]
		private string m_ServiceUrl = "";

		// Token: 0x04003B2C RID: 15148
		[Persisted]
		private string m_RedirectedUrl = "";

		// Token: 0x04003B2D RID: 15149
		[Persisted]
		private string m_UserId = "";

		// Token: 0x04003B2E RID: 15150
		[Persisted]
		private string m_ServiceInfoXml = "";

		// Token: 0x04003B2F RID: 15151
		[Persisted]
		private string m_UserInfoXml = "";

		// Token: 0x04003B30 RID: 15152
		[Persisted]
		private SPEncryptedString m_Password;

		// Token: 0x04003B31 RID: 15153
		private SecureString m_PasswordToUpdate;

		// Token: 0x04003B32 RID: 15154
		[Persisted]
		private DateTime m_LastUpdate = OmsWebServiceSpec.InitialServiceUpdateTime;

		// Token: 0x04003B33 RID: 15155
		private bool m_UpdatePassword;
	}
}
