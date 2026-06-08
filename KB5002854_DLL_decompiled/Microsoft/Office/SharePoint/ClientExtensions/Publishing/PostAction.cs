using System;
using System.ComponentModel;
using System.IO;
using System.Security.Permissions;
using System.Xml;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

[EditorBrowsable(EditorBrowsableState.Never)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class PostAction
{
	private EntryPoint entryPoint;

	private string postActionDataXml;

	public EntryPoint EntryPoint => entryPoint;

	public string PostActionDataXml => postActionDataXml;

	private PostAction()
	{
	}

	public PostAction(EntryPoint entryPoint, string postActionDataXml)
	{
		if (entryPoint == null)
		{
			throw new ArgumentNullException("entryPoint");
		}
		this.entryPoint = entryPoint;
		this.postActionDataXml = postActionDataXml;
	}

	public void Save(XmlWriter writer)
	{
		writer.WriteStartElement("vstav3", "postAction", "urn:schemas-microsoft-com:vsta.v3");
		if (entryPoint != null)
		{
			entryPoint.Save(writer);
		}
		if (postActionDataXml != null && postActionDataXml.Length > 0)
		{
			XmlReader reader = CreateCustomXmlReader(new StringReader(postActionDataXml));
			writer.WriteNode(reader, defattr: false);
		}
		writer.WriteEndElement();
	}

	private static XmlReader CreateCustomXmlReader(StringReader reader)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		return XmlReader.Create(reader, xmlReaderSettings);
	}
}
