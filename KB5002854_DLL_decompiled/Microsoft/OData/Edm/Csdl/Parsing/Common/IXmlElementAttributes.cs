using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Common;

internal interface IXmlElementAttributes
{
	IEnumerable<XmlAttributeInfo> Unused { get; }

	XmlAttributeInfo this[string attributeName] { get; }
}
