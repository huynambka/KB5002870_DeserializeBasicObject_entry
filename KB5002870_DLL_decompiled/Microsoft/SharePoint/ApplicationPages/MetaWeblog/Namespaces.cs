using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.MetaWeblog;

public static class Namespaces
{
	private static XmlSerializerNamespaces xsns;

	public static XmlSerializerNamespaces Empty
	{
		get
		{
			if (xsns == null)
			{
				xsns = new XmlSerializerNamespaces();
				xsns.Add("", "");
			}
			return xsns;
		}
	}
}
