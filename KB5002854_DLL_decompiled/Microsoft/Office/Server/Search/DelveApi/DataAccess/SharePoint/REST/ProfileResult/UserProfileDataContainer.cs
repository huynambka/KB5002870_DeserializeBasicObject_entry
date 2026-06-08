using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.DataModel;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal sealed class UserProfileDataContainer
{
	[DataMember(Name = "GetPersonMagazineUserProfileDataForUser")]
	public PersonMagazineUserProfileDataForUser PersonMagazineUserProfileDataForUser { get; set; }

	[DataMember(Name = "GetPersonMagazineUserProfileDirectsDataForUser")]
	public ProfileDirectsData<PersonMagazineUserProfile> PersonMagazineUserProfileDirectsDataForUser { get; set; }

	[DataMember(Name = "GetPrimaryCore")]
	public ProfileCoreProperties PrimaryCore { get; set; }

	[DataMember(Name = "GetPrimary")]
	public ProfileFullProperties Primary { get; set; }

	[DataMember(Name = "GetProfileDataForUser")]
	public ProfileData ProfileDataForUser { get; set; }

	[DataMember(Name = "GetManagers")]
	public UserProfileCollection<ProfileCoreProperties> Managers { get; set; }

	[DataMember(Name = "GetDirects")]
	public UserProfileCollection<ProfileCoreProperties> Directs { get; set; }

	[DataMember(Name = "GetProfileDirectsDataForUser")]
	public ProfileDirectsData<ProfileCoreProperties> ProfileDirectsDataForUser { get; set; }

	[DataMember(Name = "GetViewEditPoliciesForPrimary")]
	public ProfileViewEditPolicies ViewEditPolicies { get; set; }
}
