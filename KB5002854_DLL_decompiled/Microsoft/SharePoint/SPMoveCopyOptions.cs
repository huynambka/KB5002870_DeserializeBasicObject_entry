using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{b3ff81b8-6cec-4ad3-ae27-9d5cff515d8e}", ValueObject = true, Name = "MoveCopyOptions")]
[SubsetCallableType]
public class SPMoveCopyOptions
{
	[ClientCallable]
	public bool KeepBoth { get; set; }
}
