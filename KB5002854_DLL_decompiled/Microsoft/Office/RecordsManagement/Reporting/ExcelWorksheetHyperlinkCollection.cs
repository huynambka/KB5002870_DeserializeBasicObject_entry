using System;
using Microsoft.Office.Server.OpenXml;

namespace Microsoft.Office.RecordsManagement.Reporting;

internal sealed class ExcelWorksheetHyperlinkCollection : ExcelWorksheetRelatedDataReferenceCollection
{
	public const string RelationshipType = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink";

	private OfficePart m_part;

	public ExcelWorksheetHyperlinkCollection()
		: base("hyperlinks", "hyperlink", writeCount: false)
	{
	}

	public void Reset(OfficePart part)
	{
		Reset();
		m_part = part;
	}

	public string AddLink(string strRef, string strUrl)
	{
		if (m_part == null)
		{
			throw new InvalidOperationException();
		}
		string text = m_part.AddRelationship(strUrl, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink", fExternal: true);
		AddRelatedDataReference(strRef, text);
		return text;
	}
}
