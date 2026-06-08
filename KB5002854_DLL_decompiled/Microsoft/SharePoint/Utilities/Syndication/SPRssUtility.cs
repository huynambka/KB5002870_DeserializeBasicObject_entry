using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Meetings;

namespace Microsoft.SharePoint.Utilities.Syndication;

internal class SPRssUtility
{
	private const string propertyPrefix = "vti_rss_";

	private Dictionary<Guid, Hashtable> m_ListPropertyBags = new Dictionary<Guid, Hashtable>();

	private Dictionary<Guid, Hashtable> m_WebPropertyBags = new Dictionary<Guid, Hashtable>();

	public void GenerateRssListFeed(SPList spList, Stream stream, int meetingInstanceId, SPView spView)
	{
		SPWeb parentWeb = spList.ParentWeb;
		string uriString = ListLink(spList);
		uint rowLimit = RssDefault.ItemLimit;
		if (GetListProperty(spList, "ItemLimit") is int)
		{
			int num = (int)GetListProperty(spList, "ItemLimit");
			if (num > 0)
			{
				rowLimit = (uint)num;
			}
		}
		uint num2 = RssDefault.DayLimit;
		if (GetListProperty(spList, "DayLimit") is int)
		{
			int num3 = (int)GetListProperty(spList, "DayLimit");
			if (num3 > 0)
			{
				num2 = (uint)num3;
			}
		}
		RssFeed rssFeed = new RssFeed();
		rssFeed.StyleSheetUrl = parentWeb.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(parentWeb) + "/RssXslt.aspx?List=" + spList.ID.ToString());
		RssChannel rssChannel = new RssChannel();
		rssChannel.Title = GetListProperty(spList, "ChannelTitle").ToString();
		rssChannel.Link = new Uri(uriString);
		rssChannel.Description = GetListProperty(spList, "ChannelDescription").ToString();
		rssChannel.Copyright = GetWebProperty(parentWeb, "Copyright").ToString();
		rssChannel.ManagingEditor = GetWebProperty(parentWeb, "ManagingEditor").ToString();
		rssChannel.WebMaster = GetWebProperty(parentWeb, "WebMaster").ToString();
		rssChannel.LastBuildDate = DateTime.UtcNow;
		rssChannel.Generator = RssDefault.Generator;
		rssChannel.Language = parentWeb.LanguageCulture.Name;
		string text = GetListProperty(spList, "ChannelImageUrl").ToString();
		try
		{
			rssChannel.Image = new RssImage();
			rssChannel.Image.Title = RssDefault.ListChannelTitle(parentWeb, spList);
			if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text = parentWeb.Site.MakeFullUrl(text);
			}
			rssChannel.Image.Url = text;
			rssChannel.Image.Link = new Uri(uriString);
		}
		catch (UriFormatException)
		{
		}
		if (string.IsNullOrEmpty(rssChannel.Title))
		{
			rssChannel.Title = RssDefault.ListChannelTitle(parentWeb, spList);
		}
		if (string.IsNullOrEmpty(rssChannel.Description))
		{
			rssChannel.Description = RssDefault.ListChannelDescription(parentWeb, spList);
		}
		if (GetWebProperty(parentWeb, "TimeToLive") is int)
		{
			rssChannel.TimeToLive = (int)GetWebProperty(parentWeb, "TimeToLive");
		}
		SPQuery sPQuery = new SPQuery();
		if (SPMeeting.IsMeetingWorkspaceWeb(parentWeb))
		{
			sPQuery.MeetingInstanceId = meetingInstanceId;
		}
		string text2 = "";
		if (spView != null)
		{
			sPQuery.Query = spView.Query;
			sPQuery.RowLimit = spView.RowLimit;
			if (!spView.Paged)
			{
				rssChannel.TreatAsList = true;
			}
		}
		else
		{
			DateTime dtValue = spList.LastItemModifiedDate.AddDays(-1 * num2);
			string text3 = SPUtility.CreateISO8601DateTimeFromSystemDateTime(dtValue);
			SPField fieldByInternalName = spList.Fields.GetFieldByInternalName("Modified", bThrowException: false);
			string text4 = "<OrderBy Override=\"TRUE\"";
			text4 = ((fieldByInternalName == null || !fieldByInternalName.Indexed) ? (text4 + " >\n<FieldRef Name=\"Modified\" Ascending=\"FALSE\"/>\n</OrderBy>\n") : (text4 + " UseIndexForOrderBy=\"TRUE\" />\n"));
			string text5 = text4;
			string text6 = "<Where><Geq><FieldRef Name=\"Modified\"/><Value Type=\"DateTime\">" + text3 + "</Value></Geq></Where>";
			if (spList.EnableModeration)
			{
				text2 = " ModerationType=\"HideUnapproved\"";
			}
			text5 += text6;
			sPQuery.Query = text5.ToString();
			sPQuery.RowLimit = rowLimit;
		}
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"" + text2;
		sPQuery.DatesInUtc = true;
		SPListItemCollection items = spList.GetItems(sPQuery);
		if (SPUtilityInternal.IsUserAuthenticated)
		{
			SQM.DpIncrementOne(SQMDP.DATAID_RSSHITSAUTH);
		}
		else
		{
			SQM.DpIncrementOne(SQMDP.DATAID_RSSHITSANON);
		}
		foreach (SPListItem item in items)
		{
			if (!spList.EnableModeration || item.ModerationInformation.Status == SPModerationStatusType.Approved)
			{
				RssItem rssItem = new RssItem();
				GetRssFields(rssItem, item);
				rssChannel.AddItem(rssItem);
			}
		}
		rssFeed.AddChannel(rssChannel);
		rssFeed.Write(stream);
	}

	private void GetRssFields(RssItem rssItem, SPListItem spListItem)
	{
		try
		{
			GetDefaultFields(rssItem, spListItem);
			GetEnclosure(rssItem, spListItem);
			GetOptionalFields(rssItem, spListItem);
		}
		catch (Exception)
		{
		}
	}

	private void GetDefaultFields(RssItem rssItem, SPListItem spListItem)
	{
		rssItem.Title = spListItem.DisplayName;
		string text = ItemLink(spListItem);
		if (!string.IsNullOrEmpty(text))
		{
			rssItem.Link = new Uri(text);
		}
		rssItem.Author = GetFieldText(spListItem, "Author");
		rssItem.PubDate = GetDateTimeField(spListItem, "Created");
		rssItem.Category = GetCategoryField(spListItem);
	}

	private string GetCategoryField(SPListItem item)
	{
		try
		{
			Guid postCategory = SPBuiltInFieldId.PostCategory;
			SPField fieldById = item.ParentList.Fields.GetFieldById(postCategory, bThrowException: false);
			if (fieldById != null)
			{
				string fieldValueAsText = fieldById.GetFieldValueAsText(item[postCategory]);
				if (!string.IsNullOrEmpty(fieldValueAsText))
				{
					return fieldValueAsText;
				}
			}
		}
		catch
		{
		}
		try
		{
			Guid category = SPBuiltInFieldId.Category;
			SPField fieldById2 = item.ParentList.Fields.GetFieldById(category, bThrowException: false);
			if (fieldById2 != null)
			{
				string fieldValueAsText2 = fieldById2.GetFieldValueAsText(item[category]);
				if (!string.IsNullOrEmpty(fieldValueAsText2))
				{
					return fieldValueAsText2;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private void GetEnclosure(RssItem rssItem, SPListItem spListItem)
	{
		SPList parentList = spListItem.ParentList;
		if (parentList.BaseType == SPBaseType.DocumentLibrary)
		{
			if (GetIntListProperty(spListItem.ParentList, "DocumentAsEnclosure") == 1)
			{
				SPFile file = spListItem.File;
				if (file != null)
				{
					RssEnclosure rssEnclosure = new RssEnclosure();
					rssEnclosure.Url = parentList.ParentWeb.Site.MakeFullUrl(file.ServerRelativeUrl);
					rssItem.Enclosure = rssEnclosure;
				}
			}
		}
		else
		{
			switch (parentList.BaseTemplate)
			{
			case SPListTemplateType.Events:
				GetTemplateEnclosure(rssItem, spListItem, "event.ics", "text/calendar");
				break;
			case SPListTemplateType.Contacts:
				GetTemplateEnclosure(rssItem, spListItem, "vcard.vcf", "text/x-vcard");
				break;
			}
		}
	}

	private void GetTemplateEnclosure(RssItem rssItem, SPListItem listItem, string templateFileName, string templateMimeType)
	{
		SPList parentList = listItem.ParentList;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPHttpUtility.UrlPathEncode(parentList.ParentWebUrl, allowHashParameter: true) + ((parentList.ParentWebUrl == "/") ? "" : "/") + "_vti_bin/owssvr.dll?CS=65001&Cmd=Display&CacheControl=1&List={");
		stringBuilder.Append(parentList.ID.ToString());
		stringBuilder.Append("}&ID=");
		stringBuilder.Append(listItem.ID.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append("&Using=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(parentList.RootFolderUrl));
		stringBuilder.Append("/");
		stringBuilder.Append(templateFileName);
		RssEnclosure rssEnclosure = new RssEnclosure();
		rssEnclosure.Url = stringBuilder.ToString();
		rssEnclosure.Type = templateMimeType;
		rssItem.Enclosure = rssEnclosure;
	}

	private void GetOptionalFields(RssItem rssItem, SPListItem spListItem)
	{
		SPList parentList = spListItem.ParentList;
		SPFieldCollection fields = parentList.Fields;
		SPView viewByDisplayName = parentList.Views.GetViewByDisplayName("RssView");
		StringCollection stringCollection;
		if (viewByDisplayName != null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(viewByDisplayName.SchemaXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			SPViewFieldCollection sPViewFieldCollection = new SPViewFieldCollection(viewByDisplayName, xmlDocument.DocumentElement);
			stringCollection = sPViewFieldCollection.ToStringCollection();
		}
		else
		{
			stringCollection = new StringCollection();
			foreach (SPField field in spListItem.ParentList.Fields)
			{
				if (CanIncludeInDescription(field) && !IsAutomaticallyMapped(field) && (field.Reorderable || (field is SPFieldLookup && (field as SPFieldLookup).IsDependentLookup)))
				{
					stringCollection.Add(field.InternalName);
				}
			}
		}
		string value = FormatAttachmentsField(spListItem);
		if (stringCollection.Count == 1 && string.IsNullOrEmpty(value))
		{
			rssItem.Description = GetDescriptionField(fields.GetFieldByInternalName(stringCollection[0]), spListItem, doFormat: false);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringEnumerator enumerator2 = stringCollection.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				string current = enumerator2.Current;
				SPField fieldByInternalName = fields.GetFieldByInternalName(current);
				stringBuilder.Append(GetDescriptionField(fieldByInternalName, spListItem, doFormat: true));
			}
		}
		finally
		{
			if (enumerator2 is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		stringBuilder.Append(value);
		rssItem.Description = stringBuilder.ToString();
	}

	private string FormatAttachmentsField(SPListItem spListItem)
	{
		string attachmentDetails = spListItem.GetAttachmentDetails();
		if (string.IsNullOrEmpty(attachmentDetails))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = (attachmentDetails.StartsWith(";#") ? 2 : 0);
		int num2;
		do
		{
			if (num > 2)
			{
				stringBuilder.Append("<br />");
			}
			num2 = attachmentDetails.IndexOf(";#", num);
			string text = ((num2 >= 0) ? attachmentDetails.Substring(num, num2 - num) : attachmentDetails.Substring(num));
			stringBuilder.Append("<a href=\"");
			stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(text));
			stringBuilder.Append("\">");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
			stringBuilder.Append("</a>");
			num = num2 + 2;
		}
		while (num2 > 0);
		return FormatDescription(SPResource.GetString("RssAttachmentsField"), stringBuilder.ToString());
	}

	private static bool IsSpecialIncludedField(SPField spField)
	{
		SPListTemplateType baseTemplate = spField.ParentList.BaseTemplate;
		if (baseTemplate == SPListTemplateType.Events)
		{
			if (!(spField.InternalName == "Title") && !(spField.InternalName == "EventDate") && !(spField.InternalName == "EndDate") && !(spField.InternalName == "Description"))
			{
				return spField.InternalName == "Location";
			}
			return true;
		}
		return spField.InternalName == "Title";
	}

	internal static bool CanIncludeInDescription(SPField spField)
	{
		if ((spField.Hidden || spField.ShowInDisplayForm == false) && !IsSpecialIncludedField(spField))
		{
			return false;
		}
		switch ((!(spField is SPFieldCalculated)) ? spField.Type : (spField as SPFieldCalculated).OutputType)
		{
		case SPFieldType.Invalid:
		case SPFieldType.Integer:
		case SPFieldType.Text:
		case SPFieldType.Note:
		case SPFieldType.DateTime:
		case SPFieldType.Choice:
		case SPFieldType.Lookup:
		case SPFieldType.Boolean:
		case SPFieldType.Number:
		case SPFieldType.Currency:
		case SPFieldType.URL:
		case SPFieldType.Guid:
		case SPFieldType.MultiChoice:
		case SPFieldType.GridChoice:
		case SPFieldType.User:
		case SPFieldType.Geolocation:
			return true;
		default:
			return false;
		}
	}

	private string GetDescriptionField(SPField spField, SPListItem spListItem, bool doFormat)
	{
		string result = string.Empty;
		string internalName = spField.InternalName;
		string title = spField.Title;
		string fieldText = GetFieldText(spListItem, internalName);
		if (!string.IsNullOrEmpty(fieldText))
		{
			result = ((!doFormat) ? fieldText : FormatDescription(title, fieldText));
		}
		return result;
	}

	private string GetFieldText(SPListItem item, string fieldName)
	{
		SPList parentList = item.ParentList;
		object obj = null;
		SPField fieldByInternalName;
		try
		{
			fieldByInternalName = parentList.Fields.GetFieldByInternalName(fieldName);
			obj = item[fieldName];
		}
		catch (ArgumentException)
		{
			return string.Empty;
		}
		if (obj == null)
		{
			return string.Empty;
		}
		switch (fieldByInternalName.Type)
		{
		case SPFieldType.Note:
		{
			string text = (string)obj;
			if ((int)GetListProperty(parentList, "LimitDescriptionLength") == 1)
			{
				text = SummarizeRichText(text, 256);
			}
			if ((fieldByInternalName as SPFieldMultiLineText).RichText)
			{
				return text;
			}
			return SPEncode.HtmlEncode(text);
		}
		case SPFieldType.User:
			if (obj is SPFieldUserValueCollection sPFieldUserValueCollection)
			{
				bool flag = true;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPFieldUserValue item2 in sPFieldUserValueCollection)
				{
					string userFieldValue = GetUserFieldValue(item2.ToString());
					if (!string.IsNullOrEmpty(userFieldValue))
					{
						if (!flag)
						{
							stringBuilder.Append("<br />");
						}
						flag = false;
						stringBuilder.Append(SPEncode.HtmlEncode(userFieldValue));
					}
				}
				return stringBuilder.ToString();
			}
			return SPEncode.HtmlEncode(GetUserFieldValue((string)obj));
		case SPFieldType.DateTime:
			return fieldByInternalName.GetFieldValueAsHtml((DateTime)obj);
		case SPFieldType.Lookup:
			obj = (fieldByInternalName as SPFieldLookup).ReformatFieldValue(obj);
			return fieldByInternalName.GetFieldValueAsHtml(obj);
		default:
			return fieldByInternalName.GetFieldValueAsHtml(obj);
		}
	}

	private static string GetUserFieldValue(string fieldText)
	{
		if (!string.IsNullOrEmpty(fieldText))
		{
			int num = fieldText.IndexOf(";#");
			if (num >= 0)
			{
				fieldText = fieldText.Substring(num + 2);
			}
		}
		return fieldText;
	}

	private static DateTime GetDateTimeField(SPListItem item, string fieldName)
	{
		DateTime result = DateTime.MinValue;
		try
		{
			result = (DateTime)item[fieldName];
		}
		catch (FormatException)
		{
		}
		return result;
	}

	private object GetWebProperty(SPWeb web, string key)
	{
		if (!m_WebPropertyBags.ContainsKey(web.ID))
		{
			m_WebPropertyBags[web.ID] = web.AllProperties;
		}
		object obj = m_WebPropertyBags[web.ID]["vti_rss_" + key];
		if (obj == null)
		{
			return GetWebDefault(web, key);
		}
		return obj;
	}

	internal static object GetWebDefault(SPWeb web, string key)
	{
		return key switch
		{
			"FeedFormat" => "Rss20", 
			"Copyright" => RssDefault.Copyright, 
			"ManagingEditor" => RssDefault.ManagingEditor, 
			"WebMaster" => RssDefault.WebMaster, 
			"TimeToLive" => RssDefault.TimeToLive, 
			"Contributors" => RssDefault.Contributors, 
			"ChannelTitle" => RssDefault.SiteChannelTitle(web), 
			"ChannelDescription" => RssDefault.SiteChannelDescription(web), 
			"ChannelImageUrl" => RssDefault.ImageUrl(web), 
			"MaxItems" => RssDefault.ItemLimit, 
			_ => null, 
		};
	}

	private object GetListProperty(SPList list, string key)
	{
		if (!m_ListPropertyBags.ContainsKey(list.ID))
		{
			m_ListPropertyBags[list.ID] = list.RootFolder.Properties;
		}
		object obj = m_ListPropertyBags[list.ID]["vti_rss_" + key];
		if (obj == null)
		{
			return GetListDefault(list, key);
		}
		return obj;
	}

	private int GetIntListProperty(SPList list, string key)
	{
		object listProperty = GetListProperty(list, key);
		if (listProperty is int)
		{
			return (int)listProperty;
		}
		return -1;
	}

	private static object GetListDefault(SPList list, string key)
	{
		return key switch
		{
			"LimitDescriptionLength" => 0, 
			"ChannelTitle" => RssDefault.ListChannelTitle(list.ParentWeb, list), 
			"ChannelDescription" => RssDefault.ListChannelDescription(list.ParentWeb, list), 
			"ChannelImageUrl" => RssDefault.ImageUrl(list.ParentWeb), 
			"ItemLimit" => RssDefault.ItemLimit, 
			"DayLimit" => RssDefault.DayLimit, 
			_ => null, 
		};
	}

	internal static string ListLink(SPList spList)
	{
		return spList.ParentWeb.Site.MakeFullUrl(spList.DefaultViewUrl);
	}

	internal string ItemLink(SPListItem spListItem)
	{
		SPList parentList = spListItem.ParentList;
		if ((parentList.BaseType == SPBaseType.DocumentLibrary && GetIntListProperty(spListItem.ParentList, "DocumentAsLink") == 1) || parentList.BaseTemplate == SPListTemplateType.WebPageLibrary)
		{
			SPFile file = spListItem.File;
			if (file != null)
			{
				return parentList.ParentWeb.Site.MakeFullUrl(file.ServerRelativeUrl);
			}
			return parentList.ParentWeb.Site.MakeFullUrl(parentList.ParentWeb.GetServerRelativeUrlFromUrl(spListItem.Url));
		}
		string serverRelativeUrl = parentList.Forms[PAGETYPE.PAGE_DISPLAYFORM].ServerRelativeUrl;
		StringBuilder stringBuilder = new StringBuilder(parentList.ParentWeb.Site.MakeFullUrl(serverRelativeUrl));
		stringBuilder.Append("?ID=");
		stringBuilder.Append(spListItem.ID.ToString(CultureInfo.InvariantCulture).ToUpper(CultureInfo.InvariantCulture));
		return stringBuilder.ToString();
	}

	internal static string FormatDescription(string title, string text)
	{
		return "<div><b>" + SPHttpUtility.HtmlEncode(title) + ":</b> " + text + "</div>\n";
	}

	private static string SummarizeRichText(string text, int numChars)
	{
		if (text.Length <= numChars)
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		bool flag = false;
		while (num < numChars || (num < text.Length && !flag && !char.IsWhiteSpace(text[num])))
		{
			flag = text[num] == '>';
			stringBuilder.Append(text[num++]);
		}
		stringBuilder.Append("...");
		return stringBuilder.ToString();
	}

	internal static bool IsAutomaticallyMapped(SPField spField)
	{
		switch (spField.InternalName)
		{
		case "Title":
		case "Editor":
		case "Modified":
			return true;
		default:
			return false;
		}
	}
}
