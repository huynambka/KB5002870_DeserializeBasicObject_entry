using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Web;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001102 RID: 4354
	internal class DocMetaInfoAndVersionsRequestProcessor : RequestExecutor
	{
		// Token: 0x0600AF64 RID: 44900 RVA: 0x00469583 File Offset: 0x00467783
		public override bool HandlesRequest(Request request)
		{
			return request.RequestCategory == RequestCategory.DocMetaInfoAndVersions;
		}

		// Token: 0x0600AF65 RID: 44901 RVA: 0x00469590 File Offset: 0x00467790
		protected override void OnExecuteRequest(Request request)
		{
			if (request.Completed)
			{
				return;
			}
			if (this.m_spFile == null)
			{
				request.SetCompletedWithError(new Error(ErrorValue.RequestFailedForUnknownReason, 0U));
				return;
			}
			try
			{
				VersionsRequest versionsRequest = request as VersionsRequest;
				if (versionsRequest != null)
				{
					this.HandleVersions(versionsRequest);
				}
				else
				{
					DocMetaInfoRequest docMetaInfoRequest = request as DocMetaInfoRequest;
					if (docMetaInfoRequest != null)
					{
						this.HandleDocMetaInfo(docMetaInfoRequest);
					}
					else
					{
						request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported, 0U));
					}
				}
			}
			catch (FileNotFoundException)
			{
				request.SetCompletedWithError(new Error(ErrorValue.FileNotFound, 0U));
			}
			catch (CommunicationException ex)
			{
				if (ex.InnerException == null || (ex.InnerException.GetType() == typeof(HttpException) && ((HttpException)ex.InnerException).ErrorCode != -2147024809))
				{
					ULS.SendExceptionTag(17363780U, ULSCat.msoulscat_WSS_Cobalt, ex);
				}
				request.SetCompletedWithError(new Error(ErrorValue.InvalidArgument, ex.Message, 0U));
			}
			catch (Exception ex2)
			{
				HostServices.Instance.CompleteRequestWithError(request, ex2);
			}
		}

		// Token: 0x170034F2 RID: 13554
		// (get) Token: 0x0600AF66 RID: 44902 RVA: 0x004696AC File Offset: 0x004678AC
		// (set) Token: 0x0600AF67 RID: 44903 RVA: 0x004696B4 File Offset: 0x004678B4
		public SPFile SpFile
		{
			get
			{
				return this.m_spFile;
			}
			set
			{
				this.m_spFile = value;
			}
		}

		// Token: 0x170034F3 RID: 13555
		// (get) Token: 0x0600AF68 RID: 44904 RVA: 0x004696BD File Offset: 0x004678BD
		// (set) Token: 0x0600AF69 RID: 44905 RVA: 0x004696C5 File Offset: 0x004678C5
		public SPWeb SpWeb
		{
			get
			{
				return this.m_spWeb;
			}
			set
			{
				this.m_spWeb = value;
			}
		}

		// Token: 0x0600AF6A RID: 44906 RVA: 0x004696D0 File Offset: 0x004678D0
		private bool GetDisplayNameFromFile(SPFile file, string loginName, out string displayName)
		{
			if (this.m_loginToDisplayName.TryGetValue(loginName, out displayName))
			{
				return true;
			}
			try
			{
				displayName = file.ModifiedBy.Name;
			}
			catch
			{
				return false;
			}
			if (!string.IsNullOrEmpty(displayName))
			{
				this.m_loginToDisplayName[loginName] = displayName;
				return true;
			}
			return false;
		}

		// Token: 0x0600AF6B RID: 44907 RVA: 0x00469730 File Offset: 0x00467930
		private bool GetDisplayNameFromVersion(SPFileVersion version, string loginName, out string displayName)
		{
			if (this.m_loginToDisplayName.TryGetValue(loginName, out displayName))
			{
				return true;
			}
			try
			{
				displayName = version.CreatedBy.Name;
			}
			catch
			{
				return false;
			}
			if (!string.IsNullOrEmpty(displayName))
			{
				this.m_loginToDisplayName[loginName] = displayName;
				return true;
			}
			return false;
		}

		// Token: 0x0600AF6C RID: 44908 RVA: 0x00469790 File Offset: 0x00467990
		private void HandleVersions(VersionsRequest versions)
		{
			versions.Output = new VersionsRequest.OutputType();
			SPList documentLibrary = this.m_spFile.DocumentLibrary;
			if (documentLibrary != null)
			{
				Guid id = documentLibrary.ID;
				versions.Output.Id = id.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				versions.Output.Enabled = documentLibrary.EnableVersioning;
				versions.Output.Url = SPUtility.GetWebLayoutsFolder(this.m_spWeb) + "LstSetng.aspx?List=" + versions.Output.Id;
			}
			else
			{
				versions.Output.Id = Guid.Empty.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				versions.Output.Enabled = false;
				versions.Output.Url = SPUtility.GetWebLayoutsFolder(this.m_spWeb) + "Error.aspx?ErrorId=VersioningNotSupported";
			}
			ServerVersion serverVersion = new ServerVersion();
			serverVersion.Version = "@" + this.m_spFile.UIVersionLabel;
			serverVersion.Url = this.m_spFile.FullPath.ToString();
			serverVersion.Created = SPUtility.FormatDate(this.m_spWeb, this.m_spFile.TimeLastModified, SPDateFormat.DateTime);
			serverVersion.CreatedRaw = SPUtility.CreateISO8601DateTimeFromSystemDateTime(this.m_spFile.TimeLastModified);
			string text = (string)this.m_spFile.Properties["vti_modifiedby"];
			serverVersion.CreatedBy = text;
			string text2;
			if (this.GetDisplayNameFromFile(this.m_spFile, text, out text2))
			{
				serverVersion.CreatedByName = text2;
			}
			serverVersion.Size = (ulong)this.m_spFile.Length;
			serverVersion.Comments = this.m_spFile.CheckInComment;
			versions.Output.Versions = new List<ServerVersion>();
			versions.Output.Versions.Add(serverVersion);
			SPFileVersionCollection versions2 = this.m_spFile.Versions;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in versions2)
			{
				SPFileVersion spfileVersion = (SPFileVersion)obj;
				arrayList.Add(spfileVersion);
			}
			arrayList.Sort(new DocMetaInfoAndVersionsRequestProcessor.VersionComparer());
			foreach (object obj2 in arrayList)
			{
				SPFileVersion spfileVersion2 = (SPFileVersion)obj2;
				ServerVersion serverVersion2 = new ServerVersion
				{
					Version = spfileVersion2.VersionLabel,
					Url = this.m_spWeb.Url + "/" + spfileVersion2.Url,
					Created = SPUtility.FormatDate(this.m_spWeb, spfileVersion2.Created, SPDateFormat.DateTime),
					CreatedRaw = SPUtility.CreateISO8601DateTimeFromSystemDateTime(spfileVersion2.Created)
				};
				text = (string)spfileVersion2.Properties["vti_modifiedby"];
				serverVersion2.CreatedBy = text;
				if (this.GetDisplayNameFromVersion(spfileVersion2, text, out text2))
				{
					serverVersion2.CreatedByName = text2;
				}
				serverVersion2.Size = (ulong)spfileVersion2.Length;
				serverVersion2.Comments = spfileVersion2.CheckInComment;
				versions.Output.Versions.Add(serverVersion2);
			}
			versions.SetCompletedSuccessfully();
		}

		// Token: 0x0600AF6D RID: 44909 RVA: 0x00469AEC File Offset: 0x00467CEC
		private void HandleDocMetaInfo(DocMetaInfoRequest docMetaInfo)
		{
			docMetaInfo.Output = new DocMetaInfoRequest.OutputType();
			using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleDocMetaInfo", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\DocMetaInfoAndVersionsRequestProcessor.cs", 265))
			{
				using (new SPMonitoredScope("Cobalt: DocMetaInfo", 15000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					docMetaInfo.Output.FileProperties = new Dictionary<string, string>();
					if (this.m_spFile.Exists)
					{
						foreach (object obj in this.m_spFile.Properties)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
							string text = dictionaryEntry.Key.ToString();
							if (this.DoesStringContainValidXml(text))
							{
								if (dictionaryEntry.Value.GetType() == typeof(DateTime))
								{
									DateTime dateTime = DateTime.SpecifyKind((DateTime)dictionaryEntry.Value, DateTimeKind.Utc);
									docMetaInfo.Output.FileProperties.Add(text, dateTime.ToString("s", CultureInfo.InvariantCulture));
								}
								else
								{
									string text2 = dictionaryEntry.Value.ToString();
									if (this.DoesStringContainValidXml(text2))
									{
										docMetaInfo.Output.FileProperties.Add(text, text2);
									}
								}
							}
						}
					}
					docMetaInfo.Output.FolderProperties = new Dictionary<string, string>();
					try
					{
						if (!this.m_spFile.Exists && !this.m_spFile.ParentFolder.Exists)
						{
							docMetaInfo.SetCompletedWithError(CobaltUtils.MapHResultToCobaltError(-2147024893, null, null));
							return;
						}
						foreach (object obj2 in this.m_spFile.ParentFolder.Properties)
						{
							DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
							string text3 = dictionaryEntry2.Key.ToString();
							if (this.DoesStringContainValidXml(text3))
							{
								if (dictionaryEntry2.Value.GetType() == typeof(DateTime))
								{
									DateTime dateTime2 = DateTime.SpecifyKind((DateTime)dictionaryEntry2.Value, DateTimeKind.Utc);
									docMetaInfo.Output.FolderProperties.Add(text3, dateTime2.ToString("s", CultureInfo.InvariantCulture));
								}
								else
								{
									string text4 = dictionaryEntry2.Value.ToString();
									if (this.DoesStringContainValidXml(text4))
									{
										docMetaInfo.Output.FolderProperties.Add(text3, text4);
									}
								}
							}
						}
					}
					catch (UnauthorizedAccessException)
					{
						try
						{
							if (!this.m_spFile.Exists && (this.m_spFile.DocumentLibrary == null || !this.m_spFile.DocumentLibrary.RootFolder.Exists))
							{
								docMetaInfo.SetCompletedWithError(CobaltUtils.MapHResultToCobaltError(-2147024893, null, null));
								return;
							}
							if (this.m_spFile.DocumentLibrary != null)
							{
								foreach (object obj3 in this.m_spFile.DocumentLibrary.RootFolder.Properties)
								{
									DictionaryEntry dictionaryEntry3 = (DictionaryEntry)obj3;
									string text5 = dictionaryEntry3.Key.ToString();
									if (this.IsListSpecificFolderProperty(text5))
									{
										if (dictionaryEntry3.Value.GetType() == typeof(DateTime))
										{
											DateTime dateTime3 = DateTime.SpecifyKind((DateTime)dictionaryEntry3.Value, DateTimeKind.Utc);
											docMetaInfo.Output.FolderProperties.Add(text5, dateTime3.ToString("s", CultureInfo.InvariantCulture));
										}
										else
										{
											string text6 = dictionaryEntry3.Value.ToString();
											if (this.DoesStringContainValidXml(text6))
											{
												docMetaInfo.Output.FolderProperties.Add(text5, text6);
											}
										}
									}
								}
							}
						}
						catch (UnauthorizedAccessException)
						{
						}
					}
					docMetaInfo.SetCompletedSuccessfully();
				}
			}
		}

		// Token: 0x0600AF6E RID: 44910 RVA: 0x00469F90 File Offset: 0x00468190
		private bool DoesStringContainValidXml(string str)
		{
			foreach (char c in str)
			{
				if (c < ' ' && SPHttpUtility.XML1_0ValidCharMap[(int)c] != 1)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600AF6F RID: 44911 RVA: 0x00469FD0 File Offset: 0x004681D0
		private bool IsListSpecificFolderProperty(string str)
		{
			return str != null && (str == "vti_listenableversioning" || str == "vti_listrequirecheckout" || str == "vti_listenableminorversions" || str == "vti_listenablemoderation");
		}

		// Token: 0x04006474 RID: 25716
		private SPFile m_spFile;

		// Token: 0x04006475 RID: 25717
		private SPWeb m_spWeb;

		// Token: 0x04006476 RID: 25718
		private Dictionary<string, string> m_loginToDisplayName = new Dictionary<string, string>();

		// Token: 0x02001103 RID: 4355
		internal class VersionComparer : IComparer
		{
			// Token: 0x0600AF71 RID: 44913 RVA: 0x0046A02C File Offset: 0x0046822C
			int IComparer.Compare(object o1, object o2)
			{
				return ((SPFileVersion)o1).ID.CompareTo(((SPFileVersion)o2).ID);
			}
		}
	}
}
