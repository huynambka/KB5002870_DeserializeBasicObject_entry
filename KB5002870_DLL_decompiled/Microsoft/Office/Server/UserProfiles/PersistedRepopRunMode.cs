using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("A7F29C44-7C66-43EA-A26F-7D1B21C6858D")]
internal class PersistedRepopRunMode : SPPersistedObject
{
	internal bool ShouldRun;

	public PersistedRepopRunMode()
	{
	}

	internal PersistedRepopRunMode(string name, SPPersistedObject parent)
	{
	}

	internal PersistedRepopRunMode(string name, SPPersistedObject parent, Guid id)
	{
	}
}
