using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal class ProfileDirectsData<TDirects>
{
	[DataMember]
	internal UserProfileCollection<TDirects> DirectReports { get; set; }
}
