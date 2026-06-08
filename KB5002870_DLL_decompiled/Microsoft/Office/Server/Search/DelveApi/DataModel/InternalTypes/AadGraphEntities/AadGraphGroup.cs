using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;

[DataContract]
internal sealed class AadGraphGroup
{
	[DataMember(Name = "objectId")]
	public string ObjectId { get; private set; }

	[DataMember(Name = "displayName")]
	public string DisplayName { get; set; }

	[DataMember(Name = "description")]
	public string Description { get; set; }

	[DataMember(Name = "groupType")]
	public string GroupType { get; set; }

	[DataMember(Name = "isPublic")]
	public bool? IsPublic { get; set; }

	[DataMember(Name = "mail")]
	public string Mail { get; set; }

	[DataMember(Name = "mailNickname")]
	public string MailNickname { get; set; }

	[DataMember(Name = "members")]
	public IList<AadGraphUser> Members { get; set; }

	[DataMember(Name = "exchangeResources")]
	public IList<string> ExchangeResources { get; set; }

	[DataMember(Name = "sharepointResources")]
	public IList<string> SharePointResources { get; set; }

	[OnDeserialized]
	internal void OnDeserialized(StreamingContext context)
	{
		if (Members == null)
		{
			Members = new List<AadGraphUser>();
		}
	}
}
