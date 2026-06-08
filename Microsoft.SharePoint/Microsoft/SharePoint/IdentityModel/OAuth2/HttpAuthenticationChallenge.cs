using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D3F RID: 7487
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class HttpAuthenticationChallenge
	{
		// Token: 0x0601288B RID: 75915 RVA: 0x0071B284 File Offset: 0x00719484
		internal HttpAuthenticationChallenge(string scheme)
		{
			if (string.IsNullOrWhiteSpace(scheme))
			{
				throw new ArgumentNullException("scheme");
			}
			this._scheme = scheme;
		}

		// Token: 0x170059FD RID: 23037
		// (get) Token: 0x0601288C RID: 75916 RVA: 0x0071B2C1 File Offset: 0x007194C1
		public string Scheme
		{
			get
			{
				return this._scheme;
			}
		}

		// Token: 0x170059FE RID: 23038
		// (get) Token: 0x0601288D RID: 75917 RVA: 0x0071B2C9 File Offset: 0x007194C9
		public string Realm
		{
			get
			{
				return this._realm;
			}
		}

		// Token: 0x170059FF RID: 23039
		// (get) Token: 0x0601288E RID: 75918 RVA: 0x0071B2D1 File Offset: 0x007194D1
		internal IEnumerable<string> TrustedIssuers
		{
			get
			{
				return this._trustedIssuers;
			}
		}

		// Token: 0x0601288F RID: 75919 RVA: 0x0071B2DC File Offset: 0x007194DC
		public string GetParameter(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			string text = null;
			this._parameters.TryGetValue(name, out text);
			return text;
		}

		// Token: 0x06012890 RID: 75920 RVA: 0x0071B30C File Offset: 0x0071950C
		internal void AddParameter(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!this._parameters.ContainsKey(name))
			{
				this._parameters.Add(name, value);
				if (string.Compare(name, "realm", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this._realm = value;
				}
				if (string.Compare(name, "trusted_issuers", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this._trustedIssuers = this.ParseTrustedIssuers(value);
				}
			}
		}

		// Token: 0x06012891 RID: 75921 RVA: 0x0071B380 File Offset: 0x00719580
		private string[] ParseTrustedIssuers(string value)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return HttpAuthenticationChallenge.EmptyTrustedIssuersList;
			}
			return value.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		}

		// Token: 0x0400C366 RID: 50022
		private static readonly string[] EmptyTrustedIssuersList = new string[0];

		// Token: 0x0400C367 RID: 50023
		private string _scheme;

		// Token: 0x0400C368 RID: 50024
		private string _realm;

		// Token: 0x0400C369 RID: 50025
		private string[] _trustedIssuers = HttpAuthenticationChallenge.EmptyTrustedIssuersList;

		// Token: 0x0400C36A RID: 50026
		private Dictionary<string, string> _parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	}
}
