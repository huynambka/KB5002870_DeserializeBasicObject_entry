using System;
using System.Security;
using System.Threading;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A23 RID: 2595
	public sealed class SPFileNotFoundErrorThrottlingSettings : SPAutoSerializingObject
	{
		// Token: 0x17001EC1 RID: 7873
		// (get) Token: 0x06006C7E RID: 27774 RVA: 0x0032EDA4 File Offset: 0x0032CFA4
		internal SPAgeOutCache<string, SPResourceTally> Cache
		{
			get
			{
				if (this.m_cache == null && this.WindowCount > 0 && this.WindowSize > TimeSpan.Zero && this.FileNotFoundErrorLimit > 0)
				{
					SPAgeOutCache<string, SPResourceTally> spageOutCache = new SPAgeOutCache<string, SPResourceTally>(new Func<string, SPResourceTally>(this.TallyFactory), new SPLongTickTimer(this.WindowSize.Ticks * (long)this.WindowCount), StringComparer.OrdinalIgnoreCase);
					Interlocked.CompareExchange<SPAgeOutCache<string, SPResourceTally>>(ref this.m_cache, spageOutCache, null);
				}
				return this.m_cache;
			}
		}

		// Token: 0x17001EC2 RID: 7874
		// (get) Token: 0x06006C7F RID: 27775 RVA: 0x0032EE23 File Offset: 0x0032D023
		// (set) Token: 0x06006C80 RID: 27776 RVA: 0x0032EE2B File Offset: 0x0032D02B
		public TimeSpan WindowSize
		{
			get
			{
				return this.m_windowSize;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_windowSize = value;
				this.InvalidateCache();
			}
		}

		// Token: 0x17001EC3 RID: 7875
		// (get) Token: 0x06006C81 RID: 27777 RVA: 0x0032EE40 File Offset: 0x0032D040
		// (set) Token: 0x06006C82 RID: 27778 RVA: 0x0032EE48 File Offset: 0x0032D048
		public int WindowCount
		{
			get
			{
				return this.m_windowCount;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_windowCount = value;
				this.InvalidateCache();
			}
		}

		// Token: 0x17001EC4 RID: 7876
		// (get) Token: 0x06006C83 RID: 27779 RVA: 0x0032EE5D File Offset: 0x0032D05D
		// (set) Token: 0x06006C84 RID: 27780 RVA: 0x0032EE65 File Offset: 0x0032D065
		public int FileNotFoundErrorLimit
		{
			get
			{
				return this.m_fileNotFoundErrorlimit;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_fileNotFoundErrorlimit = value;
				this.InvalidateCache();
			}
		}

		// Token: 0x17001EC5 RID: 7877
		// (get) Token: 0x06006C85 RID: 27781 RVA: 0x0032EE7A File Offset: 0x0032D07A
		// (set) Token: 0x06006C86 RID: 27782 RVA: 0x0032EE82 File Offset: 0x0032D082
		public string ThrottledClientID
		{
			get
			{
				return this.m_throttledClientID;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_throttledClientID = value;
				this.InvalidateCache();
			}
		}

		// Token: 0x17001EC6 RID: 7878
		// (get) Token: 0x06006C87 RID: 27783 RVA: 0x0032EE97 File Offset: 0x0032D097
		// (set) Token: 0x06006C88 RID: 27784 RVA: 0x0032EE9F File Offset: 0x0032D09F
		public string ThrottledBuildNumber
		{
			get
			{
				return this.m_throttledBuildNumber;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_throttledBuildNumber = value;
				this.InvalidateCache();
			}
		}

		// Token: 0x17001EC7 RID: 7879
		// (get) Token: 0x06006C89 RID: 27785 RVA: 0x0032EEB4 File Offset: 0x0032D0B4
		// (set) Token: 0x06006C8A RID: 27786 RVA: 0x0032EEBC File Offset: 0x0032D0BC
		public bool ThrottlingEnabled
		{
			get
			{
				return this.m_throttlingEnabled;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_throttlingEnabled = value;
				this.InvalidateCache();
			}
		}

		// Token: 0x17001EC8 RID: 7880
		// (get) Token: 0x06006C8B RID: 27787 RVA: 0x0032EED1 File Offset: 0x0032D0D1
		// (set) Token: 0x06006C8C RID: 27788 RVA: 0x0032EED9 File Offset: 0x0032D0D9
		public int ErrorCode
		{
			get
			{
				return this.m_errorCode;
			}
			set
			{
				this.m_errorCode = value;
			}
		}

		// Token: 0x06006C8D RID: 27789 RVA: 0x0032EEE2 File Offset: 0x0032D0E2
		public SPFileNotFoundErrorThrottlingSettings()
		{
		}

		// Token: 0x06006C8E RID: 27790 RVA: 0x0032EEEA File Offset: 0x0032D0EA
		internal SPFileNotFoundErrorThrottlingSettings(SPFarm farm)
			: this()
		{
			this.m_farm = farm;
		}

		// Token: 0x06006C8F RID: 27791 RVA: 0x0032EEF9 File Offset: 0x0032D0F9
		private void AssertCurrentUserIsAdministrator()
		{
			if (!this.m_farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x06006C90 RID: 27792 RVA: 0x0032EF20 File Offset: 0x0032D120
		private SPResourceTally TallyFactory(string key)
		{
			SPResourceTallySettings spresourceTallySettings = new SPResourceTallySettings(new SPLongTickTimer(this.WindowSize.Ticks), SPResourceKind.CobaltFileNotFoundError, null, this.FileNotFoundErrorLimit * 2, this.FileNotFoundErrorLimit, SPResourceTallyType.FileNotFound, null);
			return new SPResourceTally(spresourceTallySettings, this.WindowCount);
		}

		// Token: 0x06006C91 RID: 27793 RVA: 0x0032EF64 File Offset: 0x0032D164
		private void InvalidateCache()
		{
			this.m_cache = null;
		}

		// Token: 0x06006C92 RID: 27794 RVA: 0x0032EF6D File Offset: 0x0032D16D
		protected override void OnDeserialization()
		{
			this.m_farm = this.m_ContainingObject.Farm;
			base.OnDeserialization();
			this.InvalidateCache();
		}

		// Token: 0x06006C93 RID: 27795 RVA: 0x0032EF8C File Offset: 0x0032D18C
		internal static SPFileNotFoundErrorThrottlingSettings GetDefault(SPFarm farm)
		{
			return new SPFileNotFoundErrorThrottlingSettings(farm)
			{
				m_windowSize = TimeSpan.FromSeconds(5.0),
				m_windowCount = 6,
				m_fileNotFoundErrorlimit = 2,
				m_throttledClientID = "msosync",
				m_throttledBuildNumber = "15.0.4551.1011",
				m_throttlingEnabled = false,
				m_errorCode = (int)SPWin32ErrorHelper.HresultFromWin32(87U)
			};
		}

		// Token: 0x04003FA7 RID: 16295
		[Persisted]
		private TimeSpan m_windowSize;

		// Token: 0x04003FA8 RID: 16296
		[Persisted]
		private int m_windowCount;

		// Token: 0x04003FA9 RID: 16297
		[Persisted]
		private int m_fileNotFoundErrorlimit;

		// Token: 0x04003FAA RID: 16298
		[Persisted]
		private string m_throttledClientID;

		// Token: 0x04003FAB RID: 16299
		[Persisted]
		private string m_throttledBuildNumber;

		// Token: 0x04003FAC RID: 16300
		[Persisted]
		private bool m_throttlingEnabled;

		// Token: 0x04003FAD RID: 16301
		[Persisted]
		private int m_errorCode;

		// Token: 0x04003FAE RID: 16302
		private SPFarm m_farm;

		// Token: 0x04003FAF RID: 16303
		private SPAgeOutCache<string, SPResourceTally> m_cache;
	}
}
