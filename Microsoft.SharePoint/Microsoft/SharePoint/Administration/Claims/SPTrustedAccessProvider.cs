using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B89 RID: 7049
	[Guid("7A9CF1AB-928C-4441-82CF-53E53471FB30")]
	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPTrustedAccessProvider : SPTrustedProviderBase
	{
		// Token: 0x060118C7 RID: 71879 RVA: 0x006CF51B File Offset: 0x006CD71B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPTrustedAccessProvider()
		{
		}

		// Token: 0x060118C8 RID: 71880 RVA: 0x006CF523 File Offset: 0x006CD723
		public SPTrustedAccessProvider(SPPersistedObject parent, string name, string description)
			: base(parent, name, description)
		{
		}

		// Token: 0x060118C9 RID: 71881 RVA: 0x006CF52E File Offset: 0x006CD72E
		public SPTrustedAccessProvider(SPPersistedObject parent, string name, string description, X509Certificate2 certificate)
			: base(parent, name, description, certificate)
		{
		}

		// Token: 0x060118CA RID: 71882 RVA: 0x006CF53B File Offset: 0x006CD73B
		public SPTrustedAccessProvider(SPPersistedObject parent, string name, string description, Uri metadataEndPoint)
			: base(parent, name, description, metadataEndPoint)
		{
		}

		// Token: 0x170055E2 RID: 21986
		// (get) Token: 0x060118CB RID: 71883 RVA: 0x006CF548 File Offset: 0x006CD748
		// (set) Token: 0x060118CC RID: 71884 RVA: 0x006CF550 File Offset: 0x006CD750
		public override string RegisteredIssuerName
		{
			get
			{
				return base.RegisteredIssuerName;
			}
			internal set
			{
				if (!string.Equals(this.RegisteredIssuerName, value, StringComparison.Ordinal))
				{
					SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
					if (null != localOrThrow.TrustedAccessProviders.GetProviderBySigningCertificate(base.SigningCertificate, value))
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "TrustedProviderCertificate", new object[0]));
					}
				}
				base.RegisteredIssuerName = value;
			}
		}
	}
}
