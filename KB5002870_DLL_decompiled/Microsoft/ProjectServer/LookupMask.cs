using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "2AEB3D46-6E78-4035-B908-9E0A55F5C56D", ValueObject = true)]
public class LookupMask
{
	[ClientCallableProperty]
	public int Length { get; set; }

	[ClientCallableProperty]
	public string Separator { get; set; }

	[ClientCallableProperty]
	public LookupTables.MaskSequence MaskType { get; set; }
}
