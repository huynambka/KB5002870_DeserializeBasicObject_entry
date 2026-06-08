using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B95 RID: 7061
	internal class SPTrustedClaimInformation : SPAutoSerializingObject
	{
		// Token: 0x0601192E RID: 71982 RVA: 0x006D1380 File Offset: 0x006CF580
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPTrustedClaimInformation()
		{
		}

		// Token: 0x0601192F RID: 71983 RVA: 0x006D1388 File Offset: 0x006CF588
		public SPTrustedClaimInformation(string[] claimTypes, string identityClaimType)
			: this(claimTypes, new SPTrustedClaimTypeInformation(identityClaimType, identityClaimType))
		{
		}

		// Token: 0x06011930 RID: 71984 RVA: 0x006D1398 File Offset: 0x006CF598
		public SPTrustedClaimInformation(string[] claimTypes, SPTrustedClaimTypeInformation identityClaimType)
		{
			if (claimTypes == null)
			{
				throw new ArgumentNullException("claimTypes");
			}
			if (claimTypes.Length == 0)
			{
				throw new ArgumentException(null, "claimTypes");
			}
			if (identityClaimType == null)
			{
				throw new ArgumentNullException("identityClaimType");
			}
			if (identityClaimType.AcceptOnlyKnownClaimValues)
			{
				throw new ArgumentException(null, "identityClaimType");
			}
			this.m_ClaimTypes = new List<string>(claimTypes);
			if (!this.m_ClaimTypes.Contains(identityClaimType.InputClaimType))
			{
				throw new ArgumentException(null, "identityClaimType");
			}
			this.m_IdentityClaimType = identityClaimType.InputClaimType;
			this.m_ClaimTypeInformation = new Dictionary<string, SPTrustedClaimTypeInformation>();
			this.m_ClaimTypeInformation.Add(identityClaimType.InputClaimType, identityClaimType);
			identityClaimType.SetIdentityClaimStatus(true);
		}

		// Token: 0x06011931 RID: 71985 RVA: 0x006D1447 File Offset: 0x006CF647
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			if (this.m_ClaimTypeInformation.ContainsKey(this.m_IdentityClaimType))
			{
				this.m_ClaimTypeInformation[this.m_IdentityClaimType].SetIdentityClaimStatus(true);
			}
		}

		// Token: 0x17005600 RID: 22016
		// (get) Token: 0x06011932 RID: 71986 RVA: 0x006D1479 File Offset: 0x006CF679
		internal IEnumerable<string> ClaimTypes
		{
			get
			{
				return this.m_ClaimTypes;
			}
		}

		// Token: 0x17005601 RID: 22017
		// (get) Token: 0x06011933 RID: 71987 RVA: 0x006D1481 File Offset: 0x006CF681
		internal bool HasClaimTypeInformation
		{
			get
			{
				return this.m_ClaimTypeInformation.Values.Count > 0;
			}
		}

		// Token: 0x17005602 RID: 22018
		// (get) Token: 0x06011934 RID: 71988 RVA: 0x006D1496 File Offset: 0x006CF696
		internal IEnumerable<SPTrustedClaimTypeInformation> ClaimTypeInformation
		{
			get
			{
				return this.m_ClaimTypeInformation.Values;
			}
		}

		// Token: 0x17005603 RID: 22019
		// (get) Token: 0x06011935 RID: 71989 RVA: 0x006D14A3 File Offset: 0x006CF6A3
		internal SPTrustedClaimTypeInformation IdentityClaimTypeInformation
		{
			get
			{
				return this.m_ClaimTypeInformation[this.m_IdentityClaimType];
			}
		}

		// Token: 0x06011936 RID: 71990 RVA: 0x006D14B8 File Offset: 0x006CF6B8
		internal void AddClaimTypeInformation(SPTrustedClaimTypeInformation claimType)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (!this.m_ClaimTypes.Contains(claimType.InputClaimType))
			{
				throw new ArgumentException(SPResource.GetString("TrustedProviderClaimTypeIsNotIncomindClaimType", new object[] { claimType.InputClaimType }), "claimType");
			}
			if (this.m_ClaimTypeInformation.ContainsKey(claimType.InputClaimType))
			{
				throw new ArgumentException(SPResource.GetString("TrustedProviderAlreadyHasClaimTypeInformation", new object[] { claimType.InputClaimType }), "claimType");
			}
			if (claimType.IsIdentityClaim)
			{
				throw new ArgumentException(null, "claimType");
			}
			this.m_ClaimTypeInformation[claimType.InputClaimType] = claimType;
		}

		// Token: 0x06011937 RID: 71991 RVA: 0x006D156C File Offset: 0x006CF76C
		internal SPTrustedClaimTypeInformation GetClaimTypeInformationFromInputClaimType(string inputClaimType)
		{
			SPTrustedClaimTypeInformation sptrustedClaimTypeInformation = null;
			if (inputClaimType == null)
			{
				throw new ArgumentNullException("inputClaimType");
			}
			if (string.IsNullOrEmpty(inputClaimType))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "inputClaimType");
			}
			if (this.m_ClaimTypeInformation.ContainsKey(inputClaimType))
			{
				sptrustedClaimTypeInformation = this.m_ClaimTypeInformation[inputClaimType];
			}
			return sptrustedClaimTypeInformation;
		}

		// Token: 0x06011938 RID: 71992 RVA: 0x006D15C8 File Offset: 0x006CF7C8
		internal SPTrustedClaimTypeInformation GetClaimTypeInformationFromMappedClaimType(string mappedClaimType)
		{
			SPTrustedClaimTypeInformation sptrustedClaimTypeInformation = null;
			if (mappedClaimType == null)
			{
				throw new ArgumentNullException("mappedClaimType");
			}
			if (string.IsNullOrEmpty(mappedClaimType))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "mappedClaimTypee");
			}
			foreach (SPTrustedClaimTypeInformation sptrustedClaimTypeInformation2 in this.m_ClaimTypeInformation.Values)
			{
				if (string.Equals(sptrustedClaimTypeInformation2.MappedClaimType, mappedClaimType, StringComparison.Ordinal))
				{
					sptrustedClaimTypeInformation = sptrustedClaimTypeInformation2;
					break;
				}
			}
			return sptrustedClaimTypeInformation;
		}

		// Token: 0x06011939 RID: 71993 RVA: 0x006D1660 File Offset: 0x006CF860
		internal void RemoveClaimTypeInformation(string inputClaimType)
		{
			if (inputClaimType == null)
			{
				throw new ArgumentNullException("inputClaimType");
			}
			if (string.IsNullOrEmpty(inputClaimType))
			{
				throw new ArgumentException(null, "inputClaimType");
			}
			if (!this.m_ClaimTypeInformation.ContainsKey(inputClaimType))
			{
				return;
			}
			if (this.m_ClaimTypeInformation[inputClaimType].IsIdentityClaim)
			{
				throw new ArgumentException(null, "inputClaimType");
			}
			this.m_ClaimTypeInformation.Remove(inputClaimType);
		}

		// Token: 0x0601193A RID: 71994 RVA: 0x006D16CC File Offset: 0x006CF8CC
		internal void ClearClaimTypeInfo()
		{
			SPTrustedClaimTypeInformation identityClaimTypeInformation = this.IdentityClaimTypeInformation;
			this.m_ClaimTypeInformation.Clear();
			this.m_ClaimTypeInformation[identityClaimTypeInformation.InputClaimType] = identityClaimTypeInformation;
		}

		// Token: 0x0601193B RID: 71995 RVA: 0x006D1700 File Offset: 0x006CF900
		internal void CopyFrom(SPTrustedLoginProvider settings)
		{
			if (!this.IdentityClaimTypeInformation.Equals(settings.IdentityClaimTypeInformation))
			{
				throw new ArgumentException(SPResource.GetString("IdentityClaimTypeInformationReadOnly", new object[0]), "settings");
			}
			this.ClearClaimTypeInfo();
			foreach (SPTrustedClaimTypeInformation sptrustedClaimTypeInformation in settings.ClaimTypeInformation)
			{
				if (!this.m_ClaimTypeInformation.ContainsKey(sptrustedClaimTypeInformation.InputClaimType))
				{
					this.m_ClaimTypeInformation[sptrustedClaimTypeInformation.InputClaimType] = sptrustedClaimTypeInformation;
				}
			}
		}

		// Token: 0x0400B8DA RID: 47322
		[Persisted]
		private List<string> m_ClaimTypes;

		// Token: 0x0400B8DB RID: 47323
		[Persisted]
		private string m_IdentityClaimType;

		// Token: 0x0400B8DC RID: 47324
		[Persisted]
		private Dictionary<string, SPTrustedClaimTypeInformation> m_ClaimTypeInformation;
	}
}
