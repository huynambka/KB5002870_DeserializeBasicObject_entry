using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.Administration.UserLicensing
{
	// Token: 0x02000928 RID: 2344
	[Guid("C8980A5C-4D40-4b1e-B6D0-C0742CB3E1DB")]
	internal sealed class SPLicenseClaimInfo : SPAutoSerializingObject, IComparable
	{
		// Token: 0x17001B7B RID: 7035
		// (get) Token: 0x0600617C RID: 24956 RVA: 0x002DFEF1 File Offset: 0x002DE0F1
		internal Guid ID
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17001B7C RID: 7036
		// (get) Token: 0x0600617D RID: 24957 RVA: 0x002DFEF9 File Offset: 0x002DE0F9
		internal string ClaimType
		{
			get
			{
				return this.m_claimType;
			}
		}

		// Token: 0x17001B7D RID: 7037
		// (get) Token: 0x0600617E RID: 24958 RVA: 0x002DFF01 File Offset: 0x002DE101
		internal string ValueType
		{
			get
			{
				return this.m_valueType;
			}
		}

		// Token: 0x17001B7E RID: 7038
		// (get) Token: 0x0600617F RID: 24959 RVA: 0x002DFF09 File Offset: 0x002DE109
		internal string Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x17001B7F RID: 7039
		// (get) Token: 0x06006180 RID: 24960 RVA: 0x002DFF11 File Offset: 0x002DE111
		internal string OriginalIssuer
		{
			get
			{
				return this.m_originalIssuer;
			}
		}

		// Token: 0x17001B80 RID: 7040
		// (get) Token: 0x06006181 RID: 24961 RVA: 0x002DFF19 File Offset: 0x002DE119
		internal string FriendlyName
		{
			get
			{
				return this.m_friendlyName;
			}
		}

		// Token: 0x06006182 RID: 24962 RVA: 0x002DFF21 File Offset: 0x002DE121
		public SPLicenseClaimInfo()
		{
		}

		// Token: 0x06006183 RID: 24963 RVA: 0x002DFF2C File Offset: 0x002DE12C
		internal SPLicenseClaimInfo(SPClaim claim, string friendlyName)
		{
			this.m_id = Guid.NewGuid();
			this.m_friendlyName = friendlyName;
			this.m_value = claim.Value;
			this.m_originalIssuer = claim.OriginalIssuer;
			this.m_valueType = claim.ValueType;
			this.m_claimType = claim.ClaimType;
		}

		// Token: 0x06006184 RID: 24964 RVA: 0x002DFF81 File Offset: 0x002DE181
		internal SPLicenseClaimInfo(string value, string valueType, string claimType, string originalIssuer, string friendlyName)
		{
			this.m_id = Guid.NewGuid();
			this.m_friendlyName = friendlyName;
			this.m_value = value;
			this.m_originalIssuer = originalIssuer;
			this.m_valueType = valueType;
			this.m_claimType = claimType;
		}

		// Token: 0x06006185 RID: 24965 RVA: 0x002DFFBC File Offset: 0x002DE1BC
		public int CompareTo(object obj)
		{
			SPLicenseClaimInfo splicenseClaimInfo = obj as SPLicenseClaimInfo;
			if (this.Equals(obj))
			{
				return 0;
			}
			return this.m_id.CompareTo(splicenseClaimInfo.m_id);
		}

		// Token: 0x06006186 RID: 24966 RVA: 0x002DFFEC File Offset: 0x002DE1EC
		public override bool Equals(object obj)
		{
			bool flag = false;
			SPLicenseClaimInfo splicenseClaimInfo = obj as SPLicenseClaimInfo;
			if (splicenseClaimInfo != null)
			{
				flag = SPClaimTypes.Equals(this.ClaimType, splicenseClaimInfo.ClaimType) && SPClaimValueTypes.Equals(this.ValueType, splicenseClaimInfo.ValueType) && string.Equals(this.Value, splicenseClaimInfo.Value, StringComparison.Ordinal) && SPOriginalIssuers.Equals(this.OriginalIssuer, splicenseClaimInfo.OriginalIssuer);
			}
			return flag;
		}

		// Token: 0x06006187 RID: 24967 RVA: 0x002E0058 File Offset: 0x002DE258
		public override int GetHashCode()
		{
			string text = this.ClaimType + this.Value + this.ValueType + this.OriginalIssuer;
			if (string.IsNullOrEmpty(text))
			{
				return 0;
			}
			return text.GetHashCode();
		}

		// Token: 0x04003A39 RID: 14905
		[Persisted]
		private Guid m_id;

		// Token: 0x04003A3A RID: 14906
		[Persisted]
		private string m_claimType;

		// Token: 0x04003A3B RID: 14907
		[Persisted]
		private string m_valueType;

		// Token: 0x04003A3C RID: 14908
		[Persisted]
		private string m_value;

		// Token: 0x04003A3D RID: 14909
		[Persisted]
		private string m_originalIssuer;

		// Token: 0x04003A3E RID: 14910
		[Persisted]
		private string m_friendlyName;
	}
}
