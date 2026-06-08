using System.Xml;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientSideClassicWebPartItem
{
	internal string Group { get; private set; }

	internal XmlDocument Document { get; private set; }

	internal SPClientSideClassicWebPartItem(XmlDocument document, string group)
	{
		Group = group;
		Document = document;
	}
}
