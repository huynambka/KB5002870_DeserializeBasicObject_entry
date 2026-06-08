using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal sealed class TaxonomyDataContainer
{
	[DataMember(Name = "GetTaxonomySuggestionDetails")]
	public ProfilePropertyTaxonomyMetadata ProfilePropertyTaxonomyMetadata { get; set; }
}
