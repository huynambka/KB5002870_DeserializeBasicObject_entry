using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal sealed class CustomPropertyPerson : PersonIdentity
{
	[DataMember]
	public string CustomPropertyName { get; set; }
}
