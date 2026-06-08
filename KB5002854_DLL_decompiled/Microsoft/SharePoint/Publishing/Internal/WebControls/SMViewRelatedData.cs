using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SMViewRelatedData : DataAdapter
{
	private const string DefaultPage = "default.aspx";

	private const string UnAuthorizedLink = "Access Denied";

	private SPListItem currentItem;

	private SPFile currentFile;

	private SPWeb cultureWeb;

	private PublishingWeb currentArea;

	private SMDataSource smdatasrc;

	private string siteMgmtContext;

	private bool userootculture;

	internal bool UseRootWebCulture
	{
		get
		{
			return userootculture;
		}
		set
		{
			userootculture = value;
		}
	}

	public SMViewRelatedData(SMDataSource siteManagerDataSource)
	{
		smdatasrc = siteManagerDataSource;
		UseRootWebCulture = true;
	}

	public override int Fill(DataSet dataSet)
	{
		//IL_0160: Expected O, but got Unknown
		int num = 0;
		if (dataSet == null || (siteMgmtContext = smdatasrc.SiteMgmtContext) == null)
		{
			return num;
		}
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(siteMgmtContext);
		if (objectSerializer.Web == null)
		{
			ULS.SendTraceTag(828995952u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated Fill - Unexpected Null Parent Web Object");
			return num;
		}
		switch (objectSerializer.Type)
		{
		case "SPWeb":
		{
			SPFile val2 = null;
			if ((val2 = CommonUtilities.TryGetFileFromUrl(objectSerializer.Web.RootFolder.WelcomePage, objectSerializer.Web)) != null)
			{
				currentItem = val2.Item;
				currentFile = val2;
			}
			break;
		}
		case "Area":
		{
			SPFile val = null;
			currentArea = objectSerializer.Area;
			if ((val = CommonUtilities.TryGetFileFromUrl(currentArea.DefaultPageUrl, currentArea.Web)) != null)
			{
				currentItem = val.Item;
				currentFile = val;
			}
			break;
		}
		case "SPListItem":
			currentItem = objectSerializer.ListItem;
			currentFile = currentItem.File;
			break;
		case "SPFile":
			try
			{
				currentItem = objectSerializer.File.Item;
				currentFile = objectSerializer.File;
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				currentItem = null;
				currentFile = objectSerializer.File;
				ULS.SendTraceTag(913275188u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated Fill - currentItem is null because we have a file belonging to a Web.\n" + ((Exception)(object)ex2).Message);
			}
			catch (ArgumentException)
			{
				currentItem = null;
				currentFile = null;
			}
			break;
		}
		if (currentArea == null && currentItem == null && currentFile == null)
		{
			return num;
		}
		if (UseRootWebCulture)
		{
			cultureWeb = SPControl.GetContextWeb(HttpContext.Current);
		}
		else if (currentArea != null)
		{
			cultureWeb = currentArea.Web;
		}
		else if (currentItem != null)
		{
			cultureWeb = currentItem.ParentList.ParentWeb;
		}
		else
		{
			cultureWeb = currentFile.ParentFolder.ParentWeb;
		}
		DataTable dataTable = null;
		dataTable = CreateTable(dataSet);
		return checked(num + LoadRelatedItems(dataTable));
	}

	private DataTable CreateTable(DataSet dataSet)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = dataSet.Tables[smdatasrc.SiteMgmtContext];
		if (dataTable != null)
		{
			return dataTable;
		}
		if (smdatasrc.ColumnDefinitions == null)
		{
			ULS.SendTraceTag(947155769u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelatedData.CreateTable: Datasource Columndefinitions were null for context {0}", smdatasrc.SiteMgmtContext);
			throw new InvalidDataException(Resources.GetFormattedString("SmtnullDataError", "SMViewRelatedData.CreateTable", smdatasrc.SiteMgmtContext));
		}
		dataTable = new DataTable(smdatasrc.SiteMgmtContext);
		dataTable.Locale = cultureWeb.Locale;
		foreach (string columnName in smdatasrc.ColumnDefinitions.ColumnNames)
		{
			string internalName = smdatasrc.ColumnDefinitions.GetInternalName(columnName);
			SPFieldType columnType = smdatasrc.ColumnDefinitions.GetColumnType(columnName);
			Type dataType = SMDataSource.MapSPFieldTypeToSystemType(columnType);
			if (internalName.Equals("LastModified"))
			{
				dataType = Type.GetType("System.String");
			}
			DataColumn column = new DataColumn(internalName, dataType);
			dataTable.Columns.Add(column);
		}
		dataSet.Tables.Add(dataTable);
		return dataTable;
	}

	private int LoadRelatedItems(DataTable table)
	{
		int num = 0;
		CommonUtilities.ConfirmNotNull(table, "SMViewRelated Load Related Items- Unexpected Empty table");
		checked
		{
			num += LoadForwardLinks(table);
			num += LoadBackLinks(table);
			num += LoadPageVariations(table);
			return num + LoadAreaVariations(table);
		}
	}

	private int LoadForwardLinks(DataTable table)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Invalid comparison between Unknown and I4
		int num = 0;
		if (currentFile == null)
		{
			return num;
		}
		SPFile val = currentFile;
		CommonUtilities.ConfirmNotNull(table, "SMViewRelated Load Related Items- Unexpected Empty table");
		Hashtable hashtable = new Hashtable();
		ObjectSerializer objectSerializer = null;
		DataRow dataRow = null;
		string text = null;
		foreach (SPLink item in (SPBaseCollection)val.ForwardLinks)
		{
			SPLink val2 = item;
			if (string.IsNullOrEmpty(val2.Url))
			{
				ULS.SendTraceTag(879846709u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated Load Forward Links - unexpected Null Forward Link");
				continue;
			}
			text = (string.IsNullOrEmpty(val2.ServerRelativeUrl) ? val2.Url : val2.ServerRelativeUrl);
			if (text.IndexOf("~TemplatePageUrl", StringComparison.Ordinal) != -1)
			{
				ULS.SendTraceTag(959590512u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelatedData::LoadForwardLinks: TemplateUrlToken was found and ignored");
			}
			else if (text.IndexOf("/~masterurl", StringComparison.Ordinal) != -1)
			{
				ULS.SendTraceTag(959590513u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelatedData::LoadForwardLinks: master url token found and ignored");
			}
			else
			{
				if (hashtable.ContainsKey(text))
				{
					continue;
				}
				hashtable.Add(text, "true");
				objectSerializer = null;
				string relatedObject = GetRelatedObject(val2, out objectSerializer);
				if (relatedObject.Equals("Access Denied", StringComparison.Ordinal))
				{
					ULS.SendTraceTag(959590514u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated Load Forward Links - User has no Access to {0}", text);
					continue;
				}
				if (relatedObject == "SmtObjectTypeUnknown")
				{
					objectSerializer = null;
				}
				if (relatedObject == "SPListItem" && objectSerializer.ListItem.ParentList.Hidden && (int)objectSerializer.ListItem.ParentList.BaseTemplate != 116)
				{
					continue;
				}
				dataRow = table.NewRow();
				string category = (val2.IsBroken ? Resources.GetString("RelatedBrokenLink") : Resources.GetString("RelatedForwardLink"));
				if (FillTableRowCommonData(dataRow, objectSerializer, relatedObject, val2.Url, category))
				{
					if (val2.IsBroken && table.Columns.Contains("TypeImage"))
					{
						dataRow["TypeImage"] = "__SMTBROKEN";
					}
					table.Rows.Add(dataRow);
					num = checked(num + 1);
				}
			}
		}
		return num;
	}

	private int LoadBackLinks(DataTable table)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Invalid comparison between Unknown and I4
		int num = 0;
		if (currentFile == null)
		{
			return num;
		}
		SPFile val = currentFile;
		CommonUtilities.ConfirmNotNull(table, "SMViewRelated Load Related Items- Unexpected Empty table");
		CommonUtilities.ConfirmNotNull(currentFile, "SMViewRelated Load Related Items- Expecting Pivot Item");
		Hashtable hashtable = new Hashtable();
		ObjectSerializer objectSerializer = null;
		DataRow dataRow = null;
		string text = null;
		foreach (SPLink item in (SPBaseCollection)val.BackwardLinks)
		{
			SPLink val2 = item;
			if (string.IsNullOrEmpty(val2.Url))
			{
				ULS.SendTraceTag(879846710u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated Load Back Links - unexpected Null Back Link");
				continue;
			}
			text = (string.IsNullOrEmpty(val2.ServerRelativeUrl) ? val2.Url : val2.ServerRelativeUrl);
			if (hashtable.ContainsKey(text))
			{
				continue;
			}
			hashtable.Add(text, "true");
			objectSerializer = null;
			string relatedObject = GetRelatedObject(val2, out objectSerializer);
			if (relatedObject.Equals("Access Denied", StringComparison.Ordinal))
			{
				ULS.SendTraceTag(959590515u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated Load Back Links - User has no Access to {0}", val2.Url);
				continue;
			}
			if (objectSerializer == null)
			{
				ULS.SendTraceTag(947155809u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated Load Back Links - unexpected Null Back Link Object {0}", val2.Url);
			}
			else
			{
				if (!objectSerializer.DoesObjectExist)
				{
					ULS.SendTraceTag(947155810u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated Load Back Links - Back link object does not exist", val2.Url);
					continue;
				}
				if ((relatedObject != "SPFile" && relatedObject != "SPListItem") || (relatedObject == "SPListItem" && objectSerializer.ListItem.ParentList.Hidden && (int)objectSerializer.ListItem.ParentList.BaseTemplate != 116))
				{
					continue;
				}
			}
			dataRow = table.NewRow();
			if (FillTableRowCommonData(dataRow, objectSerializer, relatedObject, val2.Url, Resources.GetString("RelatedBackLink")))
			{
				table.Rows.Add(dataRow);
				num = checked(num + 1);
			}
		}
		return num;
	}

	private int LoadPageVariations(DataTable table)
	{
		//IL_017b: Expected O, but got Unknown
		int num = 0;
		if (currentItem == null)
		{
			return num;
		}
		PublishingPage publishingPage = null;
		CommonUtilities.ConfirmNotNull(table, "SMViewRelated Load Related Items- Unexpected Empty table");
		try
		{
			publishingPage = PublishingPage.GetPublishingPage(currentItem);
		}
		catch (ArgumentException)
		{
			return num;
		}
		try
		{
			if (publishingPage != null)
			{
				StringEnumerator enumerator = publishingPage.VariationPageUrls.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						ObjectSerializer objectSerializer = null;
						SPWeb webToClose = null;
						PublishingPage publishingPage2 = PublishingPage.GetPublishingPage(current, publishingPage.ListItem.Web.Site, out webToClose);
						if (publishingPage2 == null)
						{
							continue;
						}
						if (!((SPSecurableObject)publishingPage2.ListItem).DoesUserHavePermissions((SPBasePermissions)1))
						{
							ULS.SendTraceTag(959590516u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated Load Page Variations - User has no Access to {0}", current);
							continue;
						}
						objectSerializer = ObjectSerializer.GetObjectSerializer(publishingPage2.ListItem);
						DataRow dataRow = table.NewRow();
						string formattedString = Resources.GetFormattedString("Variation", (publishingPage2.PublishingWeb.Label != null) ? publishingPage2.PublishingWeb.Label.Title : string.Empty);
						if (FillTableRowCommonData(dataRow, objectSerializer, objectSerializer.Type, current, formattedString))
						{
							if (table.Columns.Contains("TypeImage"))
							{
								dataRow["TypeImage"] = "__SMTVARIANTPAGE";
							}
							table.Rows.Add(dataRow);
							num = checked(num + 1);
						}
						webToClose.Close();
					}
				}
				finally
				{
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(929459826u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated.LoadPageVariations - encountered: " + ((Exception)(object)ex3).Message);
		}
		return num;
	}

	private int LoadAreaVariations(DataTable table)
	{
		//IL_0159: Expected O, but got Unknown
		int num = 0;
		CommonUtilities.ConfirmNotNull(table, "SMViewRelated Load Related Items- Unexpected Empty table");
		if (currentArea == null)
		{
			return num;
		}
		try
		{
			StringEnumerator enumerator = currentArea.VariationPublishingWebUrls.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					ObjectSerializer objectSerializer = null;
					PublishingWeb publishingWeb = null;
					try
					{
						Uri url = new Uri(current);
						publishingWeb = PublishingWeb.GetPublishingWeb(url, currentArea.Web.Site);
						if (!((SPSecurableObject)publishingWeb.Web).DoesUserHavePermissions((SPBasePermissions)67108864))
						{
							ULS.SendTraceTag(959590517u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated Load Area Variations - User has no Access to {0}", current);
							continue;
						}
						objectSerializer = ObjectSerializer.GetObjectSerializer(publishingWeb);
						DataRow dataRow = table.NewRow();
						string formattedString = Resources.GetFormattedString("Variation", (publishingWeb.Label != null) ? publishingWeb.Label.Title : string.Empty);
						if (FillTableRowCommonData(dataRow, objectSerializer, "Area", current, formattedString))
						{
							if (table.Columns.Contains("TypeImage"))
							{
								dataRow["TypeImage"] = "__SMTVARIANTSITE";
							}
							table.Rows.Add(dataRow);
							num = checked(num + 1);
						}
					}
					catch (ArgumentException)
					{
					}
					finally
					{
						publishingWeb?.Close();
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(913799029u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated.LoadAreaVariations - encountered: " + ((Exception)(object)ex3).Message);
		}
		return num;
	}

	private static string GetRelatedObject(SPLink relatedLink, out ObjectSerializer relatedObject)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		SPSite val = null;
		SPSite val2 = SPContext.GetContext(HttpContext.Current).Site;
		relatedObject = null;
		SPWeb val3 = null;
		if (relatedLink == null)
		{
			return "SmtObjectTypeUnknown";
		}
		string url = relatedLink.Url;
		if (string.IsNullOrEmpty(url))
		{
			return "SmtObjectTypeUnknown";
		}
		try
		{
			val = new SPSite(url);
			if (val != null && !SPSite.Exists(new Uri(val.Url)))
			{
				return "SmtExternalObject";
			}
			if (string.Compare(val.ServerRelativeUrl, val2.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return "SmtExternalObject";
			}
			val3 = val.OpenWeb();
			if (val3 == null)
			{
				ULS.SendTraceTag(913275189u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated Load Related Items- Unable to find parent web of related link");
				return "SmtObjectTypeUnknown";
			}
			if (string.Compare(relatedLink.ServerRelativeUrl, val3.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (((SPSecurableObject)val3).DoesUserHavePermissions((SPBasePermissions)67108864))
				{
					relatedObject = ObjectSerializer.GetObjectSerializer(val3);
					return "SPWeb";
				}
				ULS.SendTraceTag(959590518u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMViewRelated GetRelatedObject - User has no Access to {0}", url);
				return "Access Denied";
			}
			bool catchAccessDeniedException = val.CatchAccessDeniedException;
			val.CatchAccessDeniedException = false;
			try
			{
				relatedObject = CommonUtilities.GetObjectSerializerFromUrlSwallowExceptions(url, val3);
			}
			catch (UnauthorizedAccessException)
			{
				return "Access Denied";
			}
			finally
			{
				val.CatchAccessDeniedException = catchAccessDeniedException;
			}
			if (relatedObject != null)
			{
				return relatedObject.Type;
			}
			return "SmtObjectTypeUnknown";
		}
		catch (FileNotFoundException)
		{
			return "SmtExternalObject";
		}
		catch (ArgumentException)
		{
			return "SmtObjectTypeUnknown";
		}
		catch (UriFormatException)
		{
			return "SmtObjectTypeUnknown";
		}
		catch (UnauthorizedAccessException)
		{
			return "Access Denied";
		}
		finally
		{
			if (val3 != null)
			{
				val3.Close();
			}
			if (val != null)
			{
				val.Close();
			}
		}
	}

	private bool FillTableRowCommonData(DataRow row, ObjectSerializer relatedObject, string typeofRelation, string linkUrl, string category)
	{
		CommonUtilities.ConfirmNotNull(row, "row");
		CommonUtilities.ConfirmNotNullOrEmpty(linkUrl, "linkUrl");
		CommonUtilities.ConfirmNotNullOrEmpty(category, "category");
		DateTime dateTime = DateTime.MinValue;
		string value = linkUrl;
		string value2 = string.Empty;
		string value3 = string.Empty;
		if (relatedObject != null)
		{
			value = relatedObject.Title;
			dateTime = relatedObject.TimeLastModified;
			if (!string.IsNullOrEmpty(relatedObject.Parent))
			{
				ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(relatedObject.Parent);
				value2 = objectSerializer.Id;
				value3 = ((!(objectSerializer.Type == "Area")) ? (objectSerializer.Web.Title + " > " + objectSerializer.Title) : objectSerializer.Title);
			}
		}
		string value4 = SPUtility.FormatDate(cultureWeb, dateTime, (SPDateFormat)0);
		foreach (string columnName in smdatasrc.ColumnDefinitions.ColumnNames)
		{
			string internalName = smdatasrc.ColumnDefinitions.GetInternalName(columnName);
			if (internalName.Equals("EncodedID"))
			{
				if (relatedObject != null)
				{
					row[internalName] = relatedObject.Id;
				}
				else
				{
					row[internalName] = linkUrl;
				}
			}
			else if (internalName.Equals("TypeImage"))
			{
				if (relatedObject != null)
				{
					row[internalName] = relatedObject.Id;
				}
				else if (typeofRelation == "SmtExternalObject")
				{
					row[internalName] = "External:" + linkUrl;
				}
				else
				{
					row[internalName] = string.Empty;
				}
			}
			else if (internalName.Equals("TypeId"))
			{
				row[internalName] = typeofRelation;
			}
			else if (internalName.Equals("Target"))
			{
				if (!string.IsNullOrEmpty(value3))
				{
					row[internalName] = value3;
				}
			}
			else if (internalName.Equals("ParentID"))
			{
				if (!string.IsNullOrEmpty(value2))
				{
					row[internalName] = value2;
				}
			}
			else if (internalName.Equals("Title"))
			{
				row[internalName] = value;
			}
			else if (internalName.Equals("LastModified"))
			{
				if (dateTime == DateTime.MinValue)
				{
					row[internalName] = DBNull.Value;
				}
				else
				{
					row[internalName] = value4;
				}
			}
			else if (internalName.Equals("Category"))
			{
				row[internalName] = category;
			}
			else if (internalName.Equals("CreatedBy") && relatedObject != null)
			{
				row[internalName] = relatedObject.CreatedBy;
			}
		}
		return true;
	}
}
