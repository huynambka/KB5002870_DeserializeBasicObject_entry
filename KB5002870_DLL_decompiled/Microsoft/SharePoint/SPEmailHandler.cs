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

namespace Microsoft.SharePoint;

internal abstract class SPEmailHandler
{
	private class CidMapper
	{
		private Dictionary<string, string> m_cidMap;

		public CidMapper(Dictionary<string, string> cidMap)
		{
			m_cidMap = cidMap;
		}

		public string EvalMatch(Match m)
		{
			string key = "<" + m.Value.Substring("cid".Length + 1).ToLower(CultureInfo.InvariantCulture) + ">";
			if (m_cidMap.ContainsKey(key))
			{
				return m_cidMap[key];
			}
			return m.Value;
		}
	}

	protected const int maxTextLength = 254;

	protected const int MaxLeafNameLength = 128;

	internal const int ReservedLengthForListItemNames = 16;

	private const string ForbiddenFilenameChars = "\\/:*?\"<>|#{}%~&";

	protected static readonly Guid[] EmailFields = new Guid[6]
	{
		SPBuiltInFieldId.EmailSender,
		SPBuiltInFieldId.EmailTo,
		SPBuiltInFieldId.EmailCc,
		SPBuiltInFieldId.EmailFrom,
		SPBuiltInFieldId.EmailSubject,
		SPBuiltInFieldId.EmailHeaders
	};

	protected static int MaxFullUrlLength => SPFarm.Local.Services.GetValue<SPIncomingEmailService>(string.Empty).MaxServerRelativeFileUrlLength;

	public static SPEmailHandler GetHandler(SPList list)
	{
		if (list.HasExternalEmailHandler)
		{
			return new SPExternalEmailHandler(list);
		}
		switch (list.BaseTemplate)
		{
		case SPListTemplateType.Announcements:
			return new SPAnnouncementsEmailHandler(list);
		case SPListTemplateType.Events:
			return new SPCalendarEmailHandler(list);
		case SPListTemplateType.DocumentLibrary:
		case SPListTemplateType.PictureLibrary:
		case SPListTemplateType.XMLForm:
			return new SPDocLibEmailHandler(list);
		case SPListTemplateType.DiscussionBoard:
			return new SPDiscussionEmailHandler(list);
		case SPListTemplateType.Posts:
			return new SPBlogPostEmailHandler(list);
		default:
			return null;
		}
	}

	public static bool HasHandler(SPListTemplateType templateType)
	{
		if (templateType != SPListTemplateType.Announcements && templateType != SPListTemplateType.Events && templateType != SPListTemplateType.DocumentLibrary && templateType != SPListTemplateType.PictureLibrary && templateType != SPListTemplateType.XMLForm && templateType != SPListTemplateType.DiscussionBoard)
		{
			return templateType == SPListTemplateType.Posts;
		}
		return true;
	}

	public abstract SPEmailHandlerResult ProcessMessage(SPEmailMessage message);

	public abstract void EnsureFields();

	public abstract void FinishBatch();

	public abstract void LogSuccess();

	public abstract void LogFailure();

	protected static void EnsureField(SPFieldCollection fields, Guid fieldGuid)
	{
		if (!fields.Contains(fieldGuid))
		{
			SPField fieldById = fields.Web.AvailableFields.GetFieldById(fieldGuid, bThrowException: false);
			if (fieldById != null)
			{
				fields.Add(fieldById);
			}
		}
	}

	protected static void EnsureFieldByName(SPFieldCollection fields, string fieldName, SPFieldType fieldType)
	{
		try
		{
			_ = fields[fieldName];
		}
		catch (ArgumentException)
		{
			try
			{
				fields.Add(fieldName, fieldType, bRequired: false);
			}
			catch
			{
			}
		}
	}

	protected static SPUser EnsureUserAndCheckPermissions(SPList list, SPListItem item, SPWeb web, string emailAddress, SPBasePermissions perms)
	{
		SPBasePermissions acutalPermission = SPBasePermissions.EmptyMask;
		return EnsureUserAndCheckPermissions(list, item, web, emailAddress, perms, out acutalPermission);
	}

	protected static SPUser EnsureUserAndCheckPermissions(SPList list, SPListItem item, SPWeb web, string emailAddress, SPBasePermissions perms, out SPBasePermissions acutalPermission)
	{
		if (emailAddress == null)
		{
			acutalPermission = CheckListSecurity(list, item, null, web, perms);
			return null;
		}
		SPUserCollection siteUsers = web.SiteUsers;
		string text = null;
		SPPrincipalInfo sPPrincipalInfo = SPUtility.ResolvePrincipal(web, emailAddress, SPPrincipalType.User, SPPrincipalSource.All, null, inputIsEmailOnly: true);
		if (sPPrincipalInfo != null)
		{
			text = sPPrincipalInfo.LoginName;
			try
			{
				SPUser result = siteUsers[text];
				acutalPermission = CheckListSecurity(list, item, text, web, perms);
				return result;
			}
			catch (Exception)
			{
				string displayName;
				if (!SPClaimEncodingManager.IsEncodedClaim(text))
				{
					try
					{
						SPUtility.GetNTFullNameandEmailfromLogin(web, text, out displayName, out var _);
					}
					catch (SPException)
					{
						acutalPermission = CheckListSecurity(list, item, text, web, perms);
						return null;
					}
				}
				else
				{
					displayName = sPPrincipalInfo.DisplayName;
				}
				acutalPermission = CheckListSecurity(list, item, text, web, perms);
				SPUserInfo[] array = new SPUserInfo[1];
				array[0].LoginName = text;
				array[0].Name = displayName;
				array[0].Email = emailAddress;
				siteUsers.AddCollection(array);
				return siteUsers[text];
			}
		}
		acutalPermission = CheckListSecurity(list, item, null, web, perms);
		return null;
	}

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

	protected static void SetHeaderField(SPEmailMessage msg, string headerName, SPListItem item, Guid fieldGuid, bool truncate, bool htmlEncode)
	{
		string header = GetHeader(msg, headerName, truncate, htmlEncode);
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

	protected static string GetHeader(SPEmailMessage msg, string headerName, bool truncate, bool htmlEncode)
	{
		string text = msg.Headers[headerName];
		if (text != null)
		{
			if (truncate)
			{
				text = Truncate(text, 254);
			}
			if (htmlEncode)
			{
				text = SPHttpUtility.HtmlEncode(text);
			}
		}
		return text;
	}

	protected static void SetStandardHeaderFields(SPEmailMessage message, SPListItem item)
	{
		SetHeaderField(message, "subject", item, SPBuiltInFieldId.EmailSubject, truncate: true, htmlEncode: false);
		SetHeaderField(message, "from", item, SPBuiltInFieldId.EmailFrom, truncate: true, htmlEncode: false);
		SetHeaderField(message, "to", item, SPBuiltInFieldId.EmailTo, truncate: false, htmlEncode: true);
		SetHeaderField(message, "cc", item, SPBuiltInFieldId.EmailCc, truncate: false, htmlEncode: true);
		SetEmailHeadersField(message, item);
	}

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

	protected static string Truncate(string value, int maxLength)
	{
		if (value != null && value.Length > maxLength)
		{
			return value.Substring(0, maxLength);
		}
		return value;
	}

	private static void ProcessAttachment(Stream contentStream, string fileName, SPListItem item)
	{
		byte[] content = new byte[contentStream.Length];
		contentStream.Read(content, 0, (int)contentStream.Length);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
		string extension = Path.GetExtension(fileName);
		string rootFolderUrl = item.ParentList.RootFolderUrl;
		string text = "/Attachments/2147483647/";
		int num = rootFolderUrl.Length + text.Length;
		int num2 = Math.Min(MaxFullUrlLength - num, 128);
		if (num2 < 1)
		{
			throw MakePathTooLongException(rootFolderUrl, text.Length, isFolder: false);
		}
		SPUtility.AddUniqueFile(fileNameWithoutExtension, extension, num2, SPUtilityInternal.DisallowPoundPercentUnsafe(), delegate(string name)
		{
			item.Attachments.Add(name, content);
			return true;
		});
	}

	protected static void ProcessAttachmentsAndUpdateItem(SPEmailMessage message, SPListItem item, Dictionary<string, string> cidMap, bool blockWebFile)
	{
		if (!item.ParentList.EnableAttachments)
		{
			item.Update();
			return;
		}
		object obj = item.ParentList.RootFolder.Properties["vti_emailsaveattachments"];
		if (obj != null && 0 == (int)obj)
		{
			item.Update();
			return;
		}
		SPFileExtensionsCollection sPFileExtensionsCollection = null;
		if (blockWebFile)
		{
			SPWebApplication webApplication = item.ParentList.ParentWeb.Site.WebApplication;
			sPFileExtensionsCollection = webApplication.InternalWebFileExtensions;
		}
		foreach (SPEmailAttachment attachment in message.Attachments)
		{
			if (!string.IsNullOrEmpty(attachment.ContentId) && cidMap != null && cidMap.ContainsKey(attachment.ContentId))
			{
				continue;
			}
			string text = attachment.FileName;
			if (string.Equals(text, "winmail.dat", StringComparison.OrdinalIgnoreCase) && attachment.ContentType == "application/ms-tnef")
			{
				continue;
			}
			if (text == null && string.Equals(attachment.ContentType, "message/rfc822", StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					SPEmailMessage sPEmailMessage = new SPEmailMessage(attachment.ContentStream, null);
					text = sPEmailMessage.Headers["subject"] + ".eml";
				}
				catch
				{
				}
			}
			if (text != null && (!blockWebFile || !sPFileExtensionsCollection.Contains(SPFileExtensionUtil.NormalizeFileType(Path.GetExtension(text)))))
			{
				ProcessAttachment(attachment.ContentStream, SanitizeFilename(text, 128), item);
			}
		}
		if (cidMap == null)
		{
			return;
		}
		foreach (SPEmailAttachment item2 in message.GetComponentsByCid(cidMap))
		{
			string text2 = item2.FileName;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = Guid.NewGuid().ToString("N");
			}
			ProcessAttachment(item2.ContentStream, text2, item);
			cidMap[item2.ContentId] = text2;
		}
		CommitItemAndRemapCids(message, item, cidMap);
	}

	internal static int GetMaxFolderNameLength(string rootFolderUrl)
	{
		return Math.Min(MaxFullUrlLength - rootFolderUrl.Length - 16, 128);
	}

	protected static void CommitItemAndRemapCids(SPEmailMessage message, SPListItem item, Dictionary<string, string> cidMap)
	{
		if (item.FileSystemObjectType == SPFileSystemObjectType.Folder)
		{
			string text = item.Name;
			if (string.IsNullOrEmpty(text))
			{
				text = (string)item[SPBuiltInFieldId.Title];
			}
			int maxFolderNameLength = GetMaxFolderNameLength(item.ParentList.RootFolderUrl);
			if (maxFolderNameLength < 1)
			{
				throw MakePathTooLongException(item.ParentList.RootFolderUrl, 16, isFolder: true);
			}
			while (true)
			{
				try
				{
					SPUtility.AddUniqueFile(text, string.Empty, maxFolderNameLength, SPUtilityInternal.DisallowPoundPercentUnsafe(), delegate(string name)
					{
						item.Name = name;
						item.Update();
						return true;
					});
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode == -2147221018)
					{
						if (text.Length < maxFolderNameLength && !text.EndsWith("0", StringComparison.Ordinal))
						{
							text += "0";
							continue;
						}
						throw;
					}
					throw;
				}
				break;
			}
		}
		else
		{
			item.Update();
		}
		if (cidMap == null || cidMap.Count < 1)
		{
			return;
		}
		item = item.ParentList.GetItemById(item.ID);
		StringCollection stringCollection = new StringCollection();
		foreach (string key in cidMap.Keys)
		{
			stringCollection.Add(key);
		}
		StringEnumerator enumerator2 = stringCollection.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				string current2 = enumerator2.Current;
				if (cidMap[current2] == null)
				{
					cidMap.Remove(current2);
				}
				else
				{
					cidMap[current2] = item.Attachments.UrlPrefix + cidMap[current2];
				}
			}
		}
		finally
		{
			if (enumerator2 is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		CidMapper cidMapper = new CidMapper(cidMap);
		Regex regex = new Regex("(?<=\")cid:[^\"]*(?=\")");
		string value = regex.Replace(message.HtmlBody, cidMapper.EvalMatch);
		item["Body"] = value;
		item.SystemUpdate();
	}

	protected static void SaveOriginalMessageAsAttachment(SPEmailMessage message, SPListItem item)
	{
		if (item.ParentList.EnableAttachments)
		{
			Stream messageStream = message.MessageStream;
			long position = messageStream.Position;
			messageStream.Seek(0L, SeekOrigin.Begin);
			byte[] array = new byte[messageStream.Length];
			messageStream.Read(array, 0, (int)messageStream.Length);
			item.Attachments.Add("OriginalMessage.eml", array);
			messageStream.Seek(position, SeekOrigin.Begin);
		}
	}

	protected static SPBasePermissions CheckListSecurity(SPList list, SPListItem item, string login, SPWeb web, SPBasePermissions requiredPerms)
	{
		object obj = list.RootFolder.Properties["vti_emailusesecurity"];
		if (obj != null && obj is int && (int)obj == 0)
		{
			return SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.ManagePersonalViews | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.AddDelPrivateWebParts | SPBasePermissions.UpdatePersonalWebParts | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts | SPBasePermissions.EditMyUserInfo;
		}
		if (string.IsNullOrEmpty(login))
		{
			throw new SPException(SPResource.GetString("RequestAccessMessage1"));
		}
		SPUserToken token = new SPUserToken(web.Request.GetUserToken(web.Url, login, bRefresh: false));
		SPSecurableObject securableObject = ((item != null) ? ((SPSecurableObject)item) : ((SPSecurableObject)list));
		SPBasePermissions permissions = SPUtility.GetPermissions(token, securableObject);
		if ((permissions & requiredPerms) == requiredPerms)
		{
			return permissions;
		}
		throw new SPException(SPResource.GetString("RequestAccessMessage1"));
	}

	protected static bool IsMeetingInvitation(SPEmailMessage message)
	{
		return message.GetBodyWithContentType("text/calendar") != null;
	}

	protected static PathTooLongException MakePathTooLongException(string rootFolderUrl, int reservedCharacters, bool isFolder)
	{
		string text;
		if (isFolder)
		{
			text = string.Format(CultureInfo.InvariantCulture, "A folder could not be created because the filename length would exceed the limit specified in SPIncomingEmailService.MaxServerRelativeFileUrlLength. Increasing that value may allow this list to successfully process attachments.\nMaximum allowed server-relative URL length: {0}.\nRoot folder: {1}.\nCharacters reserved for list items in a folder: {2}", new object[3] { MaxFullUrlLength, rootFolderUrl, reservedCharacters });
		}
		else
		{
			text = string.Format(CultureInfo.InvariantCulture, "An attachment could not be processed because the filename length would exceed the limit specified in SPIncomingEmailService.MaxServerRelativeFileUrlLength. Increasing that value may allow this list to successfully process attachments.\nMaximum allowed server-relative URL length: {0}.\nRoot folder: {1}.\n", new object[2] { MaxFullUrlLength, rootFolderUrl });
			if (reservedCharacters > 0)
			{
				text += string.Format(CultureInfo.InvariantCulture, "Characters reserved for attachments folder: {0}", new object[1] { reservedCharacters });
			}
		}
		return new PathTooLongException(text);
	}

	protected static string SanitizeFilename(string name, int maximumLength)
	{
		StringBuilder stringBuilder = new StringBuilder(name.Length);
		string text = name;
		foreach (char c in text)
		{
			if ('<' == c)
			{
				stringBuilder.Append('(');
			}
			else if ('>' == c)
			{
				stringBuilder.Append(')');
			}
			else if (SPUtilityInternal.IsLegalCharInUrl(c, fAllowSlash: false, SPUtilityInternal.DisallowPoundPercentUnsafe()))
			{
				stringBuilder.Append(c);
			}
		}
		name = stringBuilder.ToString();
		string newBasename = Path.GetFileNameWithoutExtension(name);
		string newExtension = Path.GetExtension(name);
		SPUtility.SanitizeFilenameWithExtension(newBasename, newExtension, maximumLength, SPUtilityInternal.DisallowPoundPercentUnsafe(), out newBasename, out newExtension);
		return newBasename + newExtension;
	}
}
