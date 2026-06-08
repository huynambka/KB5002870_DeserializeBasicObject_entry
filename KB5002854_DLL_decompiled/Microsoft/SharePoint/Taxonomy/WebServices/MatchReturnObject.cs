using System.Collections.Generic;

namespace Microsoft.SharePoint.Taxonomy.WebServices;

public class MatchReturnObject
{
	private bool isAmbiguous;

	private List<DisambiguationInstanceReturnObject> disambiguationData;

	private string id;

	private string defaultLabel;

	public List<DisambiguationInstanceReturnObject> DisambiguationData => disambiguationData;

	public bool IsAmbiguous
	{
		get
		{
			return isAmbiguous;
		}
		set
		{
			isAmbiguous = value;
		}
	}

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

	public void ApplyDisambiguationData(List<DisambiguationInstanceReturnObject> value)
	{
		disambiguationData = value;
	}
}
