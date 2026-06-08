using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal sealed class ProfilePropertyTaxonomyRequest : ProfilePropertyTaxonomyMetadata
{
	[DataMember(Name = "start")]
	internal string Start { get; set; }
}
