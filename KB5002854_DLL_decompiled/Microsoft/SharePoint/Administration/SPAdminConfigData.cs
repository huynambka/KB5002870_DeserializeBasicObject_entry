using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("964d53ed-526d-4356-b215-af63d967fdd6")]
internal sealed class SPAdminConfigData : SPPersistedObject
{
	[Persisted]
	public bool IsUpgrade;

	[Persisted]
	public Guid JobId;

	[Persisted]
	public string Results;

	[Persisted]
	public string ScenarioState;

	[Persisted]
	public string SiteName;

	[Persisted]
	public string SiteURL;

	public SPAdminConfigData()
	{
	}

	public SPAdminConfigData(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}
}
