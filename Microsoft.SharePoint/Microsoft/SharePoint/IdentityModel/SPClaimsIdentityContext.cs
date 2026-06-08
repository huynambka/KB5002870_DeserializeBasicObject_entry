using System;
using System.Collections.Generic;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B03 RID: 6915
	internal static class SPClaimsIdentityContext
	{
		// Token: 0x1700542D RID: 21549
		// (get) Token: 0x06011347 RID: 70471 RVA: 0x006AE1D0 File Offset: 0x006AC3D0
		private static Stack<IClaimsIdentity> ContextStack
		{
			get
			{
				Stack<IClaimsIdentity> stack = SPThreadContext.Get<Stack<IClaimsIdentity>>();
				if (stack == null)
				{
					throw new InvalidOperationException("SPThreadContext.Get returned a null Stack<IClaimsIdentity>.");
				}
				return stack;
			}
		}

		// Token: 0x1700542E RID: 21550
		// (get) Token: 0x06011348 RID: 70472 RVA: 0x006AE1F4 File Offset: 0x006AC3F4
		internal static IClaimsIdentity ClaimsIdentity
		{
			get
			{
				IClaimsIdentity claimsIdentity = null;
				if (SPClaimsIdentityContext.ContextStack.Count > 0)
				{
					claimsIdentity = SPClaimsIdentityContext.ContextStack.Peek();
				}
				return claimsIdentity;
			}
		}

		// Token: 0x06011349 RID: 70473 RVA: 0x006AE21C File Offset: 0x006AC41C
		internal static void RunWithClaimsIdentityContext(IClaimsIdentity identity, SPClaimsIdentityContext.CodeToRun code)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			if (code == null)
			{
				throw new ArgumentNullException("code");
			}
			try
			{
				SPClaimsIdentityContext.ContextStack.Push(identity);
				code();
			}
			finally
			{
				SPClaimsIdentityContext.ContextStack.Pop();
			}
		}

		// Token: 0x02001B04 RID: 6916
		// (Invoke) Token: 0x0601134B RID: 70475
		internal delegate void CodeToRun();
	}
}
