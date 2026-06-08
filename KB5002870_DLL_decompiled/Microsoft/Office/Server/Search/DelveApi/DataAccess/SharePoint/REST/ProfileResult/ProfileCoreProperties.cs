using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal class ProfileCoreProperties : PersonIdentity
{
	[DataMember]
	public string PictureUrl { get; set; }

	[DataMember]
	public string Title { get; set; }
}
