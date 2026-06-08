using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000904 RID: 2308
	[Guid("DCB63590-5B13-49FF-9187-AE515D1F4EBB")]
	public sealed class SPHttpStrictTransportSecuritySettings : SPAutoSerializingObject
	{
		// Token: 0x17001ADA RID: 6874
		// (get) Token: 0x06005FDC RID: 24540 RVA: 0x002D8D8A File Offset: 0x002D6F8A
		// (set) Token: 0x06005FDD RID: 24541 RVA: 0x002D8D92 File Offset: 0x002D6F92
		public bool IsEnabled
		{
			get
			{
				return this.m_Enabled;
			}
			set
			{
				if (null == this.m_ContainingObject || !this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_Enabled = value;
			}
		}

		// Token: 0x17001ADB RID: 6875
		// (get) Token: 0x06005FDE RID: 24542 RVA: 0x002D8DD1 File Offset: 0x002D6FD1
		// (set) Token: 0x06005FDF RID: 24543 RVA: 0x002D8DDC File Offset: 0x002D6FDC
		public int MaxAge
		{
			get
			{
				return this.m_MaxAge;
			}
			set
			{
				if (null == this.m_ContainingObject || !this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("MaxAge", SPResource.GetString("NeedZeroOrGreater", new object[] { value }));
				}
				this.m_MaxAge = value;
			}
		}

		// Token: 0x06005FE0 RID: 24544 RVA: 0x002D8E50 File Offset: 0x002D7050
		public SPHttpStrictTransportSecuritySettings()
		{
		}

		// Token: 0x06005FE1 RID: 24545 RVA: 0x002D8E63 File Offset: 0x002D7063
		internal SPHttpStrictTransportSecuritySettings(SPPersistedObject containingObject)
		{
			this.m_ContainingObject = containingObject;
			this.InitializeSettingsFromFarm(this.m_ContainingObject.Farm);
		}

		// Token: 0x06005FE2 RID: 24546 RVA: 0x002D8E90 File Offset: 0x002D7090
		private void InitializeSettingsFromFarm(SPFarm farm)
		{
			if (farm == null)
			{
				throw new ArgumentNullException("farm");
			}
			this.IsEnabled = farm.InitializationSettings.GetValueOrDefault<bool>("HttpStrictTransportSecurityEnabled", false);
			this.MaxAge = farm.InitializationSettings.GetValueOrDefault<int>("HttpStrictTransportSecurityMaxAge", 31536000);
		}

		// Token: 0x04003987 RID: 14727
		private const int DefaultMaxAge = 31536000;

		// Token: 0x04003988 RID: 14728
		[Persisted]
		private bool m_Enabled;

		// Token: 0x04003989 RID: 14729
		[Persisted]
		private int m_MaxAge = 31536000;
	}
}
