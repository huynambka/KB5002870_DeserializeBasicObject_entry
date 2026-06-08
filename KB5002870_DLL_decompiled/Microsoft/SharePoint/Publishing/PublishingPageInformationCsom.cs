using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "68F48886-1E99-4d5a-BE5C-F0F0D53F371B", Name = "PublishingPageInformation", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
internal class PublishingPageInformationCsom
{
	private string name;

	private SPListItem pageLayoutListItem;

	private SPFolder folder;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SPListItem PageLayoutListItem
	{
		get
		{
			return pageLayoutListItem;
		}
		set
		{
			pageLayoutListItem = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SPFolder Folder
	{
		get
		{
			return folder;
		}
		set
		{
			folder = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public PublishingPageInformationCsom()
	{
	}
}
