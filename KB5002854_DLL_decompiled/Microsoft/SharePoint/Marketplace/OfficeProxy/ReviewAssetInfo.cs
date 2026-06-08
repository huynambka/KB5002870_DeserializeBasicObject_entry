using System;
using System.Globalization;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class ReviewAssetInfo : AssetInfo
{
	public Guid ReviewId { get; set; }

	public int Rating { get; set; }

	public int HelpfulVotes { get; set; }

	public int UnhelpfulVotes { get; set; }

	public string Body { get; set; }

	public DateTime ReviewDate { get; set; }

	public string Reviewer { get; set; }

	public ReviewAssetInfo()
	{
	}

	public ReviewAssetInfo(XElement element)
		: base(element)
	{
		string text = null;
		int result = 0;
		DateTime result2 = DateTime.MinValue;
		Guid result3 = Guid.Empty;
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "id");
		ReviewId = (Guid.TryParse(text, out result3) ? result3 : Guid.Empty);
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "rating");
		Rating = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? result : 0);
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "votesh");
		HelpfulVotes = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? result : 0);
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "votesu");
		UnhelpfulVotes = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? result : 0);
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "date");
		ReviewDate = (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out result2) ? result2 : DateTime.MinValue);
		Body = (string)element.Attribute(OfficeProxy.OfficeNamespace + "body");
		Reviewer = (string)element.Attribute(OfficeProxy.OfficeNamespace + "name");
	}
}
