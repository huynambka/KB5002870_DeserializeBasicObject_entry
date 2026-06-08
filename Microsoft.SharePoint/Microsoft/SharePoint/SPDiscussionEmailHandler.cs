using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001342 RID: 4930
	internal class SPDiscussionEmailHandler : SPEmailHandler
	{
		// Token: 0x0600C541 RID: 50497 RVA: 0x004F8968 File Offset: 0x004F6B68
		public SPDiscussionEmailHandler(SPList list)
		{
			this.m_List = list;
			SPContentTypeId directChildContentType = this.m_List.GetDirectChildContentType(SPBuiltInContentTypeId.Discussion);
			SPContentTypeId directChildContentType2 = this.m_List.GetDirectChildContentType(SPBuiltInContentTypeId.Message);
			SPContentTypeCollection contentTypes = this.m_List.ContentTypes;
			this.m_ContentTypeDiscussion = contentTypes[directChildContentType];
			this.m_ContentTypeMessage = contentTypes[directChildContentType2];
		}

		// Token: 0x0600C542 RID: 50498 RVA: 0x004F89CC File Offset: 0x004F6BCC
		public override void EnsureFields()
		{
			SPFieldCollection fields = this.m_List.Fields;
			SPFieldLinkCollection fieldLinks = this.m_ContentTypeDiscussion.FieldLinks;
			SPFieldLinkCollection fieldLinks2 = this.m_ContentTypeMessage.FieldLinks;
			foreach (Guid guid in SPEmailHandler.EmailFields)
			{
				SPEmailHandler.EnsureField(fields, guid);
				if (fields.Contains(guid))
				{
					if (fieldLinks[guid] == null)
					{
						fieldLinks.Add(new SPFieldLink(fields[guid]));
					}
					if (fieldLinks2[guid] == null)
					{
						fieldLinks2.Add(new SPFieldLink(fields[guid]));
					}
				}
			}
			this.m_ContentTypeDiscussion.Update();
			this.m_ContentTypeMessage.Update();
		}

		// Token: 0x0600C543 RID: 50499 RVA: 0x004F8A84 File Offset: 0x004F6C84
		public override SPEmailHandlerResult ProcessMessage(SPEmailMessage message)
		{
			object obj = this.m_List.RootFolder.Properties["vti_emailsavemeetings"];
			if ((obj == null || 1 != (int)obj) && SPEmailHandler.IsMeetingInvitation(message))
			{
				return SPEmailHandlerResult.DeleteMessageNow;
			}
			object obj2 = this.m_List.RootFolder.Properties["vti_emailsaveoriginal"];
			bool flag = obj2 != null && 0 != (int)obj2;
			SPDiscussionEmailHandler.ProcessingOptions processingOptions = default(SPDiscussionEmailHandler.ProcessingOptions);
			processingOptions.SaveOriginal = flag;
			processingOptions.SaveSenderAddress = true;
			processingOptions.ImpersonateDuringParentUpdate = false;
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			SPUser spuser = SPEmailHandler.EnsureUserAndCheckPermissions(this.m_List, null, this.m_List.ParentWeb, message.Sender, SPBasePermissions.AddListItems, out spbasePermissions);
			this.ProcessMessageFromUserCore(spuser, message, processingOptions, spbasePermissions);
			return SPEmailHandlerResult.DeleteMessageNow;
		}

		// Token: 0x0600C544 RID: 50500 RVA: 0x004F8B50 File Offset: 0x004F6D50
		public SPListItem ProcessMessageFromUser(SPUser user, SPEmailMessage message)
		{
			return this.ProcessMessageFromUserCore(user, message, new SPDiscussionEmailHandler.ProcessingOptions
			{
				SaveOriginal = false,
				SaveSenderAddress = false,
				ImpersonateDuringParentUpdate = true
			}, SPBasePermissions.FullMask);
		}

		// Token: 0x0600C545 RID: 50501 RVA: 0x004F8B90 File Offset: 0x004F6D90
		private SPListItem ProcessMessageFromUserCore(SPUser user, SPEmailMessage message, SPDiscussionEmailHandler.ProcessingOptions options, SPBasePermissions actualPerms)
		{
			SPDiscussionEmailHandler.MessageContainer messageContainer = new SPDiscussionEmailHandler.MessageContainer(message);
			bool flag;
			SPListItem splistItem;
			Dictionary<string, object> dictionary;
			SPListItem threadedListItem = this.GetThreadedListItem(messageContainer, options, out flag, out splistItem, out dictionary);
			if (flag)
			{
				return threadedListItem;
			}
			string text = null;
			if (options.SaveSenderAddress)
			{
				text = SPEmailHandler.Truncate(message.Sender, 254);
			}
			SPEmailHandler.SetUserIdFields(text, user, threadedListItem);
			this.SetNonThreadingFields(message, threadedListItem, options, actualPerms);
			if (splistItem != null)
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, object>();
				}
				dictionary["ShortestThreadIndexId"] = threadedListItem.ID;
				dictionary["DiscussionLastUpdated"] = this.m_List.ParentWeb.ServerNow;
				this.UpdateParentItem(splistItem, dictionary, options);
			}
			return threadedListItem;
		}

		// Token: 0x0600C546 RID: 50502 RVA: 0x004F8C3D File Offset: 0x004F6E3D
		public override void FinishBatch()
		{
		}

		// Token: 0x0600C547 RID: 50503 RVA: 0x004F8C3F File Offset: 0x004F6E3F
		public override void LogSuccess()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EMAILHANDLEDISCUSSION);
		}

		// Token: 0x0600C548 RID: 50504 RVA: 0x004F8C4B File Offset: 0x004F6E4B
		public override void LogFailure()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EMAILWARNDISCUSSION);
		}

		// Token: 0x17003B70 RID: 15216
		// (get) Token: 0x0600C549 RID: 50505 RVA: 0x004F8C58 File Offset: 0x004F6E58
		private string NoTitle
		{
			get
			{
				if (this.m_noTitleString == null)
				{
					SPWeb parentWeb = this.m_List.ParentWeb;
					this.m_noTitleString = parentWeb.Request.LocalizeText("$Resources:NoTitle", parentWeb.Language, null, false);
					if (string.IsNullOrEmpty(this.m_noTitleString))
					{
						this.m_noTitleString = parentWeb.Request.LocalizeText("$Resources:NoTitle", 1033U, null, false);
						if (string.IsNullOrEmpty(this.m_noTitleString))
						{
							this.m_noTitleString = "(no title)";
						}
					}
					this.m_noTitleString = SPUtility.SanitizeFilenameAndTruncate(this.m_noTitleString, string.Empty, SPGlobal.MAX_LEAFNAME_LENGTH, SPUtilityInternal.DisallowPoundPercentUnsafe());
				}
				return this.m_noTitleString;
			}
		}

		// Token: 0x0600C54A RID: 50506 RVA: 0x004F8D04 File Offset: 0x004F6F04
		private SPListItem GetThreadedListItem(SPDiscussionEmailHandler.MessageContainer container, SPDiscussionEmailHandler.ProcessingOptions options, out bool duplicate, out SPListItem parent, out Dictionary<string, object> parentProperties)
		{
			duplicate = false;
			parent = null;
			parentProperties = null;
			SPDiscussionEmailHandler.ThreadingHeaders headers = container.headers;
			SPListItemCollection splistItemCollection;
			SPListItem folder = this.GetFolder(container, out splistItemCollection);
			SPListItem splistItem;
			if (folder == null)
			{
				splistItem = splistItemCollection.Add(this.m_List.RootFolderUrl, SPFileSystemObjectType.Folder, string.Empty);
				if (string.IsNullOrEmpty(headers.normalizedSubject))
				{
					splistItem.Name = this.NoTitle;
				}
				splistItem["ContentType"] = this.m_ContentTypeDiscussion.Name;
				splistItem["RelevantMessages"] = headers.messageId;
				splistItem["ThreadTopic"] = headers.threadTopic;
				splistItem["MessageId"] = headers.messageId;
				splistItem["EmailReferences"] = headers.emailReferences;
				string text;
				if (!string.IsNullOrEmpty(headers.threadIndex))
				{
					text = headers.threadIndex;
				}
				else
				{
					text = SPUtility.CreateThreadIndex(null, this.m_List.ParentWeb.ServerNow);
				}
				splistItem["ThreadIndex"] = text;
				splistItem["ShortestThreadIndex"] = SPDiscussionEmailHandler.ConvertToUpperCaseHex(text);
				splistItem["ShortestThreadIndexId"] = "0";
				splistItem["DiscussionLastUpdated"] = this.m_List.ParentWeb.ServerNow;
				return splistItem;
			}
			string text2 = (string)folder["MessageId"];
			if (text2 != null && SPUtility.StsCompareStrings(text2, headers.messageId))
			{
				duplicate = true;
				return folder;
			}
			SPQuery spquery = new SPQuery();
			spquery.Query = SPDiscussionEmailHandler.GetQueryString(headers);
			spquery.Folder = folder.Folder;
			spquery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"MessageId\"/><FieldRef Name=\"EmailReferences\"/><FieldRef Name=\"ThreadIndex\"/><FieldRef Name=\"ThreadTopic\"/>";
			SPListItemCollection items = this.m_List.GetItems(spquery);
			List<SPListItem> list = new List<SPListItem>(items.Count + 1);
			list.Add(folder);
			foreach (object obj in items)
			{
				SPListItem splistItem2 = (SPListItem)obj;
				list.Add(splistItem2);
			}
			string messageId = headers.messageId;
			string threadTopic = headers.threadTopic;
			string threadIndex = headers.threadIndex;
			string[] references = headers.references;
			SPListItem splistItem3 = null;
			int num = 0;
			int num2 = int.MaxValue;
			bool flag = false;
			SPListItem splistItem4 = null;
			int num3 = int.MaxValue;
			bool flag2 = false;
			foreach (SPListItem splistItem5 in list)
			{
				string text3 = (string)splistItem5["MessageId"];
				if (messageId.Equals(text3))
				{
					duplicate = true;
					return splistItem5;
				}
				if (references.Length > 0 && 0 < num3)
				{
					int num4 = Array.IndexOf<string>(references, text3);
					if (num4 >= 0 && num4 <= num3)
					{
						flag2 = true;
						splistItem4 = splistItem5;
						num3 = num4;
					}
				}
				string text4 = (string)splistItem5["EmailReferences"];
				if (text4 != null && 0 < num3)
				{
					string[] array = Regex.Split(text4, "[\\s]+");
					int num5 = Array.IndexOf<string>(array, messageId);
					if (num5 >= 0)
					{
						flag2 = true;
						splistItem4 = splistItem5;
						num3 = num5 - array.Length;
					}
				}
				if (threadIndex != null)
				{
					string text5 = (string)splistItem5["ThreadIndex"];
					if (threadIndex.Equals(text5))
					{
						throw new SPException(SPResource.GetString("DuplicateThreadIndexError", new object[0]));
					}
					if ((text5.Length > num && SPUtility.StsStartsWith(threadIndex, text5)) || SPUtility.StsStartsWith(text5, threadIndex))
					{
						flag = true;
						splistItem3 = splistItem5;
						num = text5.Length;
						num2 = (threadIndex.Length - num) / 10 - 1;
					}
				}
			}
			splistItem = items.Add(folder.Folder.ServerRelativeUrl, SPFileSystemObjectType.File);
			int num6 = 0;
			SPListItem splistItem6;
			if (flag2 || flag)
			{
				bool flag3 = flag2 && num3 < num2;
				if (flag3)
				{
					splistItem6 = splistItem4;
					num6 = num3;
				}
				else
				{
					splistItem6 = splistItem3;
					num6 = num2;
				}
			}
			else
			{
				splistItem6 = folder;
				if (threadIndex == null)
				{
					num6 = 1;
				}
			}
			string text6 = threadIndex;
			string text7 = (string)splistItem6["ThreadIndex"];
			if (text6 == null)
			{
				if (num6 < 0)
				{
					text6 = text7.Substring(0, text7.Length + 10 * num6);
				}
				else
				{
					DateTime dateTime = this.m_List.ParentWeb.ServerNow;
					Random random = new Random();
					dateTime = dateTime.AddSeconds(0.1 * random.NextDouble()).AddTicks(1L);
					text6 = text7;
					for (int i = 0; i <= num6; i++)
					{
						text6 = SPUtility.CreateThreadIndex(text6, dateTime);
						dateTime = dateTime.AddSeconds(0.1 * random.NextDouble());
					}
				}
			}
			parentProperties = new Dictionary<string, object>();
			string text8 = (string)folder["RelevantMessages"];
			if (text8 == null)
			{
				parentProperties["RelevantMessages"] = messageId;
			}
			else if (0 > SPUtility.StsBinaryCompareIndexOf(text8, messageId))
			{
				parentProperties["RelevantMessages"] = text8 + " " + messageId;
			}
			string text9 = (string)folder["ShortestThreadIndex"];
			if (flag && !string.IsNullOrEmpty(text9) && text6.Length < text9.Length)
			{
				parentProperties["ShortestThreadIndex"] = SPDiscussionEmailHandler.ConvertToUpperCaseHex(text6);
				parent = folder;
			}
			else
			{
				parentProperties["DiscussionLastUpdated"] = this.m_List.ParentWeb.ServerNow;
				this.UpdateParentItem(folder, parentProperties, options);
			}
			splistItem["ContentType"] = this.m_ContentTypeMessage.Name;
			splistItem["MessageId"] = messageId;
			splistItem["ThreadTopic"] = threadTopic;
			splistItem["ThreadIndex"] = text6;
			splistItem["EmailReferences"] = headers.emailReferences;
			splistItem["ParentFolderId"] = folder.ID;
			return splistItem;
		}

		// Token: 0x0600C54B RID: 50507 RVA: 0x004F9308 File Offset: 0x004F7508
		private void UpdateParentItem(SPListItem item, Dictionary<string, object> properties, SPDiscussionEmailHandler.ProcessingOptions options)
		{
			if (!options.ImpersonateDuringParentUpdate)
			{
				this.CopyPropertiesToListItem(properties, item);
				item.SystemUpdate();
				return;
			}
			SPWeb parentWeb = this.m_List.ParentWeb;
			using (SPSite spsite = new SPSite(parentWeb.Site.ID, parentWeb.SiteUsers.GetByIDNoThrow(1073741823).UserToken))
			{
				spsite.AllowUnsafeUpdates = true;
				SPWeb spweb = spsite.OpenWeb(parentWeb.ServerRelativeUrl);
				spweb.AllowUnsafeUpdates = true;
				SPList splist = spweb.Lists[this.m_List.ID];
				SPQuery spquery = SPQuery.TrivialItemQuery(item.ID, null, false);
				spquery.SingleItemId = item.ID;
				spquery.DatesInUtc = true;
				SPListItemCollection items = splist.GetItems(spquery);
				if (items.Count > 0)
				{
					SPListItem splistItem = items[0];
					this.CopyPropertiesToListItem(properties, splistItem);
					splistItem.SystemUpdate();
				}
			}
		}

		// Token: 0x0600C54C RID: 50508 RVA: 0x004F9400 File Offset: 0x004F7600
		private void CopyPropertiesToListItem(Dictionary<string, object> properties, SPListItem item)
		{
			if (properties == null)
			{
				return;
			}
			foreach (KeyValuePair<string, object> keyValuePair in properties)
			{
				item[keyValuePair.Key] = keyValuePair.Value;
			}
		}

		// Token: 0x0600C54D RID: 50509 RVA: 0x004F9460 File Offset: 0x004F7660
		private SPListItemCollection GetTrivialListItemCollection()
		{
			SPQuery trivialQuery = SPQuery.TrivialQuery;
			trivialQuery.DatesInUtc = true;
			return this.m_List.GetItems(trivialQuery);
		}

		// Token: 0x0600C54E RID: 50510 RVA: 0x004F9488 File Offset: 0x004F7688
		private SPListItem GetFolder(SPDiscussionEmailHandler.MessageContainer container, out SPListItemCollection candidates)
		{
			SPDiscussionEmailHandler.ThreadingHeaders headers = container.headers;
			string[] references = headers.references;
			string messageId = headers.messageId;
			SPQuery spquery = new SPQuery();
			spquery.Query = this.GenerateFolderQuery(container);
			spquery.QueryOpt = SPQuery.SPQueryOpt.FileRef;
			spquery.DatesInUtc = true;
			spquery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ThreadIndex\"/><FieldRef Name=\"ThreadTopic\"/><FieldRef Name=\"RelevantMessages\"/><FieldRef Name=\"MessageId\"/><FieldRef Name=\"FileRef\"/><FieldRef Name=\"FileDirRef\"/><FieldRef Name=\"FileLeafRef\"/><FieldRef Name=\"EmailReferences\"/><FieldRef Name=\"RelevantMessages\"/><FieldRef Name=\"ShortestThreadIndex\"/>";
			spquery.RowLimit = 200U;
			try
			{
				candidates = this.m_List.GetItems(spquery);
				if (candidates.Count < 1)
				{
					return null;
				}
			}
			catch
			{
				candidates = this.GetTrivialListItemCollection();
				return null;
			}
			foreach (object obj in candidates)
			{
				SPListItem splistItem = (SPListItem)obj;
				string text = (string)splistItem["ThreadIndex"];
				string text2 = (string)splistItem["ThreadTopic"];
				if (SPDiscussionEmailHandler.SameThread(headers.threadIndexHeader, headers.threadTopic, text, text2))
				{
					return splistItem;
				}
				string text3 = (string)splistItem["RelevantMessages"];
				if (!string.IsNullOrEmpty(text3))
				{
					if (SPUtility.StsBinaryCompareIndexOf(text3, messageId) > -1)
					{
						return splistItem;
					}
					foreach (string text4 in references)
					{
						if (SPUtility.StsBinaryCompareIndexOf(text3, text4) > -1)
						{
							return splistItem;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600C54F RID: 50511 RVA: 0x004F9620 File Offset: 0x004F7820
		private static bool SameThread(string index1, string topic1, string index2, string topic2)
		{
			if (index1 == null || index2 == null)
			{
				return false;
			}
			if (topic1 == null)
			{
				topic1 = string.Empty;
			}
			if (topic2 == null)
			{
				topic2 = string.Empty;
			}
			string text = SPDiscussionEmailHandler.ExtractHeaderFromThreadIndex(index1);
			string text2 = SPDiscussionEmailHandler.ExtractHeaderFromThreadIndex(index2);
			return 0 == string.Compare(text, text2, true, CultureInfo.InvariantCulture) && 0 == string.Compare(topic1, topic2, true, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600C550 RID: 50512 RVA: 0x004F9684 File Offset: 0x004F7884
		private string GetSanitizedBaseFolderNameFromSubject(string subject)
		{
			int num = SPEmailHandler.GetMaxFolderNameLength(this.m_List.RootFolderUrl);
			if (num <= 0)
			{
				num = SPGlobal.MAX_LEAFNAME_LENGTH;
			}
			string @string = SPResource.GetString("FileNameTruncationIndicator", new object[0]);
			string text = SPUtility.SanitizeFilenameAndTruncate(subject, string.Empty, num, SPUtilityInternal.DisallowPoundPercentUnsafe());
			string empty = string.Empty;
			string text2;
			SPUtility.PrepareRandomizedFilename(text, empty, num, @string, out text, out empty, out text2);
			if (string.IsNullOrEmpty(text))
			{
				SPUtility.PrepareRandomizedFilename(this.NoTitle, empty, num, @string, out text, out empty, out text2);
			}
			if (text.Length > @string.Length && text.EndsWith(@string, StringComparison.Ordinal))
			{
				text = text.Remove(text.Length - @string.Length);
			}
			return text;
		}

		// Token: 0x0600C551 RID: 50513 RVA: 0x004F9730 File Offset: 0x004F7930
		private string GenerateFolderQuery(SPDiscussionEmailHandler.MessageContainer container)
		{
			string text = this.m_List.ParentWeb.GetServerRelativeUrlFromUrl(this.m_List.RootFolderUrl);
			if (text != null && text.Length > 1 && text.StartsWith("/"))
			{
				text = text.Substring(1);
			}
			string sanitizedBaseFolderNameFromSubject = this.GetSanitizedBaseFolderNameFromSubject(container.headers.normalizedSubject);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n<Where>\r\n  <And>\r\n    <And>\r\n      <Eq>\r\n        <FieldRef Name=\"FileDirRef\"/>\r\n        <Value Type=\"Text\"><![CDATA[");
			stringBuilder.Append(text);
			stringBuilder.Append("]]>\r\n        </Value>\r\n      </Eq>\r\n      <BeginsWith>\r\n        <FieldRef Name=\"FileLeafRef\"/>\r\n        <Value Type=\"Text\"><![CDATA[");
			stringBuilder.Append(sanitizedBaseFolderNameFromSubject);
			stringBuilder.AppendLine("]]>\r\n        </Value>\r\n      </BeginsWith>\r\n    </And>");
			SPDiscussionEmailHandler.ThreadingHeaders headers = container.headers;
			string[] references = headers.references;
			string messageId = headers.messageId;
			string threadIndexHeader = headers.threadIndexHeader;
			int num = references.Length + ((threadIndexHeader == null) ? 0 : 1);
			for (int i = 0; i < num; i++)
			{
				stringBuilder.Append("<Or>");
			}
			stringBuilder.Append("<Contains><FieldRef Name=\"RelevantMessages\"/><Value Type=\"Note\">");
			stringBuilder.Append(SPEncode.HtmlEncode(messageId));
			stringBuilder.Append("</Value></Contains>");
			foreach (string text2 in references)
			{
				stringBuilder.Append("<Contains><FieldRef Name=\"RelevantMessages\"/><Value Type=\"Note\">");
				stringBuilder.Append(SPEncode.HtmlEncode(text2));
				stringBuilder.Append("</Value></Contains></Or>");
			}
			if (threadIndexHeader != null)
			{
				stringBuilder.Append("<And><Geq><FieldRef Name=\"ThreadIndex\"/><Value Type=\"ThreadIndex\">");
				stringBuilder.Append(threadIndexHeader);
				stringBuilder.Append("</Value></Geq><Lt><FieldRef Name=\"ThreadIndex\"/><Value Type=\"ThreadIndex\">");
				stringBuilder.Append(SPDiscussionEmailHandler.IncrementHexString(threadIndexHeader));
				stringBuilder.Append("</Value></Lt></And></Or>");
			}
			stringBuilder.AppendLine("\r\n  </And>\r\n</Where>\r\n<OrderBy Override=\"TRUE\">\r\n  <FieldRef Name=\"FileDirRef\"/>\r\n  <FieldRef Name=\"FileLeafRef\"/>\r\n</OrderBy>");
			return stringBuilder.ToString();
		}

		// Token: 0x0600C552 RID: 50514 RVA: 0x004F98D4 File Offset: 0x004F7AD4
		private static string GetQueryString(SPDiscussionEmailHandler.ThreadingHeaders headers)
		{
			int num = 100;
			string text = null;
			string text2 = null;
			StringBuilder stringBuilder = new StringBuilder();
			string text3 = SPEncode.HtmlEncode(headers.messageId);
			stringBuilder.Append("<Or><Eq><FieldRef Name=\"MessageId\"/><Value Type=\"Text\">");
			stringBuilder.Append(text3);
			stringBuilder.Append("</Value></Eq><Contains><FieldRef Name=\"EmailReferences\"/><Value Type=\"Text\">");
			stringBuilder.Append(text3);
			stringBuilder.Append("</Value></Contains></Or>");
			string text4 = stringBuilder.ToString();
			num += text4.Length;
			if (headers.references.Length > 0)
			{
				int num2 = headers.references.Length;
				if (num2 > SPDiscussionEmailHandler.maxGenDifference)
				{
					num2 = SPDiscussionEmailHandler.maxGenDifference;
				}
				StringBuilder stringBuilder2 = new StringBuilder(150 * num2);
				for (int i = 0; i < num2 - 1; i++)
				{
					stringBuilder2.Append("<Or>");
				}
				for (int j = 0; j < num2; j++)
				{
					stringBuilder2.Append("<Eq><FieldRef Name=\"MessageId\"/>");
					stringBuilder2.Append("<Value Type=\"Text\">");
					stringBuilder2.Append(SPEncode.HtmlEncode(headers.references[j]));
					stringBuilder2.Append("</Value></Eq>");
					if (j != 0)
					{
						stringBuilder2.Append("</Or>");
					}
				}
				text2 = stringBuilder2.ToString();
				num += text2.Length;
			}
			if (headers.threadIndex != null && headers.threadTopic != null)
			{
				int num3 = (headers.threadIndex.Length - 46) / 10;
				if (num3 > SPDiscussionEmailHandler.maxGenDifference)
				{
					num3 = SPDiscussionEmailHandler.maxGenDifference;
				}
				else if (num3 < 0)
				{
					num3 = 0;
				}
				int num4 = 80 + headers.threadTopic.Length + SPDiscussionEmailHandler.maxGenDifference * (80 + headers.threadIndex.Length);
				StringBuilder stringBuilder3 = new StringBuilder(num4);
				stringBuilder3.Append("<And><Eq><FieldRef Name=\"ThreadTopic\"/>");
				stringBuilder3.Append("<Value Type=\"Text\">");
				stringBuilder3.Append(SPEncode.HtmlEncode(headers.threadTopic));
				stringBuilder3.Append("</Value></Eq>");
				for (int k = 0; k < num3; k++)
				{
					stringBuilder3.Append("<Or>");
				}
				for (int l = 0; l <= num3; l++)
				{
					int num5 = headers.threadIndex.Length - 10 * l;
					string text5 = headers.threadIndex.Substring(0, num5);
					stringBuilder3.Append("<Eq><FieldRef Name=\"ThreadIndex\"/>");
					stringBuilder3.Append("<Value Type=\"ThreadIndex\">");
					stringBuilder3.Append(SPEncode.HtmlEncode(text5));
					stringBuilder3.Append("</Value></Eq>");
					if (l != 0)
					{
						stringBuilder3.Append("</Or>");
					}
				}
				stringBuilder3.Append("</And>");
				text = stringBuilder3.ToString();
				num += text.Length;
			}
			StringBuilder stringBuilder4 = new StringBuilder(num);
			stringBuilder4.Append("<OrderBy Override=\"TRUE\"/><Where>");
			if (text2 != null && text != null)
			{
				stringBuilder4.Append("<Or><Or>");
				stringBuilder4.Append(text4);
				stringBuilder4.Append(text2);
				stringBuilder4.Append("</Or>");
				stringBuilder4.Append(text);
				stringBuilder4.Append("</Or></Where>");
			}
			else if (text2 != null || text != null)
			{
				stringBuilder4.Append("<Or>");
				stringBuilder4.Append(text4);
				if (text2 != null)
				{
					stringBuilder4.Append(text2);
				}
				else
				{
					stringBuilder4.Append(text);
				}
				stringBuilder4.Append("</Or></Where>");
			}
			else
			{
				stringBuilder4.Append(text4);
				stringBuilder4.Append("</Where>");
			}
			return stringBuilder4.ToString();
		}

		// Token: 0x0600C553 RID: 50515 RVA: 0x004F9C40 File Offset: 0x004F7E40
		private static string ExtractHeaderFromThreadIndex(string threadIndex)
		{
			string text = null;
			if (threadIndex != null && threadIndex.Length >= 46)
			{
				text = threadIndex.Substring(0, 46);
			}
			return text;
		}

		// Token: 0x0600C554 RID: 50516 RVA: 0x004F9C68 File Offset: 0x004F7E68
		private static string IncrementHexString(string hexString)
		{
			if (hexString == null || !SPUtility.StsStartsWith(hexString, "0x"))
			{
				throw new ArgumentException();
			}
			char[] array = hexString.ToLowerInvariant().ToCharArray();
			for (int i = hexString.Length - 1; i > 1; i--)
			{
				if (('0' <= array[i] && array[i] < '9') || ('a' <= array[i] && array[i] < 'f'))
				{
					char[] array2 = array;
					int num = i;
					array2[num] += '\u0001';
					break;
				}
				if (array[i] == '9')
				{
					array[i] = 'a';
					break;
				}
				if (array[i] != 'f')
				{
					throw new ArgumentException();
				}
				array[i] = '0';
				if (i <= 2)
				{
					throw new OverflowException();
				}
			}
			return new string(array);
		}

		// Token: 0x0600C555 RID: 50517 RVA: 0x004F9D10 File Offset: 0x004F7F10
		private static string ConvertToUpperCaseHex(string hexString)
		{
			if (hexString == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(hexString.Length);
			foreach (char c in hexString)
			{
				if ('a' <= c && c <= 'f')
				{
					stringBuilder.Append(c.ToString(CultureInfo.InvariantCulture).ToUpper(CultureInfo.InvariantCulture));
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600C556 RID: 50518 RVA: 0x004F9D80 File Offset: 0x004F7F80
		public static string CleanMessageId(string messageId)
		{
			if (messageId == null)
			{
				return null;
			}
			Regex regex = new Regex("[\\s]+");
			string text = regex.Split(messageId.Trim(), 1)[0];
			return SPDiscussionEmailHandler.CleanMessageIds(text);
		}

		// Token: 0x0600C557 RID: 50519 RVA: 0x004F9DB3 File Offset: 0x004F7FB3
		private static string CleanMessageIds(string messageIds)
		{
			if (messageIds == null)
			{
				return null;
			}
			return Regex.Replace(messageIds, "[\\]\\[\\)\\(:;,\\\\\"]", "");
		}

		// Token: 0x0600C558 RID: 50520 RVA: 0x004F9DCA File Offset: 0x004F7FCA
		private static string NormalizeSubject(string subject)
		{
			if (string.IsNullOrEmpty(subject))
			{
				return string.Empty;
			}
			return Regex.Replace(subject, "^([^ 0-9:]{1,3}[:][ ]+)*", string.Empty);
		}

		// Token: 0x0600C559 RID: 50521 RVA: 0x004F9DEC File Offset: 0x004F7FEC
		private static string GetNormalizedSubject(SPEmailMessage msg)
		{
			string header = SPEmailHandler.GetHeader(msg, "subject", true, false);
			return SPDiscussionEmailHandler.NormalizeSubject(header);
		}

		// Token: 0x0600C55A RID: 50522 RVA: 0x004F9E0D File Offset: 0x004F800D
		private static string CompressWhiteSpaceAndTrim(string value)
		{
			if (value == null)
			{
				return null;
			}
			return Regex.Replace(value, "[\\s]+", " ").Trim();
		}

		// Token: 0x0600C55B RID: 50523 RVA: 0x004F9E2C File Offset: 0x004F802C
		internal static string GetTrimmedBody(string body)
		{
			string text = null;
			int num = SPDiscussionEmailHandler.QuotedTextDetector.IndexOfQuotedText(body);
			Match match = SPDiscussionEmailHandler.EmailRegularExpressions.HeaderPine.Match(body);
			if (num > 0 || match.Success)
			{
				int num2 = body.Length - 1;
				if (num > 0)
				{
					num2 = num;
				}
				if (match.Success)
				{
					num2 = Math.Min(num2, match.Index);
				}
				text = body.Substring(0, num2) + "</div></div>";
			}
			return text;
		}

		// Token: 0x0600C55C RID: 50524 RVA: 0x004F9E94 File Offset: 0x004F8094
		private void SetNonThreadingFields(SPEmailMessage message, SPListItem item, SPDiscussionEmailHandler.ProcessingOptions options, SPBasePermissions actualPerms)
		{
			if (!string.IsNullOrEmpty((string)item["ThreadTopic"]))
			{
				item[SPBuiltInFieldId.Title] = item["ThreadTopic"];
			}
			else
			{
				SPEmailHandler.SetHeaderField(message, "subject", item, SPBuiltInFieldId.Title, true, false);
				item[SPBuiltInFieldId.Title] = SPDiscussionEmailHandler.NormalizeSubject((string)item[SPBuiltInFieldId.Title]);
			}
			SPEmailHandler.SetStandardHeaderFields(message, item);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			try
			{
				string htmlBodyAndInlineImageCids = message.GetHtmlBodyAndInlineImageCids(dictionary);
				item["Body"] = htmlBodyAndInlineImageCids;
				item["TrimmedBody"] = SPDiscussionEmailHandler.GetTrimmedBody(htmlBodyAndInlineImageCids);
			}
			catch (ArgumentException)
			{
			}
			if (options.SaveOriginal)
			{
				SPEmailHandler.SaveOriginalMessageAsAttachment(message, item);
			}
			SPEmailHandler.ProcessAttachmentsAndUpdateItem(message, item, dictionary, SPBasePermissions.EmptyMask == (actualPerms & SPBasePermissions.AddAndCustomizePages));
			try
			{
				if (dictionary != null && dictionary.Count > 0)
				{
					item = item.ParentList.GetItemById(item.ID);
					item["TrimmedBody"] = SPDiscussionEmailHandler.GetTrimmedBody((string)item["Body"]);
					item.SystemUpdate();
				}
			}
			catch (ArgumentException)
			{
			}
		}

		// Token: 0x04007427 RID: 29735
		private const int c_threadHeaderSize = 46;

		// Token: 0x04007428 RID: 29736
		private SPList m_List;

		// Token: 0x04007429 RID: 29737
		private SPContentType m_ContentTypeDiscussion;

		// Token: 0x0400742A RID: 29738
		private SPContentType m_ContentTypeMessage;

		// Token: 0x0400742B RID: 29739
		private static readonly string emptyTopic = string.Empty;

		// Token: 0x0400742C RID: 29740
		private static readonly int maxGenDifference = 5;

		// Token: 0x0400742D RID: 29741
		private string m_noTitleString;

		// Token: 0x02001343 RID: 4931
		private enum ItemStatus
		{
			// Token: 0x0400742F RID: 29743
			IsNew,
			// Token: 0x04007430 RID: 29744
			NeedsUpdate,
			// Token: 0x04007431 RID: 29745
			IsDuplicate
		}

		// Token: 0x02001344 RID: 4932
		private struct ThreadingHeaders
		{
			// Token: 0x0600C55E RID: 50526 RVA: 0x004F9FDC File Offset: 0x004F81DC
			public ThreadingHeaders(SPEmailMessage msg)
			{
				this.messageId = SPDiscussionEmailHandler.CleanMessageId(msg.Headers["message-id"]);
				this.messageId = SPEmailHandler.Truncate(this.messageId, 254);
				if (this.messageId == null)
				{
					throw new SPException("Message-Id missing.");
				}
				string text = msg.Headers["in-reply-to"];
				text = SPDiscussionEmailHandler.CompressWhiteSpaceAndTrim(text);
				this.inReplyTo = SPDiscussionEmailHandler.CleanMessageId(text);
				this.threadIndex = SPUtility.Base64ToHex(msg.Headers["thread-index"]);
				this.threadIndexHeader = SPDiscussionEmailHandler.ExtractHeaderFromThreadIndex(this.threadIndex);
				this.threadTopic = msg.Headers["thread-topic"];
				this.threadTopic = SPEmailHandler.Truncate(this.threadTopic, 254);
				if (this.threadIndex != null && string.IsNullOrEmpty(this.threadTopic))
				{
					this.threadTopic = SPDiscussionEmailHandler.emptyTopic;
				}
				if (this.threadIndex != null && this.threadIndex.Length > 46)
				{
					this.threadIndexHeader = this.threadIndex.Substring(0, 46);
				}
				this.references = null;
				this.emailReferences = msg.Headers["references"];
				this.emailReferences = SPDiscussionEmailHandler.CompressWhiteSpaceAndTrim(this.emailReferences);
				if (string.IsNullOrEmpty(this.emailReferences))
				{
					this.emailReferences = null;
				}
				if (this.emailReferences != null)
				{
					string text2 = SPDiscussionEmailHandler.CleanMessageIds(this.emailReferences);
					this.references = Regex.Split(text2, "[\\s]+");
					int num = this.references.Length;
					if (this.inReplyTo == null || this.inReplyTo == this.references[num - 1])
					{
						Array.Reverse(this.references);
					}
					else
					{
						this.references = null;
						this.emailReferences = null;
					}
				}
				if (this.references == null)
				{
					if (this.inReplyTo != null)
					{
						this.references = new string[1];
						this.references[0] = this.inReplyTo;
						this.emailReferences = text;
					}
					else
					{
						this.references = new string[0];
						this.emailReferences = null;
					}
				}
				this.normalizedSubject = SPDiscussionEmailHandler.GetNormalizedSubject(msg);
			}

			// Token: 0x04007432 RID: 29746
			public string messageId;

			// Token: 0x04007433 RID: 29747
			public string inReplyTo;

			// Token: 0x04007434 RID: 29748
			public string threadTopic;

			// Token: 0x04007435 RID: 29749
			public string threadIndex;

			// Token: 0x04007436 RID: 29750
			public string threadIndexHeader;

			// Token: 0x04007437 RID: 29751
			public string emailReferences;

			// Token: 0x04007438 RID: 29752
			public string[] references;

			// Token: 0x04007439 RID: 29753
			public string normalizedSubject;
		}

		// Token: 0x02001345 RID: 4933
		private struct MessageContainer
		{
			// Token: 0x0600C55F RID: 50527 RVA: 0x004FA1F0 File Offset: 0x004F83F0
			public MessageContainer(SPEmailMessage msg)
			{
				this.message = msg;
				this.headers = new SPDiscussionEmailHandler.ThreadingHeaders(this.message);
			}

			// Token: 0x0400743A RID: 29754
			public SPEmailMessage message;

			// Token: 0x0400743B RID: 29755
			public SPDiscussionEmailHandler.ThreadingHeaders headers;
		}

		// Token: 0x02001346 RID: 4934
		private struct ProcessingOptions
		{
			// Token: 0x0400743C RID: 29756
			public bool SaveOriginal;

			// Token: 0x0400743D RID: 29757
			public bool SaveSenderAddress;

			// Token: 0x0400743E RID: 29758
			public bool ImpersonateDuringParentUpdate;
		}

		// Token: 0x02001347 RID: 4935
		internal static class QuotedTextDetector
		{
			// Token: 0x0600C560 RID: 50528 RVA: 0x004FA20C File Offset: 0x004F840C
			public static int IndexOfQuotedText(string body)
			{
				bool flag = false;
				int num = -1;
				int num2 = 0;
				foreach (SPDiscussionEmailHandler.QuotedTextDetector.HtmlLine htmlLine in SPDiscussionEmailHandler.QuotedTextDetector.HtmlLines(body))
				{
					if (flag)
					{
						if (htmlLine.IsHtmlWhitespace || htmlLine.IsOptionalBeforeHeader)
						{
							if (num2 != 0)
							{
								num2 = 0;
								num = htmlLine.StartingIndex;
							}
						}
						else if (htmlLine.LooksLikeHeaderLine)
						{
							num2++;
							if (num2 == 3)
							{
								return num;
							}
						}
						else
						{
							flag = false;
							num2 = 0;
						}
					}
					else if (htmlLine.IsHtmlWhitespace || htmlLine.IsOptionalBeforeHeader || htmlLine.LooksLikeHeaderLine)
					{
						num = htmlLine.StartingIndex;
						flag = true;
					}
				}
				return -1;
			}

			// Token: 0x0600C561 RID: 50529 RVA: 0x004FA2C0 File Offset: 0x004F84C0
			internal static bool NextTextIs(string strMain, int index, string strNext)
			{
				int num = string.Compare(strMain, index, strNext, 0, strNext.Length, StringComparison.OrdinalIgnoreCase);
				return num == 0;
			}

			// Token: 0x0600C562 RID: 50530 RVA: 0x004FA580 File Offset: 0x004F8780
			private static IEnumerable<SPDiscussionEmailHandler.QuotedTextDetector.HtmlLine> HtmlLines(string htmlText)
			{
				Regex newline = new Regex("<(br|p|div|blockquote|hr)\\W", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture);
				int startOfCurrentLine = 0;
				int endOfCurrentLine = 0;
				bool isFirstIteration = true;
				foreach (object obj in newline.Matches(htmlText))
				{
					Match match = (Match)obj;
					if (isFirstIteration)
					{
						startOfCurrentLine = match.Index;
						isFirstIteration = false;
					}
					else
					{
						endOfCurrentLine = match.Index - 1;
						yield return new SPDiscussionEmailHandler.QuotedTextDetector.HtmlLine(htmlText, startOfCurrentLine, endOfCurrentLine);
						startOfCurrentLine = endOfCurrentLine + 1;
					}
				}
				if (startOfCurrentLine > 0 && startOfCurrentLine < htmlText.Length - 1)
				{
					endOfCurrentLine = htmlText.Length - 1;
					yield return new SPDiscussionEmailHandler.QuotedTextDetector.HtmlLine(htmlText, startOfCurrentLine, endOfCurrentLine);
				}
				yield break;
			}

			// Token: 0x02001348 RID: 4936
			private class HtmlLine
			{
				// Token: 0x17003B71 RID: 15217
				// (get) Token: 0x0600C563 RID: 50531 RVA: 0x004FA59D File Offset: 0x004F879D
				// (set) Token: 0x0600C564 RID: 50532 RVA: 0x004FA5A5 File Offset: 0x004F87A5
				public int StartingIndex { get; private set; }

				// Token: 0x17003B72 RID: 15218
				// (get) Token: 0x0600C565 RID: 50533 RVA: 0x004FA5AE File Offset: 0x004F87AE
				// (set) Token: 0x0600C566 RID: 50534 RVA: 0x004FA5B6 File Offset: 0x004F87B6
				public bool LooksLikeHeaderLine { get; private set; }

				// Token: 0x17003B73 RID: 15219
				// (get) Token: 0x0600C567 RID: 50535 RVA: 0x004FA5BF File Offset: 0x004F87BF
				// (set) Token: 0x0600C568 RID: 50536 RVA: 0x004FA5C7 File Offset: 0x004F87C7
				public bool IsHtmlWhitespace { get; private set; }

				// Token: 0x17003B74 RID: 15220
				// (get) Token: 0x0600C569 RID: 50537 RVA: 0x004FA5D0 File Offset: 0x004F87D0
				// (set) Token: 0x0600C56A RID: 50538 RVA: 0x004FA5D8 File Offset: 0x004F87D8
				public bool IsOptionalBeforeHeader { get; private set; }

				// Token: 0x0600C56B RID: 50539 RVA: 0x004FA5E4 File Offset: 0x004F87E4
				public HtmlLine(string htmlText, int startingPosition, int endingPosition)
				{
					this.m_text = htmlText;
					this.StartingIndex = startingPosition;
					this.m_end = endingPosition;
					if (string.IsNullOrEmpty(htmlText))
					{
						throw new ArgumentException("htmlText");
					}
					if (startingPosition < 0 || startingPosition > htmlText.Length)
					{
						throw new ArgumentException("startingPosition");
					}
					if (endingPosition <= startingPosition || endingPosition >= htmlText.Length)
					{
						throw new ArgumentException("endingPosition");
					}
					this.AnalyzeText();
				}

				// Token: 0x0600C56C RID: 50540 RVA: 0x004FA658 File Offset: 0x004F8858
				private void AnalyzeText()
				{
					this.IsHtmlWhitespace = true;
					this.IsOptionalBeforeHeader = false;
					this.LooksLikeHeaderLine = false;
					int num = -1;
					bool flag = false;
					for (int i = this.StartingIndex; i <= this.m_end; i++)
					{
						if (i <= num)
						{
							i = num + 1;
						}
						num = i;
						char c = this.m_text[i];
						if (c == '<')
						{
							if (flag)
							{
								this.IsHtmlWhitespace = false;
								this.IsOptionalBeforeHeader = false;
								this.LooksLikeHeaderLine = false;
								return;
							}
							SPDiscussionEmailHandler.QuotedTextDetector.HtmlTag htmlTag = new SPDiscussionEmailHandler.QuotedTextDetector.HtmlTag(this.m_text, i);
							if (SPDiscussionEmailHandler.QuotedTextDetector.HtmlLine.IsContentTag(htmlTag))
							{
								this.IsHtmlWhitespace = false;
								this.IsOptionalBeforeHeader = false;
								this.LooksLikeHeaderLine = false;
								return;
							}
							if (htmlTag.ForbidsTruncation)
							{
								i += htmlTag.LengthOfClosure - 1;
							}
							else
							{
								i += htmlTag.Length - 1;
							}
						}
						else
						{
							int num2 = this.LengthOfNextWhitespace(i);
							if (num2 > 0)
							{
								i += num2 - 1;
							}
							else if (c == ':')
							{
								if (flag)
								{
									this.LooksLikeHeaderLine = true;
									this.IsHtmlWhitespace = false;
									this.IsOptionalBeforeHeader = false;
									return;
								}
								this.LooksLikeHeaderLine = false;
								this.IsHtmlWhitespace = false;
								this.IsOptionalBeforeHeader = false;
								return;
							}
							else if (this.IsWordCharacter(this.m_text, i))
							{
								flag = true;
								this.IsHtmlWhitespace = false;
								this.IsOptionalBeforeHeader = false;
							}
							else
							{
								this.LooksLikeHeaderLine = false;
								this.IsHtmlWhitespace = false;
								if (this.NextTextIs("-----Original Message-----", i) || this.NextTextIs("-----Original Appointment-----", i) || this.TheRestIsUnderscores(i))
								{
									this.IsOptionalBeforeHeader = true;
									return;
								}
								this.IsOptionalBeforeHeader = false;
								return;
							}
						}
					}
				}

				// Token: 0x0600C56D RID: 50541 RVA: 0x004FA7DC File Offset: 0x004F89DC
				private bool IsWordCharacter(string s, int index)
				{
					switch (char.GetUnicodeCategory(s, index))
					{
					case UnicodeCategory.UppercaseLetter:
					case UnicodeCategory.LowercaseLetter:
					case UnicodeCategory.TitlecaseLetter:
					case UnicodeCategory.ModifierLetter:
					case UnicodeCategory.OtherLetter:
					case UnicodeCategory.NonSpacingMark:
					case UnicodeCategory.SpacingCombiningMark:
					case UnicodeCategory.EnclosingMark:
					case UnicodeCategory.DecimalDigitNumber:
					case UnicodeCategory.Format:
					case UnicodeCategory.Surrogate:
					case UnicodeCategory.ConnectorPunctuation:
					case UnicodeCategory.DashPunctuation:
						return true;
					}
					return false;
				}

				// Token: 0x0600C56E RID: 50542 RVA: 0x004FA84C File Offset: 0x004F8A4C
				private int LengthOfNextWhitespace(int index)
				{
					if (this.NextTextIs("&nbsp;", index))
					{
						return "&nbsp;".Length;
					}
					if (char.IsWhiteSpace(this.m_text[index]))
					{
						return 1;
					}
					return 0;
				}

				// Token: 0x0600C56F RID: 50543 RVA: 0x004FA87D File Offset: 0x004F8A7D
				private bool NextTextIs(string searchText, int index)
				{
					return SPDiscussionEmailHandler.QuotedTextDetector.NextTextIs(this.m_text, index, searchText);
				}

				// Token: 0x0600C570 RID: 50544 RVA: 0x004FA88C File Offset: 0x004F8A8C
				private static bool IsContentTag(SPDiscussionEmailHandler.QuotedTextDetector.HtmlTag tag)
				{
					return tag.NameIs("IMG");
				}

				// Token: 0x0600C571 RID: 50545 RVA: 0x004FA89C File Offset: 0x004F8A9C
				private bool TheRestIsUnderscores(int start)
				{
					if (this.m_text[start] != '_')
					{
						return false;
					}
					int num = Math.Min(this.m_end, this.m_text.Length);
					for (int i = start; i < num; i++)
					{
						if (this.m_text[i] != '_')
						{
							return this.TheRestIsHtmlWhitespace(i);
						}
					}
					return true;
				}

				// Token: 0x0600C572 RID: 50546 RVA: 0x004FA8F8 File Offset: 0x004F8AF8
				private bool TheRestIsHtmlWhitespace(int start)
				{
					int num = Math.Min(this.m_end, this.m_text.Length);
					for (int i = start; i < num; i++)
					{
						int num2 = this.LengthOfNextWhitespace(i);
						if (num2 > 0)
						{
							i += num2 - 1;
						}
						else
						{
							if (this.m_text[i] != '<')
							{
								return false;
							}
							SPDiscussionEmailHandler.QuotedTextDetector.HtmlTag htmlTag = new SPDiscussionEmailHandler.QuotedTextDetector.HtmlTag(this.m_text, i);
							if (SPDiscussionEmailHandler.QuotedTextDetector.HtmlLine.IsContentTag(htmlTag))
							{
								return false;
							}
							if (htmlTag.ForbidsTruncation)
							{
								i += htmlTag.LengthOfClosure - 1;
							}
							else
							{
								i += htmlTag.Length - 1;
							}
						}
					}
					return true;
				}

				// Token: 0x0400743F RID: 29759
				private const string nbsp = "&nbsp;";

				// Token: 0x04007440 RID: 29760
				private string m_text;

				// Token: 0x04007441 RID: 29761
				private int m_end;
			}

			// Token: 0x02001349 RID: 4937
			private class HtmlTag
			{
				// Token: 0x17003B75 RID: 15221
				// (get) Token: 0x0600C573 RID: 50547 RVA: 0x004FA988 File Offset: 0x004F8B88
				// (set) Token: 0x0600C574 RID: 50548 RVA: 0x004FA990 File Offset: 0x004F8B90
				public string Name { get; private set; }

				// Token: 0x17003B76 RID: 15222
				// (get) Token: 0x0600C575 RID: 50549 RVA: 0x004FA999 File Offset: 0x004F8B99
				// (set) Token: 0x0600C576 RID: 50550 RVA: 0x004FA9A1 File Offset: 0x004F8BA1
				public int Length { get; private set; }

				// Token: 0x17003B77 RID: 15223
				// (get) Token: 0x0600C577 RID: 50551 RVA: 0x004FA9AA File Offset: 0x004F8BAA
				// (set) Token: 0x0600C578 RID: 50552 RVA: 0x004FA9B2 File Offset: 0x004F8BB2
				public bool SelfClosing { get; private set; }

				// Token: 0x17003B78 RID: 15224
				// (get) Token: 0x0600C579 RID: 50553 RVA: 0x004FA9BB File Offset: 0x004F8BBB
				// (set) Token: 0x0600C57A RID: 50554 RVA: 0x004FA9C3 File Offset: 0x004F8BC3
				public bool ForbidsTruncation { get; private set; }

				// Token: 0x17003B79 RID: 15225
				// (get) Token: 0x0600C57B RID: 50555 RVA: 0x004FA9CC File Offset: 0x004F8BCC
				// (set) Token: 0x0600C57C RID: 50556 RVA: 0x004FA9D4 File Offset: 0x004F8BD4
				public bool IsComment { get; private set; }

				// Token: 0x0600C57D RID: 50557 RVA: 0x004FA9DD File Offset: 0x004F8BDD
				private HtmlTag()
				{
				}

				// Token: 0x0600C57E RID: 50558 RVA: 0x004FA9E8 File Offset: 0x004F8BE8
				public HtmlTag(string text, int start)
				{
					if (text == null)
					{
						throw new ArgumentException("text");
					}
					if (start < 0 || start >= text.Length)
					{
						throw new ArgumentException("start");
					}
					this.m_text = text;
					this.m_startIndex = start;
					this.Name = SPDiscussionEmailHandler.QuotedTextDetector.HtmlTag.GetTagName(this.m_text, this.m_startIndex);
					this.IsComment = this.NameIs("!--");
					this.ForbidsTruncation = this.DoesTagForbidTruncation();
					this.m_lengthOfClosure = -1;
					int num = this.m_text.IndexOf('>', this.m_startIndex);
					if (num > this.m_startIndex && num < this.m_text.Length)
					{
						this.Length = num - this.m_startIndex + 1;
						if (this.m_text[num - 1] == '/')
						{
							this.SelfClosing = true;
							return;
						}
					}
					else
					{
						this.Length = 0;
						this.SelfClosing = false;
					}
				}

				// Token: 0x0600C57F RID: 50559 RVA: 0x004FAACD File Offset: 0x004F8CCD
				public bool NameIs(string name)
				{
					return string.Compare(name, this.Name, StringComparison.OrdinalIgnoreCase) == 0;
				}

				// Token: 0x17003B7A RID: 15226
				// (get) Token: 0x0600C580 RID: 50560 RVA: 0x004FAAE1 File Offset: 0x004F8CE1
				public int LengthOfClosure
				{
					get
					{
						if (this.m_lengthOfClosure < 0)
						{
							this.m_lengthOfClosure = this.DetermineNaiveLengthOfClosure();
						}
						return this.m_lengthOfClosure;
					}
				}

				// Token: 0x0600C581 RID: 50561 RVA: 0x004FAB00 File Offset: 0x004F8D00
				private static string GetTagName(string text, int start)
				{
					if (text[start] != '<')
					{
						return string.Empty;
					}
					int num = start + 1;
					if (start + 1 < text.Length && text[start + 1] == '/')
					{
						num++;
					}
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = num; i < text.Length; i++)
					{
						char c = char.ToUpperInvariant(text[i]);
						if (!SPDiscussionEmailHandler.QuotedTextDetector.HtmlTag.IsTagNameCharacter(c))
						{
							break;
						}
						stringBuilder.Append(c);
					}
					return stringBuilder.ToString();
				}

				// Token: 0x0600C582 RID: 50562 RVA: 0x004FAB7C File Offset: 0x004F8D7C
				private static bool IsTagNameCharacter(char c)
				{
					char c2 = char.ToUpperInvariant(c);
					if ('A' <= c2 && c2 <= 'Z')
					{
						return true;
					}
					char c3 = c2;
					return c3 == '!' || c3 == '-';
				}

				// Token: 0x0600C583 RID: 50563 RVA: 0x004FABAB File Offset: 0x004F8DAB
				private bool DoesTagForbidTruncation()
				{
					return this.IsComment || this.NameIs("STYLE") || this.NameIs("SCRIPT") || this.NameIs("HEAD");
				}

				// Token: 0x0600C584 RID: 50564 RVA: 0x004FABE0 File Offset: 0x004F8DE0
				private int DetermineNaiveLengthOfClosure()
				{
					if (this.SelfClosing)
					{
						return this.Length;
					}
					CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
					int num;
					if (this.IsComment)
					{
						num = compareInfo.IndexOf(this.m_text, "-->", this.m_startIndex, CompareOptions.IgnoreCase);
					}
					else
					{
						num = compareInfo.IndexOf(this.m_text, "</" + this.Name, this.m_startIndex, CompareOptions.IgnoreCase);
					}
					if (num < this.m_startIndex)
					{
						return this.Length;
					}
					int num2 = compareInfo.IndexOf(this.m_text, '>', num, CompareOptions.IgnoreCase);
					if (num2 > num)
					{
						return num - this.m_startIndex + 1;
					}
					return this.m_text.Length - this.m_startIndex;
				}

				// Token: 0x04007446 RID: 29766
				private string m_text;

				// Token: 0x04007447 RID: 29767
				private int m_startIndex;

				// Token: 0x04007448 RID: 29768
				private int m_lengthOfClosure;
			}
		}

		// Token: 0x0200134A RID: 4938
		private static class EmailRegularExpressions
		{
			// Token: 0x17003B7B RID: 15227
			// (get) Token: 0x0600C586 RID: 50566 RVA: 0x004FAC92 File Offset: 0x004F8E92
			private static CultureInfo Culture
			{
				get
				{
					return CultureInfo.InvariantCulture;
				}
			}

			// Token: 0x17003B7C RID: 15228
			// (get) Token: 0x0600C587 RID: 50567 RVA: 0x004FAC99 File Offset: 0x004F8E99
			public static Regex HeaderPine
			{
				get
				{
					if (SPDiscussionEmailHandler.EmailRegularExpressions.m_header_pine == null)
					{
						SPDiscussionEmailHandler.EmailRegularExpressions.m_header_pine = SPDiscussionEmailHandler.EmailRegularExpressions.makeRegexMultiLine(SPDiscussionEmailHandler.EmailRegularExpressions.makeHeaderPatternPine(), new string[0]);
					}
					return SPDiscussionEmailHandler.EmailRegularExpressions.m_header_pine;
				}
			}

			// Token: 0x0600C588 RID: 50568 RVA: 0x004FACBC File Offset: 0x004F8EBC
			private static string makeHeaderPatternPine()
			{
				return SPDiscussionEmailHandler.EmailRegularExpressions.makeLine("[^<]* wrote:");
			}

			// Token: 0x0600C589 RID: 50569 RVA: 0x004FACC8 File Offset: 0x004F8EC8
			public static string makeLine(string pattern)
			{
				return string.Format(SPDiscussionEmailHandler.EmailRegularExpressions.Culture, "\\s*</?(br|p|div|blockquote)\\b[^>]*>(\\s*<(?!/?(br|p|div|blockquote)\\b[^>]*)[^>]*>)*{0}(?=\\s*</?(br|p|div|blockquote)\\b[^>]*>(\\s*<(?!/?(br|p|div|blockquote)\\b[^>]*)[^>]*>)*)", new object[] { pattern });
			}

			// Token: 0x0600C58A RID: 50570 RVA: 0x004FACF2 File Offset: 0x004F8EF2
			public static Regex makeRegexMultiLine(string pattern, params string[] parameters)
			{
				return new Regex(string.Format(SPDiscussionEmailHandler.EmailRegularExpressions.Culture, pattern, parameters), RegexOptions.IgnoreCase | RegexOptions.Multiline);
			}

			// Token: 0x0400744E RID: 29774
			private const string LINE_SEPARATOR_TAG = "/?(br|p|div|blockquote)\\b[^>]*";

			// Token: 0x0400744F RID: 29775
			private const string NON_LINE_SEPARATOR_TAG = "(?!/?(br|p|div|blockquote)\\b[^>]*)";

			// Token: 0x04007450 RID: 29776
			private const string HTML_LINE_SEPARATOR = "\\s*</?(br|p|div|blockquote)\\b[^>]*>(\\s*<(?!/?(br|p|div|blockquote)\\b[^>]*)[^>]*>)*";

			// Token: 0x04007451 RID: 29777
			private const string GENERIC_HEADER_PATTERN_TEMPLATE = "([^<]|<(?!/?(br|p|div|blockquote)\\b[^>]*>))*\\b(\\w|\\s)(\\w|\\s)+:([^<]|<(?!/?(br|p|div|blockquote)\\b[^>]*>))*";

			// Token: 0x04007452 RID: 29778
			private static Regex m_header_pine;
		}
	}
}
