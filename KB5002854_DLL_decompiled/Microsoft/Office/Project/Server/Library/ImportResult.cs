using System;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public struct ImportResult
{
	public Guid JobUid;

	public PSErrorID[] ErrorList;
}
