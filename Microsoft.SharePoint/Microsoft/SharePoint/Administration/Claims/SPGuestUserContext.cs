using System;
using System.Security.Principal;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B45 RID: 6981
	internal class SPGuestUserContext : IIdentity
	{
		// Token: 0x0601161B RID: 71195 RVA: 0x006C4F38 File Offset: 0x006C3138
		public SPGuestUserContext(string userEncodedIdentityClaim, string serializedUserToken)
		{
			this.TrySetUserContext(userEncodedIdentityClaim, serializedUserToken);
		}

		// Token: 0x0601161C RID: 71196 RVA: 0x006C4F53 File Offset: 0x006C3153
		private void TrySetUserContext(string userEncodedIdentityClaim, string serializedUserToken)
		{
			this.UserToken = new SPUserToken(Convert.FromBase64String(serializedUserToken));
			this.Name = userEncodedIdentityClaim;
			this.IsAuthenticated = true;
		}

		// Token: 0x170054E5 RID: 21733
		// (get) Token: 0x0601161D RID: 71197 RVA: 0x006C4F74 File Offset: 0x006C3174
		public string AuthenticationType
		{
			get
			{
				return "OAuth";
			}
		}

		// Token: 0x170054E6 RID: 21734
		// (get) Token: 0x0601161E RID: 71198 RVA: 0x006C4F7B File Offset: 0x006C317B
		// (set) Token: 0x0601161F RID: 71199 RVA: 0x006C4F83 File Offset: 0x006C3183
		public bool IsAuthenticated
		{
			get
			{
				return this._isAuthenticated;
			}
			private set
			{
				this._isAuthenticated = value;
			}
		}

		// Token: 0x170054E7 RID: 21735
		// (get) Token: 0x06011620 RID: 71200 RVA: 0x006C4F8C File Offset: 0x006C318C
		// (set) Token: 0x06011621 RID: 71201 RVA: 0x006C4F94 File Offset: 0x006C3194
		public string Name
		{
			get
			{
				return this._name;
			}
			private set
			{
				this._name = value;
			}
		}

		// Token: 0x170054E8 RID: 21736
		// (get) Token: 0x06011622 RID: 71202 RVA: 0x006C4F9D File Offset: 0x006C319D
		// (set) Token: 0x06011623 RID: 71203 RVA: 0x006C4FA5 File Offset: 0x006C31A5
		public SPUserToken UserToken
		{
			get
			{
				return this._userToken;
			}
			private set
			{
				this._userToken = value;
			}
		}

		// Token: 0x0400B759 RID: 46937
		private bool _isAuthenticated;

		// Token: 0x0400B75A RID: 46938
		private string _name = string.Empty;

		// Token: 0x0400B75B RID: 46939
		private SPUserToken _userToken;
	}
}
