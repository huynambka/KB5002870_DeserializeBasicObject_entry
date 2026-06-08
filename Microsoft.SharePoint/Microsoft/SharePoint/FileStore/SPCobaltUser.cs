using System;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x02001120 RID: 4384
	public class SPCobaltUser : CobaltUser
	{
		// Token: 0x0600B018 RID: 45080 RVA: 0x0046DAC1 File Offset: 0x0046BCC1
		public static SPCobaltUser CreateFromUser(SPUser spUser)
		{
			if (spUser == null)
			{
				throw new ArgumentNullException("spUser");
			}
			return new SPCobaltUser(null, spUser);
		}

		// Token: 0x0600B019 RID: 45081 RVA: 0x0046DAD8 File Offset: 0x0046BCD8
		public static SPCobaltUser CreateFromWeb(SPWeb spWeb)
		{
			if (spWeb == null)
			{
				throw new ArgumentNullException("spWeb");
			}
			return new SPCobaltUser(spWeb, null);
		}

		// Token: 0x0600B01A RID: 45082 RVA: 0x0046DAEF File Offset: 0x0046BCEF
		public static SPCobaltUser CreateFromContext()
		{
			return new SPCobaltUser(null, null);
		}

		// Token: 0x0600B01B RID: 45083 RVA: 0x0046DAF8 File Offset: 0x0046BCF8
		private SPCobaltUser(SPWeb spWeb, SPUser spUser)
		{
			this._spWeb = spWeb;
			this._spUser = spUser;
			this._spUserIsLoaded = spUser != null;
			this._sipAddressIsLoaded = false;
		}

		// Token: 0x17003514 RID: 13588
		// (get) Token: 0x0600B01C RID: 45084 RVA: 0x0046DB22 File Offset: 0x0046BD22
		public override string Department
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17003515 RID: 13589
		// (get) Token: 0x0600B01D RID: 45085 RVA: 0x0046DB25 File Offset: 0x0046BD25
		public override string Title
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17003516 RID: 13590
		// (get) Token: 0x0600B01E RID: 45086 RVA: 0x0046DB28 File Offset: 0x0046BD28
		public override string SamAccountName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17003517 RID: 13591
		// (get) Token: 0x0600B01F RID: 45087 RVA: 0x0046DB2B File Offset: 0x0046BD2B
		public override string DisplayName
		{
			get
			{
				this.TryLoadSpUser();
				if (this._spUser == null)
				{
					return BasicCobaltUser.Anonymous.DisplayName;
				}
				return this._spUser.Name;
			}
		}

		// Token: 0x17003518 RID: 13592
		// (get) Token: 0x0600B020 RID: 45088 RVA: 0x0046DB51 File Offset: 0x0046BD51
		public override string Email
		{
			get
			{
				this.TryLoadSpUser();
				if (this._spUser == null)
				{
					return BasicCobaltUser.Anonymous.Email;
				}
				return this._spUser.Email;
			}
		}

		// Token: 0x17003519 RID: 13593
		// (get) Token: 0x0600B021 RID: 45089 RVA: 0x0046DB77 File Offset: 0x0046BD77
		public override string Login
		{
			get
			{
				this.TryLoadSpUser();
				if (this._spUser == null)
				{
					return BasicCobaltUser.Anonymous.Login;
				}
				return this._spUser.LoginName;
			}
		}

		// Token: 0x1700351A RID: 13594
		// (get) Token: 0x0600B022 RID: 45090 RVA: 0x0046DB9D File Offset: 0x0046BD9D
		public override string SipAddress
		{
			get
			{
				if (!this._sipAddressIsLoaded)
				{
					this.LoadSipAddress();
				}
				return this._sipAddress;
			}
		}

		// Token: 0x0600B023 RID: 45091 RVA: 0x0046DBB4 File Offset: 0x0046BDB4
		private void LoadSipAddress()
		{
			try
			{
				this.TryLoadSpUser();
				this._sipAddress = ((this._spUser != null) ? this._spUser.SipAddress : BasicCobaltUser.Anonymous.SipAddress);
				this._sipAddressIsLoaded = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22061968U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Exception ignored getting SIP address in SPCobaltUser.LoadSipAddress: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0600B024 RID: 45092 RVA: 0x0046DC30 File Offset: 0x0046BE30
		private void TryLoadSpUser()
		{
			if (this._spUserIsLoaded)
			{
				return;
			}
			this._spUserIsLoaded = true;
			using (ComponentTracer.Create(ComponentId.SharePoint, Log.Level.Verbose, "TryLoadSpUser", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPCobaltUser.cs", 145))
			{
				if (this._spWeb == null)
				{
					if (SPContext.Current == null)
					{
						throw new InvalidOperationException("No SPContext is available");
					}
					this._spWeb = SPContext.Current.Web;
				}
				this._spUser = this._spWeb.CurrentUser;
			}
		}

		// Token: 0x0400650B RID: 25867
		private SPWeb _spWeb;

		// Token: 0x0400650C RID: 25868
		private SPUser _spUser;

		// Token: 0x0400650D RID: 25869
		private bool _spUserIsLoaded;

		// Token: 0x0400650E RID: 25870
		private string _sipAddress;

		// Token: 0x0400650F RID: 25871
		private bool _sipAddressIsLoaded;
	}
}
