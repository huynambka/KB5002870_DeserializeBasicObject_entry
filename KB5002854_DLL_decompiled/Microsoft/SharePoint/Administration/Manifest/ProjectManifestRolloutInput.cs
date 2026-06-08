using System;

namespace Microsoft.SharePoint.Administration.Manifest;

public class ProjectManifestRolloutInput
{
	public Guid ManifestId { get; set; }

	public string ManifestName { get; set; }

	public string BuildNumber { get; set; }

	public string Project { get; set; }

	public int FarmId { get; set; }

	public string FarmLabel { get; set; }

	public DateTime RolloutDate { get; set; }
}
