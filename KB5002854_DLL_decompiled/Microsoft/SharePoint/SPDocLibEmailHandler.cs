using System;
using System.Collections;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPDocLibEmailHandler : SPEmailHandler
{
	private const string SenderFolders = "sender";

	private const string SubjectFolders = "subject";

	private const string RootFolder = "root";

	private SPList m_List;

	private object m_PropertyArray;

	public SPDocLibEmailHandler(SPList list)
	{
		m_List = list;
		Hashtable ht = new Hashtable(1) { { "vti_createdfromemail", "true" } };
		SPUtility.UpdateArrayFromHashtable(ref m_PropertyArray, ht);
	}

	public override SPEmailHandlerResult ProcessMessage(SPEmailMessage message)
	{
		object obj = m_List.RootFolder.Properties["vti_emailsavemeetings"];
		if ((obj == null || 1 != (int)obj) && SPEmailHandler.IsMeetingInvitation(message))
		{
			return SPEmailHandlerResult.DeleteMessageNow;
		}
		object obj2 = m_List.RootFolder.Properties["vti_emailoverwrite"];
		bool overwrite = obj2 != null && 1 == (int)obj2;
		object obj3 = m_List.RootFolder.Properties["vti_emailsaveoriginal"];
		bool flag = obj3 != null && 1 == (int)obj3;
		SPBasePermissions perms = SPBasePermissions.AddListItems;
		SPBasePermissions acutalPermission = SPBasePermissions.EmptyMask;
		SPUser sPUser = SPEmailHandler.EnsureUserAndCheckPermissions(m_List, null, m_List.ParentWeb, message.Sender, perms, out acutalPermission);
		SPFolder sPFolder = (m_List.RootFolder.Properties["vti_emailattachmentfolders"] as string) switch
		{
			"sender" => EnsureSubfolder(m_List.RootFolder, message.Headers["from"], sPUser), 
			"subject" => EnsureSubfolder(m_List.RootFolder, message.Headers["subject"], sPUser), 
			_ => m_List.RootFolder, 
		};
		SPListItem item = sPFolder.Item;
		if (item != null)
		{
			string login = null;
			if (sPUser != null)
			{
				login = sPUser.LoginName;
			}
			acutalPermission = SPEmailHandler.CheckListSecurity(m_List, item, login, m_List.ParentWeb, SPBasePermissions.AddListItems);
		}
		if (flag)
		{
			Stream messageStream = message.MessageStream;
			long position = messageStream.Position;
			messageStream.Seek(0L, SeekOrigin.Begin);
			string text = message.Headers["subject"];
			if (string.IsNullOrEmpty(text))
			{
				text = "Original Message";
			}
			text += ".eml";
			AddStreamToFolder(sPFolder, message, text, messageStream, sPUser, overwrite: false);
			messageStream.Seek(position, SeekOrigin.Begin);
		}
		bool flag2 = (acutalPermission & SPBasePermissions.AddAndCustomizePages) == 0;
		SPFileExtensionsCollection sPFileExtensionsCollection = null;
		if (flag2)
		{
			sPFileExtensionsCollection = m_List.ParentWeb.Site.WebApplication.InternalWebFileExtensions;
		}
		foreach (SPEmailAttachment attachment in message.Attachments)
		{
			string text2 = attachment.FileName;
			if (string.Equals(text2, "winmail.dat", StringComparison.OrdinalIgnoreCase) && attachment.ContentType == "application/ms-tnef")
			{
				continue;
			}
			if (text2 == null && string.Equals(attachment.ContentType, "message/rfc822", StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					SPEmailMessage sPEmailMessage = new SPEmailMessage(attachment.ContentStream, null);
					text2 = sPEmailMessage.Headers["subject"] + ".eml";
				}
				catch
				{
				}
			}
			if (!string.IsNullOrEmpty(text2) && (!flag2 || !sPFileExtensionsCollection.ContainExtension(Path.GetExtension(SPEmailHandler.SanitizeFilename(text2, SPEmailHandler.MaxFullUrlLength)))))
			{
				AddStreamToFolder(sPFolder, message, text2, attachment.ContentStream, sPUser, overwrite);
			}
		}
		return SPEmailHandlerResult.DeleteMessageNow;
	}

	public override void FinishBatch()
	{
	}

	public override void LogSuccess()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_EMAILHANDLEDOCLIB);
	}

	public override void LogFailure()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_EMAILWARNDOCLIB);
	}

	public override void EnsureFields()
	{
		SPFieldCollection fields = m_List.Fields;
		Guid[] emailFields = SPEmailHandler.EmailFields;
		foreach (Guid fieldGuid in emailFields)
		{
			SPEmailHandler.EnsureField(fields, fieldGuid);
		}
	}

	private bool CheckExistingFilePermissions(SPFolder folder, string filename, SPUser user)
	{
		SPFile sPFile;
		try
		{
			sPFile = folder.Files[filename];
		}
		catch (ArgumentException)
		{
			return false;
		}
		string login = null;
		if (user != null)
		{
			login = user.LoginName;
		}
		SPEmailHandler.CheckListSecurity(m_List, sPFile.Item, login, m_List.ParentWeb, SPBasePermissions.DeleteListItems);
		return true;
	}

	private void AddStreamToFolder(SPFolder folder, SPEmailMessage message, string filename, Stream contentStream, SPUser user, bool overwrite)
	{
		try
		{
			int num = Math.Min(SPEmailHandler.MaxFullUrlLength - folder.ServerRelativeUrl.Length, 128);
			if (num < 1)
			{
				throw SPEmailHandler.MakePathTooLongException(folder.ServerRelativeUrl, 0, isFolder: false);
			}
			string text = SPEmailHandler.SanitizeFilename(filename, num);
			bool flag = false;
			SPFile sPFile;
			if (overwrite)
			{
				flag = CheckExistingFilePermissions(folder, text, user);
				sPFile = folder.Files.AddStreamInternal(text, contentStream, null, bIsMigrate: true, bIsPublish: false, bcheckRequiredProps: false, bAutoCheckoutOnInvalidData: false, bForceCreateVersion: false, null, user, user, DateTime.MinValue, DateTime.UtcNow, m_PropertyArray, null, bOverwrite: true, null, null, bSyncUpdate: false, out var virusCheckStatus, out var virusCheckMessage, out var _);
				if (virusCheckStatus != SPVirusCheckStatus.Clean && virusCheckStatus != SPVirusCheckStatus.Cleaned)
				{
					throw new SPException(virusCheckMessage);
				}
			}
			else
			{
				sPFile = AddUniqueFile(folder, text, contentStream, user);
			}
			if (!flag)
			{
				SPListItem item = sPFile.Item;
				SPEmailHandler.SetUserIdFields(message.Sender, user, item);
				SPEmailHandler.SetStandardHeaderFields(message, item);
				item.SystemUpdate();
			}
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS6874.Send(SPResource.GetString("EmailAttachmentError", m_List.Title, ex.Message));
		}
	}

	private static SPFolder EnsureSubfolder(SPFolder folder, string subfolderName, SPUser user)
	{
		int num = Math.Min((SPEmailHandler.MaxFullUrlLength - folder.ServerRelativeUrl.Length) / 2, 128);
		if (num < 1)
		{
			throw SPEmailHandler.MakePathTooLongException(folder.ServerRelativeUrl, 0, isFolder: true);
		}
		subfolderName = SPEmailHandler.SanitizeFilename(subfolderName, num);
		SPFolderCollection subFolders = folder.SubFolders;
		try
		{
			return subFolders[subfolderName];
		}
		catch (ArgumentException)
		{
			try
			{
				int userId = 0;
				if (user != null)
				{
					userId = user.ID;
				}
				return subFolders.AddInternal(subfolderName, userId);
			}
			catch (SPException ex2)
			{
				if (ex2.ErrorCode == -2130245276)
				{
					string subfolderName2;
					if (subfolderName.Length < num)
					{
						subfolderName2 = subfolderName + "0";
					}
					else
					{
						if (subfolderName.EndsWith("0", StringComparison.Ordinal))
						{
							throw;
						}
						subfolderName2 = subfolderName.Substring(0, subfolderName.Length - 1) + "0";
					}
					return EnsureSubfolder(folder, subfolderName2, user);
				}
				throw;
			}
		}
	}

	private SPFile AddUniqueFile(SPFolder folder, string filename, Stream contentStream, SPUser user)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filename);
		string extension = Path.GetExtension(filename);
		int num = Math.Min(SPEmailHandler.MaxFullUrlLength - folder.ServerRelativeUrl.Length, 128);
		if (num < 1)
		{
			throw SPEmailHandler.MakePathTooLongException(folder.ServerRelativeUrl, 0, isFolder: false);
		}
		SPVirusCheckStatus virusCheckStatus;
		string virusCheckMessage;
		string etagNew;
		return SPUtility.AddUniqueFile(fileNameWithoutExtension, extension, num, SPUtilityInternal.DisallowPoundPercentUnsafe(), delegate(string name)
		{
			SPFile result = folder.Files.AddStreamInternal(name, contentStream, null, bIsMigrate: true, bIsPublish: false, bcheckRequiredProps: false, bAutoCheckoutOnInvalidData: false, bForceCreateVersion: false, null, user, user, DateTime.MinValue, DateTime.MinValue, m_PropertyArray, string.Empty, bOverwrite: false, null, null, bSyncUpdate: false, out virusCheckStatus, out virusCheckMessage, out etagNew);
			if (virusCheckStatus != SPVirusCheckStatus.Clean && virusCheckStatus != SPVirusCheckStatus.Cleaned)
			{
				throw new SPException(virusCheckMessage);
			}
			return result;
		});
	}
}
