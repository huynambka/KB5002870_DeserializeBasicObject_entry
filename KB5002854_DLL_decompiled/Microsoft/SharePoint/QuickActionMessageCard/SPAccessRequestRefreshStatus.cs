using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.QuickActionMessageCard;

[ClientCallableType(ServerTypeId = "{19014F53-8B85-45AE-B7C9-8ECA4CDDD274}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ValueObject = true)]
internal class SPAccessRequestRefreshStatus
{
	[ClientCallableProperty(Name = "uniqueId")]
	[JsonProperty(PropertyName = "uniqueId")]
	public string UniqueId { get; set; }

	[ClientCallableProperty(Name = "status")]
	[JsonProperty(PropertyName = "status")]
	public int Status { get; set; }

	[ClientCallableProperty(Name = "signature")]
	[JsonProperty(PropertyName = "signature")]
	public string Signature { get; set; }

	[ClientCallableProperty(Name = "hasprofilepicture")]
	[JsonProperty(PropertyName = "hasprofilepicture")]
	public bool HasProfilePicture { get; set; }

	internal void SetRefreshStatus(string uniqueId, int status, string signature, bool hasProfilePicture)
	{
		UniqueId = uniqueId;
		Status = status;
		Signature = signature;
		HasProfilePicture = hasProfilePicture;
	}
}
