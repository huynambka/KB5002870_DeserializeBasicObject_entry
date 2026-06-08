using System;

namespace Microsoft.Office.Project.Server;

[Serializable]
public class DatabaseQuotaAndUsage
{
	public int Quota { get; set; }

	public int Usage { get; set; }
}
