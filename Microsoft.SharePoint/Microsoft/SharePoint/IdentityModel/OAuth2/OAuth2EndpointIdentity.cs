using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D45 RID: 7493
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class OAuth2EndpointIdentity
	{
		// Token: 0x060128BC RID: 75964 RVA: 0x0071C46E File Offset: 0x0071A66E
		private OAuth2EndpointIdentity(string value)
		{
			this._value = value;
		}

		// Token: 0x060128BD RID: 75965 RVA: 0x0071C480 File Offset: 0x0071A680
		public static OAuth2EndpointIdentity Create(string realm, string clientId, Uri address)
		{
			OAuth2EndpointIdentity.ValidateNameArgument("realm", realm);
			OAuth2EndpointIdentity.ValidateNameArgument("clientId", clientId);
			string text = null;
			if (null != address)
			{
				text = address.Authority;
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new ArgumentException("Address does not specify a valid URI authority.", "address");
				}
			}
			OAuth2EndpointIdentity.ValidateNameArgument("address", text);
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrWhiteSpace(clientId))
			{
				stringBuilder.Append(clientId);
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				stringBuilder.Append('/');
				stringBuilder.Append(text);
			}
			if (!string.IsNullOrWhiteSpace(realm))
			{
				stringBuilder.Append('@');
				stringBuilder.Append(realm);
			}
			return new OAuth2EndpointIdentity(stringBuilder.ToString());
		}

		// Token: 0x060128BE RID: 75966 RVA: 0x0071C52B File Offset: 0x0071A72B
		private static void ValidateNameArgument(string argument, string value)
		{
			if (value == null)
			{
				return;
			}
			if (0 <= value.IndexOfAny(OAuth2EndpointIdentity.ReservedPrincipalNameChars))
			{
				throw new ArgumentException("Argument contains invalid characters.", argument);
			}
		}

		// Token: 0x060128BF RID: 75967 RVA: 0x0071C54B File Offset: 0x0071A74B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x060128C0 RID: 75968 RVA: 0x0071C553 File Offset: 0x0071A753
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this._value.GetHashCode();
		}

		// Token: 0x060128C1 RID: 75969 RVA: 0x0071C560 File Offset: 0x0071A760
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			OAuth2EndpointIdentity oauth2EndpointIdentity = obj as OAuth2EndpointIdentity;
			return oauth2EndpointIdentity != null && this._value == oauth2EndpointIdentity._value;
		}

		// Token: 0x060128C2 RID: 75970 RVA: 0x0071C595 File Offset: 0x0071A795
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Equals(OAuth2EndpointIdentity other)
		{
			return other != null && this._value == other._value;
		}

		// Token: 0x060128C3 RID: 75971 RVA: 0x0071C5B3 File Offset: 0x0071A7B3
		public static bool operator ==(OAuth2EndpointIdentity a, OAuth2EndpointIdentity b)
		{
			return object.ReferenceEquals(a, b) || (a != null && b != null && a._value == b._value);
		}

		// Token: 0x060128C4 RID: 75972 RVA: 0x0071C5D9 File Offset: 0x0071A7D9
		public static bool operator !=(OAuth2EndpointIdentity a, OAuth2EndpointIdentity b)
		{
			return !(a == b);
		}

		// Token: 0x0400C373 RID: 50035
		private static readonly char[] ReservedPrincipalNameChars = new char[] { '@', '/' };

		// Token: 0x0400C374 RID: 50036
		private string _value;
	}
}
