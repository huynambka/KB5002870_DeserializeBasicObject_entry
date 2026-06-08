using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.SoapServer;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002031 RID: 8241
	[Guid("77E3E502-AC8B-421D-9C96-1D555A1B5E3A")]
	public class SPODBSettings : SPPersistedObject
	{
		// Token: 0x1700617D RID: 24957
		// (get) Token: 0x060144A3 RID: 83107 RVA: 0x007DAC2C File Offset: 0x007D8E2C
		public SPClientVersionBlockingSettings ClientVersionBlockingSettings
		{
			get
			{
				if (this.m_clientVersionBlockingSettings == null)
				{
					return null;
				}
				return this.m_clientVersionBlockingSettings;
			}
		}

		// Token: 0x060144A4 RID: 83108 RVA: 0x007DAC3E File Offset: 0x007D8E3E
		public SPODBSettings()
		{
		}

		// Token: 0x060144A5 RID: 83109 RVA: 0x007DAC51 File Offset: 0x007D8E51
		public SPODBSettings(SPWebApplication parent)
			: base(string.Empty, parent)
		{
		}

		// Token: 0x1700617E RID: 24958
		// (get) Token: 0x060144A6 RID: 83110 RVA: 0x007DAC6C File Offset: 0x007D8E6C
		public static SPODBSettings Current
		{
			get
			{
				SPContext spcontext = SPContext.Current;
				if (spcontext == null)
				{
					throw new ArgumentNullException("SPContext");
				}
				SPSite site = spcontext.Site;
				SPWebApplication webApplication = site.WebApplication;
				return webApplication.ODBSettings;
			}
		}

		// Token: 0x060144A7 RID: 83111 RVA: 0x007DACA1 File Offset: 0x007D8EA1
		internal void CheckCurrentClientVersion()
		{
			if (this.m_clientVersionBlockingSettings != null && this.m_clientVersionBlockingSettings.IsCurrentClientBlockedByRules())
			{
				SoapServerException.ThrowSoapException("UserAgentBanned", 400);
			}
		}

		// Token: 0x0400D472 RID: 54386
		private const string ODBClientBlockedErrorMsg = "UserAgentBanned";

		// Token: 0x0400D473 RID: 54387
		private const int ODBClientBlockedErrorCode = 400;

		// Token: 0x0400D474 RID: 54388
		[Persisted]
		private SPClientVersionBlockingSettings m_clientVersionBlockingSettings = new SPClientVersionBlockingSettings();
	}
}
