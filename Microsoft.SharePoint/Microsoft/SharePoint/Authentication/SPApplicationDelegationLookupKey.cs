using System;
using System.Globalization;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x02001021 RID: 4129
	internal sealed class SPApplicationDelegationLookupKey
	{
		// Token: 0x0600A6FD RID: 42749 RVA: 0x0043B415 File Offset: 0x00439615
		private SPApplicationDelegationLookupKey(SPApplicationDelegationLookupKeyType lookupKeyType)
		{
			SPApplicationDelegationLookupKey.ValidateLookupKeyType(lookupKeyType);
			this.m_LookupKeyType = lookupKeyType;
		}

		// Token: 0x0600A6FE RID: 42750 RVA: 0x0043B42C File Offset: 0x0043962C
		internal static SPApplicationDelegationLookupKey LookupByUser(SPApplicationDelegationUserPrincipal userPrincipal)
		{
			if (userPrincipal == null)
			{
				throw new ArgumentNullException("userPrincipal");
			}
			return new SPApplicationDelegationLookupKey(SPApplicationDelegationLookupKeyType.LookupByUser)
			{
				m_UserPrincipal = userPrincipal
			};
		}

		// Token: 0x0600A6FF RID: 42751 RVA: 0x0043B458 File Offset: 0x00439658
		internal static SPApplicationDelegationLookupKey LookupByApplication(SPApplicationDelegationApplicationPrincipal applicationPrincipal)
		{
			if (applicationPrincipal == null)
			{
				throw new ArgumentNullException("applicationPrincipal");
			}
			return new SPApplicationDelegationLookupKey(SPApplicationDelegationLookupKeyType.LookupByApplication)
			{
				m_ApplicationPrincipal = applicationPrincipal
			};
		}

		// Token: 0x0600A700 RID: 42752 RVA: 0x0043B484 File Offset: 0x00439684
		internal static SPApplicationDelegationLookupKey LookupByApplicationAndUser(SPApplicationDelegationApplicationPrincipal applicationPrincipal, SPApplicationDelegationUserPrincipal userPrincipal)
		{
			if (applicationPrincipal == null)
			{
				throw new ArgumentNullException("applicationPrincipal");
			}
			if (userPrincipal == null)
			{
				throw new ArgumentNullException("userPrincipal");
			}
			return new SPApplicationDelegationLookupKey(SPApplicationDelegationLookupKeyType.LookupByApplicationAndUser)
			{
				m_ApplicationPrincipal = applicationPrincipal,
				m_UserPrincipal = userPrincipal
			};
		}

		// Token: 0x170032B6 RID: 12982
		// (get) Token: 0x0600A701 RID: 42753 RVA: 0x0043B4C5 File Offset: 0x004396C5
		internal SPApplicationDelegationLookupKeyType LookupKeyType
		{
			get
			{
				return this.m_LookupKeyType;
			}
		}

		// Token: 0x170032B7 RID: 12983
		// (get) Token: 0x0600A702 RID: 42754 RVA: 0x0043B4CD File Offset: 0x004396CD
		internal SPApplicationDelegationApplicationPrincipal ApplicationPrincipal
		{
			get
			{
				return this.m_ApplicationPrincipal;
			}
		}

		// Token: 0x170032B8 RID: 12984
		// (get) Token: 0x0600A703 RID: 42755 RVA: 0x0043B4D5 File Offset: 0x004396D5
		internal SPApplicationDelegationUserPrincipal UserPrincipal
		{
			get
			{
				return this.m_UserPrincipal;
			}
		}

		// Token: 0x170032B9 RID: 12985
		// (get) Token: 0x0600A704 RID: 42756 RVA: 0x0043B4E0 File Offset: 0x004396E0
		internal string DiagnosticString
		{
			get
			{
				string text = null;
				if (SPApplicationDelegationLookupKeyType.LookupByApplicationAndUser == this.m_LookupKeyType)
				{
					text = string.Format(CultureInfo.InvariantCulture, "LookupKeyType: '{0}', ApplicationPrincipal: '{1}', UserPrincipal: [{2}]", new object[]
					{
						this.m_LookupKeyType.ToString(),
						this.m_ApplicationPrincipal.ToString(),
						this.m_UserPrincipal.DiagnosticString
					});
				}
				else if (SPApplicationDelegationLookupKeyType.LookupByApplication == this.m_LookupKeyType)
				{
					text = string.Format(CultureInfo.InvariantCulture, "LookupKeyType: '{0}', ApplicationIdentifier: '{1}'", new object[]
					{
						this.m_LookupKeyType.ToString(),
						this.m_ApplicationPrincipal.ToString()
					});
				}
				else if (this.m_LookupKeyType == SPApplicationDelegationLookupKeyType.LookupByUser)
				{
					text = string.Format(CultureInfo.InvariantCulture, "LookupKeyType: '{0}', UserIdentifier: [{1}]", new object[]
					{
						this.m_LookupKeyType.ToString(),
						this.m_UserPrincipal.DiagnosticString
					});
				}
				return text;
			}
		}

		// Token: 0x0600A705 RID: 42757 RVA: 0x0043B5CA File Offset: 0x004397CA
		private static void ValidateLookupKeyType(SPApplicationDelegationLookupKeyType lookupKeyType)
		{
			if (lookupKeyType != SPApplicationDelegationLookupKeyType.LookupByUser && SPApplicationDelegationLookupKeyType.LookupByApplication != lookupKeyType && SPApplicationDelegationLookupKeyType.LookupByApplicationAndUser != lookupKeyType)
			{
				throw new ArgumentOutOfRangeException("lookupKeyType");
			}
		}

		// Token: 0x04006081 RID: 24705
		private SPApplicationDelegationLookupKeyType m_LookupKeyType;

		// Token: 0x04006082 RID: 24706
		private SPApplicationDelegationApplicationPrincipal m_ApplicationPrincipal;

		// Token: 0x04006083 RID: 24707
		private SPApplicationDelegationUserPrincipal m_UserPrincipal;
	}
}
