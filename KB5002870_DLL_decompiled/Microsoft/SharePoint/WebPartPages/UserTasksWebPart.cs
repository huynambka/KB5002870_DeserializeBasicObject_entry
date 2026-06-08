using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/UserTasks")]
public sealed class UserTasksWebPart : AggregationWebPart
{
	private static string[] commaSpace = new string[1] { ", " };

	private bool m_displayItemLink = true;

	[DefaultValue(true)]
	[Resources("DisplayItemLinkColumnName", "Data", "DisplayItemLinkColumnDesc")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("DisplayItemLinkColumn", IsNullable = false)]
	public bool DisplayItemLinkColumn
	{
		get
		{
			return m_displayItemLink;
		}
		set
		{
			m_displayItemLink = value;
		}
	}

	protected override uint QueryRowLimit => 2147483647u;

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public UserTasksWebPart()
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
		Write(SPResource.GetString("TaskColumn"));
		WriteEndDefaultTextCellHeaderTag();
		if (DisplayItemLinkColumn)
		{
			WriteStartDefaultTextCellHeaderTag();
			Write(SPResource.GetString("ItemLinkColumn"));
			WriteEndDefaultTextCellHeaderTag();
		}
		WriteStartDefaultTextCellHeaderTag();
		Write(SPResource.GetString("DueDateColumn"));
		WriteEndDefaultTextCellHeaderTag();
		Write("</tr>");
	}

	protected override bool WriteItemRow(DataRow row, bool alternate)
	{
		string text = (string)row[SPBuiltInFieldId.Title.ToString("B")];
		if (string.IsNullOrEmpty(text))
		{
			text = SPResource.GetString("NoTitle");
		}
		string itemId = (string)row[SPBuiltInFieldId.ID.ToString("B")];
		string listId = (string)row["ListID"];
		string webId = (string)row["WebID"];
		string text2 = (string)row[SPBuiltInFieldId.WorkflowLink.ToString("B")];
		string dt = (string)row[SPBuiltInFieldId.TaskDueDate.ToString("B")];
		string text3 = (string)row[SPBuiltInFieldId.FSObjType.ToString("B")];
		string[] array = text2.Split(commaSpace, 10, StringSplitOptions.None);
		string valueToEncode = "";
		string urlAttributeToEncode = "";
		if (array != null && array.Length == 2)
		{
			urlAttributeToEncode = array[0];
			valueToEncode = array[1];
		}
		string text4 = "";
		text4 = ((!text3.EndsWith("1")) ? (SPUtility.ContextImagesRoot + "sts_list_tasks16.gif") : (SPUtility.ContextImagesRoot + "folder.gif"));
		Write("<tr");
		if (alternate)
		{
			Write(" class=\"ms-alternating\"");
		}
		Write(">");
		Write("<td  align=\"left\" class=\"ms-vb-icon\">");
		WriteBeginAnchor();
		Write("href=\"");
		Write(SPHttpUtility.HtmlUrlAttributeEncode(GetDisplayFormUrlForId(itemId, listId, webId)));
		Write("\">");
		Write("<img border=\"0\" src=\"");
		Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(text4, allowHashParameter: true)));
		Write("\" alt=\"");
		Write(SPHttpUtility.HtmlEncode(text));
		Write("\" /></a></td>");
		WriteStartDefaultTextCellTag(nowrap: false);
		WriteBeginAnchor();
		Write("href=\"");
		Write(SPHttpUtility.HtmlUrlAttributeEncode(GetDisplayFormUrlForId(itemId, listId, webId)));
		Write("\">");
		Write(SPHttpUtility.HtmlEncode(text));
		Write("</a></td>");
		if (DisplayItemLinkColumn)
		{
			WriteStartDefaultTextCellTag(nowrap: false);
			WriteBeginAnchor();
			Write("href=\"");
			Write(SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode));
			Write("\">");
			Write(SPHttpUtility.HtmlEncode(valueToEncode));
			Write("</a></td>");
		}
		WriteStartDefaultTextCellTag(nowrap: true);
		Write(SPHttpUtility.HtmlEncode(GetLocaleSensitiveDate(dt)));
		Write("</td>");
		Write("</tr>");
		return true;
	}

	protected override SortedList GetEligibleItems()
	{
		SPSiteDataQuery sPSiteDataQuery = new SPSiteDataQuery();
		string text = "<Where><Eq><FieldRef ID=\"" + SPBuiltInFieldId.AssignedTo.ToString("B") + "\" LookupId=\"TRUE\"/>";
		text = text + "<Value Type=\"Integer\">" + base.UserId + "</Value></Eq></Where>";
		string text2 = "<OrderBy><FieldRef ID=\"" + SPBuiltInFieldId.TaskDueDate.ToString("B") + "\"/></OrderBy>";
		sPSiteDataQuery.Query = text + text2;
		sPSiteDataQuery.Lists = "<Lists ServerTemplate=\"107\"/>";
		sPSiteDataQuery.ViewFields = "<FieldRef ID=\"" + SPBuiltInFieldId.Title.ToString("B") + "\"/>";
		sPSiteDataQuery.ViewFields = sPSiteDataQuery.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.TaskDueDate.ToString("B") + "\" Nullable=\"TRUE\"/>";
		sPSiteDataQuery.ViewFields = sPSiteDataQuery.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.Completed.ToString("B") + "\" Nullable=\"TRUE\"/>";
		sPSiteDataQuery.ViewFields = sPSiteDataQuery.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.PercentComplete.ToString("B") + "\" Nullable=\"TRUE\"/>";
		sPSiteDataQuery.ViewFields = sPSiteDataQuery.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.TaskStatus.ToString("B") + "\" Nullable=\"TRUE\"/>";
		sPSiteDataQuery.ViewFields = sPSiteDataQuery.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.WorkflowLink.ToString("B") + "\" Nullable=\"TRUE\" Type=\"URL\"/>";
		sPSiteDataQuery.ViewFields = sPSiteDataQuery.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.FileRef.ToString("B") + "\"/>";
		sPSiteDataQuery.ViewFields = sPSiteDataQuery.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.ID.ToString("B") + "\"/>";
		sPSiteDataQuery.ViewFields = sPSiteDataQuery.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.FSObjType.ToString("B") + "\"/>";
		SetQueryFromProps(sPSiteDataQuery);
		DataTable dataTable = RunQuery(sPSiteDataQuery);
		SortedList sortedList = new SortedList();
		string localizedString = SPUtility.GetLocalizedString("$Resources:core,Tasks_Completed;", "core", base.Web.Language);
		int num = 0;
		foreach (DataRow row in dataTable.Rows)
		{
			string text3 = (string)row[SPBuiltInFieldId.Completed.ToString("B")];
			string text4 = (string)row[SPBuiltInFieldId.PercentComplete.ToString("B")];
			string text5 = (string)row[SPBuiltInFieldId.TaskStatus.ToString("B")];
			if (text3 != "1" && text4 != null && !text4.StartsWith("1.0", ignoreCase: true, CultureInfo.InvariantCulture) && localizedString != text5)
			{
				sortedList.Add(num++, row);
			}
		}
		return sortedList;
	}

	public bool ShouldSerializeDisplayItemLinkColumn()
	{
		return true;
	}

	protected override SortedList GetDesignTimeItems()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(SPBuiltInFieldId.Title.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.TaskDueDate.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.Completed.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.PercentComplete.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.TaskStatus.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.WorkflowLink.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.FileRef.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.ID.ToString("B"));
		dataTable.Columns.Add(SPBuiltInFieldId.FSObjType.ToString("B"));
		dataTable.Columns.Add("ListId");
		dataTable.Columns.Add("WebId");
		DataRow dataRow = dataTable.Rows.Add();
		dataRow[SPBuiltInFieldId.Title.ToString("B")] = LoadResource("AggregationDesignTimeTitle");
		dataRow[SPBuiltInFieldId.TaskDueDate.ToString("B")] = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss", CultureInfo.InvariantCulture);
		dataRow[SPBuiltInFieldId.Completed.ToString("B")] = "0";
		dataRow[SPBuiltInFieldId.PercentComplete.ToString("B")] = "0.0";
		dataRow[SPBuiltInFieldId.TaskStatus.ToString("B")] = "";
		dataRow[SPBuiltInFieldId.WorkflowLink.ToString("B")] = "";
		dataRow[SPBuiltInFieldId.FileRef.ToString("B")] = LoadResource("AggregationDesignTimeFieldRef");
		dataRow[SPBuiltInFieldId.ID.ToString("B")] = Guid.NewGuid().ToString("B");
		dataRow[SPBuiltInFieldId.FSObjType.ToString("B")] = "0";
		dataRow["ListId"] = Guid.NewGuid().ToString();
		dataRow["WebId"] = Guid.NewGuid().ToString();
		SortedList sortedList = new SortedList();
		sortedList.Add("", dataRow);
		return sortedList;
	}
}
