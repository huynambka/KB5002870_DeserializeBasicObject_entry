using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.ClientSideComponent;

[ClientCallableType(ServerTypeId = "499CB725-3086-42F9-86D1-71594212A6CA", Name = "StorageEntity", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
public class StorageEntity
{
	private static readonly Guid StoreCommentsAndDescriptionsCorrectly = new Guid("62E0F472-46CF-47AD-9F3A-CDCB511EE4C3");

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public string Value { get; set; }

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public string Comment { get; set; }

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public string Description { get; set; }

	public StorageEntity(string value, string description, string comment)
	{
		if (SPKillSwitch.IsActivated(StoreCommentsAndDescriptionsCorrectly, "10/05/2017", "Description and comments are flipped when creating a new entity"))
		{
			Comment = description;
			Description = comment;
		}
		else
		{
			Comment = comment;
			Description = description;
		}
		Value = value;
	}
}
