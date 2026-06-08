using System;
using System.IdentityModel.Tokens;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001AF9 RID: 6905
	internal interface IIdentityContext
	{
		// Token: 0x17005411 RID: 21521
		// (get) Token: 0x060112ED RID: 70381
		SecurityToken SecurityToken { get; }

		// Token: 0x17005412 RID: 21522
		// (get) Token: 0x060112EE RID: 70382
		ClaimsIdentityCollection Identity { get; }

		// Token: 0x17005413 RID: 21523
		// (get) Token: 0x060112EF RID: 70383
		SPIncomingOAuthIdentityType IdentityType { get; }

		// Token: 0x17005414 RID: 21524
		// (get) Token: 0x060112F0 RID: 70384
		bool IsTrustedForDelegation { get; }

		// Token: 0x17005415 RID: 21525
		// (get) Token: 0x060112F1 RID: 70385
		SPIncomingTokenType TokenType { get; }

		// Token: 0x17005416 RID: 21526
		// (get) Token: 0x060112F2 RID: 70386
		bool? DoesTokenMandatePersistentSession { get; }

		// Token: 0x17005417 RID: 21527
		// (get) Token: 0x060112F3 RID: 70387
		SPAuthenticationSessionAttributes SessionAttributes { get; }
	}
}
