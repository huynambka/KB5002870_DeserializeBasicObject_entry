using Microsoft.SharePoint.Client;

namespace Microsoft.Office.DocumentManagement.VideoSets;

[ClientCallableType(ServerTypeId = "294CF1EB-CEF4-49E0-B114-648ABB3916AF", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public class EmbedCodeConfiguration
{
	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public uint StartTime { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public uint PixelWidth { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public uint PixelHeight { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string PreviewImagePath { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool AutoPlay { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool Loop { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool DisplayTitle { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool LinkToVideoHomePage { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool LinkToOwnerProfilePage { get; set; }
}
