using System.Xml;

namespace Microsoft.SharePoint.Administration.Health;

internal struct WebConfigInfo
{
	public SPWebApplication Application;

	public XmlDocument Document;

	public string Path;
}
