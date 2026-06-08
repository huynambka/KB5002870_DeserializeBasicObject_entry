using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001B67 RID: 7015
	internal static class SPRequestSecurityTokenPropertiesConstants
	{
		// Token: 0x17005542 RID: 21826
		// (get) Token: 0x0601171B RID: 71451 RVA: 0x006C89CB File Offset: 0x006C6BCB
		internal static string[] PropertiesNames
		{
			get
			{
				return SPRequestSecurityTokenPropertiesConstants.s_PropertiesNames;
			}
		}

		// Token: 0x17005543 RID: 21827
		// (get) Token: 0x0601171C RID: 71452 RVA: 0x006C89D2 File Offset: 0x006C6BD2
		public static string CanStoreTokenReference
		{
			get
			{
				return SPRequestSecurityTokenPropertiesConstants.PropertiesNames[0];
			}
		}

		// Token: 0x17005544 RID: 21828
		// (get) Token: 0x0601171D RID: 71453 RVA: 0x006C89DB File Offset: 0x006C6BDB
		public static string IsOAuthRequest
		{
			get
			{
				return SPRequestSecurityTokenPropertiesConstants.PropertiesNames[1];
			}
		}

		// Token: 0x17005545 RID: 21829
		// (get) Token: 0x0601171E RID: 71454 RVA: 0x006C89E4 File Offset: 0x006C6BE4
		public static string FormsAuthenticationOptions
		{
			get
			{
				return SPRequestSecurityTokenPropertiesConstants.PropertiesNames[2];
			}
		}

		// Token: 0x17005546 RID: 21830
		// (get) Token: 0x0601171F RID: 71455 RVA: 0x006C89ED File Offset: 0x006C6BED
		public static string ShouldGenerateCookie
		{
			get
			{
				return SPRequestSecurityTokenPropertiesConstants.PropertiesNames[3];
			}
		}

		// Token: 0x17005547 RID: 21831
		// (get) Token: 0x06011720 RID: 71456 RVA: 0x006C89F6 File Offset: 0x006C6BF6
		public static string SessionAttributes
		{
			get
			{
				return SPRequestSecurityTokenPropertiesConstants.PropertiesNames[4];
			}
		}

		// Token: 0x17005548 RID: 21832
		// (get) Token: 0x06011721 RID: 71457 RVA: 0x006C89FF File Offset: 0x006C6BFF
		public static string SessionAttributesToUpdate
		{
			get
			{
				return SPRequestSecurityTokenPropertiesConstants.PropertiesNames[5];
			}
		}

		// Token: 0x17005549 RID: 21833
		// (get) Token: 0x06011722 RID: 71458 RVA: 0x006C8A08 File Offset: 0x006C6C08
		public static string SharingSessionId
		{
			get
			{
				return SPRequestSecurityTokenPropertiesConstants.PropertiesNames[6];
			}
		}

		// Token: 0x1700554A RID: 21834
		// (get) Token: 0x06011723 RID: 71459 RVA: 0x006C8A11 File Offset: 0x006C6C11
		public static string LastAttestationTime
		{
			get
			{
				return SPRequestSecurityTokenPropertiesConstants.PropertiesNames[7];
			}
		}

		// Token: 0x1700554B RID: 21835
		// (get) Token: 0x06011724 RID: 71460 RVA: 0x006C8A1A File Offset: 0x006C6C1A
		public static string TokenBindingId
		{
			get
			{
				return SPRequestSecurityTokenPropertiesConstants.PropertiesNames[8];
			}
		}

		// Token: 0x1700554C RID: 21836
		// (get) Token: 0x06011725 RID: 71461 RVA: 0x006C8A23 File Offset: 0x006C6C23
		public static string NextCAPolicyCheckTime
		{
			get
			{
				return SPRequestSecurityTokenPropertiesConstants.PropertiesNames[9];
			}
		}

		// Token: 0x1700554D RID: 21837
		// (get) Token: 0x06011726 RID: 71462 RVA: 0x006C8A2D File Offset: 0x006C6C2D
		public static string ExtendedCAPolicyCheckTime
		{
			get
			{
				return SPRequestSecurityTokenPropertiesConstants.PropertiesNames[10];
			}
		}

		// Token: 0x06011727 RID: 71463 RVA: 0x006C8A37 File Offset: 0x006C6C37
		public static bool IsValidPropertyName(string propertyName)
		{
			if (propertyName == null)
			{
				throw new ArgumentNullException("propertyName");
			}
			if (string.IsNullOrWhiteSpace("propertyName"))
			{
				throw new ArgumentException(null, "propertyName");
			}
			return -1 != Array.IndexOf<string>(SPRequestSecurityTokenPropertiesConstants.PropertiesNames, propertyName);
		}

		// Token: 0x0400B79F RID: 47007
		private static string[] s_PropertiesNames = new string[]
		{
			"CanStoreTokenReference", "IsOAuthRequest", "FormsAuthenticationOptions", "ShouldGenerateCookie", "SessionAttributes", "SessionAttributesToUpdate", "SharingSessionId", "LastAttestationTime", "TokenBindingId", "NextCAPolicyCheckTime",
			"ExtendedCAPolicyCheckTime"
		};
	}
}
