using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class DelveConfigData
{
	[DataMember]
	public string UserId { get; set; }

	[DataMember]
	public string UserDisplayName { get; set; }

	[DataMember]
	public string UserEmail { get; set; }

	[DataMember]
	public string UserAadObjectId { get; set; }

	[DataMember]
	public string[] MUILanguages { get; set; }

	[DataMember]
	public bool? IsRegionalSettingsFollowWeb { get; set; }

	[DataMember]
	public int? Locale { get; set; }

	[DataMember]
	public int? Calendar { get; set; }

	[DataMember]
	public bool? IsTime24 { get; set; }

	[DataMember]
	public bool IsUserOptedOut { get; set; }

	[DataMember]
	public string PulsePeopleMRU { get; set; }

	[DataMember]
	public string OneDriveUrl { get; set; }

	[DataMember]
	public int? DelveFlags { get; set; }

	[DataMember]
	public string UserProfilePictureUrl { get; set; }
}
