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

namespace Microsoft.SharePoint.Utilities.Syndication
{
	// Token: 0x020020C8 RID: 8392
	internal class SPRssUtility
	{
		// Token: 0x0601498E RID: 84366 RVA: 0x007F7120 File Offset: 0x007F5320
		public void GenerateRssListFeed(SPList spList, Stream stream, int meetingInstanceId, SPView spView)
		{
			SPWeb parentWeb = spList.ParentWeb;
			string text = SPRssUtility.ListLink(spList);
			uint num = RssDefault.ItemLimit;
			if (this.GetListProperty(spList, "ItemLimit") is int)
			{
				int num2 = (int)this.GetListProperty(spList, "ItemLimit");
				if (num2 > 0)
				{
					num = (uint)num2;
				}
			}
			uint num3 = RssDefault.DayLimit;
			if (this.GetListProperty(spList, "DayLimit") is int)
			{
				int num4 = (int)this.GetListProperty(spList, "DayLimit");
				if (num4 > 0)
				{
					num3 = (uint)num4;
				}
			}
			RssFeed rssFeed = new RssFeed();
			rssFeed.StyleSheetUrl = parentWeb.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(parentWeb) + "/RssXslt.aspx?List=" + spList.ID.ToString());
			RssChannel rssChannel = new RssChannel();
			rssChannel.Title = this.GetListProperty(spList, "ChannelTitle").ToString();
			rssChannel.Link = new Uri(text);
			rssChannel.Description = this.GetListProperty(spList, "ChannelDescription").ToString();
			rssChannel.Copyright = this.GetWebProperty(parentWeb, "Copyright").ToString();
			rssChannel.ManagingEditor = this.GetWebProperty(parentWeb, "ManagingEditor").ToString();
			rssChannel.WebMaster = this.GetWebProperty(parentWeb, "WebMaster").ToString();
			rssChannel.LastBuildDate = DateTime.UtcNow;
			rssChannel.Generator = RssDefault.Generator;
			rssChannel.Language = parentWeb.LanguageCulture.Name;
			string text2 = this.GetListProperty(spList, "ChannelImageUrl").ToString();
			try
			{
				rssChannel.Image = new RssImage();
				rssChannel.Image.Title = RssDefault.ListChannelTitle(parentWeb, spList);
				if (text2.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text2 = parentWeb.Site.MakeFullUrl(text2);
				}
				rssChannel.Image.Url = text2;
				rssChannel.Image.Link = new Uri(text);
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
			if (this.GetWebProperty(parentWeb, "TimeToLive") is int)
			{
				rssChannel.TimeToLive = (int)this.GetWebProperty(parentWeb, "TimeToLive");
			}
			SPQuery spquery = new SPQuery();
			if (SPMeeting.IsMeetingWorkspaceWeb(parentWeb))
			{
				spquery.MeetingInstanceId = meetingInstanceId;
			}
			string text3 = "";
			if (spView != null)
			{
				spquery.Query = spView.Query;
				spquery.RowLimit = spView.RowLimit;
				if (!spView.Paged)
				{
					rssChannel.TreatAsList = true;
				}
			}
			else
			{
				DateTime dateTime = spList.LastItemModifiedDate.AddDays((double)(ulong.MaxValue * (ulong)num3));
				string text4 = SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime);
				SPField fieldByInternalName = spList.Fields.GetFieldByInternalName("Modified", false);
				string text5 = "<OrderBy Override=\"TRUE\"";
				if (fieldByInternalName != null && fieldByInternalName.Indexed)
				{
					text5 += " UseIndexForOrderBy=\"TRUE\" />\n";
				}
				else
				{
					text5 += " >\n<FieldRef Name=\"Modified\" Ascending=\"FALSE\"/>\n</OrderBy>\n";
				}
				string text6 = text5;
				string text7 = "<Where><Geq><FieldRef Name=\"Modified\"/><Value Type=\"DateTime\">" + text4 + "</Value></Geq></Where>";
				if (spList.EnableModeration)
				{
					text3 = " ModerationType=\"HideUnapproved\"";
				}
				text6 += text7;
				spquery.Query = text6.ToString();
				spquery.RowLimit = num;
			}
			spquery.ViewAttributes = "Scope=\"RecursiveAll\"" + text3;
			spquery.DatesInUtc = true;
			SPListItemCollection items = spList.GetItems(spquery);
			if (SPUtilityInternal.IsUserAuthenticated)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_RSSHITSAUTH);
			}
			else
			{
				SQM.DpIncrementOne(SQMDP.DATAID_RSSHITSANON);
			}
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (!spList.EnableModeration || splistItem.ModerationInformation.Status == SPModerationStatusType.Approved)
				{
					RssItem rssItem = new RssItem();
					this.GetRssFields(rssItem, splistItem);
					rssChannel.AddItem(rssItem);
				}
			}
			rssFeed.AddChannel(rssChannel);
			rssFeed.Write(stream);
		}

		// Token: 0x0601498F RID: 84367 RVA: 0x007F7548 File Offset: 0x007F5748
		private void GetRssFields(RssItem rssItem, SPListItem spListItem)
		{
			try
			{
				this.GetDefaultFields(rssItem, spListItem);
				this.GetEnclosure(rssItem, spListItem);
				this.GetOptionalFields(rssItem, spListItem);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06014990 RID: 84368 RVA: 0x007F7584 File Offset: 0x007F5784
		private void GetDefaultFields(RssItem rssItem, SPListItem spListItem)
		{
			rssItem.Title = spListItem.DisplayName;
			string text = this.ItemLink(spListItem);
			if (!string.IsNullOrEmpty(text))
			{
				rssItem.Link = new Uri(text);
			}
			rssItem.Author = this.GetFieldText(spListItem, "Author");
			rssItem.PubDate = SPRssUtility.GetDateTimeField(spListItem, "Created");
			rssItem.Category = this.GetCategoryField(spListItem);
		}

		// Token: 0x06014991 RID: 84369 RVA: 0x007F75EC File Offset: 0x007F57EC
		private string GetCategoryField(SPListItem item)
		{
			try
			{
				Guid postCategory = SPBuiltInFieldId.PostCategory;
				SPField fieldById = item.ParentList.Fields.GetFieldById(postCategory, false);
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
				SPField fieldById2 = item.ParentList.Fields.GetFieldById(category, false);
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

		// Token: 0x06014992 RID: 84370 RVA: 0x007F7698 File Offset: 0x007F5898
		private void GetEnclosure(RssItem rssItem, SPListItem spListItem)
		{
			SPList parentList = spListItem.ParentList;
			if (parentList.BaseType == SPBaseType.DocumentLibrary)
			{
				if (this.GetIntListProperty(spListItem.ParentList, "DocumentAsEnclosure") == 1)
				{
					SPFile file = spListItem.File;
					if (file != null)
					{
						rssItem.Enclosure = new RssEnclosure
						{
							Url = parentList.ParentWeb.Site.MakeFullUrl(file.ServerRelativeUrl)
						};
						return;
					}
				}
			}
			else
			{
				switch (parentList.BaseTemplate)
				{
				case SPListTemplateType.Contacts:
					this.GetTemplateEnclosure(rssItem, spListItem, "vcard.vcf", "text/x-vcard");
					break;
				case SPListTemplateType.Events:
					this.GetTemplateEnclosure(rssItem, spListItem, "event.ics", "text/calendar");
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x06014993 RID: 84371 RVA: 0x007F773C File Offset: 0x007F593C
		private void GetTemplateEnclosure(RssItem rssItem, SPListItem listItem, string templateFileName, string templateMimeType)
		{
			SPList parentList = listItem.ParentList;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPHttpUtility.UrlPathEncode(parentList.ParentWebUrl, true) + ((parentList.ParentWebUrl == "/") ? "" : "/") + "_vti_bin/owssvr.dll?CS=65001&Cmd=Display&CacheControl=1&List={");
			stringBuilder.Append(parentList.ID.ToString());
			stringBuilder.Append("}&ID=");
			stringBuilder.Append(listItem.ID.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append("&Using=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(parentList.RootFolderUrl));
			stringBuilder.Append("/");
			stringBuilder.Append(templateFileName);
			rssItem.Enclosure = new RssEnclosure
			{
				Url = stringBuilder.ToString(),
				Type = templateMimeType
			};
		}

		// Token: 0x06014994 RID: 84372 RVA: 0x007F7828 File Offset: 0x007F5A28
		private void GetOptionalFields(RssItem rssItem, SPListItem spListItem)
		{
			SPList parentList = spListItem.ParentList;
			SPFieldCollection fields = parentList.Fields;
			SPView viewByDisplayName = parentList.Views.GetViewByDisplayName("RssView", false);
			StringCollection stringCollection;
			if (viewByDisplayName != null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(viewByDisplayName.SchemaXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				SPViewFieldCollection spviewFieldCollection = new SPViewFieldCollection(viewByDisplayName, xmlDocument.DocumentElement);
				stringCollection = spviewFieldCollection.ToStringCollection();
			}
			else
			{
				stringCollection = new StringCollection();
				foreach (object obj in spListItem.ParentList.Fields)
				{
					SPField spfield = (SPField)obj;
					if (SPRssUtility.CanIncludeInDescription(spfield) && !SPRssUtility.IsAutomaticallyMapped(spfield) && (spfield.Reorderable || (spfield is SPFieldLookup && (spfield as SPFieldLookup).IsDependentLookup)))
					{
						stringCollection.Add(spfield.InternalName);
					}
				}
			}
			string text = this.FormatAttachmentsField(spListItem);
			if (stringCollection.Count == 1 && string.IsNullOrEmpty(text))
			{
				rssItem.Description = this.GetDescriptionField(fields.GetFieldByInternalName(stringCollection[0]), spListItem, false);
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text2 in stringCollection)
			{
				SPField fieldByInternalName = fields.GetFieldByInternalName(text2);
				stringBuilder.Append(this.GetDescriptionField(fieldByInternalName, spListItem, true));
			}
			stringBuilder.Append(text);
			rssItem.Description = stringBuilder.ToString();
		}

		// Token: 0x06014995 RID: 84373 RVA: 0x007F7A00 File Offset: 0x007F5C00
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
				string text;
				if (num2 < 0)
				{
					text = attachmentDetails.Substring(num);
				}
				else
				{
					text = attachmentDetails.Substring(num, num2 - num);
				}
				stringBuilder.Append("<a href=\"");
				stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(text));
				stringBuilder.Append("\">");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
				stringBuilder.Append("</a>");
				num = num2 + 2;
			}
			while (num2 > 0);
			return SPRssUtility.FormatDescription(SPResource.GetString("RssAttachmentsField", new object[0]), stringBuilder.ToString());
		}

		// Token: 0x06014996 RID: 84374 RVA: 0x007F7AD8 File Offset: 0x007F5CD8
		private static bool IsSpecialIncludedField(SPField spField)
		{
			SPListTemplateType baseTemplate = spField.ParentList.BaseTemplate;
			if (baseTemplate == SPListTemplateType.Events)
			{
				return spField.InternalName == "Title" || spField.InternalName == "EventDate" || spField.InternalName == "EndDate" || spField.InternalName == "Description" || spField.InternalName == "Location";
			}
			return spField.InternalName == "Title";
		}

		// Token: 0x06014997 RID: 84375 RVA: 0x007F7B64 File Offset: 0x007F5D64
		internal static bool CanIncludeInDescription(SPField spField)
		{
			if ((spField.Hidden || spField.ShowInDisplayForm == false) && !SPRssUtility.IsSpecialIncludedField(spField))
			{
				return false;
			}
			SPFieldType spfieldType;
			if (spField is SPFieldCalculated)
			{
				spfieldType = (spField as SPFieldCalculated).OutputType;
			}
			else
			{
				spfieldType = spField.Type;
			}
			SPFieldType spfieldType2 = spfieldType;
			switch (spfieldType2)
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
				break;
			case SPFieldType.Counter:
			case SPFieldType.Computed:
			case SPFieldType.Threading:
			case SPFieldType.Calculated:
			case SPFieldType.File:
			case SPFieldType.Attachments:
				return false;
			default:
				if (spfieldType2 != SPFieldType.Geolocation)
				{
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x06014998 RID: 84376 RVA: 0x007F7C20 File Offset: 0x007F5E20
		private string GetDescriptionField(SPField spField, SPListItem spListItem, bool doFormat)
		{
			string text = string.Empty;
			string internalName = spField.InternalName;
			string title = spField.Title;
			string fieldText = this.GetFieldText(spListItem, internalName);
			if (!string.IsNullOrEmpty(fieldText))
			{
				if (doFormat)
				{
					text = SPRssUtility.FormatDescription(title, fieldText);
				}
				else
				{
					text = fieldText;
				}
			}
			return text;
		}

		// Token: 0x06014999 RID: 84377 RVA: 0x007F7C64 File Offset: 0x007F5E64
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
			SPFieldType type = fieldByInternalName.Type;
			switch (type)
			{
			case SPFieldType.Note:
			{
				string text = (string)obj;
				if ((int)this.GetListProperty(parentList, "LimitDescriptionLength") == 1)
				{
					text = SPRssUtility.SummarizeRichText(text, 256);
				}
				if ((fieldByInternalName as SPFieldMultiLineText).RichText)
				{
					return text;
				}
				return SPEncode.HtmlEncode(text);
			}
			case SPFieldType.DateTime:
				return fieldByInternalName.GetFieldValueAsHtml((DateTime)obj);
			case SPFieldType.Counter:
			case SPFieldType.Choice:
				break;
			case SPFieldType.Lookup:
				obj = (fieldByInternalName as SPFieldLookup).ReformatFieldValue(obj);
				return fieldByInternalName.GetFieldValueAsHtml(obj);
			default:
				if (type == SPFieldType.User)
				{
					SPFieldUserValueCollection spfieldUserValueCollection = obj as SPFieldUserValueCollection;
					if (spfieldUserValueCollection != null)
					{
						bool flag = true;
						StringBuilder stringBuilder = new StringBuilder();
						foreach (SPFieldUserValue spfieldUserValue in spfieldUserValueCollection)
						{
							string userFieldValue = SPRssUtility.GetUserFieldValue(spfieldUserValue.ToString());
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
					return SPEncode.HtmlEncode(SPRssUtility.GetUserFieldValue((string)obj));
				}
				break;
			}
			return fieldByInternalName.GetFieldValueAsHtml(obj);
		}

		// Token: 0x0601499A RID: 84378 RVA: 0x007F7DF8 File Offset: 0x007F5FF8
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

		// Token: 0x0601499B RID: 84379 RVA: 0x007F7E2C File Offset: 0x007F602C
		private static DateTime GetDateTimeField(SPListItem item, string fieldName)
		{
			DateTime dateTime = DateTime.MinValue;
			try
			{
				dateTime = (DateTime)item[fieldName];
			}
			catch (FormatException)
			{
			}
			return dateTime;
		}

		// Token: 0x0601499C RID: 84380 RVA: 0x007F7E64 File Offset: 0x007F6064
		private object GetWebProperty(SPWeb web, string key)
		{
			if (!this.m_WebPropertyBags.ContainsKey(web.ID))
			{
				this.m_WebPropertyBags[web.ID] = web.AllProperties;
			}
			object obj = this.m_WebPropertyBags[web.ID]["vti_rss_" + key];
			if (obj == null)
			{
				return SPRssUtility.GetWebDefault(web, key);
			}
			return obj;
		}

		// Token: 0x0601499D RID: 84381 RVA: 0x007F7ECC File Offset: 0x007F60CC
		internal static object GetWebDefault(SPWeb web, string key)
		{
			switch (key)
			{
			case "FeedFormat":
				return "Rss20";
			case "Copyright":
				return RssDefault.Copyright;
			case "ManagingEditor":
				return RssDefault.ManagingEditor;
			case "WebMaster":
				return RssDefault.WebMaster;
			case "TimeToLive":
				return RssDefault.TimeToLive;
			case "Contributors":
				return RssDefault.Contributors;
			case "ChannelTitle":
				return RssDefault.SiteChannelTitle(web);
			case "ChannelDescription":
				return RssDefault.SiteChannelDescription(web);
			case "ChannelImageUrl":
				return RssDefault.ImageUrl(web);
			case "MaxItems":
				return RssDefault.ItemLimit;
			}
			return null;
		}

		// Token: 0x0601499E RID: 84382 RVA: 0x007F8000 File Offset: 0x007F6200
		private object GetListProperty(SPList list, string key)
		{
			if (!this.m_ListPropertyBags.ContainsKey(list.ID))
			{
				this.m_ListPropertyBags[list.ID] = list.RootFolder.Properties;
			}
			object obj = this.m_ListPropertyBags[list.ID]["vti_rss_" + key];
			if (obj == null)
			{
				return SPRssUtility.GetListDefault(list, key);
			}
			return obj;
		}

		// Token: 0x0601499F RID: 84383 RVA: 0x007F806C File Offset: 0x007F626C
		private int GetIntListProperty(SPList list, string key)
		{
			object listProperty = this.GetListProperty(list, key);
			if (listProperty is int)
			{
				return (int)listProperty;
			}
			return -1;
		}

		// Token: 0x060149A0 RID: 84384 RVA: 0x007F8094 File Offset: 0x007F6294
		private static object GetListDefault(SPList list, string key)
		{
			switch (key)
			{
			case "LimitDescriptionLength":
				return 0;
			case "ChannelTitle":
				return RssDefault.ListChannelTitle(list.ParentWeb, list);
			case "ChannelDescription":
				return RssDefault.ListChannelDescription(list.ParentWeb, list);
			case "ChannelImageUrl":
				return RssDefault.ImageUrl(list.ParentWeb);
			case "ItemLimit":
				return RssDefault.ItemLimit;
			case "DayLimit":
				return RssDefault.DayLimit;
			}
			return null;
		}

		// Token: 0x060149A1 RID: 84385 RVA: 0x007F817C File Offset: 0x007F637C
		internal static string ListLink(SPList spList)
		{
			return spList.ParentWeb.Site.MakeFullUrl(spList.DefaultViewUrl);
		}

		// Token: 0x060149A2 RID: 84386 RVA: 0x007F8194 File Offset: 0x007F6394
		internal string ItemLink(SPListItem spListItem)
		{
			SPList parentList = spListItem.ParentList;
			if ((parentList.BaseType != SPBaseType.DocumentLibrary || this.GetIntListProperty(spListItem.ParentList, "DocumentAsLink") != 1) && parentList.BaseTemplate != SPListTemplateType.WebPageLibrary)
			{
				string serverRelativeUrl = parentList.Forms[PAGETYPE.PAGE_DISPLAYFORM].ServerRelativeUrl;
				StringBuilder stringBuilder = new StringBuilder(parentList.ParentWeb.Site.MakeFullUrl(serverRelativeUrl));
				stringBuilder.Append("?ID=");
				stringBuilder.Append(spListItem.ID.ToString(CultureInfo.InvariantCulture).ToUpper(CultureInfo.InvariantCulture));
				return stringBuilder.ToString();
			}
			SPFile file = spListItem.File;
			if (file != null)
			{
				return parentList.ParentWeb.Site.MakeFullUrl(file.ServerRelativeUrl);
			}
			return parentList.ParentWeb.Site.MakeFullUrl(parentList.ParentWeb.GetServerRelativeUrlFromUrl(spListItem.Url));
		}

		// Token: 0x060149A3 RID: 84387 RVA: 0x007F8274 File Offset: 0x007F6474
		internal static string FormatDescription(string title, string text)
		{
			return string.Concat(new string[]
			{
				"<div><b>",
				SPHttpUtility.HtmlEncode(title),
				":</b> ",
				text,
				"</div>\n"
			});
		}

		// Token: 0x060149A4 RID: 84388 RVA: 0x007F82B4 File Offset: 0x007F64B4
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

		// Token: 0x060149A5 RID: 84389 RVA: 0x007F8328 File Offset: 0x007F6528
		internal static bool IsAutomaticallyMapped(SPField spField)
		{
			string internalName;
			return (internalName = spField.InternalName) != null && (internalName == "Title" || internalName == "Editor" || internalName == "Modified");
		}

		// Token: 0x0400D70A RID: 55050
		private const string propertyPrefix = "vti_rss_";

		// Token: 0x0400D70B RID: 55051
		private Dictionary<Guid, Hashtable> m_ListPropertyBags = new Dictionary<Guid, Hashtable>();

		// Token: 0x0400D70C RID: 55052
		private Dictionary<Guid, Hashtable> m_WebPropertyBags = new Dictionary<Guid, Hashtable>();
	}
}
