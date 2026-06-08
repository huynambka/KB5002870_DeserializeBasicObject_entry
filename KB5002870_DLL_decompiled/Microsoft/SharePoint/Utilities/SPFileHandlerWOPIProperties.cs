using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(ServerTypeId = "D5F6D0C5-4056-4951-B565-F3E558D37289", Name = "FileHandlerWopiProperties", IsBeta = true)]
public class SPFileHandlerWOPIProperties
{
	[ClientCallableProperty(SetProperty = false)]
	public string ResourceId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string FileId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string FileGetUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string FilePutUrl { get; set; }
}
