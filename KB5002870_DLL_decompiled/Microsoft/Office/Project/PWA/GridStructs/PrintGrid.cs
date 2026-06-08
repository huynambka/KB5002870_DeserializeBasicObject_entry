using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.GridStructs;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PrintGrid : IXMLGridRendering
{
	protected XmlGrid _grid;

	protected XmlGridRowCollection _rows;

	protected string _pagetitle;

	private PJContext _pjContext;

	public virtual bool PreRenderGrid => false;

	public virtual string StyleSheet => PJUtility.PWALibraryPathFromRoot("XMLGridPrint.xslt");

	public PrintGrid(string pagetitle, PJContext pjContext)
	{
		_pagetitle = pagetitle;
		_pjContext = pjContext;
	}

	public virtual void BuildResponse(XmlGrid sender, XmlGridRowCollection rows)
	{
		_grid = sender;
		_rows = rows;
	}

	public virtual void Render(HtmlTextWriter writer)
	{
		HttpResponse response = _grid.Page.Response;
		response.Clear();
		response.ContentType = "text/xml";
		response.Expires = 0;
		XmlTextWriter xmlTextWriter = new XmlTextWriter(response.OutputStream, _grid.Page.Response.ContentEncoding);
		xmlTextWriter.Formatting = Formatting.Indented;
		xmlTextWriter.Indentation = 3;
		xmlTextWriter.WriteStartDocument();
		xmlTextWriter.WriteProcessingInstruction("xml-stylesheet", "type='text/xsl' href='" + StyleSheet + "'");
		xmlTextWriter.WriteStartElement("GridData");
		xmlTextWriter.WriteStartElement("Header");
		xmlTextWriter.WriteAttributeString("PageTitle", _pagetitle);
		xmlTextWriter.WriteAttributeString("User", _pjContext.UserName);
		xmlTextWriter.WriteAttributeString("Time", PJUtility.GetCurrentLocalDateTime().ToString());
		if (_pjContext.IsLanguageCultureRightToLeft)
		{
			xmlTextWriter.WriteAttributeString("RTL", "True");
		}
		for (int i = 0; i < _grid.GridStructure.Columns.Count; i++)
		{
			if (RenderCell(null, _grid.GridStructure.Columns[i]))
			{
				xmlTextWriter.WriteStartElement("Col");
				RenderHeaderXml(xmlTextWriter, _grid.GridStructure.Columns[i]);
				xmlTextWriter.WriteEndElement();
			}
		}
		xmlTextWriter.WriteEndElement();
		if (_grid.GridStructure.SortColumns.Count > 0 || _grid.GridStructure.GroupColumns.Count > 0)
		{
			_rows.Sort(_grid.GridStructure.SortColumns.ToArray(), _grid.GridStructure.GroupColumns.ToArray());
		}
		xmlTextWriter.WriteStartElement("Rows");
		foreach (XmlGridRow row in _rows)
		{
			if (!RenderRow(row))
			{
				continue;
			}
			xmlTextWriter.WriteStartElement("Row");
			if (row.IsGroupHeader)
			{
				xmlTextWriter.WriteAttributeString("Group", "1");
				xmlTextWriter.WriteAttributeString("GroupData", row.GroupData.ToString());
				xmlTextWriter.WriteAttributeString("IndentLevel", row.GroupOffset.ToString(CultureInfo.InvariantCulture));
			}
			for (int j = 0; j < _grid.GridStructure.Columns.Count; j++)
			{
				XmlGridColumn xmlGridColumn = _grid.GridStructure.Columns[j];
				if (RenderCell(row, xmlGridColumn))
				{
					xmlTextWriter.WriteStartElement("Col");
					xmlTextWriter.WriteAttributeString("Type", xmlGridColumn.Type);
					if (_grid.GridStructure.GroupDisplayColumn == xmlGridColumn.ID && row.GroupOffset > 0)
					{
						xmlTextWriter.WriteAttributeString("Indent", (row.GroupOffset * 30).ToString(CultureInfo.InvariantCulture));
					}
					RenderRowXml(xmlTextWriter, row, xmlGridColumn);
					xmlTextWriter.WriteEndElement();
				}
			}
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Flush();
		response.End();
	}

	protected virtual void RenderHeaderXml(XmlTextWriter doc, XmlGridColumn col)
	{
		if (col.HeaderImageUrl != null && col.HeaderImageUrl != string.Empty)
		{
			doc.WriteAttributeString("Image", col.HeaderImageUrl);
		}
		doc.WriteCData(col.HeaderText);
	}

	protected virtual void RenderRowXml(XmlTextWriter doc, XmlGridRow row, XmlGridColumn col)
	{
		if (row.IsGroupHeader && _grid.GridStructure.GroupDisplayColumn == col.ID)
		{
			doc.WriteCData(row.GroupData.ToString());
		}
		else
		{
			doc.WriteCData(col.GetRawText(row));
		}
	}

	protected virtual bool RenderRow(XmlGridRow row)
	{
		return true;
	}

	public virtual bool RenderCell(XmlGridRow row, XmlGridColumn col)
	{
		return true;
	}
}
