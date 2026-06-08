using System;

namespace Microsoft.SharePoint.AppManagement;

internal class ApprovedAppInfo
{
	public Guid Id { get; set; }

	public Guid ProductId { get; set; }

	public string AssetId { get; set; }

	public string Title { get; set; }

	public string Justification { get; set; }

	public string PermissionXml { get; set; }
}
