using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal class DateTimeCustomProperty : ProfileDateTime
{
	[DataMember]
	internal string CustomPropertyName { get; set; }
}
