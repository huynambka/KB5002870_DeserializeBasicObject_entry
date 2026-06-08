using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C75 RID: 3189
	internal sealed class SPIisApplicationSettings
	{
		// Token: 0x060088D2 RID: 35026 RVA: 0x003C58E8 File Offset: 0x003C3AE8
		public SPIisApplicationSettings()
		{
			this.m_EnabledProtocols = new HashSet<string>();
			this.m_EnabledAuthenticationModes = SPIisApplicationSettings.AuthenticationMode.None;
		}

		// Token: 0x170028EF RID: 10479
		// (get) Token: 0x060088D3 RID: 35027 RVA: 0x003C5902 File Offset: 0x003C3B02
		public HashSet<string> EnabledProtocols
		{
			get
			{
				return this.m_EnabledProtocols;
			}
		}

		// Token: 0x170028F0 RID: 10480
		// (get) Token: 0x060088D4 RID: 35028 RVA: 0x003C590A File Offset: 0x003C3B0A
		public SPIisApplicationSettings.AuthenticationMode EnabledAuthenticationModes
		{
			get
			{
				return this.m_EnabledAuthenticationModes;
			}
		}

		// Token: 0x060088D5 RID: 35029 RVA: 0x003C5914 File Offset: 0x003C3B14
		internal SPIisApplicationSettings(object marshaledForAdminService)
		{
			if (marshaledForAdminService == null)
			{
				throw new ArgumentNullException("marshaledForAdminService");
			}
			object[] array = (object[])marshaledForAdminService;
			if (array == null || array.Length != 2)
			{
				throw new ArgumentOutOfRangeException("marshaledForAdminService");
			}
			string[] array2 = (string[])array[0];
			this.m_EnabledProtocols = new HashSet<string>(array2);
			this.m_EnabledAuthenticationModes = (SPIisApplicationSettings.AuthenticationMode)array[1];
		}

		// Token: 0x060088D6 RID: 35030 RVA: 0x003C5974 File Offset: 0x003C3B74
		internal static object MarshalForAdminService(SPIisApplicationSettings toMarshal)
		{
			if (toMarshal == null)
			{
				return null;
			}
			object[] array = new object[2];
			string[] array2 = new string[toMarshal.m_EnabledProtocols.Count];
			toMarshal.m_EnabledProtocols.CopyTo(array2);
			array[0] = array2;
			array[1] = (int)toMarshal.m_EnabledAuthenticationModes;
			return array;
		}

		// Token: 0x04004CC2 RID: 19650
		private HashSet<string> m_EnabledProtocols;

		// Token: 0x04004CC3 RID: 19651
		private SPIisApplicationSettings.AuthenticationMode m_EnabledAuthenticationModes;

		// Token: 0x02000C76 RID: 3190
		[Flags]
		internal enum AuthenticationMode
		{
			// Token: 0x04004CC5 RID: 19653
			None = 0,
			// Token: 0x04004CC6 RID: 19654
			Anonymous = 1,
			// Token: 0x04004CC7 RID: 19655
			WindowsNtlm = 2,
			// Token: 0x04004CC8 RID: 19656
			WindowsNegotiate = 4
		}

		// Token: 0x02000C77 RID: 3191
		private enum MarshalIndex
		{
			// Token: 0x04004CCA RID: 19658
			EnabledProtocols,
			// Token: 0x04004CCB RID: 19659
			EnabledAuthenticationModes,
			// Token: 0x04004CCC RID: 19660
			Length
		}
	}
}
