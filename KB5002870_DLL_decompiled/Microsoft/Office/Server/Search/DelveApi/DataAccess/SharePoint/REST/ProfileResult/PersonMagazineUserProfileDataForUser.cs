using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal sealed class PersonMagazineUserProfileDataForUser : ProfileDirectsData<PersonMagazineUserProfile>
{
	[DataMember]
	public UserProfileCollection<PersonMagazineUserProfile> ManagerChain { get; set; }

	[DataMember]
	public PersonMagazineUserProfile Primary { get; set; }
}
