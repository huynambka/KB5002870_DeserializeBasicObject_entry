using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
internal sealed class ModernGroup : IVersionable<ModernGroup>
{
	[DataMember]
	public string ObjectId { get; private set; }

	[DataMember]
	public string DisplayName { get; set; }

	[DataMember]
	public string Description { get; set; }

	[DataMember]
	public string GroupType { get; set; }

	[DataMember]
	public bool? IsPublic { get; set; }

	[DataMember]
	public string Mail { get; set; }

	[DataMember]
	public string MailNickname { get; set; }

	[DataMember]
	public IList<User> Members { get; set; }

	[DataMember]
	public string CalendarUrl { get; set; }

	[DataMember]
	public string EditGroupUrl { get; set; }

	[DataMember]
	public string InboxUrl { get; set; }

	[DataMember]
	public string PeopleUrl { get; set; }

	[DataMember]
	public string PhotoUrl { get; set; }

	[DataMember]
	public string DocumentsUrl { get; set; }

	[DataMember]
	public string SiteUrl { get; set; }

	public ModernGroup(AadGraphGroup aadGroup)
	{
		ObjectId = aadGroup.ObjectId;
		DisplayName = aadGroup.DisplayName;
		Description = aadGroup.Description;
		GroupType = aadGroup.GroupType;
		IsPublic = aadGroup.IsPublic;
		Mail = aadGroup.Mail;
		MailNickname = aadGroup.MailNickname;
		Members = aadGroup.Members.Select((AadGraphUser aadUser) => new User(aadUser)).ToList();
		CalendarUrl = aadGroup.ExchangeResources.GetStringFindByPrefixAndReturnRemainder("CalendarUrl=");
		EditGroupUrl = aadGroup.ExchangeResources.GetStringFindByPrefixAndReturnRemainder("EditGroupUrl=");
		InboxUrl = aadGroup.ExchangeResources.GetStringFindByPrefixAndReturnRemainder("InboxUrl=");
		PeopleUrl = aadGroup.ExchangeResources.GetStringFindByPrefixAndReturnRemainder("PeopleUrl=");
		PhotoUrl = aadGroup.ExchangeResources.GetStringFindByPrefixAndReturnRemainder("PhotoUrl=");
		DocumentsUrl = aadGroup.SharePointResources.GetStringFindByPrefixAndReturnRemainder("DocumentsUrl=");
		SiteUrl = aadGroup.SharePointResources.GetStringFindByPrefixAndReturnRemainder("SiteUrl=");
	}

	public ModernGroup ToVersion(int version)
	{
		return this;
	}
}
