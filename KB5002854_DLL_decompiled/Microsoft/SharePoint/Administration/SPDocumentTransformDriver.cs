using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Web;
using Microsoft.HtmlTrans;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Administration;

internal class SPDocumentTransformDriver : IDisposable
{
	private enum FailureCase
	{
		Generic,
		TransformerNotFound,
		FileNotFound,
		FileTooBig,
		FileHasNoBits,
		CantGenerateTask,
		TransformerErrorWithInfo,
		TransformerErrorWithoutInfo,
		CantGetUniqueChildName,
		CantSaveChild
	}

	[Serializable]
	private class DTAlertUserException : SPException
	{
		public FailureCase fc;

		public object[] Values;

		public SPFileConversionResult tr = SPFileConversionResult.Failure;

		public DTAlertUserException(string strMessage)
			: base(strMessage)
		{
		}

		protected DTAlertUserException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}

	private HybridDictionary usersToDictionaries;

	internal SPDocumentTransformDriver()
	{
		usersToDictionaries = new HybridDictionary();
	}

	public void Dispose()
	{
		if (usersToDictionaries == null)
		{
			return;
		}
		foreach (DictionaryEntry usersToDictionary in usersToDictionaries)
		{
			HybridDictionary hybridDictionary = (HybridDictionary)usersToDictionary.Value;
			foreach (DictionaryEntry item in hybridDictionary)
			{
				SPSite sPSite = (SPSite)item.Value;
				sPSite.Dispose();
			}
		}
	}

	private SPSite GetSite(ExecutingTransformRequest etr)
	{
		if (etr.AccountName == null || etr.SiteUrl == null)
		{
			return null;
		}
		HybridDictionary hybridDictionary = null;
		SPSite sPSite = null;
		if (usersToDictionaries.Contains(etr.AccountName))
		{
			hybridDictionary = (HybridDictionary)usersToDictionaries[etr.AccountName];
		}
		else
		{
			hybridDictionary = new HybridDictionary();
			usersToDictionaries.Add(etr.AccountName, hybridDictionary);
		}
		if (hybridDictionary.Contains(etr.SiteUrl))
		{
			sPSite = (SPSite)hybridDictionary[etr.SiteUrl];
		}
		else
		{
			byte[] tokenFromLogin = SPUtility.GetTokenFromLogin(etr.SiteUrl, etr.AccountName);
			sPSite = new SPSite(etr.SiteUrl, new SPUserToken(tokenFromLogin));
			hybridDictionary.Add(etr.SiteUrl, sPSite);
		}
		return sPSite;
	}

	private SPWeb GetWeb(SPSite site, ExecutingTransformRequest etr)
	{
		if (site != null)
		{
			_ = etr.WebId;
			return site.OpenWeb(etr.WebId);
		}
		return null;
	}

	private ISPConversionProcessor GetTransformProcessor(ExecutingTransformRequest etr)
	{
		if (!string.IsNullOrEmpty(etr.HandlerAssembly) && !string.IsNullOrEmpty(etr.HandlerClass))
		{
			Assembly assembly = Assembly.Load(etr.HandlerAssembly);
			Type type = assembly.GetType(etr.HandlerClass, throwOnError: true, ignoreCase: false);
			return (ISPConversionProcessor)Activator.CreateInstance(type);
		}
		return null;
	}

	internal SPFile AddUniqueChildFile(SPFile parent, string filename, byte[] file)
	{
		SPFileCollection files = parent.Files;
		try
		{
			return files.Add(filename, file);
		}
		catch (SPException)
		{
			int num = new Random().Next(9000) + 1000;
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filename);
			string extension = Path.GetExtension(filename);
			try
			{
				return files.Add(fileNameWithoutExtension + " " + num.ToString(CultureInfo.InvariantCulture) + extension, file);
			}
			catch (SPException)
			{
				try
				{
					return files.Add(fileNameWithoutExtension + " " + Guid.NewGuid().ToString() + extension, file);
				}
				catch (SPException)
				{
				}
			}
		}
		return null;
	}

	internal SPFileConversionResult Transform(SPWebApplication wa, ExecutingTransformRequest etr)
	{
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Invalid comparison between Unknown and I4
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		SPFile sPFile = null;
		SPFolder sPFolder = null;
		bool flag = true;
		bool flag2 = true;
		SPFileConversionResult result = SPFileConversionResult.Failure;
		SPFile sPFile2 = null;
		SPTransformServer sPTransformServer = null;
		try
		{
			sPTransformServer = new SPTransformServer(wa.DocumentConversionsLoadBalancerUrl);
			if (!etr.Valid)
			{
				ULS.SendTraceTag(943220841u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", SPResource.GetString("DocConvErrInvalidRequestLog"));
				throw new InvalidOperationException(SPResource.GetString("DocConvErrInvalidRequestMsg"));
			}
			SPDocumentConverter sPDocumentConverter = null;
			byte[] array = null;
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			string empty4 = string.Empty;
			sPSite = GetSite(etr);
			if (sPSite == null)
			{
				ULS.SendTraceTag(913584691u, ULSCat.msoulscat_DocConv_Timer, ULSTraceLevel.Unexpected, "{0}", SPResource.GetString("DocConvErrInvalidSiteIdLog", etr.SiteId.ToString()));
				throw new SPException(SPResource.GetString("DocConvErrInvalidRequestMsg"));
			}
			sPWeb = GetWeb(sPSite, etr);
			if (sPWeb == null)
			{
				ULS.SendTraceTag(913584692u, ULSCat.msoulscat_DocConv_Timer, ULSTraceLevel.Unexpected, "{0}", SPResource.GetString("DocConvErrInvalidWebIdLog", etr.WebId.ToString()));
				throw new SPException(SPResource.GetString("DocConvErrInvalidRequestMsg"));
			}
			sPDocumentConverter = wa.DocumentConverters.GetConverter(etr.ConverterId);
			if (sPDocumentConverter == null)
			{
				DTAlertUserException ex = new DTAlertUserException(SPResource.GetString(sPWeb.Locale, "DocConvErrInvalidConverterIdLog"));
				ex.fc = FailureCase.TransformerNotFound;
				ex.Values = new object[1] { SPHttpUtility.HtmlEncode(etr.ConverterId.ToString()) };
				throw ex;
			}
			sPDocumentConverter.LanguageCulture = sPWeb.LanguageCulture;
			empty2 = sPDocumentConverter.App;
			empty3 = sPDocumentConverter.ConvertFrom;
			empty4 = sPDocumentConverter.ConvertTo;
			etr.ChildFileName = etr.NewFileName + "." + sPDocumentConverter.ConvertTo;
			sPFile2 = new SPFile(sPWeb, etr.FileId);
			if (sPFile2 == null || !sPFile2.Exists)
			{
				DTAlertUserException ex2 = new DTAlertUserException(SPResource.GetString(sPWeb.Locale, "DocConvErrFileNotFoundLog"));
				ex2.fc = FailureCase.FileNotFound;
				ex2.Values = new object[1] { SPHttpUtility.HtmlEncode(etr.FileId.ToString()) };
				throw ex2;
			}
			etr.ParentFileName = SPHttpUtility.HtmlEncode(sPFile2.Name);
			etr.ParentFileUrl = SPHttpUtility.HtmlEncode(new Uri(sPWeb.Url + '/' + sPFile2.Url).ToString());
			if (sPDocumentConverter.MaxFileSize != -1 && sPFile2.Length > sPDocumentConverter.MaxFileSize * 1024)
			{
				DTAlertUserException ex3 = new DTAlertUserException(SPResource.GetString(sPWeb.Locale, "DocConvErrFileTooBigLog", etr.ParentFileUrl, sPDocumentConverter.Name, sPFile2.Length / 1024, sPDocumentConverter.MaxFileSize));
				ex3.fc = FailureCase.FileTooBig;
				ex3.Values = new object[1] { etr.ParentFileUrlLinked };
				throw ex3;
			}
			try
			{
				Stream stream = sPFile2.OpenBinaryStream();
				if (stream.Seek(0L, SeekOrigin.Begin) == 0)
				{
					long length = stream.Length;
					array = new byte[length];
					if (stream.Read(array, 0, (int)length) != length)
					{
						array = null;
					}
				}
				if (array == null)
				{
					throw new SPException();
				}
			}
			catch (SPException ex4)
			{
				ULSEvent.eventULS5446.Send(ex4.Message);
				array = null;
			}
			if (array == null)
			{
				DTAlertUserException ex5 = new DTAlertUserException(SPResource.GetString(sPWeb.Locale, "DocConvErrFileContentsNotAvailableLog"));
				ex5.fc = FailureCase.FileHasNoBits;
				ex5.Values = new object[1] { etr.ParentFileUrlLinked };
				throw ex5;
			}
			empty = SPTransformUtilities.GenerateTaskName(sPFile2.Name);
			if (string.IsNullOrEmpty(empty) || sPTransformServer == null)
			{
				DTAlertUserException ex6 = new DTAlertUserException(SPResource.GetString(sPWeb.Locale, "DocConvErrNoTaskName"));
				ex6.fc = FailureCase.CantGenerateTask;
				ex6.Values = new object[1] { etr.ParentFileUrlLinked };
				throw ex6;
			}
			ISPConversionProcessor transformProcessor = GetTransformProcessor(etr);
			if (transformProcessor != null)
			{
				array = transformProcessor.PreProcess(etr, array);
			}
			int num = 0;
			CreateDCInfo val;
			do
			{
				val = sPTransformServer.ConvertFile(empty2, empty3, empty4, array, empty, etr.ConfigInfo, sPDocumentConverter.Timeout, fReturnFileBits: true);
				num++;
			}
			while ((int)val.ce != 0 && !val.HasMainFile && num < sPDocumentConverter.Retries);
			bool runDefaultPostProcessing = true;
			transformProcessor?.PostProcess(etr, val, out runDefaultPostProcessing);
			if ((int)val.ce == 9)
			{
				DTAlertUserException ex7 = new DTAlertUserException(SPResource.GetString(sPWeb.Locale, "DocConvErrConversionFailed"));
				ex7.fc = FailureCase.TransformerErrorWithoutInfo;
				ex7.Values = new object[1] { etr.ParentFileUrlLinked };
				ex7.tr = SPFileConversionResult.BackendUnavailable;
				throw ex7;
			}
			if (runDefaultPostProcessing)
			{
				if ((int)val.ce != 0 || !val.HasMainFile)
				{
					ULS.SendTraceTag(943220842u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", SPResource.GetString(sPWeb.Locale, "DocConvErrConversionFailedTrace", sPDocumentConverter.DisplayName, ((object)val.ce).ToString()));
					if (val.HasErrorString)
					{
						DTAlertUserException ex8 = new DTAlertUserException(SPResource.GetString(sPWeb.Locale, "DocConvErrConversionFailed"));
						ex8.fc = FailureCase.TransformerErrorWithInfo;
						ex8.Values = new object[2]
						{
							etr.ParentFileUrlLinked,
							SPHttpUtility.HtmlEncode(val.ErrorString)
						};
						throw ex8;
					}
					DTAlertUserException ex9 = new DTAlertUserException(SPResource.GetString(sPWeb.Locale, "DocConvErrConversionFailed"));
					ex9.fc = FailureCase.TransformerErrorWithoutInfo;
					ex9.Values = new object[1] { etr.ParentFileUrlLinked };
					throw ex9;
				}
				sPFile = AddUniqueChildFile(sPFile2, etr.ChildFileName, val.rgbMainFile);
				if (sPFile == null)
				{
					DTAlertUserException ex10 = new DTAlertUserException(SPResource.GetString(sPWeb.Locale, "DocConvErrFailedToSaveChildFile"));
					ex10.fc = FailureCase.CantSaveChild;
					ex10.Values = new object[1] { etr.ParentFileUrlLinked };
					throw ex10;
				}
				etr.ChildFileName = sPFile.Name;
				if (val.HasSupportingFiles)
				{
					try
					{
						sPFolder = sPFile.ParentFolder.SubFolders.Add(val.SupportingFolderName);
						for (int i = 0; i < val.rgSupportingFileNames.Length; i++)
						{
							sPFolder.Files.Add(val.rgSupportingFileNames[i], val.rgrgbSupportingFiles[i]);
						}
					}
					catch (SPException ex11)
					{
						ULSEvent.eventULS5447.Send(ex11.Message);
						DTAlertUserException ex12 = new DTAlertUserException(SPResource.GetString(sPWeb.Locale, "DocConvErrFailedToSaveChildFile"));
						ex12.fc = FailureCase.CantSaveChild;
						ex12.Values = new object[1] { etr.ParentFileUrlLinked };
						throw ex12;
					}
				}
				etr.ChildFileUrl = SPHttpUtility.HtmlEncode(new Uri(sPWeb.Url + '/' + sPFile.Url).ToString());
				bool flag3 = false;
				bool flag4 = false;
				if (sPFile2.Item.HasUniqueRoleAssignments)
				{
					sPFile.Item.BreakRoleInheritance(copyRoleAssignments: false);
					if (sPFolder != null && sPFolder.Item != null)
					{
						sPFolder.Item.BreakRoleInheritance(copyRoleAssignments: false);
					}
					SPPrincipal member = sPFile.Item.RoleAssignments[0].Member;
					SPRoleDefinition roleDefinition = sPFile.Item.RoleAssignments[0].RoleDefinitionBindings[0];
					bool flag5 = true;
					SPPrincipal sPPrincipal = null;
					SPRoleDefinition roleDefinition2 = null;
					bool flag6 = false;
					if (sPFolder != null && sPFolder.Item != null)
					{
						sPPrincipal = sPFolder.Item.RoleAssignments[0].Member;
						roleDefinition2 = sPFolder.Item.RoleAssignments[0].RoleDefinitionBindings[0];
						flag6 = true;
					}
					foreach (SPRoleAssignment roleAssignment in sPFile2.Item.RoleAssignments)
					{
						if (flag5 && roleAssignment.Member.ID == member.ID && roleAssignment.RoleDefinitionBindings.Contains(roleDefinition))
						{
							flag5 = false;
						}
						sPFile.Item.RoleAssignments.Add(roleAssignment);
						if (sPFolder != null && sPFolder.Item != null)
						{
							if (flag6 && roleAssignment.Member.ID == sPPrincipal.ID && roleAssignment.RoleDefinitionBindings.Contains(roleDefinition2))
							{
								flag6 = false;
							}
							sPFolder.Item.RoleAssignments.Add(roleAssignment);
						}
					}
					if (flag5)
					{
						SPRoleAssignment assignmentByPrincipal = sPFile.Item.RoleAssignments.GetAssignmentByPrincipal(member);
						assignmentByPrincipal.RoleDefinitionBindings.Remove(roleDefinition);
						assignmentByPrincipal.Update();
					}
					if (flag6 && sPFolder != null && sPFolder.Item != null)
					{
						SPRoleAssignment assignmentByPrincipal2 = sPFolder.Item.RoleAssignments.GetAssignmentByPrincipal(member);
						assignmentByPrincipal2.RoleDefinitionBindings.Remove(roleDefinition);
						assignmentByPrincipal2.Update();
					}
					flag3 = true;
					flag4 = true;
				}
				foreach (SPField field in sPFile2.Item.Fields)
				{
					if (!field.ReadOnlyField && !field.Hidden && sPFile.Item[field.InternalName] == null && sPFile2.Item[field.InternalName] != null)
					{
						sPFile.Item[field.InternalName] = sPFile2.Item[field.InternalName];
						flag3 = true;
					}
				}
				if (flag3)
				{
					sPFile.Item.SystemUpdate();
				}
				if (flag4 && sPFolder != null && sPFolder.Item != null)
				{
					sPFolder.Item.SystemUpdate();
				}
				SetRelationship(sPWeb, sPFile, sPFile2, etr.ConverterId);
				sPTransformServer.TriggerConversionEventReceivers(sPFile2, sPFile, sPWeb.CurrentUser);
				flag2 = false;
				flag = false;
				if (etr.SendNotification)
				{
					Uri uri = new Uri(sPWeb.Url + '/' + sPFile2.ParentFolder.Url);
					string mailBody = "<HTML><BODY>" + SPResource.GetString(sPWeb.Locale, "DocTransformsAlertBodyHeader", etr.ChildFileNameLinked) + "<BR><BR><a href=\"" + SPHttpUtility.HtmlEncode(uri.ToString()) + "\">" + SPHttpUtility.HtmlEncode(sPFile2.ParentFolder.Name) + "</a><BR>" + SPResource.GetString(sPWeb.Locale, "DocTransformsAlertBodyViewConvertedFile", etr.ChildFileNameLinked) + "<BR>" + SPResource.GetString(sPWeb.Locale, "DocTransformsAlertBodyViewOriginalFile", etr.ParentFileNameLinked) + "</BODY></HTML>";
					SendEmail(etr.PeopleToAlert, SPResource.GetString(sPWeb.Locale, "DocTransformsAlertSubject", etr.ChildFileName), mailBody, etr.SendACopy ? val.rgbMainFile : null, sPFile.Name, wa);
				}
			}
			result = SPFileConversionResult.Success;
		}
		catch (DTAlertUserException ex13)
		{
			ULSEvent.eventULS5448.Send(ex13.Message);
			if (sPWeb != null && etr != null && wa != null)
			{
				FailAndAlertUser(sPWeb.CurrentUser, sPWeb.Locale, string.IsNullOrEmpty(etr.ChildFileName) ? etr.NewFileName : etr.ChildFileName, wa, etr.SendNotification, ex13.fc, ex13.Values);
			}
			result = ex13.tr;
		}
		catch (Exception ex14)
		{
			if (sPWeb != null && etr != null && wa != null)
			{
				FailAndAlertUser(sPWeb.CurrentUser, sPWeb.Locale, string.IsNullOrEmpty(etr.ChildFileName) ? etr.NewFileName : etr.ChildFileName, wa, etr.SendNotification, FailureCase.Generic, etr.NewFileName);
			}
			ULSEvent.eventULS5449.Send(ex14.Message);
			throw;
		}
		finally
		{
			if (flag)
			{
				sPFile?.Delete();
				sPFolder?.Delete();
			}
			if (flag2 && sPTransformServer != null && sPFile2 != null && sPWeb != null && sPWeb.CurrentUser != null)
			{
				sPTransformServer.TriggerConversionEventReceivers(sPFile2, null, sPWeb.CurrentUser);
			}
			sPWeb?.Close();
		}
		return result;
	}

	private void FailAndAlertUser(SPUser user, CultureInfo locale, string ChildFileName, SPWebApplication waa, bool sendEmail, FailureCase fc, params object[] values)
	{
		string mailSubject = SPResource.GetString(locale, "DocTransformsAlertFailedSubject", ChildFileName);
		string text = string.Empty;
		switch (fc)
		{
		case FailureCase.Generic:
			text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgGeneric", values);
			break;
		case FailureCase.TransformerNotFound:
			text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgTransformerNotFound", values);
			break;
		case FailureCase.FileNotFound:
			text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgFileNotFound", values);
			break;
		case FailureCase.FileTooBig:
			text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgFileTooBig", values);
			break;
		case FailureCase.FileHasNoBits:
			text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgFileHasNoBits", values);
			break;
		case FailureCase.CantGenerateTask:
			text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgNoTask", values);
			break;
		case FailureCase.TransformerErrorWithInfo:
			text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgTransformerErrorWithExtraInfo", values);
			break;
		case FailureCase.TransformerErrorWithoutInfo:
			text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgTransformerErrorWithoutExtraInfo", values);
			break;
		case FailureCase.CantGetUniqueChildName:
			text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgCantGetUniqueChildName", values);
			break;
		case FailureCase.CantSaveChild:
			text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgCantSaveChild", values);
			break;
		}
		if (sendEmail)
		{
			SendEmail(user.Email, mailSubject, text, null, ChildFileName, waa);
		}
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(926246260u, ULSCat.msoulscat_DocConv_Timer, ULSTraceLevel.High, "{0}", text);
		}
	}

	private void SendEmail(string MailTo, string MailSubject, string MailBody, byte[] ChildFileBits, string ChildFileName, SPWebApplication wwa)
	{
		if (wwa.OutboundMailServiceInstance == null || string.IsNullOrEmpty(wwa.OutboundMailSenderAddress) || string.IsNullOrEmpty(MailTo) || string.IsNullOrEmpty(MailSubject) || string.IsNullOrEmpty(MailBody))
		{
			return;
		}
		DirectoryInfo directoryInfo = null;
		System.Net.Mail.MailMessage mailMessage = null;
		try
		{
			mailMessage = new System.Net.Mail.MailMessage(wwa.OutboundMailSenderAddress, MailTo);
			mailMessage.IsBodyHtml = true;
			mailMessage.BodyEncoding = Encoding.UTF8;
			mailMessage.Body = MailBody;
			mailMessage.Subject = MailSubject;
			if (ChildFileBits != null)
			{
				Attachment attachment = null;
				string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
				string path;
				do
				{
					path = Path.Combine(folderPath, Guid.NewGuid().ToString());
				}
				while (Directory.Exists(path));
				directoryInfo = Directory.CreateDirectory(path);
				if (directoryInfo != null && directoryInfo.Exists)
				{
					string text = Path.Combine(directoryInfo.FullName, ChildFileName);
					FileStream fileStream = File.Open(text, FileMode.Create);
					fileStream.Write(ChildFileBits, 0, ChildFileBits.Length);
					fileStream.Close();
					attachment = new Attachment(text);
					mailMessage.Attachments.Add(attachment);
				}
			}
			SPMailMessageHelper.SendMailMessage(wwa, mailMessage);
		}
		catch (HttpException ex)
		{
			ULSEvent.eventULS5450.Send(ex.Message);
		}
		catch (IOException ex2)
		{
			ULSEvent.eventULS5451.Send(ex2.Message);
		}
		catch (ObjectDisposedException ex3)
		{
			ULSEvent.eventULS5452.Send(ex3.Message);
		}
		catch (SmtpFailedRecipientsException ex4)
		{
			ULSEvent.eventULS5453.Send(ex4.Message);
		}
		finally
		{
			mailMessage?.Dispose();
			if (directoryInfo != null && directoryInfo.Exists)
			{
				directoryInfo.Delete(recursive: true);
			}
		}
	}

	private bool SetRelationship(SPWeb Web, SPFile ChildFile, SPFile ParentFile, Guid TransformerId)
	{
		Utility.SplitUrl(Utility.CanonicalizeFullOrRelativeUrl(ParentFile.ServerRelativeUrl, includeQueryString: false), out var dirName, out var leafName);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DTSetRelationship(Web.Site.ID, dirName, (byte)ChildFile.Level, ChildFile.Name, (byte)ParentFile.Level, leafName, TransformerId, ParentFile.UIVersion);
		Web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		return sPSqlCommand.ReturnValue == 0;
	}
}
