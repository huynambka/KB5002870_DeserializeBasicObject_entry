using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Administration;

[Guid("A361333A-6F44-40b4-A306-1671B182BD08")]
internal sealed class ContentDeploymentConfigurationCollection : SPPersistedChildCollection<ContentDeploymentConfiguration>
{
	internal ContentDeploymentConfigurationCollection()
		: base((SPPersistedObject)(object)Store.GetAdminWssService())
	{
	}
}
