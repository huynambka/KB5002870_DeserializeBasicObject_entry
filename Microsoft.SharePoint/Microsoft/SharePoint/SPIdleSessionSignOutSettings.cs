using System;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001303 RID: 4867
	internal class SPIdleSessionSignOutSettings
	{
		// Token: 0x170039B2 RID: 14770
		// (get) Token: 0x0600C0E6 RID: 49382 RVA: 0x004DE852 File Offset: 0x004DCA52
		// (set) Token: 0x0600C0E7 RID: 49383 RVA: 0x004DE85A File Offset: 0x004DCA5A
		internal bool Enabled { get; private set; }

		// Token: 0x170039B3 RID: 14771
		// (get) Token: 0x0600C0E8 RID: 49384 RVA: 0x004DE863 File Offset: 0x004DCA63
		// (set) Token: 0x0600C0E9 RID: 49385 RVA: 0x004DE86B File Offset: 0x004DCA6B
		internal long WarnAfter { get; private set; }

		// Token: 0x170039B4 RID: 14772
		// (get) Token: 0x0600C0EA RID: 49386 RVA: 0x004DE874 File Offset: 0x004DCA74
		// (set) Token: 0x0600C0EB RID: 49387 RVA: 0x004DE87C File Offset: 0x004DCA7C
		internal long SignOutAfter { get; private set; }

		// Token: 0x0600C0EC RID: 49388 RVA: 0x004DE888 File Offset: 0x004DCA88
		internal SPIdleSessionSignOutSettings(string serialized)
		{
			bool flag = false;
			try
			{
				string[] array = serialized.Split(new string[] { this._delimiter }, 3, StringSplitOptions.None);
				if (array.Length <= 0)
				{
					ULS.SendTraceTag(21762458U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to initialize SPBaseIdleSessionSignOutSettings object from serialized string. Value: '{0}'.", new object[] { serialized });
				}
				else if (!(this.Enabled = bool.Parse(array[0])))
				{
					ULS.SendTraceTag(21762459U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Initialize SPBaseIdleSessionSignOutSettings object from serialized string. Enabled:'{0}'.", new object[] { array[0] });
					flag = true;
				}
				else if (array.Length == 3)
				{
					this.WarnAfter = long.Parse(array[1]);
					this.SignOutAfter = long.Parse(array[2]);
					ULS.SendTraceTag(21762460U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Initialize SPBaseIdleSessionSignOutSettings object from serialized string. Enabled:'{0}', WarnAfter: '{1}', SignOutAfter: '{2}'.", new object[]
					{
						array[0],
						array[1],
						array[2]
					});
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(21762461U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to initialize SPBaseIdleSessionSignOutSettings object from serialized string. Value: '{0}'.", new object[] { serialized });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21762462U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to initialize SPBaseIdleSessionSignOutSettings object from serialized string. Value: '{0}', Exception: '{1}'.", new object[] { serialized, ex });
			}
			if (!flag)
			{
				this.Enabled = false;
				this.WarnAfter = 0L;
				this.SignOutAfter = 0L;
			}
		}

		// Token: 0x0600C0ED RID: 49389 RVA: 0x004DEA1C File Offset: 0x004DCC1C
		internal SPIdleSessionSignOutSettings(bool enabled, long warnAfter, long signOutAfter)
		{
			this.Enabled = enabled;
			if (this.Enabled)
			{
				this.WarnAfter = warnAfter;
				this.SignOutAfter = signOutAfter;
			}
		}

		// Token: 0x0600C0EE RID: 49390 RVA: 0x004DEA4C File Offset: 0x004DCC4C
		internal virtual void Set(bool enabled, long warnAfter = 0L, long signOutAfter = 0L)
		{
			this.Enabled = enabled;
			if (this.Enabled)
			{
				this.WarnAfter = warnAfter;
				this.SignOutAfter = signOutAfter;
			}
			this._serialized = null;
		}

		// Token: 0x0600C0EF RID: 49391 RVA: 0x004DEA74 File Offset: 0x004DCC74
		internal string Serialize()
		{
			if (string.IsNullOrEmpty(this._serialized))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(this.Enabled.ToString());
				if (this.Enabled)
				{
					stringBuilder.Append(this._delimiter).Append(this.WarnAfter).Append(this._delimiter);
					stringBuilder.Append(this.SignOutAfter);
				}
				this._serialized = stringBuilder.ToString();
				ULS.SendTraceTag(21762463U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Idle session settings serialized. Value: {0}.", new object[] { this._serialized });
			}
			return this._serialized;
		}

		// Token: 0x0600C0F0 RID: 49392 RVA: 0x004DEB20 File Offset: 0x004DCD20
		internal bool Validate()
		{
			bool flag = true;
			if (this.Enabled)
			{
				if (this.WarnAfter >= this.SignOutAfter)
				{
					ULS.SendTraceTag(21762464U, ULSCat.msoulscat_WSS_PolicyEnforcement, ULSTraceLevel.Medium, "Warn after value must be less than the sign out after value. WarnAfter: '{0}', SignOutAfter: '{1}'.", new object[] { this.WarnAfter, this.SignOutAfter });
					flag = false;
				}
				else if (this.WarnAfter < 1L)
				{
					ULS.SendTraceTag(21762465U, ULSCat.msoulscat_WSS_PolicyEnforcement, ULSTraceLevel.Medium, "Warn after value must be greater than or equal to 4 minutes. WarnAfter: '{0}', SignOutAfter: '{1}'.", new object[] { this.WarnAfter, this.SignOutAfter });
					flag = false;
				}
				else if (this.SignOutAfter < 2L)
				{
					ULS.SendTraceTag(21762466U, ULSCat.msoulscat_WSS_PolicyEnforcement, ULSTraceLevel.Medium, "Sign out after value must be greater than or equal to 5 minutes. WarnAfter: '{0}', SignOutAfter: '{1}'.", new object[] { this.WarnAfter, this.SignOutAfter });
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x040071AF RID: 29103
		private const long warnAfterMinimum = 1L;

		// Token: 0x040071B0 RID: 29104
		private const long signOutAfterMinimum = 2L;

		// Token: 0x040071B1 RID: 29105
		private string _serialized;

		// Token: 0x040071B2 RID: 29106
		private string _delimiter = ",";
	}
}
