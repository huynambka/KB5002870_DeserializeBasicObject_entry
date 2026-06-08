using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B3E RID: 6974
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPClaim
	{
		// Token: 0x0601158E RID: 71054 RVA: 0x006C0EDA File Offset: 0x006BF0DA
		private SPClaim()
			: this(string.Empty, string.Empty, SPClaimValueTypes.String, "LOCAL AUTHORITY")
		{
		}

		// Token: 0x0601158F RID: 71055 RVA: 0x006C0EF8 File Offset: 0x006BF0F8
		public SPClaim(string type, string value, string valueType, string originalIssuer)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (valueType == null)
			{
				throw new ArgumentNullException("valueType");
			}
			if (string.IsNullOrEmpty(valueType))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "valueType");
			}
			if (originalIssuer == null)
			{
				throw new ArgumentNullException("originalIssuer");
			}
			if (string.IsNullOrEmpty(originalIssuer))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "originalIssuer");
			}
			if (!SPOriginalIssuers.IsValidIssuer(originalIssuer))
			{
				throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument", new object[0]), "originalIssuer");
			}
			this.m_Type = type;
			this.m_Value = value;
			this.m_ValueType = valueType;
			this.m_OriginalIssuer = originalIssuer;
		}

		// Token: 0x06011590 RID: 71056 RVA: 0x006C0FCC File Offset: 0x006BF1CC
		public static bool IsClaimXmlSafeCharacter(char character)
		{
			bool flag = false;
			if ('\t' == character)
			{
				flag = true;
			}
			else if (' ' <= character && character <= '\ud7ff')
			{
				flag = true;
			}
			else if ('\ue000' <= character && character <= '\ufffd')
			{
				flag = true;
			}
			else if (65536 <= (int)character && (int)character <= 1114111)
			{
				flag = true;
			}
			if (flag)
			{
				flag = !char.IsControl(character);
			}
			return flag;
		}

		// Token: 0x170054A9 RID: 21673
		// (get) Token: 0x06011591 RID: 71057 RVA: 0x006C102B File Offset: 0x006BF22B
		public string ClaimType
		{
			get
			{
				return this.m_Type;
			}
		}

		// Token: 0x170054AA RID: 21674
		// (get) Token: 0x06011592 RID: 71058 RVA: 0x006C1033 File Offset: 0x006BF233
		public string Value
		{
			get
			{
				return this.m_Value;
			}
		}

		// Token: 0x170054AB RID: 21675
		// (get) Token: 0x06011593 RID: 71059 RVA: 0x006C103B File Offset: 0x006BF23B
		public string ValueType
		{
			get
			{
				return this.m_ValueType;
			}
		}

		// Token: 0x170054AC RID: 21676
		// (get) Token: 0x06011594 RID: 71060 RVA: 0x006C1043 File Offset: 0x006BF243
		public string OriginalIssuer
		{
			get
			{
				return this.m_OriginalIssuer;
			}
		}

		// Token: 0x06011595 RID: 71061 RVA: 0x006C104C File Offset: 0x006BF24C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			bool flag = false;
			SPClaim spclaim = obj as SPClaim;
			if (spclaim != null)
			{
				flag = SPClaimTypes.Equals(this.m_Type, spclaim.ClaimType) && SPClaimValueTypes.Equals(this.m_ValueType, spclaim.ValueType) && SPClaim.EqualClaimValues(this.m_Value, spclaim.Value) && SPOriginalIssuers.Equals(this.m_OriginalIssuer, spclaim.OriginalIssuer);
			}
			return flag;
		}

		// Token: 0x06011596 RID: 71062 RVA: 0x006C10B4 File Offset: 0x006BF2B4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			if (!SPKillSwitch.IsActivated(SPClaim.HashCodeCaseSensitivityKillSwitch, "03/16/2018", "HashCodeCaseSensitivity"))
			{
				return this.m_Type.GetHashCode() + this.m_Value.ToLowerInvariant().GetHashCode() + this.m_ValueType.GetHashCode() + this.m_OriginalIssuer.ToLowerInvariant().GetHashCode();
			}
			return this.m_Type.GetHashCode() + this.m_Value.GetHashCode() + this.m_ValueType.GetHashCode() + this.m_OriginalIssuer.GetHashCode();
		}

		// Token: 0x06011597 RID: 71063 RVA: 0x006C1140 File Offset: 0x006BF340
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[] { this.m_Type, this.m_Value });
		}

		// Token: 0x06011598 RID: 71064 RVA: 0x006C1178 File Offset: 0x006BF378
		public string ToString(bool full)
		{
			string text;
			if (full)
			{
				text = string.Format(CultureInfo.InvariantCulture, "Type: '{0}' Value: '{1}' ValueType: '{2}' OriginalIssuer: '{3}'", new object[]
				{
					this.m_Type ?? string.Empty,
					this.m_Value ?? string.Empty,
					this.m_ValueType ?? string.Empty,
					this.m_OriginalIssuer ?? string.Empty
				});
			}
			else
			{
				text = this.ToString();
			}
			return text;
		}

		// Token: 0x06011599 RID: 71065 RVA: 0x006C11F4 File Offset: 0x006BF3F4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string ToEncodedString()
		{
			string text = null;
			if (SPClaimEncodingManager.IsClaimEncodable(this))
			{
				text = SPClaimEncodingManager.EncodeClaim(this);
			}
			return text;
		}

		// Token: 0x0601159A RID: 71066 RVA: 0x006C1214 File Offset: 0x006BF414
		public static bool EqualClaimValues(string claimValueOne, string claimValueTwo)
		{
			if (claimValueOne == null)
			{
				throw new ArgumentNullException("claimValueOne");
			}
			if (claimValueTwo == null)
			{
				throw new ArgumentNullException("claimValueTwo");
			}
			return string.Equals(claimValueOne, claimValueTwo, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x0400B745 RID: 46917
		private static readonly Guid HashCodeCaseSensitivityKillSwitch = new Guid("601c710a-a0c6-411b-806d-a2cbbc198c64");

		// Token: 0x0400B746 RID: 46918
		private string m_Type;

		// Token: 0x0400B747 RID: 46919
		private string m_Value;

		// Token: 0x0400B748 RID: 46920
		private string m_ValueType;

		// Token: 0x0400B749 RID: 46921
		private string m_OriginalIssuer;
	}
}
