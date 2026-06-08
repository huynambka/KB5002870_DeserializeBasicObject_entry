using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Cab;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint
{
	// Token: 0x020011FB RID: 4603
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSolutionExporter
	{
		// Token: 0x17003727 RID: 14119
		// (get) Token: 0x0600B766 RID: 46950 RVA: 0x00499A24 File Offset: 0x00497C24
		public static int MaxSolutionFileSize
		{
			get
			{
				SPWebService contentService = SPWebService.ContentService;
				return contentService.MaxTemplateDocumentSize;
			}
		}

		// Token: 0x17003728 RID: 14120
		// (get) Token: 0x0600B767 RID: 46951 RVA: 0x00499A3D File Offset: 0x00497C3D
		internal static int MaxSolutionGalleryFileCopies
		{
			get
			{
				return 1000;
			}
		}

		// Token: 0x17003729 RID: 14121
		// (get) Token: 0x0600B768 RID: 46952 RVA: 0x00499A44 File Offset: 0x00497C44
		private bool WorkflowExportModeIsEnabled
		{
			get
			{
				return !string.IsNullOrEmpty(this.solutionWorkflowTemplateName);
			}
		}

		// Token: 0x0600B769 RID: 46953 RVA: 0x00499A54 File Offset: 0x00497C54
		private SPSolutionExporter(SPWeb web, string solutionFilePath, string title, string description, SPSolutionExporter.ExportMode exportMode, bool includeContent, string workflowTemplateName, string stagingDirectoryRoot)
		{
			Verify.ArgumentNotNullTag(893774U, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
			Verify.ArgumentNotEmptyTag(893775U, ULSCat.msoulscat_WSS_SolutionExporter, solutionFilePath, "solutionFilePath");
			Verify.ArgumentNotNullTag(893776U, ULSCat.msoulscat_WSS_SolutionExporter, title, "title");
			Verify.ArgumentNotNullTag(893777U, ULSCat.msoulscat_WSS_SolutionExporter, description, "description");
			this.web = web;
			this.solutionFilePath = solutionFilePath.Trim();
			this.solutionName = Path.GetFileNameWithoutExtension(solutionFilePath);
			this.originalSolutionName = this.solutionName;
			if (!string.IsNullOrEmpty(this.solutionName))
			{
				this.solutionName = SPUtility.SanitizeFilenameAndTruncate(this.solutionName, string.Empty, SPGlobal.MAX_LEAFNAME_LENGTH + 1, false);
				bool flag = false;
				this.solutionName = this.CleanFileName(this.solutionName, true, out flag);
				string text = Path.GetFileNameWithoutExtension(solutionFilePath) + ".wsp";
				string text2 = this.solutionFilePath.Replace(text, this.solutionName + ".wsp");
				this.solutionFilePath = text2;
			}
			this.solutionTitle = ((title == null) ? string.Empty : title.Trim());
			this.solutionDescription = ((description == null) ? string.Empty : description.Trim());
			this.exportMode = exportMode;
			this.includeWebContent = includeContent;
			this.stagingDirectoryRoot = (string.IsNullOrEmpty(stagingDirectoryRoot) ? Path.GetTempPath() : stagingDirectoryRoot.Trim());
			this.solutionWorkflowTemplateName = workflowTemplateName;
			if (this.WorkflowExportModeIsEnabled)
			{
				this.solutionWorkflowTemplateName = this.solutionWorkflowTemplateName.Trim();
				this.addWorkflowReceivers = true;
				Verify.NotEmptyTag(893778U, ULSCat.msoulscat_WSS_SolutionExporter, this.solutionWorkflowTemplateName, "solutionWorkflowTemplateName", new object[0]);
			}
			this.standardXmlWriterSettings = new XmlWriterSettings();
			this.standardXmlWriterSettings.Encoding = Encoding.UTF8;
			this.standardXmlWriterSettings.Indent = true;
			this.standardXmlWriterSettings.IndentChars = "\t";
			this.standardXmlWriterSettings.ConformanceLevel = ConformanceLevel.Auto;
			this.ListInstancesPartitionName = this.solutionName + this.ListInstancesPartitionName;
			this.ListInstancesFilesPartitionName = SPSolutionExporter.PathCombine(this.ListInstancesPartitionName, "Files");
			this.WorkflowsPartitionName = this.solutionName + this.WorkflowsPartitionName;
			this.ContentTypesPartitionName = this.solutionName + this.ContentTypesPartitionName;
			this.CustomActionPartitionName = this.solutionName + this.CustomActionPartitionName;
			this.SiteDefinitionPartitionName = this.solutionName + this.SiteDefinitionPartitionName;
			this.ModulesPartitionName = this.solutionName + this.ModulesPartitionName;
			this.SiteWorkflowsPartitionName = this.solutionName + this.SiteWorkflowsPartitionName;
			this.FieldsPartitionName = this.solutionName + this.FieldsPartitionName;
			this.WebEventsPartitionName = this.solutionName + this.WebEventsPartitionName;
			this.PropertyBagPartitionName = this.solutionName + this.PropertyBagPartitionName;
		}

		// Token: 0x0600B76A RID: 46954 RVA: 0x00499E22 File Offset: 0x00498022
		public static string ExportWorkflowToList(SPWeb web, string solutionFileName, string title, string description, string workflowTemplateName, string destinationListUrl)
		{
			Verify.ArgumentNotEmptyTag(893779U, ULSCat.msoulscat_WSS_SolutionExporter, workflowTemplateName, "workflowTemplateName");
			Verify.ArgumentNotEmptyTag(893780U, ULSCat.msoulscat_WSS_SolutionExporter, destinationListUrl, "destinationListUrl");
			return SPSolutionExporter.ExportWebToGallery(web, solutionFileName, title, description, SPSolutionExporter.ExportMode.FullReuse, true, workflowTemplateName, destinationListUrl);
		}

		// Token: 0x0600B76B RID: 46955 RVA: 0x00499E60 File Offset: 0x00498060
		public static string ExportWebToGallery(SPWeb web, string solutionFileName, string title, string description, SPSolutionExporter.ExportMode exportMode, bool includeContent)
		{
			return SPSolutionExporter.ExportWebToGallery(web, solutionFileName, title, description, exportMode, includeContent, null, null, null, true);
		}

		// Token: 0x0600B76C RID: 46956 RVA: 0x00499E80 File Offset: 0x00498080
		public static string ExportWebToGallery(SPWeb web, string solutionFileName, string title, string description, SPSolutionExporter.ExportMode exportMode, bool includeContent, Action<string> solutionPostProcessor, bool activateSolution)
		{
			return SPSolutionExporter.ExportWebToGallery(web, solutionFileName, title, description, exportMode, includeContent, null, null, solutionPostProcessor, activateSolution);
		}

		// Token: 0x0600B76D RID: 46957 RVA: 0x00499EA0 File Offset: 0x004980A0
		internal static string ExportWebToGallery(SPWeb web, string solutionFileName, string title, string description, SPSolutionExporter.ExportMode exportMode, bool includeContent, string workflowTemplateName, string destinationListUrl)
		{
			return SPSolutionExporter.ExportWebToGallery(web, solutionFileName, title, description, exportMode, includeContent, workflowTemplateName, destinationListUrl, null, true);
		}

		// Token: 0x0600B76E RID: 46958 RVA: 0x00499F2C File Offset: 0x0049812C
		private static string ExportWebToGallery(SPWeb web, string solutionFileName, string title, string description, SPSolutionExporter.ExportMode exportMode, bool includeContent, string workflowTemplateName, string destinationListUrl, Action<string> solutionPostProcessor, bool activateSolution)
		{
			Verify.ArgumentNotNullTag(893781U, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
			Verify.ArgumentNotEmptyTag(893782U, ULSCat.msoulscat_WSS_SolutionExporter, solutionFileName, "solutionFileName");
			string fileName = Path.GetFileName(solutionFileName);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
			string extension = Path.GetExtension(fileName);
			string text = fileNameWithoutExtension + "{0}" + extension;
			TemporaryDirectory solutionFileDirectory = null;
			string text2 = null;
			try
			{
				solutionFileDirectory = new TemporaryDirectory();
			}
			catch (UnauthorizedAccessException)
			{
				SecurityContext.RunAsProcess(delegate
				{
					solutionFileDirectory = new TemporaryDirectory();
				});
			}
			string text10;
			try
			{
				using (solutionFileDirectory)
				{
					try
					{
						solutionFileDirectory.EnsureDirectoryExists();
					}
					catch (Exception ex)
					{
						string @string = SPResource.GetString("SitePackaging_ErrorCreatingTemporaryDirectoryForStagingFiles", new object[0]);
						ULS.SendTraceTag(893783U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
						throw new InvalidOperationException(@string);
					}
					string solutionFileFullPath = SPSolutionExporter.PathCombine(solutionFileDirectory.FullPath, fileName);
					SPSolutionExporter spsolutionExporter = new SPSolutionExporter(web, solutionFileFullPath, title, description, exportMode, includeContent, workflowTemplateName, solutionFileDirectory.FullPath);
					SPList splist;
					if (spsolutionExporter.WorkflowExportModeIsEnabled)
					{
						try
						{
							splist = web.GetList(destinationListUrl);
							if (splist.BaseTemplate != SPListTemplateType.DocumentLibrary)
							{
								string text3 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingWorkflowTemplateDestinationListNotDocumentLibrary", new object[0]), new object[] { workflowTemplateName, destinationListUrl });
								ULS.SendTraceTag(893784U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text3);
								throw new InvalidOperationException(text3);
							}
							goto IL_0201;
						}
						catch (FileNotFoundException ex2)
						{
							string text3 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingWorkflowTemplateDestinationListNotFound", new object[0]), new object[] { workflowTemplateName, destinationListUrl });
							ULS.SendTraceTag(893785U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex2.ToString());
							throw new InvalidOperationException(text3);
						}
					}
					splist = web.Site.GetCatalog(SPListTemplateType.SolutionCatalog);
					IL_0201:
					SPFolder rootFolder = splist.RootFolder;
					string text4 = web.Site.MakeFullUrl(splist.RootFolderUrl);
					int num = 1;
					bool flag = false;
					while (!flag)
					{
						string text5;
						if (num == 1)
						{
							text5 = fileName;
						}
						else
						{
							text5 = string.Format(CultureInfo.InvariantCulture, text, new object[] { num });
						}
						Verify.NotEmptyTag(893786U, ULSCat.msoulscat_WSS_SolutionExporter, text5, "Error generating file name.", new object[0]);
						string text6 = SPUrlUtility.CombineUrl(rootFolder.Url, text5);
						try
						{
							if (rootFolder.Files.GetFileByUrlNoThrow(text5) == null)
							{
								flag = true;
								text2 = text6;
								break;
							}
						}
						catch (Exception ex3)
						{
							string text7 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorDeterminingFileNameForExportedSolution", new object[0]), new object[] { rootFolder.Url });
							ULS.SendTraceTag(893787U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text7 + ", exception=" + ex3.ToString());
							throw new InvalidOperationException(text7);
						}
						num++;
						if (num > SPSolutionExporter.MaxSolutionGalleryFileCopies)
						{
							string text8 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorMaximumSolutionCountReached", new object[0]), new object[]
							{
								SPSolutionExporter.MaxSolutionGalleryFileCopies,
								rootFolder.Url
							});
							ULS.SendTraceTag(893788U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text8);
							throw new InvalidOperationException(text8);
						}
					}
					spsolutionExporter.SolutionPostProcessor = solutionPostProcessor;
					solutionFileFullPath = spsolutionExporter.ExportWebAsSolution();
					SecurityContext.RunAsProcess(delegate
					{
						if (!File.Exists(solutionFileFullPath))
						{
							throw new FileNotFoundException(SPResource.GetString("SitePackaging_ErrorNoSolutionFileToSaveToGallery", new object[0]), solutionFileFullPath);
						}
					});
					FileStream solutionFileInputStream = null;
					try
					{
						solutionFileInputStream = new FileStream(solutionFileFullPath, FileMode.Open);
					}
					catch (UnauthorizedAccessException)
					{
						SecurityContext.RunAsProcess(delegate
						{
							solutionFileInputStream = new FileStream(solutionFileFullPath, FileMode.Open);
						});
					}
					using (solutionFileInputStream)
					{
						try
						{
							Hashtable hashtable = new Hashtable();
							if (!string.IsNullOrEmpty(title))
							{
								hashtable["SolutionTitle"] = title;
							}
							if (!string.IsNullOrEmpty(description))
							{
								hashtable["SolutionDescription"] = description;
							}
							ULS.SendTraceTag(2168918U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Adding solution {0} to solution gallery {1}.", new object[] { text2, text4 });
							SPFile spfile = rootFolder.Files.Add(text2, solutionFileInputStream, hashtable);
							ULS.SendTraceTag(2168919U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Added solution {0} to solution gallery {1}.", new object[] { text2, text4 });
							if (splist.BaseTemplate == SPListTemplateType.SolutionCatalog && activateSolution)
							{
								SPUserSolution spuserSolution = web.Site.Solutions.Add(spfile.Item.ID);
								if (spuserSolution == null)
								{
									ULS.SendTraceTag(2168920U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Unexpected, "The solution {0} could not be added to solution gallery {1}.", new object[] { text2, text4 });
									SPUtility.ThrowArgumentExceptionWithTraceTag(2168921U, ULSCat.msoulscat_WSS_SolutionExporter, "solution", typeof(ArgumentNullException));
								}
								ULS.SendTraceTag(2168922U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Activating site collection scoped features for solution {0}.", new object[] { text2 });
								web.Site.Solutions.EnsureSiteCollectionFeaturesActivated(spuserSolution, false);
								ULS.SendTraceTag(2168923U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Activated site collection scoped features for solution {0}", new object[] { text2 });
							}
						}
						catch (Exception ex4)
						{
							string text9 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorCopyingTemporarySolutionFileToSolutionsGallery", new object[0]), new object[] { text2 });
							ULS.SendTraceTag(893789U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex4.ToString());
							throw new InvalidOperationException(text9);
						}
					}
					text10 = text2;
				}
			}
			catch (UnauthorizedAccessException)
			{
				SecurityContext.RunAsProcess(delegate
				{
					solutionFileDirectory.Dispose();
				});
				text10 = text2;
			}
			return text10;
		}

		// Token: 0x0600B76F RID: 46959 RVA: 0x0049A618 File Offset: 0x00498818
		private static string GenerateGalleryFileName(SPFolder rootGalleryFolder, string originalFileName)
		{
			int i = 1;
			string text = originalFileName;
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(originalFileName);
			string extension = Path.GetExtension(originalFileName);
			string text2 = fileNameWithoutExtension + "{0}" + extension;
			SPWeb parentWeb = rootGalleryFolder.ParentWeb;
			string text3;
			while (i <= SPSolutionExporter.MaxSolutionGalleryFileCopies)
			{
				if (i > 1)
				{
					text = string.Format(CultureInfo.InvariantCulture, text2, new object[] { i });
				}
				try
				{
					if (rootGalleryFolder.Files.GetFileByUrlNoThrow(text) == null)
					{
						return text;
					}
				}
				catch (Exception ex)
				{
					text3 = string.Format(parentWeb.UICulture, SPResource.GetString("SitePackaging_ErrorDeterminingFileNameForExportedSolution", new object[0]), new object[] { rootGalleryFolder.Url });
					ULS.SendTraceTag(1401634U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text3 + ", exception=" + ex.ToString());
					throw new InvalidOperationException(text3);
				}
				i++;
			}
			text3 = string.Format(parentWeb.UICulture, SPResource.GetString("SitePackaging_ErrorMaximumSolutionCountReached", new object[0]), new object[]
			{
				SPSolutionExporter.MaxSolutionGalleryFileCopies,
				rootGalleryFolder.Url
			});
			ULS.SendTraceTag(1401635U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text3);
			throw new InvalidOperationException(text3);
		}

		// Token: 0x0600B770 RID: 46960 RVA: 0x0049A7B4 File Offset: 0x004989B4
		private static FileStream OpenTemporaryFile(string filePath)
		{
			FileStream fs = null;
			try
			{
				return new FileStream(filePath, FileMode.Open);
			}
			catch (UnauthorizedAccessException)
			{
				SecurityContext.RunAsProcess(delegate
				{
					if (!File.Exists(filePath))
					{
						throw new FileNotFoundException(SPResource.GetString("SitePackaging_ErrorNoSolutionFileToSaveToGallery", new object[0]), filePath);
					}
					fs = new FileStream(filePath, FileMode.Open);
				});
			}
			return fs;
		}

		// Token: 0x0600B771 RID: 46961 RVA: 0x0049A83C File Offset: 0x00498A3C
		internal static string ExportToGallery(SPWeb web, SPList solutionList, string solutionFileName, string solutionTitle, string solutionDescription, SPSolutionExporter.SolutionExportMethod exportMethod)
		{
			Verify.ArgumentNotNullTag(1401664U, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
			Verify.ArgumentNotEmptyTag(1401665U, ULSCat.msoulscat_WSS_SolutionExporter, solutionFileName, "solutionFileName");
			Verify.ArgumentNotNullTag(1401666U, ULSCat.msoulscat_WSS_SolutionExporter, solutionList, "solutionList");
			TemporaryDirectory solutionFileDirectory = null;
			try
			{
				solutionFileDirectory = new TemporaryDirectory();
			}
			catch (UnauthorizedAccessException)
			{
				SecurityContext.RunAsProcess(delegate
				{
					solutionFileDirectory = new TemporaryDirectory();
				});
			}
			string text5;
			try
			{
				using (solutionFileDirectory)
				{
					using (SolutionExporterTemporaryDirectory solutionExporterTemporaryDirectory = new SolutionExporterTemporaryDirectory(Path.GetTempPath()))
					{
						try
						{
							solutionFileDirectory.EnsureDirectoryExists();
						}
						catch (Exception ex)
						{
							string @string = SPResource.GetString("SitePackaging_ErrorCreatingTemporaryDirectoryForStagingFiles", new object[0]);
							ULS.SendTraceTag(1401667U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
							throw new InvalidOperationException(@string);
						}
						solutionList.CheckPermissions(SPBasePermissions.AddListItems | SPBasePermissions.ManageLists);
						string text = SPSolutionExporter.GenerateGalleryFileName(solutionList.RootFolder, Path.GetFileName(solutionFileName));
						string text2 = SPSolutionExporter.PathCombine(solutionFileDirectory.FullPath, text);
						Guid guid = exportMethod(text2, solutionExporterTemporaryDirectory);
						string text3 = SPUrlUtility.CombineUrl(solutionList.RootFolderUrl, text);
						using (FileStream fileStream = SPSolutionExporter.OpenTemporaryFile(text2))
						{
							try
							{
								Hashtable hashtable = new Hashtable();
								if (!string.IsNullOrEmpty(solutionTitle))
								{
									hashtable["SolutionTitle"] = solutionTitle;
								}
								if (!string.IsNullOrEmpty(solutionDescription))
								{
									hashtable["SolutionDescription"] = solutionDescription;
								}
								hashtable["SolutionId"] = guid.ToString("B");
								SPFile spfile = solutionList.RootFolder.Files.Add(text3, fileStream, hashtable);
								if (SPListTemplateType.SolutionCatalog == solutionList.BaseTemplate)
								{
									web.Site.Solutions.EnsureSiteCollectionFeaturesActivated(web.Site.Solutions.Add(spfile.Item.ID), false);
								}
							}
							catch (Exception ex2)
							{
								string text4 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorCopyingTemporarySolutionFileToSolutionsGallery", new object[0]), new object[] { text3 });
								ULS.SendTraceTag(1401668U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex2.ToString());
								throw new InvalidOperationException(text4);
							}
						}
						text5 = text3;
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
				SecurityContext.RunAsProcess(delegate
				{
					solutionFileDirectory.Dispose();
				});
				text5 = null;
			}
			return text5;
		}

		// Token: 0x0600B772 RID: 46962 RVA: 0x0049AB54 File Offset: 0x00498D54
		public static void ExportWeb(SPWeb web, string solutionFilePath, string title, string description, SPSolutionExporter.ExportMode exportMode, bool includeContent)
		{
			Verify.ArgumentNotNullTag(893790U, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
			Verify.ArgumentNotEmptyTag(893791U, ULSCat.msoulscat_WSS_SolutionExporter, solutionFilePath, "solutionFilePath");
			SPSolutionExporter spsolutionExporter = new SPSolutionExporter(web, solutionFilePath, title, description, exportMode, includeContent, null, null);
			spsolutionExporter.ExportWebAsSolution();
		}

		// Token: 0x0600B773 RID: 46963 RVA: 0x0049ABA4 File Offset: 0x00498DA4
		internal static void ExportWeb(SPWeb web, string solutionFilePath, string title, string description, SPSolutionExporter.ExportMode exportMode, bool includeContent, string stagingDirectoryRoot)
		{
			Verify.ArgumentNotNullTag(893792U, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
			Verify.ArgumentNotEmptyTag(893793U, ULSCat.msoulscat_WSS_SolutionExporter, solutionFilePath, "solutionFilePath");
			SPSolutionExporter spsolutionExporter = new SPSolutionExporter(web, solutionFilePath, title, description, exportMode, includeContent, null, stagingDirectoryRoot);
			spsolutionExporter.ExportWebAsSolution();
		}

		// Token: 0x0600B774 RID: 46964 RVA: 0x0049ABF4 File Offset: 0x00498DF4
		public static void ExportWorkFlowTemplate(SPWeb web, string solutionFilePath, string title, string description, string workflowTemplateName)
		{
			Verify.ArgumentNotNullTag(893794U, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
			Verify.ArgumentNotNullTag(893795U, ULSCat.msoulscat_WSS_SolutionExporter, workflowTemplateName, "workflowTemplateName");
			Verify.ArgumentNotEmptyTag(893824U, ULSCat.msoulscat_WSS_SolutionExporter, solutionFilePath, "solutionFilePath");
			SPSolutionExporter spsolutionExporter = new SPSolutionExporter(web, solutionFilePath, title, description, SPSolutionExporter.ExportMode.FullReuse, false, workflowTemplateName, null);
			spsolutionExporter.ExportWebAsSolution();
		}

		// Token: 0x0600B775 RID: 46965 RVA: 0x0049B15C File Offset: 0x0049935C
		internal static string ExportWorkflowServiceFolderToList(SPFolder folder, string solutionFileName, string title, string description, SPList solutionList, Dictionary<string, string> configuration)
		{
			return SPSolutionExporter.ExportToGallery(folder.ParentWeb, solutionList, solutionFileName, title, description, delegate(string temporaryFile, SolutionExporterTemporaryDirectory stagingArea)
			{
				Guid guid = Guid.NewGuid();
				SPWeb parentWeb = folder.ParentWeb;
				SPSolutionExporter exportRun = new SPSolutionExporter(parentWeb, temporaryFile, title, description, SPSolutionExporter.ExportMode.FullReuse, true, null, null);
				exportRun.listUrlByGuid = exportRun.GenerateGuidList();
				exportRun.isExportingWorkflowServiceFolder = true;
				exportRun.workflowServiceFolderConfiguration = configuration;
				exportRun.stagingArea = stagingArea;
				exportRun.propertiesOfFolders = new SortedList<string, SPSolutionExporter.ExportPropertyBag>();
				exportRun.filesNotExportedYet = new SortedList<string, SPSolutionExporter.SPFileInfo>();
				exportRun.WebWebParts = new SortedList<string, List<SPSolutionExporter.WebWebPart>>();
				exportRun.GetFilesInFolderTree(folder, exportRun.filesNotExportedYet, null);
				long num = 0L;
				foreach (KeyValuePair<string, SPSolutionExporter.SPFileInfo> keyValuePair in exportRun.filesNotExportedYet)
				{
					num += keyValuePair.Value.Length;
				}
				if (num > (long)SPSolutionExporter.MaxSolutionFileSize)
				{
					string text = string.Format(parentWeb.UICulture, SPResource.GetString("SitePackaging_ErrorFileContentTooLarge", new object[0]), new object[] { SPSolutionExporter.MaxSolutionFileSize });
					ULS.SendTraceTag(1401669U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text + ", totalFileSizeEstimate = " + num.ToString(CultureInfo.InvariantCulture));
					throw new SPException(text);
				}
				exportRun.solutionWorkflowTemplateName = "-";
				SPSolutionExporter.ListInstancesExportSummaryInfo listInstancesExportSummaryInfo = exportRun.ExportListsSingle();
				exportRun.solutionWorkflowTemplateName = null;
				using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(exportRun.CreateXmlWriterInStagingArea("manifest.xml"), "manifest.xml"))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Solution", "http://schemas.microsoft.com/sharepoint/"))
					{
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SolutionId", null, guid);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SharePointProductVersion", null, SPVersion.FullBuildVersion);
						using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "FeatureManifests", null))
						{
							SPSolutionExporter.AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, listInstancesExportSummaryInfo);
						}
						if (exportRun.activationDependencies != null && exportRun.activationDependencies.Count > 0)
						{
							using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ActivationDependencies", null))
							{
								foreach (KeyValuePair<string, string> keyValuePair2 in exportRun.activationDependencies)
								{
									using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ActivationDependency", null))
									{
										SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SolutionId", null, keyValuePair2.Key);
										SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SolutionName", null, keyValuePair2.Value);
									}
								}
							}
						}
					}
				}
				try
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(stagingArea.FullPath);
					exportRun.PerformGuidFixupOnDirectory(directoryInfo);
				}
				catch (Exception ex)
				{
					string @string = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles", new object[0]);
					ULS.SendTraceTag(1705744U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
					throw new InvalidOperationException(@string);
				}
				try
				{
					exportRun.GenerateCabinetFileFromStagingArea(temporaryFile);
				}
				catch (UnauthorizedAccessException)
				{
					SecurityContext.RunAsProcess(delegate
					{
						exportRun.GenerateCabinetFileFromStagingArea(temporaryFile);
					});
				}
				return guid;
			});
		}

		// Token: 0x0600B776 RID: 46966 RVA: 0x0049B1B7 File Offset: 0x004993B7
		internal static void ThrowIfCantExportSite(SPWeb web)
		{
			SPSolutionExporter.ThrowIfCantExportSite(web, false);
		}

		// Token: 0x0600B777 RID: 46967 RVA: 0x0049B1C0 File Offset: 0x004993C0
		internal static void ThrowIfCantExportSite(SPWeb web, bool workflowExportModeIsEnabled)
		{
			if (!web.SaveSiteAsTemplateEnabled && !workflowExportModeIsEnabled)
			{
				string text = string.Format(web.UICulture, SPResource.GetString("SitePackaging_SaveSiteAsTemplateDisabled", new object[0]), new object[0]);
				ULS.SendTraceTag(2375815U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text);
				throw new SPException(text);
			}
		}

		// Token: 0x0600B778 RID: 46968 RVA: 0x0049B308 File Offset: 0x00499508
		private string ExportWebAsSolution()
		{
			Verify.NotNullTag(893825U, ULSCat.msoulscat_WSS_SolutionExporter, this.web, "The member variable this.web cannot be null at this point.", new object[0]);
			Verify.NotEmptyTag(893826U, ULSCat.msoulscat_WSS_SolutionExporter, this.solutionFilePath, "The member variable this.solutionFilePath cannot be empty at this point.", new object[0]);
			Verify.NotNullTag(893827U, ULSCat.msoulscat_WSS_SolutionExporter, this.solutionTitle, "The member variable this.solutionTitle cannot be null at this point.", new object[0]);
			Verify.NotNullTag(893828U, ULSCat.msoulscat_WSS_SolutionExporter, this.solutionDescription, "The member variable this.solutionDescription cannot be null at this point.", new object[0]);
			Verify.NotEmptyTag(893829U, ULSCat.msoulscat_WSS_SolutionExporter, this.stagingDirectoryRoot, "The member variable this.stagingDirectoryRoot cannot be empty at this point.", new object[0]);
			ULS.SendTraceTag(893830U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "SolutionExporter.ExportSite() was entered, web.ServerRelativeUrl='{0}', solutionFileName='{1}', stagingDirectoryRoot='{2}'", new object[]
			{
				this.web.ServerRelativeUrl,
				this.solutionFilePath,
				this.stagingDirectoryRoot
			});
			SPSolutionExporter.ThrowIfCantExportSite(this.web, this.WorkflowExportModeIsEnabled);
			if (this.web.IsAppWeb)
			{
				string @string = SPResource.GetString("Apps_FunctionalityNotSupported", new object[0]);
				ULS.SendTraceTag(2376992U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, @string);
				throw new InvalidOperationException(@string);
			}
			if (!this.WorkflowExportModeIsEnabled && this.SolutionPostProcessor == null)
			{
				IList<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(this.web);
				if (appInstances.Count > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (SPAppInstance spappInstance in appInstances)
					{
						stringBuilder.AppendLine();
						stringBuilder.Append(spappInstance.Title);
					}
					stringBuilder.AppendLine();
					ULS.SendTraceTag(2475855U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Cannot export web because it has apps installed on it. List of apps: {0}", new object[] { stringBuilder.ToString() });
					throw new SPException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SitePackaging_ContainsApps", new object[0]), new object[] { stringBuilder.ToString() }));
				}
			}
			SecurityContext.RunAsProcess(delegate
			{
				Verify.IsTrueTag(893831U, ULSCat.msoulscat_WSS_SolutionExporter, Directory.Exists(this.stagingDirectoryRoot), typeof(DirectoryNotFoundException), "The specified staging directory root does not exist.", new object[0]);
			});
			SPList catalog = this.web.GetCatalog(SPListTemplateType.SolutionCatalog);
			if (catalog != null)
			{
				catalog.CheckPermissions(SPBasePermissions.AddListItems | SPBasePermissions.ManageLists | SPBasePermissions.AddAndCustomizePages);
			}
			string cleanedSolutionPath = null;
			string solutionFileDirectory = Path.GetDirectoryName(this.solutionFilePath);
			SecurityContext.RunAsProcess(delegate
			{
				if (!string.IsNullOrEmpty(solutionFileDirectory) && !Directory.Exists(solutionFileDirectory))
				{
					string string6 = SPResource.GetString("SitePackaging_SolutionFileDirectoryNotValid", new object[0]);
					ULS.SendTraceTag(893832U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, string6);
					throw new InvalidOperationException(string6);
				}
			});
			try
			{
				using (this.stagingArea = new SolutionExporterTemporaryDirectory(this.stagingDirectoryRoot))
				{
					try
					{
						this.stagingArea.EnsureDirectoryExists();
					}
					catch (Exception ex)
					{
						string string2 = SPResource.GetString("SitePackaging_ErrorCreatingTemporaryDirectoryForStagingFiles", new object[0]);
						ULS.SendTraceTag(893833U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
						throw new InvalidOperationException(string2);
					}
					try
					{
						this.listUrlByGuid = this.GenerateGuidList();
					}
					catch (Exception ex2)
					{
						string string3 = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles", new object[0]);
						ULS.SendTraceTag(893834U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex2.ToString());
						throw new InvalidOperationException(string3);
					}
					try
					{
						this.GenerateSolutionFiles();
					}
					catch (SPException ex3)
					{
						ULS.SendTraceTag(893835U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex3.ToString());
						throw;
					}
					catch (FileNotFoundException ex4)
					{
						ULS.SendTraceTag(893836U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex4.ToString());
						throw;
					}
					catch (PathTooLongException)
					{
						string text = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_FileNameTooLong", new object[0]), new object[0]);
						ULS.SendTraceTag(893837U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text);
						throw new SPException(text);
					}
					catch (Exception ex5)
					{
						string string4 = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles", new object[0]);
						ULS.SendTraceTag(893838U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex5.ToString());
						throw new InvalidOperationException(string4);
					}
					try
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(this.stagingArea.FullPath);
						this.PerformGuidFixupOnDirectory(directoryInfo);
					}
					catch (Exception ex6)
					{
						string string5 = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles", new object[0]);
						ULS.SendTraceTag(893839U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex6.ToString());
						throw new InvalidOperationException(string5);
					}
					if (this.SolutionPostProcessor != null)
					{
						string solutionPostProcessorName = this.SolutionPostProcessorName;
						ULS.SendTraceTag(1411213U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Start of solution post processing. Web: '{0}', Solution Name: '{1}', Solution Post-Processor: {2}.", new object[]
						{
							this.web.ServerRelativeUrl,
							this.solutionName,
							solutionPostProcessorName
						});
						try
						{
							this.SolutionPostProcessor(this.stagingArea.FullPath);
						}
						catch (Exception ex7)
						{
							ULS.SendTraceTag(1411214U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, "Exception thrown during solution post processing. Web: '{0}', Solution Name: '{1}', Solution Post-Processor: {2}. Exception: {3}", new object[]
							{
								this.web.ServerRelativeUrl,
								this.solutionName,
								solutionPostProcessorName,
								ex7.ToString()
							});
							throw;
						}
						ULS.SendTraceTag(1411215U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "End of solution post processing. Web: '{0}', Solution Name: '{1}', Solution Post-Processor: {2}.", new object[]
						{
							this.web.ServerRelativeUrl,
							this.solutionName,
							solutionPostProcessorName
						});
					}
					this.EnsureTotalFileSizeIsInLimit();
					try
					{
						cleanedSolutionPath = this.GenerateCabinetFileFromStagingArea(this.solutionFilePath);
					}
					catch (UnauthorizedAccessException)
					{
						SecurityContext.RunAsProcess(delegate
						{
							cleanedSolutionPath = this.GenerateCabinetFileFromStagingArea(this.solutionFilePath);
						});
					}
					catch (Exception ex8)
					{
						string text2 = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorGeneratingCABFileFromStagingArea", new object[0]), new object[] { this.solutionFilePath });
						ULS.SendTraceTag(893840U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex8.ToString());
						throw new InvalidOperationException(text2);
					}
					SecurityContext.RunAsProcess(delegate
					{
						Verify.IsTrueTag(893841U, ULSCat.msoulscat_WSS_SolutionExporter, File.Exists(this.solutionFilePath), "Generation of the CAB file '{0}' did not throw an exception yet the file does not exist.", new object[] { this.solutionFilePath });
					});
				}
			}
			catch (UnauthorizedAccessException)
			{
				SecurityContext.RunAsProcess(delegate
				{
					this.stagingArea.Dispose();
				});
			}
			this.stagingArea = null;
			ULS.SendTraceTag(893842U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "SolutionExporter.ExportWeb() was left cleanly");
			return cleanedSolutionPath;
		}

		// Token: 0x1700372A RID: 14122
		// (get) Token: 0x0600B779 RID: 46969 RVA: 0x0049BA60 File Offset: 0x00499C60
		private string SolutionPostProcessorName
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, SPSolutionExporter.SolutionPostProcessorNameTemplate, new object[]
				{
					this.SolutionPostProcessor.Method.Name,
					this.SolutionPostProcessor.Method.ReflectedType.AssemblyQualifiedName
				});
			}
		}

		// Token: 0x0600B77A RID: 46970 RVA: 0x0049BAB0 File Offset: 0x00499CB0
		private void GenerateSolutionFiles()
		{
			this.propertiesOfFolders = new SortedList<string, SPSolutionExporter.ExportPropertyBag>();
			if (!this.WorkflowExportModeIsEnabled)
			{
				this.ExportWebWebParts();
			}
			this.searchSettingsListExists = SPSolutionExporter.VerifySearchConfigListExists(this.web);
			this.filesNotExportedYet = this.GetFilesInWeb(this.solutionWorkflowTemplateName);
			SPSolutionExporter.WebEventSummaryInfo webEventSummaryInfo = this.ExportWebEvents();
			SPSolutionExporter.ListInstancesExportSummaryInfo listInstancesExportSummaryInfo = this.ExportLists();
			SPSolutionExporter.WorkflowExportSummaryInfo workflowExportSummaryInfo = this.ExportWebWorkflows(listInstancesExportSummaryInfo);
			SPSolutionExporter.ModuleExportSummaryInfo moduleExportSummaryInfo = this.ExportModules();
			SPSolutionExporter.CustomActionExportSummaryInfo customActionExportSummaryInfo = this.ExportUserCustomActions(listInstancesExportSummaryInfo);
			SPSolutionExporter.WorkflowExportSummaryInfo workflowExportSummaryInfo2 = null;
			if (this.exportMode == SPSolutionExporter.ExportMode.FullPortability)
			{
				workflowExportSummaryInfo2 = this.ExportSiteWorkflows();
			}
			Guid guid = Guid.NewGuid();
			string text = null;
			if (!this.WorkflowExportModeIsEnabled)
			{
				text = this.ExportPropertyBags(guid);
			}
			Guid[] array;
			string[] array2;
			this.BuildFeatureGuid_Comments(out array, out array2, listInstancesExportSummaryInfo, moduleExportSummaryInfo, customActionExportSummaryInfo, workflowExportSummaryInfo2, workflowExportSummaryInfo, webEventSummaryInfo, text, guid);
			SPSolutionExporter.SiteTemplateExportSummaryInfo siteTemplateExportSummaryInfo = null;
			if (!this.WorkflowExportModeIsEnabled)
			{
				siteTemplateExportSummaryInfo = this.ExportSiteDefinition(array, array2);
			}
			ULS.SendTraceTag(893844U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating solution manifest file '{0}'", new object[] { "manifest.xml" });
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea("manifest.xml"), "manifest.xml"))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Solution", "http://schemas.microsoft.com/sharepoint/"))
				{
					Guid guid2 = Guid.NewGuid();
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SolutionId", null, guid2);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SharePointProductVersion", null, SPVersion.FullBuildVersion);
					using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "FeatureManifests", null))
					{
						SPSolutionExporter.AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, listInstancesExportSummaryInfo);
						SPSolutionExporter.AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, moduleExportSummaryInfo);
						SPSolutionExporter.AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, workflowExportSummaryInfo);
						SPSolutionExporter.AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, siteTemplateExportSummaryInfo);
						if (customActionExportSummaryInfo != null)
						{
							SPSolutionExporter.AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, customActionExportSummaryInfo);
						}
						if (webEventSummaryInfo != null)
						{
							SPSolutionExporter.AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, webEventSummaryInfo);
						}
						if (this.exportMode == SPSolutionExporter.ExportMode.FullPortability && workflowExportSummaryInfo2 != null)
						{
							SPSolutionExporter.AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, workflowExportSummaryInfo2);
						}
						if (text != null)
						{
							using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "FeatureManifest", null))
							{
								SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Location", null, text);
							}
						}
					}
					if (this.activationDependencies != null && this.activationDependencies.Count > 0)
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ActivationDependencies", null))
						{
							foreach (KeyValuePair<string, string> keyValuePair in this.activationDependencies)
							{
								using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ActivationDependency", null))
								{
									SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SolutionId", null, keyValuePair.Key);
									SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SolutionName", null, keyValuePair.Value);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600B77B RID: 46971 RVA: 0x0049BE94 File Offset: 0x0049A094
		private void EnsureTotalFileSizeIsInLimit()
		{
			long totalFileSize = this.stagingArea.GetTotalFileSize();
			if (totalFileSize > (long)SPSolutionExporter.MaxSolutionFileSize)
			{
				string text = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorFileContentTooLarge", new object[0]), new object[] { SPSolutionExporter.MaxSolutionFileSize });
				ULS.SendTraceTag(893845U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text, new object[] { ", totalFileSize = " + totalFileSize.ToString(CultureInfo.InvariantCulture) });
				throw new SPException(text);
			}
			ULS.SendTraceTag(893846U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Allowing CAB generation with totalFileSize = {0}", new object[] { totalFileSize });
		}

		// Token: 0x0600B77C RID: 46972 RVA: 0x0049BF50 File Offset: 0x0049A150
		private void BuildFeatureGuid_Comments(out Guid[] featureGuids, out string[] comments, SPSolutionExporter.ListInstancesExportSummaryInfo listInstancesExportSummaryInfo, SPSolutionExporter.ModuleExportSummaryInfo moduleExportSummaryInfo, SPSolutionExporter.CustomActionExportSummaryInfo customActionExportSummaryInfo, SPSolutionExporter.WorkflowExportSummaryInfo siteWorkflowExportSummaryInfo, SPSolutionExporter.WorkflowExportSummaryInfo webWorkflowExportSummaryInfo, SPSolutionExporter.WebEventSummaryInfo webEventSummaryInfo, string propBagFeaturePath, Guid propertyBagFeatureId)
		{
			comments = new string[7];
			featureGuids = new Guid[7];
			int num = 0;
			if (listInstancesExportSummaryInfo != null)
			{
				featureGuids[num] = listInstancesExportSummaryInfo.FeatureId;
				comments[num] = "List Feature";
				num++;
			}
			if (moduleExportSummaryInfo != null)
			{
				featureGuids[num] = moduleExportSummaryInfo.FeatureId;
				comments[num] = "Module Feature";
				num++;
			}
			if (webWorkflowExportSummaryInfo != null)
			{
				featureGuids[num] = webWorkflowExportSummaryInfo.FeatureId;
				comments[num] = "Web Workflow Feature";
				num++;
			}
			if (webEventSummaryInfo != null)
			{
				featureGuids[num] = webEventSummaryInfo.FeatureId;
				comments[num] = "Web EventReceivers Feature";
				num++;
			}
			if (siteWorkflowExportSummaryInfo != null && this.exportMode == SPSolutionExporter.ExportMode.FullPortability)
			{
				featureGuids[num] = siteWorkflowExportSummaryInfo.FeatureId;
				comments[num] = "Site WorkFlow Feature";
				num++;
			}
			if (customActionExportSummaryInfo != null)
			{
				featureGuids[num] = customActionExportSummaryInfo.FeatureId;
				comments[num] = "CustomAction Feature";
				num++;
			}
			if (propBagFeaturePath != null)
			{
				featureGuids[num] = propertyBagFeatureId;
				comments[num] = "Property Bag Feature";
				num++;
			}
		}

		// Token: 0x0600B77D RID: 46973 RVA: 0x0049C074 File Offset: 0x0049A274
		private static void AddFeatureManifestElementIfNotNull(XmlWriter writer, SPSolutionExporter.FeatureExportSummaryInfo featureExportSummaryInfo)
		{
			if (featureExportSummaryInfo != null)
			{
				using (new ScopedXmlWriterElement(writer, string.Empty, "FeatureManifest", null))
				{
					SPSolutionExporter.WriteXmlAttribute(writer, string.Empty, "Location", null, featureExportSummaryInfo.FeatureFileRelativePath);
				}
			}
		}

		// Token: 0x0600B77E RID: 46974 RVA: 0x0049C0CC File Offset: 0x0049A2CC
		private SortedList<string, SPSolutionExporter.SPFileInfo> GetFilesInWeb(string workflowTemplateName)
		{
			Verify.ArgumentNotNullTag(893847U, ULSCat.msoulscat_WSS_SolutionExporter, this.web, "web");
			Verify.IsTrueTag(893848U, ULSCat.msoulscat_WSS_SolutionExporter, this.web.Exists, "The specified SPWeb instance does not exist.", new object[0]);
			SortedList<string, SPSolutionExporter.SPFileInfo> sortedList = new SortedList<string, SPSolutionExporter.SPFileInfo>();
			List<Guid> list = new List<Guid>();
			foreach (object obj in this.web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist != null && SPSolutionExporter.ShouldExportUrl(splist.RootFolderUrl, SPSolutionExporter.UrlComparison.ExactRoot))
				{
					foreach (object obj2 in splist.Views)
					{
						SPView spview = (SPView)obj2;
						list.Add(spview.ID);
					}
				}
			}
			if (!string.IsNullOrEmpty(workflowTemplateName))
			{
				this.GetFilesForWorkflow(workflowTemplateName, sortedList);
				return sortedList;
			}
			this.GetFilesInFolderTree(this.web.RootFolder, sortedList, list);
			if (this.web.ThemedCssFolderUrl != null)
			{
				try
				{
					SPFolder folder = this.web.GetFolder(this.web.ThemedCssFolderUrl);
					if (folder.Files.Count > 0)
					{
						this.ThemeAppliedInWeb = folder.Url;
						if (!this.propertiesOfFolders.ContainsKey(folder.Url) && !this.propertiesOfFolders.ContainsKey(folder.Url))
						{
							this.propertiesOfFolders.Add(folder.Url, new SPSolutionExporter.ExportPropertyBag(folder.Properties, "Folder", false, false));
						}
					}
					foreach (object obj3 in folder.Files)
					{
						SPFile spfile = (SPFile)obj3;
						SPSolutionExporter.SPFileInfo fileInfo = this.GetFileInfo(spfile, folder.Url, false);
						if (fileInfo != null && !sortedList.ContainsKey(fileInfo.OldUrl))
						{
							sortedList.Add(fileInfo.OldUrl, fileInfo);
						}
					}
				}
				catch (ArgumentException ex)
				{
					this.ThemeAppliedInWeb = this.web.ThemedCssFolderUrl;
					ULS.SendTraceTag(893849U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesInWeb failed for getting folder {0}", new object[] { this.web.ThemedCssFolderUrl + ex.ToString() });
					return sortedList;
				}
				return sortedList;
			}
			return sortedList;
		}

		// Token: 0x0600B77F RID: 46975 RVA: 0x0049C374 File Offset: 0x0049A574
		private SPSolutionExporter.SPFileInfo GetFileInfo(SPFile file, string folderUrl, bool getFileListId)
		{
			SPSolutionExporter.SPFileInfo spfileInfo = new SPSolutionExporter.SPFileInfo();
			bool flag = false;
			spfileInfo.CustomizedPageStatus = file.CustomizedPageStatus;
			spfileInfo.OldFileName = file.Name;
			spfileInfo.OldUrl = file.Url;
			spfileInfo.FolderUrl = folderUrl;
			if (file.CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
			{
				spfileInfo.FileName = file.Name;
				spfileInfo.Url = file.Url;
			}
			else
			{
				spfileInfo.FileName = this.CleanFileName(file.Name, true, out flag);
				if (file.Url.Contains(file.Name))
				{
					spfileInfo.Url = file.Url.Replace(file.Name, spfileInfo.FileName);
				}
				if (spfileInfo.Url.Contains("/"))
				{
					string url = spfileInfo.Url;
					string text = url.Substring(url.LastIndexOf('/'), url.Length - url.LastIndexOf('/'));
					spfileInfo.Url = this.CleanPathName(spfileInfo.Url.Replace(text, string.Empty), '/') + text;
				}
			}
			SPList splist = file.GetContainingList();
			if (splist != null)
			{
				if (0UL != (splist.Flags & 16384UL))
				{
					spfileInfo.IsRootWebOnly = true;
				}
				else
				{
					spfileInfo.IsRootWebOnly = false;
				}
			}
			if (file.InDocumentLibrary)
			{
				if (file.Item == null)
				{
					spfileInfo.FileHasItem = false;
				}
				else
				{
					spfileInfo.FileHasItem = true;
					if (splist == null)
					{
						splist = file.GetContainingList();
					}
					if (splist != null)
					{
						bool flag2 = SPSolutionExporter.IsSearchConfigurationList(splist);
						if (SPSolutionExporter.ShouldAlwaysIncludeContentForList(splist) && !flag2)
						{
							spfileInfo.SkipFile = false;
						}
						else if ((!this.includeWebContent && splist.BaseTemplate != SPListTemplateType.NoCodeWorkflows) || (splist.Flags & 8192UL) != 0UL || flag2)
						{
							spfileInfo.SkipFile = true;
						}
					}
				}
			}
			else
			{
				spfileInfo.FileHasItem = false;
			}
			spfileInfo.InDocumentLibrary = file.InDocumentLibrary;
			if (file.Properties["DontSaveInTemplate"] != null)
			{
				string text2 = file.Properties["DontSaveInTemplate"].ToString();
				if (text2.Equals("true", StringComparison.OrdinalIgnoreCase))
				{
					spfileInfo.SkipFile = true;
				}
			}
			if (splist != null && !SPSolutionExporter.ShouldExportUrl(splist.RootFolderUrl, SPSolutionExporter.UrlComparison.ExactRoot))
			{
				spfileInfo.SkipFile = true;
			}
			if (file.Properties.Count > 0 && !spfileInfo.SkipFile)
			{
				spfileInfo.FileProperties = new SPSolutionExporter.ExportPropertyBag(file.Properties, "File", false, spfileInfo.IsRootWebOnly);
				if (!this.propertiesOfFolders.ContainsKey(spfileInfo.OldUrl))
				{
					this.propertiesOfFolders.Add(spfileInfo.OldUrl, new SPSolutionExporter.ExportPropertyBag(file.Properties, "File", false, spfileInfo.IsRootWebOnly));
				}
			}
			spfileInfo.Length = file.Length;
			spfileInfo.SetupPath = file.SetupPath;
			spfileInfo.HasFowardLinks = false;
			if (file.ForwardLinks != null && file.ForwardLinks.Count > 0)
			{
				spfileInfo.HasFowardLinks = true;
			}
			if (getFileListId)
			{
				try
				{
					spfileInfo.ListId = ((file.ListItemAllFields != null) ? file.ListItemAllFields.ParentList.ID : Guid.Empty);
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(893851U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, "Error in getting List Id of a file: " + ex.ToString());
				}
			}
			return spfileInfo;
		}

		// Token: 0x0600B780 RID: 46976 RVA: 0x0049C6A4 File Offset: 0x0049A8A4
		private string CleanPathName(string pathname, char splitOn)
		{
			string[] array = pathname.Split(new char[] { splitOn });
			bool flag = false;
			string text = string.Empty;
			for (int i = 0; i < array.Length; i++)
			{
				if (this.CleanedPaths.ContainsKey(array[i]))
				{
					array[i] = this.CleanedPaths[array[i]];
				}
				else
				{
					string text2 = array[i];
					array[i] = this.CleanFileName(array[i], true, out flag);
					if (flag)
					{
						this.CleanedPaths.Add(text2, array[i]);
					}
				}
				text = (string.IsNullOrEmpty(text) ? array[i] : (text + splitOn + array[i]));
			}
			return text;
		}

		// Token: 0x0600B781 RID: 46977 RVA: 0x0049C748 File Offset: 0x0049A948
		private string CleanFileName(string filename, bool unique, out bool cleaned)
		{
			cleaned = false;
			if (!string.IsNullOrEmpty(filename))
			{
				for (int i = 0; i < filename.Length; i++)
				{
					if ((!char.IsLetterOrDigit(filename[i]) && filename[i] != '-' && filename[i] != '_' && filename[i] != '.' && filename[i] != '\\' && filename[i] != ' ') || filename[i] > '\u007f')
					{
						filename = filename.Replace(filename[i].ToString(), " ");
						cleaned = true;
					}
				}
				if (cleaned && unique)
				{
					filename = filename.Replace(" ", string.Empty);
					while (filename.IndexOf("..") >= 0)
					{
						filename = filename.Replace("..", ".");
					}
					filename = this.MakeUnique + filename;
					this.MakeUnique++;
				}
				return filename;
			}
			return string.Empty;
		}

		// Token: 0x0600B782 RID: 46978 RVA: 0x0049C848 File Offset: 0x0049AA48
		private void GetFilesForWorkflow(string workflowTemplateName, SortedList<string, SPSolutionExporter.SPFileInfo> filesInFolder)
		{
			Verify.ArgumentNotNullTag(893852U, ULSCat.msoulscat_WSS_SolutionExporter, this.web, "web");
			Verify.ArgumentNotEmptyTag(893853U, ULSCat.msoulscat_WSS_SolutionExporter, workflowTemplateName, "workflowTemplateName");
			Verify.ArgumentNotNullTag(893854U, ULSCat.msoulscat_WSS_SolutionExporter, filesInFolder, "filesInFolder");
			ULS.SendTraceTag(893855U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesForWorkflow() looking at folder: '{0}'", new object[] { workflowTemplateName });
			SPListCollection listsOfTemplate = this.web.GetListsOfTemplate(SPListTemplateType.NoCodeWorkflows);
			SPListCollection listsOfTemplate2 = this.web.GetListsOfTemplate(SPListTemplateType.NoCodePublic);
			List<SPList> list = new List<SPList>();
			foreach (object obj in listsOfTemplate)
			{
				SPList splist = (SPList)obj;
				list.Add(splist);
			}
			foreach (object obj2 in listsOfTemplate2)
			{
				SPList splist2 = (SPList)obj2;
				list.Add(splist2);
			}
			if (list.Count <= 0)
			{
				string text = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingWorkflowTemplateWorkflowFolderNotFound", new object[0]), new object[] { workflowTemplateName });
				ULS.SendTraceTag(893856U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text);
				throw new SPException(text);
			}
			SPFolder spfolder = null;
			bool flag = false;
			foreach (SPList splist3 in list)
			{
				SPFolder rootFolder = splist3.RootFolder;
				string text2 = rootFolder.ServerRelativeUrl + "/" + workflowTemplateName;
				SPFolder folder = this.web.GetFolder(text2);
				if (!folder.Exists)
				{
					ULS.SendTraceTag(893857U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "The folder at url '{1}' does not have a workflow template named '{0}', will skip this folder.", new object[] { workflowTemplateName, rootFolder.ServerRelativeUrl });
				}
				else if (spfolder == null)
				{
					spfolder = folder;
					if (0UL != (splist3.Flags & 16384UL))
					{
						flag = true;
					}
					ULS.SendTraceTag(893858U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Will export '{0}' workflow template from folder at url '{1}'", new object[] { workflowTemplateName, rootFolder.ServerRelativeUrl });
				}
				else
				{
					ULS.SendTraceTag(893859U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "The folder at url '{1}' does have a workflow template named '{0}', but will export the previous workflow found.", new object[] { workflowTemplateName, rootFolder.ServerRelativeUrl });
				}
			}
			if (spfolder == null)
			{
				string text = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingWorkflowTemplateFolderNotFound", new object[0]), new object[] { workflowTemplateName });
				ULS.SendTraceTag(893888U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text);
				throw new SPException(text);
			}
			if (!this.propertiesOfFolders.ContainsKey(spfolder.Url))
			{
				this.propertiesOfFolders.Add(spfolder.Url, new SPSolutionExporter.ExportPropertyBag(spfolder.Properties, "Folder", false, flag));
			}
			foreach (object obj3 in spfolder.Files)
			{
				SPFile spfile = (SPFile)obj3;
				SPSolutionExporter.SPFileInfo fileInfo = this.GetFileInfo(spfile, spfolder.Url, true);
				if (fileInfo != null)
				{
					filesInFolder.Add(fileInfo.OldUrl, fileInfo);
				}
				ULS.SendTraceTag(893889U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesForWorkFlow() found file: '{0}' with {1} web parts", new object[]
				{
					fileInfo.Url,
					fileInfo.WebParts.Count
				});
			}
		}

		// Token: 0x0600B783 RID: 46979 RVA: 0x0049CC64 File Offset: 0x0049AE64
		private static bool IsDontSaveInTemplate(SPFolder folder)
		{
			if (SPSolutionExporter.IsDontSaveInTemplate(folder.Properties))
			{
				return true;
			}
			SPList parentListNoThrow = folder.ParentListNoThrow;
			if (parentListNoThrow != null && parentListNoThrow.BaseType != SPBaseType.DocumentLibrary && parentListNoThrow.BaseType != SPBaseType.Survey)
			{
				string serverRelativeUrl = folder.ServerRelativeUrl;
				string rootFolderUrl = parentListNoThrow.RootFolderUrl;
				if (serverRelativeUrl.StartsWith(rootFolderUrl + "/attachments/", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600B784 RID: 46980 RVA: 0x0049CCC4 File Offset: 0x0049AEC4
		private static bool IsDontSaveInTemplate(Hashtable properties)
		{
			bool flag = false;
			object obj = properties["DontSaveInTemplate"];
			if (obj != null)
			{
				flag = obj.ToString().Equals("true", StringComparison.OrdinalIgnoreCase);
			}
			return flag;
		}

		// Token: 0x0600B785 RID: 46981 RVA: 0x0049CCFC File Offset: 0x0049AEFC
		private void GetFilesInFolderTree(SPFolder folder, SortedList<string, SPSolutionExporter.SPFileInfo> filesInFolder, List<Guid> webViews)
		{
			Verify.ArgumentNotNullTag(893890U, ULSCat.msoulscat_WSS_SolutionExporter, this.web, "web");
			Verify.ArgumentNotNullTag(893891U, ULSCat.msoulscat_WSS_SolutionExporter, folder, "folder");
			Verify.ArgumentNotNullTag(893892U, ULSCat.msoulscat_WSS_SolutionExporter, filesInFolder, "filesInFolder");
			ULS.SendTraceTag(893893U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesInFolderTree() looking at folder: '{0}'", new object[] { folder.Url });
			int num = 0;
			bool flag = false;
			bool flag2 = SPSolutionExporter.IsDontSaveInTemplate(folder);
			if (flag2)
			{
				this.ExcludeFolders.Add(SPUtility.ConcatUrls(folder.Url, string.Empty));
				return;
			}
			if (folder.Url != null && !SPSolutionExporter.ShouldExportUrl(folder.Url, SPSolutionExporter.UrlComparison.Exact | SPSolutionExporter.UrlComparison.Prefix))
			{
				flag = true;
			}
			if (!this.propertiesOfFolders.ContainsKey(folder.Url) && !flag2)
			{
				bool flag3 = false;
				SPList parentListNoThrow = folder.ParentListNoThrow;
				if (parentListNoThrow != null)
				{
					if (0UL != (parentListNoThrow.Flags & 16384UL))
					{
						flag3 = true;
					}
					if (((parentListNoThrow.Flags & 8192UL) == 0UL || string.Compare(folder.ServerRelativeUrl, parentListNoThrow.RootFolderUrl, StringComparison.OrdinalIgnoreCase) == 0 || folder.Item == null) && !flag)
					{
						this.propertiesOfFolders.Add(folder.Url, new SPSolutionExporter.ExportPropertyBag(folder.Properties, "Folder", false, flag3));
					}
				}
				else if (!flag)
				{
					this.propertiesOfFolders.Add(folder.Url, new SPSolutionExporter.ExportPropertyBag(folder.Properties, "Folder", false, flag3));
				}
			}
			foreach (object obj in folder.Files)
			{
				SPFile spfile = (SPFile)obj;
				if (string.Compare(Path.GetExtension(spfile.Name), ".dwt", StringComparison.OrdinalIgnoreCase) != 0)
				{
					SPSolutionExporter.SPFileInfo fileInfo = this.GetFileInfo(spfile, folder.Url, false);
					if (string.Compare(Path.GetExtension(spfile.Name), ".aspx", StringComparison.OrdinalIgnoreCase) == 0)
					{
						List<SPSolutionExporter.WebWebPart> list = new List<SPSolutionExporter.WebWebPart>();
						if (this.WebWebParts.ContainsKey(spfile.ServerRelativeUrl))
						{
							list = this.WebWebParts[spfile.ServerRelativeUrl];
						}
						try
						{
							SPLimitedWebPartManager limitedWebPartManager = spfile.GetLimitedWebPartManager(PersonalizationScope.Shared);
							using (limitedWebPartManager)
							{
								SPAttachedProperties attachedProperties = limitedWebPartManager.WebPartManager.AttachedProperties;
								foreach (object obj2 in limitedWebPartManager.WebParts)
								{
									global::System.Web.UI.WebControls.WebParts.WebPart webPart = obj2 as global::System.Web.UI.WebControls.WebParts.WebPart;
									if (webPart != null)
									{
										SPAttachedProperty spattachedProperty = attachedProperties.Get(obj2, "ExportToWspAsBlob");
										SPSolutionExporter.WebPartSummaryInfo webPartSummaryInfo = new SPSolutionExporter.WebPartSummaryInfo();
										webPartSummaryInfo.HasAttachedOrNonPersonalized = SPSolutionExporter.WebpartAttachedProperty(spattachedProperty);
										Guid storageKey = WSSProps.GetStorageKey(webPart, limitedWebPartManager.WebPartManager.AttachedProperties);
										for (int i = 0; i < list.Count; i++)
										{
											SPSolutionExporter.WebWebPart webWebPart = list[i];
											if (webWebPart.Id == storageKey)
											{
												webPartSummaryInfo.WebpartStorageKey = storageKey;
												webPartSummaryInfo.BlobWebpart = webWebPart;
												webPartSummaryInfo.FileUrl = spfile.ServerRelativeUrl;
												break;
											}
										}
										if (webPartSummaryInfo.BlobWebpart != null)
										{
											BaseXsltListWebPart baseXsltListWebPart = obj2 as BaseXsltListWebPart;
											if (baseXsltListWebPart != null)
											{
												webPartSummaryInfo.BlobWebpart.WebId = new Guid?(baseXsltListWebPart.WebId);
											}
										}
										webPartSummaryInfo.WebPartID = webPart.ID;
										webPartSummaryInfo.ZoneIndex = webPart.ZoneIndex;
										try
										{
											webPartSummaryInfo.ZoneId = limitedWebPartManager.GetZoneID(webPart);
											webPart.ExportMode = WebPartExportMode.All;
											XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
											xmlWriterSettings.OmitXmlDeclaration = true;
											StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
											limitedWebPartManager.ExportWebPart(webPart, new XmlTextWriter(stringWriter)
											{
												Formatting = Formatting.Indented
											});
											webPartSummaryInfo.SerializedXml = stringWriter.ToString();
											if (!string.IsNullOrEmpty(webPartSummaryInfo.SerializedXml))
											{
												string text = this.web.ID.ToString("D");
												string text2 = Guid.Empty.ToString("D");
												webPartSummaryInfo.SerializedXml = webPartSummaryInfo.SerializedXml.Replace(text, text2);
											}
											if (webPartSummaryInfo.SerializedXml.Contains("<![CDATA["))
											{
												webPartSummaryInfo.DoEmitBlob = true;
												webPartSummaryInfo.SerializedXml = string.Empty;
												fileInfo.HasFileWithBlobWebPart = true;
												ULS.SendTraceTag(893894U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, "CDATA inside CDATA blob");
											}
											Type type = webPart.GetType();
											if (type == typeof(SPUserCodeWebPart))
											{
												webPartSummaryInfo.DoEmitBlob = true;
												webPartSummaryInfo.SerializedXml = string.Empty;
												fileInfo.HasFileWithBlobWebPart = true;
											}
											ListViewWebPart listViewWebPart = webPart as ListViewWebPart;
											XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
											if (listViewWebPart != null)
											{
												webPartSummaryInfo.IsView = webViews.Contains(listViewWebPart.View.ID);
												webPartSummaryInfo.ViewID = listViewWebPart.View.ID;
											}
											else if (xsltListViewWebPart != null)
											{
												webPartSummaryInfo.IsView = webViews.Contains(xsltListViewWebPart.view.ID);
												webPartSummaryInfo.ViewID = xsltListViewWebPart.view.ID;
											}
											else
											{
												webPartSummaryInfo.IsView = false;
											}
										}
										catch (WebPartPageUserException ex)
										{
											webPartSummaryInfo.DoEmitBlob = true;
											fileInfo.HasFileWithBlobWebPart = true;
											webPartSummaryInfo.SerializedXml = string.Empty;
											ULS.SendTraceTag(893895U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
										}
										try
										{
											string text3 = string.Concat(new string[]
											{
												Convert.ToString(num, CultureInfo.InvariantCulture),
												"-",
												webPartSummaryInfo.ZoneId,
												"-",
												webPartSummaryInfo.ZoneIndex.ToString(CultureInfo.InvariantCulture)
											});
											fileInfo.WebParts.Add(text3, webPartSummaryInfo);
											num++;
											if (!fileInfo.HasFileWithBlobWebPart)
											{
												fileInfo.HasFileWithBlobWebPart = SPSolutionExporter.EmitBlob(this.web, webPartSummaryInfo);
											}
											continue;
										}
										catch (Exception ex2)
										{
											string text4 = ex2.ToString();
											string @string = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles", new object[0]);
											ULS.SendTraceTag(893896U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text4);
											throw new SPException(@string);
										}
									}
									string string2 = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles", new object[0]);
									throw new SPException(string2);
								}
							}
						}
						catch (FileNotFoundException ex3)
						{
							ULS.SendTraceTag(893897U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex3.ToString());
							fileInfo.SkipFile = true;
						}
					}
					if (fileInfo != null)
					{
						filesInFolder.Add(fileInfo.OldUrl, fileInfo);
					}
					ULS.SendTraceTag(893898U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesInFolderTree() found file: '{0}' with {1} web parts", new object[]
					{
						fileInfo.Url,
						fileInfo.WebParts.Count
					});
				}
			}
			foreach (object obj3 in folder.SubFolders)
			{
				SPFolder spfolder = (SPFolder)obj3;
				ULS.SendTraceTag(893899U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesInFolderTree() found sub-folder: '{0}'", new object[] { spfolder.Url });
				if (!this.web.IsRootWeb && !SPSolutionExporter.ShouldExportFolder(spfolder))
				{
					ULS.SendTraceTag(893900U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesInFolderTree() is ignoring sub-folder: '{0}'", new object[] { spfolder.Url });
				}
				else
				{
					if (spfolder.ParentListNoThrow != null && spfolder.ParentList.BaseTemplate == SPListTemplateType.AccessRequest)
					{
						spfolder.Properties["DontSaveInTemplate"] = true;
					}
					this.GetFilesInFolderTree(spfolder, filesInFolder, webViews);
				}
			}
		}

		// Token: 0x0600B786 RID: 46982 RVA: 0x0049D550 File Offset: 0x0049B750
		private static bool WebpartAttachedProperty(SPAttachedProperty HasAttachedOrNonPersonalized)
		{
			return HasAttachedOrNonPersonalized != null;
		}

		// Token: 0x0600B787 RID: 46983 RVA: 0x0049D558 File Offset: 0x0049B758
		private object CheckForDbNull(object sqlValue)
		{
			if (sqlValue is DBNull)
			{
				sqlValue = null;
			}
			return sqlValue;
		}

		// Token: 0x0600B788 RID: 46984 RVA: 0x0049D568 File Offset: 0x0049B768
		private void ExportWebWebParts()
		{
			if (this.web == null || this.web.Site == null)
			{
				ULS.SendTraceTag(893901U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ExportWebPart method has web or site equal null");
				return;
			}
			SqlSession sqlSession = this.web.Site.SqlSession;
			SPSqlCommand spsqlCommand2;
			SPSqlCommand spsqlCommand = (spsqlCommand2 = SPStoredProceduresContent.proc_EnumerateWebPartsForWeb(new Guid?(this.web.Site.SiteId), new Guid?(this.web.ID), new bool?(false)));
			try
			{
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
				{
					this.WebWebParts = new SortedList<string, List<SPSolutionExporter.WebWebPart>>();
					this.BlobListGuids = new SortedList<string, List<SPSolutionExporter.FileListGuid>>();
					while (sqlDataReader.Read())
					{
						try
						{
							List<SPSolutionExporter.WebWebPart> list = new List<SPSolutionExporter.WebWebPart>();
							List<SPSolutionExporter.FileListGuid> list2 = new List<SPSolutionExporter.FileListGuid>();
							SPSolutionExporter.WebWebPart webWebPart = new SPSolutionExporter.WebWebPart();
							SPSolutionExporter.FileListGuid fileListGuid = new SPSolutionExporter.FileListGuid();
							webWebPart.Id = (Guid)sqlDataReader["tp_ID"];
							webWebPart.ListId = (Guid?)this.CheckForDbNull(sqlDataReader["tp_ListId"]);
							webWebPart.Type = (byte?)this.CheckForDbNull(sqlDataReader["tp_Type"]);
							webWebPart.Flags = (int?)this.CheckForDbNull(sqlDataReader["tp_Flags"]);
							webWebPart.DisplayName = (string)this.CheckForDbNull(sqlDataReader["tp_DisplayName"]);
							webWebPart.Version = (int?)this.CheckForDbNull(sqlDataReader["tp_Version"]);
							webWebPart.Url = "/" + sqlDataReader[6].ToString();
							webWebPart.PartOrder = (int?)this.CheckForDbNull(sqlDataReader["tp_PartOrder"]);
							webWebPart.ZoneId = (string)this.CheckForDbNull(sqlDataReader["tp_ZoneID"]);
							webWebPart.IsIncluded = (bool)sqlDataReader["tp_IsIncluded"];
							webWebPart.FrameSet = (int)((byte)sqlDataReader["tp_FrameState"]);
							webWebPart.WebpartTypeId = (Guid?)this.CheckForDbNull(sqlDataReader["tp_WebPartTypeId"]);
							webWebPart.SolutionId = (Guid?)this.CheckForDbNull(sqlDataReader["tp_SolutionId"]);
							webWebPart.AllUsersProperties = (byte[])this.CheckForDbNull(sqlDataReader["tp_AllUsersProperties"]);
							webWebPart.PerUserProperties = (byte[])this.CheckForDbNull(sqlDataReader["tp_PerUserProperties"]);
							webWebPart.WebPartIdProperty = (string)this.CheckForDbNull(sqlDataReader["tp_WebPartIdProperty"]);
							webWebPart.Source = (string)this.CheckForDbNull(sqlDataReader["tp_Source"]);
							webWebPart.View = (byte[])this.CheckForDbNull(sqlDataReader["tp_View"]);
							webWebPart.Assembly = (string)this.CheckForDbNull(sqlDataReader["tp_Assembly"]);
							webWebPart.Class = (string)this.CheckForDbNull(sqlDataReader["tp_Class"]);
							if (webWebPart.ListId != null)
							{
								SPList listById = this.web.Lists.GetListById(webWebPart.ListId.Value, false);
								if (listById != null)
								{
									fileListGuid.ListGuid = webWebPart.ListId.Value;
									fileListGuid.ListUrl = listById.RootFolderUrl;
								}
							}
							if (this.WebWebParts.ContainsKey(webWebPart.Url))
							{
								list = this.WebWebParts[webWebPart.Url];
								list.Add(webWebPart);
								this.WebWebParts[webWebPart.Url] = list;
								list2 = this.BlobListGuids[webWebPart.Url];
								list2.Add(fileListGuid);
								this.BlobListGuids[webWebPart.Url] = list2;
							}
							else
							{
								list.Add(webWebPart);
								this.WebWebParts.Add(webWebPart.Url, list);
								list2.Add(fileListGuid);
								this.BlobListGuids.Add(webWebPart.Url, list2);
							}
						}
						catch (SPException ex)
						{
							ULS.SendTraceTag(893902U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, "ExportWebWebParts failed with error:" + ex.ToString());
						}
					}
					sqlDataReader.Close();
				}
			}
			finally
			{
				if (spsqlCommand2 != null)
				{
					((IDisposable)spsqlCommand2).Dispose();
				}
			}
		}

		// Token: 0x0600B789 RID: 46985 RVA: 0x0049DA00 File Offset: 0x0049BC00
		private Dictionary<Guid, string> GenerateGuidList()
		{
			Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
			foreach (object obj in this.web.Lists)
			{
				SPList splist = (SPList)obj;
				if (!dictionary.ContainsKey(splist.ID))
				{
					dictionary.Add(splist.ID, splist.RootFolder.Url);
				}
			}
			this.filesGuidFixed = new List<string>();
			return dictionary;
		}

		// Token: 0x0600B78A RID: 46986 RVA: 0x0049DB38 File Offset: 0x0049BD38
		private void PerformGuidFixupOnDirectory(DirectoryInfo directoryInfo)
		{
			SecurityContext.RunAsProcess(delegate
			{
				foreach (DirectoryInfo directoryInfo2 in directoryInfo.GetDirectories())
				{
					this.PerformGuidFixupOnDirectory(directoryInfo2);
				}
				foreach (FileInfo fileInfo in directoryInfo.GetFiles())
				{
					if (SPSolutionExporter.ArrayContainsValue(this.FileExtensionsToFixGuid, fileInfo.Extension, StringComparison.OrdinalIgnoreCase) && !this.filesGuidFixed.Contains(fileInfo.FullName))
					{
						this.PerformContentFixupOnFile(fileInfo.FullName);
					}
				}
			});
		}

		// Token: 0x0600B78B RID: 46987 RVA: 0x0049DC08 File Offset: 0x0049BE08
		private bool PerformContentFixupOnFile(string fileFullPath)
		{
			string originalFileContents = null;
			string modifiedFileContents = null;
			SecurityContext.RunAsProcess(delegate
			{
				using (TextReader textReader = new StreamReader(fileFullPath))
				{
					originalFileContents = textReader.ReadToEnd();
					modifiedFileContents = originalFileContents;
				}
			});
			if (fileFullPath.IndexOf(".xoml.wfconfig.xml", StringComparison.Ordinal) > 0)
			{
				modifiedFileContents = SPSolutionExporter.rgWFVersion.Replace(modifiedFileContents, SPSolutionExporter.xomlVersion);
				modifiedFileContents = SPSolutionExporter.rgWFRulesVersion.Replace(modifiedFileContents, SPSolutionExporter.rulesVersion);
				modifiedFileContents = SPSolutionExporter.rgWFFormVersion.Replace(modifiedFileContents, SPSolutionExporter.workflowFormVersion);
				modifiedFileContents = SPSolutionExporter.rgWFInstantiationVersion.Replace(modifiedFileContents, SPSolutionExporter.workflowInstantiationVersion);
				modifiedFileContents = SPSolutionExporter.rgWFAssociationVersion.Replace(modifiedFileContents, SPSolutionExporter.workflowAssociationVersion);
			}
			foreach (KeyValuePair<Guid, string> keyValuePair in this.listUrlByGuid)
			{
				string text = keyValuePair.Key.ToString();
				string value = keyValuePair.Value;
				string text2 = string.Format(CultureInfo.InvariantCulture, "$ListId:{0};", new object[] { value.Replace(";", "%3b") });
				modifiedFileContents = modifiedFileContents.Replace(text.ToLowerInvariant(), text2);
				modifiedFileContents = modifiedFileContents.Replace(text.ToUpperInvariant(), text2);
			}
			if (string.Compare(originalFileContents, modifiedFileContents, StringComparison.Ordinal) != 0)
			{
				try
				{
					using (TextWriter textWriter = new StreamWriter(fileFullPath))
					{
						textWriter.Write(modifiedFileContents);
					}
				}
				catch (UnauthorizedAccessException)
				{
					SecurityContext.RunAsProcess(delegate
					{
						using (TextWriter textWriter2 = new StreamWriter(fileFullPath))
						{
							textWriter2.Write(modifiedFileContents);
						}
					});
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600B78C RID: 46988 RVA: 0x0049DE5C File Offset: 0x0049C05C
		private SPSolutionExporter.ListInstancesExportSummaryInfo ExportLists()
		{
			SPSolutionExporter.ModuleExportSummaryInfo moduleExportSummaryInfo = null;
			SPSolutionExporter.ListInstancesExportSummaryInfo listInstancesExportSummaryInfo = new SPSolutionExporter.ListInstancesExportSummaryInfo();
			foreach (object obj in this.web.Lists)
			{
				SPList splist = (SPList)obj;
				if (SPSolutionExporter.ShouldExportUrl(splist.RootFolderUrl, SPSolutionExporter.UrlComparison.ExactRoot) && !SPSolutionExporter.IsDontSaveInTemplate(splist.RootFolder) && splist.BaseTemplate != SPListTemplateType.AccessRequest)
				{
					SPList splist2 = splist;
					if (this.WorkflowExportModeIsEnabled)
					{
						Guid listId = this.filesNotExportedYet.Values[0].ListId;
						splist2 = this.web.Lists[listId];
					}
					string title = splist2.Title;
					string url = splist2.RootFolder.Url;
					try
					{
						if (!this.web.IsRootWeb && !SPSolutionExporter.ShouldExportList(splist2))
						{
							string text = string.Format(this.web.UICulture, "Skipping export of list '{0}' with root folder '{1}' in web '{2}'", new object[]
							{
								splist.Title,
								splist.RootFolder.Url,
								this.web.Url
							});
							ULS.SendTraceTag(893903U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text);
						}
						else
						{
							SPSolutionExporter.ListExportSummaryInfo listExportSummaryInfo = this.ExportList(splist2);
							listInstancesExportSummaryInfo.ListExportSummaryInfoEntries.Add(listExportSummaryInfo.RootFolderUrl, listExportSummaryInfo);
							listInstancesExportSummaryInfo.TotalWorkflowAssociations += listExportSummaryInfo.WorkflowAssociationSummaryInfoEntries.Count;
							if (this.WorkflowExportModeIsEnabled)
							{
								break;
							}
						}
					}
					catch (Exception ex)
					{
						string text2 = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingList", new object[0]), new object[] { title, url });
						ULS.SendTraceTag(893904U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
						throw new SPException(text2);
					}
				}
			}
			string workFlowXmlFile = null;
			List<SPSolutionExporter.WorkflowContentType> workflowContentTypes = null;
			string workflowForm = null;
			string text3 = null;
			if (this.WorkflowExportModeIsEnabled)
			{
				moduleExportSummaryInfo = new SPSolutionExporter.ModuleExportSummaryInfo();
				this.ExportModuleFiles(moduleExportSummaryInfo, true, out workFlowXmlFile);
				SecurityContext.RunAsProcess(delegate
				{
					workflowContentTypes = this.ParseWorkflowXml(workFlowXmlFile, out workflowForm);
				});
				if (!string.IsNullOrEmpty(workflowForm) && !workflowForm.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text3 = "/" + workflowForm;
				}
			}
			this.ExportListsManifest(listInstancesExportSummaryInfo, moduleExportSummaryInfo, workflowContentTypes, workflowForm, text3);
			this.GenerateEmptyFeatureResxFile(this.ListInstancesPartitionName);
			ULS.SendTraceTag(893907U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} lists.", new object[] { listInstancesExportSummaryInfo.ListExportSummaryInfoEntries.Count });
			return listInstancesExportSummaryInfo;
		}

		// Token: 0x0600B78D RID: 46989 RVA: 0x0049E224 File Offset: 0x0049C424
		private void ExportListsManifest(SPSolutionExporter.ListInstancesExportSummaryInfo exportSummary, SPSolutionExporter.ModuleExportSummaryInfo moduleExportSummary, List<SPSolutionExporter.WorkflowContentType> workflowContentTypes, string workflowForm, string serverRelativeworkflowForm)
		{
			SPSolutionExporter.<>c__DisplayClass35 CS$<>8__locals1 = new SPSolutionExporter.<>c__DisplayClass35();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.featureManifestFileRelativePath = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", this.ListInstancesPartitionName);
			ULS.SendTraceTag(893905U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating list instances feature manifest file '{0}'", new object[] { CS$<>8__locals1.featureManifestFileRelativePath });
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(CS$<>8__locals1.featureManifestFileRelativePath), CS$<>8__locals1.featureManifestFileRelativePath))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
				{
					if (this.WorkflowExportModeIsEnabled)
					{
						if (this.WorkFlowFields != null && this.WorkFlowFields.Count > 0)
						{
							foreach (string text in this.WorkFlowFields.Keys)
							{
								SPSolutionExporter.WriteXmlToWriter(scopedXmlWriter.Value, this.WorkFlowFields[text].ToString());
							}
						}
						if (workflowContentTypes != null && workflowContentTypes.Count > 0)
						{
							foreach (SPSolutionExporter.WorkflowContentType workflowContentType in workflowContentTypes)
							{
								if (!string.IsNullOrEmpty(workflowContentType.ContentTypeSchema))
								{
									if (!workflowContentType.ContentTypeSchema.Contains(serverRelativeworkflowForm) && workflowContentType.ContentTypeSchema.Contains(workflowForm))
									{
										workflowContentType.ContentTypeSchema = workflowContentType.ContentTypeSchema.Replace(workflowForm, serverRelativeworkflowForm);
									}
									SPSolutionExporter.WriteXmlToWriter(scopedXmlWriter.Value, workflowContentType.ContentTypeSchema);
								}
								else
								{
									using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ContentType", null))
									{
										SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Name", null, workflowContentType.ContentTypeName);
										SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "ID", null, workflowContentType.ContentTypeId);
										SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Description", null, workflowContentType.ContentTypeDescription);
										using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "FieldRefs", null))
										{
											foreach (KeyValuePair<string, string> keyValuePair in workflowContentType.FieldRefs)
											{
												using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "FieldRef", null))
												{
													SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "ID", null, keyValuePair.Key);
													SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Name", null, keyValuePair.Value);
												}
											}
										}
										this.WriteWFDocuments(scopedXmlWriter.Value, serverRelativeworkflowForm);
									}
								}
							}
						}
					}
					bool flag = false;
					foreach (KeyValuePair<string, SPSolutionExporter.ListExportSummaryInfo> keyValuePair2 in exportSummary.ListExportSummaryInfoEntries)
					{
						SPSolutionExporter.ListExportSummaryInfo value = keyValuePair2.Value;
						if (value.eventReceivers.Count > 0 && !this.isExportingWorkflowServiceFolder)
						{
							flag = true;
						}
						using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ListInstance", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "FeatureId", null, value.TemplateFeatureId);
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "TemplateType", null, (int)value.BaseTemplate);
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Title", null, value.Title);
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Description", null, value.Description);
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Url", null, value.RootFolderUrl);
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "CustomSchema", null, value.SchemaFilePath);
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "HyperlinkBaseUrl", null, this.web.Url);
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "RootWebOnly", null, value.IsRootWebOnly);
							if (!string.IsNullOrEmpty(value.DataSourceXml))
							{
								SPSolutionExporter.WriteXmlToWriter(scopedXmlWriter.Value, value.DataSourceXml);
							}
							SPList listById = this.web.Lists.GetListById(value.ID, false);
							if (listById != null)
							{
								SPDocumentLibrary spdocumentLibrary = listById as SPDocumentLibrary;
								SPPictureLibrary sppictureLibrary = listById as SPPictureLibrary;
								bool flag2 = SPSolutionExporter.IsSearchConfigurationList(listById);
								if (flag2)
								{
									this.ExportListItems(listById, scopedXmlWriter.Value, value, true, true);
								}
								else if ((this.includeWebContent && !listById.ExcludeFromTemplate) || SPSolutionExporter.ShouldAlwaysIncludeContentForList(listById))
								{
									if (spdocumentLibrary == null && sppictureLibrary == null)
									{
										this.ExportListItems(listById, scopedXmlWriter.Value, value, false, true);
									}
									else
									{
										this.ExportListItems(listById, scopedXmlWriter.Value, value, true, true);
									}
								}
								else if ((!this.includeWebContent || listById.ExcludeFromTemplate) && spdocumentLibrary == null && sppictureLibrary == null)
								{
									this.ExportListItems(listById, scopedXmlWriter.Value, value, false, false);
								}
							}
						}
					}
					if (this.isExportingWorkflowServiceFolder && this.workflowServiceFolderConfiguration.ContainsKey("WorkflowServiceStoreFeature") && this.workflowServiceFolderConfiguration.ContainsKey("WorkflowStoreListTemplate") && this.workflowServiceFolderConfiguration.ContainsKey("WorkflowStoreListTitle"))
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ListInstance", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "FeatureId", null, this.workflowServiceFolderConfiguration["WorkflowServiceStoreFeature"]);
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "TemplateType", null, this.workflowServiceFolderConfiguration["WorkflowStoreListTemplate"]);
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Title", null, this.workflowServiceFolderConfiguration["WorkflowStoreListTitle"]);
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Description", null, string.Empty);
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Url", null, this.workflowServiceFolderConfiguration["WorkflowStoreListTitle"]);
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "RootWebOnly", null, "FALSE");
						}
					}
					if (flag)
					{
						this.WriteEventReceivers(exportSummary.ListExportSummaryInfoEntries, scopedXmlWriter.Value);
					}
					if (this.WorkflowExportModeIsEnabled)
					{
						this.WriteModuleInnerElementsOfElements(moduleExportSummary, scopedXmlWriter);
					}
					if (this.WorkflowExportModeIsEnabled && !this.isExportingWorkflowServiceFolder)
					{
						this.WritePropertyElementBag(scopedXmlWriter.Value);
					}
				}
			}
			if (!this.WorkflowExportModeIsEnabled)
			{
				this.ExportFields(this.web.AvailableFields, this.ListInstancesPartitionName);
				this.ExportContentTypes(this.web.AvailableContentTypes, this.ListInstancesPartitionName);
			}
			string text2 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", this.ListInstancesPartitionName);
			exportSummary.FeatureFileRelativePath = text2;
			ULS.SendTraceTag(893906U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating list instances feature file '{0}'", new object[] { text2 });
			using (ScopedXmlWriter scopedFeatureWriter = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text2), text2))
			{
				using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
				{
					SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Id", null, exportSummary.FeatureId);
					if (!this.WorkflowExportModeIsEnabled)
					{
						string text3 = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ListInstanceFeatureTitle", new object[0]), new object[] { this.web.Title });
						SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Title", null, text3);
						SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Hidden", null, true);
					}
					else
					{
						string text4 = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_WorkflowTemplateFeatureTitle", new object[0]), new object[]
						{
							this.originalSolutionName,
							this.web.Title
						});
						SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Title", null, text4);
						SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Hidden", null, false);
					}
					SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Version", null, "1.0.0.0");
					SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Scope", null, "Web");
					if (!this.isExportingWorkflowServiceFolder)
					{
						SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "RequireResources", null, true);
					}
					if (this.addWorkflowReceivers)
					{
						SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "ReceiverAssembly", null, typeof(SPDeclarativeWorkflowProvisioningFeatureReceiver).Assembly.FullName);
						SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "ReceiverClass", null, typeof(SPDeclarativeWorkflowProvisioningFeatureReceiver).FullName);
					}
					else if (this.isExportingWorkflowServiceFolder && this.workflowServiceFolderConfiguration != null && this.workflowServiceFolderConfiguration.ContainsKey("ReceiverAssembly") && this.workflowServiceFolderConfiguration.ContainsKey("ReceiverClass"))
					{
						SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "ReceiverAssembly", null, this.workflowServiceFolderConfiguration["ReceiverAssembly"]);
						SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "ReceiverClass", null, this.workflowServiceFolderConfiguration["ReceiverClass"]);
					}
					using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementManifests", null))
					{
						using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementManifest", null))
						{
							try
							{
								SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, Path.GetFileName(CS$<>8__locals1.featureManifestFileRelativePath));
							}
							catch (UnauthorizedAccessException)
							{
								SecurityContext.RunAsProcess(delegate
								{
									SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, Path.GetFileName(CS$<>8__locals1.featureManifestFileRelativePath));
								});
							}
						}
						if (!this.WorkflowExportModeIsEnabled)
						{
							using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementManifest", null))
							{
								try
								{
									SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, Path.GetFileName(SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("ElementsFields.xml", this.ListInstancesPartitionName)));
								}
								catch (UnauthorizedAccessException)
								{
									SecurityContext.RunAsProcess(delegate
									{
										SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, Path.GetFileName(SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("ElementsFields.xml", CS$<>8__locals1.<>4__this.ListInstancesPartitionName)));
									});
								}
							}
							using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementManifest", null))
							{
								try
								{
									SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, Path.GetFileName(SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("ElementsContentType.xml", this.ListInstancesPartitionName)));
								}
								catch (UnauthorizedAccessException)
								{
									SecurityContext.RunAsProcess(delegate
									{
										SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, Path.GetFileName(SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("ElementsContentType.xml", CS$<>8__locals1.<>4__this.ListInstancesPartitionName)));
									});
								}
							}
						}
						if (!this.isExportingWorkflowServiceFolder)
						{
							using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementFile", null))
							{
								SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, string.Format(CultureInfo.InvariantCulture, "resources\\resources.{0}.resx", new object[] { this.web.UICulture.Name }));
							}
						}
						foreach (KeyValuePair<string, SPSolutionExporter.ListExportSummaryInfo> keyValuePair3 in exportSummary.ListExportSummaryInfoEntries)
						{
							SPSolutionExporter.ListExportSummaryInfo value2 = keyValuePair3.Value;
							using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementFile", null))
							{
								SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, value2.SchemaFilePath);
							}
							foreach (KeyValuePair<string, SPSolutionExporter.ListFormOrViewFileExportSummaryInfo> keyValuePair4 in value2.FormPartitionRelativeFilePaths)
							{
								SPSolutionExporter.ListFormOrViewFileExportSummaryInfo value3 = keyValuePair4.Value;
								if (value3.WasExported)
								{
									using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementFile", null))
									{
										SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, value3.PartitionRelativeFilePath);
										this.CopyFileIntoStagingArea(value3.formUrl, value3.PartitionedRelativeFilePath, null, SPSolutionExporter.ExportFileFlags.SuppressIfExists | SPSolutionExporter.ExportFileFlags.KeepInNotExportedCollectionIfContainsNonViewWebParts, null);
									}
								}
							}
							foreach (KeyValuePair<Guid, SPSolutionExporter.ListFormOrViewFileExportSummaryInfo> keyValuePair5 in value2.ViewPartitionRelativeFilePaths)
							{
								SPSolutionExporter.ListFormOrViewFileExportSummaryInfo value4 = keyValuePair5.Value;
								if (value4.WasExported)
								{
									using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementFile", null))
									{
										SPSolutionExporter.WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, value4.PartitionRelativeFilePath);
										this.CopyFileIntoStagingArea(value4.viewUrl, value4.PartitionedRelativeFilePath, null, SPSolutionExporter.ExportFileFlags.SuppressIfExists | SPSolutionExporter.ExportFileFlags.KeepInNotExportedCollectionIfContainsNonViewWebParts, null);
									}
								}
							}
						}
						if (this.WorkflowExportModeIsEnabled)
						{
							this.WriteModuleInnerElementsOfElementManifests(moduleExportSummary, scopedFeatureWriter);
						}
					}
				}
			}
		}

		// Token: 0x0600B78E RID: 46990 RVA: 0x0049F330 File Offset: 0x0049D530
		private SPSolutionExporter.ListInstancesExportSummaryInfo ExportListsSingle()
		{
			SPSolutionExporter.ListInstancesExportSummaryInfo listInstancesExportSummaryInfo = new SPSolutionExporter.ListInstancesExportSummaryInfo();
			string text = null;
			SPSolutionExporter.ModuleExportSummaryInfo moduleExportSummaryInfo = new SPSolutionExporter.ModuleExportSummaryInfo();
			this.ExportModuleFiles(moduleExportSummaryInfo, true, out text);
			this.ExportListsManifest(listInstancesExportSummaryInfo, moduleExportSummaryInfo, null, null, null);
			ULS.SendTraceTag(1401672U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} lists.", new object[] { listInstancesExportSummaryInfo.ListExportSummaryInfoEntries.Count });
			return listInstancesExportSummaryInfo;
		}

		// Token: 0x0600B78F RID: 46991 RVA: 0x0049F394 File Offset: 0x0049D594
		private void WriteWFDocuments(XmlWriter wfDoc, string workflowForm)
		{
			using (new ScopedXmlWriterElement(wfDoc, string.Empty, "XmlDocuments", null))
			{
				using (new ScopedXmlWriterElement(wfDoc, string.Empty, "XmlDocument", null))
				{
					SPSolutionExporter.WriteXmlAttribute(wfDoc, string.Empty, "NamespaceURI", null, "http://schemas.microsoft.com/sharepoint/v4/workflow/forms");
					using (new ScopedXmlWriterElement(wfDoc, string.Empty, "WorkflowForm", null))
					{
						SPSolutionExporter.WriteXmlAttribute(wfDoc, string.Empty, "NamespaceURI", null, "http://schemas.microsoft.com/sharepoint/v4/workflow/forms");
						SPSolutionExporter.WriteXmlValue(wfDoc, workflowForm);
					}
				}
			}
		}

		// Token: 0x0600B790 RID: 46992 RVA: 0x0049F458 File Offset: 0x0049D658
		private void WriteEventReceivers(SortedList<string, SPSolutionExporter.ListExportSummaryInfo> ListExportSummaryInfoEntries, XmlWriter eventElementWriter)
		{
			foreach (KeyValuePair<string, SPSolutionExporter.ListExportSummaryInfo> keyValuePair in ListExportSummaryInfoEntries)
			{
				SPSolutionExporter.ListExportSummaryInfo value = keyValuePair.Value;
				if (value.eventReceivers != null && value.eventReceivers.Count > 0)
				{
					using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Receivers", null))
					{
						if (value.IsRootWebOnly)
						{
							SPSolutionExporter.WriteXmlAttribute(eventElementWriter, null, "RootWebOnly", null, value.IsRootWebOnly);
						}
						SPSolutionExporter.WriteXmlAttributeIfNotDefault(eventElementWriter, null, "ListUrl", null, value.RootFolderUrl, string.Empty);
						SPSolutionExporter.WriteXmlAttribute(eventElementWriter, string.Empty, "Scope", null, "Web");
						this.WriteEventReceiver(value.eventReceivers, eventElementWriter);
					}
				}
			}
		}

		// Token: 0x0600B791 RID: 46993 RVA: 0x0049F548 File Offset: 0x0049D748
		private void WriteEventReceiver(List<SPSolutionExporter.EventReceiver> recDefColl, XmlWriter eventElementWriter)
		{
			foreach (SPSolutionExporter.EventReceiver eventReceiver in recDefColl)
			{
				using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Receiver", null))
				{
					using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Name", null))
					{
						SPSolutionExporter.WriteXmlValue(eventElementWriter, eventReceiver.Name);
					}
					using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Synchronization", null))
					{
						SPSolutionExporter.WriteXmlValue(eventElementWriter, eventReceiver.EventReceiverSynchronization.ToString());
					}
					using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Type", null))
					{
						SPSolutionExporter.WriteXmlValue(eventElementWriter, eventReceiver.Type.ToString());
					}
					using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "SequenceNumber", null))
					{
						SPSolutionExporter.WriteXmlValue(eventElementWriter, eventReceiver.SequenceNumber.ToString(CultureInfo.InvariantCulture));
					}
					using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Url", null))
					{
						SPSolutionExporter.WriteXmlValue(eventElementWriter, (eventReceiver.Url == null) ? "" : eventReceiver.Url);
					}
					using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Assembly", null))
					{
						SPSolutionExporter.WriteXmlValue(eventElementWriter, (eventReceiver.Assembly == null) ? "" : eventReceiver.Assembly);
					}
					using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Class", null))
					{
						SPSolutionExporter.WriteXmlValue(eventElementWriter, (eventReceiver.Class == null) ? "" : eventReceiver.Class);
					}
					using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Data", null))
					{
						SPSolutionExporter.WriteXmlValue(eventElementWriter, eventReceiver.Data);
					}
					using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Filter", null))
					{
						SPSolutionExporter.WriteXmlValue(eventElementWriter, eventReceiver.Filter);
					}
					if (eventReceiver.SolutionId != Guid.Empty)
					{
						Guid solutionId = eventReceiver.SolutionId;
						using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "SolutionId", null))
						{
							SPSolutionExporter.WriteXmlValue(eventElementWriter, SPSolutionExporter.FormatValueAsString(eventReceiver.SolutionId));
						}
					}
					if (eventReceiver.SourceId != null)
					{
						using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "SourceId", null))
						{
							string text = SPUtility.HexStringFromBytes(eventReceiver.SourceId);
							SPSolutionExporter.WriteXmlValue(eventElementWriter, text);
						}
						using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "SourceType", null))
						{
							SPSolutionExporter.WriteXmlValue(eventElementWriter, SPSolutionExporter.FormatValueAsString(eventReceiver.SourceType));
						}
					}
				}
			}
		}

		// Token: 0x0600B792 RID: 46994 RVA: 0x0049F998 File Offset: 0x0049DB98
		private SPSolutionExporter.ListExportSummaryInfo ExportList(SPList list)
		{
			Verify.ArgumentNotNullTag(893908U, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
			ULS.SendTraceTag(893909U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting list '{0}' with root folder '{1}'.", new object[]
			{
				list.Title,
				list.RootFolder.Url
			});
			SPSolutionExporter.ListExportSummaryInfo listExportSummaryInfo = new SPSolutionExporter.ListExportSummaryInfo();
			listExportSummaryInfo.Title = list.Title;
			listExportSummaryInfo.Description = list.Description;
			listExportSummaryInfo.TemplateFeatureId = list.TemplateFeatureId;
			listExportSummaryInfo.BaseTemplate = list.BaseTemplate;
			listExportSummaryInfo.RootFolderUrl = list.RootFolder.Url;
			listExportSummaryInfo.ID = list.ID;
			if (0UL != (list.Flags & 16384UL))
			{
				listExportSummaryInfo.IsRootWebOnly = true;
			}
			else
			{
				listExportSummaryInfo.IsRootWebOnly = false;
			}
			if (!this.propertiesOfFolders.ContainsKey(list.RootFolder.Url))
			{
				this.propertiesOfFolders.Add(list.RootFolder.Url, new SPSolutionExporter.ExportPropertyBag(list.RootFolder.Properties, "Folder", false, listExportSummaryInfo.IsRootWebOnly));
			}
			listExportSummaryInfo.eventReceivers = new List<SPSolutionExporter.EventReceiver>();
			if (list.DataSource != null)
			{
				listExportSummaryInfo.DataSourceXml = list.DataSource.ToXml();
			}
			this.ExportWorkflowAssociations(list.WorkflowAssociations, listExportSummaryInfo.WorkflowAssociationSummaryInfoEntries, null);
			this.ExportEventReceivers(list.EventReceivers, listExportSummaryInfo.eventReceivers);
			SPDocumentLibrary spdocumentLibrary = list as SPDocumentLibrary;
			if (spdocumentLibrary != null && !string.IsNullOrEmpty(spdocumentLibrary.DocumentTemplateUrl))
			{
				string webRelativeUrl = SPSolutionExporter.GetWebRelativeUrl(list.ParentWeb.Url, spdocumentLibrary.DocumentTemplateUrl);
				if (webRelativeUrl != null)
				{
					SPSolutionExporter.SPFileInfo spfileInfo = this.filesNotExportedYet[webRelativeUrl];
					spfileInfo.IsDocumentTemplate = true;
					Verify.NotNullTag(893910U, ULSCat.msoulscat_WSS_SolutionExporter, spfileInfo, "Unable to find template file in collection: {0}", new object[] { webRelativeUrl });
					ULS.SendTraceTag(893911U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Marked file as template file for list: {0}", new object[] { spfileInfo.Url });
				}
			}
			string text = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath(listExportSummaryInfo.RootFolderUrl, "Files");
			string text2 = SPSolutionExporter.PathCombine(text, "Schema.xml");
			text2 = this.CleanPathName(text2, '\\');
			listExportSummaryInfo.SchemaFilePath = text2;
			ULS.SendTraceTag(893912U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating schema file for list '{0}' from '{1}' at staging area path '{2}'", new object[]
			{
				list.Title,
				listExportSummaryInfo.RootFolderUrl,
				Path.Combine(this.ListInstancesPartitionName, text2)
			});
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(Path.Combine(this.ListInstancesPartitionName, text2)), Path.Combine(this.ListInstancesPartitionName, text2)))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, null, "List", "http://schemas.microsoft.com/sharepoint/"))
				{
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "Title", null, list.Title);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "Direction", null, list.Direction);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "Url", null, listExportSummaryInfo.RootFolderUrl);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "BaseType", null, (int)list.BaseType);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "Type", null, (int)list.BaseTemplate);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "AllowDeletion", null, list.AllowDeletion, true);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "MultipleDataList", null, list.MultipleDataList, true);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EmailAssignTo", null, list.EnableAssignToEmail, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "SuppressNameDisplay", null, !list.ShowUser, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "DontSaveInTemplate", null, list.ExcludeFromTemplate, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "AllowEveryoneViewItems", null, list.AllowEveryoneViewItems, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "DisableGridEditing", null, list.DisableGridEditing, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "RestrictedTemplate", null, list.RestrictedTemplateList, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "CacheSchema", null, list.EnableSchemaCaching, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "NoCrawl", null, list.NoCrawl, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ParserDisabled", null, list.ParserDisabled, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "CrawlNonDefaultViews", null, list.CrawlNonDefaultViews, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "Followable", null, list.Followable, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "DisallowContentTypes", null, !list.AllowContentTypes, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ExcludeFromOfflineClient", null, list.ExcludeFromOfflineClient, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ReadOnlyUI", null, list.ReadOnlyUI, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "RestrictUserUpdates", null, list.RestrictUserUpdates, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "FileSavePostProcessingEnabled", null, list.FileSavePostProcessingEnabled, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ExemptFromBlockDownloadOfNonViewableFiles", null, list.ExemptFromBlockDownloadOfNonViewableFiles, false);
					if (list.ListExperienceOptions == SPListExperience.NewExperience)
					{
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "Experience", null, "New");
					}
					else if (list.ListExperienceOptions == SPListExperience.ClassicExperience)
					{
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "Experience", null, "Classic");
					}
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "BrowserFileHandling", null, list.BrowserFileHandling.ToString().ToLowerInvariant());
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "NavigateForFormsPages", null, list.NavigateForFormsPages, true);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "NeedUpdateSiteClientTag", null, list.NeedUpdateSiteClientTag, false);
					if ((list.Flags & 2UL) != 0UL)
					{
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "PublicList", null, true);
					}
					if ((list.Flags & 2048UL) != 0UL)
					{
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "AllowMultiVote", null, true);
					}
					if ((list.Flags & 32768UL) != 0UL)
					{
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "MustSaveRootFiles", null, true);
					}
					if ((list.Flags & 134217728UL) != 0UL)
					{
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "DisableDeployWithDependentList", null, true);
					}
					if ((list.Flags & 2305843009213693952UL) != 0UL)
					{
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "IncludedInMyFilesScope", null, true);
					}
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "IsApplicationList", null, list.IsApplicationList, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "HiddenList", null, list.Hidden, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnableContentTypes", null, list.ContentTypesEnabled, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnableMinorVersions", null, list.EnableMinorVersions, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "FolderCreation", null, list.EnableFolderCreation, true);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "DisableAttachments", null, !list.EnableAttachments, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ForceDefaultContentType", null, list.ForceDefaultContentType, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "FetchPropertyBagForListView", null, list.FetchPropertyBagForListView, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ModeratedList", null, list.EnableModeration, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EventSinkClass", null, list.EventSinkClass, string.Empty);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EventSinkData", null, list.EventSinkData, string.Empty);
					if (0UL != (list.Flags & 16UL))
					{
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "Catalog", null, true);
					}
					else
					{
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "Catalog", null, false);
					}
					if (spdocumentLibrary != null)
					{
						SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnableThumbnails", null, spdocumentLibrary.ThumbnailsEnabled, false);
						SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ThumbnailSize", null, spdocumentLibrary.ThumbnailSize, 0);
						SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "WebImageHeight", null, spdocumentLibrary.WebImageHeight, 0);
						SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "WebImageWidth", null, spdocumentLibrary.WebImageWidth, 0);
					}
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnableResourceSelector", null, list.EnableResourceSelector, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnablePeopleSelector", null, list.EnablePeopleSelector, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "OrderedList", null, list.Ordered, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "DraftVersionVisibility", null, (int)list.DraftVersionVisibility, 0);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "VersioningEnabled", null, list.EnableVersioning, false);
					if (list.DefaultItemOpenUseListSetting)
					{
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "DefaultItemOpen", null, (int)list.DefaultItemOpen);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, null, "DefaultItemOpenUseListSetting", null, list.DefaultItemOpenUseListSetting);
					}
					if ((list.Flags & 68719476736UL) != 0UL)
					{
						SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "AlwaysIncludeContent", null, true, false);
					}
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "DisableAutoIndex", null, !list.EnableManagedIndexes, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "SendToLocation", null, list.CalculateCompositeSendToLocation(), string.Empty);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "PrivateList", null, (list.Flags & 131072UL) != 0UL, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "Default", null, list.HasUniqueScopes ? "UNIQUE" : null, null);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnforceDataValidation", null, list.EnforceDataValidation, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "PreserveEmptyValues", null, (list.Flags & 140737488355328UL) != 0UL, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "StrictTypeCoercion", null, (list.Flags & 72057594037927936UL) != 0UL, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, string.Empty, "ImageUrl", null, list.ImageUrl, null);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnableModeration", null, list.EnableModeration, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "MajorVersionLimit", null, list.MajorVersionLimit, 0);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "MajorWithMinorVersionsLimit", null, list.MajorWithMinorVersionsLimit, 0);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ForceCheckout", null, list.ForceCheckout, false);
					SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "SecurityBits", null, list.ReadSecurity.ToString(CultureInfo.InvariantCulture) + list.WriteSecurity.ToString(CultureInfo.InvariantCulture), "11");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, "xmlns", "ows", null, "Microsoft SharePoint");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, "xmlns", "spctf", null, "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms");
					using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "MetaData", null))
					{
						this.ExportListContentTypes(list, scopedXmlWriter.Value, listExportSummaryInfo);
						SPSolutionExporter.ExportListFields(list, this.web, scopedXmlWriter.Value, listExportSummaryInfo);
						this.ExportListForms(list, scopedXmlWriter.Value, listExportSummaryInfo);
						this.ExportListViews(list, scopedXmlWriter.Value, listExportSummaryInfo);
						this.ExportListDataValidationInfo(list, scopedXmlWriter.Value);
						SPUserCustomActionCollection userCustomActions = list.UserCustomActions;
						this.ExportCustomActionCollection(userCustomActions, listExportSummaryInfo, list.Lists.Web.UICulture);
					}
				}
			}
			return listExportSummaryInfo;
		}

		// Token: 0x0600B793 RID: 46995 RVA: 0x004A07E4 File Offset: 0x0049E9E4
		private void ExportListContentTypes(SPList list, XmlWriter schemaWriter, SPSolutionExporter.ListExportSummaryInfo summaryInfo)
		{
			Verify.ArgumentNotNullTag(893913U, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
			Verify.ArgumentNotNullTag(893914U, ULSCat.msoulscat_WSS_SolutionExporter, schemaWriter, "schemaWriter");
			Verify.ArgumentNotNullTag(893915U, ULSCat.msoulscat_WSS_SolutionExporter, summaryInfo, "summaryInfo");
			if (!list.AllowContentTypes)
			{
				return;
			}
			using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "ContentTypes", null))
			{
				foreach (object obj in list.ContentTypes)
				{
					SPContentType spcontentType = (SPContentType)obj;
					ULS.SendTraceTag(893916U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting content type '{0}' from list '{1}'", new object[] { spcontentType.Name, list.Title });
					StringWriter stringWriter = new StringWriter();
					XmlTextWriter xmlTextWriter2;
					XmlTextWriter xmlTextWriter = (xmlTextWriter2 = new XmlTextWriter(stringWriter));
					try
					{
						spcontentType.Serialize(xmlTextWriter, false, false, true, false, false, false);
					}
					finally
					{
						if (xmlTextWriter2 != null)
						{
							((IDisposable)xmlTextWriter2).Dispose();
						}
					}
					SPSolutionExporter.WriteXmlToWriter(schemaWriter, stringWriter.ToString());
					if (spcontentType.WorkflowAssociations != null && spcontentType.WorkflowAssociations.Count > 0)
					{
						this.ExportWorkflowAssociations(spcontentType.WorkflowAssociations, summaryInfo.WorkflowAssociationSummaryInfoEntries, spcontentType.Name);
					}
				}
			}
		}

		// Token: 0x0600B794 RID: 46996 RVA: 0x004A095C File Offset: 0x0049EB5C
		private static void ExportListFields(SPList list, SPWeb web, XmlWriter schemaWriter, SPSolutionExporter.ListExportSummaryInfo summaryInfo)
		{
			Verify.ArgumentNotNullTag(893917U, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
			Verify.ArgumentNotNullTag(893918U, ULSCat.msoulscat_WSS_SolutionExporter, schemaWriter, "schemaWriter");
			Verify.ArgumentNotNullTag(893919U, ULSCat.msoulscat_WSS_SolutionExporter, summaryInfo, "summaryInfo");
			using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Fields", null))
			{
				foreach (object obj in list.Fields)
				{
					SPField spfield = (SPField)obj;
					bool flag = false;
					ULS.SendTraceTag(893920U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting field '{0}' from list '{1}'", new object[] { spfield.Title, list.Title });
					if (spfield.Sealed && spfield is SPFieldLookup)
					{
						SPField fieldById = web.AvailableFields.GetFieldById(spfield.Id, false);
						if (fieldById != null && fieldById is SPFieldLookup && fieldById.Sealed)
						{
							flag = true;
						}
					}
					SPSolutionExporter.WriteXmlToWriter(schemaWriter, SPSolutionExporter.GetFieldSchemaXml(spfield, web, false, flag));
				}
			}
		}

		// Token: 0x0600B795 RID: 46997 RVA: 0x004A0AA4 File Offset: 0x0049ECA4
		private void ExportListForms(SPList list, XmlWriter schemaWriter, SPSolutionExporter.ListExportSummaryInfo summaryInfo)
		{
			Verify.ArgumentNotNullTag(893921U, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
			Verify.ArgumentNotNullTag(893922U, ULSCat.msoulscat_WSS_SolutionExporter, schemaWriter, "schemaWriter");
			Verify.ArgumentNotNullTag(893923U, ULSCat.msoulscat_WSS_SolutionExporter, summaryInfo, "summaryInfo");
			using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Forms", null))
			{
				string empty = string.Empty;
				foreach (object obj in list.Forms)
				{
					SPForm spform = (SPForm)obj;
					ULS.SendTraceTag(893952U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting form with server-relative URL '{0}' from list '{1}'", new object[] { spform.ServerRelativeUrl, list.Title });
					if (spform.Url.StartsWith("_layouts/", StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(893953U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Unable to export form with server-relative URL '{0}' from list '{1}' because it exists in '_layouts' and not in Web.", new object[] { spform.ServerRelativeUrl, list.Title });
					}
					else
					{
						string webRelativeUrl = SPSolutionExporter.GetWebRelativeUrl(list.ParentWeb.Url, spform.Url);
						if (webRelativeUrl == null)
						{
							ULS.SendTraceTag(893954U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Unable to export form with server-relative URL '{0}' from list '{1}' because it exists outside of the web of the list '{2}'.", new object[] { spform.ServerRelativeUrl, list.Title, list.ParentWebUrl });
						}
						else
						{
							string text = SPSolutionExporter.ConvertWebRelativeUrlToRelativePath(webRelativeUrl);
							SPSolutionExporter.ListFormOrViewFileExportSummaryInfo listFormOrViewFileExportSummaryInfo = new SPSolutionExporter.ListFormOrViewFileExportSummaryInfo();
							listFormOrViewFileExportSummaryInfo.PartitionRelativeFilePath = SPSolutionExporter.PathCombine("Files", text);
							listFormOrViewFileExportSummaryInfo.PartitionedRelativeFilePath = SPSolutionExporter.PathCombine(this.ListInstancesPartitionName, listFormOrViewFileExportSummaryInfo.PartitionRelativeFilePath);
							listFormOrViewFileExportSummaryInfo.formUrl = spform.Url;
							SPSolutionExporter.SPFileInfo spfileInfo;
							if (this.filesNotExportedYet.TryGetValue(spform.Url, out spfileInfo))
							{
								spfileInfo.IsFormOrViewForList = true;
								ULS.SendTraceTag(893955U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Marked file as form or view for list: {0}", new object[] { spfileInfo.Url });
							}
							bool flag = true;
							bool flag2 = false;
							string text2;
							int num;
							this.GetWebPartZoneIdAndOrderOfViewWebPart(spform, out text2, out num, out flag, out flag2);
							if (!flag2)
							{
								listFormOrViewFileExportSummaryInfo.WasExported = this.CopyFileIntoStagingArea(webRelativeUrl, null, this.ListInstancesFilesPartitionName, SPSolutionExporter.ExportFileFlags.Max, null);
								summaryInfo.FormPartitionRelativeFilePaths.Add(listFormOrViewFileExportSummaryInfo.PartitionedRelativeFilePath, listFormOrViewFileExportSummaryInfo);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600B796 RID: 46998 RVA: 0x004A0D3C File Offset: 0x0049EF3C
		private void ExportListViews(SPList list, XmlWriter schemaWriter, SPSolutionExporter.ListExportSummaryInfo summaryInfo)
		{
			Verify.ArgumentNotNullTag(893956U, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
			Verify.ArgumentNotNullTag(893957U, ULSCat.msoulscat_WSS_SolutionExporter, schemaWriter, "schemaWriter");
			Verify.ArgumentNotNullTag(893958U, ULSCat.msoulscat_WSS_SolutionExporter, summaryInfo, "summaryInfo");
			using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Views", null))
			{
				foreach (object obj in list.Views)
				{
					SPView spview = (SPView)obj;
					ULS.SendTraceTag(893959U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting view '{0}' with server-relative URL '{1}' from list '{2}'", new object[] { spview.Title, spview.ServerRelativeUrl, list.Title });
					string webRelativeUrl = SPSolutionExporter.GetWebRelativeUrl(list.ParentWeb.Url, spview.Url);
					if (webRelativeUrl == null || spview.PersonalView)
					{
						ULS.SendTraceTag(893960U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Unable to export view '{0}' with server-relative URL '{1}' from list '{2}' because it exists outside of the web of the list '{3}'.", new object[] { spview.Title, spview.ServerRelativeUrl, list.Title, list.ParentWebUrl });
					}
					else
					{
						bool flag = true;
						bool flag2 = false;
						string text;
						int num;
						this.GetWebPartZoneIdAndOrderOfViewWebPart(spview, out text, out num, out flag, out flag2);
						if (!flag2)
						{
							string text2 = SPSolutionExporter.ConvertWebRelativeUrlToRelativePath(webRelativeUrl);
							SPSolutionExporter.ListFormOrViewFileExportSummaryInfo listFormOrViewFileExportSummaryInfo = new SPSolutionExporter.ListFormOrViewFileExportSummaryInfo();
							listFormOrViewFileExportSummaryInfo.PartitionRelativeFilePath = SPSolutionExporter.PathCombine("Files", text2);
							listFormOrViewFileExportSummaryInfo.PartitionedRelativeFilePath = SPSolutionExporter.PathCombine(this.ListInstancesPartitionName, listFormOrViewFileExportSummaryInfo.PartitionRelativeFilePath);
							listFormOrViewFileExportSummaryInfo.viewUrl = spview.Url;
							listFormOrViewFileExportSummaryInfo.Id = spview.ID;
							SPSolutionExporter.SPFileInfo spfileInfo;
							if (this.filesNotExportedYet.TryGetValue(spview.Url, out spfileInfo))
							{
								spfileInfo.IsFormOrViewForList = true;
								ULS.SendTraceTag(893961U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Marked file as form or view for list: {0}", new object[] { spfileInfo.Url });
							}
							SPSolutionExporter.WebPartSummaryInfo webPartSummaryInfo = null;
							if (spfileInfo != null && spfileInfo.WebParts != null)
							{
								foreach (SPSolutionExporter.WebPartSummaryInfo webPartSummaryInfo2 in spfileInfo.WebParts.Values)
								{
									if (webPartSummaryInfo2.ViewID == spview.ID)
									{
										webPartSummaryInfo = webPartSummaryInfo2;
										break;
									}
								}
							}
							string text3 = "0x";
							if (spview.ContentTypeId == SPBuiltInContentTypeId.RootOfList)
							{
								text3 = spview.ContentTypeId.ToString();
							}
							else
							{
								text3 = spview.ContentTypeId.Parent.ToString();
							}
							string text4 = null;
							if (flag)
							{
								using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "View", null))
								{
									SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "DisplayName", null, spview.Title);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "DefaultView", null, spview.DefaultView, false);
									SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "BaseViewID", null, string.IsNullOrEmpty(spview.BaseViewID) ? "0" : spview.BaseViewID);
									SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "Type", null, spview.Type);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "MobileView", null, spview.MobileView, false);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "RecurrenceRowset", null, spview.RecurrenceRowset, false);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "OrderedView", null, spview.OrderedView, false);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "MobileDefaultView", null, spview.MobileDefaultView, false);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "ImageUrl", null, spview.ImageUrl, null);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "Hidden", null, spview.Hidden, false);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "ModerationType", null, spview.ModerationType, null);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "ContentTypeID", null, text3, "0x");
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "IncludeRootFolder", null, spview.IncludeRootFolder, false);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "CssStyleSheet", null, spview.CssStyleSheet, null);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "DefaultViewForContentType", null, spview.DefaultViewForContentType, false);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "ToolbarTemplate", null, spview.ToolbarTemplateName, null);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "RequiresClientIntegration", null, spview.RequiresClientIntegration, false);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "XslLink", null, spview.XslLink, null);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "Xsl", null, spview.Xsl, null);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "TabularView", null, spview.TabularView, true);
									SPSolutionExporter.WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "Scope", null, SPView.ConvertViewScopeToExportableString(spview.Scope), "");
									SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "WebPartZoneID", null, text);
									SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "WebPartOrder", null, num);
									text4 = SPSolutionExporter.GetListRelativeViewUrl(spview);
									if (!string.IsNullOrEmpty(text4))
									{
										SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "Url", null, text4);
										if (webPartSummaryInfo != null)
										{
											webPartSummaryInfo.EmitInSchema = true;
										}
										SPFile file = this.web.GetFile(spview.Url);
										if (file.CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
										{
											SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "SetupPath", null, file.SetupPath);
										}
										else
										{
											listFormOrViewFileExportSummaryInfo.WasExported = this.CopyFileIntoStagingArea(webRelativeUrl, null, this.ListInstancesFilesPartitionName, SPSolutionExporter.ExportFileFlags.SuppressIfExists | SPSolutionExporter.ExportFileFlags.KeepInNotExportedCollectionIfContainsNonViewWebParts, null);
											SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "Path", null, SPSolutionExporter.PathCombine("Files", SPSolutionExporter.ConvertWebRelativeUrlToRelativePath(webRelativeUrl)));
										}
									}
									else if (!string.IsNullOrEmpty(spview.Url) && spfileInfo == null)
									{
										continue;
									}
									if (!string.IsNullOrEmpty(spview.XslLink))
									{
										schemaWriter.WriteStartElement("XslLink");
										schemaWriter.WriteString(spview.XslLink);
										schemaWriter.WriteEndElement();
									}
									if (!string.IsNullOrEmpty(spview.JSLink))
									{
										schemaWriter.WriteStartElement("JSLink");
										schemaWriter.WriteString(spview.JSLink);
										schemaWriter.WriteEndElement();
									}
									if (!string.IsNullOrEmpty(spview.JS))
									{
										schemaWriter.WriteStartElement("JS");
										schemaWriter.WriteString(spview.JS);
										schemaWriter.WriteEndElement();
									}
									SPSolutionExporter.WriteXmlToWriter(schemaWriter, spview.SchemaXml, true, false);
								}
							}
							if (webPartSummaryInfo != null)
							{
								webPartSummaryInfo.ViewWebPart = new SPSolutionExporter.ListViewWebpartSummaryInfo
								{
									DisplayName = spview.Title,
									DefaultView = spview.DefaultView,
									BaseViewID = spview.BaseViewID,
									viewType = spview.Type,
									viewContentType = text3,
									WebPartOrder = num,
									WebPartZoneID = text,
									Hidden = spview.Hidden,
									List = spview.ParentList.RootFolder.Url,
									viewUrl = text4,
									View = spview
								};
								summaryInfo.ViewPartitionRelativeFilePaths.Add(listFormOrViewFileExportSummaryInfo.Id, listFormOrViewFileExportSummaryInfo);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600B797 RID: 46999 RVA: 0x004A1528 File Offset: 0x0049F728
		private void ExportListDataValidationInfo(SPList list, XmlWriter schemaWriter)
		{
			Verify.ArgumentNotNullTag(893962U, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
			Verify.ArgumentNotNullTag(893963U, ULSCat.msoulscat_WSS_SolutionExporter, schemaWriter, "schemaWriter");
			string validationFormulaWithFieldInternalNames = list.ValidationFormulaWithFieldInternalNames;
			string validationMessage = list.ValidationMessage;
			if (string.IsNullOrEmpty(validationFormulaWithFieldInternalNames) && string.IsNullOrEmpty(validationMessage))
			{
				return;
			}
			using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Validation", null))
			{
				if (!string.IsNullOrEmpty(validationMessage))
				{
					SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "Message", null, validationMessage);
				}
				if (!string.IsNullOrEmpty(validationFormulaWithFieldInternalNames))
				{
					SPSolutionExporter.WriteXmlValue(schemaWriter, validationFormulaWithFieldInternalNames);
				}
			}
		}

		// Token: 0x0600B798 RID: 47000 RVA: 0x004A15D8 File Offset: 0x0049F7D8
		private void ExportCustomActionCollection(SPUserCustomActionCollection userCustomActionCollection, SPSolutionExporter.ListExportSummaryInfo summaryInfo, CultureInfo culture)
		{
			Verify.ArgumentNotNullTag(893964U, ULSCat.msoulscat_WSS_SolutionExporter, userCustomActionCollection, "userCustomActionCollection");
			if (userCustomActionCollection.Count <= 0)
			{
				return;
			}
			summaryInfo.SerializeXml = userCustomActionCollection.SerializeActionsToXml(culture, summaryInfo.IsRootWebOnly);
		}

		// Token: 0x0600B799 RID: 47001 RVA: 0x004A160C File Offset: 0x0049F80C
		private SPSolutionExporter.WebEventSummaryInfo ExportWebEvents()
		{
			List<SPSolutionExporter.EventReceiver> list = new List<SPSolutionExporter.EventReceiver>();
			this.ExportEventReceivers(this.web.EventReceivers, list);
			if (list.Count > 0)
			{
				SPSolutionExporter.WebEventSummaryInfo webEventSummaryInfo = new SPSolutionExporter.WebEventSummaryInfo();
				string text = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", this.WebEventsPartitionName);
				ULS.SendTraceTag(893965U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating field feature manifest file '{0}'", new object[] { text });
				using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text), text))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Receivers", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Scope", null, "Web");
							this.WriteEventReceiver(list, scopedXmlWriter.Value);
						}
					}
				}
				string text2 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", this.WebEventsPartitionName);
				webEventSummaryInfo.FeatureFileRelativePath = text2;
				ULS.SendTraceTag(893966U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating web events feature file '{0}'", new object[] { text2 });
				using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text2), text2))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
					{
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, webEventSummaryInfo.FeatureId);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "Web Events feature of exported web template \"" + this.web.Title + "\"");
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, true);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, true);
						using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
						{
							using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
							{
								SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text));
							}
						}
					}
				}
				return webEventSummaryInfo;
			}
			return null;
		}

		// Token: 0x0600B79A RID: 47002 RVA: 0x004A1974 File Offset: 0x0049FB74
		private void GetWebPartZoneIdAndOrderOfViewWebPart(object viewOrform, out string webPartZoneId, out int webPartOrder, out bool emitInViewForm, out bool isErrorThrown)
		{
			SPView spview = viewOrform as SPView;
			SPForm spform = viewOrform as SPForm;
			string text = string.Empty;
			string text2 = string.Empty;
			webPartZoneId = null;
			webPartOrder = 0;
			emitInViewForm = true;
			isErrorThrown = false;
			Guid guid;
			if (spview == null)
			{
				if (spform == null)
				{
					return;
				}
				text = spform.Url;
				text2 = spform.ServerRelativeUrl;
				guid = spform.ID;
			}
			else
			{
				text = spview.Url;
				text2 = spview.ServerRelativeUrl;
				guid = spview.ID;
			}
			if (spview != null && !spview.PersonalView)
			{
				try
				{
					SPLimitedWebPartManager limitedWebPartManager;
					SPLimitedWebPartManager splimitedWebPartManager = (limitedWebPartManager = this.web.GetLimitedWebPartManager(text, PersonalizationScope.User));
					try
					{
						SPAttachedProperties attachedProperties = splimitedWebPartManager.WebPartManager.AttachedProperties;
						foreach (object obj in splimitedWebPartManager.WebParts)
						{
							global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
							Guid storageKey = WSSProps.GetStorageKey(webPart, splimitedWebPartManager.WebPartManager.AttachedProperties);
							if (storageKey == guid)
							{
								webPartZoneId = splimitedWebPartManager.GetZoneID(webPart);
								webPartOrder = webPart.ZoneIndex;
								SPAttachedProperty spattachedProperty = attachedProperties.Get(webPart, "ExportToWspAsBlob");
								if (spattachedProperty != null)
								{
									emitInViewForm = false;
								}
								return;
							}
						}
					}
					finally
					{
						if (limitedWebPartManager != null)
						{
							((IDisposable)limitedWebPartManager).Dispose();
						}
					}
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendTraceTag(893967U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
					isErrorThrown = true;
				}
			}
			try
			{
				SPSolutionExporter.SPFileInfo spfileInfo = this.filesNotExportedYet[text];
				foreach (SPSolutionExporter.WebPartSummaryInfo webPartSummaryInfo in spfileInfo.WebParts.Values)
				{
					if (webPartSummaryInfo.WebpartStorageKey == guid)
					{
						webPartZoneId = webPartSummaryInfo.ZoneId;
						webPartOrder = webPartSummaryInfo.ZoneIndex;
						if (webPartSummaryInfo.IsView)
						{
							if (webPartSummaryInfo.HasAttachedOrNonPersonalized)
							{
								emitInViewForm = false;
							}
							break;
						}
						SPSolutionExporter.WebPartSummaryInfo webPartSummaryInfo2 = new SPSolutionExporter.WebPartSummaryInfo();
						webPartSummaryInfo2.HasAttachedOrNonPersonalized = webPartSummaryInfo.HasAttachedOrNonPersonalized;
						webPartSummaryInfo2.WebpartStorageKey = webPartSummaryInfo.WebpartStorageKey;
						webPartSummaryInfo2.BlobWebpart = webPartSummaryInfo.BlobWebpart;
						webPartSummaryInfo2.FileUrl = text2;
					}
				}
			}
			catch (KeyNotFoundException ex2)
			{
				ULS.SendTraceTag(893968U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Retreiving FileInfo is failing in GetWebpartZoneIdAndOrderOfViewWebpart error:" + ex2.ToString());
			}
		}

		// Token: 0x0600B79B RID: 47003 RVA: 0x004A1BF0 File Offset: 0x0049FDF0
		private void ExportListItems(SPList list, XmlWriter schemaWriter, SPSolutionExporter.ListExportSummaryInfo summaryInfo, bool ExportOnlyFolders, bool emitToXml)
		{
			Verify.ArgumentNotNullTag(893969U, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
			Verify.ArgumentNotNullTag(893970U, ULSCat.msoulscat_WSS_SolutionExporter, schemaWriter, "schemaWriter");
			Verify.ArgumentNotNullTag(893971U, ULSCat.msoulscat_WSS_SolutionExporter, summaryInfo, "summaryInfo");
			if (list.DataSource != null)
			{
				return;
			}
			SPQuery spquery = new SPQuery();
			spquery.Query = "<Where>";
			if (ExportOnlyFolders)
			{
				SPQuery spquery2 = spquery;
				spquery2.Query += "<Eq><FieldRef Name=\"FSObjType\" /><Value Type=\"Integer\">1</Value></Eq>";
			}
			else
			{
				SPQuery spquery3 = spquery;
				spquery3.Query += "<Or><Eq><FieldRef Name=\"FSObjType\" /><Value Type=\"Integer\">0</Value></Eq><Eq><FieldRef Name=\"FSObjType\" /><Value Type=\"Integer\">1</Value></Eq></Or>";
			}
			SPQuery spquery4 = spquery;
			spquery4.Query += "</Where><OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy>";
			spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
			spquery.RowLimit = 1000U;
			spquery.DatesInUtc = true;
			SPListItemCollection splistItemCollection = list.GetItems(spquery);
			if (splistItemCollection.Count <= 0)
			{
				return;
			}
			if (!emitToXml)
			{
				foreach (object obj in splistItemCollection)
				{
					SPListItem splistItem = (SPListItem)obj;
					this.BuildExcludeFiles(splistItem);
				}
				return;
			}
			int i = 0;
			using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Data", null))
			{
				using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Rows", null))
				{
					while (i < 10000)
					{
						if (i != 0)
						{
							splistItemCollection = list.GetItems(spquery);
						}
						ULS.SendTraceTag(893972U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting page with list items '{0}' through '{1}' from list '{1}'", new object[]
						{
							i,
							i + splistItemCollection.Count,
							list.Title
						});
						foreach (object obj2 in splistItemCollection)
						{
							SPListItem splistItem2 = (SPListItem)obj2;
							this.BuildExcludeFiles(splistItem2);
							if (SPUtility.ObjectToGuid(splistItem2.Fields.GetFieldById(SPBuiltInFieldId.WorkflowInstanceID, false)).Equals(Guid.Empty))
							{
								SPContentTypeId contentTypeId = splistItem2.ContentTypeId;
								if (!splistItem2.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask) && (splistItem2.Url == null || !this.IsUnderAnExcludeFolder(splistItem2.Url)))
								{
									ULS.SendTraceTag(893973U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting list item with URL '{0}' from list '{1}'", new object[] { splistItem2.Url, list.Title });
									if (splistItem2.Properties.Count > 0)
									{
										SPSolutionExporter.ListItemExportSummaryInfo listItemExportSummaryInfo = new SPSolutionExporter.ListItemExportSummaryInfo();
										listItemExportSummaryInfo.ItemIndex = splistItem2.ID;
										listItemExportSummaryInfo.Url = splistItem2.Url;
										listItemExportSummaryInfo.isFolder = 1 == int.Parse(splistItem2["FSObjType"].ToString(), CultureInfo.InvariantCulture);
										if (0UL != (list.Flags & 16384UL))
										{
											listItemExportSummaryInfo.IsRootWebOnly = true;
										}
										else
										{
											listItemExportSummaryInfo.IsRootWebOnly = false;
										}
										if (listItemExportSummaryInfo.isFolder && !this.propertiesOfFolders.ContainsKey(splistItem2.Url))
										{
											this.propertiesOfFolders.Add(splistItem2.Url, new SPSolutionExporter.ExportPropertyBag(splistItem2.Properties, "Folder", false, listItemExportSummaryInfo.IsRootWebOnly));
										}
										else if (!this.propertiesOfFolders.ContainsKey(splistItem2.Url))
										{
											this.propertiesOfFolders.Add(splistItem2.Url, new SPSolutionExporter.ExportPropertyBag(splistItem2.Properties, "ListItem", true, listItemExportSummaryInfo.ItemIndex, listItemExportSummaryInfo.IsRootWebOnly));
										}
										summaryInfo.ListItemSummaryInfoEntries.Add(listItemExportSummaryInfo.Url, listItemExportSummaryInfo);
									}
									using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Row", null))
									{
										Dictionary<string, string> dictionary = new Dictionary<string, string>(splistItem2.Fields.Count);
										foreach (object obj3 in splistItem2.Fields)
										{
											SPField spfield = (SPField)obj3;
											string text = null;
											Exception ex = null;
											if (!SPSolutionExporter.ShouldExportField(spfield, this.WorkflowExportModeIsEnabled) && spfield.Type != SPFieldType.ContentTypeId)
											{
												ULS.SendTraceTag(893974U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Skipping export of field '{0}' while exporting list item '{1}' because ShouldExportField() said 'no'.", new object[] { spfield.Title, splistItem2.Url });
											}
											else if (spfield is SPFieldComputed || spfield.Type == SPFieldType.Attachments)
											{
												ULS.SendTraceTag(893975U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Skipping export of field '{0}' while exporting list item '{1}' because it is a computed field or attachment field.", new object[] { spfield.Title, splistItem2.Url });
											}
											else if (dictionary.ContainsKey(spfield.InternalName))
											{
												ULS.SendTraceTag(893976U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Skipping export of field '{0}' while exporting list item '{1}' because we have already exported it once for this list item.", new object[] { spfield.Title, splistItem2.Url });
											}
											else
											{
												SPBusinessDataField spbusinessDataField = spfield as SPBusinessDataField;
												if (spbusinessDataField != null)
												{
													string relatedField = spbusinessDataField.RelatedField;
													SPField fieldByInternalName = list.Fields.GetFieldByInternalName(relatedField);
													string[] array = null;
													string property = spbusinessDataField.GetProperty("SecondaryFieldWssNames");
													if (!string.IsNullOrEmpty(property))
													{
														array = BdcClientUtil.SplitStrings(property);
													}
													if (SPSolutionExporter.TryGetListItemFieldValueAsString(spfield, list, splistItem2, out text, out ex))
													{
														using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Field", null))
														{
															SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "Name", null, spfield.InternalName);
															SPSolutionExporter.WriteXmlValue(schemaWriter, text);
														}
														dictionary.Add(spfield.InternalName, spfield.InternalName);
														if (SPSolutionExporter.TryGetListItemFieldValueAsString(fieldByInternalName, list, splistItem2, out text, out ex))
														{
															using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Field", null))
															{
																SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "Name", null, fieldByInternalName.InternalName);
																SPSolutionExporter.WriteXmlValue(schemaWriter, text);
															}
															dictionary.Add(fieldByInternalName.InternalName, fieldByInternalName.InternalName);
														}
														foreach (string text2 in array)
														{
															SPField fieldByInternalName2 = list.Fields.GetFieldByInternalName(text2);
															if (SPSolutionExporter.TryGetListItemFieldValueAsString(fieldByInternalName2, list, splistItem2, out text, out ex))
															{
																using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Field", null))
																{
																	SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "Name", null, fieldByInternalName2.InternalName);
																	SPSolutionExporter.WriteXmlValue(schemaWriter, text);
																}
																dictionary.Add(fieldByInternalName2.InternalName, fieldByInternalName2.InternalName);
															}
														}
													}
												}
												else if (SPSolutionExporter.TryGetListItemFieldValueAsString(spfield, list, splistItem2, out text, out ex))
												{
													using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Field", null))
													{
														SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "Name", null, spfield.InternalName);
														SPSolutionExporter.WriteXmlValue(schemaWriter, text);
													}
													dictionary.Add(spfield.InternalName, spfield.InternalName);
												}
											}
										}
										if (splistItem2.FileSystemObjectType == SPFileSystemObjectType.Folder && splistItem2.SortType == SPFileSystemObjectType.File)
										{
											using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Field", null))
											{
												SPSolutionExporter.WriteXmlAttribute(schemaWriter, string.Empty, "Name", null, "SortType");
												SPSolutionExporter.WriteXmlValue(schemaWriter, splistItem2.SortType.ToString("d"));
											}
										}
									}
									i++;
									if (i >= 10000)
									{
										ULS.SendTraceTag(893977U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Warning: Only the first '{0}' items of list '{1}' were exported because its the preset maximum. ", new object[] { i, list.Title });
										break;
									}
								}
							}
						}
						if (splistItemCollection.Count < 1000)
						{
							break;
						}
						spquery.ListItemCollectionPosition = splistItemCollection.ListItemCollectionPosition;
					}
				}
			}
			summaryInfo.ItemCountExported = i;
			ULS.SendTraceTag(893978U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} items for list '{1}'", new object[] { summaryInfo.ItemCountExported, list.Title });
		}

		// Token: 0x0600B79C RID: 47004 RVA: 0x004A254C File Offset: 0x004A074C
		private void BuildExcludeFiles(SPListItem listItem)
		{
			try
			{
				if (listItem.Attachments.Count > 0)
				{
					SPAttachmentCollection attachments = listItem.Attachments;
					string text = SPSolutionExporter.GetWebRelativeUrl(this.web.Url, attachments.UrlPrefix);
					text = (text.StartsWith("/", StringComparison.OrdinalIgnoreCase) ? text.Substring(1, text.Length - 1) : text);
					for (int i = 0; i < attachments.Count; i++)
					{
						if (!this.ExcludeFiles.ContainsKey(text + attachments[i]))
						{
							this.ExcludeFiles.Add(text + attachments[i], string.Empty);
							this.propertiesOfFolders.Remove(text + attachments[i]);
							string text2 = (text.EndsWith("/", StringComparison.OrdinalIgnoreCase) ? text.Substring(0, text.Length - 1) : text);
							this.propertiesOfFolders.Remove(text2);
						}
					}
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(893979U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "The attachments column does not exist for list Id {0}, list name {1}. Exception throw is: {2}", new object[]
				{
					listItem.ParentList.ID,
					listItem.ParentList.Title,
					ex.ToString()
				});
			}
		}

		// Token: 0x0600B79D RID: 47005 RVA: 0x004A26A4 File Offset: 0x004A08A4
		private SPSolutionExporter.WorkflowExportSummaryInfo ExportWebWorkflows(SPSolutionExporter.ListInstancesExportSummaryInfo listInstancesExportSummaryInfo)
		{
			return this.ExportWorkflows(this.web.WorkflowAssociations, this.WorkflowsPartitionName, listInstancesExportSummaryInfo);
		}

		// Token: 0x0600B79E RID: 47006 RVA: 0x004A26BE File Offset: 0x004A08BE
		private SPSolutionExporter.WorkflowExportSummaryInfo ExportSiteWorkflows()
		{
			return this.ExportWorkflows(this.web.Site.RootWeb.WorkflowAssociations, this.SiteWorkflowsPartitionName, null);
		}

		// Token: 0x0600B79F RID: 47007 RVA: 0x004A26E4 File Offset: 0x004A08E4
		private SPSolutionExporter.WorkflowExportSummaryInfo ExportWorkflows(SPWorkflowAssociationCollection workflowAssociations, string partitionName, SPSolutionExporter.ListInstancesExportSummaryInfo listInstancesExportSummaryInfo)
		{
			if (this.WorkflowExportModeIsEnabled || (workflowAssociations.Count <= 0 && (listInstancesExportSummaryInfo == null || (listInstancesExportSummaryInfo != null && listInstancesExportSummaryInfo.TotalWorkflowAssociations <= 0))))
			{
				ULS.SendTraceTag(893980U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "There are no content types to export for partition \"{0}\" so the feature will not be included in this solution.", new object[] { partitionName });
				return null;
			}
			SPSolutionExporter.WorkflowExportSummaryInfo workflowExportSummaryInfo = new SPSolutionExporter.WorkflowExportSummaryInfo();
			this.ExportWorkflowAssociations(workflowAssociations, workflowExportSummaryInfo.WebWorkflowAssociationSummaryInfoEntries, null);
			string text = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", partitionName);
			ULS.SendTraceTag(893981U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating workflow feature manifest file '{0}'", new object[] { text });
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text), text))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
				{
					SPSolutionExporter.WriteWorkflowAssociationsElementsIntoFeature(scopedXmlWriter.Value, workflowExportSummaryInfo.WebWorkflowAssociationSummaryInfoEntries);
					if (listInstancesExportSummaryInfo != null)
					{
						SPSolutionExporter.WriteWorkflowAssociationsElementsIntoFeature(scopedXmlWriter.Value, listInstancesExportSummaryInfo.ListExportSummaryInfoEntries);
					}
				}
			}
			string text2 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", partitionName);
			workflowExportSummaryInfo.FeatureFileRelativePath = text2;
			ULS.SendTraceTag(893982U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating workflow feature file '{0}'", new object[] { text2 });
			using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text2), text2))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
				{
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, workflowExportSummaryInfo.FeatureId);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "Workflows feature of exported web template " + this.web.Title);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, true);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, true);
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text));
						}
						using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementFile", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, string.Format(CultureInfo.InvariantCulture, "resources\\resources.{0}.resx", new object[] { this.web.UICulture.Name }));
						}
					}
				}
			}
			this.GenerateEmptyFeatureResxFile(partitionName);
			ULS.SendTraceTag(893983U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} workflow associations into partition \"{1}\".", new object[]
			{
				workflowExportSummaryInfo.WebWorkflowAssociationSummaryInfoEntries.Count,
				partitionName
			});
			return workflowExportSummaryInfo;
		}

		// Token: 0x0600B7A0 RID: 47008 RVA: 0x004A2AEC File Offset: 0x004A0CEC
		private void ExportWorkflowAssociations(SPWorkflowAssociationCollection workflowAssociations, SortedList<string, SPSolutionExporter.WorkflowAssociationExportSummaryInfo> summaryInfo, string contentTypeName)
		{
			Verify.ArgumentNotNullTag(893984U, ULSCat.msoulscat_WSS_SolutionExporter, workflowAssociations, "workflowAssociations");
			Verify.ArgumentNotNullTag(893985U, ULSCat.msoulscat_WSS_SolutionExporter, summaryInfo, "summaryInfo");
			foreach (object obj in workflowAssociations)
			{
				SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
				try
				{
					SPSolutionExporter.WorkflowAssociationExportSummaryInfo workflowAssociationExportSummaryInfo = this.ExportWorkflowAssociation(spworkflowAssociation, contentTypeName);
					summaryInfo.Add(workflowAssociationExportSummaryInfo.SortedName, workflowAssociationExportSummaryInfo);
				}
				catch (Exception ex)
				{
					string text = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorExporingWorkflowAssociation", new object[0]), new object[]
					{
						spworkflowAssociation.Name,
						this.web.Url
					});
					ULS.SendTraceTag(893986U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
					throw new SPException(text);
				}
			}
		}

		// Token: 0x0600B7A1 RID: 47009 RVA: 0x004A2BF8 File Offset: 0x004A0DF8
		private SPSolutionExporter.WorkflowAssociationExportSummaryInfo ExportWorkflowAssociation(SPWorkflowAssociation workflowAssociation, string contentTypeName)
		{
			Verify.ArgumentNotNullTag(893987U, ULSCat.msoulscat_WSS_SolutionExporter, workflowAssociation, "workflowAssociation");
			ULS.SendTraceTag(894016U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting workflow association '{0}' for list '{1}'.", new object[] { workflowAssociation.Name, workflowAssociation.ListId });
			bool flag = workflowAssociation.ParentList != null && workflowAssociation.ParentList.RootWebOnly;
			SPSolutionExporter.WorkflowAssociationExportSummaryInfo workflowAssociationExportSummaryInfo = new SPSolutionExporter.WorkflowAssociationExportSummaryInfo();
			workflowAssociationExportSummaryInfo.Name = workflowAssociation.Name;
			workflowAssociationExportSummaryInfo.Description = workflowAssociation.Description;
			workflowAssociationExportSummaryInfo.Id = workflowAssociation.Id;
			workflowAssociationExportSummaryInfo.BaseId = workflowAssociation.BaseId;
			SPContentTypeId contentTypeId = workflowAssociation.ContentTypeId;
			workflowAssociationExportSummaryInfo.ContentTypeId = workflowAssociation.ContentTypeId.ToString();
			workflowAssociationExportSummaryInfo.ContentTypeName = contentTypeName;
			workflowAssociationExportSummaryInfo.ParentContentType = workflowAssociation.ParentCollection.CollectionType.ToString();
			workflowAssociationExportSummaryInfo.ParentListUrl = ((workflowAssociation.ParentList == null) ? null : workflowAssociation.ParentList.RootFolder.Url);
			workflowAssociationExportSummaryInfo.HasParentWeb = workflowAssociation.ParentWeb != null;
			if (!workflowAssociation.TaskListId.Equals(Guid.Empty))
			{
				SPList listById = this.web.Lists.GetListById(workflowAssociation.TaskListId, false);
				if (listById != null)
				{
					workflowAssociationExportSummaryInfo.TaskListUrl = listById.RootFolder.Url;
					flag |= listById.RootWebOnly;
				}
			}
			if (!workflowAssociation.HistoryListId.Equals(Guid.Empty))
			{
				SPList listById2 = this.web.Lists.GetListById(workflowAssociation.HistoryListId, false);
				if (listById2 != null)
				{
					workflowAssociationExportSummaryInfo.HistoryListUrl = listById2.RootFolder.Url;
					flag |= listById2.RootWebOnly;
				}
			}
			workflowAssociationExportSummaryInfo.Configuration = workflowAssociation.ConfigurationForWSP;
			workflowAssociationExportSummaryInfo.PermissionsManual = workflowAssociation.PermissionsManual;
			workflowAssociationExportSummaryInfo.AssociationData = workflowAssociation.AssociationData;
			workflowAssociationExportSummaryInfo.StatusColumnShown = workflowAssociation.StatusColumnShown;
			workflowAssociationExportSummaryInfo.InternalNameStatusField = workflowAssociation.InternalNameStatusField;
			workflowAssociationExportSummaryInfo.TaskListTitle = workflowAssociation.TaskListTitle;
			workflowAssociationExportSummaryInfo.HistoryListTitle = workflowAssociation.HistoryListTitle;
			workflowAssociationExportSummaryInfo.IsRootWebOnly = flag;
			return workflowAssociationExportSummaryInfo;
		}

		// Token: 0x0600B7A2 RID: 47010 RVA: 0x004A2E0C File Offset: 0x004A100C
		private static void WriteWorkflowAssociationsElementsIntoFeature(XmlWriter featureWriter, SortedList<string, SPSolutionExporter.ListExportSummaryInfo> listSummaryInfoEntries)
		{
			foreach (KeyValuePair<string, SPSolutionExporter.ListExportSummaryInfo> keyValuePair in listSummaryInfoEntries)
			{
				SPSolutionExporter.ListExportSummaryInfo value = keyValuePair.Value;
				SPSolutionExporter.WriteWorkflowAssociationsElementsIntoFeature(featureWriter, value.WorkflowAssociationSummaryInfoEntries);
			}
		}

		// Token: 0x0600B7A3 RID: 47011 RVA: 0x004A2E64 File Offset: 0x004A1064
		private static void WriteWorkflowAssociationsElementsIntoFeature(XmlWriter featureWriter, SortedList<string, SPSolutionExporter.WorkflowAssociationExportSummaryInfo> summaryInfoEntries)
		{
			foreach (KeyValuePair<string, SPSolutionExporter.WorkflowAssociationExportSummaryInfo> keyValuePair in summaryInfoEntries)
			{
				SPSolutionExporter.WorkflowAssociationExportSummaryInfo value = keyValuePair.Value;
				SPSolutionExporter.WriteWorkflowAssociationElementsIntoFeature(featureWriter, value);
			}
		}

		// Token: 0x0600B7A4 RID: 47012 RVA: 0x004A2EB4 File Offset: 0x004A10B4
		private static void WriteWorkflowAssociationElementsIntoFeature(XmlWriter featureWriter, SPSolutionExporter.WorkflowAssociationExportSummaryInfo summaryInfo)
		{
			using (new ScopedXmlWriterElement(featureWriter, string.Empty, "WorkflowAssociation", null))
			{
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "Name", null, summaryInfo.Name);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "Description", null, summaryInfo.Description);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "Id", null, summaryInfo.Id);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "BaseTemplateId", null, summaryInfo.BaseId);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "ParentContentType", null, summaryInfo.ParentContentType);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "ParentList", null, summaryInfo.ParentListUrl);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "ParentWeb", null, summaryInfo.HasParentWeb);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "TaskList", null, summaryInfo.TaskListUrl);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "TaskListTitle", null, summaryInfo.TaskListTitle);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "HistoryList", null, summaryInfo.HistoryListUrl);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "HistoryListTitle", null, summaryInfo.HistoryListTitle);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "StatusColumnShown", null, summaryInfo.StatusColumnShown);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "InternalNameStatusField", null, summaryInfo.InternalNameStatusField);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "RequireManagePermission", null, summaryInfo.PermissionsManual);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "Configuration", null, summaryInfo.Configuration);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "AssociationData", null, summaryInfo.AssociationData);
				if (summaryInfo.IsRootWebOnly)
				{
					SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "RootWebOnly", null, summaryInfo.IsRootWebOnly);
				}
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "ContentTypeName", null, summaryInfo.ContentTypeName);
				SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "ContentTypeId", null, summaryInfo.ContentTypeId);
			}
		}

		// Token: 0x0600B7A5 RID: 47013 RVA: 0x004A30DC File Offset: 0x004A12DC
		private void ExportEventReceivers(SPEventReceiverDefinitionCollection listEventReceiver, List<SPSolutionExporter.EventReceiver> summaryInfo)
		{
			if (listEventReceiver == null || listEventReceiver.Count < 1)
			{
				return;
			}
			if (listEventReceiver.HostType == SPEventHostType.List)
			{
				SPList splist = listEventReceiver.Host as SPList;
				if (splist != null && splist.HasExternalDataSource)
				{
					return;
				}
			}
			foreach (object obj in listEventReceiver)
			{
				SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
				if (speventReceiverDefinition.HostType != SPEventHostType.Workflow && speventReceiverDefinition.HostType != SPEventHostType.WorkflowList && string.IsNullOrEmpty(speventReceiverDefinition.Url))
				{
					SPSolutionExporter.EventReceiver eventReceiver = new SPSolutionExporter.EventReceiver();
					eventReceiver.Name = speventReceiverDefinition.Name;
					eventReceiver.Type = speventReceiverDefinition.Type;
					eventReceiver.EventReceiverSynchronization = speventReceiverDefinition.Synchronization;
					eventReceiver.Filter = speventReceiverDefinition.Filter;
					eventReceiver.SequenceNumber = speventReceiverDefinition.SequenceNumber;
					eventReceiver.Url = speventReceiverDefinition.Url;
					eventReceiver.Assembly = speventReceiverDefinition.Assembly;
					eventReceiver.Class = speventReceiverDefinition.Class;
					eventReceiver.Data = speventReceiverDefinition.Data;
					eventReceiver.SourceId = speventReceiverDefinition.SourceId;
					eventReceiver.SourceType = (int)speventReceiverDefinition.SourceType;
					if (speventReceiverDefinition.SolutionIdInWsp != Guid.Empty)
					{
						Guid solutionIdInWsp = speventReceiverDefinition.SolutionIdInWsp;
						eventReceiver.SolutionId = speventReceiverDefinition.SolutionIdInWsp;
					}
					summaryInfo.Add(eventReceiver);
				}
			}
		}

		// Token: 0x0600B7A6 RID: 47014 RVA: 0x004A3240 File Offset: 0x004A1440
		private SPSolutionExporter.ModuleExportSummaryInfo ExportModules()
		{
			if (this.WorkflowExportModeIsEnabled)
			{
				return null;
			}
			SPSolutionExporter.ModuleExportSummaryInfo moduleExportSummaryInfo = new SPSolutionExporter.ModuleExportSummaryInfo();
			this.ExportModuleFiles(moduleExportSummaryInfo);
			if (this.searchSettingsListExists)
			{
				this.ExportModuleSearchConfigFile(moduleExportSummaryInfo);
			}
			string text = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", this.ModulesPartitionName);
			ULS.SendTraceTag(894017U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating module feature manifest file '{0}'", new object[] { text });
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text), text))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
				{
					this.WriteModuleInnerElementsOfElements(moduleExportSummaryInfo, scopedXmlWriter);
				}
			}
			string text2 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", this.ModulesPartitionName);
			moduleExportSummaryInfo.FeatureFileRelativePath = text2;
			ULS.SendTraceTag(894018U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating modules feature file '{0}'", new object[] { text2 });
			int num = 0;
			using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text2), text2))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
				{
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, moduleExportSummaryInfo.FeatureId);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "Modules feature of exported web template \"" + this.web.Title + "\"");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, true);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, true);
					if (this.addWorkflowReceivers)
					{
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "ReceiverAssembly", null, typeof(SPDeclarativeWorkflowProvisioningFullTrustOnlyFeatureReceiver).Assembly.FullName);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "ReceiverClass", null, typeof(SPDeclarativeWorkflowProvisioningFullTrustOnlyFeatureReceiver).FullName);
					}
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text));
						}
						using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementFile", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, string.Format(CultureInfo.InvariantCulture, "resources\\resources.{0}.resx", new object[] { this.web.UICulture.Name }));
						}
						num = this.WriteModuleInnerElementsOfElementManifests(moduleExportSummaryInfo, scopedXmlWriter2);
					}
				}
			}
			this.GenerateEmptyFeatureResxFile(this.ModulesPartitionName);
			ULS.SendTraceTag(894019U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} folders and {1} files for customized and uncustomized.", new object[]
			{
				moduleExportSummaryInfo.FolderSummaryInfoEntries.Count,
				num
			});
			return moduleExportSummaryInfo;
		}

		// Token: 0x0600B7A7 RID: 47015 RVA: 0x004A3678 File Offset: 0x004A1878
		private void WriteModuleInnerElementsOfElements(SPSolutionExporter.ModuleExportSummaryInfo exportSummary, ScopedXmlWriter scopedFeatureManifestWriter)
		{
			foreach (KeyValuePair<string, SPSolutionExporter.ModuleFolderExportSummaryInfo> keyValuePair in exportSummary.FolderSummaryInfoEntries)
			{
				SPSolutionExporter.ModuleFolderExportSummaryInfo value = keyValuePair.Value;
				this.WriteModuleElementIntoFeatureManifest(scopedFeatureManifestWriter.Value, value, value.CustomizedFileSummaryInfoEntries, true);
				this.WriteModuleElementIntoFeatureManifest(scopedFeatureManifestWriter.Value, value, value.UncustomizedFileSummaryInfoEntries, false);
			}
		}

		// Token: 0x0600B7A8 RID: 47016 RVA: 0x004A36F0 File Offset: 0x004A18F0
		private int WriteModuleInnerElementsOfElementManifests(SPSolutionExporter.ModuleExportSummaryInfo exportSummary, ScopedXmlWriter scopedFeatureWriter)
		{
			int num = 0;
			foreach (KeyValuePair<string, SPSolutionExporter.ModuleFolderExportSummaryInfo> keyValuePair in exportSummary.FolderSummaryInfoEntries)
			{
				SPSolutionExporter.ModuleFolderExportSummaryInfo value = keyValuePair.Value;
				num += SPSolutionExporter.WriteModuleElementFileElementsIntoFeature(scopedFeatureWriter.Value, value.CustomizedFileSummaryInfoEntries);
			}
			return num;
		}

		// Token: 0x0600B7A9 RID: 47017 RVA: 0x004A3758 File Offset: 0x004A1958
		private void ExportModuleFiles(SPSolutionExporter.ModuleExportSummaryInfo exportSummary)
		{
			string text = null;
			this.ExportModuleFiles(exportSummary, false, out text);
		}

		// Token: 0x0600B7AA RID: 47018 RVA: 0x004A3774 File Offset: 0x004A1974
		private void ExportModuleFiles(SPSolutionExporter.ModuleExportSummaryInfo exportSummary, bool exportToListFolder, out string workflowXmlFile)
		{
			int i = this.filesNotExportedYet.Count;
			workflowXmlFile = null;
			while (i > 0)
			{
				SPSolutionExporter.SPFileInfo spfileInfo = this.filesNotExportedYet[this.filesNotExportedYet.Keys[0]];
				string url = spfileInfo.Url;
				try
				{
					if (this.ExcludeFiles.ContainsKey(spfileInfo.OldUrl) || spfileInfo.SkipFile)
					{
						this.filesNotExportedYet.Remove(this.filesNotExportedYet.Keys[0]);
						i--;
					}
					else
					{
						string text = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath(spfileInfo.Url, "Files");
						string text2 = SPSolutionExporter.PathCombine(exportToListFolder ? this.ListInstancesPartitionName : this.ModulesPartitionName, text);
						if (spfileInfo.CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
						{
							ULS.SendTraceTag(894020U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Removing file '{0}' from this.filesNotExportedYet it is unghosted", new object[] { spfileInfo.Url });
							if (!spfileInfo.ShouldExcludePhysicalFile)
							{
								spfileInfo.ShouldExcludePhysicalFile = true;
							}
						}
						bool flag = this.CopyFileIntoStagingArea(spfileInfo.Url, text2, spfileInfo.OldUrl);
						if (flag)
						{
							i--;
							if (!spfileInfo.ShouldExcludePhysicalFile)
							{
								string text3 = this.stagingArea.ConvertRelativePathToFullPath(text2);
								if (SPSolutionExporter.ArrayContainsValue(this.FileExtensionsToFixGuid, Path.GetExtension(text3), StringComparison.OrdinalIgnoreCase))
								{
									spfileInfo.DidGuidFixUp = this.PerformContentFixupOnFile(text3);
									this.filesGuidFixed.Add(text3);
								}
							}
							exportSummary.AddFile(spfileInfo, text);
							if (this.WorkflowExportModeIsEnabled && spfileInfo.OldFileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
							{
								workflowXmlFile = this.stagingArea.ConvertRelativePathToFullPath(text2);
							}
						}
						else if (!this.filesNotExportedYet.ContainsKey(spfileInfo.Url))
						{
							i--;
						}
					}
				}
				catch (SPException)
				{
					throw;
				}
				catch (Exception ex)
				{
					string text4 = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingModuleFile", new object[0]), new object[] { url });
					ULS.SendTraceTag(894021U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
					throw new SPException(text4);
				}
			}
			Verify.IsTrueTag(894022U, ULSCat.msoulscat_WSS_SolutionExporter, i == 0, "The filesNotExportedYet collection failed in exporting files. It currently has {0} entries in it.", new object[] { this.filesNotExportedYet.Count });
		}

		// Token: 0x0600B7AB RID: 47019 RVA: 0x004A39E0 File Offset: 0x004A1BE0
		private void ExportModuleSearchConfigFile(SPSolutionExporter.ModuleExportSummaryInfo exportSummary)
		{
			SearchSettingsExporter searchSettingsExporter = new SearchSettingsExporter(this.web.Site);
			string text = "Lists/SearchConfig/SearchSettings.xml";
			string text2 = string.Empty;
			try
			{
				text2 = searchSettingsExporter.ExportSearchConfiguration(this.web);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2122718U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.High, ex.ToString());
				this.searchSettingsStatus = ex.Message;
			}
			string text3 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath(text, "Files");
			string text4 = SPSolutionExporter.PathCombine(this.ModulesPartitionName, text3);
			this.WriteSearchSettingsFile(text4, text2);
			SPSolutionExporter.SPFileInfo spfileInfo = new SPSolutionExporter.SPFileInfo();
			string text5 = "SearchSettings.xml";
			spfileInfo.FileName = text5;
			spfileInfo.OldFileName = text5;
			spfileInfo.InDocumentLibrary = true;
			string text6 = string.Format(CultureInfo.CurrentCulture, "{0}/{1}", new object[]
			{
				this.web.Url,
				text
			});
			string text7 = SPSolutionExporter.GetWebRelativeUrl(this.web.Url, text6);
			text7 = text7.TrimStart(new char[] { '/' });
			spfileInfo.Url = text7;
			spfileInfo.OldUrl = text7;
			spfileInfo.FolderUrl = text7.Substring(0, text7.Length - text5.Length - 1);
			spfileInfo.SetupPath = null;
			spfileInfo.FileHasItem = true;
			spfileInfo.DidGuidFixUp = false;
			spfileInfo.ShouldExcludePhysicalFile = false;
			spfileInfo.HasFowardLinks = false;
			spfileInfo.HasFileWithBlobWebPart = false;
			spfileInfo.SkipFile = false;
			exportSummary.AddFile(spfileInfo, text3);
		}

		// Token: 0x0600B7AC RID: 47020 RVA: 0x004A3B6C File Offset: 0x004A1D6C
		private string NormalizeFieldId(Guid id)
		{
			return id.ToString("", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600B7AD RID: 47021 RVA: 0x004A3B80 File Offset: 0x004A1D80
		private string NormalizeFieldId(string id)
		{
			string text = id;
			try
			{
				text = this.NormalizeFieldId(new Guid(id));
			}
			catch (ArgumentNullException)
			{
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
			return text;
		}

		// Token: 0x0600B7AE RID: 47022 RVA: 0x004A3BD0 File Offset: 0x004A1DD0
		private List<SPSolutionExporter.WorkflowContentType> ParseWorkflowXml(string fileName, out string workflowForm)
		{
			workflowForm = null;
			if (string.IsNullOrEmpty(fileName))
			{
				string @string = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles", new object[0]);
				ULS.SendTraceTag(894023U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Workflow xml file does not exist. We can not export the workflow");
				throw new InvalidOperationException(@string);
			}
			if (!File.Exists(fileName))
			{
				string string2 = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles", new object[0]);
				ULS.SendTraceTag(894024U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Workflow xml file us not in staging area. We can not export the workflow");
				throw new InvalidOperationException(string2);
			}
			List<SPSolutionExporter.WorkflowContentType> list = new List<SPSolutionExporter.WorkflowContentType>();
			this.WorkFlowFields = new SortedList<string, string>();
			XmlTextReader xmlTextReader = new XmlTextReader(fileName);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.None;
			using (xmlTextReader)
			{
				bool flag = false;
				bool flag2 = false;
				SPSolutionExporter.WorkflowContentType workflowContentType = new SPSolutionExporter.WorkflowContentType();
				while (xmlTextReader.Read())
				{
					XmlNodeType nodeType = xmlTextReader.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType == XmlNodeType.EndElement)
						{
							if (xmlTextReader.Name.Equals("Extended"))
							{
								flag = false;
							}
							if (xmlTextReader.Name.Equals("Initiation"))
							{
								flag2 = false;
							}
							if (xmlTextReader.Name.Equals("ContentType") && workflowContentType != null)
							{
								list.Add(workflowContentType);
								workflowContentType = new SPSolutionExporter.WorkflowContentType();
							}
						}
					}
					else
					{
						if (xmlTextReader.Name.Equals("ContentType"))
						{
							workflowContentType.ContentTypeName = xmlTextReader.GetAttribute("Name");
							workflowContentType.ContentTypeId = xmlTextReader.GetAttribute("ContentTypeID");
							workflowContentType.ContentTypeDescription = xmlTextReader.GetAttribute("Description");
							SPContentType spcontentType = this.web.AvailableContentTypes[workflowContentType.ContentTypeName];
							if (spcontentType != null)
							{
								StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
								XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
								spcontentType.Serialize(xmlTextWriter, false, false, true, false, false, false);
								workflowContentType.ContentTypeSchema = stringWriter.ToString();
								foreach (object obj in spcontentType.Fields)
								{
									SPField spfield = (SPField)obj;
									string text = this.NormalizeFieldId(spfield.Id);
									if (!this.WorkFlowFields.ContainsKey(text))
									{
										this.WorkFlowFields.Add(text, spfield.SchemaXml);
									}
								}
							}
						}
						if (xmlTextReader.Name.Equals("Extended"))
						{
							flag = true;
						}
						if (xmlTextReader.Name.Equals("Field"))
						{
							if (flag)
							{
								Guid guid;
								if (SPUtility.TryParseGuid(xmlTextReader.GetAttribute("ID"), out guid))
								{
									SPField fieldById = this.web.Fields.GetFieldById(guid, false);
									if (fieldById != null)
									{
										string text2 = this.NormalizeFieldId(xmlTextReader.GetAttribute("ID"));
										if (!this.WorkFlowFields.ContainsKey(text2))
										{
											this.WorkFlowFields.Add(text2, fieldById.SchemaXml);
										}
									}
								}
							}
							else if (!flag2)
							{
								string text3 = this.NormalizeFieldId(xmlTextReader.GetAttribute("ID"));
								if (!workflowContentType.FieldRefs.ContainsKey(text3))
								{
									workflowContentType.FieldRefs.Add(text3, xmlTextReader.GetAttribute("Name"));
								}
								if (!this.WorkFlowFields.ContainsKey(text3))
								{
									this.WorkFlowFields.Add(text3, xmlTextReader.ReadOuterXml());
								}
							}
						}
						if (xmlTextReader.Name.Equals("Initiation"))
						{
							flag2 = true;
							workflowForm = xmlTextReader.GetAttribute("URL");
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600B7AF RID: 47023 RVA: 0x004A3F6C File Offset: 0x004A216C
		private void AddViewElementAndAttributes(XmlWriter featureManifestWriter, SPSolutionExporter.WebPartSummaryInfo webPartSummaryInfo)
		{
			using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "View", null))
			{
				SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "List", null, webPartSummaryInfo.ViewWebPart.List);
				SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "DisplayName", null, webPartSummaryInfo.ViewWebPart.DisplayName);
				SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Url", null, webPartSummaryInfo.ViewWebPart.viewUrl);
				SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "DefaultView", null, webPartSummaryInfo.ViewWebPart.DefaultView);
				if (!SPKillSwitch.IsActivated(SPSolutionExporter.AvoidNullReferenceExceptionKillSwitch, "12/01/2017", "Avoid a null reference expcetion in AddViewElementAndAttributes"))
				{
					string text = null;
					if (webPartSummaryInfo.ViewWebPart.BaseViewID != null)
					{
						text = webPartSummaryInfo.ViewWebPart.BaseViewID.ToString();
					}
					if (string.IsNullOrEmpty(text))
					{
						text = "0";
					}
					SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "BaseViewID", null, text);
				}
				else
				{
					SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "BaseViewID", null, string.IsNullOrEmpty(webPartSummaryInfo.ViewWebPart.BaseViewID.ToString()) ? "0" : webPartSummaryInfo.ViewWebPart.BaseViewID);
				}
				SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Type", null, webPartSummaryInfo.ViewWebPart.viewType);
				SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "WebPartOrder", null, webPartSummaryInfo.ViewWebPart.WebPartOrder);
				string text2 = webPartSummaryInfo.ViewWebPart.WebPartZoneID;
				if (text2 == null)
				{
					text2 = string.Empty;
				}
				SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "WebPartZoneID", null, text2);
				SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "ContentTypeID", null, webPartSummaryInfo.ViewWebPart.viewContentType);
				if (!string.IsNullOrEmpty(webPartSummaryInfo.WebPartID))
				{
					SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "ID", null, webPartSummaryInfo.WebPartID);
				}
				SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Hidden", null, webPartSummaryInfo.ViewWebPart.Hidden);
				SPView view = webPartSummaryInfo.ViewWebPart.View;
				SPSolutionExporter.WriteXmlAttributeIfNotDefault(featureManifestWriter, string.Empty, "RecurrenceRowset", null, view.RecurrenceRowset, false);
				SPSolutionExporter.WriteXmlAttributeIfNotDefault(featureManifestWriter, string.Empty, "OrderedView", null, view.OrderedView, false);
				this.EmitAllUsersWebpart(featureManifestWriter, webPartSummaryInfo, true);
			}
		}

		// Token: 0x0600B7B0 RID: 47024 RVA: 0x004A41D4 File Offset: 0x004A23D4
		private void WriteModuleElementIntoFeatureManifest(XmlWriter featureManifestWriter, SPSolutionExporter.ModuleFolderExportSummaryInfo folderExportSummaryInfoEntry, SortedList<string, SPSolutionExporter.ModuleFileExportSummaryInfo> fileExportSummaryInfoEntries, bool isCustomized)
		{
			Verify.ArgumentNotNullTag(894025U, ULSCat.msoulscat_WSS_SolutionExporter, featureManifestWriter, "featureManifestWriter");
			Verify.ArgumentNotNullTag(894026U, ULSCat.msoulscat_WSS_SolutionExporter, fileExportSummaryInfoEntries, "fileExportSummaryInfoEntries");
			List<SPSolutionExporter.SPFileInfo> list = new List<SPSolutionExporter.SPFileInfo>();
			if (fileExportSummaryInfoEntries.Count <= 0)
			{
				return;
			}
			SortedList<string, SPSolutionExporter.ModuleFileExportSummaryInfo> sortedList = new SortedList<string, SPSolutionExporter.ModuleFileExportSummaryInfo>();
			foreach (KeyValuePair<string, SPSolutionExporter.ModuleFileExportSummaryInfo> keyValuePair in fileExportSummaryInfoEntries)
			{
				if (SPSolutionExporter.ShouldExportUrl(keyValuePair.Value.FileInfo.FolderUrl, SPSolutionExporter.UrlComparison.Prefix))
				{
					if (!keyValuePair.Value.FileInfo.FileHasItem && keyValuePair.Value.FileInfo.IsFormOrViewForList)
					{
						using (IEnumerator<KeyValuePair<string, SPSolutionExporter.WebPartSummaryInfo>> enumerator2 = keyValuePair.Value.FileInfo.WebParts.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								KeyValuePair<string, SPSolutionExporter.WebPartSummaryInfo> keyValuePair2 = enumerator2.Current;
								if (!keyValuePair2.Value.EmitInSchema && (!keyValuePair2.Value.IsView || keyValuePair2.Value.ViewWebPart != null || keyValuePair2.Value.HasAttachedOrNonPersonalized) && !this.ExcludeFiles.ContainsKey(keyValuePair.Value.FileInfo.OldUrl))
								{
									try
									{
										sortedList.Add(keyValuePair.Key + keyValuePair2.Key, keyValuePair.Value);
										break;
									}
									catch (Exception ex)
									{
										string text = "Failure in Method WriteModuleElementIntoFeatureManifest. The exception is " + ex.ToString();
										ULS.SendTraceTag(894027U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, ex.ToString());
										throw new InvalidOperationException(text);
									}
								}
							}
							continue;
						}
					}
					if (!this.ExcludeFiles.ContainsKey(keyValuePair.Value.FileInfo.OldUrl))
					{
						sortedList.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
			}
			if (sortedList.Count > 0)
			{
				string text2 = string.Empty;
				string text3 = string.Empty;
				if (!string.IsNullOrEmpty(folderExportSummaryInfoEntry.SetupPath))
				{
					text2 = Path.GetDirectoryName(folderExportSummaryInfoEntry.SetupPath);
				}
				using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "Module", null))
				{
					string text4 = folderExportSummaryInfoEntry.RelativeUrl.Replace("/", string.Empty) + "_" + text2;
					SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Name", null, (text4.Length <= 0) ? "Default" : text4);
					if (folderExportSummaryInfoEntry.IncludeHyperlinkBaseUrl)
					{
						SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "HyperlinkBaseUrl", null, this.web.Url);
					}
					SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Url", null, folderExportSummaryInfoEntry.RelativeUrl);
					if (!isCustomized && !string.IsNullOrEmpty(text2))
					{
						SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "SetupPath", null, text2);
					}
					SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, null, "RootWebOnly", null, folderExportSummaryInfoEntry.IsRootWebOnly);
					bool flag = false;
					foreach (KeyValuePair<string, SPSolutionExporter.ModuleFileExportSummaryInfo> keyValuePair3 in sortedList)
					{
						SPSolutionExporter.ModuleFileExportSummaryInfo value = keyValuePair3.Value;
						if (!flag)
						{
							if (value.FileInfo.Url.Contains("/"))
							{
								string text5 = value.FileInfo.Url.Replace('/', '\\');
								string text6 = text5.Substring(text5.LastIndexOf('\\'), text5.Length - text5.LastIndexOf('\\'));
								SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Path", null, Path.Combine("Files", this.CleanPathName(text5.Replace(text6, string.Empty), '\\')));
							}
							else
							{
								SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Path", null, Path.Combine("Files", folderExportSummaryInfoEntry.RelativePath));
							}
							flag = true;
						}
						using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "File", null))
						{
							SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Url", null, value.FileInfo.OldFileName);
							if (value.FileInfo.IsDocumentTemplate)
							{
								SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "DocumentTemplateForList", null, value.FileInfo.FolderUrl);
							}
							if (value.FileInfo.DidGuidFixUp)
							{
								SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "DoGUIDFixUp", null, "true");
							}
							if (value.FileInfo.FileHasItem)
							{
								SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Type", null, "GhostableInLibrary");
							}
							else if (value.FileInfo.CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
							{
								SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Type", null, "Ghostable");
							}
							if (this.WorkflowExportModeIsEnabled)
							{
								SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "IgnoreIfAlreadyExists", null, "false");
								SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "ReplaceContent", null, "true");
							}
							if (value.FileInfo.FileProperties != null && value.FileInfo.FileProperties["vti_level"] != null)
							{
								if (value.FileInfo.FileProperties["vti_level"].Equals(1))
								{
									SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Level", null, "Published");
								}
								else if (value.FileInfo.FileProperties["vti_level"].Equals(2))
								{
									SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Level", null, "Draft");
								}
							}
							if (!isCustomized)
							{
								if (!string.IsNullOrEmpty(value.FileInfo.SetupPath))
								{
									text3 = Path.GetFileName(value.FileInfo.SetupPath);
									SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Path", null, text3);
								}
							}
							else
							{
								SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Path", null, value.FileInfo.FileName);
							}
							foreach (KeyValuePair<string, SPSolutionExporter.WebPartSummaryInfo> keyValuePair4 in value.FileInfo.WebParts)
							{
								SPSolutionExporter.WebPartSummaryInfo value2 = keyValuePair4.Value;
								if (keyValuePair4.Value.IsView)
								{
									if (!SPKillSwitch.IsActivated(SPSolutionExporter.AvoidNullReferenceExceptionKillSwitch, "12/01/2017", "Avoid a null reference expcetion in AddViewElementAndAttributes") && keyValuePair4.Value.ViewWebPart == null)
									{
										ULS.SendTraceTag(33595419U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.High, "Export of web part was skipped: {0}.", new object[] { keyValuePair4.Key });
									}
									else if ((keyValuePair4.Value.ViewWebPart != null || keyValuePair4.Value.HasAttachedOrNonPersonalized) && !keyValuePair4.Value.EmitInSchema)
									{
										this.AddViewElementAndAttributes(featureManifestWriter, value2);
									}
								}
								else
								{
									this.EmitAllUsersWebpart(featureManifestWriter, value2, false);
								}
							}
							if (value.FileInfo.InDocumentLibrary && value.FileInfo.FileHasItem)
							{
								if (folderExportSummaryInfoEntry.RelativeUrl.Contains("Lists/SearchConfig"))
								{
									using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "Property", null))
									{
										SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Name", null, "FileLeafRef");
										SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Value", null, value.FileInfo.FileName);
									}
									using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "Property", null))
									{
										SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Name", null, "ContentType");
										SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Value", null, "Search Config Content Type");
									}
									using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "Property", null))
									{
										SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Name", null, "ConfigNotes");
										SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Value", null, this.searchSettingsStatus);
									}
									using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "Property", null))
									{
										SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Name", null, "Scope");
										if (this.web.IsRootWeb)
										{
											SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Value", null, "SPSite");
										}
										else
										{
											SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Value", null, "SPWeb");
										}
										goto IL_09AF;
									}
								}
								SPListItem splistItem = null;
								if (!SPKillSwitch.IsActivated(SPSolutionExporter.useDecodedOldUrlbKillSwitch, "8/12/2016", "Use SPCopy API for cross-web and cross-site move and copy operations"))
								{
									splistItem = this.web.GetItem(SPResourcePath.FromDecodedUrl(value.FileInfo.OldUrl), true, false, true, new string[0]);
								}
								else
								{
									splistItem = this.web.GetItem(value.FileInfo.OldUrl, true, false, true, new string[0]);
								}
								if (splistItem != null)
								{
									ULS.SendTraceTag(894028U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting field values for file '{0}'.", new object[] { value.FileInfo.Url });
									foreach (object obj in splistItem.Fields)
									{
										SPField spfield = (SPField)obj;
										if (!SPSolutionExporter.ShouldExportField(spfield, this.WorkflowExportModeIsEnabled))
										{
											ULS.SendTraceTag(894029U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Skipping export of field '{0}' on file '{1}'.", new object[]
											{
												spfield.Title,
												value.FileInfo.Url
											});
										}
										else
										{
											string text7 = null;
											Exception ex2 = null;
											if (SPSolutionExporter.TryGetListItemFieldValueAsString(spfield, null, splistItem, out text7, out ex2))
											{
												using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "Property", null))
												{
													SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Name", null, spfield.InternalName);
													SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "Value", null, text7);
												}
											}
										}
									}
								}
							}
							IL_09AF:
							if (value.FileInfo.FileProperties != null && value.FileInfo.FileProperties.Count > 0 && !value.FileInfo.SkipFile)
							{
								list.Add(value.FileInfo);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600B7B1 RID: 47025 RVA: 0x004A4D40 File Offset: 0x004A2F40
		private void EmitAllUsersWebpart(XmlWriter featureManifestWriter, SPSolutionExporter.WebPartSummaryInfo webPartSummaryInfo, bool emitInView)
		{
			if (this.WebPartsInSchema.ContainsKey(webPartSummaryInfo.WebpartStorageKey))
			{
				return;
			}
			bool flag = webPartSummaryInfo.DoEmitBlob || SPSolutionExporter.EmitBlob(this.web, webPartSummaryInfo);
			if (!emitInView)
			{
				if (flag)
				{
					this.WriteBlobWebpart(featureManifestWriter, webPartSummaryInfo.BlobWebpart, webPartSummaryInfo.FileUrl);
					return;
				}
				if (string.IsNullOrEmpty(webPartSummaryInfo.SerializedXml))
				{
					return;
				}
				using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "AllUsersWebPart", null))
				{
					SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "WebPartOrder", null, webPartSummaryInfo.ZoneIndex);
					string text = ((webPartSummaryInfo.ZoneId == null) ? string.Empty : webPartSummaryInfo.ZoneId);
					SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "WebPartZoneID", null, text);
					SPSolutionExporter.WriteXmlAttribute(featureManifestWriter, string.Empty, "ID", null, webPartSummaryInfo.WebPartID);
					SPSolutionExporter.WriteXmlToWriter(featureManifestWriter, webPartSummaryInfo.SerializedXml, false, true);
					return;
				}
			}
			if (flag)
			{
				this.WriteBlobWebpart(featureManifestWriter, webPartSummaryInfo.BlobWebpart, webPartSummaryInfo.FileUrl);
				return;
			}
			SPSolutionExporter.WriteXmlToWriter(featureManifestWriter, webPartSummaryInfo.SerializedXml, false, true);
		}

		// Token: 0x0600B7B2 RID: 47026 RVA: 0x004A4E6C File Offset: 0x004A306C
		private static bool EmitBlob(SPWeb web, SPSolutionExporter.WebPartSummaryInfo currentWebPartSummary)
		{
			SPSolutionExporter.WebWebPart blobWebpart = currentWebPartSummary.BlobWebpart;
			if (blobWebpart == null)
			{
				return false;
			}
			if (blobWebpart.SolutionId != null && !Guid.Empty.Equals(blobWebpart.SolutionId))
			{
				return true;
			}
			SafeControls safeControls = web.SafeControls;
			if (safeControls == null)
			{
				return true;
			}
			Type typeFromGuid = safeControls.GetTypeFromGuid(web.IsAppWeb, (blobWebpart.WebpartTypeId != null) ? blobWebpart.WebpartTypeId.Value : Guid.Empty, (blobWebpart.SolutionId != null) ? blobWebpart.SolutionId.Value : Guid.Empty, null, blobWebpart.Assembly, blobWebpart.Class, false);
			return typeFromGuid == null || ((blobWebpart.SolutionId == null || Guid.Empty.Equals(blobWebpart.SolutionId)) && currentWebPartSummary.HasAttachedOrNonPersonalized) || blobWebpart.View != null;
		}

		// Token: 0x0600B7B3 RID: 47027 RVA: 0x004A4F70 File Offset: 0x004A3170
		private void WriteBlobWebpart(XmlWriter output, SPSolutionExporter.WebWebPart wp, string fileUrl)
		{
			if (wp != null)
			{
				using (new ScopedXmlWriterElement(output, string.Empty, "BinarySerializedWebPart", null))
				{
					if (!string.IsNullOrEmpty(fileUrl) && this.BlobListGuids.ContainsKey(fileUrl))
					{
						using (new ScopedXmlWriterElement(output, string.Empty, "GUIDMap", null))
						{
							List<SPSolutionExporter.FileListGuid> list = this.BlobListGuids[fileUrl];
							foreach (SPSolutionExporter.FileListGuid fileListGuid in list)
							{
								if (!(fileListGuid.ListGuid == Guid.Empty) || !string.IsNullOrEmpty(fileListGuid.ListUrl))
								{
									using (new ScopedXmlWriterElement(output, string.Empty, "GUID", null))
									{
										string text = fileListGuid.ListGuid.ToString();
										if (!string.IsNullOrEmpty(text))
										{
											text = text.Replace("-", "_");
										}
										SPSolutionExporter.WriteXmlAttribute(output, string.Empty, "Id", null, text);
										string text2 = string.Empty;
										if (fileListGuid.ListUrl != null)
										{
											text2 = SPSolutionExporter.GetWebRelativeUrl(this.web.Url, fileListGuid.ListUrl);
											if (text2 == null)
											{
												text2 = fileListGuid.ListUrl;
											}
											text2 = (text2.StartsWith("/", StringComparison.OrdinalIgnoreCase) ? text2.Substring(1, text2.Length - 1) : text2);
										}
										SPSolutionExporter.WriteXmlAttribute(output, string.Empty, "ListUrl", null, text2);
									}
								}
							}
						}
					}
					using (new ScopedXmlWriterElement(output, string.Empty, "WebPart", null))
					{
						SPSolutionExporter.WriteXmlAttribute(output, string.Empty, "ID", null, wp.Id);
						SPSolutionExporter.WriteXmlAttributeIfNotNull(output, string.Empty, "WebPartIdProperty", null, wp.WebPartIdProperty);
						if (wp.WebId != null)
						{
							SPSolutionExporter.WriteXmlAttribute(output, string.Empty, "WebId", null, wp.WebId.Value.ToString("D"));
						}
						SPSolutionExporter.WriteXmlAttributeIfNotNull(output, string.Empty, "List", null, wp.ListId);
						SPSolutionExporter.WriteXmlAttributeIfNotNull(output, string.Empty, "Type", null, wp.Type);
						SPSolutionExporter.WriteXmlAttributeIfNotNull(output, string.Empty, "Flags", null, wp.Flags);
						SPSolutionExporter.WriteXmlAttributeIfNotNull(output, string.Empty, "DisplayName", null, wp.DisplayName);
						SPSolutionExporter.WriteXmlAttributeIfNotNull(output, string.Empty, "Version", null, wp.Version);
						SPSolutionExporter.WriteXmlAttribute(output, string.Empty, "Url", null, wp.Url);
						SPSolutionExporter.WriteXmlAttributeIfNotNull(output, string.Empty, "WebPartOrder", null, wp.PartOrder);
						SPSolutionExporter.WriteXmlAttributeIfNotNull(output, string.Empty, "WebPartZoneID", null, wp.ZoneId);
						SPSolutionExporter.WriteXmlAttribute(output, string.Empty, "IsIncluded", null, wp.IsIncluded.ToString(CultureInfo.InvariantCulture));
						SPSolutionExporter.WriteXmlAttribute(output, string.Empty, "FrameState", null, wp.FrameSet);
						SPSolutionExporter.WriteXmlAttributeIfNotNull(output, string.Empty, "WPTypeId", null, wp.WebpartTypeId);
						SPSolutionExporter.WriteXmlAttributeIfNotNull(output, string.Empty, "SolutionId", null, wp.SolutionId);
						SPSolutionExporter.WriteXmlAttributeIfNotNull(output, string.Empty, "Assembly", null, wp.Assembly);
						SPSolutionExporter.WriteXmlAttributeIfNotNull(output, string.Empty, "Class", null, wp.Class);
						SPSolutionExporter.WriteXmlAttributeIfNotNull(output, string.Empty, "Src", null, wp.Source);
						if (wp.AllUsersProperties != null)
						{
							output.WriteStartAttribute("AllUsers");
							output.WriteBase64(wp.AllUsersProperties, 0, wp.AllUsersProperties.Length);
							output.WriteEndAttribute();
						}
						if (wp.PerUserProperties != null)
						{
							output.WriteStartAttribute("PerUser");
							output.WriteBase64(wp.PerUserProperties, 0, wp.PerUserProperties.Length);
							output.WriteEndAttribute();
						}
						if (wp.View != null)
						{
							output.WriteStartAttribute("View");
							output.WriteBase64(wp.View, 0, wp.View.Length);
							output.WriteEndAttribute();
						}
					}
				}
			}
		}

		// Token: 0x0600B7B4 RID: 47028 RVA: 0x004A5428 File Offset: 0x004A3628
		private static int WriteModuleElementFileElementsIntoFeature(XmlWriter featureWriter, SortedList<string, SPSolutionExporter.ModuleFileExportSummaryInfo> fileExportSummaryInfoEntries)
		{
			if (fileExportSummaryInfoEntries.Count <= 0)
			{
				return 0;
			}
			int num = 0;
			foreach (KeyValuePair<string, SPSolutionExporter.ModuleFileExportSummaryInfo> keyValuePair in fileExportSummaryInfoEntries)
			{
				SPSolutionExporter.ModuleFileExportSummaryInfo value = keyValuePair.Value;
				using (new ScopedXmlWriterElement(featureWriter, string.Empty, "ElementFile", null))
				{
					SPSolutionExporter.WriteXmlAttribute(featureWriter, string.Empty, "Location", null, value.FeatureRelativePath);
					num++;
				}
			}
			return num;
		}

		// Token: 0x0600B7B5 RID: 47029 RVA: 0x004A54CC File Offset: 0x004A36CC
		private void ExportContentTypes(SPContentTypeCollection contentTypes, string partitionName)
		{
			if (contentTypes.Count <= 0 || this.WorkflowExportModeIsEnabled)
			{
				ULS.SendTraceTag(894030U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "There are no content types to export for partition \"{0}\" so the feature will not be included in this solution.", new object[] { partitionName });
				return;
			}
			SPSolutionExporter.ContentTypesExportSummaryInfo contentTypesExportSummaryInfo = new SPSolutionExporter.ContentTypesExportSummaryInfo();
			foreach (object obj in contentTypes)
			{
				SPContentType spcontentType = (SPContentType)obj;
				string name = spcontentType.Name;
				try
				{
					SPSolutionExporter.ContentTypeExportSummaryInfo contentTypeExportSummaryInfo = this.ExportContentType(spcontentType);
					if (!contentTypesExportSummaryInfo.ContentTypeExportSummaryInfoEntries.ContainsKey(contentTypeExportSummaryInfo.SortedName))
					{
						contentTypesExportSummaryInfo.ContentTypeExportSummaryInfoEntries.Add(contentTypeExportSummaryInfo.SortedName, contentTypeExportSummaryInfo);
					}
				}
				catch (Exception ex)
				{
					string text = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingContentType", new object[0]), new object[] { name });
					ULS.SendTraceTag(894031U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
					throw new SPException(text);
				}
			}
			string text2 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("ElementsContentType.xml", partitionName);
			ULS.SendTraceTag(894032U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating content type feature manifest file '{0}'", new object[] { text2 });
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text2), text2))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
				{
					foreach (KeyValuePair<string, SPSolutionExporter.ContentTypeExportSummaryInfo> keyValuePair in contentTypesExportSummaryInfo.ContentTypeExportSummaryInfoEntries)
					{
						SPSolutionExporter.ContentTypeExportSummaryInfo value = keyValuePair.Value;
						SPSolutionExporter.WriteXmlToWriter(scopedXmlWriter.Value, value.SchemaXml);
					}
				}
			}
			string text3 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", partitionName);
			contentTypesExportSummaryInfo.FeatureFileRelativePath = text3;
			ULS.SendTraceTag(894033U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating content types feature file '{0}'", new object[] { text3 });
			using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text3), text3))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
				{
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, contentTypesExportSummaryInfo.FeatureId);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "Content Types feature of exported web template \"" + this.web.Title + "\"");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, true);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, true);
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text2));
						}
						using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementFile", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, string.Format(CultureInfo.InvariantCulture, "resources\\resources.{0}.resx", new object[] { this.web.UICulture.Name }));
						}
					}
				}
			}
			this.GenerateEmptyFeatureResxFile(partitionName);
			ULS.SendTraceTag(894034U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} content types into partition \"{1}\".", new object[]
			{
				contentTypesExportSummaryInfo.ContentTypeExportSummaryInfoEntries.Count,
				partitionName
			});
		}

		// Token: 0x0600B7B6 RID: 47030 RVA: 0x004A59FC File Offset: 0x004A3BFC
		private SPSolutionExporter.ContentTypeExportSummaryInfo ExportContentType(SPContentType contentType)
		{
			SPSolutionExporter.ContentTypeExportSummaryInfo contentTypeExportSummaryInfo = new SPSolutionExporter.ContentTypeExportSummaryInfo();
			contentTypeExportSummaryInfo.Id = contentType.Id;
			contentTypeExportSummaryInfo.Name = contentType.Name;
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
			{
				if (this.web.ID.CompareTo(contentType.Web.ID) == 0)
				{
					contentType.Serialize(xmlTextWriter, false, false, true, true, false, true);
				}
				else
				{
					contentType.Serialize(xmlTextWriter, false, false, true, true, false, false);
				}
			}
			contentTypeExportSummaryInfo.SchemaXml = stringWriter.ToString();
			return contentTypeExportSummaryInfo;
		}

		// Token: 0x0600B7B7 RID: 47031 RVA: 0x004A5AA0 File Offset: 0x004A3CA0
		private void ExportFields(SPFieldCollection fields, string partitionName)
		{
			if (fields.Count <= 0 || this.WorkflowExportModeIsEnabled)
			{
				ULS.SendTraceTag(894035U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "There are no fields to export for partition \"{0}\" so the feature will not be included in this solution.", new object[] { partitionName });
				return;
			}
			SPSolutionExporter.FieldsExportSummaryInfo fieldsExportSummaryInfo = new SPSolutionExporter.FieldsExportSummaryInfo();
			foreach (object obj in fields)
			{
				SPField spfield = (SPField)obj;
				string title = spfield.Title;
				try
				{
					SPSolutionExporter.FieldExportSummaryInfo fieldExportSummaryInfo = SPSolutionExporter.ExportField(spfield, this.web);
					if (!fieldsExportSummaryInfo.FieldExportSummaryInfoEntries.ContainsKey(fieldExportSummaryInfo.SortedName))
					{
						fieldsExportSummaryInfo.FieldExportSummaryInfoEntries.Add(fieldExportSummaryInfo.SortedName, fieldExportSummaryInfo);
					}
				}
				catch (Exception ex)
				{
					string text = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingField", new object[0]), new object[] { title });
					ULS.SendTraceTag(894036U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
					throw new SPException(text);
				}
			}
			string text2 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("ElementsFields.xml", partitionName);
			ULS.SendTraceTag(894037U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating field feature manifest file '{0}'", new object[] { text2 });
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text2), text2))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
				{
					foreach (KeyValuePair<string, SPSolutionExporter.FieldExportSummaryInfo> keyValuePair in fieldsExportSummaryInfo.FieldExportSummaryInfoEntries)
					{
						try
						{
							SPSolutionExporter.FieldExportSummaryInfo value = keyValuePair.Value;
							SPSolutionExporter.WriteXmlToWriter(scopedXmlWriter.Value, value.SchemaXml);
						}
						catch (SPException ex2)
						{
							ULS.SendTraceTag(6682636U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.High, "An SPException was thrown while exporting the field template {0} with error {1}", new object[]
							{
								keyValuePair.Value.SchemaXml,
								ex2
							});
							throw;
						}
					}
				}
			}
			string text3 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", partitionName);
			fieldsExportSummaryInfo.FeatureFileRelativePath = text3;
			ULS.SendTraceTag(894038U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating fields feature file '{0}'", new object[] { text3 });
			using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text3), text3))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
				{
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, fieldsExportSummaryInfo.FeatureId);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "Fields feature of exported web template \"" + this.web.Title + "\"");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, true);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, true);
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text2));
						}
					}
				}
			}
			ULS.SendTraceTag(894039U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} fields into partition \"{1}\".", new object[]
			{
				fieldsExportSummaryInfo.FieldExportSummaryInfoEntries.Count,
				partitionName
			});
		}

		// Token: 0x0600B7B8 RID: 47032 RVA: 0x004A5F9C File Offset: 0x004A419C
		private static SPSolutionExporter.FieldExportSummaryInfo ExportField(SPField field, SPWeb web)
		{
			return new SPSolutionExporter.FieldExportSummaryInfo
			{
				Id = field.Id,
				Name = field.Title,
				SchemaXml = SPSolutionExporter.GetFieldSchemaXml(field, web, true, false)
			};
		}

		// Token: 0x0600B7B9 RID: 47033 RVA: 0x004A5FD8 File Offset: 0x004A41D8
		private static string GetFieldSchemaXml(SPField field, SPWeb web, bool isFieldFromWeb, bool removeSealedAttribute)
		{
			string text = field.GenerateSchemaXmlForExport(isFieldFromWeb, removeSealedAttribute);
			if (!(field is SPFieldLookup))
			{
				return text;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			XmlAttributeCollection attributes = documentElement.Attributes;
			if (attributes == null)
			{
				return text;
			}
			XmlAttribute xmlAttribute = attributes["List"];
			if (xmlAttribute == null)
			{
				return text;
			}
			string value = xmlAttribute.Value;
			if (string.IsNullOrEmpty(value) || SPUtility.IsReservedListName(value))
			{
				return text;
			}
			XmlAttribute xmlAttribute2 = attributes["WebId"];
			Guid id;
			SPList splist;
			if (!Guid.TryParse(value, out id))
			{
				splist = web.TryGetListByUrl(value);
				if (splist != null)
				{
					id = splist.ID;
				}
			}
			else
			{
				splist = web.Lists.GetListById(id, false);
			}
			if (!isFieldFromWeb)
			{
				if (splist != null)
				{
					if (xmlAttribute2 != null)
					{
						xmlAttribute2.Value = "";
					}
					xmlAttribute.Value = splist.RootFolder.Url;
					text = documentElement.OuterXml;
				}
			}
			else if (splist != null && 0UL != (splist.Flags & 16384UL))
			{
				if (xmlAttribute2 != null)
				{
					xmlAttribute2.Value = "~sitecollection";
				}
				else
				{
					xmlAttribute2 = xmlDocument.CreateAttribute("WebId");
					xmlAttribute2.Value = "~sitecollection";
					documentElement.SetAttributeNode(xmlAttribute2);
				}
				xmlAttribute.Value = splist.RootFolder.Url;
				text = documentElement.OuterXml;
			}
			else if (splist != null)
			{
				if (xmlAttribute2 != null)
				{
					xmlAttribute2.Value = "";
				}
				else
				{
					xmlAttribute2 = xmlDocument.CreateAttribute("WebId");
					xmlAttribute2.Value = "";
					documentElement.SetAttributeNode(xmlAttribute2);
				}
				xmlAttribute.Value = splist.RootFolder.Url;
				text = documentElement.OuterXml;
			}
			else if (splist == null && !web.IsRootWeb)
			{
				SPList splist2;
				if (id.Equals(Guid.Empty))
				{
					splist2 = web.Site.RootWeb.TryGetListByUrl(value);
				}
				else
				{
					splist2 = web.Site.RootWeb.Lists.GetListById(id, false);
				}
				if (splist2 != null)
				{
					if (xmlAttribute2 != null)
					{
						xmlAttribute2.Value = "~sitecollection";
					}
					else
					{
						xmlAttribute2 = xmlDocument.CreateAttribute("WebId");
						xmlAttribute2.Value = "~sitecollection";
						documentElement.SetAttributeNode(xmlAttribute2);
					}
					xmlAttribute.Value = splist2.RootFolder.Url;
					text = documentElement.OuterXml;
				}
			}
			return text;
		}

		// Token: 0x0600B7BA RID: 47034 RVA: 0x004A6274 File Offset: 0x004A4474
		private string ExportPropertyBags(Guid featureId)
		{
			if (this.propertiesOfFolders == null)
			{
				return null;
			}
			if (!this.propertiesOfFolders.ContainsKey(this.web.Url))
			{
				Hashtable hashtable = (Hashtable)this.web.AllProperties.Clone();
				hashtable.Remove(SPAccessRequestsUtility._VTI_ACCREQ_PENDREQVWID);
				hashtable.Remove(SPAccessRequestsUtility._VTI_ACCREQ_PENDINVVWID);
				hashtable.Remove(SPAccessRequestsUtility._VTI_ACCREQ_OLDREQVWID);
				hashtable.Remove("_VTI_ACCESSREQUESTSLISTID");
				if (!SPKillSwitch.IsActivated(SPSolutionExporter.workflowSecurityIssueKillSwitch, "4/13/2018", "Fix a security issue when workflow 2010 is present and sites are saved as templates"))
				{
					hashtable.Remove("vti_workflowusergroup");
				}
				this.propertiesOfFolders.Add(this.web.Url, new SPSolutionExporter.ExportPropertyBag(hashtable, "Web", false, false));
			}
			if (this.propertiesOfFolders.Count <= 0)
			{
				return null;
			}
			string text = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", this.PropertyBagPartitionName);
			ULS.SendTraceTag(894040U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating PropertyBag feature manifest file '{0}'", new object[] { text });
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text), text))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
				{
					this.WritePropertyElementBag(scopedXmlWriter.Value);
				}
			}
			string text2 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", this.PropertyBagPartitionName);
			ULS.SendTraceTag(894041U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating Property Bag feature file '{0}'", new object[] { text2 });
			using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text2), text2))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
				{
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, featureId);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "PropertyBag feature of exported web template \"" + this.web.Title + "\"");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, true);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, true);
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text));
						}
						using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementFile", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, string.Format(CultureInfo.InvariantCulture, "resources\\resources.{0}.resx", new object[] { this.web.UICulture.Name }));
						}
					}
				}
			}
			this.GenerateEmptyFeatureResxFile(this.PropertyBagPartitionName);
			ULS.SendTraceTag(894042U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} property bags into partition \"{1}\".", new object[]
			{
				this.propertiesOfFolders.Count,
				this.PropertyBagPartitionName
			});
			return text2;
		}

		// Token: 0x0600B7BB RID: 47035 RVA: 0x004A66E8 File Offset: 0x004A48E8
		private bool IsUnderAnExcludeFolder(string url)
		{
			url = SPUtility.ConcatUrls(url, string.Empty);
			return this.ExcludeFolders.Any<string>((string excludeFolderUrl) => url.StartsWith(excludeFolderUrl, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x0600B7BC RID: 47036 RVA: 0x004A6730 File Offset: 0x004A4930
		private void WritePropertyElementBag(XmlWriter writer)
		{
			foreach (KeyValuePair<string, SPSolutionExporter.ExportPropertyBag> keyValuePair in this.propertiesOfFolders)
			{
				SPSolutionExporter.ExportPropertyBag value = keyValuePair.Value;
				if (keyValuePair.Key == null || !this.IsUnderAnExcludeFolder(keyValuePair.Key))
				{
					using (new ScopedXmlWriterElement(writer, "", "PropertyBag", "http://schemas.microsoft.com/sharepoint/"))
					{
						if (keyValuePair.Key != null)
						{
							SPSolutionExporter.WriteXmlAttribute(writer, string.Empty, "Url", null, keyValuePair.Key);
						}
						SPSolutionExporter.WriteXmlAttribute(writer, string.Empty, "ParentType", null, value.ParentType);
						if (value.IncludeItem)
						{
							SPSolutionExporter.WriteXmlAttribute(writer, string.Empty, "ItemIndex", null, value.ListItemIndex);
						}
						SPSolutionExporter.WriteXmlAttribute(writer, null, "RootWebOnly", null, value.IsRootWebOnly);
						if (value.ParentType.Equals("File", StringComparison.OrdinalIgnoreCase))
						{
							SPSolutionExporter.WriteXmlAttribute(writer, string.Empty, "HyperlinkBaseUrl", null, this.web.Url);
						}
						SPSolutionExporter.WriteXmlAttribute(writer, string.Empty, "AlwaysCreateFolder", null, true);
						foreach (KeyValuePair<string, object> keyValuePair2 in this.propertiesOfFolders[keyValuePair.Key])
						{
							using (new ScopedXmlWriterElement(writer, "", "Property", "http://schemas.microsoft.com/sharepoint/"))
							{
								SPSolutionExporter.WriteXmlAttribute(writer, string.Empty, "Name", null, keyValuePair2.Key);
								SPSolutionExporter.WriteXmlAttribute(writer, string.Empty, "Value", null, keyValuePair2.Value);
								SPSolutionExporter.WriteXmlAttribute(writer, string.Empty, "Type", null, this.GetPropertyType(keyValuePair2.Value.GetType()));
							}
						}
					}
				}
			}
		}

		// Token: 0x0600B7BD RID: 47037 RVA: 0x004A6990 File Offset: 0x004A4B90
		private string GetPropertyType(Type propertyType)
		{
			if (propertyType.Equals(typeof(int)))
			{
				return "int";
			}
			if (propertyType.Equals(typeof(DateTime)))
			{
				return "DateTime";
			}
			if (propertyType.Equals(typeof(string)))
			{
				return "string";
			}
			return null;
		}

		// Token: 0x0600B7BE RID: 47038 RVA: 0x004A69E8 File Offset: 0x004A4BE8
		private List<Guid> SiteTemplateExportDocElemAndAttrs(Guid[] featureGuids, string[] comments, ScopedXmlWriter scopedSiteDefinitionWriter)
		{
			List<Guid> list;
			using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Project", "http://schemas.microsoft.com/sharepoint/"))
			{
				SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Title", null, this.solutionTitle);
				SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedSiteDefinitionWriter.Value, string.Empty, "Description", null, this.solutionDescription, string.Empty);
				SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedSiteDefinitionWriter.Value, string.Empty, "AlternateCSS", null, this.web.AlternateCssUrl, string.Empty);
				SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Revision", null, "0");
				SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "EnableMinimalDownload", null, this.web.EnableMinimalDownload ? "TRUE" : "FALSE");
				SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "UIVersion", null, this.web.UIVersion);
				SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "SiteLogoUrl", null, this.web.SiteLogoUrl);
				SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "SiteLogoDescription", null, this.web.SiteLogoDescription);
				this.WriteNavBarsIntoOnet(scopedSiteDefinitionWriter.Value);
				using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Configurations", "http://schemas.microsoft.com/sharepoint/"))
				{
					using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Configuration", "http://schemas.microsoft.com/sharepoint/"))
					{
						SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "ID", null, this.web.Configuration);
						SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Name", null, "Default");
						string text = ((this.web.Site.CompatibilityLevel < 15) ? "_catalogs/masterpage/v4.master" : "_catalogs/masterpage/seattle.master");
						string partialRelativeUrl = SPSolutionExporter.GetPartialRelativeUrl(this.web.ServerRelativeUrl, this.web.MasterUrl);
						SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "MasterUrl", null, partialRelativeUrl ?? text);
						if (!string.IsNullOrEmpty(this.web.CustomMasterUrl))
						{
							string partialRelativeUrl2 = SPSolutionExporter.GetPartialRelativeUrl(this.web.ServerRelativeUrl, this.web.CustomMasterUrl);
							SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "CustomMasterUrl", null, partialRelativeUrl2);
						}
						if (string.IsNullOrEmpty(this.web.ThemedCssFolderUrl))
						{
							scopedSiteDefinitionWriter.Value.WriteAttributeString(string.Empty, "ThemedCssFolderUrl", null, null);
						}
						else
						{
							SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "ThemedCssFolderUrl", null, this.ThemeAppliedInWeb);
						}
						Dictionary<Guid, SPFeature> dictionary = new Dictionary<Guid, SPFeature>(this.web.Site.Features.Count);
						Hashtable hashtable = new Hashtable();
						foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)this.web.Site.Features))
						{
							dictionary.Add(spfeature.DefinitionId, spfeature);
							hashtable.Add(spfeature.DefinitionId, false);
						}
						this.AddSiteFeatures(dictionary, hashtable, scopedSiteDefinitionWriter);
						this.AddWebFeatures(scopedSiteDefinitionWriter, dictionary, comments, featureGuids, out list);
					}
				}
			}
			return list;
		}

		// Token: 0x0600B7BF RID: 47039 RVA: 0x004A6DBC File Offset: 0x004A4FBC
		private SPSolutionExporter.SiteTemplateExportSummaryInfo ExportSiteDefinition(Guid[] featureGuids, string[] comments)
		{
			SPSolutionExporter.SiteTemplateExportSummaryInfo siteTemplateExportSummaryInfo = new SPSolutionExporter.SiteTemplateExportSummaryInfo();
			string text = SPSolutionExporter.PathCombine(this.solutionName, "ONet.xml");
			string text2 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath(text, this.SiteDefinitionPartitionName);
			ULS.SendTraceTag(894043U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating site definition file '{0}'", new object[] { text2 });
			List<Guid> list;
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text2), text2))
			{
				list = this.SiteTemplateExportDocElemAndAttrs(featureGuids, comments, scopedXmlWriter);
			}
			string text3 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", this.SiteDefinitionPartitionName);
			ULS.SendTraceTag(894044U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating site template feature manifest file '{0}'", new object[] { text3 });
			using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text3), text3))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "WebTemplate", "http://schemas.microsoft.com/sharepoint/"))
					{
						SPRegionalSettings regionalSettings = this.web.RegionalSettings;
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "AdjustHijriDays", null, regionalSettings.AdjustHijriDays);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "AlternateCssUrl", null, this.web.AlternateCssUrl);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "AlternateHeader", null, this.web.AlternateHeader);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "BaseTemplateID", null, this.web.WebTemplateId);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "BaseTemplateName", null, this.web.WebTemplate);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "BaseConfigurationID", null, this.web.Configuration);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "CalendarType", null, regionalSettings.CalendarType);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Collation", null, regionalSettings.Collation);
						SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter2.Value, string.Empty, "CommentsOnSitePagesDisabled", null, this.web.CommentsOnSitePagesDisabled, false);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "ContainsDefaultLists", null, true);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "CustomizedCssFiles", null, this.web.BuildCustomizedCssFileListForExport());
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "CustomJSUrl", null, this.web.CustomJSUrl);
						SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter2.Value, string.Empty, "Description", null, this.solutionDescription, string.Empty);
						SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter2.Value, string.Empty, "DesignPackageId", null, this.web.DesignPackageId, Guid.Empty);
						if (!SPKillSwitch.IsActivated(new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B"), "6/23/2017", "SupportsWebFlags2"))
						{
							SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter2.Value, string.Empty, "HorizontalQuickLaunch", null, this.web.HorizontalQuickLaunch, false);
						}
						if (!SPKillSwitch.IsActivated(SPWeb.HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension"))
						{
							SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter2.Value, string.Empty, "HasPendingWebTemplateExtension", null, this.web.HasPendingWebTemplateExtension, false);
						}
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "DisableAppViews", null, this.web.InternalDisableAppViews);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "DisableFlows", null, this.web.InternalDisableFlows);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "ExcludeFromOfflineClient", null, this.web.ExcludeFromOfflineClient);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Locale", null, regionalSettings.LocaleId);
						SPSolutionExporter.WriteXmlAttributeIfNotDefault(scopedXmlWriter2.Value, string.Empty, "Name", null, this.solutionName, string.Empty);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "ParserEnabled", null, this.web.ParserEnabled);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "PortalName", null, this.web.Site.PortalName);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "PortalUrl", null, this.web.Site.PortalUrl);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "PresenceEnabled", null, this.web.PresenceEnabled);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "ProductVersion", null, 16);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "QuickLaunchEnabled", null, this.web.QuickLaunchEnabled);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "HideSiteContentsLink", null, this.web.HideSiteContentsLink);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "EnableMinimalDownload", null, this.web.EnableMinimalDownload);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Subweb", null, !this.web.IsRootWeb);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "SyndicationEnabled", null, this.web.SyndicationEnabled);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Time24", null, regionalSettings.Time24);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "TimeZone", null, regionalSettings.TimeZone.ID);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, this.solutionTitle);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "TreeViewEnabled", null, this.web.TreeViewEnabled);
						SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "UIVersionConfigurationEnabled", null, this.web.UIVersionConfigurationEnabled);
					}
				}
			}
			string text4 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", this.SiteDefinitionPartitionName);
			siteTemplateExportSummaryInfo.FeatureFileRelativePath = text4;
			ULS.SendTraceTag(894045U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating site definition feature file '{0}'", new object[] { text4 });
			using (ScopedXmlWriter scopedXmlWriter3 = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text4), text4))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter3.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
				{
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter3.Value, string.Empty, "Id", null, siteTemplateExportSummaryInfo.FeatureId);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter3.Value, string.Empty, "Title", null, "Web Template feature of exported web template " + this.web.Title);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter3.Value, string.Empty, "Version", null, "1.0.0.0");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter3.Value, string.Empty, "Scope", null, "Site");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter3.Value, string.Empty, "Hidden", null, false);
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter3.Value, string.Empty, "RequireResources", null, true);
					if (list != null && list.Count > 0)
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter3.Value, string.Empty, "ActivationDependencies", null))
						{
							foreach (Guid guid in list)
							{
								using (new ScopedXmlWriterElement(scopedXmlWriter3.Value, string.Empty, "ActivationDependency", null))
								{
									SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter3.Value, string.Empty, "FeatureId", null, guid);
								}
							}
						}
					}
					using (new ScopedXmlWriterElement(scopedXmlWriter3.Value, string.Empty, "ElementManifests", null))
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter3.Value, string.Empty, "ElementManifest", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter3.Value, string.Empty, "Location", null, Path.GetFileName(text3));
						}
						using (new ScopedXmlWriterElement(scopedXmlWriter3.Value, string.Empty, "ElementFile", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter3.Value, string.Empty, "Location", null, "resources\\" + string.Format(CultureInfo.InvariantCulture, "resources.{0}.resx", new object[] { this.web.UICulture.Name }));
						}
						using (new ScopedXmlWriterElement(scopedXmlWriter3.Value, string.Empty, "ElementFile", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter3.Value, string.Empty, "Location", null, text);
						}
					}
					using (new ScopedXmlWriterElement(scopedXmlWriter3.Value, "", "Properties", "http://schemas.microsoft.com/sharepoint/"))
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter3.Value, "", "Property", "http://schemas.microsoft.com/sharepoint/"))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter3.Value, string.Empty, "Key", null, "GeneratedBySaveAsTemplate");
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter3.Value, string.Empty, "Value", null, "1");
						}
					}
				}
			}
			this.GenerateEmptyFeatureResxFile(this.SiteDefinitionPartitionName);
			return siteTemplateExportSummaryInfo;
		}

		// Token: 0x0600B7C0 RID: 47040 RVA: 0x004A7988 File Offset: 0x004A5B88
		internal static bool ContainsGeneratedBySaveAsTemplateProperty(SPFeature feature)
		{
			bool flag = false;
			SPFeaturePropertyCollection properties = feature.Properties;
			if (properties != null && properties.Count > 0)
			{
				SPFeatureProperty spfeatureProperty = properties["GeneratedBySaveAsTemplate"];
				if (spfeatureProperty != null && spfeatureProperty.Name == "GeneratedBySaveAsTemplate" && spfeatureProperty.Value == "1")
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600B7C1 RID: 47041 RVA: 0x004A79E0 File Offset: 0x004A5BE0
		private void AddWebFeatures(ScopedXmlWriter scopedSiteDefinitionWriter, Dictionary<Guid, SPFeature> siteFeaturesToExport, string[] comments, Guid[] featureGuids, out List<Guid> siteFeaturesDependencies)
		{
			int num = 0;
			siteFeaturesDependencies = new List<Guid>();
			using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "WebFeatures", "http://schemas.microsoft.com/sharepoint/"))
			{
				Dictionary<Guid, SPFeature> dictionary = new Dictionary<Guid, SPFeature>(this.web.Features.Count);
				this.BuildExportWebFeature(dictionary);
				if (this.activationDependencies == null)
				{
					this.activationDependencies = new SortedList<string, string>();
				}
				siteFeaturesDependencies = new List<Guid>();
				foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)this.web.Features))
				{
					if (spfeature.Definition != null)
					{
						if (!Guid.Empty.Equals(spfeature.SolutionId) && !this.activationDependencies.ContainsKey(spfeature.SolutionId.ToString()))
						{
							SPFeaturePropertyCollection properties = spfeature.Properties;
							if (properties != null && properties.Count > 0)
							{
								SPFeatureProperty spfeatureProperty = properties["GeneratedBySaveAsTemplate"];
								if (spfeatureProperty != null && spfeatureProperty.Name == "GeneratedBySaveAsTemplate" && spfeatureProperty.Value == "1")
								{
									continue;
								}
							}
							this.AddActivationDependencies(spfeature.SolutionId);
						}
						foreach (object obj in spfeature.Definition.ActivationDependencies)
						{
							SPFeatureDependency spfeatureDependency = (SPFeatureDependency)obj;
							if (siteFeaturesToExport.ContainsKey(spfeatureDependency.FeatureId))
							{
								siteFeaturesDependencies.Add(spfeatureDependency.FeatureId);
							}
						}
					}
				}
				foreach (KeyValuePair<Guid, SPFeature> keyValuePair in dictionary)
				{
					SPFeature value = keyValuePair.Value;
					if (value.Definition != null)
					{
						scopedSiteDefinitionWriter.Value.WriteComment(string.Format(CultureInfo.InvariantCulture, "{0} Feature", new object[] { value.Definition.DisplayName }));
						using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "ID", null, value.Definition.Id);
							SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Name", null, value.Definition.Name);
							SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "SourceVersion", null, value.Version.ToString());
							SPFeaturePropertyCollection properties2 = value.Properties;
							if (properties2 != null && properties2.Count > 0)
							{
								using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Properties", "http://schemas.microsoft.com/sharepoint/"))
								{
									foreach (object obj2 in properties2)
									{
										SPFeatureProperty spfeatureProperty2 = (SPFeatureProperty)obj2;
										using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Property", "http://schemas.microsoft.com/sharepoint/"))
										{
											SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Key", null, spfeatureProperty2.Name);
											SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Value", null, spfeatureProperty2.Value);
										}
									}
								}
							}
							num++;
						}
					}
				}
				int num2 = 0;
				foreach (Guid guid in featureGuids)
				{
					if (guid != Guid.Empty)
					{
						scopedSiteDefinitionWriter.Value.WriteComment(comments[num2]);
						using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "ID", null, guid);
							SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Name", null, comments[num2]);
							using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Properties", "http://schemas.microsoft.com/sharepoint/"))
							{
								using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Property", "http://schemas.microsoft.com/sharepoint/"))
								{
									SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Key", null, "GeneratedBySaveAsTemplate");
									SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Value", null, "1");
								}
							}
						}
					}
					num2++;
				}
			}
		}

		// Token: 0x0600B7C2 RID: 47042 RVA: 0x004A7FE0 File Offset: 0x004A61E0
		private void BuildExportWebFeature(Dictionary<Guid, SPFeature> featuresToExport)
		{
			foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)this.web.Features))
			{
				SPFeaturePropertyCollection properties = spfeature.Properties;
				if (properties != null && properties.Count > 0)
				{
					SPFeatureProperty spfeatureProperty = properties["GeneratedBySaveAsTemplate"];
					if (spfeatureProperty != null && spfeatureProperty.Name == "GeneratedBySaveAsTemplate" && spfeatureProperty.Value == "1")
					{
						continue;
					}
				}
				featuresToExport.Add(spfeature.DefinitionId, spfeature);
			}
		}

		// Token: 0x0600B7C3 RID: 47043 RVA: 0x004A8080 File Offset: 0x004A6280
		private Dictionary<Guid, SPFeature> BuildSiteFeatures(Dictionary<Guid, SPFeature> siteFeatures, Hashtable visitedSiteFeatures)
		{
			Dictionary<Guid, SPFeature> dictionary = new Dictionary<Guid, SPFeature>();
			int i = siteFeatures.Count;
			while (i > 0)
			{
				bool flag = false;
				IEnumerator enumerator = siteFeatures.Values.GetEnumerator();
				enumerator.MoveNext();
				SPFeature spfeature = enumerator.Current as SPFeature;
				if (spfeature.Definition == null)
				{
					siteFeatures.Remove(spfeature.DefinitionId);
					i--;
				}
				else
				{
					SPFeature spfeature2 = spfeature;
					SPFeature spfeature3 = spfeature;
					while (spfeature2 != null && spfeature2.Definition.ActivationDependencies.Count > 0)
					{
						bool flag2 = false;
						if (!dictionary.ContainsKey(spfeature2.DefinitionId))
						{
							if (!(bool)visitedSiteFeatures[spfeature2.DefinitionId])
							{
								visitedSiteFeatures[spfeature2.DefinitionId] = true;
								spfeature3 = spfeature2;
								spfeature2 = this.web.Site.Features[(spfeature2.Definition.ActivationDependencies.ItemAtIndex(0) as SPFeatureDependency).FeatureId];
							}
							else
							{
								int j = 0;
								int count = spfeature2.Definition.ActivationDependencies.Count;
								SPFeatureDependencyCollection spfeatureDependencyCollection = spfeature2.Definition.ActivationDependencies;
								while (j < count)
								{
									spfeature2 = this.web.Site.Features[(spfeatureDependencyCollection.ItemAtIndex(j) as SPFeatureDependency).FeatureId];
									if (dictionary.ContainsKey(spfeature2.DefinitionId))
									{
										int indexOfItemInDict = this.GetIndexOfItemInDict(dictionary, spfeature2.DefinitionId);
										int indexOfItemInDict2 = this.GetIndexOfItemInDict(dictionary, (spfeature3.Definition.ActivationDependencies.ItemAtIndex(0) as SPFeatureDependency).FeatureId);
										if (indexOfItemInDict != -1 && indexOfItemInDict2 != -1 && indexOfItemInDict < indexOfItemInDict2)
										{
											this.ReIndexDictionary(ref dictionary, spfeature2.DefinitionId, indexOfItemInDict);
										}
										j++;
									}
									else
									{
										if (!dictionary.ContainsKey(spfeature2.DefinitionId))
										{
											flag2 = true;
											break;
										}
										j++;
									}
								}
								if (!flag2)
								{
									if (!dictionary.ContainsKey(spfeature2.DefinitionId))
									{
										dictionary.Add(spfeature2.DefinitionId, spfeature2);
										siteFeatures.Remove(spfeature2.DefinitionId);
										i--;
										break;
									}
									if (j == spfeature3.Definition.ActivationDependencies.Count)
									{
										spfeature2 = spfeature3;
										break;
									}
								}
							}
						}
						else
						{
							bool flag3 = false;
							foreach (object obj in spfeature3.Definition.ActivationDependencies)
							{
								SPFeatureDependency spfeatureDependency = (SPFeatureDependency)obj;
								if (!dictionary.ContainsKey(spfeatureDependency.FeatureId))
								{
									spfeature2 = this.web.Site.Features[spfeatureDependency.FeatureId];
									flag3 = true;
									break;
								}
							}
							if (!flag3)
							{
								dictionary.Add(spfeature3.DefinitionId, spfeature3);
								siteFeatures.Remove(spfeature3.DefinitionId);
								i--;
								break;
							}
						}
					}
					if (spfeature2 == null)
					{
						siteFeatures.Remove(spfeature.DefinitionId);
						i--;
					}
					else
					{
						if (!dictionary.ContainsKey(spfeature2.DefinitionId))
						{
							dictionary.Add(spfeature2.DefinitionId, spfeature2);
							siteFeatures.Remove(spfeature2.DefinitionId);
							i--;
						}
						else if (spfeature3.Definition.ActivationDependencies.Count == 1)
						{
							dictionary.Add(spfeature3.DefinitionId, spfeature3);
							siteFeatures.Remove(spfeature3.DefinitionId);
							i--;
						}
						else
						{
							flag = true;
						}
						Hashtable hashtable = new Hashtable();
						foreach (object obj2 in visitedSiteFeatures.Keys)
						{
							Guid guid = (Guid)obj2;
							if (flag && guid == spfeature3.DefinitionId && !hashtable.Contains(guid))
							{
								hashtable.Add(guid, true);
							}
							if (!dictionary.ContainsKey(guid))
							{
								if (!hashtable.Contains(guid))
								{
									hashtable.Add(guid, false);
								}
							}
							else if (!hashtable.Contains(guid))
							{
								hashtable.Add(guid, true);
							}
						}
						visitedSiteFeatures = hashtable;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0600B7C4 RID: 47044 RVA: 0x004A84F8 File Offset: 0x004A66F8
		private void ReIndexDictionary(ref Dictionary<Guid, SPFeature> exportedSiteFeatures, Guid keyValue, int myItemIndex)
		{
			if (!exportedSiteFeatures.ContainsKey(keyValue))
			{
				return;
			}
			SPFeature spfeature = exportedSiteFeatures[keyValue];
			SortedList<int, Guid> featureDependees = this.GetFeatureDependees(myItemIndex, exportedSiteFeatures, keyValue);
			Dictionary<Guid, SPFeature> dictionary = new Dictionary<Guid, SPFeature>();
			Dictionary<Guid, SPFeature> dictionary2 = new Dictionary<Guid, SPFeature>();
			dictionary2.Add(keyValue, exportedSiteFeatures[keyValue]);
			exportedSiteFeatures.Remove(keyValue);
			foreach (int num in featureDependees.Keys)
			{
				dictionary2.Add(featureDependees[num], this.web.Site.Features[featureDependees[num]]);
				exportedSiteFeatures.Remove(featureDependees[num]);
			}
			SPFeaturePropertyCollection properties = spfeature.Properties;
			foreach (object obj in properties)
			{
				SPFeatureProperty spfeatureProperty = (SPFeatureProperty)obj;
				string text = spfeatureProperty.Value.Trim().ToLowerInvariant();
				if (spfeatureProperty.Name.Trim() == "DeclarativeWorkflowFeatures")
				{
					using (Dictionary<Guid, SPFeature>.KeyCollection.Enumerator enumerator3 = exportedSiteFeatures.Keys.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							Guid guid = enumerator3.Current;
							if (guid.ToString().ToLowerInvariant().StartsWith(text, StringComparison.Ordinal))
							{
								SPFeature spfeature2 = this.web.Site.Features[guid];
								if (spfeature2 != null)
								{
									dictionary2.Add(guid, spfeature2);
									exportedSiteFeatures.Remove(guid);
									break;
								}
								break;
							}
						}
						break;
					}
				}
			}
			foreach (Guid guid2 in exportedSiteFeatures.Keys)
			{
				dictionary.Add(guid2, exportedSiteFeatures[guid2]);
			}
			foreach (Guid guid3 in dictionary2.Keys)
			{
				dictionary.Add(guid3, dictionary2[guid3]);
			}
			exportedSiteFeatures = dictionary;
		}

		// Token: 0x0600B7C5 RID: 47045 RVA: 0x004A8770 File Offset: 0x004A6970
		private int GetIndexOfItemInDict(Dictionary<Guid, SPFeature> exportedSiteFeatures, Guid keyValue)
		{
			int num = 0;
			foreach (Guid guid in exportedSiteFeatures.Keys)
			{
				if (guid == keyValue)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x0600B7C6 RID: 47046 RVA: 0x004A87D4 File Offset: 0x004A69D4
		private void AddSiteFeatures(Dictionary<Guid, SPFeature> siteFeaturesToExport, Hashtable visitedSiteFeatures, ScopedXmlWriter scopedSiteDefinitionWriter)
		{
			Dictionary<Guid, SPFeature> dictionary = siteFeaturesToExport;
			if (!this.web.IsRootWeb)
			{
				try
				{
					dictionary = this.BuildSiteFeatures(siteFeaturesToExport, visitedSiteFeatures);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(894046U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.High, "Error in BuildSiteFeatures:", new object[] { ex.ToString() });
				}
			}
			SPFeature spfeature = null;
			using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "SiteFeatures", "http://schemas.microsoft.com/sharepoint/"))
			{
				foreach (KeyValuePair<Guid, SPFeature> keyValuePair in dictionary)
				{
					SPFeature value = keyValuePair.Value;
					if (value.Definition != null)
					{
						SPFeaturePropertyCollection properties = value.Properties;
						if (properties != null && properties.Count > 0)
						{
							SPFeatureProperty spfeatureProperty = properties["GeneratedBySaveAsTemplate"];
							if (spfeatureProperty != null && spfeatureProperty.Name == "GeneratedBySaveAsTemplate" && spfeatureProperty.Value == "1")
							{
								continue;
							}
							if (properties["DeclarativeWorkflows"] != null)
							{
								spfeature = value;
								continue;
							}
						}
						if (this.activationDependencies == null)
						{
							this.activationDependencies = new SortedList<string, string>();
						}
						if (!Guid.Empty.Equals(value.SolutionId) && !this.activationDependencies.ContainsKey(value.SolutionId.ToString()))
						{
							this.AddActivationDependencies(value.SolutionId);
						}
						scopedSiteDefinitionWriter.Value.WriteComment(string.Format(CultureInfo.InvariantCulture, "{0} Feature", new object[] { value.Definition.DisplayName }));
						using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "ID", null, value.Definition.Id);
							SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Name", null, value.Definition.Name);
							if (this.web.IsRootWeb)
							{
								SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "SourceVersion", null, value.Version.ToString());
							}
							SPFeaturePropertyCollection spfeaturePropertyCollection = value.Properties;
							if (spfeaturePropertyCollection != null && spfeaturePropertyCollection.Count > 0)
							{
								using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Properties", "http://schemas.microsoft.com/sharepoint/"))
								{
									foreach (object obj in spfeaturePropertyCollection)
									{
										SPFeatureProperty spfeatureProperty2 = (SPFeatureProperty)obj;
										using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Property", "http://schemas.microsoft.com/sharepoint/"))
										{
											SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Key", null, spfeatureProperty2.Name);
											SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Value", null, spfeatureProperty2.Value);
										}
									}
								}
							}
						}
					}
				}
				if (spfeature != null)
				{
					using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
					{
						SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "ID", null, spfeature.Definition.Id);
						SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Name", null, spfeature.Definition.Name);
						if (this.web.IsRootWeb)
						{
							SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "SourceVersion", null, spfeature.Version.ToString());
						}
						SPFeaturePropertyCollection spfeaturePropertyCollection = spfeature.Properties;
						if (spfeaturePropertyCollection != null && spfeaturePropertyCollection.Count > 0)
						{
							using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Properties", "http://schemas.microsoft.com/sharepoint/"))
							{
								foreach (object obj2 in spfeaturePropertyCollection)
								{
									SPFeatureProperty spfeatureProperty3 = (SPFeatureProperty)obj2;
									using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Property", "http://schemas.microsoft.com/sharepoint/"))
									{
										SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Key", null, spfeatureProperty3.Name);
										SPSolutionExporter.WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Value", null, spfeatureProperty3.Value);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600B7C7 RID: 47047 RVA: 0x004A8DB4 File Offset: 0x004A6FB4
		private SortedList<int, Guid> GetFeatureDependees(int myIndex, Dictionary<Guid, SPFeature> exportedSiteFeature, Guid myKey)
		{
			Guid[] array = new Guid[exportedSiteFeature.Keys.Count];
			SortedList<int, Guid> sortedList = new SortedList<int, Guid>();
			exportedSiteFeature.Keys.CopyTo(array, 0);
			for (int i = myIndex + 1; i < array.Length; i++)
			{
				SPFeature spfeature = this.web.Site.Features[array[i]];
				foreach (object obj in spfeature.Definition.ActivationDependencies)
				{
					SPFeatureDependency spfeatureDependency = (SPFeatureDependency)obj;
					if (spfeatureDependency.FeatureId == myKey)
					{
						int indexOfItemInDict = this.GetIndexOfItemInDict(exportedSiteFeature, spfeature.Definition.Id);
						if (indexOfItemInDict != -1)
						{
							sortedList.Add(indexOfItemInDict, spfeature.Definition.Id);
						}
					}
				}
			}
			return sortedList;
		}

		// Token: 0x0600B7C8 RID: 47048 RVA: 0x004A8EAC File Offset: 0x004A70AC
		private void AddActivationDependencies(Guid guidSolution)
		{
			if (Guid.Empty.Equals(guidSolution))
			{
				ULS.SendTraceTag(894047U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Error in parsing the SolutionId '{0}'", new object[] { guidSolution.ToString() });
			}
			SPUserSolution spuserSolution = this.web.Site.Solutions[guidSolution];
			if (spuserSolution != null)
			{
				this.activationDependencies.Add(guidSolution.ToString(), spuserSolution.Name);
				return;
			}
			SPSolution spsolution = SPFarm.Local.Solutions[guidSolution];
			if (spsolution != null)
			{
				this.activationDependencies.Add(guidSolution.ToString(), spsolution.Name);
				return;
			}
			this.activationDependencies.Add(guidSolution.ToString(), string.Empty);
		}

		// Token: 0x0600B7C9 RID: 47049 RVA: 0x004A8F88 File Offset: 0x004A7188
		private void WriteNavBarsIntoOnet(XmlWriter xmlWriter)
		{
			using (new ScopedXmlWriterElement(xmlWriter, "", "NavBars", "http://schemas.microsoft.com/sharepoint/"))
			{
				SPNavigationNode nodeById = this.web.Navigation.GetNodeById(1002);
				if (nodeById != null)
				{
					this.WriteNavBarIntoOnet(xmlWriter, nodeById.Children, nodeById.Title, nodeById.Id.ToString(CultureInfo.InvariantCulture), nodeById.Url, this.web.Url, nodeById.Id > 1000 && nodeById.Id < 2001);
				}
				foreach (object obj in this.web.Navigation.QuickLaunch)
				{
					SPNavigationNode spnavigationNode = (SPNavigationNode)obj;
					this.WriteNavBarIntoOnet(xmlWriter, spnavigationNode.Children, spnavigationNode.Title, spnavigationNode.Id.ToString(CultureInfo.InvariantCulture), spnavigationNode.Url, this.web.Url, spnavigationNode.Id > 1000 && spnavigationNode.Id < 2001);
				}
			}
		}

		// Token: 0x0600B7CA RID: 47050 RVA: 0x004A90F4 File Offset: 0x004A72F4
		private void WriteNavBarIntoOnet(XmlWriter xmlWriter, SPNavigationNodeCollection navigationNodes, string name, string id, string url, string webUrl, bool bReservedId)
		{
			Verify.ArgumentNotNullTag(894048U, ULSCat.msoulscat_WSS_SolutionExporter, xmlWriter, "xmlWriter");
			Verify.ArgumentNotNullTag(894049U, ULSCat.msoulscat_WSS_SolutionExporter, navigationNodes, "navigationNodes");
			using (new ScopedXmlWriterElement(xmlWriter, "", "NavBar", "http://schemas.microsoft.com/sharepoint/"))
			{
				SPSolutionExporter.WriteXmlAttribute(xmlWriter, string.Empty, "Name", null, name);
				string text = string.Empty;
				if (!string.IsNullOrEmpty(url))
				{
					text = SPSolutionExporter.GetWebRelativeUrl(webUrl, url, false);
				}
				if (SPWOPIHost.IsWopiFrameOrDurableLinkUrl(text) && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SolutionExporterWOPIFrameFix, SPContext.Current, this.web))
				{
					string wopiSourceDocumentFromQuery = SPWOPIHost.GetWopiSourceDocumentFromQuery(text);
					if (!string.IsNullOrEmpty(wopiSourceDocumentFromQuery))
					{
						string text2 = SPHttpUtility.UrlKeyValueDecode(wopiSourceDocumentFromQuery);
						string text3 = text2;
						string text4 = null;
						string text5 = null;
						if (text2.StartsWith("w", StringComparison.OrdinalIgnoreCase))
						{
							text4 = "&Web=1";
						}
						else if (text2.StartsWith("{", StringComparison.InvariantCulture))
						{
							text5 = text2;
						}
						if (!string.IsNullOrEmpty(text5))
						{
							Guid guid;
							if (Guid.TryParse(text5, out guid))
							{
								string serverRelativeUrlFromUniqueId = this.web.GetServerRelativeUrlFromUniqueId(guid);
								if (!string.IsNullOrEmpty(serverRelativeUrlFromUniqueId))
								{
									text3 = SPSolutionExporter.GetWebRelativeUrl(webUrl, serverRelativeUrlFromUniqueId, false);
								}
							}
						}
						else
						{
							text3 = SPSolutionExporter.GetWebRelativeUrl(webUrl, text2, false);
						}
						int num = text.IndexOf("?", StringComparison.InvariantCulture);
						if (text3 != null && string.IsNullOrEmpty(text4))
						{
							if (text3.StartsWith("/", StringComparison.InvariantCulture))
							{
								text3 = text3.Substring(1);
							}
							text4 = SPHttpUtility.UrlKeyValueEncode(text3);
						}
						if (text4 != null && !wopiSourceDocumentFromQuery.Equals(text4, StringComparison.OrdinalIgnoreCase))
						{
							text = text.Substring(0, num) + text.Substring(num).Replace(wopiSourceDocumentFromQuery, text4);
						}
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					text = url;
				}
				else if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(1, text.Length - 1);
				}
				SPSolutionExporter.WriteXmlAttribute(xmlWriter, string.Empty, "Url", null, text);
				if (bReservedId)
				{
					SPSolutionExporter.WriteXmlAttribute(xmlWriter, string.Empty, "ID", null, id);
				}
				if (!id.Equals("1026"))
				{
					foreach (object obj in navigationNodes)
					{
						SPNavigationNode spnavigationNode = (SPNavigationNode)obj;
						using (new ScopedXmlWriterElement(xmlWriter, "", spnavigationNode.IsExternal ? "NavBarLink" : "NavBarPage", "http://schemas.microsoft.com/sharepoint/"))
						{
							SPSolutionExporter.WriteXmlAttribute(xmlWriter, string.Empty, "Name", null, spnavigationNode.Title);
							string text6 = string.Empty;
							if (!string.IsNullOrEmpty(spnavigationNode.Url))
							{
								text6 = SPSolutionExporter.GetWebRelativeUrl(webUrl, spnavigationNode.Url, false);
							}
							if (string.IsNullOrEmpty(text6) && !string.IsNullOrEmpty(spnavigationNode.Url))
							{
								if (spnavigationNode.Url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || spnavigationNode.Url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
								{
									text6 = spnavigationNode.Url;
								}
							}
							else if (text6.StartsWith("/", StringComparison.OrdinalIgnoreCase))
							{
								text6 = text6.Substring(1, text6.Length - 1);
							}
							if (text6 == null)
							{
								text6 = spnavigationNode.Url;
							}
							if (spnavigationNode.IsExternal)
							{
								SPSolutionExporter.WriteXmlAttribute(xmlWriter, string.Empty, "ID", null, spnavigationNode.Id);
							}
							else if (spnavigationNode.Id <= 2000)
							{
								SPSolutionExporter.WriteXmlAttribute(xmlWriter, string.Empty, "ID", null, spnavigationNode.Id);
							}
							SPSolutionExporter.WriteXmlAttribute(xmlWriter, string.Empty, "Url", null, text6);
						}
					}
				}
			}
		}

		// Token: 0x0600B7CB RID: 47051 RVA: 0x004A94DC File Offset: 0x004A76DC
		private SPSolutionExporter.CustomActionExportSummaryInfo ExportUserCustomActions(SPSolutionExporter.ListInstancesExportSummaryInfo exportSummaryInfo)
		{
			if (this.WorkflowExportModeIsEnabled)
			{
				return null;
			}
			Verify.ArgumentNotNullTag(894050U, ULSCat.msoulscat_WSS_SolutionExporter, exportSummaryInfo, "exportSummaryInfo");
			ULS.SendTraceTag(894051U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting UserCuctom Actions for all lists and web.");
			bool flag = true;
			foreach (KeyValuePair<string, SPSolutionExporter.ListExportSummaryInfo> keyValuePair in exportSummaryInfo.ListExportSummaryInfoEntries)
			{
				SPSolutionExporter.ListExportSummaryInfo value = keyValuePair.Value;
				if (!string.IsNullOrEmpty(value.SerializeXml))
				{
					flag = false;
				}
			}
			if (flag && this.web.UserCustomActions.Count <= 0)
			{
				return null;
			}
			SPSolutionExporter.CustomActionExportSummaryInfo customActionExportSummaryInfo = new SPSolutionExporter.CustomActionExportSummaryInfo();
			string text = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", this.CustomActionPartitionName);
			ULS.SendTraceTag(894080U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating user custom actions manifest file '{0}'", new object[] { text });
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text), text))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
				{
					if (!flag)
					{
						foreach (KeyValuePair<string, SPSolutionExporter.ListExportSummaryInfo> keyValuePair2 in exportSummaryInfo.ListExportSummaryInfoEntries)
						{
							SPSolutionExporter.ListExportSummaryInfo value2 = keyValuePair2.Value;
							if (!string.IsNullOrEmpty(value2.SerializeXml))
							{
								SPSolutionExporter.WriteXmlToWriter(scopedXmlWriter.Value, value2.SerializeXml, true, false);
							}
						}
					}
					if (this.web.UserCustomActions.Count > 0)
					{
						SPSolutionExporter.WriteXmlToWriter(scopedXmlWriter.Value, this.web.UserCustomActions.SerializeActionsToXml(this.web.UICulture, false), true, false);
					}
				}
			}
			string text2 = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", this.CustomActionPartitionName);
			customActionExportSummaryInfo.FeatureFileRelativePath = text2;
			ULS.SendTraceTag(894081U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating customaction feature file '{0}'", new object[] { text2 });
			using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(this.CreateXmlWriterInStagingArea(text2), text2))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
				{
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, SPSolutionExporter.FormatValueAsString(customActionExportSummaryInfo.FeatureId));
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "Exported User Custom Actions of web template\"" + this.web.Title + "\"");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Description", null, "Exported User Custom Actions \"" + this.web.Description + "\"");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, SPSolutionExporter.FormatValueAsString(true));
					SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, SPSolutionExporter.FormatValueAsString(true));
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
						{
							SPSolutionExporter.WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text));
						}
					}
				}
			}
			return customActionExportSummaryInfo;
		}

		// Token: 0x0600B7CC RID: 47052 RVA: 0x004A9960 File Offset: 0x004A7B60
		private static bool TryGetListItemFieldValueAsString(SPField field, SPList list, SPListItem listItem, out string value, out Exception exception)
		{
			value = null;
			exception = null;
			try
			{
				object rawValue = listItem.GetRawValue(field);
				if (rawValue == null)
				{
					return false;
				}
				SPFieldType type = field.Type;
				switch (type)
				{
				case SPFieldType.Note:
					if ((field as SPFieldMultiLineText).RichText)
					{
						value = field.GetFieldValueAsHtml(rawValue);
						goto IL_023A;
					}
					value = rawValue.ToString();
					goto IL_023A;
				case SPFieldType.DateTime:
					value = listItem.GetRawValue(field).ToString();
					goto IL_023A;
				case SPFieldType.Counter:
				case SPFieldType.Choice:
				case SPFieldType.Computed:
				case SPFieldType.Threading:
				case SPFieldType.Guid:
				case SPFieldType.GridChoice:
				case SPFieldType.Calculated:
				case SPFieldType.Attachments:
					goto IL_01E1;
				case SPFieldType.Lookup:
				case SPFieldType.File:
				{
					if (string.Compare(field.InternalName, "FSObjType", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(field.InternalName, "FileLeafRef", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(field.InternalName, "FileDirRef", StringComparison.OrdinalIgnoreCase) == 0)
					{
						SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(rawValue.ToString());
						value = spfieldLookupValue.LookupValue;
					}
					else
					{
						value = rawValue.ToString();
					}
					if (list == null || string.Compare(field.InternalName, "FileDirRef", StringComparison.OrdinalIgnoreCase) != 0)
					{
						goto IL_023A;
					}
					string text = list.RootFolder.ServerRelativeUrl.Substring(1);
					string text2 = value;
					if (string.Compare(text, text2, StringComparison.OrdinalIgnoreCase) == 0)
					{
						value = null;
						return false;
					}
					if (!text2.StartsWith(text, StringComparison.OrdinalIgnoreCase))
					{
						goto IL_023A;
					}
					value = text2.Substring(text.Length);
					if (SPUtilityInternal.StsStartsWith(value, "/"))
					{
						value = value.Substring(1);
						goto IL_023A;
					}
					goto IL_023A;
				}
				case SPFieldType.Boolean:
				case SPFieldType.Recurrence:
					break;
				case SPFieldType.Number:
				case SPFieldType.Currency:
				case SPFieldType.MultiChoice:
				case SPFieldType.User:
					value = rawValue.ToString();
					goto IL_023A;
				case SPFieldType.URL:
				{
					SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue(rawValue.ToString());
					value = spfieldUrlValue.ToString();
					goto IL_023A;
				}
				default:
					if (type != SPFieldType.AllDayEvent)
					{
						goto IL_01E1;
					}
					break;
				}
				string text3 = rawValue as string;
				value = ((text3 == "0") ? "FALSE" : "TRUE");
				goto IL_023A;
				IL_01E1:
				RelatedItemsField relatedItemsField = field as RelatedItemsField;
				if (relatedItemsField != null)
				{
					value = relatedItemsField.GetFieldValueForExport(rawValue);
				}
				else if (string.Compare(field.InternalName, "Facilities", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(field.InternalName, "_ModerationStatus", StringComparison.OrdinalIgnoreCase) == 0 || field is SPFieldMultiColumn)
				{
					value = rawValue.ToString();
				}
				else
				{
					value = field.GetFieldValueAsText(rawValue);
				}
				IL_023A:;
			}
			catch (Exception ex)
			{
				value = null;
				exception = ex;
				return false;
			}
			return true;
		}

		// Token: 0x0600B7CD RID: 47053 RVA: 0x004A9C28 File Offset: 0x004A7E28
		private static bool ShouldExportUrl(string url, SPSolutionExporter.UrlComparison comparison)
		{
			if (SPSolutionExporter.s_excludedUrlRoots == null)
			{
				string[] array = SPSolutionExporter.s_excludedUrls.Select<string, string>((string u) => "/" + u).ToArray<string>();
				Interlocked.CompareExchange<string[]>(ref SPSolutionExporter.s_excludedUrlRoots, array, null);
			}
			if (SPSolutionExporter.s_excludedUrlPrefixes == null)
			{
				string[] array2 = SPSolutionExporter.s_excludedUrls.Select<string, string>((string u) => u + "/").ToArray<string>();
				Interlocked.CompareExchange<string[]>(ref SPSolutionExporter.s_excludedUrlPrefixes, array2, null);
			}
			url = url.ToLowerInvariant();
			bool flag = (comparison & SPSolutionExporter.UrlComparison.ExactRoot) == SPSolutionExporter.UrlComparison.ExactRoot;
			bool flag2 = flag && SPSolutionExporter.s_excludedUrlRoots.FirstOrDefault<string>((string u) => url.Equals(u, StringComparison.Ordinal)) != null;
			if (flag2)
			{
				return false;
			}
			bool flag3 = (comparison & SPSolutionExporter.UrlComparison.Exact) == SPSolutionExporter.UrlComparison.Exact;
			bool flag4 = flag3 && SPSolutionExporter.s_excludedUrls.FirstOrDefault<string>((string u) => url.Equals(u, StringComparison.Ordinal)) != null;
			if (flag4)
			{
				return false;
			}
			bool flag5 = (comparison & SPSolutionExporter.UrlComparison.Prefix) == SPSolutionExporter.UrlComparison.Prefix;
			bool flag6 = flag5 && SPSolutionExporter.s_excludedUrlPrefixes.FirstOrDefault<string>((string u) => url.StartsWith(u, StringComparison.Ordinal)) != null;
			return !flag6;
		}

		// Token: 0x0600B7CE RID: 47054 RVA: 0x004A9D74 File Offset: 0x004A7F74
		private static bool ShouldExportFolder(SPFolder folder)
		{
			string[] array = new string[] { "_t", "_w" };
			foreach (string text in array)
			{
				if (string.Compare(Path.GetFileName(folder.Url), text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					ULS.SendTraceTag(894083U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportFolder() is ignoring folder '{0}' because it was a match for folderToSkip='{1}'", new object[] { folder.Url, text });
					return false;
				}
			}
			if (folder.ParentListNoThrow != null && !SPSolutionExporter.ShouldExportList(folder.ParentList))
			{
				ULS.SendTraceTag(894084U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportFolder() is ignoring folder '{0}' because its parent list will not be exported.", new object[] { folder.Url });
				return false;
			}
			ULS.SendTraceTag(894085U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportFolder() is allowing export of folder '{0}'", new object[] { folder.Url });
			return true;
		}

		// Token: 0x0600B7CF RID: 47055 RVA: 0x004A9E6C File Offset: 0x004A806C
		private static bool IsSearchConfigurationList(SPList list)
		{
			if (string.Compare(list.Title, "Search Config List", StringComparison.OrdinalIgnoreCase) == 0)
			{
				ULS.SendTraceTag(1974741U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "IsSearchConfigurationList() is true for list '{0}' ", new object[] { list.Title });
				return true;
			}
			ULS.SendTraceTag(1974742U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "IsSearchConfigurationList() is false for list '{0}'", new object[] { list.Title });
			return false;
		}

		// Token: 0x0600B7D0 RID: 47056 RVA: 0x004A9EE0 File Offset: 0x004A80E0
		private static bool VerifySearchConfigListExists(SPWeb web)
		{
			Guid guid = new Guid("ACB15743-F07B-4C83-8AF3-FFCFDF354965");
			SPFeatureCollection features = web.Features;
			if (features[guid] == null)
			{
				ULS.SendTraceTag(2230039U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Search config list does not exist in the web. Ignoring search settings for export.");
				return false;
			}
			ULS.SendTraceTag(2230040U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Search config list exists in the web at {0}/Lists/SearchConfig. Including search settings during export.", new object[] { web.Url });
			return true;
		}

		// Token: 0x0600B7D1 RID: 47057 RVA: 0x004A9F4C File Offset: 0x004A814C
		private static bool ShouldExportList(SPList list)
		{
			if (0UL != (list.Flags & 16384UL))
			{
				ULS.SendTraceTag(894086U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportList() is ignoring list with root folder '{0}'", new object[] { list.RootFolder.Url });
				return false;
			}
			ULS.SendTraceTag(894087U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportList() is allowing export of list with root folder '{0}'", new object[] { list.RootFolder.Url });
			return true;
		}

		// Token: 0x0600B7D2 RID: 47058 RVA: 0x004A9FC8 File Offset: 0x004A81C8
		private static bool ShouldExportField(SPField field, bool workflowExportMode)
		{
			if (field is SPFieldUser)
			{
				return false;
			}
			if (!field.ReadOnlyField)
			{
				ULS.SendTraceTag(894093U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportField() is allowing export of field '{0}'.", new object[] { field.Title });
				return true;
			}
			if (string.Compare(field.InternalName, "ID", StringComparison.Ordinal) == 0 && !workflowExportMode)
			{
				ULS.SendTraceTag(894088U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportField() is allowing export of field '{0}' although its read-only because it allows lookup columns to function correctly.", new object[] { field.Title });
				return true;
			}
			if (string.Compare(field.InternalName, "FSObjType", StringComparison.Ordinal) == 0)
			{
				ULS.SendTraceTag(894089U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportField() is allowing export of field '{0}' although its read-only because it allows the import of folders in a list.", new object[] { field.Title });
				return true;
			}
			if (string.Compare(field.InternalName, "_ModerationStatus", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "ContentTypeId", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "Ordering", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "ThreadID", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "DiscussionLastUpdated", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "IsCurrent", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "IssueID", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "RelatedID", StringComparison.Ordinal) == 0)
			{
				ULS.SendTraceTag(894090U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportField() is allowing export of field '{0}' although its read-only because it allows the import blog sites and other scenarios", new object[] { field.Title });
				return true;
			}
			if (string.Compare(field.InternalName, "FileDirRef", StringComparison.Ordinal) == 0)
			{
				ULS.SendTraceTag(894091U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportField() is allowing export of field '{0}' although its read-only because it specifies the folder hierarchy", new object[] { field.Title });
				return true;
			}
			ULS.SendTraceTag(894092U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportField() is ignoring field '{0}' because it is read-only.", new object[] { field.Title });
			return false;
		}

		// Token: 0x0600B7D3 RID: 47059 RVA: 0x004AA1BC File Offset: 0x004A83BC
		private static void WriteXmlAttribute(XmlWriter xmlWriter, string prefix, string localName, string ns, string unencodedAttributeValue)
		{
			Verify.ArgumentNotNullTag(894094U, ULSCat.msoulscat_WSS_SolutionExporter, xmlWriter, "xmlWriter");
			Verify.ArgumentNotEmptyTag(894095U, ULSCat.msoulscat_WSS_SolutionExporter, localName, "localName");
			xmlWriter.WriteAttributeString(prefix, localName, ns, (unencodedAttributeValue == null) ? string.Empty : unencodedAttributeValue);
		}

		// Token: 0x0600B7D4 RID: 47060 RVA: 0x004AA20C File Offset: 0x004A840C
		private static void WriteXmlAttribute(XmlWriter xmlWriter, string prefix, string localName, string ns, object unencodedAttributeValue)
		{
			Verify.ArgumentNotNullTag(894096U, ULSCat.msoulscat_WSS_SolutionExporter, xmlWriter, "xmlWriter");
			Verify.ArgumentNotEmptyTag(894097U, ULSCat.msoulscat_WSS_SolutionExporter, localName, "localName");
			string text;
			if (unencodedAttributeValue == null)
			{
				text = string.Empty;
			}
			else
			{
				text = SPSolutionExporter.FormatValueAsString(unencodedAttributeValue);
			}
			Verify.NotNullTag(894098U, ULSCat.msoulscat_WSS_SolutionExporter, text, "Failed to properly format the object into a string.", new object[0]);
			SPSolutionExporter.WriteXmlAttribute(xmlWriter, prefix, localName, ns, text);
		}

		// Token: 0x0600B7D5 RID: 47061 RVA: 0x004AA280 File Offset: 0x004A8480
		private static void WriteXmlAttributeIfNotDefault(XmlWriter xmlWriter, string prefix, string localName, string ns, object unencodedAttributeValue, object defaultValue)
		{
			Verify.ArgumentNotNullTag(894099U, ULSCat.msoulscat_WSS_SolutionExporter, xmlWriter, "xmlWriter");
			Verify.ArgumentNotEmptyTag(894100U, ULSCat.msoulscat_WSS_SolutionExporter, localName, "localName");
			string text = SPSolutionExporter.FormatValueAsString(unencodedAttributeValue);
			string text2 = SPSolutionExporter.FormatValueAsString(defaultValue);
			if (string.Compare(text, text2, StringComparison.Ordinal) == 0)
			{
				return;
			}
			SPSolutionExporter.WriteXmlAttribute(xmlWriter, prefix, localName, ns, text);
		}

		// Token: 0x0600B7D6 RID: 47062 RVA: 0x004AA2DC File Offset: 0x004A84DC
		private static void WriteXmlAttributeIfNotNull(XmlWriter xmlWriter, string prefix, string localName, string ns, object unencodedAttributeValue)
		{
			Verify.ArgumentNotNullTag(1864862U, ULSCat.msoulscat_WSS_SolutionExporter, xmlWriter, "xmlWriter");
			Verify.ArgumentNotEmptyTag(1864863U, ULSCat.msoulscat_WSS_SolutionExporter, localName, "localName");
			if (unencodedAttributeValue == null)
			{
				return;
			}
			SPSolutionExporter.WriteXmlAttribute(xmlWriter, prefix, localName, ns, unencodedAttributeValue);
		}

		// Token: 0x0600B7D7 RID: 47063 RVA: 0x004AA318 File Offset: 0x004A8518
		private static string FormatValueAsString(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			Type type = value.GetType();
			string text;
			if (type == typeof(bool))
			{
				text = (((bool)value) ? "TRUE" : "FALSE");
			}
			else if (type == typeof(string) || type == typeof(short) || type == typeof(int) || type == typeof(long) || type == typeof(ushort) || type == typeof(uint) || type == typeof(ulong) || type == typeof(float) || type == typeof(double) || type == typeof(byte) || type == typeof(SPContentTypeId) || type == typeof(SPListTemplateType) || type == typeof(SPBasePermissions))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { value });
			}
			else if (type == typeof(Guid))
			{
				Guid guid = (Guid)value;
				text = string.Format(CultureInfo.InvariantCulture, "{{{0}}}", new object[] { guid });
			}
			else
			{
				if (!(type == typeof(DateTime)))
				{
					throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "The data type '{0}' is not yet supported.", new object[] { type.FullName }));
				}
				DateTime dateTime = (DateTime)value;
				text = SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime);
			}
			Verify.NotNullTag(894101U, ULSCat.msoulscat_WSS_SolutionExporter, text, "The value formattedValue should not be null if the data type conversion block executed correctly.", new object[0]);
			return text;
		}

		// Token: 0x0600B7D8 RID: 47064 RVA: 0x004AA52A File Offset: 0x004A872A
		private static void WriteXmlValue(XmlWriter xmlWriter, string unencodedValue)
		{
			Verify.ArgumentNotNullTag(894102U, ULSCat.msoulscat_WSS_SolutionExporter, xmlWriter, "xmlWriter");
			Verify.ArgumentNotNullTag(894103U, ULSCat.msoulscat_WSS_SolutionExporter, unencodedValue, "unencodedValue");
			if (unencodedValue.Length > 0)
			{
				xmlWriter.WriteValue(unencodedValue);
			}
		}

		// Token: 0x0600B7D9 RID: 47065 RVA: 0x004AA5C4 File Offset: 0x004A87C4
		private bool EnsureDirectoryExists(string directoryRelativeName)
		{
			Verify.ArgumentNotEmptyTag(894104U, ULSCat.msoulscat_WSS_SolutionExporter, directoryRelativeName, "directoryRelativeName");
			string directoryFullName = this.stagingArea.ConvertRelativePathToFullPath(directoryRelativeName);
			bool directoryCreated = false;
			SecurityContext.RunAsProcess(delegate
			{
				if (!Directory.Exists(directoryFullName))
				{
					ULS.SendTraceTag(894105U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "EnsureDirectoryExists() - Directory '{0}' does not exist so it will be created.", new object[] { directoryFullName });
					Directory.CreateDirectory(directoryFullName);
					directoryCreated = true;
				}
			});
			return directoryCreated;
		}

		// Token: 0x0600B7DA RID: 47066 RVA: 0x004AA61C File Offset: 0x004A881C
		private bool EnsureDirectoryExistsForFile(string fileRelativeName)
		{
			Verify.ArgumentNotEmptyTag(894106U, ULSCat.msoulscat_WSS_SolutionExporter, fileRelativeName, "fileRelativeName");
			string directoryName = Path.GetDirectoryName(fileRelativeName);
			return directoryName.Length > 0 && this.EnsureDirectoryExists(directoryName);
		}

		// Token: 0x0600B7DB RID: 47067 RVA: 0x004AA690 File Offset: 0x004A8890
		private XmlWriter CreateXmlWriterInStagingArea(string xmlFileRelativeName)
		{
			Verify.ArgumentNotEmptyTag(894107U, ULSCat.msoulscat_WSS_SolutionExporter, xmlFileRelativeName, "xmlFileRelativeName");
			this.EnsureDirectoryExistsForFile(xmlFileRelativeName);
			string xmlFileFullName = this.stagingArea.ConvertRelativePathToFullPath(xmlFileRelativeName);
			ULS.SendTraceTag(894108U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating output stream for XML file at '{0}'", new object[] { xmlFileFullName });
			XmlWriter xmlWriter2;
			try
			{
				xmlWriter2 = XmlWriter.Create(xmlFileFullName, this.standardXmlWriterSettings);
			}
			catch (UnauthorizedAccessException)
			{
				XmlWriter xmlWriter = null;
				SecurityContext.RunAsProcess(delegate
				{
					xmlWriter = XmlWriter.Create(xmlFileFullName, this.standardXmlWriterSettings);
				});
				xmlWriter2 = xmlWriter;
			}
			return xmlWriter2;
		}

		// Token: 0x0600B7DC RID: 47068 RVA: 0x004AA754 File Offset: 0x004A8954
		private bool CopyFileIntoStagingArea(string webRelativeUrl, string outputFileRelativeName, string fileOldUrl)
		{
			return this.CopyFileIntoStagingArea(webRelativeUrl, outputFileRelativeName, null, SPSolutionExporter.ExportFileFlags.Min, fileOldUrl);
		}

		// Token: 0x0600B7DD RID: 47069 RVA: 0x004AA820 File Offset: 0x004A8A20
		private bool CopyFileIntoStagingArea(string webRelativeUrl, string outputFileRelativeName, string partitionName, SPSolutionExporter.ExportFileFlags exportFileFlags, string fileOldUrl)
		{
			Verify.ArgumentNotEmptyTag(894109U, ULSCat.msoulscat_WSS_SolutionExporter, webRelativeUrl, "webRelativeUrl");
			Verify.IsTrueTag(894110U, ULSCat.msoulscat_WSS_SolutionExporter, outputFileRelativeName == null || outputFileRelativeName.Length > 0, "The outputFileRelativeName parameter value cannot be an empty string.", new object[0]);
			Verify.IsTrueTag(894111U, ULSCat.msoulscat_WSS_SolutionExporter, partitionName == null || partitionName.Length > 0, "The partitionName parameter value cannot be an empty string.", new object[0]);
			Verify.ArgumentWithinRangeTag<SPSolutionExporter.ExportFileFlags>(0U, ULSCat.msoulscat_WSS_SolutionExporter, exportFileFlags, "exportFileFlags", SPSolutionExporter.ExportFileFlags.Min, SPSolutionExporter.ExportFileFlags.Max);
			if (outputFileRelativeName == null)
			{
				outputFileRelativeName = SPSolutionExporter.ConvertWebRelativeUrlToRelativePath(webRelativeUrl);
			}
			if (!string.IsNullOrEmpty(partitionName))
			{
				outputFileRelativeName = SPSolutionExporter.PathCombine(partitionName, outputFileRelativeName);
			}
			Verify.NotEmptyTag(894112U, ULSCat.msoulscat_WSS_SolutionExporter, outputFileRelativeName, "At this point, the outputFileRelativeName should not be null or empty.", new object[0]);
			string outputFileFullName = this.stagingArea.ConvertRelativePathToFullPath(outputFileRelativeName);
			if (!string.IsNullOrEmpty(partitionName))
			{
				this.EnsureDirectoryExists(partitionName);
			}
			bool retVal = true;
			SecurityContext.RunAsProcess(delegate
			{
				if (File.Exists(outputFileFullName) && (exportFileFlags & SPSolutionExporter.ExportFileFlags.SuppressIfExists) != SPSolutionExporter.ExportFileFlags.Min)
				{
					ULS.SendTraceTag(894113U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Did not need to export file '{0}' because it already existed in the staging area at '{1}'.", new object[] { webRelativeUrl, outputFileFullName });
					retVal = false;
				}
			});
			if (!retVal)
			{
				return false;
			}
			bool skipVerifyExported = false;
			try
			{
				SPSolutionExporter.SPFileInfo spfileInfo = ((fileOldUrl != null) ? this.filesNotExportedYet[fileOldUrl] : this.filesNotExportedYet[webRelativeUrl]);
				SPWeb spweb = this.web;
				SPFile spfile;
				if (!SPKillSwitch.IsActivated(SPSolutionExporter.useDecodedUrlbKillSwitch, "8/12/2016", "Use SPCopy API for cross-web and cross-site move and copy operations"))
				{
					spfile = this.GetSourceFile(spweb, SPResourcePath.FromDecodedUrl(fileOldUrl), webRelativeUrl);
				}
				else
				{
					spfile = this.GetSourceFile(spweb, SPResourcePath.FromNonCanonicalUrl(fileOldUrl), webRelativeUrl);
				}
				if (!spfile.Exists)
				{
					string text = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingFile_NotFoundInContentDB", new object[0]), new object[] { webRelativeUrl });
					ULS.SendTraceTag(894114U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text);
					throw new FileNotFoundException(text);
				}
				if ((spfile.CustomizedPageStatus & SPCustomizedPageStatus.Customized) == SPCustomizedPageStatus.None && (exportFileFlags & SPSolutionExporter.ExportFileFlags.SuppressIfNotCustomized) != SPSolutionExporter.ExportFileFlags.Min)
				{
					ULS.SendTraceTag(894115U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Did not need to export file '{0}' because it has not been unghosted.", new object[] { webRelativeUrl });
					return false;
				}
				this.CopyPhysicalFile(spfileInfo.ShouldExcludePhysicalFile, outputFileRelativeName, outputFileFullName, spfile);
				string text2 = (string.IsNullOrEmpty(fileOldUrl) ? webRelativeUrl : fileOldUrl);
				if (this.filesNotExportedYet.ContainsKey(text2))
				{
					bool flag = false;
					if ((exportFileFlags & SPSolutionExporter.ExportFileFlags.KeepInNotExportedCollectionIfContainsNonViewWebParts) == SPSolutionExporter.ExportFileFlags.KeepInNotExportedCollectionIfContainsNonViewWebParts)
					{
						foreach (KeyValuePair<string, SPSolutionExporter.WebPartSummaryInfo> keyValuePair in spfileInfo.WebParts)
						{
							SPSolutionExporter.WebPartSummaryInfo value = keyValuePair.Value;
							if (!value.IsView)
							{
								flag = true;
								break;
							}
						}
					}
					this.RemoveFileFromList(flag, fileOldUrl, webRelativeUrl, outputFileRelativeName);
				}
				if (spfileInfo.ShouldExcludePhysicalFile)
				{
					return true;
				}
			}
			catch (Exception ex)
			{
				if (ex is FileNotFoundException)
				{
					string text3 = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingFileToStagingAreaFileNotFound", new object[0]), new object[] { webRelativeUrl });
					ULS.SendTraceTag(894144U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text3 + ", outputFileRelativeName=" + outputFileRelativeName);
					string text4 = (string.IsNullOrEmpty(fileOldUrl) ? webRelativeUrl : fileOldUrl);
					if (this.filesNotExportedYet.ContainsKey(text4))
					{
						ULS.SendTraceTag(894145U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Removing file '{0}' from this.filesNotExportedYet after exception FileNotFound.", new object[] { webRelativeUrl });
						this.filesNotExportedYet.Remove(webRelativeUrl);
					}
					skipVerifyExported = true;
				}
				else if (ex is SPException)
				{
					ULS.SendTraceTag(894146U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Copy File Into Staging Area Failed:", new object[] { ex.ToString() });
					this.filesNotExportedYet.Remove(webRelativeUrl);
					skipVerifyExported = true;
				}
				else
				{
					if (ex is PathTooLongException)
					{
						ULS.SendTraceTag(2232526U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString() + ", outputFileFullName=" + outputFileFullName);
						string text5 = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_FileNameTooLong2", new object[0]), new object[] { outputFileRelativeName });
						throw new SPException(text5);
					}
					string text6 = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingFileToStagingArea", new object[0]), new object[] { webRelativeUrl });
					ULS.SendTraceTag(894147U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString() + ", outputFileRelativeName=" + outputFileRelativeName);
					throw new SPException(text6);
				}
			}
			retVal = false;
			SecurityContext.RunAsProcess(delegate
			{
				if (!skipVerifyExported)
				{
					Verify.IsTrueTag(894148U, ULSCat.msoulscat_WSS_SolutionExporter, File.Exists(outputFileFullName), "The file at URL '{0}' was not properly exported to '{1}'. No exception was thrown yet the file does not exist.", new object[] { webRelativeUrl, outputFileFullName });
					retVal = true;
				}
			});
			return retVal;
		}

		// Token: 0x0600B7DE RID: 47070 RVA: 0x004AAD70 File Offset: 0x004A8F70
		private void RemoveFileFromList(bool nonViewWebPartWasFound, string fileOldUrl, string webRelativeUrl, string outputFileRelativeName)
		{
			if (nonViewWebPartWasFound)
			{
				ULS.SendTraceTag(894149U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Did not remove file '{0}' from this.filesNotExportedYet after exporting it to path '{1}' becuase it contained at least one non-view web part.", new object[] { webRelativeUrl, outputFileRelativeName });
				return;
			}
			if (!string.IsNullOrEmpty(fileOldUrl))
			{
				ULS.SendTraceTag(894150U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Removing file '{0}' from this.filesNotExportedYet after exporting it to path '{1}'.", new object[] { webRelativeUrl, outputFileRelativeName });
				this.filesNotExportedYet.Remove(fileOldUrl);
				return;
			}
			ULS.SendTraceTag(894151U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Removing file '{0}' from this.filesNotExportedYet after exporting it to path '{1}'.", new object[] { webRelativeUrl, outputFileRelativeName });
			this.filesNotExportedYet.Remove(webRelativeUrl);
		}

		// Token: 0x0600B7DF RID: 47071 RVA: 0x004AAE58 File Offset: 0x004A9058
		private void CopyPhysicalFile(bool excludePhysicalFile, string outputFileRelativeName, string outputFileFullName, SPFile sourceFile)
		{
			if (excludePhysicalFile)
			{
				return;
			}
			this.EnsureDirectoryExistsForFile(outputFileRelativeName);
			Stream sourceFileStream = null;
			try
			{
				sourceFileStream = sourceFile.OpenBinaryStream();
			}
			catch (UnauthorizedAccessException)
			{
				SecurityContext.RunAsProcess(delegate
				{
					sourceFileStream = sourceFile.OpenBinaryStream();
				});
			}
			using (sourceFileStream)
			{
				Stream outputFileStream = null;
				try
				{
					outputFileStream = new FileStream(outputFileFullName, FileMode.CreateNew, FileAccess.Write, FileShare.None);
				}
				catch (UnauthorizedAccessException)
				{
					SecurityContext.RunAsProcess(delegate
					{
						outputFileStream = new FileStream(outputFileFullName, FileMode.CreateNew, FileAccess.Write, FileShare.None);
					});
				}
				using (outputFileStream)
				{
					long num = sourceFileStream.Length;
					byte[] array = new byte[Math.Min(num, 1048576L)];
					while (num > 0L)
					{
						int num2 = (int)Math.Min(num, 1048576L);
						sourceFileStream.Read(array, 0, num2);
						outputFileStream.Write(array, 0, num2);
						num -= (long)num2;
					}
					outputFileStream.Flush();
				}
			}
		}

		// Token: 0x0600B7E0 RID: 47072 RVA: 0x004AAFFC File Offset: 0x004A91FC
		private void WriteSearchSettingsFile(string outputFileRelativeName, string searchSettings)
		{
			Verify.NotEmptyTag(1974745U, ULSCat.msoulscat_WSS_SolutionExporter, outputFileRelativeName, "At this point, the outputFileRelativeName should not be null or empty.", new object[0]);
			this.EnsureDirectoryExistsForFile(outputFileRelativeName);
			string outputFileFullName = this.stagingArea.ConvertRelativePathToFullPath(outputFileRelativeName);
			FileStream outputFileStream = null;
			try
			{
				outputFileStream = new FileStream(outputFileFullName, FileMode.CreateNew, FileAccess.Write, FileShare.None);
			}
			catch (UnauthorizedAccessException)
			{
				SecurityContext.RunAsProcess(delegate
				{
					outputFileStream = new FileStream(outputFileFullName, FileMode.CreateNew, FileAccess.Write, FileShare.None);
				});
			}
			using (outputFileStream)
			{
				byte[] bytes = new UTF8Encoding().GetBytes(searchSettings);
				outputFileStream.Write(bytes, 0, bytes.Length);
				outputFileStream.Flush();
			}
		}

		// Token: 0x0600B7E1 RID: 47073 RVA: 0x004AB0D4 File Offset: 0x004A92D4
		private SPFile GetSourceFile(SPWeb tempWeb, SPResourcePath fileOldPath, string webRelativeUrl)
		{
			SPFile spfile;
			if (!SPResourcePath.IsNullOrEmpty(fileOldPath))
			{
				spfile = tempWeb.GetFile(fileOldPath);
			}
			else
			{
				spfile = tempWeb.GetFile(SPResourcePath.FromDecodedUrl(webRelativeUrl));
			}
			return spfile;
		}

		// Token: 0x0600B7E2 RID: 47074 RVA: 0x004AB104 File Offset: 0x004A9304
		private string GenerateCabinetFileFromStagingArea(string solutionFileName)
		{
			Verify.ArgumentNotEmptyTag(894152U, ULSCat.msoulscat_WSS_SolutionExporter, solutionFileName, "solutionFileName");
			CabinetInfo cabinetInfo = new CabinetInfo(solutionFileName);
			cabinetInfo.CompressDirectory(this.stagingArea.FullPath, true, CabinetCompressionLevel.MsZip, null);
			Verify.IsTrueTag(894153U, ULSCat.msoulscat_WSS_SolutionExporter, File.Exists(solutionFileName), "The file '{0}' was not properly created by the CabinetInfo.CompressDirectory method. No exception was thrown yet the file does not exist.", new object[] { solutionFileName });
			return solutionFileName;
		}

		// Token: 0x0600B7E3 RID: 47075 RVA: 0x004AB168 File Offset: 0x004A9368
		public static string PathCombine(string path1, string path2)
		{
			Verify.ArgumentNotEmptyTag(894154U, ULSCat.msoulscat_WSS_SolutionExporter, path1, "path1");
			Verify.ArgumentNotEmptyTag(894155U, ULSCat.msoulscat_WSS_SolutionExporter, path2, "path2");
			if (path2.StartsWith("\\", StringComparison.Ordinal))
			{
				path2 = path2.Substring(1);
			}
			return Path.Combine(path1, path2);
		}

		// Token: 0x0600B7E4 RID: 47076 RVA: 0x004AB1BD File Offset: 0x004A93BD
		private static string GetWebRelativeUrl(string webUrl, string itemUrl)
		{
			return SPSolutionExporter.GetWebRelativeUrl(webUrl, itemUrl, true);
		}

		// Token: 0x0600B7E5 RID: 47077 RVA: 0x004AB1C8 File Offset: 0x004A93C8
		internal static bool IsGeneratedBySaveAsTemplate(SPFeaturePropertyCollection props)
		{
			if (props == null || props.Count <= 0)
			{
				return false;
			}
			SPFeatureProperty spfeatureProperty = props["GeneratedBySaveAsTemplate"];
			return spfeatureProperty != null && (spfeatureProperty.Name == "GeneratedBySaveAsTemplate" && spfeatureProperty.Value == "1");
		}

		// Token: 0x0600B7E6 RID: 47078 RVA: 0x004AB21C File Offset: 0x004A941C
		private static string GetWebRelativeUrl(string webUrl, string itemUrl, bool isThrow)
		{
			Verify.ArgumentNotEmptyTag(894156U, ULSCat.msoulscat_WSS_SolutionExporter, webUrl, "webUrl");
			Verify.ArgumentNotEmptyTag(894157U, ULSCat.msoulscat_WSS_SolutionExporter, itemUrl, "itemUrl");
			int num = webUrl.IndexOf("//", StringComparison.Ordinal);
			string text;
			if (num >= 0)
			{
				int num2 = webUrl.IndexOf("/", num + 2, StringComparison.Ordinal);
				if (num2 >= 0)
				{
					text = webUrl.Substring(num2);
				}
				else
				{
					text = "/";
				}
			}
			else
			{
				if (!webUrl.StartsWith("/", StringComparison.Ordinal))
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SitePackaging_ErrorWebRelativeUrlIsInvalid", new object[0]), new object[] { webUrl });
					ULS.SendTraceTag(894158U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text2);
					throw new SPException(text2);
				}
				text = webUrl;
			}
			Verify.NotEmptyTag(894159U, ULSCat.msoulscat_WSS_SolutionExporter, text, "serverRelativeWebUrl can't be null here", new object[0]);
			num = itemUrl.IndexOf("//", StringComparison.Ordinal);
			string text3;
			if (num >= 0)
			{
				int num3 = itemUrl.IndexOf("/", num + 2, StringComparison.Ordinal);
				if (num3 >= 0)
				{
					text3 = itemUrl.Substring(num3);
				}
				else
				{
					string text4 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SitePackaging_ErrorCannotFindItem", new object[0]), new object[] { itemUrl, webUrl });
					ULS.SendTraceTag(894160U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text4);
					if (!isThrow)
					{
						return itemUrl;
					}
					throw new SPException(text4);
				}
			}
			else
			{
				if (!itemUrl.StartsWith("/", StringComparison.Ordinal))
				{
					return itemUrl;
				}
				text3 = itemUrl;
			}
			Verify.NotEmptyTag(894161U, ULSCat.msoulscat_WSS_SolutionExporter, text3, "serverRelativeItemUrl can't be null here", new object[0]);
			Verify.IsTrueTag(894162U, ULSCat.msoulscat_WSS_SolutionExporter, text.StartsWith("/", StringComparison.OrdinalIgnoreCase), "serverRelativeWebUrl is invalid - it must start with a slash.", new object[0]);
			Verify.IsTrueTag(894163U, ULSCat.msoulscat_WSS_SolutionExporter, text3.StartsWith("/", StringComparison.OrdinalIgnoreCase), "serverRelativeItemUrl is invalid - it must start with a slash.", new object[0]);
			if (!text3.StartsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(894164U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetWebRelativeUrl('{0}', '{1}') returned null because the specified itemUrl does not exist within the specified webUrl.", new object[] { webUrl, itemUrl });
				return null;
			}
			string text5 = text3.Substring(text.Length);
			ULS.SendTraceTag(894165U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetWebRelativeUrl('{0}', '{1}') returned '{2}'", new object[] { webUrl, itemUrl, text5 });
			return text5;
		}

		// Token: 0x0600B7E7 RID: 47079 RVA: 0x004AB478 File Offset: 0x004A9678
		private static string GetPartialRelativeUrl(string removeUrl, string fullUrl)
		{
			string text = string.Empty;
			Verify.NotEmptyTag(894166U, ULSCat.msoulscat_WSS_SolutionExporter, removeUrl, "removeUrl can't be null here", new object[0]);
			Verify.NotEmptyTag(894167U, ULSCat.msoulscat_WSS_SolutionExporter, fullUrl, "fullUrl can't be null here", new object[0]);
			if (removeUrl.Equals("/", StringComparison.OrdinalIgnoreCase))
			{
				return fullUrl.Substring(1);
			}
			if (fullUrl.IndexOf(removeUrl, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return null;
			}
			text = fullUrl.Substring(removeUrl.Length + 1);
			if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(1);
			}
			return text;
		}

		// Token: 0x0600B7E8 RID: 47080 RVA: 0x004AB50C File Offset: 0x004A970C
		private static string ConvertWebRelativeUrlToRelativePath(string webRelativeUrl)
		{
			Verify.ArgumentNotNullTag(894168U, ULSCat.msoulscat_WSS_SolutionExporter, webRelativeUrl, "webRelativeUrl");
			return webRelativeUrl.Replace('/', '\\');
		}

		// Token: 0x0600B7E9 RID: 47081 RVA: 0x004AB53C File Offset: 0x004A973C
		private static string GetListRelativeViewUrl(SPView view)
		{
			Verify.ArgumentNotNullTag(894169U, ULSCat.msoulscat_WSS_SolutionExporter, view, "view");
			string url = view.Url;
			string url2 = view.ParentList.RootFolder.Url;
			if (string.IsNullOrEmpty(url))
			{
				return null;
			}
			if (url.StartsWith(url2, StringComparison.Ordinal))
			{
				return url.Substring(url2.Length + 1);
			}
			return null;
		}

		// Token: 0x0600B7EA RID: 47082 RVA: 0x004AB59C File Offset: 0x004A979C
		private static string ConvertWebRelativeUrlToPartitionedRelativePath(string webRelativeUrl, string partitionName)
		{
			Verify.ArgumentNotEmptyTag(894170U, ULSCat.msoulscat_WSS_SolutionExporter, webRelativeUrl, "webRelativeUrl");
			Verify.ArgumentNotEmptyTag(894171U, ULSCat.msoulscat_WSS_SolutionExporter, partitionName, "partitionName");
			string text = SPSolutionExporter.ConvertWebRelativeUrlToRelativePath(webRelativeUrl);
			return SPSolutionExporter.PathCombine(partitionName, text);
		}

		// Token: 0x0600B7EB RID: 47083 RVA: 0x004AB5E3 File Offset: 0x004A97E3
		private static void WriteXmlToWriter(XmlWriter output, string xml)
		{
			SPSolutionExporter.WriteXmlToWriter(output, xml, false, false);
		}

		// Token: 0x0600B7EC RID: 47084 RVA: 0x004AB5F0 File Offset: 0x004A97F0
		private static void WriteXmlToWriter(XmlWriter output, string xml, bool skipDocumentElement, bool addCdata)
		{
			Verify.ArgumentNotEmptyTag(894172U, ULSCat.msoulscat_WSS_SolutionExporter, xml, "xml");
			Verify.ArgumentNotNullTag(894173U, ULSCat.msoulscat_WSS_SolutionExporter, output, "output");
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			XmlReader xmlReader = XmlReader.Create(xmlTextReader, xmlReaderSettings);
			Verify.NotNullTag(894174U, ULSCat.msoulscat_WSS_SolutionExporter, xmlReader, "XmlReader.Create() returned null whenit should have thrown an exception", new object[0]);
			bool flag = false;
			int num = 0;
			while (xmlReader.Read())
			{
				if (addCdata)
				{
					xmlReader.MoveToContent();
					output.WriteCData(xmlReader.ReadOuterXml());
					break;
				}
				XmlNodeType nodeType = xmlReader.NodeType;
				switch (nodeType)
				{
				case XmlNodeType.Element:
					if (skipDocumentElement && !flag)
					{
						flag = true;
						continue;
					}
					if (!xmlReader.IsEmptyElement)
					{
						num++;
					}
					if (string.IsNullOrEmpty(xmlReader.NamespaceURI))
					{
						output.WriteStartElement(xmlReader.Name);
					}
					else
					{
						output.WriteStartElement(xmlReader.Prefix, xmlReader.LocalName, xmlReader.NamespaceURI);
					}
					try
					{
						output.WriteAttributes(xmlReader, false);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(5326166U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, "Error writing out Attributes, exception = " + ex.ToString());
						throw;
					}
					if (xmlReader.IsEmptyElement)
					{
						output.WriteEndElement();
						continue;
					}
					continue;
				case XmlNodeType.Attribute:
					break;
				case XmlNodeType.Text:
					output.WriteValue(xmlReader.Value);
					continue;
				case XmlNodeType.CDATA:
					output.WriteCData(xmlReader.Value);
					continue;
				default:
					if (nodeType == XmlNodeType.Comment)
					{
						output.WriteComment(xmlReader.Value);
						continue;
					}
					switch (nodeType)
					{
					case XmlNodeType.Whitespace:
					case XmlNodeType.XmlDeclaration:
						continue;
					case XmlNodeType.EndElement:
						if (skipDocumentElement && num == 0)
						{
							continue;
						}
						num--;
						if (num < 0)
						{
							ULS.SendTraceTag(17649875U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.High, "Error close out XMLWriter, xml is" + xml);
							continue;
						}
						output.WriteEndElement();
						continue;
					}
					break;
				}
				string text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SitePackaging_ErrorUnknownNodeTypeEncountered", new object[0]), new object[] { xmlReader.NodeType });
				ULS.SendTraceTag(894175U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text);
				throw new SPException(text);
			}
			xmlReader.Close();
			xmlReader = null;
			xmlTextReader.Close();
			xmlTextReader = null;
		}

		// Token: 0x0600B7ED RID: 47085 RVA: 0x004AB84C File Offset: 0x004A9A4C
		private static bool ArrayContainsValue(string[] array, string value, StringComparison stringComparison)
		{
			foreach (string text in array)
			{
				if (string.Compare(text, value, stringComparison) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600B7EE RID: 47086 RVA: 0x004AB95C File Offset: 0x004A9B5C
		private void GenerateEmptyFeatureResxFile(string partitionName)
		{
			Verify.ArgumentNotEmptyTag(894176U, ULSCat.msoulscat_WSS_SolutionExporter, partitionName, "partitionName");
			string text = SPSolutionExporter.ConvertWebRelativeUrlToPartitionedRelativePath("resources", partitionName);
			string resourcesDirectoryFullPath = this.stagingArea.ConvertRelativePathToFullPath(text);
			string text2 = string.Format(CultureInfo.InvariantCulture, "resources.{0}.resx", new object[] { this.web.UICulture.Name });
			string resourcesFileFullPath = SPSolutionExporter.PathCombine(resourcesDirectoryFullPath, text2);
			SecurityContext.RunAsProcess(delegate
			{
				if (!Directory.Exists(resourcesDirectoryFullPath))
				{
					try
					{
						Directory.CreateDirectory(resourcesDirectoryFullPath);
					}
					catch (Exception ex2)
					{
						string text4 = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorCreatingFeatureResourcesFile", new object[0]), new object[] { partitionName });
						ULS.SendTraceTag(894177U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text4 + ", exception = " + ex2.ToString());
						throw new SPException(text4);
					}
				}
			});
			try
			{
				using (File.Create(resourcesFileFullPath))
				{
				}
			}
			catch (UnauthorizedAccessException)
			{
				SecurityContext.RunAsProcess(delegate
				{
					using (File.Create(resourcesFileFullPath))
					{
					}
				});
			}
			catch (Exception ex)
			{
				string text3 = string.Format(this.web.UICulture, SPResource.GetString("SitePackaging_ErrorCreatingFeatureResourcesFile", new object[0]), new object[] { partitionName });
				ULS.SendTraceTag(894178U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text3 + ", exception = " + ex.ToString());
				throw new SPException(text3);
			}
		}

		// Token: 0x0600B7EF RID: 47087 RVA: 0x004ABAE0 File Offset: 0x004A9CE0
		private static bool ShouldAlwaysIncludeContentForList(SPList list)
		{
			if (list == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2885663U, ULSCat.msoulscat_WSS_SolutionExporter, "list", typeof(ArgumentNullException));
			}
			if (0UL != (list.Flags & 68719476736UL))
			{
				return true;
			}
			string text = "/" + "SitePages";
			return list.TemplateFeatureId.Equals(FeatureIds.WebPageLibrary) && list.BaseTemplate == SPListTemplateType.WebPageLibrary && (list.RootFolderUrl.EndsWith(text, StringComparison.OrdinalIgnoreCase) || list.RootFolderUrl.Equals("SitePages", StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x04006BE8 RID: 27624
		private const string PartitionedFilesSubDirectoryName = "Files";

		// Token: 0x04006BE9 RID: 27625
		private const string GeneratedBySaveAsTemplate = "GeneratedBySaveAsTemplate";

		// Token: 0x04006BEA RID: 27626
		private const int MaxListItemsToExport = 10000;

		// Token: 0x04006BEB RID: 27627
		private const int MaxListItemsInQueryPage = 1000;

		// Token: 0x04006BEC RID: 27628
		private const string SharePointDefaultNamespaceUri = "http://schemas.microsoft.com/sharepoint/";

		// Token: 0x04006BED RID: 27629
		private const string SharePointContentTypeFormsNamespacePrefix = "spctf";

		// Token: 0x04006BEE RID: 27630
		private const string SharePointContentTypeFormsNamespaceUri = "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms";

		// Token: 0x04006BEF RID: 27631
		private const string SharePointWorkflowNamespaceUri = "http://schemas.microsoft.com/sharepoint/v4/workflow/forms";

		// Token: 0x04006BF0 RID: 27632
		private const string OwsNamespacePrefix = "ows";

		// Token: 0x04006BF1 RID: 27633
		private const string OwsNamespaceUri = "Microsoft SharePoint";

		// Token: 0x04006BF2 RID: 27634
		private const string FeatureFileName = "Feature.xml";

		// Token: 0x04006BF3 RID: 27635
		private const string FeatureManifestFileName = "Elements.xml";

		// Token: 0x04006BF4 RID: 27636
		private const string FieldsElementsFileName = "ElementsFields.xml";

		// Token: 0x04006BF5 RID: 27637
		private const string contentTypeFileName = "ElementsContentType.xml";

		// Token: 0x04006BF6 RID: 27638
		private const string SiteDefinitionFileName = "ONet.xml";

		// Token: 0x04006BF7 RID: 27639
		private const string ListSchemaFileName = "Schema.xml";

		// Token: 0x04006BF8 RID: 27640
		private const string SolutionManifestFileName = "manifest.xml";

		// Token: 0x04006BF9 RID: 27641
		private const string ReceiverAssemblyName = "ReceiverAssembly";

		// Token: 0x04006BFA RID: 27642
		private const string ReceiverClassName = "ReceiverClass";

		// Token: 0x04006BFB RID: 27643
		private const string WorkflowServiceStoreFeature = "WorkflowServiceStoreFeature";

		// Token: 0x04006BFC RID: 27644
		private const string WorkflowStoreListTemplate = "WorkflowStoreListTemplate";

		// Token: 0x04006BFD RID: 27645
		private const string WorkflowStoreListTitle = "WorkflowStoreListTitle";

		// Token: 0x04006BFE RID: 27646
		private const int VtiLevelPublished = 1;

		// Token: 0x04006BFF RID: 27647
		private const int VtiLevelDraft = 2;

		// Token: 0x04006C00 RID: 27648
		private static Guid useDecodedUrlbKillSwitch = new Guid("BC1BF687-17FC-49A8-9B2B-658A46A6DDCA");

		// Token: 0x04006C01 RID: 27649
		private static Guid useDecodedOldUrlbKillSwitch = new Guid("8F1920F6-3763-4C05-BB4C-B2468EA61A7C");

		// Token: 0x04006C02 RID: 27650
		private static Guid workflowSecurityIssueKillSwitch = new Guid("7DADE5EA-9AC3-43E4-8981-790E9B4E2A42");

		// Token: 0x04006C03 RID: 27651
		private string ListInstancesPartitionName = "ListInstances";

		// Token: 0x04006C04 RID: 27652
		private string ListInstancesFilesPartitionName;

		// Token: 0x04006C05 RID: 27653
		private string WorkflowsPartitionName = "Workflows";

		// Token: 0x04006C06 RID: 27654
		private string ContentTypesPartitionName = "ContentTypes";

		// Token: 0x04006C07 RID: 27655
		private string CustomActionPartitionName = "CustomActions";

		// Token: 0x04006C08 RID: 27656
		private string FieldsPartitionName = "Fields";

		// Token: 0x04006C09 RID: 27657
		private string SiteDefinitionPartitionName = "WebTemplate";

		// Token: 0x04006C0A RID: 27658
		private string ModulesPartitionName = "Modules";

		// Token: 0x04006C0B RID: 27659
		private string PropertyBagPartitionName = "PropertyBags";

		// Token: 0x04006C0C RID: 27660
		private string WebEventsPartitionName = "WebEventReceivers";

		// Token: 0x04006C0D RID: 27661
		private string SiteWorkflowsPartitionName = "SiteWorkflows";

		// Token: 0x04006C0E RID: 27662
		private string[] FileExtensionsToFixGuid = new string[] { ".xml", ".aspx", ".xoml", ".rules", ".xaml" };

		// Token: 0x04006C0F RID: 27663
		private Hashtable ExcludeFiles = new Hashtable();

		// Token: 0x04006C10 RID: 27664
		private SortedList WebPartsInSchema = new SortedList();

		// Token: 0x04006C11 RID: 27665
		private List<string> ExcludeFolders = new List<string>();

		// Token: 0x04006C12 RID: 27666
		private XmlWriterSettings standardXmlWriterSettings;

		// Token: 0x04006C13 RID: 27667
		private SPWeb web;

		// Token: 0x04006C14 RID: 27668
		private string solutionFilePath;

		// Token: 0x04006C15 RID: 27669
		private string solutionTitle;

		// Token: 0x04006C16 RID: 27670
		private string solutionName;

		// Token: 0x04006C17 RID: 27671
		private string originalSolutionName;

		// Token: 0x04006C18 RID: 27672
		private string solutionDescription;

		// Token: 0x04006C19 RID: 27673
		private string solutionWorkflowTemplateName;

		// Token: 0x04006C1A RID: 27674
		private SPSolutionExporter.ExportMode exportMode;

		// Token: 0x04006C1B RID: 27675
		private bool includeWebContent;

		// Token: 0x04006C1C RID: 27676
		private string stagingDirectoryRoot;

		// Token: 0x04006C1D RID: 27677
		private SortedList<string, SPSolutionExporter.SPFileInfo> filesNotExportedYet;

		// Token: 0x04006C1E RID: 27678
		private SortedList<string, string> activationDependencies;

		// Token: 0x04006C1F RID: 27679
		private Dictionary<string, string> CleanedPaths = new Dictionary<string, string>();

		// Token: 0x04006C20 RID: 27680
		private SortedList<string, List<SPSolutionExporter.WebWebPart>> WebWebParts;

		// Token: 0x04006C21 RID: 27681
		private SortedList<string, List<SPSolutionExporter.FileListGuid>> BlobListGuids;

		// Token: 0x04006C22 RID: 27682
		private string ThemeAppliedInWeb;

		// Token: 0x04006C23 RID: 27683
		private SolutionExporterTemporaryDirectory stagingArea;

		// Token: 0x04006C24 RID: 27684
		private SortedList<string, SPSolutionExporter.ExportPropertyBag> propertiesOfFolders;

		// Token: 0x04006C25 RID: 27685
		private Dictionary<Guid, string> listUrlByGuid;

		// Token: 0x04006C26 RID: 27686
		private List<string> filesGuidFixed;

		// Token: 0x04006C27 RID: 27687
		private SortedList<string, string> WorkFlowFields;

		// Token: 0x04006C28 RID: 27688
		private int MakeUnique = 1;

		// Token: 0x04006C29 RID: 27689
		private Action<string> SolutionPostProcessor;

		// Token: 0x04006C2A RID: 27690
		private static string xomlVersion = "XomlVersion=\"V1.0\"";

		// Token: 0x04006C2B RID: 27691
		private static string rulesVersion = "RulesVersion = \"V1.0\"";

		// Token: 0x04006C2C RID: 27692
		private static string workflowFormVersion = "WorkflowFormVersion = \"V0.0\"";

		// Token: 0x04006C2D RID: 27693
		private static string workflowInstantiationVersion = "Instantiation_FormURI Version= \"V0.0\"";

		// Token: 0x04006C2E RID: 27694
		private static string workflowAssociationVersion = "Association_FormURN Version= \"V0.0\"";

		// Token: 0x04006C2F RID: 27695
		private static string versionWFMatchExp = "XomlVersion=\"V\\d+\\.\\d{1}\"";

		// Token: 0x04006C30 RID: 27696
		private static string versionWFRulesExp = "RulesVersion=\"V\\d+\\.\\d{1}\"";

		// Token: 0x04006C31 RID: 27697
		private static string versionWFFormVersionExp = "WorkflowFormVersion=\"V\\d+\\.\\d{1}\"";

		// Token: 0x04006C32 RID: 27698
		private static string versionWFInstantiationExp = "Instantiation_FormURI Version=\"V\\d+\\.\\d{1}\"";

		// Token: 0x04006C33 RID: 27699
		private static string versionWFAssociationExp = "Association_FormURN Version=\"V\\d+\\.\\d{1}\"";

		// Token: 0x04006C34 RID: 27700
		internal static Regex rgWFVersion = new Regex(SPSolutionExporter.versionWFMatchExp);

		// Token: 0x04006C35 RID: 27701
		private static Regex rgWFRulesVersion = new Regex(SPSolutionExporter.versionWFRulesExp);

		// Token: 0x04006C36 RID: 27702
		private static Regex rgWFFormVersion = new Regex(SPSolutionExporter.versionWFFormVersionExp);

		// Token: 0x04006C37 RID: 27703
		private static Regex rgWFInstantiationVersion = new Regex(SPSolutionExporter.versionWFInstantiationExp);

		// Token: 0x04006C38 RID: 27704
		private static Regex rgWFAssociationVersion = new Regex(SPSolutionExporter.versionWFAssociationExp);

		// Token: 0x04006C39 RID: 27705
		private bool addWorkflowReceivers;

		// Token: 0x04006C3A RID: 27706
		private bool isExportingWorkflowServiceFolder;

		// Token: 0x04006C3B RID: 27707
		private Dictionary<string, string> workflowServiceFolderConfiguration;

		// Token: 0x04006C3C RID: 27708
		private string searchSettingsStatus = string.Empty;

		// Token: 0x04006C3D RID: 27709
		private bool searchSettingsListExists;

		// Token: 0x04006C3E RID: 27710
		private static string SolutionPostProcessorNameTemplate = "Method Name: {0}, AssemblyQualifiedName: {1}";

		// Token: 0x04006C3F RID: 27711
		private static readonly Guid AvoidNullReferenceExceptionKillSwitch = new Guid("3DFED809-EB32-4C66-A974-8EC1BD811910");

		// Token: 0x04006C40 RID: 27712
		private static readonly string[] s_excludedUrls = new string[] { "_catalogs/lt", "_catalogs/solutions", "_vti_pvt" };

		// Token: 0x04006C41 RID: 27713
		private static string[] s_excludedUrlRoots;

		// Token: 0x04006C42 RID: 27714
		private static string[] s_excludedUrlPrefixes;

		// Token: 0x020011FC RID: 4604
		private enum FileLevel
		{
			// Token: 0x04006C46 RID: 27718
			Published = 1,
			// Token: 0x04006C47 RID: 27719
			Draft
		}

		// Token: 0x020011FD RID: 4605
		public enum ExportMode
		{
			// Token: 0x04006C49 RID: 27721
			FullReuse,
			// Token: 0x04006C4A RID: 27722
			FullPortability
		}

		// Token: 0x020011FE RID: 4606
		private class ExportPropertyBag : Dictionary<string, object>
		{
			// Token: 0x0600B7F6 RID: 47094 RVA: 0x004ABCA0 File Offset: 0x004A9EA0
			public ExportPropertyBag(Hashtable properties, string _parentType, bool _includeItem, bool _isRootWebOnly)
			{
				foreach (object obj in properties)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					base.Add(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
				}
				this.ParentType = _parentType;
				this.IncludeItem = _includeItem;
				this.ListItemIndex = -1;
				this.IsRootWebOnly = _isRootWebOnly;
			}

			// Token: 0x0600B7F7 RID: 47095 RVA: 0x004ABD2C File Offset: 0x004A9F2C
			public ExportPropertyBag(Hashtable properties, string _parentType, bool _includeItem, int _listItemIndex, bool _isRootWebOnly)
			{
				foreach (object obj in properties)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					base.Add(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
				}
				this.ParentType = _parentType;
				this.IncludeItem = _includeItem;
				this.ListItemIndex = _listItemIndex;
				this.IsRootWebOnly = _isRootWebOnly;
			}

			// Token: 0x04006C4B RID: 27723
			public string ParentType;

			// Token: 0x04006C4C RID: 27724
			public bool IncludeItem;

			// Token: 0x04006C4D RID: 27725
			public int ListItemIndex;

			// Token: 0x04006C4E RID: 27726
			public bool IsRootWebOnly;
		}

		// Token: 0x020011FF RID: 4607
		private class ListItemExportSummaryInfo
		{
			// Token: 0x04006C4F RID: 27727
			public int ItemIndex;

			// Token: 0x04006C50 RID: 27728
			public string Url;

			// Token: 0x04006C51 RID: 27729
			public bool isFolder;

			// Token: 0x04006C52 RID: 27730
			public bool IsRootWebOnly;
		}

		// Token: 0x02001200 RID: 4608
		private class ListExportSummaryInfo
		{
			// Token: 0x04006C53 RID: 27731
			public string Title;

			// Token: 0x04006C54 RID: 27732
			public string Description;

			// Token: 0x04006C55 RID: 27733
			public Guid TemplateFeatureId;

			// Token: 0x04006C56 RID: 27734
			public Guid ID;

			// Token: 0x04006C57 RID: 27735
			public SPListTemplateType BaseTemplate;

			// Token: 0x04006C58 RID: 27736
			public string RootFolderUrl;

			// Token: 0x04006C59 RID: 27737
			public string SchemaFilePath;

			// Token: 0x04006C5A RID: 27738
			public int ItemCountExported;

			// Token: 0x04006C5B RID: 27739
			public string SerializeXml;

			// Token: 0x04006C5C RID: 27740
			public string DataSourceXml;

			// Token: 0x04006C5D RID: 27741
			public SortedList<string, SPSolutionExporter.ListFormOrViewFileExportSummaryInfo> FormPartitionRelativeFilePaths = new SortedList<string, SPSolutionExporter.ListFormOrViewFileExportSummaryInfo>();

			// Token: 0x04006C5E RID: 27742
			public SortedList<Guid, SPSolutionExporter.ListFormOrViewFileExportSummaryInfo> ViewPartitionRelativeFilePaths = new SortedList<Guid, SPSolutionExporter.ListFormOrViewFileExportSummaryInfo>();

			// Token: 0x04006C5F RID: 27743
			public SortedList<string, SPSolutionExporter.WorkflowAssociationExportSummaryInfo> WorkflowAssociationSummaryInfoEntries = new SortedList<string, SPSolutionExporter.WorkflowAssociationExportSummaryInfo>();

			// Token: 0x04006C60 RID: 27744
			public SortedList<string, SPSolutionExporter.ListItemExportSummaryInfo> ListItemSummaryInfoEntries = new SortedList<string, SPSolutionExporter.ListItemExportSummaryInfo>();

			// Token: 0x04006C61 RID: 27745
			public bool IsRootWebOnly;

			// Token: 0x04006C62 RID: 27746
			public List<SPSolutionExporter.EventReceiver> eventReceivers;
		}

		// Token: 0x02001201 RID: 4609
		private class ListFormOrViewFileExportSummaryInfo
		{
			// Token: 0x04006C63 RID: 27747
			public Guid Id;

			// Token: 0x04006C64 RID: 27748
			public string PartitionRelativeFilePath;

			// Token: 0x04006C65 RID: 27749
			public string PartitionedRelativeFilePath;

			// Token: 0x04006C66 RID: 27750
			public string formUrl;

			// Token: 0x04006C67 RID: 27751
			public string viewUrl;

			// Token: 0x04006C68 RID: 27752
			public bool WasExported;
		}

		// Token: 0x02001202 RID: 4610
		private class FeatureExportSummaryInfo
		{
			// Token: 0x04006C69 RID: 27753
			public Guid FeatureId = Guid.NewGuid();

			// Token: 0x04006C6A RID: 27754
			public string FeatureFileRelativePath;
		}

		// Token: 0x02001203 RID: 4611
		private class ListInstancesExportSummaryInfo : SPSolutionExporter.FeatureExportSummaryInfo
		{
			// Token: 0x04006C6B RID: 27755
			public int TotalWorkflowAssociations;

			// Token: 0x04006C6C RID: 27756
			public SortedList<string, SPSolutionExporter.ListExportSummaryInfo> ListExportSummaryInfoEntries = new SortedList<string, SPSolutionExporter.ListExportSummaryInfo>();
		}

		// Token: 0x02001204 RID: 4612
		private class WorkflowContentType
		{
			// Token: 0x04006C6D RID: 27757
			public SortedList<string, string> FieldRefs = new SortedList<string, string>();

			// Token: 0x04006C6E RID: 27758
			public string ContentTypeName;

			// Token: 0x04006C6F RID: 27759
			public string ContentTypeId;

			// Token: 0x04006C70 RID: 27760
			public string ContentTypeDescription;

			// Token: 0x04006C71 RID: 27761
			public string ContentTypeSchema;
		}

		// Token: 0x02001205 RID: 4613
		private class EventReceiver
		{
			// Token: 0x04006C72 RID: 27762
			public string Name;

			// Token: 0x04006C73 RID: 27763
			public SPEventReceiverSynchronization EventReceiverSynchronization;

			// Token: 0x04006C74 RID: 27764
			public SPEventReceiverType Type;

			// Token: 0x04006C75 RID: 27765
			public int SequenceNumber;

			// Token: 0x04006C76 RID: 27766
			public string Url;

			// Token: 0x04006C77 RID: 27767
			public string Assembly;

			// Token: 0x04006C78 RID: 27768
			public string Class;

			// Token: 0x04006C79 RID: 27769
			public string Data;

			// Token: 0x04006C7A RID: 27770
			public string Filter;

			// Token: 0x04006C7B RID: 27771
			public Guid SolutionId;

			// Token: 0x04006C7C RID: 27772
			public byte[] SourceId;

			// Token: 0x04006C7D RID: 27773
			public int SourceType;
		}

		// Token: 0x02001206 RID: 4614
		private class WebEventSummaryInfo : SPSolutionExporter.FeatureExportSummaryInfo
		{
		}

		// Token: 0x02001207 RID: 4615
		private class WorkflowAssociationExportSummaryInfo
		{
			// Token: 0x1700372B RID: 14123
			// (get) Token: 0x0600B800 RID: 47104 RVA: 0x004ABE45 File Offset: 0x004AA045
			public string SortedName
			{
				get
				{
					return this.Name + "_" + this.Id;
				}
			}

			// Token: 0x04006C7E RID: 27774
			public string Name;

			// Token: 0x04006C7F RID: 27775
			public string Description;

			// Token: 0x04006C80 RID: 27776
			public Guid Id;

			// Token: 0x04006C81 RID: 27777
			public Guid BaseId;

			// Token: 0x04006C82 RID: 27778
			public string ParentContentType;

			// Token: 0x04006C83 RID: 27779
			public string ParentListUrl;

			// Token: 0x04006C84 RID: 27780
			public bool HasParentWeb;

			// Token: 0x04006C85 RID: 27781
			public string TaskListUrl;

			// Token: 0x04006C86 RID: 27782
			public string TaskListTitle;

			// Token: 0x04006C87 RID: 27783
			public string HistoryListUrl;

			// Token: 0x04006C88 RID: 27784
			public string HistoryListTitle;

			// Token: 0x04006C89 RID: 27785
			public bool StatusColumnShown;

			// Token: 0x04006C8A RID: 27786
			public string InternalNameStatusField;

			// Token: 0x04006C8B RID: 27787
			public SPBasePermissions PermissionsManual;

			// Token: 0x04006C8C RID: 27788
			public string AssociationData;

			// Token: 0x04006C8D RID: 27789
			public bool IsRootWebOnly;

			// Token: 0x04006C8E RID: 27790
			public string ContentTypeName;

			// Token: 0x04006C8F RID: 27791
			public string ContentTypeId;

			// Token: 0x04006C90 RID: 27792
			public int Configuration;
		}

		// Token: 0x02001208 RID: 4616
		private class WorkflowExportSummaryInfo : SPSolutionExporter.FeatureExportSummaryInfo
		{
			// Token: 0x04006C91 RID: 27793
			public SortedList<string, SPSolutionExporter.WorkflowAssociationExportSummaryInfo> WebWorkflowAssociationSummaryInfoEntries = new SortedList<string, SPSolutionExporter.WorkflowAssociationExportSummaryInfo>();
		}

		// Token: 0x02001209 RID: 4617
		private class CustomActionExportSummaryInfo : SPSolutionExporter.FeatureExportSummaryInfo
		{
		}

		// Token: 0x0200120A RID: 4618
		private class WebWebPart
		{
			// Token: 0x04006C92 RID: 27794
			public Guid Id;

			// Token: 0x04006C93 RID: 27795
			public Guid? ListId;

			// Token: 0x04006C94 RID: 27796
			public Guid? WebId;

			// Token: 0x04006C95 RID: 27797
			public byte? Type;

			// Token: 0x04006C96 RID: 27798
			public int? Flags;

			// Token: 0x04006C97 RID: 27799
			public string DisplayName;

			// Token: 0x04006C98 RID: 27800
			public int? Version;

			// Token: 0x04006C99 RID: 27801
			public string Url;

			// Token: 0x04006C9A RID: 27802
			public int? PartOrder;

			// Token: 0x04006C9B RID: 27803
			public string ZoneId;

			// Token: 0x04006C9C RID: 27804
			public bool IsIncluded;

			// Token: 0x04006C9D RID: 27805
			public int FrameSet;

			// Token: 0x04006C9E RID: 27806
			public string Assembly;

			// Token: 0x04006C9F RID: 27807
			public string Class;

			// Token: 0x04006CA0 RID: 27808
			public string Source;

			// Token: 0x04006CA1 RID: 27809
			public byte[] View;

			// Token: 0x04006CA2 RID: 27810
			public Guid? WebpartTypeId;

			// Token: 0x04006CA3 RID: 27811
			public Guid? SolutionId;

			// Token: 0x04006CA4 RID: 27812
			public byte[] AllUsersProperties;

			// Token: 0x04006CA5 RID: 27813
			public byte[] PerUserProperties;

			// Token: 0x04006CA6 RID: 27814
			public string WebPartIdProperty;
		}

		// Token: 0x0200120B RID: 4619
		private class FileListGuid
		{
			// Token: 0x04006CA7 RID: 27815
			public Guid ListGuid;

			// Token: 0x04006CA8 RID: 27816
			public string ListUrl;
		}

		// Token: 0x0200120C RID: 4620
		[Flags]
		private enum ExportFileFlags
		{
			// Token: 0x04006CAA RID: 27818
			Min = 0,
			// Token: 0x04006CAB RID: 27819
			None = 0,
			// Token: 0x04006CAC RID: 27820
			SuppressIfExists = 1,
			// Token: 0x04006CAD RID: 27821
			SuppressIfNotCustomized = 2,
			// Token: 0x04006CAE RID: 27822
			KeepInNotExportedCollectionIfContainsNonViewWebParts = 4,
			// Token: 0x04006CAF RID: 27823
			Max = 7
		}

		// Token: 0x0200120D RID: 4621
		private class ModuleFileExportSummaryInfo
		{
			// Token: 0x04006CB0 RID: 27824
			public string FeatureRelativePath;

			// Token: 0x04006CB1 RID: 27825
			public SPSolutionExporter.SPFileInfo FileInfo;
		}

		// Token: 0x0200120E RID: 4622
		private class ModuleFolderExportSummaryInfo
		{
			// Token: 0x04006CB2 RID: 27826
			public string RelativeUrl;

			// Token: 0x04006CB3 RID: 27827
			public string RelativePath;

			// Token: 0x04006CB4 RID: 27828
			public string SetupPath;

			// Token: 0x04006CB5 RID: 27829
			public bool IncludeHyperlinkBaseUrl;

			// Token: 0x04006CB6 RID: 27830
			public SortedList<string, SPSolutionExporter.ModuleFileExportSummaryInfo> CustomizedFileSummaryInfoEntries = new SortedList<string, SPSolutionExporter.ModuleFileExportSummaryInfo>();

			// Token: 0x04006CB7 RID: 27831
			public SortedList<string, SPSolutionExporter.ModuleFileExportSummaryInfo> UncustomizedFileSummaryInfoEntries = new SortedList<string, SPSolutionExporter.ModuleFileExportSummaryInfo>();

			// Token: 0x04006CB8 RID: 27832
			public bool IsRootWebOnly;
		}

		// Token: 0x0200120F RID: 4623
		private class ModuleExportSummaryInfo : SPSolutionExporter.FeatureExportSummaryInfo
		{
			// Token: 0x0600B808 RID: 47112 RVA: 0x004ABEBC File Offset: 0x004AA0BC
			public void AddFile(SPSolutionExporter.SPFileInfo fileInfo, string fileFeatureRelativePath)
			{
				SPSolutionExporter.ModuleFileExportSummaryInfo moduleFileExportSummaryInfo = new SPSolutionExporter.ModuleFileExportSummaryInfo();
				moduleFileExportSummaryInfo.FeatureRelativePath = fileFeatureRelativePath;
				moduleFileExportSummaryInfo.FileInfo = fileInfo;
				string text = string.Empty;
				if (!string.IsNullOrEmpty(moduleFileExportSummaryInfo.FileInfo.SetupPath))
				{
					text = Path.GetDirectoryName(moduleFileExportSummaryInfo.FileInfo.SetupPath);
				}
				SPSolutionExporter.ModuleFolderExportSummaryInfo moduleFolderExportSummaryInfo = null;
				if (!this.FolderSummaryInfoEntries.TryGetValue(fileInfo.FolderUrl + "nah" + text, out moduleFolderExportSummaryInfo))
				{
					moduleFolderExportSummaryInfo = new SPSolutionExporter.ModuleFolderExportSummaryInfo();
					moduleFolderExportSummaryInfo.RelativeUrl = fileInfo.FolderUrl;
					moduleFolderExportSummaryInfo.RelativePath = SPSolutionExporter.ConvertWebRelativeUrlToRelativePath(moduleFolderExportSummaryInfo.RelativeUrl);
					moduleFolderExportSummaryInfo.SetupPath = fileInfo.SetupPath;
					if (!this.FolderSummaryInfoEntries.ContainsKey(moduleFolderExportSummaryInfo.RelativeUrl + "nah" + text))
					{
						this.FolderSummaryInfoEntries.Add(moduleFolderExportSummaryInfo.RelativeUrl + "nah" + text, moduleFolderExportSummaryInfo);
					}
				}
				if (fileInfo.HasFowardLinks || fileInfo.HasFileWithBlobWebPart)
				{
					moduleFolderExportSummaryInfo.IncludeHyperlinkBaseUrl = true;
				}
				if (!moduleFolderExportSummaryInfo.IsRootWebOnly)
				{
					moduleFolderExportSummaryInfo.IsRootWebOnly = fileInfo.IsRootWebOnly;
				}
				if (fileInfo.CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
				{
					moduleFolderExportSummaryInfo.UncustomizedFileSummaryInfoEntries.Add(moduleFileExportSummaryInfo.FileInfo.Url.Trim().ToLower(CultureInfo.InvariantCulture) + "nah" + text, moduleFileExportSummaryInfo);
					return;
				}
				moduleFolderExportSummaryInfo.CustomizedFileSummaryInfoEntries.Add(moduleFileExportSummaryInfo.FileInfo.Url.Trim().ToLower(CultureInfo.InvariantCulture) + "nah" + text, moduleFileExportSummaryInfo);
			}

			// Token: 0x04006CB9 RID: 27833
			public SortedList<string, SPSolutionExporter.ModuleFolderExportSummaryInfo> FolderSummaryInfoEntries = new SortedList<string, SPSolutionExporter.ModuleFolderExportSummaryInfo>();
		}

		// Token: 0x02001210 RID: 4624
		private class ListViewWebpartSummaryInfo
		{
			// Token: 0x04006CBA RID: 27834
			public object DisplayName;

			// Token: 0x04006CBB RID: 27835
			public bool DefaultView;

			// Token: 0x04006CBC RID: 27836
			public object BaseViewID;

			// Token: 0x04006CBD RID: 27837
			public object viewType;

			// Token: 0x04006CBE RID: 27838
			public string viewContentType;

			// Token: 0x04006CBF RID: 27839
			public string WebPartZoneID;

			// Token: 0x04006CC0 RID: 27840
			public int WebPartOrder;

			// Token: 0x04006CC1 RID: 27841
			public object Hidden;

			// Token: 0x04006CC2 RID: 27842
			public object List;

			// Token: 0x04006CC3 RID: 27843
			public string viewUrl;

			// Token: 0x04006CC4 RID: 27844
			public SPView View;
		}

		// Token: 0x02001211 RID: 4625
		private class WebPartSummaryInfo
		{
			// Token: 0x04006CC5 RID: 27845
			public Guid WebpartStorageKey;

			// Token: 0x04006CC6 RID: 27846
			public string WebPartID;

			// Token: 0x04006CC7 RID: 27847
			public int ZoneIndex;

			// Token: 0x04006CC8 RID: 27848
			public string ZoneId;

			// Token: 0x04006CC9 RID: 27849
			public string SerializedXml;

			// Token: 0x04006CCA RID: 27850
			public bool IsView;

			// Token: 0x04006CCB RID: 27851
			public bool DoEmitBlob;

			// Token: 0x04006CCC RID: 27852
			public bool EmitInSchema;

			// Token: 0x04006CCD RID: 27853
			public Guid ViewID;

			// Token: 0x04006CCE RID: 27854
			public SPSolutionExporter.ListViewWebpartSummaryInfo ViewWebPart;

			// Token: 0x04006CCF RID: 27855
			public SPSolutionExporter.WebWebPart BlobWebpart;

			// Token: 0x04006CD0 RID: 27856
			public string FileUrl;

			// Token: 0x04006CD1 RID: 27857
			public bool HasAttachedOrNonPersonalized;
		}

		// Token: 0x02001212 RID: 4626
		private class SPFileInfo
		{
			// Token: 0x04006CD2 RID: 27858
			public string FileName;

			// Token: 0x04006CD3 RID: 27859
			public string OldFileName;

			// Token: 0x04006CD4 RID: 27860
			public bool InDocumentLibrary;

			// Token: 0x04006CD5 RID: 27861
			public bool IsDocumentTemplate;

			// Token: 0x04006CD6 RID: 27862
			public long Length;

			// Token: 0x04006CD7 RID: 27863
			public string Url;

			// Token: 0x04006CD8 RID: 27864
			public string OldUrl;

			// Token: 0x04006CD9 RID: 27865
			public string FolderUrl;

			// Token: 0x04006CDA RID: 27866
			public string SetupPath;

			// Token: 0x04006CDB RID: 27867
			public SPCustomizedPageStatus CustomizedPageStatus;

			// Token: 0x04006CDC RID: 27868
			public bool IsFormOrViewForList;

			// Token: 0x04006CDD RID: 27869
			public bool FileHasItem;

			// Token: 0x04006CDE RID: 27870
			public bool DidGuidFixUp;

			// Token: 0x04006CDF RID: 27871
			public bool ShouldExcludePhysicalFile;

			// Token: 0x04006CE0 RID: 27872
			public bool HasFowardLinks;

			// Token: 0x04006CE1 RID: 27873
			public bool HasFileWithBlobWebPart;

			// Token: 0x04006CE2 RID: 27874
			public bool SkipFile;

			// Token: 0x04006CE3 RID: 27875
			public SortedList<string, SPSolutionExporter.WebPartSummaryInfo> WebParts = new SortedList<string, SPSolutionExporter.WebPartSummaryInfo>();

			// Token: 0x04006CE4 RID: 27876
			public Guid ListId;

			// Token: 0x04006CE5 RID: 27877
			public SPSolutionExporter.ExportPropertyBag FileProperties;

			// Token: 0x04006CE6 RID: 27878
			public bool IsRootWebOnly;
		}

		// Token: 0x02001213 RID: 4627
		private class ContentTypesExportSummaryInfo : SPSolutionExporter.FeatureExportSummaryInfo
		{
			// Token: 0x04006CE7 RID: 27879
			public SortedList<string, SPSolutionExporter.ContentTypeExportSummaryInfo> ContentTypeExportSummaryInfoEntries = new SortedList<string, SPSolutionExporter.ContentTypeExportSummaryInfo>();
		}

		// Token: 0x02001214 RID: 4628
		private class ContentTypeExportSummaryInfo
		{
			// Token: 0x1700372C RID: 14124
			// (get) Token: 0x0600B80E RID: 47118 RVA: 0x004AC072 File Offset: 0x004AA272
			public string SortedName
			{
				get
				{
					return this.Name + "_" + this.Id.ToString();
				}
			}

			// Token: 0x04006CE8 RID: 27880
			public SPContentTypeId Id;

			// Token: 0x04006CE9 RID: 27881
			public string Name;

			// Token: 0x04006CEA RID: 27882
			public string SchemaXml;
		}

		// Token: 0x02001215 RID: 4629
		private class FieldsExportSummaryInfo : SPSolutionExporter.FeatureExportSummaryInfo
		{
			// Token: 0x04006CEB RID: 27883
			public SortedList<string, SPSolutionExporter.FieldExportSummaryInfo> FieldExportSummaryInfoEntries = new SortedList<string, SPSolutionExporter.FieldExportSummaryInfo>();
		}

		// Token: 0x02001216 RID: 4630
		private class FieldExportSummaryInfo
		{
			// Token: 0x1700372D RID: 14125
			// (get) Token: 0x0600B811 RID: 47121 RVA: 0x004AC0B0 File Offset: 0x004AA2B0
			public string SortedName
			{
				get
				{
					return this.Name + "_" + this.Id.ToString();
				}
			}

			// Token: 0x04006CEC RID: 27884
			public Guid Id;

			// Token: 0x04006CED RID: 27885
			public string Name;

			// Token: 0x04006CEE RID: 27886
			public string SchemaXml;
		}

		// Token: 0x02001217 RID: 4631
		private class SiteTemplateExportSummaryInfo : SPSolutionExporter.FeatureExportSummaryInfo
		{
		}

		// Token: 0x02001218 RID: 4632
		// (Invoke) Token: 0x0600B815 RID: 47125
		internal delegate Guid SolutionExportMethod(string temporaryFile, SolutionExporterTemporaryDirectory stagingArea);

		// Token: 0x02001219 RID: 4633
		[Flags]
		private enum UrlComparison
		{
			// Token: 0x04006CF0 RID: 27888
			ExactRoot = 1,
			// Token: 0x04006CF1 RID: 27889
			Exact = 2,
			// Token: 0x04006CF2 RID: 27890
			Prefix = 4
		}
	}
}
