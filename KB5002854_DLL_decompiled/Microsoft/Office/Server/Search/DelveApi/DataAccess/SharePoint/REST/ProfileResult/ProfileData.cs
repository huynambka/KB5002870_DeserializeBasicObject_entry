using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal sealed class ProfileData : ProfileDirectsData<ProfileCoreProperties>
{
	[DataMember]
	internal UserProfileCollection<ProfileCoreProperties> ManagerChain { get; set; }

	[DataMember]
	internal PersonMagazineUserProfile Primary { get; set; }
}
