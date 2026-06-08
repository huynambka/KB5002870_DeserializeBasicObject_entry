using System;
using System.Collections;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001350 RID: 4944
	internal class SPDocLibEmailHandler : SPEmailHandler
	{
		// Token: 0x0600C59A RID: 50586 RVA: 0x004FAD88 File Offset: 0x004F8F88
		public SPDocLibEmailHandler(SPList list)
		{
			this.m_List = list;
			SPUtility.UpdateArrayFromHashtable(ref this.m_PropertyArray, new Hashtable(1) { { "vti_createdfromemail", "true" } });
		}

		// Token: 0x0600C59B RID: 50587 RVA: 0x004FADC8 File Offset: 0x004F8FC8
		public override SPEmailHandlerResult ProcessMessage(SPEmailMessage message)
		{
			object obj = this.m_List.RootFolder.Properties["vti_emailsavemeetings"];
			if ((obj == null || 1 != (int)obj) && SPEmailHandler.IsMeetingInvitation(message))
			{
				return SPEmailHandlerResult.DeleteMessageNow;
			}
			object obj2 = this.m_List.RootFolder.Properties["vti_emailoverwrite"];
			bool flag = obj2 != null && 1 == (int)obj2;
			object obj3 = this.m_List.RootFolder.Properties["vti_emailsaveoriginal"];
			bool flag2 = obj3 != null && 1 == (int)obj3;
			SPBasePermissions spbasePermissions = SPBasePermissions.AddListItems;
			SPBasePermissions spbasePermissions2 = SPBasePermissions.EmptyMask;
			SPUser spuser = SPEmailHandler.EnsureUserAndCheckPermissions(this.m_List, null, this.m_List.ParentWeb, message.Sender, spbasePermissions, out spbasePermissions2);
			string text = this.m_List.RootFolder.Properties["vti_emailattachmentfolders"] as string;
			string text2;
			SPFolder spfolder;
			if ((text2 = text) != null)
			{
				if (text2 == "sender")
				{
					spfolder = SPDocLibEmailHandler.EnsureSubfolder(this.m_List.RootFolder, message.Headers["from"], spuser);
					goto IL_016A;
				}
				if (text2 == "subject")
				{
					spfolder = SPDocLibEmailHandler.EnsureSubfolder(this.m_List.RootFolder, message.Headers["subject"], spuser);
					goto IL_016A;
				}
				if (!(text2 == "root"))
				{
				}
			}
			spfolder = this.m_List.RootFolder;
			IL_016A:
			SPListItem item = spfolder.Item;
			if (item != null)
			{
				string text3 = null;
				if (spuser != null)
				{
					text3 = spuser.LoginName;
				}
				spbasePermissions2 = SPEmailHandler.CheckListSecurity(this.m_List, item, text3, this.m_List.ParentWeb, SPBasePermissions.AddListItems);
			}
			if (flag2)
			{
				Stream messageStream = message.MessageStream;
				long position = messageStream.Position;
				messageStream.Seek(0L, SeekOrigin.Begin);
				string text4 = message.Headers["subject"];
				if (string.IsNullOrEmpty(text4))
				{
					text4 = "Original Message";
				}
				text4 += ".eml";
				this.AddStreamToFolder(spfolder, message, text4, messageStream, spuser, false);
				messageStream.Seek(position, SeekOrigin.Begin);
			}
			bool flag3 = (spbasePermissions2 & SPBasePermissions.AddAndCustomizePages) == SPBasePermissions.EmptyMask;
			SPFileExtensionsCollection spfileExtensionsCollection = null;
			if (flag3)
			{
				spfileExtensionsCollection = this.m_List.ParentWeb.Site.WebApplication.InternalWebFileExtensions;
			}
			foreach (object obj4 in message.Attachments)
			{
				SPEmailAttachment spemailAttachment = (SPEmailAttachment)obj4;
				string text5 = spemailAttachment.FileName;
				if (!string.Equals(text5, "winmail.dat", StringComparison.OrdinalIgnoreCase) || !(spemailAttachment.ContentType == "application/ms-tnef"))
				{
					if (text5 == null && string.Equals(spemailAttachment.ContentType, "message/rfc822", StringComparison.OrdinalIgnoreCase))
					{
						try
						{
							SPEmailMessage spemailMessage = new SPEmailMessage(spemailAttachment.ContentStream, null);
							text5 = spemailMessage.Headers["subject"] + ".eml";
						}
						catch
						{
						}
					}
					if (!string.IsNullOrEmpty(text5) && (!flag3 || !spfileExtensionsCollection.ContainExtension(Path.GetExtension(SPEmailHandler.SanitizeFilename(text5, SPEmailHandler.MaxFullUrlLength)))))
					{
						this.AddStreamToFolder(spfolder, message, text5, spemailAttachment.ContentStream, spuser, flag);
					}
				}
			}
			return SPEmailHandlerResult.DeleteMessageNow;
		}

		// Token: 0x0600C59C RID: 50588 RVA: 0x004FB12C File Offset: 0x004F932C
		public override void FinishBatch()
		{
		}

		// Token: 0x0600C59D RID: 50589 RVA: 0x004FB12E File Offset: 0x004F932E
		public override void LogSuccess()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EMAILHANDLEDOCLIB);
		}

		// Token: 0x0600C59E RID: 50590 RVA: 0x004FB13A File Offset: 0x004F933A
		public override void LogFailure()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EMAILWARNDOCLIB);
		}

		// Token: 0x0600C59F RID: 50591 RVA: 0x004FB148 File Offset: 0x004F9348
		public override void EnsureFields()
		{
			SPFieldCollection fields = this.m_List.Fields;
			foreach (Guid guid in SPEmailHandler.EmailFields)
			{
				SPEmailHandler.EnsureField(fields, guid);
			}
		}

		// Token: 0x0600C5A0 RID: 50592 RVA: 0x004FB18C File Offset: 0x004F938C
		private bool CheckExistingFilePermissions(SPFolder folder, string filename, SPUser user)
		{
			SPFile spfile;
			try
			{
				spfile = folder.Files[filename];
			}
			catch (ArgumentException)
			{
				return false;
			}
			string text = null;
			if (user != null)
			{
				text = user.LoginName;
			}
			SPEmailHandler.CheckListSecurity(this.m_List, spfile.Item, text, this.m_List.ParentWeb, SPBasePermissions.DeleteListItems);
			return true;
		}

		// Token: 0x0600C5A1 RID: 50593 RVA: 0x004FB1EC File Offset: 0x004F93EC
		private void AddStreamToFolder(SPFolder folder, SPEmailMessage message, string filename, Stream contentStream, SPUser user, bool overwrite)
		{
			try
			{
				int num = Math.Min(SPEmailHandler.MaxFullUrlLength - folder.ServerRelativeUrl.Length, 128);
				if (num < 1)
				{
					throw SPEmailHandler.MakePathTooLongException(folder.ServerRelativeUrl, 0, false);
				}
				string text = SPEmailHandler.SanitizeFilename(filename, num);
				bool flag = false;
				SPFile spfile;
				if (overwrite)
				{
					flag = this.CheckExistingFilePermissions(folder, text, user);
					SPVirusCheckStatus spvirusCheckStatus;
					string text2;
					string text3;
					spfile = folder.Files.AddStreamInternal(text, contentStream, null, true, false, false, false, false, null, user, user, DateTime.MinValue, DateTime.UtcNow, this.m_PropertyArray, null, true, null, null, false, out spvirusCheckStatus, out text2, out text3);
					if (spvirusCheckStatus != SPVirusCheckStatus.Clean && spvirusCheckStatus != SPVirusCheckStatus.Cleaned)
					{
						throw new SPException(text2);
					}
				}
				else
				{
					spfile = this.AddUniqueFile(folder, text, contentStream, user);
				}
				if (!flag)
				{
					SPListItem item = spfile.Item;
					SPEmailHandler.SetUserIdFields(message.Sender, user, item);
					SPEmailHandler.SetStandardHeaderFields(message, item);
					item.SystemUpdate();
				}
			}
			catch (Exception ex)
			{
				ULSEvent.eventULS6874.Send(SPResource.GetString("EmailAttachmentError", new object[]
				{
					this.m_List.Title,
					ex.Message
				}));
			}
		}

		// Token: 0x0600C5A2 RID: 50594 RVA: 0x004FB30C File Offset: 0x004F950C
		private static SPFolder EnsureSubfolder(SPFolder folder, string subfolderName, SPUser user)
		{
			int num = Math.Min((SPEmailHandler.MaxFullUrlLength - folder.ServerRelativeUrl.Length) / 2, 128);
			if (num < 1)
			{
				throw SPEmailHandler.MakePathTooLongException(folder.ServerRelativeUrl, 0, true);
			}
			subfolderName = SPEmailHandler.SanitizeFilename(subfolderName, num);
			SPFolderCollection subFolders = folder.SubFolders;
			SPFolder spfolder;
			try
			{
				spfolder = subFolders[subfolderName];
			}
			catch (ArgumentException)
			{
				try
				{
					int num2 = 0;
					if (user != null)
					{
						num2 = user.ID;
					}
					spfolder = subFolders.AddInternal(subfolderName, num2);
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode != -2130245276)
					{
						throw;
					}
					string text;
					if (subfolderName.Length < num)
					{
						text = subfolderName + "0";
					}
					else
					{
						if (subfolderName.EndsWith("0", StringComparison.Ordinal))
						{
							throw;
						}
						text = subfolderName.Substring(0, subfolderName.Length - 1) + "0";
					}
					spfolder = SPDocLibEmailHandler.EnsureSubfolder(folder, text, user);
				}
			}
			return spfolder;
		}

		// Token: 0x0600C5A3 RID: 50595 RVA: 0x004FB48C File Offset: 0x004F968C
		private SPFile AddUniqueFile(SPFolder folder, string filename, Stream contentStream, SPUser user)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filename);
			string extension = Path.GetExtension(filename);
			int num = Math.Min(SPEmailHandler.MaxFullUrlLength - folder.ServerRelativeUrl.Length, 128);
			if (num < 1)
			{
				throw SPEmailHandler.MakePathTooLongException(folder.ServerRelativeUrl, 0, false);
			}
			SPVirusCheckStatus virusCheckStatus;
			string virusCheckMessage;
			string etagNew;
			return SPUtility.AddUniqueFile<SPFile>(fileNameWithoutExtension, extension, num, SPUtilityInternal.DisallowPoundPercentUnsafe(), delegate(string name)
			{
				SPFile spfile = folder.Files.AddStreamInternal(name, contentStream, null, true, false, false, false, false, null, user, user, DateTime.MinValue, DateTime.MinValue, this.m_PropertyArray, string.Empty, false, null, null, false, out virusCheckStatus, out virusCheckMessage, out etagNew);
				if (virusCheckStatus != SPVirusCheckStatus.Clean && virusCheckStatus != SPVirusCheckStatus.Cleaned)
				{
					throw new SPException(virusCheckMessage);
				}
				return spfile;
			});
		}

		// Token: 0x04007469 RID: 29801
		private const string SenderFolders = "sender";

		// Token: 0x0400746A RID: 29802
		private const string SubjectFolders = "subject";

		// Token: 0x0400746B RID: 29803
		private const string RootFolder = "root";

		// Token: 0x0400746C RID: 29804
		private SPList m_List;

		// Token: 0x0400746D RID: 29805
		private object m_PropertyArray;
	}
}
