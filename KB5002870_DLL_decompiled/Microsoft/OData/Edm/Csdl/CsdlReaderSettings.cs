using System;
using System.Xml;

namespace Microsoft.OData.Edm.Csdl;

public sealed class CsdlReaderSettings
{
	public Func<Uri, XmlReader> GetReferencedModelReaderFunc { get; set; }

	public bool IgnoreUnexpectedAttributesAndElements { get; set; }

	public CsdlReaderSettings()
	{
		IgnoreUnexpectedAttributesAndElements = false;
	}
}
