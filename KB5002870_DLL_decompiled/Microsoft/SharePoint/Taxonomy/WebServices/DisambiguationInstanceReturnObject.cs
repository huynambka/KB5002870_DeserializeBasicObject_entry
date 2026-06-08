using System.Collections.Generic;

namespace Microsoft.SharePoint.Taxonomy.WebServices;

public class DisambiguationInstanceReturnObject
{
	private string id;

	private string defaultLabel;

	private List<string> termsetAndPaths;

	private string description;

	private string synonyms;

	public string Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	public string DefaultLabel
	{
		get
		{
			return defaultLabel;
		}
		set
		{
			defaultLabel = value;
		}
	}

	public List<string> TermsetAndPaths => termsetAndPaths;

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public string Synonyms
	{
		get
		{
			return synonyms;
		}
		set
		{
			synonyms = value;
		}
	}

	public void ApplyTermsetAndPaths(List<string> value)
	{
		termsetAndPaths = value;
	}
}
