using System;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface IAccessProvider
{
	string Name { get; }

	X509Certificate2 SigningCertificate { get; }

	SPX509Certificate2ReadOnlyCollection AdditionalSigningCertificates { get; }

	Uri MetadataEndPoint { get; }
}
