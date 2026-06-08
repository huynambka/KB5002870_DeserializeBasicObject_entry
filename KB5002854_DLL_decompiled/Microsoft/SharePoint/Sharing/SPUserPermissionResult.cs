namespace Microsoft.SharePoint.Sharing;

internal class SPUserPermissionResult
{
	internal string InputEntity { get; set; }

	internal string ResolvedEntity { get; set; }

	internal bool HasAccess { get; set; }

	internal Role Role { get; set; }

	internal SPUser User { get; set; }

	internal string Provider { get; set; }

	internal EntityPermission Permission => new EntityPermission(this);
}
