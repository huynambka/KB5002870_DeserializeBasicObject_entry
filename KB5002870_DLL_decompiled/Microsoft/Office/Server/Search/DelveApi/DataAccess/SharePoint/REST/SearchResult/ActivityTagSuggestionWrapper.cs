using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract]
internal sealed class ActivityTagSuggestionWrapper
{
	[DataMember(Name = "autocompletions")]
	public AutoCompletions Suggestions { get; set; }

	internal bool HasResults()
	{
		if (Suggestions != null)
		{
			return Suggestions.HasQueries();
		}
		return false;
	}
}
