using System.Xml.Linq;

namespace Microsoft.SharePoint.Administration.SPUploadManagement;

public static class XMLNullCheckExtensionMethods
{
	public static string AttributeValueOrEmpty(this XElement element, string attributeName)
	{
		XAttribute xAttribute = null;
		if (element != null)
		{
			xAttribute = element.Attribute(attributeName);
		}
		if (xAttribute != null)
		{
			return xAttribute.Value;
		}
		return string.Empty;
	}

	public static string ElementValueOrEmpty(this XElement element)
	{
		if (element != null)
		{
			return element.Value;
		}
		return string.Empty;
	}
}
