using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B99 RID: 7065
	[Guid("845BCE9B-6940-464B-A65C-EC65C508F5A8")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTrustedSecurityTokenServiceCollection : SPTrustedProviderCollection<SPTrustedSecurityTokenService>
	{
		// Token: 0x06011946 RID: 72006 RVA: 0x006D1D45 File Offset: 0x006CFF45
		internal SPTrustedSecurityTokenServiceCollection(SPSecurityTokenServiceManager parent)
			: base(parent)
		{
		}

		// Token: 0x06011947 RID: 72007 RVA: 0x006D1D50 File Offset: 0x006CFF50
		internal SPTrustedSecurityTokenService GetProviderByNameId(string nameId)
		{
			if (nameId == null)
			{
				throw new ArgumentNullException("nameId");
			}
			SPTrustedSecurityTokenService sptrustedSecurityTokenService = null;
			foreach (SPTrustedSecurityTokenService sptrustedSecurityTokenService2 in this)
			{
				if (sptrustedSecurityTokenService2.IsSelfIssuer && SPTrustedNameIdComparer.Matches(sptrustedSecurityTokenService2.NameId, nameId))
				{
					sptrustedSecurityTokenService = sptrustedSecurityTokenService2;
					break;
				}
			}
			return sptrustedSecurityTokenService;
		}

		// Token: 0x06011948 RID: 72008 RVA: 0x006D1DBC File Offset: 0x006CFFBC
		public override SPTrustedSecurityTokenService Add(SPTrustedSecurityTokenService newObj)
		{
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			SPLoginProviderBase loginProviderByName = localOrThrow.GetLoginProviderByName(newObj.Name);
			if (null != loginProviderByName)
			{
				throw new ArgumentException(null, "newObj");
			}
			return base.Add(newObj);
		}
	}
}
