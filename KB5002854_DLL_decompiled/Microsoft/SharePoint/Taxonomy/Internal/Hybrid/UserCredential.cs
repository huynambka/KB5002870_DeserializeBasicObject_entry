using System.Security;

namespace Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

internal class UserCredential
{
	internal string DomainName { get; set; }

	internal string UserName { get; set; }

	internal SecureString Password { get; set; }

	internal bool Verified { get; set; }
}
