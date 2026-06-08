using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

public class ColumnDefaultsPage : LayoutsPageBase
{
	internal sealed class FieldNameComparer : IComparer
	{
		int IComparer.Compare(object x, object y)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			SPField val = (SPField)x;
			SPField val2 = (SPField)y;
			return string.Compare(val.Title, val2.Title, StringComparison.Ordinal);
		}
	}

	private const string InvalidDataErrorMessage = "<div style=\"color: #ff0022\">{0}</div>";

	protected Repeater rptrColumns;

	protected SPList currentList;

	protected string rootFolderUrl;

	protected string currentFolderUrl;

	protected string folderName;

	private IList<SPContentType> contentTypeOrder;

	private ArrayList fields;

	protected MetaDataNavTree TreeNav1;

	protected int currentFolderId;

	private StringBuilder stringBuilder = new StringBuilder(100);

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	protected IList<SPContentType> ContentTypeOrder
	{
		get
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected O, but got Unknown
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			if (contentTypeOrder == null)
			{
				IList<SPContentType> uniqueContentTypeOrder = currentList.RootFolder.UniqueContentTypeOrder;
				IList<SPContentType> list = ((uniqueContentTypeOrder == null) ? new List<SPContentType>() : new List<SPContentType>(uniqueContentTypeOrder));
				foreach (SPContentType item in (SPBaseCollection)currentList.ContentTypes)
				{
					SPContentType val = item;
					SPContentTypeId id = val.Id;
					SPContentTypeId parent = ((SPContentTypeId)(ref id)).Parent;
					if (parent == SPBuiltInContentTypeId.Folder || parent == SPBuiltInContentTypeId.UntypedDocument)
					{
						SPContentTypeId id2 = val.Id;
						if (!((SPContentTypeId)(ref id2)).IsChildOf(SPBuiltInContentTypeId.UntypedDocument))
						{
							continue;
						}
					}
					bool flag = false;
					if (uniqueContentTypeOrder != null)
					{
						foreach (SPContentType item2 in uniqueContentTypeOrder)
						{
							if (val.Id == item2.Id)
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						list.Add(val);
					}
				}
				contentTypeOrder = list;
			}
			return contentTypeOrder;
		}
	}

	internal List<string> GetBreakawayNodeUrls()
	{
		MetadataDefaults metadataDefaults = new MetadataDefaults(SPContext.Current.List);
		return new List<string>(from XmlNode node in metadataDefaults.DefaultsXml.DocumentElement.SelectNodes("/MetadataDefaults/a")
			select HttpUtility.UrlDecode(node.Attributes["href"].Value.ToUpperInvariant()));
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		TreeNav1.PerLocationPageInit(fShowNonFolderNodes: false, GetBreakawayNodeUrls);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ColumnDefaultsPage), "currUrl", "var currUrl = '" + SPEncode.ScriptEncode(SPContext.Current.Web.Url) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ColumnDefaultsPage), "currListId", "var currListId = '" + SPContext.Current.ListId.ToString() + "';\n");
		if (currentFolderId != 0)
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ColumnDefaultsPage), "currItemId", "var currItemId = '" + currentFolderId + "';\n");
		}
		else
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ColumnDefaultsPage), "currItemId", "var currItemId = '';\n");
		}
	}

	private Pair GetFieldDefaultSource(string url, SPField field, MetadataDefaults defaults)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Invalid comparison between Unknown and I4
		string internalName = field.InternalName;
		bool listDefault = false;
		string text;
		try
		{
			text = defaults.GetFieldDefault(url, internalName);
			if (text == null && !url.Equals(rootFolderUrl))
			{
				do
				{
					url = url.Substring(0, url.LastIndexOf('/'));
					text = defaults.GetFieldDefault(url, internalName);
				}
				while (!url.Equals(rootFolderUrl) && text == null);
			}
		}
		catch (InvalidDataException ex)
		{
			ex.Data["location"] = url;
			throw;
		}
		if (text == null)
		{
			text = field.DefaultValue;
			if (text == null)
			{
				text = "";
			}
			listDefault = true;
			url = (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "columndefaults_table_doclib");
		}
		else if (url == currentFolderUrl)
		{
			url = (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "columndefaults_table_thisfolder");
		}
		else
		{
			url = ListRelativeUrlFromServerRelativeUrl(url);
			if (string.IsNullOrEmpty(url))
			{
				url = (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "columndefaults_table_doclib");
			}
		}
		if ((int)field.Type == 8)
		{
			text = ((!(text == "0")) ? ((string)((TemplateControl)this).GetGlobalResourceObject("wss", "fld_yes")) : ((string)((TemplateControl)this).GetGlobalResourceObject("wss", "fld_no")));
		}
		if (!string.IsNullOrEmpty(text))
		{
			text = GetDefaultValueDisplayForm(text, field, listDefault);
		}
		return new Pair(text, url);
	}

	private static string GetDefaultValueDisplayForm(string value, SPField field, bool listDefault)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Invalid comparison between Unknown and I4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected I4, but got Unknown
		switch (field.TypeAsString)
		{
		case "TaxonomyFieldType":
		case "TaxonomyFieldTypeMulti":
		{
			TaxonomyField taxonomyField = field as TaxonomyField;
			if (field.TypeAsString == "TaxonomyField")
			{
				TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue(value, (SPField)(object)taxonomyField);
				return taxonomyFieldValue.Label;
			}
			TaxonomyFieldValueCollection taxonomyFieldValueCollection = new TaxonomyFieldValueCollection(value, (SPField)(object)taxonomyField);
			return ((SPField)taxonomyField).GetFieldValueAsText((object)taxonomyFieldValueCollection);
		}
		case "DateTime":
			if (string.Compare(value, "[Today]", StringComparison.OrdinalIgnoreCase) != 0)
			{
				SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
				DateTime dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(value);
				if (!listDefault)
				{
					SPTimeZone timeZone = regionalSettings.TimeZone;
					dateTime = timeZone.UTCToLocalTime(dateTime);
				}
				SPCalendarType val = ((SPFieldDateTime)field).CalendarType;
				if ((int)val == 0)
				{
					val = (SPCalendarType)regionalSettings.CalendarType;
				}
				DateTime dateTime2 = new DateTime(dateTime.Ticks);
				if ((int)val != 1)
				{
					value = SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime2);
					value = SPUtility.GregorianISOToIntlISODate(SPContext.Current.Web, value, (int)val);
					dateTime2 = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(value);
				}
				CultureInfo cultureInfo = new CultureInfo((int)regionalSettings.LocaleId);
				DateOptions val2 = new DateOptions(cultureInfo.LCID.ToString(CultureInfo.InvariantCulture), val, (string)null, (string)null, regionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), (string)null, (string)null);
				SimpleDate val3 = default(SimpleDate);
				((SimpleDate)(ref val3))._002Ector(dateTime2.Year, dateTime2.Month, dateTime2.Day);
				string shortDateString = val2.GetShortDateString(val3);
				return shortDateString + " " + dateTime.ToString(regionalSettings.Time24 ? val2.TimePattern24Hour : val2.TimePattern12Hour, cultureInfo);
			}
			return value;
		default:
			return value;
		}
	}

	private string ListRelativeUrlFromServerRelativeUrl(string folderUrl)
	{
		return folderUrl.Substring(rootFolderUrl.Length);
	}

	protected string GetUsedIn(SPField field)
	{
		if (!currentList.ContentTypesEnabled || field == null)
		{
			return string.Empty;
		}
		stringBuilder.Remove(0, stringBuilder.Length);
		foreach (SPContentType item in ContentTypeOrder)
		{
			if (item.FieldLinks[field.Id] != null)
			{
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(item.Name);
			}
		}
		return stringBuilder.ToString();
	}

	private void PopulateFieldList()
	{
		int count = ((SPBaseCollection)currentList.Fields).Count;
		fields = new ArrayList(count);
		int num = 0;
		SPField val = null;
		for (int i = 0; i < count; i++)
		{
			try
			{
				val = currentList.Fields[i];
				if (IsValidField(val))
				{
					fields.Add(val);
				}
				num++;
			}
			catch (SPException)
			{
				ULS.SendTraceTag(930691170u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Field index {0} of list {1} is invalid", i, currentList.Title);
			}
		}
		if (currentList.ContentTypesEnabled)
		{
			fields.Sort(new FieldNameComparer());
		}
	}

	private static bool IsValidField(SPField field)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected I4, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		if (field.ReadOnlyField || field.Hidden || field.ShowInListSettings == false || field.InternalName == "Title")
		{
			return false;
		}
		string typeAsString = field.TypeAsString;
		SPFieldType type = field.Type;
		switch ((int)type)
		{
		default:
			if ((int)type != 15)
			{
				break;
			}
			goto case 2;
		case 2:
		case 4:
		case 6:
		case 8:
		case 10:
			return true;
		case 0:
			if (typeAsString == "TaxonomyFieldType" || typeAsString == "TaxonomyFieldTypeMulti")
			{
				return true;
			}
			return false;
		case 9:
			if (field.Id != FieldId.RatingsCount)
			{
				return true;
			}
			return false;
		case 1:
		case 3:
		case 5:
		case 7:
			break;
		}
		return false;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		currentList = SPContext.Current.List;
		if (!(currentList is SPDocumentLibrary))
		{
			SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "columndefaults_page_notdoclib"));
		}
		PopulateFieldList();
		rootFolderUrl = currentList.RootFolder.ServerRelativeUrl;
		try
		{
			TreeNav1.PerLocationPageLoad();
		}
		catch (ArgumentOutOfRangeException arg)
		{
			ULS.SendTraceTag(19670553u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, $"Caught the ArgumentOutOfRangeException for OfficeMain:1589553. Continued to render the page. Full exception {arg}.");
		}
		SPFolder selectedFolderNode = TreeNav1.SelectedFolderNode;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			SPListItem item = selectedFolderNode.Item;
			if (item != null)
			{
				SPContentTypeId contentTypeId = item.ContentTypeId;
				if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.DocumentSet))
				{
					string name = item.ContentType.Name;
					SPUtility.TransferToErrorPage(string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "columndefaults_page_docsetblocked"), new object[1] { name }));
				}
			}
		}
		currentFolderId = ((selectedFolderNode.Item != null) ? ((SPItem)selectedFolderNode.Item).ID : 0);
		currentFolderUrl = selectedFolderNode.ServerRelativeUrl;
		folderName = selectedFolderNode.Name;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("FieldName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("FieldTitle", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Type", typeof(string)));
		dataTable.Columns.Add(new DataColumn("DefaultValue", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Source", typeof(string)));
		dataTable.Columns.Add(new DataColumn("UsedIn", typeof(string)));
		MetadataDefaults defaults = new MetadataDefaults(currentList);
		foreach (object field in fields)
		{
			SPField val = (SPField)((field is SPField) ? field : null);
			DataRow dataRow = dataTable.NewRow();
			dataRow["FieldName"] = SPHttpUtility.HtmlEncode(val.InternalName);
			dataRow["FieldTitle"] = SPHttpUtility.HtmlEncode(val.Title);
			dataRow["Type"] = SPHttpUtility.HtmlEncode(val.TypeDisplayName);
			try
			{
				Pair fieldDefaultSource = GetFieldDefaultSource(currentFolderUrl, val, defaults);
				dataRow["DefaultValue"] = SPHttpUtility.HtmlEncode((string)fieldDefaultSource.First);
				dataRow["Source"] = SPHttpUtility.HtmlEncode((string)fieldDefaultSource.Second);
			}
			catch (InvalidDataException ex)
			{
				dataRow["DefaultValue"] = string.Format(CultureInfo.InvariantCulture, "<div style=\"color: #ff0022\">{0}</div>", new object[1] { (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "columndefaults_table_invalidfieldvalue") });
				dataRow["Source"] = SPHttpUtility.HtmlEncode((string)ex.Data["location"]);
			}
			dataRow["UsedIn"] = SPHttpUtility.HtmlEncode(GetUsedIn(val));
			dataTable.Rows.Add(dataRow);
		}
		rptrColumns.DataSource = dataTable;
		rptrColumns.DataBind();
	}
}
