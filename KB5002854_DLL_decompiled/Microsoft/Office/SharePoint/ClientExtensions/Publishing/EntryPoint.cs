using System;
using System.Xml;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal class EntryPoint
{
	private string className;

	private AssemblyIdentity assembly;

	public EntryPoint(string className, AssemblyIdentity identity)
	{
		if (string.IsNullOrEmpty(className))
		{
			throw new ArgumentException("className");
		}
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		this.className = className;
		assembly = identity;
	}

	public void Save(XmlWriter writer)
	{
		writer.WriteStartElement("vstav3", "entryPoint", "urn:schemas-microsoft-com:vsta.v3");
		writer.WriteAttributeString("class", className);
		assembly.Save(writer);
		writer.WriteEndElement();
	}
}
