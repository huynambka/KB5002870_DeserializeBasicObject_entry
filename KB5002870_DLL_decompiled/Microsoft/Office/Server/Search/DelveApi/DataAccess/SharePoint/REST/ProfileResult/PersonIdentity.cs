using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal class PersonIdentity
{
	[DataMember]
	internal string DisplayName { get; set; }

	[DataMember]
	internal string AadObjectId { get; set; }

	[DataMember]
	internal string UserName { get; set; }
}
