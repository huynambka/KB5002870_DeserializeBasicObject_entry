using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class MasterPageCollection : PageLayoutCollection
{
	protected override string FileExtension => ".master";

	internal MasterPageCollection(SPList list, SPQuery query)
		: base(list, query)
	{
	}
}
