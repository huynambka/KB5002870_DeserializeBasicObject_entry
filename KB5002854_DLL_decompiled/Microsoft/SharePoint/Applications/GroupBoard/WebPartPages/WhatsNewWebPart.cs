using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Guid("85C38277-470A-434f-B836-5E0FB4F4223C")]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/GBW/WhatsNew")]
public sealed class WhatsNewWebPart : WebPart, IDesignTimeHtmlProvider
{
	private abstract class QueryManager
	{
		protected SPWeb web;

		protected int numMax;

		protected int daysMax;

		protected List<QueryItem> configList = new List<QueryItem>();

		private Dictionary<string, Type> optionalFields = new Dictionary<string, Type>
		{
			{
				"URL",
				typeof(object)
			},
			{
				"IsCheckedoutToLocal",
				typeof(string)
			},
			{
				"CheckedOutUserId",
				typeof(object)
			}
		};

		private Dictionary<string, Type> presetFields = new Dictionary<string, Type>
		{
			{
				"Title",
				typeof(string)
			},
			{
				"FileRef",
				typeof(string)
			},
			{
				"ContentTypeId",
				typeof(string)
			},
			{
				"Modified",
				typeof(DateTime)
			},
			{
				"Created",
				typeof(DateTime)
			},
			{
				"Editor",
				typeof(object)
			},
			{
				"Author",
				typeof(object)
			},
			{
				"PermMask",
				typeof(string)
			}
		};

		internal bool HasListToQuery => configList.Count != 0;

		internal QueryManager(SPWeb web, int numMax, int daysMax)
		{
			this.web = web;
			this.numMax = numMax;
			this.daysMax = daysMax;
		}

		internal DataTable ExecuteQuery(bool splitCreatedUpdated)
		{
			SPTimeZone timeZone = SPContext.Current.RegionalSettings.TimeZone;
			DateTime dateTime = DateTime.UtcNow.AddDays(-daysMax);
			DataTable dataTable = CreateEmptyDataTable();
			if (web != null && web.CurrentUser == null && this is PersonalQueryManager)
			{
				return dataTable;
			}
			foreach (QueryItem config in configList)
			{
				if (config.lastItemModifiedDate < dateTime)
				{
					break;
				}
				if (config.itemCount != 0)
				{
					ExecuteListQuery(timeZone.UTCToLocalTime(dateTime), dataTable, config, splitCreatedUpdated);
					while (dataTable.Rows.Count > numMax)
					{
						dataTable.Rows.RemoveAt(numMax);
					}
					if (dataTable.Rows.Count == numMax)
					{
						dateTime = (DateTime)dataTable.Rows[numMax - 1]["Modified"];
					}
				}
			}
			return dataTable;
		}

		private void ExecuteListQuery(DateTime bottomTime, DataTable master, QueryItem target, bool splitCreatedUpdated)
		{
			SPList sPList = web.Lists[target.listId];
			SPQuery sPQuery = new SPQuery();
			sPQuery.Query = target.GetQueryString(bottomTime);
			sPQuery.ViewFields = target.GetFieldsString(presetFields.Keys);
			sPQuery.RowLimit = (uint)numMax;
			sPQuery.DatesInUtc = true;
			sPQuery.ViewAttributes = "Scope=\"Recursive\"";
			foreach (SPListItem item in sPList.GetItems(sPQuery))
			{
				DataRow dataRow = master.NewRow();
				foreach (string key in presetFields.Keys)
				{
					object obj = item.GetValue(key, bThrowException: false);
					if (obj is string value)
					{
						SPField fieldByInternalName = item.Fields.GetFieldByInternalName(key);
						if (fieldByInternalName.Type != SPFieldType.Text && fieldByInternalName.Type != SPFieldType.Note && !SPListItem.IsLookupToDocsField(fieldByInternalName.InternalName))
						{
							obj = fieldByInternalName.GetFieldValue(value);
						}
					}
					dataRow[key] = obj;
				}
				dataRow["ID"] = item.GetFieldValue("ID");
				dataRow["Title"] = item.DisplayName;
				if (sPList.BaseTemplate == SPListTemplateType.Links)
				{
					dataRow["URL"] = item.GetFieldValue("URL");
				}
				if (sPList.BaseType == SPBaseType.DocumentLibrary)
				{
					dataRow["CheckedOutUserId"] = item.GetFieldValue("CheckedOutUserId");
					dataRow["IsCheckedoutToLocal"] = item.GetFieldValue("IsCheckedoutToLocal");
				}
				dataRow["ListID"] = sPList.ID;
				dataRow["WebID"] = web.ID;
				if (splitCreatedUpdated)
				{
					DateTime dateTime = (DateTime)dataRow["Modified"];
					DateTime dateTime2 = (DateTime)dataRow["Created"];
					TimeSpan timeSpan = new TimeSpan(0, 0, 5);
					TimeSpan timeSpan2 = ((dateTime > dateTime2) ? (dateTime - dateTime2) : (dateTime2 - dateTime));
					if (timeSpan2 > timeSpan)
					{
						DataRow dataRow2 = master.NewRow();
						foreach (DataColumn column in master.Columns)
						{
							if (dataRow.Table.Columns.Contains(column.ColumnName))
							{
								dataRow2[column] = dataRow[column];
							}
						}
						dataRow2["Modified"] = dateTime2;
						dataRow2["Editor"] = dataRow["Author"];
						LocateAndPlaceRow(master, dataRow2);
					}
				}
				LocateAndPlaceRow(master, dataRow);
			}
		}

		private static void LocateAndPlaceRow(DataTable master, DataRow row)
		{
			bool flag = false;
			DateTime dateTime = (DateTime)row["Modified"];
			for (int i = 0; i < master.Rows.Count; i++)
			{
				DateTime dateTime2 = (DateTime)master.Rows[i]["Modified"];
				if (dateTime > dateTime2)
				{
					flag = true;
					master.Rows.InsertAt(row, i);
					break;
				}
				if (dateTime == dateTime2 && (Guid)master.Rows[i]["WebID"] == (Guid)row["WebID"] && (Guid)master.Rows[i]["ListID"] == (Guid)row["ListID"] && (int)master.Rows[i]["ID"] == (int)row["ID"])
				{
					return;
				}
			}
			if (!flag)
			{
				master.Rows.Add(row);
			}
		}

		private DataTable CreateEmptyDataTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.CurrentCulture;
			foreach (string key in presetFields.Keys)
			{
				dataTable.Columns.Add(key, presetFields[key]);
			}
			foreach (string key2 in optionalFields.Keys)
			{
				dataTable.Columns.Add(key2, optionalFields[key2]);
			}
			dataTable.Columns.Add("ID", typeof(int));
			dataTable.Columns.Add("ListID", typeof(Guid));
			dataTable.Columns.Add("WebID", typeof(Guid));
			return dataTable;
		}

		protected abstract bool VerifyTarget(QueryItem listInfo);

		protected void InitializeListInfos(WhatsNewTargetConfig config)
		{
			for (int i = 0; i < config.Count; i++)
			{
				SPList sPList = web.Lists[config.GetGuid(i)];
				QueryItem queryItem = new QueryItem();
				queryItem.listId = sPList.ID;
				queryItem.baseType = sPList.BaseType;
				queryItem.tempalteType = sPList.BaseTemplate;
				queryItem.lastItemModifiedDate = sPList.LastItemModifiedDate;
				queryItem.itemCount = sPList.ItemCount;
				queryItem.fieldName = config.GetField(i);
				if (!VerifyTarget(queryItem))
				{
					continue;
				}
				bool flag = false;
				for (int j = 0; j < configList.Count; j++)
				{
					if (configList[j].IsEqual(queryItem.listId, queryItem.fieldName))
					{
						flag = true;
						break;
					}
					if (configList[j].lastItemModifiedDate <= queryItem.lastItemModifiedDate)
					{
						configList.Insert(j, queryItem);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					configList.Add(queryItem);
				}
			}
		}
	}

	private sealed class SharedQueryManager : QueryManager
	{
		public SharedQueryManager(SPWeb web, WhatsNewTargetConfig config, int numMax, int daysMax)
			: base(web, numMax, daysMax)
		{
			InitializeListInfos(config);
		}

		protected override bool VerifyTarget(QueryItem listInfo)
		{
			return listInfo.fieldName == null;
		}
	}

	private sealed class PersonalQueryManager : QueryManager
	{
		public PersonalQueryManager(SPWeb web, WhatsNewTargetConfig config, int numMax, int daysMax)
			: base(web, numMax, daysMax)
		{
			InitializeListInfos(config);
		}

		protected override bool VerifyTarget(QueryItem listInfo)
		{
			return listInfo.fieldName != null;
		}
	}

	private sealed class QueryItem
	{
		private const string LISTID = "<List ID=\"{0}\"/>";

		private const string FIELDREF = "<FieldRef Name=\"{0}\" />";

		private const string ORDERBY = "<OrderBy><FieldRef Name=\"Modified\" Ascending=\"FALSE\"/></OrderBy>";

		private const string CONDITION_TYPE = "<Eq><FieldRef Name=\"FSObjType\"/><Value Type=\"Integer\">0</Value></Eq>";

		private const string CONDITION_USER = "<Or><Membership Type=\"CurrentUserGroups\"><FieldRef Name=\"{0}\"/></Membership>\r\n<Eq><FieldRef Name=\"{0}\"/><Value Type=\"Integer\"><UserID/></Value></Eq></Or>";

		private const string CONDITION_MODIFIED = "<Geq><FieldRef Name=\"Modified\"/><Value Type=\"DateTime\">{0}</Value></Geq>";

		internal Guid listId;

		internal string fieldName;

		internal DateTime lastItemModifiedDate;

		internal SPListTemplateType tempalteType;

		internal SPBaseType baseType;

		internal int itemCount;

		internal string GetQueryString(DateTime bottomTime)
		{
			string text = SPUtility.CreateISO8601DateTimeFromSystemDateTime(bottomTime);
			if (fieldName != null)
			{
				return "<Where><And><Eq><FieldRef Name=\"FSObjType\"/><Value Type=\"Integer\">0</Value></Eq><And>" + string.Format(CultureInfo.InvariantCulture, "<Or><Membership Type=\"CurrentUserGroups\"><FieldRef Name=\"{0}\"/></Membership>\r\n<Eq><FieldRef Name=\"{0}\"/><Value Type=\"Integer\"><UserID/></Value></Eq></Or>", new object[1] { fieldName }) + string.Format(CultureInfo.InvariantCulture, "<Geq><FieldRef Name=\"Modified\"/><Value Type=\"DateTime\">{0}</Value></Geq>", new object[1] { text }) + "</And></And></Where><OrderBy><FieldRef Name=\"Modified\" Ascending=\"FALSE\"/></OrderBy>";
			}
			return "<Where><And><Eq><FieldRef Name=\"FSObjType\"/><Value Type=\"Integer\">0</Value></Eq>" + string.Format(CultureInfo.InvariantCulture, "<Geq><FieldRef Name=\"Modified\"/><Value Type=\"DateTime\">{0}</Value></Geq>", new object[1] { text }) + "</And></Where><OrderBy><FieldRef Name=\"Modified\" Ascending=\"FALSE\"/></OrderBy>";
		}

		internal string GetFieldsString(IEnumerable<string> fields)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string field in fields)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" />", new object[1] { field }));
			}
			if (tempalteType == SPListTemplateType.Links)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" />", new object[1] { "URL" }));
			}
			if (baseType == SPBaseType.DocumentLibrary)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" />", new object[1] { "BaseName" }));
			}
			if (tempalteType == SPListTemplateType.DiscussionBoard)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" />", new object[1] { "DiscussionTitleLookup" }));
			}
			if (baseType == SPBaseType.DocumentLibrary)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" />", new object[1] { "CheckedOutUserId" }));
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" />", new object[1] { "IsCheckedoutToLocal" }));
			}
			return stringBuilder.ToString();
		}

		internal bool IsEqual(Guid target, string name)
		{
			if (listId == target)
			{
				return fieldName == name;
			}
			return false;
		}
	}

	private const int NUMITEMS_DEFAULT = 5;

	private const int NUMITEMS_MAX = 100;

	private const int NUMITEMS_MIN = 1;

	internal const string FLD_ID = "ID";

	internal const string FLD_PERMMASK = "PermMask";

	internal const string FLD_WEBID = "WebID";

	internal const string FLD_LISTID = "ListID";

	internal const string FLD_MODIFIED = "Modified";

	internal const string FLD_CREATED = "Created";

	internal const string FLD_EDITOR = "Editor";

	internal const string FLD_AUTHOR = "Author";

	internal const string FLD_URL = "URL";

	internal const string FLD_CONTID = "ContentTypeId";

	internal const string FLD_BASENAME = "BaseName";

	internal const string FLD_DISCUSSION_TITLE = "DiscussionTitleLookup";

	internal const string FLD_CHECKEDOUTUSERID = "CheckedOutUserId";

	internal const string FLD_ISCHECKEDOUTTOLOCAL = "IsCheckedoutToLocal";

	private const string DOCLIB_ONCLICK = "return DispEx(this,event,'{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')";

	private int maxItemsPerson = 5;

	private int maxItemsShared = 5;

	private int maxDaysRetrieve = 3;

	private readonly string templateCreated;

	private readonly string templateModified;

	[WebPartStorage(Storage.Personal)]
	[XmlElement(ElementName = "NumItemsPerson")]
	public int NumItemsPerson
	{
		get
		{
			return maxItemsPerson;
		}
		set
		{
			if (base.ShouldValidate && (value < 1 || value > 100))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyOverflowException"));
			}
			maxItemsPerson = value;
		}
	}

	[WebPartStorage(Storage.Personal)]
	[XmlElement(ElementName = "NumItemsShared")]
	public int NumItemsShared
	{
		get
		{
			return maxItemsShared;
		}
		set
		{
			if (base.ShouldValidate && (value < 1 || value > 100))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyOverflowException"));
			}
			maxItemsShared = value;
		}
	}

	[WebPartStorage(Storage.Personal)]
	[XmlElement(ElementName = "MaxDaysRetrieve")]
	public int MaxDaysRetrieve
	{
		get
		{
			return maxDaysRetrieve;
		}
		set
		{
			if (base.ShouldValidate && (value < 1 || value > 7))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyOverflowException"));
			}
			maxDaysRetrieve = value;
		}
	}

	[WebPartStorage(Storage.Personal)]
	[XmlElement(ElementName = "ShowDetails")]
	public bool ShowDetails { get; set; }

	[WebPartStorage(Storage.Personal)]
	[XmlElement(ElementName = "TargetConfig")]
	public string TargetConfig { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		return new ToolPart[2]
		{
			new WhatsNewToolPart(),
			new WebPartToolPart()
		};
	}

	public WhatsNewWebPart()
	{
		templateCreated = WebPartPageResource.GetString("WhatsNewTemplateCreated");
		templateModified = WebPartPageResource.GetString("WhatsNewTemplateModified");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		return RenderWebPartForDesign();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		WhatsNewTargetConfig whatsNewTargetConfig = new WhatsNewTargetConfig(base.Web, TargetConfig);
		if (whatsNewTargetConfig.Count == 0)
		{
			RenderNoConfig(writer);
			return;
		}
		writer.Write("<table cellspacing=\"0\" cellpadding=\"0\" border=\"0\" width=\"100%\">");
		using (SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer())
		{
			QueryManager queryManager = new PersonalQueryManager(base.Web, whatsNewTargetConfig, NumItemsPerson, MaxDaysRetrieve);
			if (queryManager.HasListToQuery)
			{
				RenderGroup(sPChunkedStringBuffer, queryManager.ExecuteQuery(ShowDetails), GetWebPartString("WhatsNewHeaderPersonal"));
				sPChunkedStringBuffer.Append("<tr><td colspan=\"2\"><img src=\"" + SPUtility.ContextImagesRoot + "blank.gif\" height=\"5\" width=\"1\"/></td></tr>");
			}
			queryManager = new SharedQueryManager(base.Web, whatsNewTargetConfig, NumItemsShared, MaxDaysRetrieve);
			if (queryManager.HasListToQuery)
			{
				RenderGroup(sPChunkedStringBuffer, queryManager.ExecuteQuery(ShowDetails), GetWebPartString("WhatsNewHeaderShared"));
			}
			writer.Write(sPChunkedStringBuffer.ToString());
		}
		writer.Write("</table>");
	}

	private void RenderNoConfig(HtmlTextWriter writer)
	{
		writer.Write("<table cellspacing=\"0\" cellpadding=\"0\" border=\"0\" width=\"100%\">");
		writer.Write("<tr><td class=\"ms-vb\">");
		if (base.DesignMode)
		{
			writer.WriteLine(GetWebPartString("WhatsNewDefaultMessageDesignMode"));
		}
		else if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
		{
			writer.WriteLine(SPHttpUtility.NoEncode(FrameworkClassesToolPart.CreateDefaultMessage(this, "WhatsNewDefaultMessage")));
		}
		writer.Write("</td></tr>");
		writer.Write("</table>");
	}

	private void RenderGroup(SPChunkedStringBuffer cb, DataTable tableResult, string headerTitle)
	{
		int length = cb.Length;
		try
		{
			cb.Append("<tr class=\"ms-viewheadertr\"><th colspan=\"2\" class=\"ms-vh2\">");
			cb.Append(headerTitle);
			cb.Append("</th></tr>");
			if (tableResult.Rows.Count == 0)
			{
				cb.Append("<tr><td colspan=\"2\" class=\"ms-vb\">" + GetResourceString("SMGenericEmptyMessage") + "</td></tr>");
				return;
			}
			foreach (DataRow row in tableResult.Rows)
			{
				WriteDataRow(cb, row);
			}
		}
		catch (Exception ex)
		{
			cb.SetLength(length);
			cb.Append("<tr><td colspan=\"2\">");
			cb.Append(GetWebPartString("GenericErrorText"));
			cb.Append("</td></tr><tr><td colspan=\"2\"><b>");
			cb.Append(SPHttpUtility.HtmlEncode(ex.Message));
			cb.Append("</b></td></tr>");
			string text = ex.Message + ex.StackTrace;
			if (ex.InnerException != null)
			{
				text = text + " Inner Exception: " + ex.InnerException.Message + ex.InnerException.StackTrace;
			}
			ULS.SendTraceTag(962880621u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text);
		}
	}

	private string GetDoclibDisplayScript(DataRow row, SPList list, string leafName)
	{
		string text = SPUtility.MapToControl(base.Web, leafName, string.Empty);
		string text2 = ((list.DefaultItemOpen == DefaultItemOpen.Browser) ? "1" : "0");
		string scriptLiteralToEncode = ((!(row["CheckedOutUserId"] is SPFieldLookupValue sPFieldLookupValue)) ? string.Empty : sPFieldLookupValue.LookupValue);
		string text3 = ((base.Web.CurrentUser != null) ? base.Web.CurrentUser.ID.ToString(CultureInfo.InvariantCulture) : string.Empty);
		string text4 = (list.ForceCheckout ? "1" : "0");
		return string.Format(CultureInfo.InvariantCulture, "return DispEx(this,event,'{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')", "TRUE", "FALSE", "FALSE", text, text2, text, string.Empty, string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode), text3, text4, (string)row["IsCheckedoutToLocal"], (string)row["PermMask"]);
	}

	private void WriteDataRow(SPChunkedStringBuffer cb, DataRow row)
	{
		SPList sPList = base.Web.Lists[(Guid)row["ListID"]];
		string text = null;
		string text2 = null;
		string text3 = null;
		string onclick = null;
		if (sPList.BaseType == SPBaseType.DocumentLibrary)
		{
			string text4 = (string)row["FileRef"];
			Utility.SplitUrl(text4, out var _, out var leafName);
			onclick = GetDoclibDisplayScript(row, sPList, leafName);
			text3 = base.Web.Site.MakeFullUrl(text4);
			text2 = leafName;
		}
		else if (sPList.BaseTemplate == SPListTemplateType.Links)
		{
			SPFieldUrlValue sPFieldUrlValue = (SPFieldUrlValue)row["URL"];
			text3 = sPFieldUrlValue.Url;
		}
		else
		{
			text3 = GetDispFormUrl(sPList.ID, (int)row["ID"]);
		}
		if (text2 == null)
		{
			text2 = (string)row["Title"];
		}
		SPFieldLookupValue sPFieldLookupValue;
		DateTime dateTime;
		if ((DateTime)row["Modified"] != (DateTime)row["Created"])
		{
			sPFieldLookupValue = (SPFieldLookupValue)row["Editor"];
			dateTime = (DateTime)row["Modified"];
			text = templateModified;
		}
		else
		{
			sPFieldLookupValue = (SPFieldLookupValue)row["Author"];
			dateTime = (DateTime)row["Created"];
			text = templateCreated;
		}
		string toolTipMessage = GetToolTipMessage(dateTime, sPFieldLookupValue.LookupValue, sPList.Title);
		string itemLinkHtmlNoEncode = GetItemLinkHtmlNoEncode(text3, onclick, toolTipMessage, SPHttpUtility.HtmlEncode(text2));
		cb.Append("<tr>");
		cb.Append("<td style=\"padding-bottom: 5px\" class=\"ms-vb\"><nobr>");
		cb.Append("<img src=\"" + SPUtility.ContextImagesRoot + "square.gif\"/>");
		cb.Append("&#160;");
		cb.Append("</nobr></td>");
		cb.Append("<td width=\"100%\" class=\"ms-vb\" style=\"padding-left:5px;padding-bottom:5px\">");
		if (ShowDetails)
		{
			cb.Append(string.Format(CultureInfo.InvariantCulture, text, FormatDate(dateTime), SPHttpUtility.HtmlEncode(sPList.Title), itemLinkHtmlNoEncode, GetPersonItem(sPFieldLookupValue)));
		}
		else
		{
			cb.Append(FormatDate(dateTime));
			cb.Append(" ");
			cb.Append(itemLinkHtmlNoEncode);
		}
		cb.Append("</td>");
		cb.Append("</tr>");
	}

	private string GetToolTipMessage(DateTime dateTimeUTC, string userName, string listName)
	{
		return SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, GetWebPartString("WhatsNewItemTooltip"), new object[3]
		{
			SPUtility.FormatDate(base.Web, dateTimeUTC, SPDateFormat.DateTime),
			userName,
			listName
		}));
	}

	private static string GetItemLinkHtmlNoEncode(string linkTarget, string onclick, string toolTip, string title)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<a href=\"");
		stringBuilder.Append(linkTarget);
		stringBuilder.Append("\" title=\"");
		stringBuilder.Append(toolTip);
		stringBuilder.Append("\"");
		if (onclick != null)
		{
			stringBuilder.AppendFormat(" onclick=\"{0}\"", onclick);
		}
		stringBuilder.Append(">");
		stringBuilder.Append(title);
		stringBuilder.Append("</a>");
		return stringBuilder.ToString();
	}

	private string GetDispFormUrl(Guid listid, int itemid)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPHttpUtility.UrlPathEncodeEx(base.Web.ServerRelativeUrl.TrimEnd('/'), allowHashParameter: true));
		stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(base.Web) + "/copyutil.aspx?Use=id");
		stringBuilder.Append("&Action=dispform&ItemId=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(itemid.ToString(CultureInfo.InvariantCulture)));
		stringBuilder.Append("&ListId=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(listid.ToString("B")));
		stringBuilder.Append("&InThisWeb=1");
		stringBuilder.Append("&Source=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPUtility.GetPageUrlPath(HttpContext.Current)));
		return stringBuilder.ToString();
	}

	private string GetPersonItem(SPFieldLookupValue person)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<nobr><span>");
		stringBuilder.Append("<a href=\"");
		stringBuilder.Append(base.Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(base.Web) + "/userdisp.aspx"));
		stringBuilder.Append("?id=");
		stringBuilder.Append(person.LookupId.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append("&Source=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPUtility.GetPageUrlPath(HttpContext.Current)));
		stringBuilder.Append("\">");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(person.LookupValue));
		stringBuilder.Append("</a>");
		stringBuilder.Append("<img border=\"0\" height=\"1\" width=\"3\" src=\"" + SPUtility.ContextImagesRoot + "blank.gif\"/>");
		stringBuilder.Append("</span></nobr>");
		return stringBuilder.ToString();
	}

	private string FormatDate(DateTime utcTime)
	{
		SPTimeZone timeZone = SPContext.Current.RegionalSettings.TimeZone;
		DateTime dateTime = timeZone.UTCToLocalTime(DateTime.UtcNow);
		DateTime dateTime2 = timeZone.UTCToLocalTime(utcTime);
		if (dateTime.Year == dateTime2.Year && dateTime.Month == dateTime2.Month && dateTime.Day == dateTime2.Day)
		{
			return SPHttpUtility.HtmlEncode(SPUtility.FormatDate(base.Web, utcTime, SPDateFormat.TimeOnly));
		}
		return SPHttpUtility.HtmlEncode(SPUtility.FormatDate(base.Web, utcTime, SPDateFormat.DateOnly));
	}

	private static string GetResourceString(string key)
	{
		return SPHttpUtility.HtmlEncode(SPResource.GetString(key));
	}

	private static string GetWebPartString(string key)
	{
		return SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(key));
	}
}
