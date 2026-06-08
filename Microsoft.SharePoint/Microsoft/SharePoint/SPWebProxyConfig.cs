using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001729 RID: 5929
	[Guid("415CECA2-125D-492D-8FD0-9E0F7670D881")]
	public class SPWebProxyConfig : SPPersistedObject
	{
		// Token: 0x0600F547 RID: 62791 RVA: 0x005FDA44 File Offset: 0x005FBC44
		private static SPPersistedObject GetParent()
		{
			if (SPWebProxyConfig.s_parent == null)
			{
				SPWebProxyConfig.s_parent = SPWebService.ContentService;
			}
			return SPWebProxyConfig.s_parent;
		}

		// Token: 0x0600F548 RID: 62792 RVA: 0x005FDA62 File Offset: 0x005FBC62
		public SPWebProxyConfig()
			: base(string.Empty, SPWebProxyConfig.GetParent())
		{
		}

		// Token: 0x17004BAA RID: 19370
		// (get) Token: 0x0600F549 RID: 62793 RVA: 0x005FDA90 File Offset: 0x005FBC90
		public static SPWebProxyConfig Current
		{
			get
			{
				SPWebProxyConfig spwebProxyConfig = SPWebProxyConfig.GetParent().GetChild<SPWebProxyConfig>();
				if (spwebProxyConfig == null)
				{
					spwebProxyConfig = new SPWebProxyConfig();
				}
				return spwebProxyConfig;
			}
		}

		// Token: 0x17004BAB RID: 19371
		// (get) Token: 0x0600F54A RID: 62794 RVA: 0x005FDAB8 File Offset: 0x005FBCB8
		// (set) Token: 0x0600F54B RID: 62795 RVA: 0x005FDAC0 File Offset: 0x005FBCC0
		public int ResponseTimeout
		{
			get
			{
				return this.m_responseTimeout;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value", SPResource.GetString("WebProxyConfigValueMustBePositive", new object[0]));
				}
				ULS.SendTraceTag(1978648U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Change of config setting ResponseTimeout from {0} to {1} not persisted yet.", new object[] { this.m_responseTimeout, value });
				this.m_responseTimeout = value;
				this.Update();
			}
		}

		// Token: 0x17004BAC RID: 19372
		// (get) Token: 0x0600F54C RID: 62796 RVA: 0x005FDB2E File Offset: 0x005FBD2E
		// (set) Token: 0x0600F54D RID: 62797 RVA: 0x005FDB38 File Offset: 0x005FBD38
		public int MaxResponseSize
		{
			get
			{
				return this.m_maxResponseSize;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value", SPResource.GetString("WebProxyConfigValueMustBePositive", new object[0]));
				}
				ULS.SendTraceTag(1978649U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Change of config setting MaxResponseSize from {0} to {1} not persisted yet.", new object[] { this.m_maxResponseSize, value });
				this.m_maxResponseSize = value;
				this.Update();
			}
		}

		// Token: 0x17004BAD RID: 19373
		// (get) Token: 0x0600F54E RID: 62798 RVA: 0x005FDBA6 File Offset: 0x005FBDA6
		// (set) Token: 0x0600F54F RID: 62799 RVA: 0x005FDBB0 File Offset: 0x005FBDB0
		public int MaxActiveRequestCountPerFrontEnd
		{
			get
			{
				return this.m_maxActiveRequestCountPerFrontEnd;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value", SPResource.GetString("WebProxyConfigValueMustBePositive", new object[0]));
				}
				ULS.SendTraceTag(1978650U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Change of config setting MaxActiveRequestCountPerFrontEnd form {0} to {1} not persisted yet.", new object[] { this.m_maxActiveRequestCountPerFrontEnd, value });
				this.m_maxActiveRequestCountPerFrontEnd = value;
				this.Update();
			}
		}

		// Token: 0x17004BAE RID: 19374
		// (get) Token: 0x0600F550 RID: 62800 RVA: 0x005FDC20 File Offset: 0x005FBE20
		public int MaxActiveRequestCountPerAppPerFrontEnd
		{
			get
			{
				int num = this.m_maxActiveRequestCountPerFrontEnd * 2 / 100;
				if (num >= 2)
				{
					return num;
				}
				return 2;
			}
		}

		// Token: 0x04009840 RID: 38976
		[Persisted]
		private int m_responseTimeout = 30;

		// Token: 0x04009841 RID: 38977
		[Persisted]
		private int m_maxResponseSize = 204800;

		// Token: 0x04009842 RID: 38978
		[Persisted]
		private int m_maxActiveRequestCountPerFrontEnd = 100;

		// Token: 0x04009843 RID: 38979
		private static SPPersistedObject s_parent;
	}
}
