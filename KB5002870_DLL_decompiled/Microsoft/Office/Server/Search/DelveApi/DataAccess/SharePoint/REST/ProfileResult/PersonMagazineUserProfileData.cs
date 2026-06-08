using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal sealed class PersonMagazineUserProfileData : ProfileDirectsData<PersonMagazineUserProfile>
{
	[DataMember]
	internal List<PersonMagazineUserProfile> ManagerChain { get; set; }

	[DataMember]
	internal PersonMagazineUserProfile Primary { get; set; }
}
