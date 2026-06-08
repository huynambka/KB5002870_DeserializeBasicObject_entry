using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("82ADDB4B-73AC-4e96-8657-0DBA3F7D0400")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class MetadataWebServiceInstance : SPIisWebServiceInstance
{
	public override string TypeName => Resources.GetString("ServiceName");

	public MetadataWebServiceInstance()
	{
	}

	internal MetadataWebServiceInstance(SPServer server, MetadataWebService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	internal MetadataWebServiceInstance(string name, SPServer server, MetadataWebService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole && 2 != (int)serverRole)
		{
			return 1 == (int)serverRole;
		}
		return true;
	}
}
