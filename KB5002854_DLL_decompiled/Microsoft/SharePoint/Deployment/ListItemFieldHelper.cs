using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class ListItemFieldHelper
{
	private Guid m_ListId;

	private List<ListItemField> m_List;

	private int m_Rows;

	private Hashtable m_Added;

	private StringBuilder m_ColumnNames;

	private ExportObjectManager m_ObjectManager;

	public Guid ListId => m_ListId;

	public int TotalRows => m_Rows;

	public List<ListItemField> Fields => m_List;

	internal ListItemFieldHelper(ExportObjectManager objectManager)
	{
		m_ObjectManager = objectManager;
		m_List = new List<ListItemField>();
		m_Added = new Hashtable();
	}

	public string GenerateSqlColumnNames()
	{
		if (m_ColumnNames == null)
		{
			m_ColumnNames = new StringBuilder();
			m_Added.Clear();
		}
		bool flag = !SPFarm.CheckFlag((ServerDebugFlags)57005);
		for (int i = 0; i < m_List.Count; i++)
		{
			ListItemField listItemField = m_List[i];
			if (!(listItemField is ListItemLookupField { IsMultiValue: not false }))
			{
				if (!m_Added.Contains(listItemField.SqlColumnName))
				{
					m_Added.Add(listItemField.SqlColumnName, "x");
					m_ColumnNames.AppendFormat("{0},", flag ? QuoteIdentifier(listItemField.SqlColumnName) : listItemField.SqlColumnName);
				}
				if (listItemField.HasSqlColumnName2 && !m_Added.Contains(listItemField.SqlColumnName2))
				{
					m_Added.Add(listItemField.SqlColumnName2, "x");
					m_ColumnNames.AppendFormat("{0},", flag ? QuoteIdentifier(listItemField.SqlColumnName2) : listItemField.SqlColumnName2);
				}
			}
		}
		return m_ColumnNames.ToString();
	}

	private static string QuoteIdentifier(string identifier)
	{
		return string.Format("[{0}]", identifier.Replace("]", "]]"));
	}

	public void SetNewList(SPWeb web, Guid listId)
	{
		if (!m_ObjectManager.NonDocLibListWithModeration.ContainsKey(listId))
		{
			SPList sPList = web.Lists[listId];
			m_ObjectManager.NonDocLibListWithModeration.Add(listId, sPList.BaseType != SPBaseType.DocumentLibrary && sPList.EnableModeration);
		}
		m_List.Clear();
		m_Added.Clear();
		m_ColumnNames = null;
		AddNewList(web, listId);
	}

	public void AddNewList(SPWeb web, Guid listId)
	{
		m_ListId = listId;
		SPChunkedStringBuffer buf = new SPChunkedStringBuffer();
		SPChunkedStringCallback pXMLCallback = new SPChunkedStringCallback(buf);
		web.Request.GetSchemaXML(web.Url, listId.ToString("B"), 0u, bOnlyViewAttributes: false, bExtendedFieldsProperties: false, bNeedInitAll: true, (ISPDataCallback)(object)pXMLCallback);
		using SPXmlTextReader sPXmlTextReader = new SPXmlTextReader(buf);
		while (sPXmlTextReader.Read())
		{
			if (!sPXmlTextReader.IsStartElement("Field"))
			{
				continue;
			}
			bool flag = false;
			string text = string.Empty;
			int num = 0;
			int row = 0;
			Guid guid = Guid.Empty;
			if ((sPXmlTextReader.MoveToAttribute("Type") && (sPXmlTextReader.GetAttribute("Type") == "Calculated" || sPXmlTextReader.GetAttribute("Type") == "Computed")) || !sPXmlTextReader.MoveToAttribute("ColName"))
			{
				continue;
			}
			string value = sPXmlTextReader.Value;
			if (string.IsNullOrEmpty(value))
			{
				continue;
			}
			char c = value[value.Length - 1];
			if (c < '0' || c > '9')
			{
				continue;
			}
			if (sPXmlTextReader.MoveToAttribute("ColName2"))
			{
				text = sPXmlTextReader.Value;
				if (!string.IsNullOrEmpty(text))
				{
					c = text[text.Length - 1];
					if (c >= '0' && c <= '9')
					{
						flag = true;
					}
				}
			}
			if (sPXmlTextReader.MoveToAttribute("ID"))
			{
				try
				{
					guid = new Guid(sPXmlTextReader.Value);
				}
				catch (ArgumentNullException)
				{
				}
				catch (FormatException)
				{
				}
			}
			if (sPXmlTextReader.MoveToAttribute("RowOrdinal"))
			{
				try
				{
					num = int.Parse(sPXmlTextReader.Value, CultureInfo.InvariantCulture);
				}
				catch (ArgumentNullException)
				{
				}
				catch (FormatException)
				{
				}
			}
			if (flag)
			{
				row = num;
				if (sPXmlTextReader.MoveToAttribute("RowOrdinal2"))
				{
					try
					{
						row = int.Parse(sPXmlTextReader.Value, CultureInfo.InvariantCulture);
					}
					catch (ArgumentNullException)
					{
					}
					catch (FormatException)
					{
					}
				}
			}
			sPXmlTextReader.MoveToAttribute("Name");
			string value2 = sPXmlTextReader.Value;
			string attribute = sPXmlTextReader.GetAttribute("Type");
			SPFieldType fieldType = SPField.GetFieldType(attribute);
			string text2 = sPXmlTextReader.GetAttribute("List");
			ListItemField listItemField;
			if (!string.IsNullOrEmpty(text2) || fieldType == SPFieldType.Lookup || fieldType == SPFieldType.User)
			{
				if (string.IsNullOrEmpty(text2) && fieldType == SPFieldType.User)
				{
					text2 = "UserInfo";
				}
				string attribute2 = sPXmlTextReader.GetAttribute("Mult");
				bool isMultipleValue = attribute2 != null && attribute2 == "TRUE";
				Guid fieldId = new Guid(sPXmlTextReader.GetAttribute("ID"));
				listItemField = new ListItemLookupField(value2, value, num, text2, isMultipleValue, fieldId);
			}
			else
			{
				if (fieldType == SPFieldType.WorkflowStatus || fieldType == SPFieldType.WorkflowEventType || value2.StartsWith("Workflow"))
				{
					continue;
				}
				listItemField = new ListItemField(value2, value, num);
				if (guid != Guid.Empty)
				{
					listItemField.Id = guid;
				}
			}
			if (flag)
			{
				listItemField.SqlColumnName2 = text;
				listItemField.Row2 = row;
			}
			m_List.Add(listItemField);
			int num2 = num + 1;
			if (num2 > m_Rows)
			{
				m_Rows = num2;
			}
		}
	}
}
