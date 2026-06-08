using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/UserDocs")]
public sealed class UserDocsWebPart : AggregationWebPart
{
	private class DataRowComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			DataRow dataRow = (DataRow)x;
			DataRow dataRow2 = (DataRow)y;
			DateTime t = DateTime.Parse((string)dataRow[SPBuiltInFieldId.Modified.ToString("B")], CultureInfo.InvariantCulture);
			DateTime t2 = DateTime.Parse((string)dataRow2[SPBuiltInFieldId.Modified.ToString("B")], CultureInfo.InvariantCulture);
			if (DateTime.Compare(t, t2) != 0)
			{
				return -DateTime.Compare(t, t2);
			}
			string valuePart = GetValuePart((string)dataRow[SPBuiltInFieldId.FileLeafRef.ToString("B")]);
			string valuePart2 = GetValuePart((string)dataRow2[SPBuiltInFieldId.FileLeafRef.ToString("B")]);
			if (string.Compare(valuePart, valuePart2) != 0)
			{
				return string.Compare(valuePart, valuePart2);
			}
			string strA = (string)dataRow[SPBuiltInFieldId.UniqueId.ToString("B")];
			string strB = (string)dataRow2[SPBuiltInFieldId.UniqueId.ToString("B")];
			string.Compare(strA, strB);
			return string.Compare(strA, strB);
		}
	}

	private bool m_queryLastModifiedBy = true;

	private bool m_queryCreatedBy;

	private bool m_queryCheckedOutBy;

	private bool m_displayFolderColumn = true;

	private static string ID_CheckedOutUser = "{a7b731a3-1df1-4d74-a5c6-e2efba617ae2}";

	private static string ID_IsCheckedoutToLocal = "{cfaabd0f-bdbd-4bc2-b375-1e779e2cad08}";

	private string m_HideFileTypes;

	[DefaultValue(true)]
	[Resources("QueryLastModifiedByName", "Data", "QueryLastModifiedByDesc")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("QueryLastModifiedBy", IsNullable = false)]
	public bool QueryLastModifiedBy
	{
		get
		{
			return m_queryLastModifiedBy;
		}
		set
		{
			m_queryLastModifiedBy = value;
		}
	}

	[DefaultValue(false)]
	[Resources("QueryCreatedByName", "Data", "QueryCreatedByDesc")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("QueryCreatedBy", IsNullable = false)]
	public bool QueryCreatedBy
	{
		get
		{
			return m_queryCreatedBy;
		}
		set
		{
			m_queryCreatedBy = value;
		}
	}

	[DefaultValue(false)]
	[Resources("QueryCheckedOutByName", "Data", "QueryCheckedOutByDesc")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("QueryCheckedOutBy", IsNullable = false)]
	public bool QueryCheckedOutBy
	{
		get
		{
			return m_queryCheckedOutBy;
		}
		set
		{
			m_queryCheckedOutBy = value;
		}
	}

	[DefaultValue(true)]
	[Resources("DisplayFolderColumnName", "Data", "DisplayFolderColumnDesc")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("DisplayFolderColumn", IsNullable = false)]
	public bool DisplayFolderColumn
	{
		get
		{
			return m_displayFolderColumn;
		}
		set
		{
			m_displayFolderColumn = value;
		}
	}

	[Browsable(false)]
	[Category("")]
	[WebPartStorage(Storage.None)]
	public string HideFileTypes
	{
		get
		{
			return m_HideFileTypes;
		}
		set
		{
			m_HideFileTypes = value;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public UserDocsWebPart()
	{
		base.UseDefaultStyles = false;
	}

	protected override void WriteHeaderRow()
	{
		Write("<tr valign=\"top\" class=\"ms-viewheadertr\">");
		WriteStartDefaultTextCellHeaderTag();
		Write(SPResource.GetString("TypeColumn"));
		WriteBlankImage();
		WriteEndDefaultTextCellHeaderTag();
		WriteStartDefaultTextCellHeaderTag();
		Write(SPResource.GetString("NameColumn"));
		WriteEndDefaultTextCellHeaderTag();
		WriteStartDefaultTextCellHeaderTag();
		Write(SPResource.GetString("DateColumn"));
		WriteEndDefaultTextCellHeaderTag();
		if (DisplayFolderColumn)
		{
			WriteStartDefaultTextCellHeaderTag();
			Write(SPResource.GetString("LocationColumnHeader"));
			WriteEndDefaultTextCellHeaderTag();
		}
		WriteStartDefaultTextCellHeaderTag();
		Write(SPResource.GetString("ViewProperties"));
		WriteEndDefaultTextCellHeaderTag();
		Write("</tr>");
	}

	protected override bool WriteItemRow(DataRow row, bool alternate)
	{
		string str = (string)row[SPBuiltInFieldId.FileRef.ToString("B")];
		string dt = (string)row[SPBuiltInFieldId.Modified.ToString("B")];
		string itemId = (string)row[SPBuiltInFieldId.ID.ToString("B")];
		string permMask = (string)row[SPBuiltInFieldId.PermMask.ToString("B")];
		string text = (string)row[SPBuiltInFieldId.ProgId.ToString("B")];
		string listId = (string)row["ListID"];
		string webId = (string)row["WebID"];
		string strB = (string)row["ListProperty.RootFolder"];
		string str2 = (string)row["ListProperty.Title"];
		string strDefaultItemOpen = (string)row["ListProperty.DefaultItemOpen"];
		string text2 = GetValuePart(str);
		string valuePart = GetValuePart((string)row[ID_CheckedOutUser]);
		string valuePart2 = GetValuePart((string)row[ID_IsCheckedoutToLocal]);
		Utility.SplitUrl(text2, out var dirName, out var leafName);
		if (!ShouldDisplayFile(Path.GetExtension(leafName)))
		{
			return false;
		}
		if (!text2.StartsWith("/"))
		{
			text2 = "/" + text2;
		}
		string text3 = null;
		string text4 = null;
		int num = dirName.LastIndexOf('/');
		text3 = dirName.Substring(num + 1);
		num = text2.LastIndexOf('/');
		text4 = text2.Substring(0, num);
		SPUtility.GetIconAndControl(base.Web, leafName, text, IconSize.Size16, out var strIconUrl, out var strOpenControl);
		strIconUrl = SPUtility.ContextImagesRoot + strIconUrl;
		Write("<tr");
		if (alternate)
		{
			Write(" class=\"ms-alternating\"");
		}
		Write(">");
		Write("<td align=\"left\" style=\"padding-bottom:1px\" class=\"ms-vb-icon\">");
		WriteLaunchClientStartAnchor(strOpenControl, strOpenControl, text2, valuePart, valuePart2, permMask, text, strDefaultItemOpen);
		Write("<img border=\"0\" src=\"");
		Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(strIconUrl, allowHashParameter: true)));
		Write("\" alt=\"");
		Write(SPEncode.HtmlEncode(leafName));
		Write("\" />");
		if (!string.IsNullOrEmpty(valuePart))
		{
			Write("<img src=\"" + SPUtility.ContextImagesRoot + "checkoutoverlay.gif\" ");
			Write("class=\"ms-vb-icon-overlay\" />");
		}
		Write("</a></td>");
		WriteStartDefaultTextCellTag(nowrap: false);
		WriteLaunchClientStartAnchor(strOpenControl, strOpenControl, text2, valuePart, valuePart2, permMask, text, strDefaultItemOpen);
		Write(SPEncode.HtmlEncode(Path.GetFileNameWithoutExtension(leafName)));
		Write("</a></td>");
		WriteStartDefaultTextCellTag(nowrap: true);
		Write(SPEncode.HtmlEncode(GetLocaleSensitiveDate(dt)));
		Write("</td>");
		if (DisplayFolderColumn)
		{
			string text5 = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(text4, allowHashParameter: true));
			string text6 = SPHttpUtility.HtmlUrlAttributeEncode(base.Web.Site.MakeFullUrl(text4));
			WriteStartDefaultTextCellTag(nowrap: false);
			Write("<a href=\"");
			Write(text5);
			Write("\" title=\"");
			Write(text6);
			Write("\"");
			if (base.FramedPart)
			{
				Write(" target='_top'");
			}
			Write(">");
			if (string.Compare(text4, strB, StringComparison.OrdinalIgnoreCase) == 0)
			{
				Write(SPEncode.HtmlEncode(str2));
			}
			else
			{
				Write(SPEncode.HtmlEncode(text3));
			}
			Write("</a></td>");
		}
		Write("<td  align=\"center\" style=\"padding-bottom:1px\" class=\"ms-vb\">");
		Write("<a href=\"");
		Write(SPHttpUtility.HtmlUrlAttributeEncode(GetDisplayFormUrlForId(itemId, listId, webId)));
		Write("\"");
		if (base.FramedPart)
		{
			Write(" target='_top'");
		}
		Write(">");
		Write("<img border=\"0\" src=\"" + SPUtility.ContextImagesRoot + "edititem.gif\" alt=\"");
		Write(SPResource.GetString("ViewProperties"));
		Write("\" />");
		Write("</a></td>");
		Write("</tr>");
		return true;
	}

	private bool ShouldDisplayFile(string fileExtension)
	{
		if (m_HideFileTypes == null)
		{
			return true;
		}
		string[] array = m_HideFileTypes.Split(';');
		foreach (string strA in array)
		{
			if (string.Compare(strA, fileExtension, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				return false;
			}
		}
		return true;
	}

	private void WriteLaunchClientStartAnchor(string control1, string control2, string fileurl, string checkOutUserId, string checkedOutToLocal, string permMask, string strProgId, string strDefaultItemOpen)
	{
		WriteBeginAnchor();
		Write("href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(fileurl, allowHashParameter: true)));
		Write("\"");
		Write(" onmousedown=\"return VerifyHref(this, event, ");
		AddJScriptFunctionParam(strDefaultItemOpen, addCommaAfter: true);
		AddJScriptFunctionParam(control2, addCommaAfter: true);
		AddJScriptFunctionParam(StrServerFileRedirect(fileurl, strProgId), addCommaAfter: false, SPUtility.ImprovedDurableLinksEnabled());
		Write(")\"");
		Write(" onclick=\"return DispEx(this,event,");
		AddJScriptFunctionParam("TRUE", addCommaAfter: true);
		AddJScriptFunctionParam("FALSE", addCommaAfter: true);
		AddJScriptFunctionParam("FALSE", addCommaAfter: true);
		AddJScriptFunctionParam(control1, addCommaAfter: true);
		AddJScriptFunctionParam(strDefaultItemOpen, addCommaAfter: true);
		AddJScriptFunctionParam(control2, addCommaAfter: true);
		AddJScriptFunctionParam("", addCommaAfter: true);
		AddJScriptFunctionParam(StrServerFileRedirect(fileurl, strProgId), addCommaAfter: true, SPUtility.ImprovedDurableLinksEnabled());
		AddJScriptFunctionParam(checkOutUserId, addCommaAfter: true);
		AddJScriptFunctionParam(Convert.ToString(base.Web.CurrentUser.ID, CultureInfo.InvariantCulture), addCommaAfter: true);
		AddJScriptFunctionParam("0", addCommaAfter: true);
		AddJScriptFunctionParam(checkedOutToLocal, addCommaAfter: true);
		AddJScriptFunctionParam(permMask, addCommaAfter: false);
		Write(")\">");
	}

	private string StrServerFileRedirect(string strFileUrl, string strProgId)
	{
		string strFileName = SPHttpUtility.UrlPathEncodeEx(strFileUrl, allowHashParameter: true);
		return '1' + SPUtility.MapToServerFileRedirect(base.Web, strFileName, strProgId);
	}

	private void AddJScriptFunctionParam(string param, bool addCommaAfter, bool ecmaEncode = false)
	{
		Write("'");
		Write(ecmaEncode ? SPHttpUtility.EcmaScriptStringLiteralEncode(param) : param);
		Write("'");
		if (addCommaAfter)
		{
			Write(",");
		}
	}

	public bool ShouldSerializeQueryLastModifiedBy()
	{
		return true;
	}

	public bool ShouldSerializeQueryCreatedBy()
	{
		return true;
	}

	public bool ShouldSerializeQueryCheckedOutBy()
	{
		return true;
	}

	public bool ShouldSerializeDisplayFolderColumn()
	{
		return true;
	}

	protected override SortedList GetEligibleItems()
	{
		DataTable dataTable = null;
		DataTable dataTable2 = null;
		DataTable dataTable3 = null;
		SPSiteDataQuery sPSiteDataQuery = null;
		if (QueryCreatedBy)
		{
			sPSiteDataQuery = GetQueryForField(SPBuiltInFieldId.Author.ToString("B"), useId: true);
			dataTable = RunQuery(sPSiteDataQuery);
		}
		if (QueryCheckedOutBy)
		{
			sPSiteDataQuery = GetQueryForField(SPBuiltInFieldId.CheckoutUser.ToString("B"), useId: true);
			dataTable2 = RunQuery(sPSiteDataQuery);
		}
		if (QueryLastModifiedBy)
		{
			sPSiteDataQuery = GetQueryForField(SPBuiltInFieldId.Editor.ToString("B"), useId: true);
			dataTable3 = RunQuery(sPSiteDataQuery);
		}
		SortedList sortedList = new SortedList(new DataRowComparer());
		Hashtable htKeys = new Hashtable();
		if (dataTable != null)
		{
			foreach (DataRow row4 in dataTable.Rows)
			{
				AddDataRowToHashAndSortedList(row4, htKeys, sortedList);
			}
		}
		if (dataTable2 != null)
		{
			foreach (DataRow row5 in dataTable2.Rows)
			{
				AddDataRowToHashAndSortedList(row5, htKeys, sortedList);
			}
		}
		if (dataTable3 != null)
		{
			foreach (DataRow row6 in dataTable3.Rows)
			{
				AddDataRowToHashAndSortedList(row6, htKeys, sortedList);
			}
		}
		return sortedList;
	}

	private void AddDataRowToHashAndSortedList(DataRow row, Hashtable htKeys, SortedList slDocs)
	{
		string s = (string)row[SPBuiltInFieldId.Modified.ToString("B")];
		string key = (string)row[SPBuiltInFieldId.UniqueId.ToString("B")];
		DateTime.Parse(s, CultureInfo.InvariantCulture);
		DataRow dataRow = (DataRow)htKeys[key];
		if (dataRow == null)
		{
			htKeys[key] = row;
			slDocs.Add(row, row);
		}
	}

	private SPSiteDataQuery GetQueryForField(string fieldNameOrId, bool useId)
	{
		SPSiteDataQuery sPSiteDataQuery = new SPSiteDataQuery();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where><And><Eq><FieldRef ");
		if (useId)
		{
			stringBuilder.Append("ID=\"");
		}
		else
		{
			stringBuilder.Append("Name=\"");
		}
		stringBuilder.Append(fieldNameOrId);
		stringBuilder.Append("\" LookupId=\"TRUE\"/>");
		stringBuilder.Append("<Value Type=\"Integer\">");
		stringBuilder.Append(base.UserId);
		stringBuilder.Append("</Value></Eq>");
		stringBuilder.Append("<Eq><FieldRef ID=\"" + SPBuiltInFieldId.FSObjType.ToString("B") + "\"/>");
		stringBuilder.Append("<Value Type=\"int\">0</Value></Eq>");
		stringBuilder.Append("</And></Where>");
		string text = "<OrderBy><FieldRef ID=\"" + SPBuiltInFieldId.Modified.ToString("B") + "\" ";
		text += "Ascending=\"False\"/>";
		text = text + "<FieldRef ID=\"" + SPBuiltInFieldId.FileLeafRef.ToString("B") + "\" /></OrderBy>";
		sPSiteDataQuery.Query = stringBuilder.ToString() + text;
		sPSiteDataQuery.Lists = "<Lists BaseType=\"1\"/>";
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.Title.ToString("B") + "\"/>");
		stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.Modified.ToString("B") + "\"/>");
		stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.FileRef.ToString("B") + "\"/>");
		stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.FileLeafRef.ToString("B") + "\"/>");
		stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.ID.ToString("B") + "\"/>");
		stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.UniqueId.ToString("B") + "\"/>");
		stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.PermMask.ToString("B") + "\"/>");
		stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.ProgId.ToString("B") + "\"/>");
		stringBuilder2.Append("<FieldRef ID=\"" + ID_IsCheckedoutToLocal + "\"/>");
		stringBuilder2.Append("<FieldRef ID=\"" + ID_CheckedOutUser + "\"/>");
		stringBuilder2.Append("<ListProperty Name=\"Title\"/>");
		stringBuilder2.Append("<ListProperty Name=\"RootFolder\"/>");
		stringBuilder2.Append("<ListProperty Name=\"DefaultItemOpen\"/>");
		sPSiteDataQuery.ViewFields = stringBuilder2.ToString();
		SetQueryFromProps(sPSiteDataQuery);
		return sPSiteDataQuery;
	}

	protected override SortedList GetDesignTimeItems()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(SPBuiltInFieldId.Title.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.FileRef.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.FileLeafRef.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.Modified.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.UniqueId.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.PermMask.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.ID.ToString("B"));
		dataTable.Columns.Add(ID_IsCheckedoutToLocal);
		dataTable.Columns.Add(ID_CheckedOutUser);
		dataTable.Columns.Add("ListId");
		dataTable.Columns.Add("WebId");
		dataTable.Columns.Add("ListProperty.RootFolder");
		dataTable.Columns.Add("ListProperty.Title");
		dataTable.Columns.Add(SPBuiltInFieldId.ProgId.ToString("B"));
		dataTable.Columns.Add("ListProperty.DefaultItemOpen");
		DataRow dataRow = dataTable.Rows.Add();
		dataRow[SPBuiltInFieldId.Title.ToString("B")] = "";
		dataRow[SPBuiltInFieldId.FileRef.ToString("B")] = LoadResource("AggregationDesignTimeFieldRef");
		dataRow[SPBuiltInFieldId.FileLeafRef.ToString("B")] = LoadResource("AggregationDesignTimeFileLeafRef");
		dataRow[SPBuiltInFieldId.Modified.ToString("B")] = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss", CultureInfo.InvariantCulture);
		dataRow[SPBuiltInFieldId.UniqueId.ToString("B")] = Guid.NewGuid().ToString();
		dataRow[SPBuiltInFieldId.PermMask.ToString("B")] = "";
		dataRow[SPBuiltInFieldId.ID.ToString("B")] = 1;
		dataRow["ListId"] = Guid.NewGuid().ToString();
		dataRow["WebId"] = Guid.NewGuid().ToString();
		dataRow[ID_IsCheckedoutToLocal] = "";
		dataRow[ID_CheckedOutUser] = "";
		dataRow["ListProperty.RootFolder"] = "";
		dataRow["ListProperty.Title"] = "";
		dataRow[SPBuiltInFieldId.ProgId.ToString("B")] = "";
		dataRow["ListProperty.DefaultItemOpen"] = "";
		SortedList sortedList = new SortedList(new DataRowComparer());
		sortedList.Add("", dataRow);
		return sortedList;
	}

	private static string GetValuePart(string str)
	{
		int num = str.IndexOf(";#");
		if (num == -1 || num >= str.Length - 1)
		{
			return "";
		}
		return str.Substring(num + 2);
	}
}
