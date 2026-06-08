using System.Collections.Generic;

namespace Microsoft.SharePoint.Taxonomy.WebServices;

public class SuggestionGroupReturnObject
{
	private string header;

	private bool isNewKeyword;

	private List<SuggestionReturnObject> suggestions;

	public List<SuggestionReturnObject> Suggestions => suggestions;

	public bool IsNewKeyword
	{
		get
		{
			return isNewKeyword;
		}
		set
		{
			isNewKeyword = value;
		}
	}

	public string Header
	{
		get
		{
			return header;
		}
		set
		{
			header = value;
		}
	}

	public void ApplySuggestions(List<SuggestionReturnObject> value)
	{
		suggestions = value;
	}
}
