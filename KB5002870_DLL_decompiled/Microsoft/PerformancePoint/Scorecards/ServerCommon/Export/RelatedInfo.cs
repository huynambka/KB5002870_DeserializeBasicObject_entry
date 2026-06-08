using System.Collections.Specialized;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

public class RelatedInfo
{
	private NameValueCollection relatedInfoText = new NameValueCollection();

	private NameValueCollection relatedInfoLinks = new NameValueCollection();

	public NameValueCollection RelatedInfoText => relatedInfoText;

	public NameValueCollection RelatedInfoLinks => relatedInfoLinks;

	public void Add(NameValueCollection items)
	{
		RelatedInfoText.Add(items);
	}

	public void Add(string name, string value)
	{
		relatedInfoText.Add(name, value);
	}

	public void Add(string name, string hyperlinkDisplayName, string hyperlink)
	{
		relatedInfoText.Add(name, hyperlinkDisplayName);
		relatedInfoLinks.Add(name, hyperlink);
	}
}
