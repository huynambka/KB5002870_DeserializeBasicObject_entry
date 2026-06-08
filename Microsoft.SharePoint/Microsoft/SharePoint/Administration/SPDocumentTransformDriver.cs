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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A89 RID: 2697
	internal class SPDocumentTransformDriver : IDisposable
	{
		// Token: 0x06007323 RID: 29475 RVA: 0x00350680 File Offset: 0x0034E880
		internal SPDocumentTransformDriver()
		{
			this.usersToDictionaries = new HybridDictionary();
		}

		// Token: 0x06007324 RID: 29476 RVA: 0x00350694 File Offset: 0x0034E894
		public void Dispose()
		{
			if (this.usersToDictionaries != null)
			{
				foreach (object obj in this.usersToDictionaries)
				{
					HybridDictionary hybridDictionary = (HybridDictionary)((DictionaryEntry)obj).Value;
					foreach (object obj2 in hybridDictionary)
					{
						SPSite spsite = (SPSite)((DictionaryEntry)obj2).Value;
						spsite.Dispose();
					}
				}
			}
		}

		// Token: 0x06007325 RID: 29477 RVA: 0x0035075C File Offset: 0x0034E95C
		private SPSite GetSite(ExecutingTransformRequest etr)
		{
			if (etr.AccountName == null || etr.SiteUrl == null)
			{
				return null;
			}
			HybridDictionary hybridDictionary;
			if (this.usersToDictionaries.Contains(etr.AccountName))
			{
				hybridDictionary = (HybridDictionary)this.usersToDictionaries[etr.AccountName];
			}
			else
			{
				hybridDictionary = new HybridDictionary();
				this.usersToDictionaries.Add(etr.AccountName, hybridDictionary);
			}
			SPSite spsite;
			if (hybridDictionary.Contains(etr.SiteUrl))
			{
				spsite = (SPSite)hybridDictionary[etr.SiteUrl];
			}
			else
			{
				byte[] tokenFromLogin = SPUtility.GetTokenFromLogin(etr.SiteUrl, etr.AccountName);
				spsite = new SPSite(etr.SiteUrl, new SPUserToken(tokenFromLogin));
				hybridDictionary.Add(etr.SiteUrl, spsite);
			}
			return spsite;
		}

		// Token: 0x06007326 RID: 29478 RVA: 0x00350817 File Offset: 0x0034EA17
		private SPWeb GetWeb(SPSite site, ExecutingTransformRequest etr)
		{
			if (site != null)
			{
				Guid webId = etr.WebId;
				return site.OpenWeb(etr.WebId);
			}
			return null;
		}

		// Token: 0x06007327 RID: 29479 RVA: 0x00350834 File Offset: 0x0034EA34
		private ISPConversionProcessor GetTransformProcessor(ExecutingTransformRequest etr)
		{
			if (!string.IsNullOrEmpty(etr.HandlerAssembly) && !string.IsNullOrEmpty(etr.HandlerClass))
			{
				Assembly assembly = Assembly.Load(etr.HandlerAssembly);
				Type type = assembly.GetType(etr.HandlerClass, true, false);
				return (ISPConversionProcessor)Activator.CreateInstance(type);
			}
			return null;
		}

		// Token: 0x06007328 RID: 29480 RVA: 0x00350884 File Offset: 0x0034EA84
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

		// Token: 0x06007329 RID: 29481 RVA: 0x0035094C File Offset: 0x0034EB4C
		internal SPFileConversionResult Transform(SPWebApplication wa, ExecutingTransformRequest etr)
		{
			SPWeb spweb = null;
			SPFile spfile = null;
			SPFolder spfolder = null;
			bool flag = true;
			bool flag2 = true;
			SPFileConversionResult spfileConversionResult = SPFileConversionResult.Failure;
			SPFile spfile2 = null;
			SPTransformServer sptransformServer = null;
			try
			{
				sptransformServer = new SPTransformServer(wa.DocumentConversionsLoadBalancerUrl);
				if (!etr.Valid)
				{
					ULS.SendTraceTag(943220841U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { SPResource.GetString("DocConvErrInvalidRequestLog", new object[0]) });
					throw new InvalidOperationException(SPResource.GetString("DocConvErrInvalidRequestMsg", new object[0]));
				}
				SPDocumentConverter spdocumentConverter = null;
				byte[] array = null;
				string text = string.Empty;
				string text2 = string.Empty;
				string text3 = string.Empty;
				string text4 = string.Empty;
				SPSite site = this.GetSite(etr);
				if (site == null)
				{
					ULS.SendTraceTag(913584691U, ULSCat.msoulscat_DocConv_Timer, ULSTraceLevel.Unexpected, "{0}", new object[] { SPResource.GetString("DocConvErrInvalidSiteIdLog", new object[] { etr.SiteId.ToString() }) });
					throw new SPException(SPResource.GetString("DocConvErrInvalidRequestMsg", new object[0]));
				}
				spweb = this.GetWeb(site, etr);
				if (spweb == null)
				{
					ULS.SendTraceTag(913584692U, ULSCat.msoulscat_DocConv_Timer, ULSTraceLevel.Unexpected, "{0}", new object[] { SPResource.GetString("DocConvErrInvalidWebIdLog", new object[] { etr.WebId.ToString() }) });
					throw new SPException(SPResource.GetString("DocConvErrInvalidRequestMsg", new object[0]));
				}
				spdocumentConverter = wa.DocumentConverters.GetConverter(etr.ConverterId);
				if (spdocumentConverter == null)
				{
					throw new SPDocumentTransformDriver.DTAlertUserException(SPResource.GetString(spweb.Locale, "DocConvErrInvalidConverterIdLog", new object[0]))
					{
						fc = SPDocumentTransformDriver.FailureCase.TransformerNotFound,
						Values = new object[] { SPHttpUtility.HtmlEncode(etr.ConverterId.ToString()) }
					};
				}
				spdocumentConverter.LanguageCulture = spweb.LanguageCulture;
				text2 = spdocumentConverter.App;
				text3 = spdocumentConverter.ConvertFrom;
				text4 = spdocumentConverter.ConvertTo;
				etr.ChildFileName = etr.NewFileName + "." + spdocumentConverter.ConvertTo;
				spfile2 = new SPFile(spweb, etr.FileId);
				if (spfile2 == null || !spfile2.Exists)
				{
					throw new SPDocumentTransformDriver.DTAlertUserException(SPResource.GetString(spweb.Locale, "DocConvErrFileNotFoundLog", new object[0]))
					{
						fc = SPDocumentTransformDriver.FailureCase.FileNotFound,
						Values = new object[] { SPHttpUtility.HtmlEncode(etr.FileId.ToString()) }
					};
				}
				etr.ParentFileName = SPHttpUtility.HtmlEncode(spfile2.Name);
				etr.ParentFileUrl = SPHttpUtility.HtmlEncode(new Uri(spweb.Url + '/' + spfile2.Url).ToString());
				if (spdocumentConverter.MaxFileSize != -1 && spfile2.Length > (long)(spdocumentConverter.MaxFileSize * 1024))
				{
					throw new SPDocumentTransformDriver.DTAlertUserException(SPResource.GetString(spweb.Locale, "DocConvErrFileTooBigLog", new object[]
					{
						etr.ParentFileUrl,
						spdocumentConverter.Name,
						spfile2.Length / 1024L,
						spdocumentConverter.MaxFileSize
					}))
					{
						fc = SPDocumentTransformDriver.FailureCase.FileTooBig,
						Values = new object[] { etr.ParentFileUrlLinked }
					};
				}
				try
				{
					Stream stream = spfile2.OpenBinaryStream();
					if (stream.Seek(0L, SeekOrigin.Begin) == 0L)
					{
						long length = stream.Length;
						array = new byte[length];
						if ((long)stream.Read(array, 0, (int)length) != length)
						{
							array = null;
						}
					}
					if (array == null)
					{
						throw new SPException();
					}
				}
				catch (SPException ex)
				{
					ULSEvent.eventULS5446.Send(ex.Message);
					array = null;
				}
				if (array == null)
				{
					throw new SPDocumentTransformDriver.DTAlertUserException(SPResource.GetString(spweb.Locale, "DocConvErrFileContentsNotAvailableLog", new object[0]))
					{
						fc = SPDocumentTransformDriver.FailureCase.FileHasNoBits,
						Values = new object[] { etr.ParentFileUrlLinked }
					};
				}
				text = SPTransformUtilities.GenerateTaskName(spfile2.Name);
				if (string.IsNullOrEmpty(text) || sptransformServer == null)
				{
					throw new SPDocumentTransformDriver.DTAlertUserException(SPResource.GetString(spweb.Locale, "DocConvErrNoTaskName", new object[0]))
					{
						fc = SPDocumentTransformDriver.FailureCase.CantGenerateTask,
						Values = new object[] { etr.ParentFileUrlLinked }
					};
				}
				ISPConversionProcessor transformProcessor = this.GetTransformProcessor(etr);
				if (transformProcessor != null)
				{
					array = transformProcessor.PreProcess(etr, array);
				}
				int num = 0;
				CreateDCInfo createDCInfo;
				do
				{
					createDCInfo = sptransformServer.ConvertFile(text2, text3, text4, array, text, etr.ConfigInfo, spdocumentConverter.Timeout, true);
					num++;
				}
				while (createDCInfo.ce != CreationErrorType.CE_NONE && !createDCInfo.HasMainFile && num < spdocumentConverter.Retries);
				bool flag3 = true;
				if (transformProcessor != null)
				{
					transformProcessor.PostProcess(etr, createDCInfo, out flag3);
				}
				if (createDCInfo.ce == CreationErrorType.CE_BACKENDUNAVAILABLE)
				{
					throw new SPDocumentTransformDriver.DTAlertUserException(SPResource.GetString(spweb.Locale, "DocConvErrConversionFailed", new object[0]))
					{
						fc = SPDocumentTransformDriver.FailureCase.TransformerErrorWithoutInfo,
						Values = new object[] { etr.ParentFileUrlLinked },
						tr = SPFileConversionResult.BackendUnavailable
					};
				}
				if (flag3)
				{
					if (createDCInfo.ce != CreationErrorType.CE_NONE || !createDCInfo.HasMainFile)
					{
						ULS.SendTraceTag(943220842U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { SPResource.GetString(spweb.Locale, "DocConvErrConversionFailedTrace", new object[]
						{
							spdocumentConverter.DisplayName,
							createDCInfo.ce.ToString()
						}) });
						if (createDCInfo.HasErrorString)
						{
							throw new SPDocumentTransformDriver.DTAlertUserException(SPResource.GetString(spweb.Locale, "DocConvErrConversionFailed", new object[0]))
							{
								fc = SPDocumentTransformDriver.FailureCase.TransformerErrorWithInfo,
								Values = new object[]
								{
									etr.ParentFileUrlLinked,
									SPHttpUtility.HtmlEncode(createDCInfo.ErrorString)
								}
							};
						}
						throw new SPDocumentTransformDriver.DTAlertUserException(SPResource.GetString(spweb.Locale, "DocConvErrConversionFailed", new object[0]))
						{
							fc = SPDocumentTransformDriver.FailureCase.TransformerErrorWithoutInfo,
							Values = new object[] { etr.ParentFileUrlLinked }
						};
					}
					else
					{
						spfile = this.AddUniqueChildFile(spfile2, etr.ChildFileName, createDCInfo.rgbMainFile);
						if (spfile == null)
						{
							throw new SPDocumentTransformDriver.DTAlertUserException(SPResource.GetString(spweb.Locale, "DocConvErrFailedToSaveChildFile", new object[0]))
							{
								fc = SPDocumentTransformDriver.FailureCase.CantSaveChild,
								Values = new object[] { etr.ParentFileUrlLinked }
							};
						}
						etr.ChildFileName = spfile.Name;
						if (createDCInfo.HasSupportingFiles)
						{
							try
							{
								spfolder = spfile.ParentFolder.SubFolders.Add(createDCInfo.SupportingFolderName);
								for (int i = 0; i < createDCInfo.rgSupportingFileNames.Length; i++)
								{
									spfolder.Files.Add(createDCInfo.rgSupportingFileNames[i], createDCInfo.rgrgbSupportingFiles[i]);
								}
							}
							catch (SPException ex2)
							{
								ULSEvent.eventULS5447.Send(ex2.Message);
								throw new SPDocumentTransformDriver.DTAlertUserException(SPResource.GetString(spweb.Locale, "DocConvErrFailedToSaveChildFile", new object[0]))
								{
									fc = SPDocumentTransformDriver.FailureCase.CantSaveChild,
									Values = new object[] { etr.ParentFileUrlLinked }
								};
							}
						}
						etr.ChildFileUrl = SPHttpUtility.HtmlEncode(new Uri(spweb.Url + '/' + spfile.Url).ToString());
						bool flag4 = false;
						bool flag5 = false;
						if (spfile2.Item.HasUniqueRoleAssignments)
						{
							spfile.Item.BreakRoleInheritance(false);
							if (spfolder != null && spfolder.Item != null)
							{
								spfolder.Item.BreakRoleInheritance(false);
							}
							SPPrincipal member = spfile.Item.RoleAssignments[0].Member;
							SPRoleDefinition sproleDefinition = spfile.Item.RoleAssignments[0].RoleDefinitionBindings[0];
							bool flag6 = true;
							SPPrincipal spprincipal = null;
							SPRoleDefinition sproleDefinition2 = null;
							bool flag7 = false;
							if (spfolder != null && spfolder.Item != null)
							{
								spprincipal = spfolder.Item.RoleAssignments[0].Member;
								sproleDefinition2 = spfolder.Item.RoleAssignments[0].RoleDefinitionBindings[0];
								flag7 = true;
							}
							foreach (object obj in spfile2.Item.RoleAssignments)
							{
								SPRoleAssignment sproleAssignment = (SPRoleAssignment)obj;
								if (flag6 && sproleAssignment.Member.ID == member.ID && sproleAssignment.RoleDefinitionBindings.Contains(sproleDefinition))
								{
									flag6 = false;
								}
								spfile.Item.RoleAssignments.Add(sproleAssignment);
								if (spfolder != null && spfolder.Item != null)
								{
									if (flag7 && sproleAssignment.Member.ID == spprincipal.ID && sproleAssignment.RoleDefinitionBindings.Contains(sproleDefinition2))
									{
										flag7 = false;
									}
									spfolder.Item.RoleAssignments.Add(sproleAssignment);
								}
							}
							if (flag6)
							{
								SPRoleAssignment assignmentByPrincipal = spfile.Item.RoleAssignments.GetAssignmentByPrincipal(member);
								assignmentByPrincipal.RoleDefinitionBindings.Remove(sproleDefinition);
								assignmentByPrincipal.Update();
							}
							if (flag7 && spfolder != null && spfolder.Item != null)
							{
								SPRoleAssignment assignmentByPrincipal2 = spfolder.Item.RoleAssignments.GetAssignmentByPrincipal(member);
								assignmentByPrincipal2.RoleDefinitionBindings.Remove(sproleDefinition);
								assignmentByPrincipal2.Update();
							}
							flag4 = true;
							flag5 = true;
						}
						foreach (object obj2 in spfile2.Item.Fields)
						{
							SPField spfield = (SPField)obj2;
							if (!spfield.ReadOnlyField && !spfield.Hidden && spfile.Item[spfield.InternalName] == null && spfile2.Item[spfield.InternalName] != null)
							{
								spfile.Item[spfield.InternalName] = spfile2.Item[spfield.InternalName];
								flag4 = true;
							}
						}
						if (flag4)
						{
							spfile.Item.SystemUpdate();
						}
						if (flag5 && spfolder != null && spfolder.Item != null)
						{
							spfolder.Item.SystemUpdate();
						}
						this.SetRelationship(spweb, spfile, spfile2, etr.ConverterId);
						sptransformServer.TriggerConversionEventReceivers(spfile2, spfile, spweb.CurrentUser);
						flag2 = false;
						flag = false;
						if (etr.SendNotification)
						{
							Uri uri = new Uri(spweb.Url + '/' + spfile2.ParentFolder.Url);
							string text5 = string.Concat(new string[]
							{
								"<HTML><BODY>",
								SPResource.GetString(spweb.Locale, "DocTransformsAlertBodyHeader", new object[] { etr.ChildFileNameLinked }),
								"<BR><BR><a href=\"",
								SPHttpUtility.HtmlEncode(uri.ToString()),
								"\">",
								SPHttpUtility.HtmlEncode(spfile2.ParentFolder.Name),
								"</a><BR>",
								SPResource.GetString(spweb.Locale, "DocTransformsAlertBodyViewConvertedFile", new object[] { etr.ChildFileNameLinked }),
								"<BR>",
								SPResource.GetString(spweb.Locale, "DocTransformsAlertBodyViewOriginalFile", new object[] { etr.ParentFileNameLinked }),
								"</BODY></HTML>"
							});
							this.SendEmail(etr.PeopleToAlert, SPResource.GetString(spweb.Locale, "DocTransformsAlertSubject", new object[] { etr.ChildFileName }), text5, etr.SendACopy ? createDCInfo.rgbMainFile : null, spfile.Name, wa);
						}
					}
				}
				spfileConversionResult = SPFileConversionResult.Success;
			}
			catch (SPDocumentTransformDriver.DTAlertUserException ex3)
			{
				ULSEvent.eventULS5448.Send(ex3.Message);
				if (spweb != null && etr != null && wa != null)
				{
					this.FailAndAlertUser(spweb.CurrentUser, spweb.Locale, string.IsNullOrEmpty(etr.ChildFileName) ? etr.NewFileName : etr.ChildFileName, wa, etr.SendNotification, ex3.fc, ex3.Values);
				}
				spfileConversionResult = ex3.tr;
			}
			catch (Exception ex4)
			{
				if (spweb != null && etr != null && wa != null)
				{
					this.FailAndAlertUser(spweb.CurrentUser, spweb.Locale, string.IsNullOrEmpty(etr.ChildFileName) ? etr.NewFileName : etr.ChildFileName, wa, etr.SendNotification, SPDocumentTransformDriver.FailureCase.Generic, new object[] { etr.NewFileName });
				}
				ULSEvent.eventULS5449.Send(ex4.Message);
				throw;
			}
			finally
			{
				if (flag)
				{
					if (spfile != null)
					{
						spfile.Delete();
					}
					if (spfolder != null)
					{
						spfolder.Delete();
					}
				}
				if (flag2 && sptransformServer != null && spfile2 != null && spweb != null && spweb.CurrentUser != null)
				{
					sptransformServer.TriggerConversionEventReceivers(spfile2, null, spweb.CurrentUser);
				}
				if (spweb != null)
				{
					spweb.Close();
				}
			}
			return spfileConversionResult;
		}

		// Token: 0x0600732A RID: 29482 RVA: 0x00351750 File Offset: 0x0034F950
		private void FailAndAlertUser(SPUser user, CultureInfo locale, string ChildFileName, SPWebApplication waa, bool sendEmail, SPDocumentTransformDriver.FailureCase fc, params object[] values)
		{
			string @string = SPResource.GetString(locale, "DocTransformsAlertFailedSubject", new object[] { ChildFileName });
			string text = string.Empty;
			switch (fc)
			{
			case SPDocumentTransformDriver.FailureCase.Generic:
				text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgGeneric", values);
				break;
			case SPDocumentTransformDriver.FailureCase.TransformerNotFound:
				text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgTransformerNotFound", values);
				break;
			case SPDocumentTransformDriver.FailureCase.FileNotFound:
				text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgFileNotFound", values);
				break;
			case SPDocumentTransformDriver.FailureCase.FileTooBig:
				text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgFileTooBig", values);
				break;
			case SPDocumentTransformDriver.FailureCase.FileHasNoBits:
				text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgFileHasNoBits", values);
				break;
			case SPDocumentTransformDriver.FailureCase.CantGenerateTask:
				text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgNoTask", values);
				break;
			case SPDocumentTransformDriver.FailureCase.TransformerErrorWithInfo:
				text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgTransformerErrorWithExtraInfo", values);
				break;
			case SPDocumentTransformDriver.FailureCase.TransformerErrorWithoutInfo:
				text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgTransformerErrorWithoutExtraInfo", values);
				break;
			case SPDocumentTransformDriver.FailureCase.CantGetUniqueChildName:
				text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgCantGetUniqueChildName", values);
				break;
			case SPDocumentTransformDriver.FailureCase.CantSaveChild:
				text = SPResource.GetString(locale, "DocTransformsAlertFailedMsgCantSaveChild", values);
				break;
			}
			if (sendEmail)
			{
				this.SendEmail(user.Email, @string, text, null, ChildFileName, waa);
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(926246260U, ULSCat.msoulscat_DocConv_Timer, ULSTraceLevel.High, "{0}", new object[] { text });
			}
		}

		// Token: 0x0600732B RID: 29483 RVA: 0x00351898 File Offset: 0x0034FA98
		private void SendEmail(string MailTo, string MailSubject, string MailBody, byte[] ChildFileBits, string ChildFileName, SPWebApplication wwa)
		{
			if (wwa.OutboundMailServiceInstance == null || string.IsNullOrEmpty(wwa.OutboundMailSenderAddress) || string.IsNullOrEmpty(MailTo) || string.IsNullOrEmpty(MailSubject) || string.IsNullOrEmpty(MailBody))
			{
				return;
			}
			DirectoryInfo directoryInfo = null;
			MailMessage mailMessage = null;
			try
			{
				mailMessage = new MailMessage(wwa.OutboundMailSenderAddress, MailTo);
				mailMessage.IsBodyHtml = true;
				mailMessage.BodyEncoding = Encoding.UTF8;
				mailMessage.Body = MailBody;
				mailMessage.Subject = MailSubject;
				if (ChildFileBits != null)
				{
					string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
					string text;
					do
					{
						text = Path.Combine(folderPath, Guid.NewGuid().ToString());
					}
					while (Directory.Exists(text));
					directoryInfo = Directory.CreateDirectory(text);
					if (directoryInfo != null && directoryInfo.Exists)
					{
						string text2 = Path.Combine(directoryInfo.FullName, ChildFileName);
						FileStream fileStream = File.Open(text2, FileMode.Create);
						fileStream.Write(ChildFileBits, 0, ChildFileBits.Length);
						fileStream.Close();
						Attachment attachment = new Attachment(text2);
						mailMessage.Attachments.Add(attachment);
					}
				}
				SPMailMessageHelper.SendMailMessage(wwa, mailMessage, false);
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
				if (mailMessage != null)
				{
					mailMessage.Dispose();
				}
				if (directoryInfo != null && directoryInfo.Exists)
				{
					directoryInfo.Delete(true);
				}
			}
		}

		// Token: 0x0600732C RID: 29484 RVA: 0x00351A94 File Offset: 0x0034FC94
		private bool SetRelationship(SPWeb Web, SPFile ChildFile, SPFile ParentFile, Guid TransformerId)
		{
			string text;
			string text2;
			Utility.SplitUrl(Utility.CanonicalizeFullOrRelativeUrl(ParentFile.ServerRelativeUrl, false), out text, out text2);
			bool flag;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DTSetRelationship(new Guid?(Web.Site.ID), text, new byte?((byte)ChildFile.Level), ChildFile.Name, new byte?((byte)ParentFile.Level), text2, new Guid?(TransformerId), new int?(ParentFile.UIVersion)))
			{
				Web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
				flag = spsqlCommand.ReturnValue == 0;
			}
			return flag;
		}

		// Token: 0x040042BA RID: 17082
		private HybridDictionary usersToDictionaries;

		// Token: 0x02000A8A RID: 2698
		private enum FailureCase
		{
			// Token: 0x040042BC RID: 17084
			Generic,
			// Token: 0x040042BD RID: 17085
			TransformerNotFound,
			// Token: 0x040042BE RID: 17086
			FileNotFound,
			// Token: 0x040042BF RID: 17087
			FileTooBig,
			// Token: 0x040042C0 RID: 17088
			FileHasNoBits,
			// Token: 0x040042C1 RID: 17089
			CantGenerateTask,
			// Token: 0x040042C2 RID: 17090
			TransformerErrorWithInfo,
			// Token: 0x040042C3 RID: 17091
			TransformerErrorWithoutInfo,
			// Token: 0x040042C4 RID: 17092
			CantGetUniqueChildName,
			// Token: 0x040042C5 RID: 17093
			CantSaveChild
		}

		// Token: 0x02000A8B RID: 2699
		[Serializable]
		private class DTAlertUserException : SPException
		{
			// Token: 0x0600732D RID: 29485 RVA: 0x00351B3C File Offset: 0x0034FD3C
			public DTAlertUserException(string strMessage)
				: base(strMessage)
			{
			}

			// Token: 0x0600732E RID: 29486 RVA: 0x00351B4C File Offset: 0x0034FD4C
			protected DTAlertUserException(SerializationInfo info, StreamingContext context)
				: base(info, context)
			{
			}

			// Token: 0x040042C6 RID: 17094
			public SPDocumentTransformDriver.FailureCase fc;

			// Token: 0x040042C7 RID: 17095
			public object[] Values;

			// Token: 0x040042C8 RID: 17096
			public SPFileConversionResult tr = SPFileConversionResult.Failure;
		}
	}
}
