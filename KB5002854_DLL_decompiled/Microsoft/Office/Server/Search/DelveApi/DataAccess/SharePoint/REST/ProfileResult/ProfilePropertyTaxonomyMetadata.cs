using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal class ProfilePropertyTaxonomyMetadata
{
	[DataMember(Name = "lcid")]
	internal int Lcid { get; set; }

	[DataMember(Name = "sspList")]
	internal string SspList { get; set; }

	[DataMember(Name = "termSetList")]
	internal string TermSetList { get; set; }

	[DataMember(Name = "anchorId")]
	internal Guid AnchorId { get; set; }

	[DataMember(Name = "isSpanTermStores")]
	internal bool IsSpanTermStores { get; set; }

	[DataMember(Name = "isSpanTermSets")]
	internal bool IsSpanTermSets { get; set; }

	[DataMember(Name = "isIncludeUnavailable")]
	internal bool IsIncludeUnavailable { get; set; }

	[DataMember(Name = "isIncludeDeprecated")]
	internal bool IsIncludeDeprecated { get; set; }

	[DataMember(Name = "isAddTerms")]
	internal bool IsAddTerms { get; set; }

	[DataMember(Name = "isIncludePathData")]
	internal bool IsIncludePathData { get; set; }

	[DataMember(Name = "excludeKeyword")]
	internal bool ExcludeKeyword { get; set; }

	[DataMember(Name = "excludedTermset")]
	internal Guid ExcludedTermset { get; set; }

	internal ProfilePropertyTaxonomyMetadata()
	{
	}
}
