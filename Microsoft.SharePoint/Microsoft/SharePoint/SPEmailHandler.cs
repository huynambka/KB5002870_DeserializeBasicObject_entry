using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200125F RID: 4703
	internal abstract class SPEmailHandler
	{
		// Token: 0x170037B3 RID: 14259
		// (get) Token: 0x0600BA6A RID: 47722 RVA: 0x004BB2EA File Offset: 0x004B94EA
		protected static int MaxFullUrlLength
		{
			get
			{
				return SPFarm.Local.Services.GetValue<SPIncomingEmailService>(string.Empty).MaxServerRelativeFileUrlLength;
			}
		}

		// Token: 0x0600BA6B RID: 47723 RVA: 0x004BB308 File Offset: 0x004B9508
		public static SPEmailHandler GetHandler(SPList list)
		{
			if (list.HasExternalEmailHandler)
			{
				return new SPExternalEmailHandler(list);
			}
			SPListTemplateType baseTemplate = list.BaseTemplate;
			switch (baseTemplate)
			{
			case SPListTemplateType.DocumentLibrary:
			case SPListTemplateType.PictureLibrary:
				break;
			case SPListTemplateType.Survey:
			case SPListTemplateType.Links:
			case SPListTemplateType.Contacts:
			case SPListTemplateType.Tasks:
				goto IL_0075;
			case SPListTemplateType.Announcements:
				return new SPAnnouncementsEmailHandler(list);
			case SPListTemplateType.Events:
				return new SPCalendarEmailHandler(list);
			case SPListTemplateType.DiscussionBoard:
				return new SPDiscussionEmailHandler(list);
			default:
				if (baseTemplate != SPListTemplateType.XMLForm)
				{
					if (baseTemplate != SPListTemplateType.Posts)
					{
						goto IL_0075;
					}
					return new SPBlogPostEmailHandler(list);
				}
				break;
			}
			return new SPDocLibEmailHandler(list);
			IL_0075:
			return null;
		}

		// Token: 0x0600BA6C RID: 47724 RVA: 0x004BB38B File Offset: 0x004B958B
		public static bool HasHandler(SPListTemplateType templateType)
		{
			return templateType == SPListTemplateType.Announcements || templateType == SPListTemplateType.Events || templateType == SPListTemplateType.DocumentLibrary || templateType == SPListTemplateType.PictureLibrary || templateType == SPListTemplateType.XMLForm || templateType == SPListTemplateType.DiscussionBoard || templateType == SPListTemplateType.Posts;
		}

		// Token: 0x0600BA6D RID: 47725
		public abstract SPEmailHandlerResult ProcessMessage(SPEmailMessage message);

		// Token: 0x0600BA6E RID: 47726
		public abstract void EnsureFields();

		// Token: 0x0600BA6F RID: 47727
		public abstract void FinishBatch();

		// Token: 0x0600BA70 RID: 47728
		public abstract void LogSuccess();

		// Token: 0x0600BA71 RID: 47729
		public abstract void LogFailure();

		// Token: 0x0600BA72 RID: 47730 RVA: 0x004BB3B8 File Offset: 0x004B95B8
		protected static void EnsureField(SPFieldCollection fields, Guid fieldGuid)
		{
			if (!fields.Contains(fieldGuid))
			{
				SPField fieldById = fields.Web.AvailableFields.GetFieldById(fieldGuid, false);
				if (fieldById != null)
				{
					fields.Add(fieldById);
				}
			}
		}

		// Token: 0x0600BA73 RID: 47731 RVA: 0x004BB3EC File Offset: 0x004B95EC
		protected static void EnsureFieldByName(SPFieldCollection fields, string fieldName, SPFieldType fieldType)
		{
			try
			{
				SPField spfield = fields[fieldName];
			}
			catch (ArgumentException)
			{
				try
				{
					fields.Add(fieldName, fieldType, false);
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600BA74 RID: 47732 RVA: 0x004BB434 File Offset: 0x004B9634
		protected static SPUser EnsureUserAndCheckPermissions(SPList list, SPListItem item, SPWeb web, string emailAddress, SPBasePermissions perms)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			return SPEmailHandler.EnsureUserAndCheckPermissions(list, item, web, emailAddress, perms, out spbasePermissions);
		}

		// Token: 0x0600BA75 RID: 47733 RVA: 0x004BB454 File Offset: 0x004B9654
		protected static SPUser EnsureUserAndCheckPermissions(SPList list, SPListItem item, SPWeb web, string emailAddress, SPBasePermissions perms, out SPBasePermissions acutalPermission)
		{
			if (emailAddress == null)
			{
				acutalPermission = SPEmailHandler.CheckListSecurity(list, item, null, web, perms);
				return null;
			}
			SPUserCollection siteUsers = web.SiteUsers;
			string text = null;
			SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(web, emailAddress, SPPrincipalType.User, SPPrincipalSource.All, null, true);
			if (spprincipalInfo != null)
			{
				text = spprincipalInfo.LoginName;
				SPUser spuser2;
				try
				{
					SPUser spuser = siteUsers[text];
					acutalPermission = SPEmailHandler.CheckListSecurity(list, item, text, web, perms);
					spuser2 = spuser;
				}
				catch (Exception)
				{
					string displayName;
					if (!SPClaimEncodingManager.IsEncodedClaim(text))
					{
						try
						{
							string text2;
							SPUtility.GetNTFullNameandEmailfromLogin(web, text, out displayName, out text2);
							goto IL_0095;
						}
						catch (SPException)
						{
							acutalPermission = SPEmailHandler.CheckListSecurity(list, item, text, web, perms);
							return null;
						}
					}
					displayName = spprincipalInfo.DisplayName;
					IL_0095:
					acutalPermission = SPEmailHandler.CheckListSecurity(list, item, text, web, perms);
					SPUserInfo[] array = new SPUserInfo[1];
					array[0].LoginName = text;
					array[0].Name = displayName;
					array[0].Email = emailAddress;
					siteUsers.AddCollection(array);
					spuser2 = siteUsers[text];
				}
				return spuser2;
			}
			acutalPermission = SPEmailHandler.CheckListSecurity(list, item, null, web, perms);
			return null;
		}

		// Token: 0x0600BA76 RID: 47734 RVA: 0x004BB568 File Offset: 0x004B9768
		protected static void SetUserIdFields(string senderAddress, SPUser user, SPListItem item)
		{
			if (user != null)
			{
				item["Author"] = user.ID;
				item["Editor"] = user.ID;
			}
			if (senderAddress != null)
			{
				try
				{
					item[SPBuiltInFieldId.EmailSender] = SPEmailMessage.FormatMailToLink(senderAddress);
				}
				catch (ArgumentException)
				{
				}
			}
		}

		// Token: 0x0600BA77 RID: 47735 RVA: 0x004BB5D0 File Offset: 0x004B97D0
		protected static void SetHeaderField(SPEmailMessage msg, string headerName, SPListItem item, Guid fieldGuid, bool truncate, bool htmlEncode)
		{
			string header = SPEmailHandler.GetHeader(msg, headerName, truncate, htmlEncode);
			if (header != null)
			{
				try
				{
					item[fieldGuid] = header;
				}
				catch (ArgumentException)
				{
				}
			}
		}

		// Token: 0x0600BA78 RID: 47736 RVA: 0x004BB60C File Offset: 0x004B980C
		protected static string GetHeader(SPEmailMessage msg, string headerName, bool truncate, bool htmlEncode)
		{
			string text = msg.Headers[headerName];
			if (text != null)
			{
				if (truncate)
				{
					text = SPEmailHandler.Truncate(text, 254);
				}
				if (htmlEncode)
				{
					text = SPHttpUtility.HtmlEncode(text);
				}
			}
			return text;
		}

		// Token: 0x0600BA79 RID: 47737 RVA: 0x004BB644 File Offset: 0x004B9844
		protected static void SetStandardHeaderFields(SPEmailMessage message, SPListItem item)
		{
			SPEmailHandler.SetHeaderField(message, "subject", item, SPBuiltInFieldId.EmailSubject, true, false);
			SPEmailHandler.SetHeaderField(message, "from", item, SPBuiltInFieldId.EmailFrom, true, false);
			SPEmailHandler.SetHeaderField(message, "to", item, SPBuiltInFieldId.EmailTo, false, true);
			SPEmailHandler.SetHeaderField(message, "cc", item, SPBuiltInFieldId.EmailCc, false, true);
			SPEmailHandler.SetEmailHeadersField(message, item);
		}

		// Token: 0x0600BA7A RID: 47738 RVA: 0x004BB6A4 File Offset: 0x004B98A4
		protected static void SetEmailHeadersField(SPEmailMessage message, SPListItem item)
		{
			try
			{
				item[SPBuiltInFieldId.EmailHeaders] = message.GetHeaderBlock();
			}
			catch (ArgumentException)
			{
			}
		}

		// Token: 0x0600BA7B RID: 47739 RVA: 0x004BB6D8 File Offset: 0x004B98D8
		protected static string Truncate(string value, int maxLength)
		{
			if (value != null && value.Length > maxLength)
			{
				return value.Substring(0, maxLength);
			}
			return value;
		}

		// Token: 0x0600BA7C RID: 47740 RVA: 0x004BB714 File Offset: 0x004B9914
		private static void ProcessAttachment(Stream contentStream, string fileName, SPListItem item)
		{
			byte[] content = new byte[contentStream.Length];
			contentStream.Read(content, 0, (int)contentStream.Length);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
			string extension = Path.GetExtension(fileName);
			string rootFolderUrl = item.ParentList.RootFolderUrl;
			string text = "/Attachments/2147483647/";
			int num = rootFolderUrl.Length + text.Length;
			int num2 = Math.Min(SPEmailHandler.MaxFullUrlLength - num, 128);
			if (num2 < 1)
			{
				throw SPEmailHandler.MakePathTooLongException(rootFolderUrl, text.Length, false);
			}
			SPUtility.AddUniqueFile<bool>(fileNameWithoutExtension, extension, num2, SPUtilityInternal.DisallowPoundPercentUnsafe(), delegate(string name)
			{
				item.Attachments.Add(name, content);
				return true;
			});
		}

		// Token: 0x0600BA7D RID: 47741 RVA: 0x004BB7D4 File Offset: 0x004B99D4
		protected static void ProcessAttachmentsAndUpdateItem(SPEmailMessage message, SPListItem item, Dictionary<string, string> cidMap, bool blockWebFile)
		{
			if (!item.ParentList.EnableAttachments)
			{
				item.Update();
				return;
			}
			object obj = item.ParentList.RootFolder.Properties["vti_emailsaveattachments"];
			bool flag = obj != null && 0 == (int)obj;
			if (flag)
			{
				item.Update();
				return;
			}
			SPFileExtensionsCollection spfileExtensionsCollection = null;
			if (blockWebFile)
			{
				SPWebApplication webApplication = item.ParentList.ParentWeb.Site.WebApplication;
				spfileExtensionsCollection = webApplication.InternalWebFileExtensions;
			}
			foreach (object obj2 in message.Attachments)
			{
				SPEmailAttachment spemailAttachment = (SPEmailAttachment)obj2;
				if (string.IsNullOrEmpty(spemailAttachment.ContentId) || cidMap == null || !cidMap.ContainsKey(spemailAttachment.ContentId))
				{
					string text = spemailAttachment.FileName;
					if (!string.Equals(text, "winmail.dat", StringComparison.OrdinalIgnoreCase) || !(spemailAttachment.ContentType == "application/ms-tnef"))
					{
						if (text == null && string.Equals(spemailAttachment.ContentType, "message/rfc822", StringComparison.OrdinalIgnoreCase))
						{
							try
							{
								SPEmailMessage spemailMessage = new SPEmailMessage(spemailAttachment.ContentStream, null);
								text = spemailMessage.Headers["subject"] + ".eml";
							}
							catch
							{
							}
						}
						if (text != null && (!blockWebFile || !spfileExtensionsCollection.Contains(SPFileExtensionUtil.NormalizeFileType(Path.GetExtension(text)))))
						{
							SPEmailHandler.ProcessAttachment(spemailAttachment.ContentStream, SPEmailHandler.SanitizeFilename(text, 128), item);
						}
					}
				}
			}
			if (cidMap != null)
			{
				foreach (object obj3 in message.GetComponentsByCid(cidMap))
				{
					SPEmailAttachment spemailAttachment2 = (SPEmailAttachment)obj3;
					string text2 = spemailAttachment2.FileName;
					if (string.IsNullOrEmpty(text2))
					{
						text2 = Guid.NewGuid().ToString("N");
					}
					SPEmailHandler.ProcessAttachment(spemailAttachment2.ContentStream, text2, item);
					cidMap[spemailAttachment2.ContentId] = text2;
				}
				SPEmailHandler.CommitItemAndRemapCids(message, item, cidMap);
			}
		}

		// Token: 0x0600BA7E RID: 47742 RVA: 0x004BBA14 File Offset: 0x004B9C14
		internal static int GetMaxFolderNameLength(string rootFolderUrl)
		{
			return Math.Min(SPEmailHandler.MaxFullUrlLength - rootFolderUrl.Length - 16, 128);
		}

		// Token: 0x0600BA7F RID: 47743 RVA: 0x004BBA60 File Offset: 0x004B9C60
		protected static void CommitItemAndRemapCids(SPEmailMessage message, SPListItem item, Dictionary<string, string> cidMap)
		{
			if (item.FileSystemObjectType == SPFileSystemObjectType.Folder)
			{
				string text = item.Name;
				if (string.IsNullOrEmpty(text))
				{
					text = (string)item[SPBuiltInFieldId.Title];
				}
				int maxFolderNameLength = SPEmailHandler.GetMaxFolderNameLength(item.ParentList.RootFolderUrl);
				if (maxFolderNameLength < 1)
				{
					throw SPEmailHandler.MakePathTooLongException(item.ParentList.RootFolderUrl, 16, true);
				}
				try
				{
					IL_0085:
					SPUtility.AddUniqueFile<bool>(text, string.Empty, maxFolderNameLength, SPUtilityInternal.DisallowPoundPercentUnsafe(), delegate(string name)
					{
						item.Name = name;
						item.Update();
						return true;
					});
					goto IL_00F3;
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode != -2147221018)
					{
						throw;
					}
					if (text.Length < maxFolderNameLength && !text.EndsWith("0", StringComparison.Ordinal))
					{
						text += "0";
						goto IL_0085;
					}
					throw;
				}
			}
			item.Update();
			IL_00F3:
			if (cidMap == null || cidMap.Count < 1)
			{
				return;
			}
			item = item.ParentList.GetItemById(item.ID);
			StringCollection stringCollection = new StringCollection();
			foreach (string text2 in cidMap.Keys)
			{
				stringCollection.Add(text2);
			}
			foreach (string text3 in stringCollection)
			{
				if (cidMap[text3] == null)
				{
					cidMap.Remove(text3);
				}
				else
				{
					cidMap[text3] = item.Attachments.UrlPrefix + cidMap[text3];
				}
			}
			SPEmailHandler.CidMapper cidMapper = new SPEmailHandler.CidMapper(cidMap);
			Regex regex = new Regex("(?<=\")cid:[^\"]*(?=\")");
			string text4 = regex.Replace(message.HtmlBody, new MatchEvaluator(cidMapper.EvalMatch));
			item["Body"] = text4;
			item.SystemUpdate();
		}

		// Token: 0x0600BA80 RID: 47744 RVA: 0x004BBCB8 File Offset: 0x004B9EB8
		protected static void SaveOriginalMessageAsAttachment(SPEmailMessage message, SPListItem item)
		{
			if (!item.ParentList.EnableAttachments)
			{
				return;
			}
			Stream messageStream = message.MessageStream;
			long position = messageStream.Position;
			messageStream.Seek(0L, SeekOrigin.Begin);
			byte[] array = new byte[messageStream.Length];
			messageStream.Read(array, 0, (int)messageStream.Length);
			item.Attachments.Add("OriginalMessage.eml", array);
			messageStream.Seek(position, SeekOrigin.Begin);
		}

		// Token: 0x0600BA81 RID: 47745 RVA: 0x004BBD24 File Offset: 0x004B9F24
		protected static SPBasePermissions CheckListSecurity(SPList list, SPListItem item, string login, SPWeb web, SPBasePermissions requiredPerms)
		{
			object obj = list.RootFolder.Properties["vti_emailusesecurity"];
			if (obj != null && obj is int && (int)obj == 0)
			{
				return SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.ManagePersonalViews | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.AddDelPrivateWebParts | SPBasePermissions.UpdatePersonalWebParts | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts | SPBasePermissions.EditMyUserInfo;
			}
			if (string.IsNullOrEmpty(login))
			{
				throw new SPException(SPResource.GetString("RequestAccessMessage1", new object[0]));
			}
			SPUserToken spuserToken = new SPUserToken(web.Request.GetUserToken(web.Url, login, false));
			SPSecurableObject spsecurableObject = ((item != null) ? item : list);
			SPBasePermissions permissions = SPUtility.GetPermissions(spuserToken, spsecurableObject);
			if ((permissions & requiredPerms) == requiredPerms)
			{
				return permissions;
			}
			throw new SPException(SPResource.GetString("RequestAccessMessage1", new object[0]));
		}

		// Token: 0x0600BA82 RID: 47746 RVA: 0x004BBDD8 File Offset: 0x004B9FD8
		protected static bool IsMeetingInvitation(SPEmailMessage message)
		{
			return message.GetBodyWithContentType("text/calendar") != null;
		}

		// Token: 0x0600BA83 RID: 47747 RVA: 0x004BBDEC File Offset: 0x004B9FEC
		protected static PathTooLongException MakePathTooLongException(string rootFolderUrl, int reservedCharacters, bool isFolder)
		{
			string text;
			if (isFolder)
			{
				text = string.Format(CultureInfo.InvariantCulture, "A folder could not be created because the filename length would exceed the limit specified in SPIncomingEmailService.MaxServerRelativeFileUrlLength. Increasing that value may allow this list to successfully process attachments.\nMaximum allowed server-relative URL length: {0}.\nRoot folder: {1}.\nCharacters reserved for list items in a folder: {2}", new object[]
				{
					SPEmailHandler.MaxFullUrlLength,
					rootFolderUrl,
					reservedCharacters
				});
			}
			else
			{
				text = string.Format(CultureInfo.InvariantCulture, "An attachment could not be processed because the filename length would exceed the limit specified in SPIncomingEmailService.MaxServerRelativeFileUrlLength. Increasing that value may allow this list to successfully process attachments.\nMaximum allowed server-relative URL length: {0}.\nRoot folder: {1}.\n", new object[]
				{
					SPEmailHandler.MaxFullUrlLength,
					rootFolderUrl
				});
				if (reservedCharacters > 0)
				{
					text += string.Format(CultureInfo.InvariantCulture, "Characters reserved for attachments folder: {0}", new object[] { reservedCharacters });
				}
			}
			return new PathTooLongException(text);
		}

		// Token: 0x0600BA84 RID: 47748 RVA: 0x004BBE8C File Offset: 0x004BA08C
		protected static string SanitizeFilename(string name, int maximumLength)
		{
			StringBuilder stringBuilder = new StringBuilder(name.Length);
			foreach (char c in name)
			{
				if ('<' == c)
				{
					stringBuilder.Append('(');
				}
				else if ('>' == c)
				{
					stringBuilder.Append(')');
				}
				else if (SPUtilityInternal.IsLegalCharInUrl(c, false, SPUtilityInternal.DisallowPoundPercentUnsafe()))
				{
					stringBuilder.Append(c);
				}
			}
			name = stringBuilder.ToString();
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(name);
			string extension = Path.GetExtension(name);
			SPUtility.SanitizeFilenameWithExtension(fileNameWithoutExtension, extension, maximumLength, SPUtilityInternal.DisallowPoundPercentUnsafe(), out fileNameWithoutExtension, out extension);
			return fileNameWithoutExtension + extension;
		}

		// Token: 0x04006DE8 RID: 28136
		protected const int maxTextLength = 254;

		// Token: 0x04006DE9 RID: 28137
		protected const int MaxLeafNameLength = 128;

		// Token: 0x04006DEA RID: 28138
		internal const int ReservedLengthForListItemNames = 16;

		// Token: 0x04006DEB RID: 28139
		private const string ForbiddenFilenameChars = "\\/:*?\"<>|#{}%~&";

		// Token: 0x04006DEC RID: 28140
		protected static readonly Guid[] EmailFields = new Guid[]
		{
			SPBuiltInFieldId.EmailSender,
			SPBuiltInFieldId.EmailTo,
			SPBuiltInFieldId.EmailCc,
			SPBuiltInFieldId.EmailFrom,
			SPBuiltInFieldId.EmailSubject,
			SPBuiltInFieldId.EmailHeaders
		};

		// Token: 0x02001260 RID: 4704
		private class CidMapper
		{
			// Token: 0x0600BA87 RID: 47751 RVA: 0x004BBFB4 File Offset: 0x004BA1B4
			public CidMapper(Dictionary<string, string> cidMap)
			{
				this.m_cidMap = cidMap;
			}

			// Token: 0x0600BA88 RID: 47752 RVA: 0x004BBFC4 File Offset: 0x004BA1C4
			public string EvalMatch(Match m)
			{
				string text = "<" + m.Value.Substring("cid".Length + 1).ToLower(CultureInfo.InvariantCulture) + ">";
				if (this.m_cidMap.ContainsKey(text))
				{
					return this.m_cidMap[text];
				}
				return m.Value;
			}

			// Token: 0x04006DED RID: 28141
			private Dictionary<string, string> m_cidMap;
		}
	}
}
