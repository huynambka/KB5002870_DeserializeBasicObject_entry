using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001823 RID: 6179
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPImport : SPDeployment
	{
		// Token: 0x0600FF4B RID: 65355 RVA: 0x00646D1D File Offset: 0x00644F1D
		public SPImport()
		{
		}

		// Token: 0x0600FF4C RID: 65356 RVA: 0x00646D51 File Offset: 0x00644F51
		public SPImport(SPImportSettings settings)
		{
			this.Settings = settings;
		}

		// Token: 0x0600FF4D RID: 65357 RVA: 0x00646D8C File Offset: 0x00644F8C
		public SPImport(Uri sourceSiteUrl, string dataFileLocation, string baseDataFileName)
		{
			this.Settings = new SPImportSettings(sourceSiteUrl, dataFileLocation, baseDataFileName);
		}

		// Token: 0x17004E4F RID: 20047
		// (get) Token: 0x0600FF4E RID: 65358 RVA: 0x00646DD9 File Offset: 0x00644FD9
		internal override string Name
		{
			get
			{
				return this.ImportName;
			}
		}

		// Token: 0x17004E50 RID: 20048
		// (get) Token: 0x0600FF4F RID: 65359 RVA: 0x00646DE1 File Offset: 0x00644FE1
		// (set) Token: 0x0600FF50 RID: 65360 RVA: 0x00646E01 File Offset: 0x00645001
		public SPImportSettings Settings
		{
			get
			{
				if (base.DeploymentSettings == null)
				{
					base.DeploymentSettings = new SPImportSettings();
				}
				return (SPImportSettings)base.DeploymentSettings;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value", "Import settings cannot be null");
				}
				base.DeploymentSettings = value;
			}
		}

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x0600FF51 RID: 65361 RVA: 0x00646E20 File Offset: 0x00645020
		// (remove) Token: 0x0600FF52 RID: 65362 RVA: 0x00646E58 File Offset: 0x00645058
		public event EventHandler<SPDeploymentEventArgs> Uncompressing;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x0600FF53 RID: 65363 RVA: 0x00646E90 File Offset: 0x00645090
		// (remove) Token: 0x0600FF54 RID: 65364 RVA: 0x00646EC8 File Offset: 0x006450C8
		public event EventHandler<SPObjectImportedEventArgs> ObjectImported;

		// Token: 0x17004E51 RID: 20049
		// (get) Token: 0x0600FF55 RID: 65365 RVA: 0x00646EFD File Offset: 0x006450FD
		// (set) Token: 0x0600FF56 RID: 65366 RVA: 0x00646F0A File Offset: 0x0064510A
		internal ImportObjectManager ObjectManager
		{
			get
			{
				return this.m_objectManager as ImportObjectManager;
			}
			private set
			{
				this.m_objectManager = value;
			}
		}

		// Token: 0x0600FF57 RID: 65367 RVA: 0x00646F14 File Offset: 0x00645114
		public override void Run()
		{
			bool flag = false;
			DateTime now = DateTime.Now;
			try
			{
				this.Settings.Logger.Deployment = this;
				this.Settings.Logger.Statistics.Reset();
				this.Settings.Logger.JobId = this.Settings.JobId;
				this.Settings.Logger.AzureQueueReportUri = this.Settings.AzureQueueReportUri;
				this.Settings.Logger.Key = this.Settings.Key;
				this.Settings.Logger.EncryptionMethod = this.Settings.EncryptionMethod;
				this.Settings.Logger.IngestionTaskKey = this.Settings.IngestionTaskKey;
				this.Settings.Logger.RealTimeLogger.AddDebugQueue(this.Settings.AzureQueueDebugUri);
				this.Settings.Logger.RealTimeLogger.AddReportingQueue(this.Settings.AzureQueueReportUri, this.Settings.MigrationType == SPMigrationType.None);
				this.Settings.Logger.RealTimeLogger.MigrationType = this.Settings.MigrationType;
				this.Settings.Logger.RealTimeLogger.MigrationDirection = SPDeploymentDirection.Import;
				this.Log(DeploymentLogSeverity.None, SPResource.GetString("StartTime", new object[] { now }));
				this.Log(DeploymentLogSeverity.None, SPResource.GetString("CorrelationId", new object[] { ULS.CorrelationGetVisibleID().ToString() }));
				this.Log(DeploymentLogSeverity.Important, SPResource.GetString("InitializingImportExport", new object[] { this.ImportName }));
				this.InitializeImport();
				this.Settings.Logger.RealTimeLogger.LogJobStart(this.Settings.SiteId.ToString(), this.Settings.SiteUrl, this.Settings.WebId.ToString(), this.Settings.DbId.ToString(), this.Settings.SubscriptionId.ToString(), this.Settings.MigrationJobWorkItem, this.Settings.InRetryMode);
				base.CheckCancel();
				if (this.Settings.FileCompression)
				{
					this.OnUncompressing();
					((ImportDataFileManager)base.DataFileManager).Uncompress(base.Site.Request);
				}
				base.Audit(true);
				SPImportContext.Current.Status = SPDeploymentStatus.InProgress;
				this.EnsureVersion();
				this.ObjectManager.DeserializeViewForms(this.Settings.UseConstrainedXSDValidation);
				this.VerifyRequirements();
				base.CheckCancel();
				this.DeserializeExportSettings();
				this.Settings.Validate(this.m_exportSettings);
				this.DeserializeSystemData();
				this.m_schemaVersion.Validate(this.m_site);
				this.DeserializeUserGroupMap();
				if (!this.ObjectManager.ResolvedAllGroups)
				{
					this.Log(DeploymentLogSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "Final group fixup.", new object[0]));
					this.ObjectManager.IsFinalGroupFixup = true;
					this.DeserializeUserGroupMap();
					this.ObjectManager.IsFinalGroupFixup = false;
				}
				this.DeserializeLookupListMap();
				this.ObjectManager.Context.ViewForms.Deserialize(this.Settings.UseConstrainedXSDValidation);
				SPImportObjectCollection spimportObjectCollection = this.DeserializeRootObjectMap();
				base.CheckCancel();
				this.Log(DeploymentLogSeverity.Important, SPResource.GetString("StartingContentImport", new object[0]));
				this.OnStarted(new SPDeploymentEventArgs(SPDeploymentStatus.Started, base.ObjectsProcessed, base.ObjectsTotal, base.DataFileManager.DataFilePath, spimportObjectCollection));
				this.Log(DeploymentLogSeverity.Progress, SPResource.GetString("ObjectsImport", new object[0]));
				this.DeserializeObjects();
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPOMigrationDisableAndEnableDocIDFeature) && !this.m_exportSettings.SourceType.ToString().Equals(SPSourceType.SharePoint))
				{
					this.FixMissingDocIds();
				}
				flag = true;
				base.LogLastRealTimeEvent(null);
			}
			catch (UnauthorizedAccessException ex)
			{
				this.Settings.Logger.Log(DeploymentLogSeverity.FatalError, ex, false);
				base.LogLastRealTimeEvent(ex);
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw;
			}
			catch (Exception ex2)
			{
				if (!this.Settings.IsMigrationJob || !DeploymentLogger.IsCatastrophicSystemError(ex2))
				{
					this.Settings.Logger.Log(DeploymentLogSeverity.FatalError, ex2, false);
				}
				base.LogLastRealTimeEvent(ex2);
				throw;
			}
			finally
			{
				base.Audit(false);
				SPImportContext.Current.Status = SPDeploymentStatus.Completed;
				SPImportContext.Current.IsRunning = false;
				SPImportContext.Current.RetainObjectIdentity = false;
				if (this.ObjectManager != null && this.ObjectManager.ExportObjectWeb != null)
				{
					this.ObjectManager.ExportObjectWeb.Dispose();
					this.ObjectManager.ExportObjectWeb = null;
				}
				if (base.DataFileManager != null)
				{
					base.DataFileManager.DeleteTempDirectory();
				}
				this.OnCompleted();
				if (flag)
				{
					this.Log(DeploymentLogSeverity.Important, SPResource.GetString("CompletedImportExport", new object[] { this.ImportName }));
					Dictionary<string, string> dictionary = new Dictionary<string, string>
					{
						{
							"ExportFile",
							this.Settings.FileLocation + this.Settings.BaseFileName
						},
						{
							"Security",
							Convert.ToString(this.Settings.IncludeSecurity)
						}
					};
					SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.ImportExport.Import", this.Settings.SiteUrl, dictionary);
				}
				else
				{
					this.Log(DeploymentLogSeverity.Important, SPResource.GetString("FatallyCompletedImportExport", new object[] { this.ImportName }));
				}
				DateTime now2 = DateTime.Now;
				this.Log(DeploymentLogSeverity.None, SPResource.GetString("FinishTime", new object[] { now2 }));
				TimeSpan timeSpan = now2 - now;
				this.Log(DeploymentLogSeverity.None, string.Format(CultureInfo.InvariantCulture, "Duration: {0}", new object[] { SPDeployment.FormatTimeSpan(now2 - now) }));
				this.Log(DeploymentLogSeverity.None, string.Format(CultureInfo.InvariantCulture, "Byte imported: {0:N} at {1:N} bytes per second", new object[]
				{
					this.Settings.Logger.Statistics.ByteProcessed,
					(double)this.Settings.Logger.Statistics.ByteProcessed / timeSpan.TotalSeconds
				}));
				this.Log(DeploymentLogSeverity.None, string.Format(CultureInfo.InvariantCulture, "Total Processed Objects: {0}", new object[] { base.ObjectsProcessed }));
				this.Log(DeploymentLogSeverity.None, SPResource.GetString("BackupRestoreWarningCount", new object[] { this.Settings.Logger.Statistics.Warnings }));
				this.Log(DeploymentLogSeverity.None, SPResource.GetString("BackupRestoreErrorCount", new object[] { this.Settings.Logger.Statistics.Errors }));
				if (base.Site != null)
				{
					base.Site.Close();
					base.Site = null;
				}
			}
		}

		// Token: 0x0600FF58 RID: 65368 RVA: 0x0064769C File Offset: 0x0064589C
		public override void Cancel()
		{
			base.Cancel();
			this.Log(DeploymentLogSeverity.Progress, SPResource.GetString("CancelingImportExport", new object[0]));
		}

		// Token: 0x0600FF59 RID: 65369 RVA: 0x006476BC File Offset: 0x006458BC
		private void Log(DeploymentLogSeverity severity, string message)
		{
			this.Settings.Logger.Log(severity, message);
		}

		// Token: 0x0600FF5A RID: 65370 RVA: 0x006476F8 File Offset: 0x006458F8
		private void InitializeImport()
		{
			if (!SPUtilityInternal.IsUserAuthenticated)
			{
				throw new UnauthorizedAccessException();
			}
			SPImportContext.Current.Status = SPDeploymentStatus.Started;
			SPImportContext.Current.IsRunning = true;
			SPImportContext.Current.RetainObjectIdentity = this.Settings.RetainObjectIdentity;
			this.Settings.Validate();
			if (this.Settings.IsMove || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct))
			{
				base.Site = new SPSite(this.Settings.SiteUrl, SPUserToken.SystemAccount);
			}
			else if (this.Settings.UserToken != null)
			{
				base.Site = new SPSite(this.Settings.SiteUrl, this.Settings.UserToken);
			}
			else
			{
				base.Site = new SPSite(this.Settings.SiteUrl);
			}
			if (base.Site.ReadOnly || base.Site.WriteLocked)
			{
				throw new SPException(SPResource.GetString("CannotImportToLockedSite", new object[0]));
			}
			this.m_sqlSession = base.Site.SqlSession;
			base.DataFileManager = new ImportDataFileManager(this.Settings);
			base.DataFileManager.Initialize();
			((ImportDataFileManager)base.DataFileManager).GetDataFile += this.VerifyManifestFileForRetry;
			this.ObjectManager = new ImportObjectManager(this, base.Site, this.Settings, this.m_sqlSession, base.DataFileManager as ImportDataFileManager, new ViewFormsList(base.DataFileManager));
			XmlFormatter xmlFormatter = this.ObjectManager.XmlFormatter;
			if (xmlFormatter != null)
			{
				xmlFormatter.BeforeDeserialize += delegate(object sender, SPObjectBeforeDeserializeEventArgs e)
				{
					this.UpdateCheckpointObjectForRetry(e.currentObjectId);
				};
				xmlFormatter.BeforeDeserialize += delegate(object sender, SPObjectBeforeDeserializeEventArgs e)
				{
					base.CancelDeletedMigrationJob();
				};
				xmlFormatter.BeforeDeserialize += delegate(object sender, SPObjectBeforeDeserializeEventArgs e)
				{
					base.CancelMigrationJobWithTooManyFailures();
				};
				xmlFormatter.BeforeDeserialize += this.LogJobProgress;
				if (!SPKillSwitch.IsActivated(new Guid("487fb6e8-8744-4222-b291-5a2c8201e389"), "03/08/2018", "SqlThrottleInImport") && this.Settings.IsMigrationJob && this.Settings.MigrationType != SPMigrationType.Copy)
				{
					xmlFormatter.BeforeDeserialize += delegate(object sender, SPObjectBeforeDeserializeEventArgs e)
					{
						base.CheckAndWaitOnDbUtilization();
					};
				}
			}
			if (base.DeploymentSettings.InRetryMode)
			{
				base.UpdateRetryCount();
				base.SaveCheckpointObjectInfo();
			}
			SPWorkItem migrationJobWorkItem = this.Settings.MigrationJobWorkItem;
		}

		// Token: 0x0600FF5B RID: 65371 RVA: 0x00647958 File Offset: 0x00645B58
		private void EnsureVersion()
		{
			using (Stream stream = base.DataFileManager.FileStreamFromDataFile(base.DataFileManager.SystemDataFileName))
			{
				if (stream != null)
				{
					XmlReader xmlReader2;
					XmlReader xmlReader = (xmlReader2 = SPImport.CreateXmlReader(stream, "urn:deployment-systemdata-schema", "DeploymentSystemData.xsd", this.Settings.UseConstrainedXSDValidation));
					try
					{
						xmlReader.Read();
						xmlReader.ReadToNextSibling("SystemData");
						xmlReader.ReadToDescendant("SchemaVersion");
						this.m_schemaVersion.Deserialize(xmlReader);
					}
					finally
					{
						if (xmlReader2 != null)
						{
							((IDisposable)xmlReader2).Dispose();
						}
					}
				}
			}
		}

		// Token: 0x0600FF5C RID: 65372 RVA: 0x00647A00 File Offset: 0x00645C00
		private void VerifyRequirements()
		{
			ImportRequirementsManager importRequirementsManager = new ImportRequirementsManager((ImportDataFileManager)base.DataFileManager, base.Site);
			importRequirementsManager.DeserializeAndValidate();
			int count = importRequirementsManager.Warnings.Count;
			for (int i = 0; i < count; i++)
			{
				this.Settings.Logger.Log(DeploymentLogSeverity.Warning, null, importRequirementsManager.Warnings[i], i + 1 == count);
			}
		}

		// Token: 0x0600FF5D RID: 65373 RVA: 0x00647A68 File Offset: 0x00645C68
		internal static XmlReader CreateXmlReader(Stream fs, string schemaNamespace, string schemaFile, bool constrainedXSDValidation)
		{
			if (fs == null)
			{
				throw new ArgumentNullException("fs", "XML stream cannot be null");
			}
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.XmlResolver = null;
			xmlReaderSettings.CheckCharacters = false;
			if (!string.IsNullOrEmpty(schemaFile))
			{
				xmlReaderSettings.Schemas.Add(schemaNamespace, SPImport.PathToSchema(schemaFile, constrainedXSDValidation));
			}
			return XmlReader.Create(fs, xmlReaderSettings, null);
		}

		// Token: 0x0600FF5E RID: 65374 RVA: 0x00647AD0 File Offset: 0x00645CD0
		private void DeserializeExportSettings()
		{
			using (Stream stream = base.DataFileManager.FileStreamFromDataFile(base.DataFileManager.ExportSettingsFileName))
			{
				if (stream == null)
				{
					throw new FileNotFoundException("Missing Export Settings file stream", base.DataFileManager.ExportSettingsFileName);
				}
				XmlReader xmlReader2;
				XmlReader xmlReader = (xmlReader2 = SPImport.CreateXmlReader(stream, "urn:deployment-exportsettings-schema", "DeploymentExportSettings.xsd", this.Settings.UseConstrainedXSDValidation));
				try
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(SPExportSettings), "urn:deployment-exportsettings-schema");
					this.m_exportSettings = (SPExportSettings)xmlSerializer.Deserialize(xmlReader);
					this.ObjectManager.ExportSettings = this.m_exportSettings;
					if (this.Settings.IsMove && !this.Settings.IsCrossGeoMove && this.m_exportSettings.ExportObjects.Count > 0)
					{
						using (SPSite spsite = ((this.Settings.UserToken != null) ? new SPSite(this.ObjectManager.ExportObjectRootLevelUrl, this.Settings.UserToken) : new SPSite(this.ObjectManager.ExportObjectRootLevelUrl)))
						{
							this.ObjectManager.ExportObjectWeb = spsite.OpenWeb();
						}
					}
				}
				finally
				{
					if (xmlReader2 != null)
					{
						((IDisposable)xmlReader2).Dispose();
					}
				}
			}
			if (this.m_exportSettings != null)
			{
				ULS.SendTraceTag(17323345U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Migration Export Settings: UploadMethod: {0}, ToolName: {1}, SourceType: {2}, DetailedSource: {3}.", new object[]
				{
					this.m_exportSettings.UploadMethod.ToString(),
					this.m_exportSettings.ToolName ?? string.Empty,
					this.m_exportSettings.SourceType.ToString(),
					this.m_exportSettings.DetailedSource ?? string.Empty
				});
				this.Settings.Logger.RealTimeLogger.LogJobProperty(this.m_exportSettings);
			}
		}

		// Token: 0x0600FF5F RID: 65375 RVA: 0x00647CFC File Offset: 0x00645EFC
		private void DeserializeSystemData()
		{
			using (Stream stream = base.DataFileManager.FileStreamFromDataFile(base.DataFileManager.SystemDataFileName))
			{
				if (stream != null)
				{
					XmlReader xmlReader2;
					XmlReader xmlReader = (xmlReader2 = SPImport.CreateXmlReader(stream, "urn:deployment-systemdata-schema", "DeploymentSystemData.xsd", this.Settings.UseConstrainedXSDValidation));
					try
					{
						xmlReader.Read();
						xmlReader.ReadToNextSibling("SystemData");
						xmlReader.ReadToDescendant("SchemaVersion");
						this.m_schemaVersion.Deserialize(xmlReader);
						this.ObjectManager.DefaultDictionarySize = this.m_schemaVersion.ObjectsProcessed / 2;
						base.ObjectsTotal = this.m_schemaVersion.ObjectsProcessed;
						xmlReader.ReadToDescendant("ManifestFile");
						while (xmlReader.Name == "ManifestFile")
						{
							string attribute = xmlReader.GetAttribute("Name");
							base.DataFileManager.ManifestFiles.Add(attribute);
							xmlReader.Read();
						}
						xmlReader.Read();
						xmlReader.ReadToDescendant("SystemObject");
						while (xmlReader.Name == "SystemObject")
						{
							DeploymentObject deploymentObject = new DeploymentObject();
							deploymentObject.Id = new Guid(xmlReader.GetAttribute("Id"));
							deploymentObject.ObjectType = (SPObjectType)Enum.Parse(typeof(SPObjectType), xmlReader.GetAttribute("Type"));
							deploymentObject.Path = SPResourcePath.FromDecodedUrl(xmlReader.GetAttribute("Url"));
							this.ObjectManager.SystemObjectMap.Add(deploymentObject.Id, deploymentObject);
							xmlReader.Read();
						}
						xmlReader.Read();
						xmlReader.ReadToDescendant("List");
						while (xmlReader.Name == "List")
						{
							this.ObjectManager.RootWebOnlyList.Add(new Guid(xmlReader.GetAttribute("Id")), true);
							xmlReader.Read();
						}
					}
					finally
					{
						if (xmlReader2 != null)
						{
							((IDisposable)xmlReader2).Dispose();
						}
					}
				}
			}
		}

		// Token: 0x0600FF60 RID: 65376 RVA: 0x00647F20 File Offset: 0x00646120
		private SPImportObjectCollection DeserializeRootObjectMap()
		{
			SPImportObjectCollection spimportObjectCollection = new SPImportObjectCollection();
			if (this.Settings.RetainObjectIdentity)
			{
				return spimportObjectCollection;
			}
			using (Stream stream = base.DataFileManager.FileStreamFromDataFile(base.DataFileManager.RootObjectMapFileName))
			{
				XmlReader xmlReader2;
				XmlReader xmlReader = (xmlReader2 = SPImport.CreateXmlReader(stream, "urn:deployment-rootobjectmap-schema", "DeploymentRootObjectMap.xsd", this.Settings.UseConstrainedXSDValidation));
				try
				{
					xmlReader.Read();
					xmlReader.ReadToNextSibling("RootObjects");
					xmlReader.ReadToDescendant("RootObject");
					while (xmlReader.Name == "RootObject")
					{
						Guid guid = new Guid(xmlReader.GetAttribute("Id"));
						string attribute = xmlReader.GetAttribute("Url");
						SPDeploymentObjectType spdeploymentObjectType = (SPDeploymentObjectType)Enum.Parse(typeof(SPDeploymentObjectType), xmlReader.GetAttribute("Type"));
						Guid guid2 = new Guid(xmlReader.GetAttribute("ParentId"));
						string attribute2 = xmlReader.GetAttribute("WebUrl");
						string targetParentUrl = this.GetTargetParentUrl(attribute, (SPObjectType)spdeploymentObjectType, attribute2);
						bool flag = bool.Parse(xmlReader.GetAttribute("IsDependency"));
						SPImportObject spimportObject = new SPImportObject(guid, spdeploymentObjectType, guid2, attribute, targetParentUrl, null, flag);
						this.ObjectManager.RootObjectMap.Add(guid, spimportObject);
						spimportObjectCollection.Add(spimportObject);
						xmlReader.Read();
					}
				}
				finally
				{
					if (xmlReader2 != null)
					{
						((IDisposable)xmlReader2).Dispose();
					}
				}
			}
			return spimportObjectCollection;
		}

		// Token: 0x0600FF61 RID: 65377 RVA: 0x006480B8 File Offset: 0x006462B8
		private void DeserializeUserGroupMap()
		{
			SPSite site = base.Site;
			ImportStreamingContext context = this.ObjectManager.Context;
			using (Stream stream = base.DataFileManager.FileStreamFromDataFile(base.DataFileManager.UserGroupMapFileName))
			{
				if (stream != null)
				{
					XmlReader xmlReader2;
					XmlReader xmlReader = (xmlReader2 = SPImport.CreateXmlReader(stream, "urn:deployment-usergroupmap-schema", "DeploymentUserGroupMap.xsd", this.Settings.UseConstrainedXSDValidation));
					try
					{
						xmlReader.Read();
						xmlReader.ReadToNextSibling("UserGroupMap");
						if (!this.ObjectManager.IsFinalGroupFixup)
						{
							xmlReader.ReadToDescendant("Users");
							UsersImport usersImport = new UsersImport(context, site, null, xmlReader, 100);
							usersImport.Run();
						}
						else
						{
							xmlReader.ReadToDescendant("Groups");
						}
						GroupsImport groupsImport = new GroupsImport(context, site, null, xmlReader, 1);
						groupsImport.Run();
					}
					finally
					{
						if (xmlReader2 != null)
						{
							((IDisposable)xmlReader2).Dispose();
						}
					}
				}
			}
		}

		// Token: 0x0600FF62 RID: 65378 RVA: 0x006481B0 File Offset: 0x006463B0
		private void DeserializeLookupListMap()
		{
			string empty = string.Empty;
			using (Stream stream = base.DataFileManager.FileStreamFromDataFile(base.DataFileManager.LookupListMapFileName, out empty, false))
			{
				if (stream != null)
				{
					XmlReader xmlReader2;
					XmlReader xmlReader = (xmlReader2 = SPImport.CreateXmlReader(stream, "urn:deployment-lookuplistmap-schema", "DeploymentLookupListMap.xsd", this.Settings.UseConstrainedXSDValidation));
					try
					{
						xmlReader.Read();
						xmlReader.ReadToNextSibling("LookupLists");
						xmlReader.ReadToDescendant("LookupList");
						while (xmlReader.NodeType != XmlNodeType.EndElement && xmlReader.Name == "LookupList")
						{
							bool flag = bool.Parse(xmlReader.GetAttribute("Included"));
							Guid guid = new Guid(xmlReader.GetAttribute("Id"));
							string attribute = xmlReader.GetAttribute("Url");
							DeploymentLookupList deploymentLookupList = new DeploymentLookupList(guid, attribute, flag);
							this.ObjectManager.LookupListMap.Add(guid, deploymentLookupList);
							xmlReader.ReadToDescendant("LookupItem");
							while (xmlReader.Name == "LookupItem")
							{
								int num = int.Parse(xmlReader.GetAttribute("Id"), CultureInfo.InvariantCulture);
								DeploymentLookupItem deploymentLookupItem = new DeploymentLookupItem(num);
								deploymentLookupItem.IncludedInPackage = bool.Parse(xmlReader.GetAttribute("Included"));
								deploymentLookupItem.DocId = new Guid(xmlReader.GetAttribute("DocId"));
								deploymentLookupItem.Url = xmlReader.GetAttribute("Url");
								deploymentLookupList.Items.Add(num, deploymentLookupItem);
								xmlReader.ReadToNextSibling("LookupItem");
							}
							if (xmlReader.NodeType == XmlNodeType.EndElement)
							{
								xmlReader.Read();
							}
							if (xmlReader.NodeType == XmlNodeType.EndElement && xmlReader.Name == "LookupList")
							{
								xmlReader.ReadToNextSibling("LookupList");
							}
						}
					}
					finally
					{
						if (xmlReader2 != null)
						{
							((IDisposable)xmlReader2).Dispose();
						}
					}
				}
			}
		}

		// Token: 0x0600FF63 RID: 65379 RVA: 0x006483C0 File Offset: 0x006465C0
		private string GetTargetParentUrl(string objectUrl, SPObjectType objectType, string objectWebUrl)
		{
			string text = string.Empty;
			string text3;
			if (!string.IsNullOrEmpty(this.Settings.WebUrl))
			{
				if (objectType == SPObjectType.Web)
				{
					return this.Settings.WebUrl;
				}
				string text2 = SPUtility.ConvertToServiceRelUrl(objectUrl, objectWebUrl);
				text3 = this.ObjectManager.CombineUrl(this.Settings.WebUrl, text2);
			}
			else
			{
				string serverRelUrlFromFullUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(this.m_exportSettings.SiteUrl);
				ULS.SendTraceTag(20235023U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Trying to convert to web relative url: [objectUrl:{0}, exportsettings siteUrl:{1}, sourceServerRelativeUrl:{2}]", new object[]
				{
					objectUrl,
					this.m_exportSettings.SiteUrl,
					serverRelUrlFromFullUrl
				}));
				string text4 = SPUtility.ConvertToServiceRelUrl(objectUrl, serverRelUrlFromFullUrl);
				text3 = this.ObjectManager.CombineUrl(base.Site.ServerRelativeUrl, text4);
			}
			if (text3 != null)
			{
				Regex regex = new Regex("^(?<1>.*)/(?<2>[^/]*)$");
				text = regex.Match(text3).Groups[1].ToString();
				if (!text.EndsWith("/"))
				{
					text += "/";
				}
			}
			return text;
		}

		// Token: 0x0600FF64 RID: 65380 RVA: 0x006484D4 File Offset: 0x006466D4
		private static string PathToSchema(string fileName, bool constrainedXSDValidation)
		{
			string text = (constrainedXSDValidation ? "template\\xml\\MigrationPipe" : "template\\xml");
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(text, 15);
			if (versionedGenericSetupPath[versionedGenericSetupPath.Length - 1] == '\\')
			{
				return versionedGenericSetupPath + fileName;
			}
			return versionedGenericSetupPath + "\\" + fileName;
		}

		// Token: 0x0600FF65 RID: 65381 RVA: 0x00648520 File Offset: 0x00646720
		private void DeserializeObjects()
		{
			SPImport.XmlReaderAndStream xmlReaderAndStream = null;
			SPObjectType spobjectType = SPObjectType.Min;
			try
			{
				if (base.DataFileManager.ManifestFiles.Count == 0)
				{
				}
				while ((xmlReaderAndStream = this.GetNextManifestFile(xmlReaderAndStream)) != null)
				{
					XmlReader xmlReader = xmlReaderAndStream.XmlReader;
					while (!xmlReader.EOF && xmlReader.SchemaInfo.SchemaType.Name == "SPGenericObject" && xmlReader.NodeType == XmlNodeType.Element)
					{
						DeploymentObject deploymentObject = this.ObjectManager.ProcessObject(xmlReader);
						base.ObjectsProcessed++;
						if (deploymentObject != null && deploymentObject.ObjectType == SPObjectType.Feature)
						{
							base.ObjectsProcessed--;
						}
						if (this.ObjectImported != null)
						{
							this.OnObjectImported(deploymentObject);
							if (deploymentObject.ObjectType == SPObjectType.Web)
							{
								this.ObjectManager.SetCurrentWeb(null);
							}
						}
						if (spobjectType == SPObjectType.List && deploymentObject.ObjectType != SPObjectType.List)
						{
							try
							{
								this.ObjectManager.FixBrokenLookups();
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1718907959U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error fixing broken lookups: {0}", new object[] { ex.Message }));
							}
						}
						spobjectType = deploymentObject.ObjectType;
						SPObjectType objectType = deploymentObject.ObjectType;
						if (objectType == SPObjectType.Min)
						{
							goto IL_010A;
						}
						switch (objectType)
						{
						case SPObjectType.ListItem:
						case SPObjectType.DocLibFolder:
						case SPObjectType.DocLibFile:
							goto IL_010A;
						case SPObjectType.File:
							break;
						default:
							if (objectType == SPObjectType.Feature)
							{
								goto IL_010A;
							}
							break;
						}
						IL_0110:
						if (!(xmlReader.SchemaInfo.SchemaType.Name == "SPGenericObject") || xmlReader.NodeType != XmlNodeType.Element)
						{
							xmlReader.ReadToNextSibling("SPObject");
							continue;
						}
						continue;
						IL_010A:
						base.CheckCancel();
						goto IL_0110;
					}
				}
				this.Log(DeploymentLogSeverity.Verbose, "Performing final fixups.");
				SPImportContext.Current.Status = SPDeploymentStatus.FinalFixup;
				this.ObjectManager.IsFinalFixup = true;
				this.ObjectManager.ApplyPendingFieldUpdates();
				this.ObjectManager.ResolveUsersAndGroups();
				this.ObjectManager.ImportWebStructure();
				this.ObjectManager.FixToBeDeletedLookups();
				this.ObjectManager.FixBrokenLookups();
				this.ObjectManager.FixBrokenLinks();
				this.ObjectManager.FixBrokenRelatedItems();
				this.ObjectManager.FixBrokenListModifiedTime();
			}
			finally
			{
				if (this.ObjectManager != null && this.ObjectManager.CurrentWeb != null)
				{
					this.ObjectManager.CurrentWeb.Close();
					this.ObjectManager.SetCurrentWeb(null);
				}
				if (xmlReaderAndStream != null)
				{
					xmlReaderAndStream.Close();
				}
			}
		}

		// Token: 0x0600FF66 RID: 65382 RVA: 0x0064879C File Offset: 0x0064699C
		private SPImport.XmlReaderAndStream GetNextManifestFile(SPImport.XmlReaderAndStream reader)
		{
			if (reader != null)
			{
				reader.Close();
				reader = null;
			}
			Stream nextManifestStream = base.DataFileManager.GetNextManifestStream();
			if (nextManifestStream != null)
			{
				reader = new SPImport.XmlReaderAndStream();
				reader.Stream = nextManifestStream;
				XmlReader xmlReader = SPImport.CreateXmlReader(nextManifestStream, "urn:deployment-manifest-schema", "DeploymentManifest.xsd", this.Settings.UseConstrainedXSDValidation);
				reader.XmlReader = xmlReader;
				xmlReader.MoveToContent();
				xmlReader.ReadToDescendant("SPObject");
			}
			return reader;
		}

		// Token: 0x0600FF67 RID: 65383 RVA: 0x0064880C File Offset: 0x00646A0C
		private void OnUncompressing()
		{
			if (this.Uncompressing != null)
			{
				SPImportContext.Current.Status = SPDeploymentStatus.Uncompressing;
				SPDeploymentEventArgs e = new SPDeploymentEventArgs(SPDeploymentStatus.Uncompressing, base.ObjectsProcessed, base.ObjectsTotal, base.DataFileManager.DataFilePath);
				this.Uncompressing(this, e);
			}
		}

		// Token: 0x0600FF68 RID: 65384 RVA: 0x00648858 File Offset: 0x00646A58
		internal void OnObjectImported(DeploymentObject importedObject)
		{
			if (this.ObjectImported != null && importedObject != null && importedObject.SPObject != null)
			{
				SPDeploymentObjectType spdeploymentObjectType = SPImport.GetSPDeploymentObjectType(importedObject.SPObject);
				if (spdeploymentObjectType != SPDeploymentObjectType.Invalid)
				{
					SPObjectImportedEventArgs e = new SPObjectImportedEventArgs(spdeploymentObjectType, importedObject, new SPObjectImportedEventArgs.TargetURLAndIdCallback(SPImport.GetTargetUrlAndIdFromSPObject));
					this.ObjectImported(this, e);
				}
			}
		}

		// Token: 0x0600FF69 RID: 65385 RVA: 0x006488AC File Offset: 0x00646AAC
		private static SPDeploymentObjectType GetSPDeploymentObjectType(object importedObject)
		{
			SPDeploymentObjectType spdeploymentObjectType = SPDeploymentObjectType.Invalid;
			if (importedObject is SPWeb)
			{
				spdeploymentObjectType = SPDeploymentObjectType.Web;
			}
			else if (importedObject is SPList)
			{
				spdeploymentObjectType = SPDeploymentObjectType.List;
			}
			else if (importedObject is SPListItem)
			{
				spdeploymentObjectType = SPDeploymentObjectType.ListItem;
			}
			else if (importedObject is SPFolder)
			{
				spdeploymentObjectType = SPDeploymentObjectType.Folder;
			}
			else if (importedObject is SPFile)
			{
				spdeploymentObjectType = SPDeploymentObjectType.File;
			}
			return spdeploymentObjectType;
		}

		// Token: 0x0600FF6A RID: 65386 RVA: 0x006488F8 File Offset: 0x00646AF8
		private static void GetTargetUrlAndIdFromSPObject(DeploymentObject deployObject, out string targetUrl, out Guid targetId)
		{
			targetUrl = null;
			targetId = Guid.Empty;
			if (deployObject.SPObject == null)
			{
				return;
			}
			if (deployObject.SPObject is SPWeb)
			{
				targetUrl = ((SPWeb)deployObject.SPObject).ServerRelativeUrl;
				targetId = ((SPWeb)deployObject.SPObject).ID;
				return;
			}
			if (deployObject.SPObject is SPList)
			{
				targetUrl = ((SPList)deployObject.SPObject).RootFolder.ServerRelativeUrl;
				targetId = ((SPList)deployObject.SPObject).ID;
				return;
			}
			if (deployObject.SPObject is SPListItem)
			{
				targetUrl = (string)((SPListItem)deployObject.SPObject).GetValue("FileRef");
				targetId = ((SPListItem)deployObject.SPObject).UniqueId;
				return;
			}
			if (deployObject.SPObject is SPFolder)
			{
				targetUrl = ((SPFolder)deployObject.SPObject).ServerRelativeUrl;
				targetId = ((SPFolder)deployObject.SPObject).UniqueId;
				return;
			}
			if (deployObject.SPObject is SPFile)
			{
				targetUrl = ((SPFile)deployObject.SPObject).ServerRelativeUrl;
				targetId = ((SPFile)deployObject.SPObject).UniqueId;
			}
		}

		// Token: 0x0600FF6B RID: 65387 RVA: 0x00648A38 File Offset: 0x00646C38
		private void VerifyManifestFileForRetry(object sender, SPDeploymentGetDataFileEventArgs e)
		{
			if (this.Settings.MigrationJobWorkItem == null)
			{
				return;
			}
			if (this.Settings.InRetryMode)
			{
				if (string.Compare(e.fileName, this.Settings.LastManifestFileName, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(e.fileContentMD5, this.Settings.LastManifestContentMD5, StringComparison.Ordinal) != 0)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Cancel retrying manifest file {0} due to the downloaded manifest content MD5 {1} is different from the value saved by previous job execution which is {2}.", new object[]
					{
						e.fileName,
						e.fileContentMD5,
						this.Settings.LastManifestContentMD5
					});
					ULS.SendTraceTag(7628488U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, text);
					this.Log(DeploymentLogSeverity.FatalError, SPResource.GetString("ManifestFileChangedSinceLastRun", new object[]
					{
						e.fileName,
						this.Settings.JobId
					}));
					this.Cancel();
					base.CheckCancel();
					return;
				}
			}
			else
			{
				this.Settings.LastManifestFileName = e.fileName;
				this.Settings.LastManifestContentMD5 = e.fileContentMD5;
			}
		}

		// Token: 0x0600FF6C RID: 65388 RVA: 0x00648B4C File Offset: 0x00646D4C
		private void UpdateCheckpointObjectForRetry(Guid currentObjectId)
		{
			if (base.DeploymentSettings.MigrationJobWorkItem == null || !string.IsNullOrEmpty(base.DeploymentSettings.FileLocation))
			{
				return;
			}
			if (base.DeploymentSettings.InRetryMode)
			{
				if (base.DeploymentSettings.LastObjectId != currentObjectId)
				{
					this.Settings.UpdateVersions = SPUpdateVersions.Ignore;
				}
				else
				{
					if (this.Settings.MigrationType != SPMigrationType.Copy || (!SPKillSwitch.IsActivated(new Guid("386ba888-df4c-45d1-ba80-bf70cb70344b"), "03/15/2018", "HandleNamingConflitMigration") && this.Settings.NameConflictBehavior == SPMigrationNameConflictBehavior.Replace))
					{
						this.Settings.UpdateVersions = SPUpdateVersions.Overwrite;
					}
					base.DeploymentSettings.InRetryMode = false;
					this.m_reachedRetryObject = true;
					ULS.SendTraceTag(7628489U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Reached the last saved checkpoint object {0}. UpdateVersions is set to [{1}]", new object[]
					{
						base.DeploymentSettings.LastObjectId,
						this.Settings.UpdateVersions.ToString().ToUpper()
					});
				}
			}
			else
			{
				if (base.DeploymentSettings.LastObjectRetryCount != 0)
				{
					base.DeploymentSettings.LastObjectRetryCount = 0;
				}
				base.DeploymentSettings.LastObjectId = currentObjectId;
			}
			if (this.ShouldUpdateCheckpoint())
			{
				base.SaveCheckpointObjectInfo();
				ULS.SendTraceTag(7628490U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Checkpoint update: latest object in process is {0} in manifest file {1}. Object retry count {2}. Total job retry count {3}.", new object[]
				{
					base.DeploymentSettings.LastObjectId,
					base.DeploymentSettings.LastManifestFileName,
					base.DeploymentSettings.LastObjectRetryCount,
					base.DeploymentSettings.TotalJobRetryCount
				});
				this.m_lastCheckpointUpdateTime = DateTime.Now;
				if (this.m_initialCheckpointUpdateTime == DateTime.MinValue)
				{
					this.m_initialCheckpointUpdateTime = this.m_lastCheckpointUpdateTime;
					return;
				}
			}
			else
			{
				ULS.SendTraceTag(7628491U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Skip saving checkpoint for object {0}.", new object[] { currentObjectId });
			}
		}

		// Token: 0x0600FF6D RID: 65389 RVA: 0x00648D40 File Offset: 0x00646F40
		private void LogJobProgress(object sender, SPObjectBeforeDeserializeEventArgs e)
		{
			this.Settings.Logger.RealTimeLogger.LogJobProgress(this.Settings.Logger.Statistics, e.currentObjectId.ToString(), this.Settings.MigrationType);
		}

		// Token: 0x0600FF6E RID: 65390 RVA: 0x00648D94 File Offset: 0x00646F94
		private bool ShouldUpdateCheckpoint()
		{
			return (!base.DeploymentSettings.InRetryMode || this.m_reachedRetryObject) && ((this.m_reachedRetryObject && (this.m_initialCheckpointUpdateTime == DateTime.MinValue || this.m_initialCheckpointUpdateTime.AddSeconds(base.DeploymentSettings.CheckpointUpdateIntervalInSec).CompareTo(DateTime.Now) >= 0)) || this.m_lastCheckpointUpdateTime == DateTime.MinValue || this.m_lastCheckpointUpdateTime.AddSeconds(base.DeploymentSettings.CheckpointUpdateIntervalInSec).CompareTo(DateTime.Now) <= 0);
		}

		// Token: 0x0600FF6F RID: 65391 RVA: 0x00648E3C File Offset: 0x0064703C
		private void FixMissingDocIds()
		{
			SPFeature spfeature = null;
			try
			{
				spfeature = base.Site.Features.GetFeature(SPImport.docIdFeatureId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34996481U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string.Format("FixMissingDocIds: Failed to retrieve the Doc ID Feature for the site {0}. Exception: {1}", this.Settings.SiteUrl, ex.Message));
				return;
			}
			if (spfeature != null)
			{
				try
				{
					ULS.SendTraceTag(34996482U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format("FixMissingDocIds: Retrieved the Feature: {0} ({1}) for the site {2}.", spfeature.DisplayName, spfeature.DefinitionId, this.Settings.SiteUrl));
					string text = Assembly.GetExecutingAssembly().FullName;
					text = text.Replace("Microsoft.SharePoint", "Microsoft.Office.DocumentManagement");
					Assembly assembly = Assembly.Load(text);
					Type type = assembly.GetType("Microsoft.Office.DocumentManagement.DocumentId");
					MethodInfo methodInfo = type.GetMethod("IsAssignmentEnabled", new Type[] { typeof(SPSite) });
					bool flag = (bool)methodInfo.Invoke(null, new object[] { base.Site });
					type = assembly.GetType("Microsoft.Office.DocumentManagement.Internal.DocIdEnableWorkitem");
					methodInfo = type.GetMethod("ScheduleWorkitem", new Type[]
					{
						typeof(SPSite),
						typeof(string),
						typeof(bool),
						typeof(bool),
						typeof(bool),
						typeof(bool)
					});
					methodInfo.Invoke(null, new object[] { base.Site, null, flag, true, false, false });
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(34996483U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string.Format("FixMissingDocIds: Failed schedule Doc ID assignment for site {0}. Exception: {1}", this.Settings.SiteUrl, ex2.Message));
				}
			}
		}

		// Token: 0x04009D80 RID: 40320
		private static Guid docIdFeatureId = new Guid("B50E3104-6812-424f-A011-CC90E6327318");

		// Token: 0x04009D81 RID: 40321
		private SqlSession m_sqlSession;

		// Token: 0x04009D82 RID: 40322
		private SPExportSettings m_exportSettings;

		// Token: 0x04009D83 RID: 40323
		private string ImportName = SPResource.GetString("Import", new object[0]);

		// Token: 0x04009D84 RID: 40324
		private DateTime m_lastCheckpointUpdateTime = DateTime.MinValue;

		// Token: 0x04009D85 RID: 40325
		private DateTime m_initialCheckpointUpdateTime = DateTime.MinValue;

		// Token: 0x04009D86 RID: 40326
		private bool m_reachedRetryObject;

		// Token: 0x02001824 RID: 6180
		private class XmlReaderAndStream
		{
			// Token: 0x0600FF75 RID: 65397 RVA: 0x00649085 File Offset: 0x00647285
			public void Close()
			{
				if (this.Stream != null)
				{
					this.Stream.Close();
				}
				if (this.XmlReader != null)
				{
					this.XmlReader.Close();
				}
			}

			// Token: 0x04009D89 RID: 40329
			public XmlReader XmlReader;

			// Token: 0x04009D8A RID: 40330
			public Stream Stream;
		}
	}
}
