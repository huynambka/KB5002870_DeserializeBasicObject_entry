using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities.Cab;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026C9 RID: 9929
	[Guid("0C62AD30-C217-437e-8309-BBC16724A8F4")]
	internal class SharePointLinkReplace : SPPersistedObject
	{
		// Token: 0x06017F02 RID: 98050 RVA: 0x0090D8FA File Offset: 0x0090BAFA
		public SharePointLinkReplace()
			: this(null, null)
		{
		}

		// Token: 0x06017F03 RID: 98051 RVA: 0x0090D904 File Offset: 0x0090BB04
		public SharePointLinkReplace(Uri findUrl, Uri replaceUrl)
			: base("LinkReplace", SPFarm.Local)
		{
			this._findUri = findUrl;
			this._replaceUri = replaceUrl;
		}

		// Token: 0x06017F04 RID: 98052 RVA: 0x0090D92F File Offset: 0x0090BB2F
		internal void StartTimerJob(SPWebApplication webApp)
		{
			if (webApp == null)
			{
				throw new ArgumentNullException();
			}
			this._level = SharePointLinkReplace.OperationLevel.WebApplication;
			this._contextWebApp = webApp;
			this.StartTimerInternal();
		}

		// Token: 0x06017F05 RID: 98053 RVA: 0x0090D954 File Offset: 0x0090BB54
		internal void StartTimerJob(SPContentDatabase contentDB)
		{
			if (contentDB == null)
			{
				throw new ArgumentNullException();
			}
			this._level = SharePointLinkReplace.OperationLevel.ContentDatabase;
			this._target = contentDB.Id;
			this._contextWebApp = contentDB.WebApplication;
			this.StartTimerInternal();
		}

		// Token: 0x06017F06 RID: 98054 RVA: 0x0090D98A File Offset: 0x0090BB8A
		internal void StartTimerJob(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException();
			}
			this._level = SharePointLinkReplace.OperationLevel.SiteCollection;
			this._target = site.ID;
			this._contextWebApp = site.WebApplication;
			this.StartTimerInternal();
		}

		// Token: 0x06017F07 RID: 98055 RVA: 0x0090D9BC File Offset: 0x0090BBBC
		private void StartTimerInternal()
		{
			string @string = SPResource.GetString("LinkReplaceTimerJobName", new object[0]);
			IEnumerator<SPJobDefinition> enumerator = this._contextWebApp.JobDefinitions.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Name.Equals(@string, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(946697314U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "Cannot perform the action request because an existing Form Library URL Repair timer job is still running. You can manage timer jobs from Central Administration or by using SPTimerJob cmdlets.");
					throw new SharePointLinkReplace.LinkReplaceException("Cannot perform the action request because an existing Form Library URL Repair timer job is still running. You can manage timer jobs from Central Administration or by using SPTimerJob cmdlets.");
				}
			}
			SharePointLinkReplace sharePointLinkReplace = (SharePointLinkReplace)SPFarm.Local.GetObject("LinkReplace", SPFarm.Local.Id, Type.GetType(this.TypeName));
			if (sharePointLinkReplace != null)
			{
				sharePointLinkReplace.Delete();
			}
			this.Update();
			LinkReplaceTimerJob linkReplaceTimerJob = new LinkReplaceTimerJob(@string, this._contextWebApp, base.Id);
			linkReplaceTimerJob.Schedule = new SPOneTimeSchedule(DateTime.Now);
			if (this._scan)
			{
				ULS.SendTraceTag(946697315U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "Form Library URL Repair Tool running in SCAN mode - no files will be modified. Finding instances of {0} that would be replaced with {1}.", new object[]
				{
					this._findUri.ToString(),
					this._replaceUri.ToString()
				});
			}
			else
			{
				ULS.SendTraceTag(946697316U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "Form Library URL Repair Tool running in FIX mode - updating all instances of {0} to {1}.", new object[]
				{
					this._findUri.ToString(),
					this._replaceUri.ToString()
				});
			}
			linkReplaceTimerJob.Update();
		}

		// Token: 0x06017F08 RID: 98056 RVA: 0x0090DB18 File Offset: 0x0090BD18
		internal bool ShouldSkipContentDatabase(SPContentDatabase contentDB)
		{
			SPContentDatabase spcontentDatabase;
			switch (this._level)
			{
			case SharePointLinkReplace.OperationLevel.WebApplication:
				spcontentDatabase = contentDB;
				break;
			case SharePointLinkReplace.OperationLevel.ContentDatabase:
				spcontentDatabase = (SPContentDatabase)SPFarm.Local.GetObject(this._target);
				break;
			case SharePointLinkReplace.OperationLevel.SiteCollection:
				spcontentDatabase = new SPSite(this._target).ContentDatabase;
				break;
			default:
				spcontentDatabase = null;
				break;
			}
			return !(spcontentDatabase == contentDB);
		}

		// Token: 0x06017F09 RID: 98057 RVA: 0x0090DB7D File Offset: 0x0090BD7D
		internal bool ShouldSkipSite(SPSite site)
		{
			return site.WebApplication.IsAdministrationWebApplication || this.ShouldSkipContentDatabase(site.ContentDatabase) || (this._level == SharePointLinkReplace.OperationLevel.SiteCollection && site.ID != this._target);
		}

		// Token: 0x06017F0A RID: 98058 RVA: 0x0090DBC0 File Offset: 0x0090BDC0
		internal bool DoReplaceInternal(SPSite site)
		{
			ULS.SendTraceTag(946697271U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "Processing site collection {0}", new object[] { site.Url });
			this._processedXsnList = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			foreach (object obj in site.AllWebs)
			{
				SPWeb spweb = (SPWeb)obj;
				using (spweb)
				{
					try
					{
						this.ProcessWeb(spweb);
					}
					catch (UnauthorizedAccessException)
					{
						ULS.SendTraceTag(1651270195U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "Skipping web {0} due to insufficient permissions.", new object[] { spweb.Url });
					}
				}
			}
			return true;
		}

		// Token: 0x06017F0B RID: 98059 RVA: 0x0090DCAC File Offset: 0x0090BEAC
		private void ProcessWeb(SPWeb web)
		{
			ULS.SendTraceTag(1651270196U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "Processing site {0}", new object[] { web.Url });
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				this.FixList(splist);
				foreach (object obj2 in splist.ContentTypes)
				{
					SPContentType spcontentType = (SPContentType)obj2;
					this.FixContentType(spcontentType);
				}
			}
			foreach (object obj3 in web.ContentTypes)
			{
				SPContentType spcontentType2 = (SPContentType)obj3;
				this.FixContentType(spcontentType2);
			}
		}

		// Token: 0x170073C6 RID: 29638
		// (get) Token: 0x06017F0C RID: 98060 RVA: 0x0090DDD4 File Offset: 0x0090BFD4
		// (set) Token: 0x06017F0D RID: 98061 RVA: 0x0090DDDC File Offset: 0x0090BFDC
		internal bool Scan
		{
			get
			{
				return this._scan;
			}
			set
			{
				this._scan = value;
			}
		}

		// Token: 0x06017F0E RID: 98062 RVA: 0x0090DDE8 File Offset: 0x0090BFE8
		internal void FixList(SPList list)
		{
			try
			{
				if (list.BaseTemplate == SPListTemplateType.XMLForm || list.BaseTemplate == SPListTemplateType.DocumentLibrary)
				{
					string documentTemplateUrl = ((SPDocumentLibrary)list).DocumentTemplateUrl;
					if (documentTemplateUrl != null && documentTemplateUrl.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
					{
						SPFile file = list.ParentWeb.GetFile(documentTemplateUrl);
						this.FixXSNFile(file);
					}
				}
				else if (list.BaseTemplate == SPListTemplateType.DataConnectionLibrary)
				{
					Stack stack = new Stack();
					stack.Push(list.RootFolder);
					while (stack.Count > 0)
					{
						SPFolder spfolder = (SPFolder)stack.Pop();
						foreach (object obj in spfolder.SubFolders)
						{
							SPFolder spfolder2 = (SPFolder)obj;
							stack.Push(spfolder2);
						}
						foreach (object obj2 in spfolder.Files)
						{
							SPFile spfile = (SPFile)obj2;
							if (string.Compare(Path.GetExtension(spfile.Url), ".aspx", StringComparison.OrdinalIgnoreCase) != 0)
							{
								this.FixUDCFile(spfile);
							}
						}
					}
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(946697317U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x06017F0F RID: 98063 RVA: 0x0090DFA4 File Offset: 0x0090C1A4
		private void FixXSNFile(SPFile fileTemplate)
		{
			string text = null;
			try
			{
				if (fileTemplate == null || !fileTemplate.Url.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
				if (fileTemplate.CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
				{
					return;
				}
				text = SPUtility.ConcatUrls(fileTemplate.ParentFolder.ParentWeb.Url, fileTemplate.Url);
				if (this._processedXsnList.ContainsKey(text))
				{
					return;
				}
				ULS.SendTraceTag(946697318U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "Processing form template {0}", new object[] { text });
				byte[] array = fileTemplate.OpenBinary();
				if (SharePointLinkReplace.BinaryHasDigitalSig(array))
				{
					ULS.SendTraceTag(946697320U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "Skipping signed form template {0}", new object[] { text });
					return;
				}
				byte[] array2 = null;
				bool flag = false;
				string text2 = string.Empty;
				text2 = fileTemplate.ServerRelativeUrl;
				try
				{
					array2 = this.FixXSNBinary(array, text2, ref flag);
				}
				catch (SharePointLinkReplace.IRMException)
				{
					ULS.SendTraceTag(946697322U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "The following form template is protected by using Information Rights Management and will be skipped: {0}", new object[] { text });
					return;
				}
				if (flag && !this._scan)
				{
					try
					{
						fileTemplate.SaveBinary(array2);
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(946697325U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "The following form template could not be updated: {0}. The system returned the following error: {1}", new object[] { text, ex.Message });
					}
				}
			}
			catch (IOException ex2)
			{
				ULS.SendTraceTag(1681157733U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", new object[] { ex2.Message });
			}
			catch (SPException ex3)
			{
				ULS.SendTraceTag(946697327U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", new object[] { ex3.Message });
			}
			catch (SharePointLinkReplace.LinkReplaceException ex4)
			{
				ULS.SendTraceTag(1681157734U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", new object[] { ex4.Message });
			}
			if (!string.IsNullOrEmpty(text))
			{
				this._processedXsnList.Add(text, string.Empty);
			}
		}

		// Token: 0x06017F10 RID: 98064 RVA: 0x0090E224 File Offset: 0x0090C424
		private void FixUDCFile(SPFile udcFile)
		{
			Stream stream = null;
			bool flag = false;
			Stream stream2 = null;
			try
			{
				SPModerationStatusType spmoderationStatusType = SPModerationStatusType.Pending;
				string text = "";
				string text2 = SPUtility.ConcatUrls(udcFile.ParentFolder.ParentWeb.Url, udcFile.Url);
				ULS.SendTraceTag(946697334U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "Processing data connection file {0}", new object[] { text2 });
				if (udcFile.Item.ModerationInformation != null)
				{
					spmoderationStatusType = udcFile.Item.ModerationInformation.Status;
					text = udcFile.Item.ModerationInformation.Comment;
				}
				try
				{
					stream = udcFile.OpenBinaryStream();
					stream2 = this.FixUdcXML(stream, text2, ref flag);
				}
				catch (SharePointLinkReplace.IRMException)
				{
					ULS.SendTraceTag(1681157736U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "The following form template is protected by using Information Rights Management and will be skipped: {0}", new object[] { text2 });
					return;
				}
				if (!this._scan && flag && stream2 != null)
				{
					if (udcFile.CheckOutType == SPFile.SPCheckOutType.None)
					{
						bool forceCheckout = udcFile.Item.ParentList.ForceCheckout;
						if (forceCheckout)
						{
							udcFile.CheckOut();
						}
						udcFile.SaveBinary(stream2);
						SPListItem itemById = udcFile.Item.ParentList.GetItemById(udcFile.Item.ID);
						if (itemById != null && itemById.ModerationInformation != null && (itemById.ModerationInformation.Status != spmoderationStatusType || text != itemById.ModerationInformation.Comment))
						{
							itemById.ModerationInformation.Status = spmoderationStatusType;
							itemById.ModerationInformation.Comment = text;
							itemById.Update();
						}
						if (forceCheckout)
						{
							udcFile.CheckIn(string.Empty);
						}
					}
					else
					{
						ULS.SendTraceTag(1651270197U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Verbose, "Skipping file {0} since it is currently checked out.", new object[] { udcFile.Name });
					}
				}
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(1681157737U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", new object[] { ex.Message });
			}
			catch (SPException ex2)
			{
				ULS.SendTraceTag(946697328U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", new object[] { ex2.Message });
			}
			catch (SharePointLinkReplace.LinkReplaceException ex3)
			{
				ULS.SendTraceTag(1681157738U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", new object[] { ex3.Message });
			}
			finally
			{
				if (stream2 != null)
				{
					stream2.Close();
				}
				if (stream != null)
				{
					stream.Close();
				}
			}
		}

		// Token: 0x06017F11 RID: 98065 RVA: 0x0090E508 File Offset: 0x0090C708
		private static bool IsContentTypeInCorrectSiteCollection(SPContentType contentType, string templateUrl)
		{
			string text = null;
			try
			{
				using (SPSite spsite = new SPSite(templateUrl))
				{
					text = spsite.Url;
				}
			}
			catch (FileNotFoundException)
			{
				return false;
			}
			catch (SPException)
			{
				return false;
			}
			string text2;
			if (contentType.ParentList != null)
			{
				text2 = contentType.ParentList.ParentWeb.Site.Url;
			}
			else
			{
				if (contentType.ParentWeb == null)
				{
					throw new SharePointLinkReplace.LinkReplaceException();
				}
				text2 = contentType.ParentWeb.Site.Url;
			}
			return text2.Equals(text);
		}

		// Token: 0x06017F12 RID: 98066 RVA: 0x0090E5B4 File Offset: 0x0090C7B4
		internal void FixContentType(SPContentType contentType)
		{
			bool flag = false;
			try
			{
				if (contentType != null)
				{
					if (!string.IsNullOrEmpty(contentType.DocumentTemplateUrl))
					{
						if (contentType.Parent.Id.Equals(SPBuiltInContentTypeId.XMLDocument) && string.Compare(Path.GetExtension(contentType.DocumentTemplateUrl), ".xsn", StringComparison.OrdinalIgnoreCase) == 0)
						{
							if (contentType.ParentList == null)
							{
								ULS.SendTraceTag(946697329U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "Processing content type {0} on site {1}", new object[]
								{
									contentType.Name,
									contentType.ParentWeb.Url
								});
							}
							else if (ULS.ShouldTrace(SharePointLinkReplace.UlsCategory, ULSTraceLevel.Verbose))
							{
								ULS.SendTraceTag(946697330U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "Processing content type {0} on list {1}", new object[]
								{
									contentType.Name,
									contentType.ParentList.ParentWebUrl + "/" + contentType.ParentList.RootFolder
								});
							}
							string text = contentType.DocumentTemplateUrl;
							string text2 = text;
							if (text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
							{
								bool flag2 = false;
								text = this.PerformReplace(text, true, ref flag2);
								string text3 = SharePointLinkReplace.MakeRelative(text, ref flag2);
								flag = SharePointLinkReplace.IsContentTypeInCorrectSiteCollection(contentType, text);
								if (!flag2 || !flag || this._scan)
								{
									goto IL_01C9;
								}
								try
								{
									contentType.DocumentTemplate = text3;
									contentType.Update(contentType.ParentList == null);
									goto IL_01C9;
								}
								catch (SPException ex)
								{
									ULS.SendTraceTag(946697331U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "The following form template could not be updated: {0}. The system returned the following error: {1}", new object[] { text2, ex.Message });
									goto IL_01C9;
								}
							}
							if (text.StartsWith("/", StringComparison.Ordinal))
							{
								text = contentType.ParentWeb.Site.MakeFullUrl(text);
								flag = SharePointLinkReplace.IsContentTypeInCorrectSiteCollection(contentType, text);
							}
							IL_01C9:
							if (!string.IsNullOrEmpty(text) && flag && !this._processedXsnList.ContainsKey(text))
							{
								this.FixXSN(text, contentType.ParentWeb.Site);
							}
						}
						string text4 = contentType.XmlDocuments["http://schemas.microsoft.com/office/2006/metadata/customXsn"];
						if (!string.IsNullOrEmpty(text4))
						{
							XmlDocument xmlDocument = new XmlDocument();
							using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text4)))
							{
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader);
							}
							if (xmlDocument != null)
							{
								bool flag3 = false;
								XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
								xmlNamespaceManager.AddNamespace("cust", "http://schemas.microsoft.com/office/2006/metadata/customXsn");
								XmlNode xmlNode = xmlDocument.SelectSingleNode("/cust:customXsn/cust:xsnLocation", xmlNamespaceManager);
								if (xmlNode != null)
								{
									string text5 = xmlNode.InnerText;
									text5 = this.PerformReplace(text5, true, ref flag3);
									flag = SharePointLinkReplace.IsContentTypeInCorrectSiteCollection(contentType, text5);
									if (flag3 && flag && !this._scan)
									{
										xmlNode.InnerText = text5;
										contentType.XmlDocuments.Delete("http://schemas.microsoft.com/office/2006/metadata/customXsn");
										contentType.XmlDocuments.Add(xmlDocument);
										contentType.Update();
									}
									if (!string.IsNullOrEmpty(text5) && flag && !this._processedXsnList.ContainsKey(text5))
									{
										this.FixXSN(text5, contentType.ParentWeb.Site);
									}
								}
							}
						}
					}
				}
			}
			catch (SPException ex2)
			{
				ULS.SendTraceTag(946697332U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", new object[] { ex2.Message });
			}
			catch (SharePointLinkReplace.LinkReplaceException ex3)
			{
				ULS.SendTraceTag(1681157739U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", new object[] { ex3.Message });
			}
		}

		// Token: 0x06017F13 RID: 98067 RVA: 0x0090E994 File Offset: 0x0090CB94
		private void FixXSN(string xsnLocation, SPSite contextSite)
		{
			if (string.IsNullOrEmpty(xsnLocation))
			{
				return;
			}
			try
			{
				Uri uri;
				if (xsnLocation.StartsWith("/", StringComparison.Ordinal))
				{
					uri = new Uri(contextSite.MakeFullUrl(xsnLocation));
				}
				else
				{
					uri = new Uri(xsnLocation);
				}
				using (SPSite spsite = new SPSite(uri.ToString()))
				{
					using (SPWeb spweb = spsite.OpenWeb())
					{
						SPFile file = spweb.GetFile(xsnLocation);
						if (file != null && file.Exists)
						{
							this.FixXSNFile(file);
						}
					}
				}
			}
			catch (UriFormatException)
			{
				ULS.SendTraceTag(1681157740U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "Invalid Url {0} for accessing SPFile.", new object[] { xsnLocation });
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(946697333U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "The following form template does not exist or could not be opened: {0}. The system returned the following error: {1}", new object[] { xsnLocation, ex.Message });
			}
		}

		// Token: 0x06017F14 RID: 98068 RVA: 0x0090EAA8 File Offset: 0x0090CCA8
		private byte[] FixXSNBinary(byte[] originalCabBinary, string fileRelativeUrl, ref bool fChanged)
		{
			Stream stream = new MemoryStream(originalCabBinary, false);
			Stream stream2 = null;
			using (CabinetExtractor cabinetExtractor = new CabinetExtractor())
			{
				stream2 = cabinetExtractor.Extract(stream, "manifest.xsf");
			}
			Stream stream3 = this.FixManifestXML(stream2, fileRelativeUrl, ref fChanged);
			if (!this._scan && fChanged && stream3 != null)
			{
				Stream stream4 = SharePointLinkReplace.GenenerateFixedXSNCab(stream, stream3);
				stream3.Close();
				stream4.Seek(0L, SeekOrigin.Begin);
				byte[] array = new byte[stream4.Length];
				BinaryReader binaryReader = new BinaryReader(stream4);
				binaryReader.Read(array, 0, Convert.ToInt32(stream4.Length));
				stream4.Close();
				return array;
			}
			if (stream3 != null)
			{
				stream3.Close();
			}
			return null;
		}

		// Token: 0x06017F15 RID: 98069 RVA: 0x0090EB64 File Offset: 0x0090CD64
		private static Stream GenenerateFixedXSNCab(Stream originalCabStream, Stream newManifestStream)
		{
			MemoryStream memoryStream = new MemoryStream();
			using (CabinetExtractor cabinetExtractor = new CabinetExtractor())
			{
				IList<CabinetFileInfo> fileInfo = cabinetExtractor.GetFileInfo(originalCabStream);
				List<string> list = new List<string>(fileInfo.Count);
				Dictionary<string, CabinetFileInfo> dictionary = new Dictionary<string, CabinetFileInfo>(fileInfo.Count, StringComparer.OrdinalIgnoreCase);
				foreach (CabinetFileInfo cabinetFileInfo in fileInfo)
				{
					dictionary.Add(cabinetFileInfo.Name, cabinetFileInfo);
					list.Add(cabinetFileInfo.Name);
				}
				using (CabinetCreator cabinetCreator = new CabinetCreator())
				{
					cabinetCreator.Create(new SharePointLinkReplace.CabinetCreatorHelper(memoryStream, newManifestStream, originalCabStream, dictionary, cabinetExtractor), list.ToArray());
				}
			}
			return memoryStream;
		}

		// Token: 0x06017F16 RID: 98070 RVA: 0x0090EC4C File Offset: 0x0090CE4C
		private Stream FixManifestXML(Stream fileStream, string fileRelativeUrl, ref bool fChanged)
		{
			return this.FixXML(fileStream, true, fileRelativeUrl, ref fChanged);
		}

		// Token: 0x06017F17 RID: 98071 RVA: 0x0090EC58 File Offset: 0x0090CE58
		private Stream FixUdcXML(Stream fileStream, string udcFilePath, ref bool fChanged)
		{
			return this.FixXML(fileStream, false, udcFilePath, ref fChanged);
		}

		// Token: 0x06017F18 RID: 98072 RVA: 0x0090EC64 File Offset: 0x0090CE64
		private Stream FixXML(Stream fileStream, bool fManifest, string filePath, ref bool fChanged)
		{
			fChanged = false;
			XmlDocument xmlDocument = new XmlDocument();
			fileStream.Seek(0L, SeekOrigin.Begin);
			xmlDocument.PreserveWhitespace = true;
			XmlReader xmlReader = XmlReader.Create(fileStream);
			try
			{
				xmlDocument.Load(xmlReader);
			}
			catch (XmlException)
			{
				ULS.SendTraceTag(0U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Verbose, "Invalid XML document at {0}. Cannot fix this file.", new object[] { filePath });
				return null;
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			if (fManifest)
			{
				xmlNamespaceManager.AddNamespace("xsf", "http://schemas.microsoft.com/office/infopath/2003/solutionDefinition");
				xmlNamespaceManager.AddNamespace("xsf2", "http://schemas.microsoft.com/office/infopath/2006/solutionDefinition/extensions");
				xmlNamespaceManager.AddNamespace("xsf3", "http://schemas.microsoft.com/office/infopath/2009/solutionDefinition/extensions");
			}
			else
			{
				xmlNamespaceManager.AddNamespace("udc", "http://schemas.microsoft.com/office/infopath/2006/udc");
			}
			if (!SharePointLinkReplace.PerformChecksOnXMLDocument(xmlDocument, fManifest, xmlNamespaceManager, filePath))
			{
				return null;
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			int num = (fManifest ? SharePointLinkReplace.XSFEntryNeedtoFix.Length : SharePointLinkReplace.UDCEntryNeedtoFix.Length);
			for (int i = 0; i < num; i++)
			{
				SharePointLinkReplace.Entry entry = (fManifest ? SharePointLinkReplace.XSFEntryNeedtoFix[i] : SharePointLinkReplace.UDCEntryNeedtoFix[i]);
				XmlNodeList xmlNodeList = documentElement.SelectNodes(entry._entryXPath, xmlNamespaceManager);
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode != null && xmlNode.InnerText != null && xmlNode.InnerText.Length != 0)
					{
						bool flag = false;
						string text = this.PerformReplace(xmlNode.InnerText, entry._fIsUrl, ref flag);
						if (flag)
						{
							xmlNode.InnerText = text;
							fChanged = true;
						}
					}
				}
			}
			if (fChanged)
			{
				ULS.SendTraceTag(946697326U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "Replacing all instances of {0} in file {1} with {2}", new object[]
				{
					this._findUri.ToString(),
					filePath,
					this._replaceUri.ToString()
				});
				if (!this._scan)
				{
					MemoryStream memoryStream = new MemoryStream();
					xmlDocument.Save(memoryStream);
					memoryStream.Seek(0L, SeekOrigin.Begin);
					return memoryStream;
				}
			}
			return null;
		}

		// Token: 0x06017F19 RID: 98073 RVA: 0x0090EE8C File Offset: 0x0090D08C
		private static bool PerformChecksOnXMLDocument(XmlDocument xmlDocument, bool fManifest, XmlNamespaceManager nsmgr, string filePath)
		{
			if (fManifest)
			{
				if (SharePointLinkReplace.ManifestHasIRM(xmlDocument, nsmgr))
				{
					throw new SharePointLinkReplace.IRMException();
				}
				XmlNode xmlNode = xmlDocument.SelectSingleNode("/xsf:xDocumentClass/@solutionFormatVersion", nsmgr);
				if (xmlNode != null && new Version(xmlNode.Value) >= new Version("4.0.0.0"))
				{
					ULS.SendTraceTag(946697335U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Verbose, "Form template found exceeding known file format versions at {0}. Cannot fix this form template.", new object[] { filePath });
					return false;
				}
				XmlNode xmlNode2 = xmlDocument.SelectSingleNode("/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:baseUrl/@relativeUrlBase", nsmgr);
				if (xmlNode2 != null && !string.IsNullOrEmpty(xmlNode2.Value))
				{
					ULS.SendTraceTag(1668968248U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Medium, "The following form template uses relative URL data connections and will be skipped: {0}.", new object[] { filePath });
					return false;
				}
			}
			else
			{
				XmlNode xmlNode3 = xmlDocument.SelectSingleNode("/udc:DataSource/@MajorVersion", nsmgr);
				XmlNode xmlNode4 = xmlDocument.SelectSingleNode("/udc:DataSource/@MinorVersion", nsmgr);
				if (xmlNode3 == null || xmlNode4 == null)
				{
					ULS.SendTraceTag(0U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Verbose, "The file found is not a UDC file and will be skipped at {0}.", new object[] { filePath });
					return false;
				}
				if ((!xmlNode3.Value.Equals("2", StringComparison.OrdinalIgnoreCase) || !xmlNode4.Value.Equals("0", StringComparison.OrdinalIgnoreCase)) && (!xmlNode3.Value.Equals("1", StringComparison.OrdinalIgnoreCase) || !xmlNode4.Value.Equals("0", StringComparison.OrdinalIgnoreCase)))
				{
					ULS.SendTraceTag(946697336U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Verbose, "Data connection file found exceeding known file format versions at {0}. Cannot fix this data connection file.", new object[] { filePath });
					return false;
				}
			}
			return true;
		}

		// Token: 0x06017F1A RID: 98074 RVA: 0x0090F004 File Offset: 0x0090D204
		private static string MakeRelative(string url, ref bool fChanged)
		{
			Uri uri = new Uri(url);
			string text = url;
			fChanged = false;
			if (uri != null && uri.IsAbsoluteUri)
			{
				text = uri.PathAndQuery;
				fChanged = true;
			}
			else if (uri == null)
			{
				throw new SharePointLinkReplace.LinkReplaceException();
			}
			return text;
		}

		// Token: 0x06017F1B RID: 98075 RVA: 0x0090F04C File Offset: 0x0090D24C
		private string PerformReplace(string url, bool fIsUrl, ref bool fChanged)
		{
			if (this._findUri == null || this._replaceUri == null)
			{
				return url;
			}
			string text = url;
			string text2 = this._findUri.ToString();
			string text3 = this._replaceUri.ToString();
			try
			{
				text2 = SharePointLinkReplace.FixTrailingSlash(text2);
				text3 = SharePointLinkReplace.FixTrailingSlash(text3);
				string text4 = string.Empty;
				if (fIsUrl)
				{
					Uri uri = new Uri(url);
					text4 = uri.ToString();
				}
				else
				{
					text4 = url;
				}
				if (text4.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
				{
					text = text3 + text4.Substring(text2.Length, text4.Length - text2.Length);
					fChanged = true;
				}
				else if (string.Compare(text4.Trim(new char[] { '/', '\\' }), text2.Trim(new char[] { '/', '\\' }), StringComparison.OrdinalIgnoreCase) == 0)
				{
					text = text3.Trim(new char[] { '/', '\\' });
					fChanged = true;
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(1681157741U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "Error while performing Url replace: {0}.", new object[] { ex.Message });
				fChanged = false;
				text = url;
			}
			catch (UriFormatException)
			{
				ULS.SendTraceTag(1681157742U, SharePointLinkReplace.UlsCategory, ULSTraceLevel.Unexpected, "Invalid Url {0} for performing replace.", new object[] { url });
				fChanged = false;
				text = url;
			}
			return text;
		}

		// Token: 0x06017F1C RID: 98076 RVA: 0x0090F1CC File Offset: 0x0090D3CC
		private static string FixTrailingSlash(string path)
		{
			string text = path;
			if (!text.EndsWith("/", StringComparison.Ordinal) && !text.EndsWith("\\", StringComparison.Ordinal))
			{
				text += "/";
			}
			return text;
		}

		// Token: 0x06017F1D RID: 98077 RVA: 0x0090F204 File Offset: 0x0090D404
		private static bool HasDigitalSig(string path)
		{
			try
			{
				X509Certificate.CreateFromSignedFile(path);
			}
			catch (CryptographicException)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06017F1E RID: 98078 RVA: 0x0090F234 File Offset: 0x0090D434
		private static bool BinaryHasDigitalSig(byte[] binaryData)
		{
			string tempFileName = Path.GetTempFileName();
			SharePointLinkReplace.SaveBinaryIntoFile(binaryData, tempFileName);
			bool flag = SharePointLinkReplace.HasDigitalSig(tempFileName);
			File.Delete(tempFileName);
			return flag;
		}

		// Token: 0x06017F1F RID: 98079 RVA: 0x0090F260 File Offset: 0x0090D460
		private static void SaveBinaryIntoFile(byte[] binaryData, string fileName)
		{
			using (FileStream fileStream = new FileStream(fileName, FileMode.Create))
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
				{
					binaryWriter.Write(binaryData);
				}
			}
		}

		// Token: 0x06017F20 RID: 98080 RVA: 0x0090F2B8 File Offset: 0x0090D4B8
		private static bool ManifestHasIRM(XmlDocument manifestXML, XmlNamespaceManager nsmgr)
		{
			XmlElement documentElement = manifestXML.DocumentElement;
			return documentElement.SelectSingleNode("/xsf:xDocumentClass/xsf:package/xsf:files/xsf:file[@name='irm_template']", nsmgr) != null;
		}

		// Token: 0x0400F367 RID: 62311
		private const string ManifestFileName = "manifest.xsf";

		// Token: 0x0400F368 RID: 62312
		private const string SolutionFormatVersionCheckValue = "4.0.0.0";

		// Token: 0x0400F369 RID: 62313
		private const string BaseUrl = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:baseUrl/@relativeUrlBase";

		// Token: 0x0400F36A RID: 62314
		private const string FilePropTempUri = "LinkReplaceTemporaryUri";

		// Token: 0x0400F36B RID: 62315
		private const string FilePropPermUri = "LinkReplacePermanentUri";

		// Token: 0x0400F36C RID: 62316
		private static readonly ULSCat UlsCategory = ULSCat.msoulscat_WSS_General;

		// Token: 0x0400F36D RID: 62317
		[Persisted]
		private Uri _findUri;

		// Token: 0x0400F36E RID: 62318
		[Persisted]
		private Uri _replaceUri;

		// Token: 0x0400F36F RID: 62319
		[Persisted]
		private bool _scan;

		// Token: 0x0400F370 RID: 62320
		private Dictionary<string, string> _processedXsnList;

		// Token: 0x0400F371 RID: 62321
		[Persisted]
		private SharePointLinkReplace.OperationLevel _level;

		// Token: 0x0400F372 RID: 62322
		private SPWebApplication _contextWebApp;

		// Token: 0x0400F373 RID: 62323
		[Persisted]
		private Guid _target = Guid.Empty;

		// Token: 0x0400F374 RID: 62324
		private static SharePointLinkReplace.Entry[] XSFEntryNeedtoFix = new SharePointLinkReplace.Entry[]
		{
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:dataAdapters/xsf:davAdapter/xsf:folderURL/@value"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:dataObjects/xsf:dataObject/xsf:query/xsf:sharepointListAdapter/@siteUrl"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:dataObjects/xsf:dataObject/xsf:query/xsf:sharepointListAdapterRW/@siteUrl"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:query/xsf:webServiceAdapter/xsf:operation/@serviceUrl"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:query/xsf:webServiceAdapter/@wsdlUrl"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:query/xsf:sharepointListAdapterRW/@siteUrl"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:submit/xsf:webServiceAdapter/xsf:operation/@serviceUrl"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:submit/xsf:webServiceAdapter/@wsdlUrl"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:submit/xsf:davAdapter/xsf:folderURL/@value"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:dataAdapters/xsf:webServiceAdapter/xsf:operation/@serviceUrl"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:dataAdapters/xsf:webServiceAdapter/@wsdlUrl"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:dataObjects/xsf:dataObject/xsf:query/xsf:webServiceAdapter/xsf:operation/@serviceUrl"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:dataObjects/xsf:dataObject/xsf:query/xsf:webServiceAdapter/@wsdlUrl"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:webServiceAdapterExtension/xsf2:connectoid/@siteCollection"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:useHttpHandlerExtension/xsf2:connectoid/@siteCollection"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:sharepointListAdapterExtension/xsf2:connectoid/@siteCollection"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:davAdapterExtension/xsf2:connectoid/@siteCollection"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:xmlFileAdapterExtension/xsf2:connectoid/@siteCollection"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:adoAdapterExtension/xsf2:connectoid/@siteCollection"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:submit/xsf:useHttpHandler/@href"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:dataObjects/xsf:dataObject/xsf:query/xsf:xmlFileAdapter/@fileUrl"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:taskpane/@href"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:ruleSets/xsf:ruleSet/xsf:rule/xsf:openNewDocumentAction/@solutionURI"),
			new SharePointLinkReplace.Entry(false, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:webServiceAdapterExtension/@queryKey"),
			new SharePointLinkReplace.Entry(false, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:sharepointListAdapterExtension/@queryKey"),
			new SharePointLinkReplace.Entry(false, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:xmlFileAdapterExtension/@queryKey"),
			new SharePointLinkReplace.Entry(true, "/xsf:xDocumentClass/xsf:extensions/xsf:extention[@name='SolutionMode']/xsf3:solutionMode/@originalPublishUrl")
		};

		// Token: 0x0400F375 RID: 62325
		private static SharePointLinkReplace.Entry[] UDCEntryNeedtoFix = new SharePointLinkReplace.Entry[]
		{
			new SharePointLinkReplace.Entry(true, "/udc:DataSource/udc:ConnectionInfo/udc:WsdlUrl"),
			new SharePointLinkReplace.Entry(true, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ServiceUrl"),
			new SharePointLinkReplace.Entry(true, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl"),
			new SharePointLinkReplace.Entry(true, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:Query"),
			new SharePointLinkReplace.Entry(true, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:Submit"),
			new SharePointLinkReplace.Entry(true, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:FolderName"),
			new SharePointLinkReplace.Entry(true, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:WebUrl")
		};

		// Token: 0x020026CA RID: 9930
		private enum OperationLevel
		{
			// Token: 0x0400F377 RID: 62327
			WebApplication,
			// Token: 0x0400F378 RID: 62328
			ContentDatabase,
			// Token: 0x0400F379 RID: 62329
			SiteCollection,
			// Token: 0x0400F37A RID: 62330
			File
		}

		// Token: 0x020026CB RID: 9931
		internal static class Manifest
		{
			// Token: 0x0400F37B RID: 62331
			internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003/solutionDefinition";

			// Token: 0x0400F37C RID: 62332
			internal const string Prefix = "xsf";
		}

		// Token: 0x020026CC RID: 9932
		internal static class ManifestExtensions
		{
			// Token: 0x0400F37D RID: 62333
			internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2006/solutionDefinition/extensions";

			// Token: 0x0400F37E RID: 62334
			internal const string Prefix = "xsf2";
		}

		// Token: 0x020026CD RID: 9933
		internal static class ManifestExtensions3
		{
			// Token: 0x0400F37F RID: 62335
			internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2009/solutionDefinition/extensions";

			// Token: 0x0400F380 RID: 62336
			internal const string Prefix = "xsf3";
		}

		// Token: 0x020026CE RID: 9934
		internal static class UDC
		{
			// Token: 0x0400F381 RID: 62337
			internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2006/udc";

			// Token: 0x0400F382 RID: 62338
			internal const string Prefix = "udc";
		}

		// Token: 0x020026CF RID: 9935
		private sealed class Entry
		{
			// Token: 0x06017F22 RID: 98082 RVA: 0x0090F500 File Offset: 0x0090D700
			public Entry(bool fIsUrl, string entryXPath)
			{
				this._fIsUrl = fIsUrl;
				this._entryXPath = entryXPath;
			}

			// Token: 0x0400F383 RID: 62339
			public bool _fIsUrl;

			// Token: 0x0400F384 RID: 62340
			public string _entryXPath;
		}

		// Token: 0x020026D0 RID: 9936
		[Serializable]
		public class IRMException : ApplicationException
		{
			// Token: 0x06017F23 RID: 98083 RVA: 0x0090F516 File Offset: 0x0090D716
			public IRMException()
			{
			}

			// Token: 0x06017F24 RID: 98084 RVA: 0x0090F51E File Offset: 0x0090D71E
			protected IRMException(SerializationInfo info, StreamingContext context)
				: base(info, context)
			{
			}
		}

		// Token: 0x020026D1 RID: 9937
		[Serializable]
		public class LinkReplaceException : ApplicationException
		{
			// Token: 0x06017F25 RID: 98085 RVA: 0x0090F528 File Offset: 0x0090D728
			public LinkReplaceException()
			{
			}

			// Token: 0x06017F26 RID: 98086 RVA: 0x0090F530 File Offset: 0x0090D730
			public LinkReplaceException(string message)
				: base(message)
			{
			}

			// Token: 0x06017F27 RID: 98087 RVA: 0x0090F539 File Offset: 0x0090D739
			protected LinkReplaceException(SerializationInfo info, StreamingContext context)
				: base(info, context)
			{
			}
		}

		// Token: 0x020026D2 RID: 9938
		private sealed class CabinetCreatorHelper : ICabinetCreateStreamContext
		{
			// Token: 0x06017F28 RID: 98088 RVA: 0x0090F543 File Offset: 0x0090D743
			internal CabinetCreatorHelper(Stream newCabStream, Stream newManifestStream, Stream originalCabStream, Dictionary<string, CabinetFileInfo> cabFilesInfo, CabinetExtractor cabinetExtractor)
			{
				this._newCabStream = newCabStream;
				this._newManifestStream = newManifestStream;
				this._originalCabStream = originalCabStream;
				this._cabFilesInfo = cabFilesInfo;
				this._cabinetExtractor = cabinetExtractor;
			}

			// Token: 0x06017F29 RID: 98089 RVA: 0x0090F570 File Offset: 0x0090D770
			public string GetCabinetName(int cabinetNumber)
			{
				return string.Empty;
			}

			// Token: 0x06017F2A RID: 98090 RVA: 0x0090F577 File Offset: 0x0090D777
			public Stream OpenCabinetWriteStream(int cabinetNumber, string cabinetName)
			{
				return this._newCabStream;
			}

			// Token: 0x06017F2B RID: 98091 RVA: 0x0090F57F File Offset: 0x0090D77F
			public void CloseCabinetWriteStream(int cabinetNumber, string cabinetName, Stream stream)
			{
				if (this._newCabStream != null)
				{
					this._newCabStream.Flush();
				}
			}

			// Token: 0x06017F2C RID: 98092 RVA: 0x0090F594 File Offset: 0x0090D794
			public Stream OpenFileReadStream(string name, out FileAttributes attributes, out DateTime lastWriteTime)
			{
				CabinetFileInfo cabinetFileInfo = this._cabFilesInfo[name];
				attributes = cabinetFileInfo.Attributes;
				lastWriteTime = cabinetFileInfo.LastWriteTime;
				if (string.Compare(name, "manifest.xsf", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return this._newManifestStream;
				}
				return this._cabinetExtractor.Extract(this._originalCabStream, name);
			}

			// Token: 0x06017F2D RID: 98093 RVA: 0x0090F5E9 File Offset: 0x0090D7E9
			public void CloseFileReadStream(string path, Stream stream)
			{
			}

			// Token: 0x0400F385 RID: 62341
			private Stream _newCabStream;

			// Token: 0x0400F386 RID: 62342
			private Stream _newManifestStream;

			// Token: 0x0400F387 RID: 62343
			private Stream _originalCabStream;

			// Token: 0x0400F388 RID: 62344
			private Dictionary<string, CabinetFileInfo> _cabFilesInfo;

			// Token: 0x0400F389 RID: 62345
			private CabinetExtractor _cabinetExtractor;
		}
	}
}
