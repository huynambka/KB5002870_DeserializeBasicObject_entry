using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("7A9CF1AB-928C-4441-82CF-53E53471FB30")]
[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPTrustedAccessProvider : SPTrustedProviderBase
{
	public override string RegisteredIssuerName
	{
		get
		{
			return base.RegisteredIssuerName;
		}
		internal set
		{
			if (!string.Equals(RegisteredIssuerName, value, StringComparison.Ordinal))
			{
				SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
				if (null != localOrThrow.TrustedAccessProviders.GetProviderBySigningCertificate(base.SigningCertificate, value))
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "TrustedProviderCertificate"));
				}
			}
			base.RegisteredIssuerName = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPTrustedAccessProvider()
	{
	}

	public SPTrustedAccessProvider(SPPersistedObject parent, string name, string description)
		: base(parent, name, description)
	{
	}

	public SPTrustedAccessProvider(SPPersistedObject parent, string name, string description, X509Certificate2 certificate)
		: base(parent, name, description, certificate)
	{
	}

	public SPTrustedAccessProvider(SPPersistedObject parent, string name, string description, Uri metadataEndPoint)
		: base(parent, name, description, metadataEndPoint)
	{
	}
}
