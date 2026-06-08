using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F6E RID: 8046
	[Serializable]
	internal sealed class UpdatePropertiesWebPartDataSet
	{
		// Token: 0x17005FCC RID: 24524
		// (get) Token: 0x06013DD2 RID: 81362 RVA: 0x007B2633 File Offset: 0x007B0833
		public byte[] AllUsersProperties
		{
			get
			{
				return this._allUserProperties;
			}
		}

		// Token: 0x17005FCD RID: 24525
		// (get) Token: 0x06013DD3 RID: 81363 RVA: 0x007B263B File Offset: 0x007B083B
		public byte[] PerUserProperties
		{
			get
			{
				return this._perUserProperties;
			}
		}

		// Token: 0x17005FCE RID: 24526
		// (get) Token: 0x06013DD4 RID: 81364 RVA: 0x007B2643 File Offset: 0x007B0843
		public string WebPartIdProperty
		{
			get
			{
				return this._webPartIdProperty;
			}
		}

		// Token: 0x17005FCF RID: 24527
		// (get) Token: 0x06013DD5 RID: 81365 RVA: 0x007B264B File Offset: 0x007B084B
		// (set) Token: 0x06013DD6 RID: 81366 RVA: 0x007B2653 File Offset: 0x007B0853
		public bool SafeAgainstScript
		{
			get
			{
				return this._safeAgainstScript;
			}
			internal set
			{
				this._safeAgainstScript = value;
			}
		}

		// Token: 0x0400D014 RID: 53268
		private byte[] _allUserProperties;

		// Token: 0x0400D015 RID: 53269
		private byte[] _perUserProperties;

		// Token: 0x0400D016 RID: 53270
		private string _webPartIdProperty;

		// Token: 0x0400D017 RID: 53271
		private bool _safeAgainstScript;
	}
}
