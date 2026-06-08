using System;
using System.Runtime.Remoting.Contexts;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B47 RID: 6983
	internal class SPGuestUserContextProperty : IContextProperty
	{
		// Token: 0x06011625 RID: 71205 RVA: 0x006C4FB6 File Offset: 0x006C31B6
		public SPGuestUserContextProperty()
		{
		}

		// Token: 0x06011626 RID: 71206 RVA: 0x006C4FBE File Offset: 0x006C31BE
		public SPGuestUserContextProperty(SPGuestUserContext guestUserContext)
		{
			if (guestUserContext == null)
			{
				throw new ArgumentNullException("guestUserContext");
			}
			this.GuestUserContext = guestUserContext;
		}

		// Token: 0x170054E9 RID: 21737
		// (get) Token: 0x06011627 RID: 71207 RVA: 0x006C4FDB File Offset: 0x006C31DB
		public string Name
		{
			get
			{
				return "SPGuestUserContextProperty";
			}
		}

		// Token: 0x170054EA RID: 21738
		// (get) Token: 0x06011628 RID: 71208 RVA: 0x006C4FE2 File Offset: 0x006C31E2
		// (set) Token: 0x06011629 RID: 71209 RVA: 0x006C4FEA File Offset: 0x006C31EA
		public SPGuestUserContext GuestUserContext
		{
			get
			{
				return this._guestUserContext;
			}
			private set
			{
				this._guestUserContext = value;
			}
		}

		// Token: 0x0601162A RID: 71210 RVA: 0x006C4FF3 File Offset: 0x006C31F3
		public void Freeze(Context newContext)
		{
		}

		// Token: 0x0601162B RID: 71211 RVA: 0x006C4FF5 File Offset: 0x006C31F5
		public bool IsNewContextOK(Context newCtx)
		{
			return false;
		}

		// Token: 0x0400B75D RID: 46941
		public const string SPGuestUserContextPropertyName = "SPGuestUserContextProperty";

		// Token: 0x0400B75E RID: 46942
		private SPGuestUserContext _guestUserContext;
	}
}
