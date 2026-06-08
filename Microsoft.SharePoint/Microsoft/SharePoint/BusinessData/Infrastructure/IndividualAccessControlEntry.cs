using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x0200360A RID: 13834
	[DataContract]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class IndividualAccessControlEntry : IAccessControlEntry
	{
		// Token: 0x060202E4 RID: 131812 RVA: 0x00B26E14 File Offset: 0x00B25014
		public IndividualAccessControlEntry(string identityName)
		{
			if (identityName == null)
			{
				throw new ArgumentNullException("identityName");
			}
			this.identityName = identityName;
		}

		// Token: 0x060202E5 RID: 131813 RVA: 0x00B26E31 File Offset: 0x00B25031
		public IndividualAccessControlEntry(string identityName, BdcRights rights)
		{
			if (identityName == null)
			{
				throw new ArgumentNullException("identityName");
			}
			this.identityName = identityName;
			this.rightsMask = rights;
		}

		// Token: 0x060202E6 RID: 131814 RVA: 0x00B26E55 File Offset: 0x00B25055
		public IndividualAccessControlEntry(string identityName, string displayName, BdcRights rights)
		{
			if (identityName == null)
			{
				throw new ArgumentNullException("identityName");
			}
			if (displayName == null)
			{
				throw new ArgumentNullException("displayName");
			}
			this.identityName = identityName;
			this.displayName = displayName;
			this.rightsMask = rights;
		}

		// Token: 0x1700A4E1 RID: 42209
		// (get) Token: 0x060202E7 RID: 131815 RVA: 0x00B26E8E File Offset: 0x00B2508E
		public string IdentityName
		{
			get
			{
				return this.identityName;
			}
		}

		// Token: 0x1700A4E2 RID: 42210
		// (get) Token: 0x060202E8 RID: 131816 RVA: 0x00B26E98 File Offset: 0x00B25098
		public string DisplayName
		{
			get
			{
				if (this.displayName == null)
				{
					if (this.IdentityName.Equals(BdcAccessControlList.EncodedAnonymousUsers, StringComparison.Ordinal))
					{
						this.displayName = BdcAccessControlList.LocalizedAnonymousUsers;
					}
					else
					{
						this.displayName = new SPAce<BdcRightsInternal>(this.IdentityName, null, SPIdentifierType.UserKey, new byte[0]).DisplayName;
					}
				}
				return this.displayName;
			}
		}

		// Token: 0x1700A4E3 RID: 42211
		// (get) Token: 0x060202E9 RID: 131817 RVA: 0x00B26EF1 File Offset: 0x00B250F1
		public BdcRights Rights
		{
			get
			{
				return this.rightsMask;
			}
		}

		// Token: 0x0401A4CD RID: 107725
		[DataMember]
		private string identityName;

		// Token: 0x0401A4CE RID: 107726
		[DataMember]
		private string displayName;

		// Token: 0x0401A4CF RID: 107727
		[DataMember]
		private BdcRights rightsMask;
	}
}
