using System;
using System.Xml;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class OfficeDocument
{
	private Guid solutionId;

	public Guid SolutionId
	{
		get
		{
			return solutionId;
		}
		set
		{
			solutionId = value;
		}
	}

	public OfficeDocument(Guid solutionId)
	{
		this.solutionId = solutionId;
	}

	public void Save(XmlWriter writer)
	{
		writer.WriteStartElement("vstov4", "document", "urn:schemas-microsoft-com:vsto.v4");
		writer.WriteAttributeString("solutionId", solutionId.ToString());
		writer.WriteEndElement();
	}
}
