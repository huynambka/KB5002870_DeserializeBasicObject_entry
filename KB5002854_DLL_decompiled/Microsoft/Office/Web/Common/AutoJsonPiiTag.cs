namespace Microsoft.Office.Web.Common;

public class AutoJsonPiiTag : PiiTag
{
	public string[] TagsToScrub { get; private set; }

	public AutoJsonPiiTag(string data, string[] tagsToScrub)
		: base(PiiType.AutoJson, data)
	{
		TagsToScrub = tagsToScrub;
	}
}
