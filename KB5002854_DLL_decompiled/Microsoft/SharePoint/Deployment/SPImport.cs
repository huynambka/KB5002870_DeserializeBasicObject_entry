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

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPImport : SPDeployment
{
	private class XmlReaderAndStream
	{
		public XmlReader XmlReader;

		public Stream Stream;

		public void Close()
		{
			if (Stream != null)
			{
				Stream.Close();
			}
			if (XmlReader != null)
			{
				XmlReader.Close();
			}
		}
	}

	private static Guid docIdFeatureId = new Guid("B50E3104-6812-424f-A011-CC90E6327318");

	private SqlSession m_sqlSession;

	private SPExportSettings m_exportSettings;

	private string ImportName = SPResource.GetString("Import");

	private DateTime m_lastCheckpointUpdateTime = DateTime.MinValue;

	private DateTime m_initialCheckpointUpdateTime = DateTime.MinValue;

	private bool m_reachedRetryObject;

	internal override string Name => ImportName;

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

	internal ImportObjectManager ObjectManager
	{
		get
		{
			return m_objectManager as ImportObjectManager;
		}
		private set
		{
			m_objectManager = value;
		}
	}

	public event EventHandler<SPDeploymentEventArgs> Uncompressing;

	public event EventHandler<SPObjectImportedEventArgs> ObjectImported;

	public SPImport()
	{
	}

	public SPImport(SPImportSettings settings)
	{
		Settings = settings;
	}

	public SPImport(Uri sourceSiteUrl, string dataFileLocation, string baseDataFileName)
	{
		Settings = new SPImportSettings(sourceSiteUrl, dataFileLocation, baseDataFileName);
	}

	public override void Run()
	{
		bool flag = false;
		DateTime now = DateTime.Now;
		try
		{
			Settings.Logger.Deployment = this;
			Settings.Logger.Statistics.Reset();
			Settings.Logger.JobId = Settings.JobId;
			Settings.Logger.AzureQueueReportUri = Settings.AzureQueueReportUri;
			Settings.Logger.Key = Settings.Key;
			Settings.Logger.EncryptionMethod = Settings.EncryptionMethod;
			Settings.Logger.IngestionTaskKey = Settings.IngestionTaskKey;
			Settings.Logger.RealTimeLogger.AddDebugQueue(Settings.AzureQueueDebugUri);
			Settings.Logger.RealTimeLogger.AddReportingQueue(Settings.AzureQueueReportUri, Settings.MigrationType == SPMigrationType.None);
			Settings.Logger.RealTimeLogger.MigrationType = Settings.MigrationType;
			Settings.Logger.RealTimeLogger.MigrationDirection = SPDeploymentDirection.Import;
			Log(DeploymentLogSeverity.None, SPResource.GetString("StartTime", now));
			Log(DeploymentLogSeverity.None, SPResource.GetString("CorrelationId", ULS.CorrelationGetVisibleID().ToString()));
			Log(DeploymentLogSeverity.Important, SPResource.GetString("InitializingImportExport", ImportName));
			InitializeImport();
			Settings.Logger.RealTimeLogger.LogJobStart(Settings.SiteId.ToString(), Settings.SiteUrl, Settings.WebId.ToString(), Settings.DbId.ToString(), Settings.SubscriptionId.ToString(), Settings.MigrationJobWorkItem, Settings.InRetryMode);
			CheckCancel();
			if (Settings.FileCompression)
			{
				OnUncompressing();
				((ImportDataFileManager)base.DataFileManager).Uncompress(base.Site.Request);
			}
			Audit(start: true);
			SPImportContext.Current.Status = SPDeploymentStatus.InProgress;
			EnsureVersion();
			ObjectManager.DeserializeViewForms(Settings.UseConstrainedXSDValidation);
			VerifyRequirements();
			CheckCancel();
			DeserializeExportSettings();
			Settings.Validate(m_exportSettings);
			DeserializeSystemData();
			m_schemaVersion.Validate(m_site);
			DeserializeUserGroupMap();
			if (!ObjectManager.ResolvedAllGroups)
			{
				Log(DeploymentLogSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "Final group fixup."));
				ObjectManager.IsFinalGroupFixup = true;
				DeserializeUserGroupMap();
				ObjectManager.IsFinalGroupFixup = false;
			}
			DeserializeLookupListMap();
			ObjectManager.Context.ViewForms.Deserialize(Settings.UseConstrainedXSDValidation);
			SPImportObjectCollection rootObjects = DeserializeRootObjectMap();
			CheckCancel();
			Log(DeploymentLogSeverity.Important, SPResource.GetString("StartingContentImport"));
			OnStarted(new SPDeploymentEventArgs(SPDeploymentStatus.Started, base.ObjectsProcessed, base.ObjectsTotal, base.DataFileManager.DataFilePath, rootObjects));
			Log(DeploymentLogSeverity.Progress, SPResource.GetString("ObjectsImport"));
			DeserializeObjects();
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPOMigrationDisableAndEnableDocIDFeature) && !m_exportSettings.SourceType.ToString().Equals(SPSourceType.SharePoint))
			{
				FixMissingDocIds();
			}
			flag = true;
			LogLastRealTimeEvent(null);
		}
		catch (UnauthorizedAccessException ex)
		{
			Settings.Logger.Log(DeploymentLogSeverity.FatalError, ex, throwNewException: false);
			LogLastRealTimeEvent(ex);
			SPGlobal.HandleUnauthorizedAccessException(ex);
			throw;
		}
		catch (Exception ex2)
		{
			if (!Settings.IsMigrationJob || !DeploymentLogger.IsCatastrophicSystemError(ex2))
			{
				Settings.Logger.Log(DeploymentLogSeverity.FatalError, ex2, throwNewException: false);
			}
			LogLastRealTimeEvent(ex2);
			throw;
		}
		finally
		{
			Audit(start: false);
			SPImportContext.Current.Status = SPDeploymentStatus.Completed;
			SPImportContext.Current.IsRunning = false;
			SPImportContext.Current.RetainObjectIdentity = false;
			if (ObjectManager != null && ObjectManager.ExportObjectWeb != null)
			{
				ObjectManager.ExportObjectWeb.Dispose();
				ObjectManager.ExportObjectWeb = null;
			}
			if (base.DataFileManager != null)
			{
				base.DataFileManager.DeleteTempDirectory();
			}
			OnCompleted();
			if (flag)
			{
				Log(DeploymentLogSeverity.Important, SPResource.GetString("CompletedImportExport", ImportName));
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("ExportFile", Settings.FileLocation + Settings.BaseFileName);
				dictionary.Add("Security", Convert.ToString(Settings.IncludeSecurity));
				Dictionary<string, string> details = dictionary;
				SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.ImportExport.Import", Settings.SiteUrl, details);
			}
			else
			{
				Log(DeploymentLogSeverity.Important, SPResource.GetString("FatallyCompletedImportExport", ImportName));
			}
			DateTime now2 = DateTime.Now;
			Log(DeploymentLogSeverity.None, SPResource.GetString("FinishTime", now2));
			TimeSpan timeSpan = now2 - now;
			Log(DeploymentLogSeverity.None, string.Format(CultureInfo.InvariantCulture, "Duration: {0}", new object[1] { SPDeployment.FormatTimeSpan(now2 - now) }));
			Log(DeploymentLogSeverity.None, string.Format(CultureInfo.InvariantCulture, "Byte imported: {0:N} at {1:N} bytes per second", new object[2]
			{
				Settings.Logger.Statistics.ByteProcessed,
				(double)Settings.Logger.Statistics.ByteProcessed / timeSpan.TotalSeconds
			}));
			Log(DeploymentLogSeverity.None, string.Format(CultureInfo.InvariantCulture, "Total Processed Objects: {0}", new object[1] { base.ObjectsProcessed }));
			Log(DeploymentLogSeverity.None, SPResource.GetString("BackupRestoreWarningCount", Settings.Logger.Statistics.Warnings));
			Log(DeploymentLogSeverity.None, SPResource.GetString("BackupRestoreErrorCount", Settings.Logger.Statistics.Errors));
			if (base.Site != null)
			{
				base.Site.Close();
				base.Site = null;
			}
		}
	}

	public override void Cancel()
	{
		base.Cancel();
		Log(DeploymentLogSeverity.Progress, SPResource.GetString("CancelingImportExport"));
	}

	private void Log(DeploymentLogSeverity severity, string message)
	{
		Settings.Logger.Log(severity, message);
	}

	private void InitializeImport()
	{
		if (!SPUtilityInternal.IsUserAuthenticated)
		{
			throw new UnauthorizedAccessException();
		}
		SPImportContext.Current.Status = SPDeploymentStatus.Started;
		SPImportContext.Current.IsRunning = true;
		SPImportContext.Current.RetainObjectIdentity = Settings.RetainObjectIdentity;
		Settings.Validate();
		if (Settings.IsMove || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct))
		{
			base.Site = new SPSite(Settings.SiteUrl, SPUserToken.SystemAccount);
		}
		else if (Settings.UserToken != null)
		{
			base.Site = new SPSite(Settings.SiteUrl, Settings.UserToken);
		}
		else
		{
			base.Site = new SPSite(Settings.SiteUrl);
		}
		if (base.Site.ReadOnly || base.Site.WriteLocked)
		{
			throw new SPException(SPResource.GetString("CannotImportToLockedSite"));
		}
		m_sqlSession = base.Site.SqlSession;
		base.DataFileManager = new ImportDataFileManager(Settings);
		base.DataFileManager.Initialize();
		((ImportDataFileManager)base.DataFileManager).GetDataFile += VerifyManifestFileForRetry;
		ObjectManager = new ImportObjectManager(this, base.Site, Settings, m_sqlSession, base.DataFileManager as ImportDataFileManager, new ViewFormsList(base.DataFileManager));
		XmlFormatter xmlFormatter = ObjectManager.XmlFormatter;
		if (xmlFormatter != null)
		{
			xmlFormatter.BeforeDeserialize += delegate(object sender, SPObjectBeforeDeserializeEventArgs e)
			{
				UpdateCheckpointObjectForRetry(e.currentObjectId);
			};
			xmlFormatter.BeforeDeserialize += delegate
			{
				CancelDeletedMigrationJob();
			};
			xmlFormatter.BeforeDeserialize += delegate
			{
				CancelMigrationJobWithTooManyFailures();
			};
			xmlFormatter.BeforeDeserialize += LogJobProgress;
			if (!SPKillSwitch.IsActivated(new Guid("487fb6e8-8744-4222-b291-5a2c8201e389"), "03/08/2018", "SqlThrottleInImport") && Settings.IsMigrationJob && Settings.MigrationType != SPMigrationType.Copy)
			{
				xmlFormatter.BeforeDeserialize += delegate
				{
					CheckAndWaitOnDbUtilization();
				};
			}
		}
		if (base.DeploymentSettings.InRetryMode)
		{
			UpdateRetryCount();
			SaveCheckpointObjectInfo();
		}
		_ = Settings.MigrationJobWorkItem;
	}

	private void EnsureVersion()
	{
		XmlReader xmlReader = null;
		using Stream stream = base.DataFileManager.FileStreamFromDataFile(base.DataFileManager.SystemDataFileName);
		if (stream == null)
		{
			return;
		}
		using (xmlReader = CreateXmlReader(stream, "urn:deployment-systemdata-schema", "DeploymentSystemData.xsd", Settings.UseConstrainedXSDValidation))
		{
			xmlReader.Read();
			xmlReader.ReadToNextSibling("SystemData");
			xmlReader.ReadToDescendant("SchemaVersion");
			m_schemaVersion.Deserialize(xmlReader);
		}
	}

	private void VerifyRequirements()
	{
		ImportRequirementsManager importRequirementsManager = new ImportRequirementsManager((ImportDataFileManager)base.DataFileManager, base.Site);
		importRequirementsManager.DeserializeAndValidate();
		int count = importRequirementsManager.Warnings.Count;
		for (int i = 0; i < count; i++)
		{
			Settings.Logger.Log(DeploymentLogSeverity.Warning, null, importRequirementsManager.Warnings[i], i + 1 == count);
		}
	}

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
			xmlReaderSettings.Schemas.Add(schemaNamespace, PathToSchema(schemaFile, constrainedXSDValidation));
		}
		return XmlReader.Create(fs, xmlReaderSettings, (XmlParserContext)null);
	}

	private void DeserializeExportSettings()
	{
		XmlReader xmlReader = null;
		using (Stream stream = base.DataFileManager.FileStreamFromDataFile(base.DataFileManager.ExportSettingsFileName))
		{
			if (stream == null)
			{
				throw new FileNotFoundException("Missing Export Settings file stream", base.DataFileManager.ExportSettingsFileName);
			}
			using (xmlReader = CreateXmlReader(stream, "urn:deployment-exportsettings-schema", "DeploymentExportSettings.xsd", Settings.UseConstrainedXSDValidation))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(SPExportSettings), "urn:deployment-exportsettings-schema");
				m_exportSettings = (SPExportSettings)xmlSerializer.Deserialize(xmlReader);
				ObjectManager.ExportSettings = m_exportSettings;
				if (Settings.IsMove && !Settings.IsCrossGeoMove && m_exportSettings.ExportObjects.Count > 0)
				{
					using SPSite sPSite = ((Settings.UserToken != null) ? new SPSite(ObjectManager.ExportObjectRootLevelUrl, Settings.UserToken) : new SPSite(ObjectManager.ExportObjectRootLevelUrl));
					ObjectManager.ExportObjectWeb = sPSite.OpenWeb();
				}
			}
		}
		if (m_exportSettings != null)
		{
			ULS.SendTraceTag(17323345u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Migration Export Settings: UploadMethod: {0}, ToolName: {1}, SourceType: {2}, DetailedSource: {3}.", m_exportSettings.UploadMethod.ToString(), m_exportSettings.ToolName ?? string.Empty, m_exportSettings.SourceType.ToString(), m_exportSettings.DetailedSource ?? string.Empty);
			Settings.Logger.RealTimeLogger.LogJobProperty(m_exportSettings);
		}
	}

	private void DeserializeSystemData()
	{
		XmlReader xmlReader = null;
		using Stream stream = base.DataFileManager.FileStreamFromDataFile(base.DataFileManager.SystemDataFileName);
		if (stream == null)
		{
			return;
		}
		using (xmlReader = CreateXmlReader(stream, "urn:deployment-systemdata-schema", "DeploymentSystemData.xsd", Settings.UseConstrainedXSDValidation))
		{
			xmlReader.Read();
			xmlReader.ReadToNextSibling("SystemData");
			xmlReader.ReadToDescendant("SchemaVersion");
			m_schemaVersion.Deserialize(xmlReader);
			ObjectManager.DefaultDictionarySize = m_schemaVersion.ObjectsProcessed / 2;
			base.ObjectsTotal = m_schemaVersion.ObjectsProcessed;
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
				ObjectManager.SystemObjectMap.Add(deploymentObject.Id, deploymentObject);
				xmlReader.Read();
			}
			xmlReader.Read();
			xmlReader.ReadToDescendant("List");
			while (xmlReader.Name == "List")
			{
				ObjectManager.RootWebOnlyList.Add(new Guid(xmlReader.GetAttribute("Id")), value: true);
				xmlReader.Read();
			}
		}
	}

	private SPImportObjectCollection DeserializeRootObjectMap()
	{
		SPImportObjectCollection sPImportObjectCollection = new SPImportObjectCollection();
		if (Settings.RetainObjectIdentity)
		{
			return sPImportObjectCollection;
		}
		XmlReader xmlReader = null;
		using Stream fs = base.DataFileManager.FileStreamFromDataFile(base.DataFileManager.RootObjectMapFileName);
		using (xmlReader = CreateXmlReader(fs, "urn:deployment-rootobjectmap-schema", "DeploymentRootObjectMap.xsd", Settings.UseConstrainedXSDValidation))
		{
			xmlReader.Read();
			xmlReader.ReadToNextSibling("RootObjects");
			xmlReader.ReadToDescendant("RootObject");
			while (xmlReader.Name == "RootObject")
			{
				Guid guid = new Guid(xmlReader.GetAttribute("Id"));
				string attribute = xmlReader.GetAttribute("Url");
				SPDeploymentObjectType objectType = (SPDeploymentObjectType)Enum.Parse(typeof(SPDeploymentObjectType), xmlReader.GetAttribute("Type"));
				Guid parentId = new Guid(xmlReader.GetAttribute("ParentId"));
				string attribute2 = xmlReader.GetAttribute("WebUrl");
				string targetParentUrl = GetTargetParentUrl(attribute, (SPObjectType)objectType, attribute2);
				bool isDependency = bool.Parse(xmlReader.GetAttribute("IsDependency"));
				SPImportObject sPImportObject = new SPImportObject(guid, objectType, parentId, attribute, targetParentUrl, null, isDependency);
				ObjectManager.RootObjectMap.Add(guid, sPImportObject);
				sPImportObjectCollection.Add(sPImportObject);
				xmlReader.Read();
			}
			return sPImportObjectCollection;
		}
	}

	private void DeserializeUserGroupMap()
	{
		XmlReader xmlReader = null;
		SPSite site = base.Site;
		ImportStreamingContext context = ObjectManager.Context;
		using Stream stream = base.DataFileManager.FileStreamFromDataFile(base.DataFileManager.UserGroupMapFileName);
		if (stream == null)
		{
			return;
		}
		using (xmlReader = CreateXmlReader(stream, "urn:deployment-usergroupmap-schema", "DeploymentUserGroupMap.xsd", Settings.UseConstrainedXSDValidation))
		{
			xmlReader.Read();
			xmlReader.ReadToNextSibling("UserGroupMap");
			if (!ObjectManager.IsFinalGroupFixup)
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
	}

	private void DeserializeLookupListMap()
	{
		XmlReader xmlReader = null;
		string contentMD = string.Empty;
		using Stream stream = base.DataFileManager.FileStreamFromDataFile(base.DataFileManager.LookupListMapFileName, out contentMD, logIfNotExist: false);
		if (stream == null)
		{
			return;
		}
		using (xmlReader = CreateXmlReader(stream, "urn:deployment-lookuplistmap-schema", "DeploymentLookupListMap.xsd", Settings.UseConstrainedXSDValidation))
		{
			xmlReader.Read();
			xmlReader.ReadToNextSibling("LookupLists");
			xmlReader.ReadToDescendant("LookupList");
			while (xmlReader.NodeType != XmlNodeType.EndElement && xmlReader.Name == "LookupList")
			{
				bool includedInPackage = bool.Parse(xmlReader.GetAttribute("Included"));
				Guid guid = new Guid(xmlReader.GetAttribute("Id"));
				string attribute = xmlReader.GetAttribute("Url");
				DeploymentLookupList deploymentLookupList = new DeploymentLookupList(guid, attribute, includedInPackage);
				ObjectManager.LookupListMap.Add(guid, deploymentLookupList);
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
	}

	private string GetTargetParentUrl(string objectUrl, SPObjectType objectType, string objectWebUrl)
	{
		string text = string.Empty;
		string text2 = null;
		if (!string.IsNullOrEmpty(Settings.WebUrl))
		{
			if (objectType == SPObjectType.Web)
			{
				return Settings.WebUrl;
			}
			string childUrl = SPUtility.ConvertToServiceRelUrl(objectUrl, objectWebUrl);
			text2 = ObjectManager.CombineUrl(Settings.WebUrl, childUrl);
		}
		else
		{
			string serverRelUrlFromFullUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(m_exportSettings.SiteUrl);
			ULS.SendTraceTag(20235023u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Trying to convert to web relative url: [objectUrl:{0}, exportsettings siteUrl:{1}, sourceServerRelativeUrl:{2}]", new object[3] { objectUrl, m_exportSettings.SiteUrl, serverRelUrlFromFullUrl }));
			string childUrl2 = SPUtility.ConvertToServiceRelUrl(objectUrl, serverRelUrlFromFullUrl);
			text2 = ObjectManager.CombineUrl(base.Site.ServerRelativeUrl, childUrl2);
		}
		if (text2 != null)
		{
			Regex regex = new Regex("^(?<1>.*)/(?<2>[^/]*)$");
			text = regex.Match(text2).Groups[1].ToString();
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
		}
		return text;
	}

	private static string PathToSchema(string fileName, bool constrainedXSDValidation)
	{
		string strSubdir = (constrainedXSDValidation ? "template\\xml\\MigrationPipe" : "template\\xml");
		string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(strSubdir, 15);
		if (versionedGenericSetupPath[versionedGenericSetupPath.Length - 1] == '\\')
		{
			return versionedGenericSetupPath + fileName;
		}
		return versionedGenericSetupPath + "\\" + fileName;
	}

	private void DeserializeObjects()
	{
		XmlReaderAndStream xmlReaderAndStream = null;
		SPObjectType sPObjectType = SPObjectType.Min;
		try
		{
			if (base.DataFileManager.ManifestFiles.Count == 0)
			{
			}
			while ((xmlReaderAndStream = GetNextManifestFile(xmlReaderAndStream)) != null)
			{
				XmlReader xmlReader = xmlReaderAndStream.XmlReader;
				while (!xmlReader.EOF && xmlReader.SchemaInfo.SchemaType.Name == "SPGenericObject" && xmlReader.NodeType == XmlNodeType.Element)
				{
					DeploymentObject deploymentObject = ObjectManager.ProcessObject(xmlReader);
					base.ObjectsProcessed++;
					if (deploymentObject != null && deploymentObject.ObjectType == SPObjectType.Feature)
					{
						base.ObjectsProcessed--;
					}
					if (this.ObjectImported != null)
					{
						OnObjectImported(deploymentObject);
						if (deploymentObject.ObjectType == SPObjectType.Web)
						{
							ObjectManager.SetCurrentWeb(null);
						}
					}
					if (sPObjectType == SPObjectType.List && deploymentObject.ObjectType != SPObjectType.List)
					{
						try
						{
							ObjectManager.FixBrokenLookups();
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1718907959u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error fixing broken lookups: {0}", new object[1] { ex.Message }));
						}
					}
					sPObjectType = deploymentObject.ObjectType;
					switch (deploymentObject.ObjectType)
					{
					case SPObjectType.Min:
					case SPObjectType.ListItem:
					case SPObjectType.DocLibFolder:
					case SPObjectType.DocLibFile:
					case SPObjectType.Feature:
						CheckCancel();
						break;
					}
					if (!(xmlReader.SchemaInfo.SchemaType.Name == "SPGenericObject") || xmlReader.NodeType != XmlNodeType.Element)
					{
						xmlReader.ReadToNextSibling("SPObject");
					}
				}
			}
			Log(DeploymentLogSeverity.Verbose, "Performing final fixups.");
			SPImportContext.Current.Status = SPDeploymentStatus.FinalFixup;
			ObjectManager.IsFinalFixup = true;
			ObjectManager.ApplyPendingFieldUpdates();
			ObjectManager.ResolveUsersAndGroups();
			ObjectManager.ImportWebStructure();
			ObjectManager.FixToBeDeletedLookups();
			ObjectManager.FixBrokenLookups();
			ObjectManager.FixBrokenLinks();
			ObjectManager.FixBrokenRelatedItems();
			ObjectManager.FixBrokenListModifiedTime();
		}
		finally
		{
			if (ObjectManager != null && ObjectManager.CurrentWeb != null)
			{
				ObjectManager.CurrentWeb.Close();
				ObjectManager.SetCurrentWeb(null);
			}
			xmlReaderAndStream?.Close();
		}
	}

	private XmlReaderAndStream GetNextManifestFile(XmlReaderAndStream reader)
	{
		if (reader != null)
		{
			reader.Close();
			reader = null;
		}
		Stream nextManifestStream = base.DataFileManager.GetNextManifestStream();
		if (nextManifestStream != null)
		{
			reader = new XmlReaderAndStream();
			reader.Stream = nextManifestStream;
			XmlReader xmlReader = (reader.XmlReader = CreateXmlReader(nextManifestStream, "urn:deployment-manifest-schema", "DeploymentManifest.xsd", Settings.UseConstrainedXSDValidation));
			xmlReader.MoveToContent();
			xmlReader.ReadToDescendant("SPObject");
		}
		return reader;
	}

	private void OnUncompressing()
	{
		if (this.Uncompressing != null)
		{
			SPImportContext.Current.Status = SPDeploymentStatus.Uncompressing;
			SPDeploymentEventArgs e = new SPDeploymentEventArgs(SPDeploymentStatus.Uncompressing, base.ObjectsProcessed, base.ObjectsTotal, base.DataFileManager.DataFilePath);
			this.Uncompressing(this, e);
		}
	}

	internal void OnObjectImported(DeploymentObject importedObject)
	{
		if (this.ObjectImported != null && importedObject != null && importedObject.SPObject != null)
		{
			SPDeploymentObjectType sPDeploymentObjectType = GetSPDeploymentObjectType(importedObject.SPObject);
			if (sPDeploymentObjectType != SPDeploymentObjectType.Invalid)
			{
				SPObjectImportedEventArgs e = new SPObjectImportedEventArgs(sPDeploymentObjectType, importedObject, GetTargetUrlAndIdFromSPObject);
				this.ObjectImported(this, e);
			}
		}
	}

	private static SPDeploymentObjectType GetSPDeploymentObjectType(object importedObject)
	{
		SPDeploymentObjectType result = SPDeploymentObjectType.Invalid;
		if (importedObject is SPWeb)
		{
			result = SPDeploymentObjectType.Web;
		}
		else if (importedObject is SPList)
		{
			result = SPDeploymentObjectType.List;
		}
		else if (importedObject is SPListItem)
		{
			result = SPDeploymentObjectType.ListItem;
		}
		else if (importedObject is SPFolder)
		{
			result = SPDeploymentObjectType.Folder;
		}
		else if (importedObject is SPFile)
		{
			result = SPDeploymentObjectType.File;
		}
		return result;
	}

	private static void GetTargetUrlAndIdFromSPObject(DeploymentObject deployObject, out string targetUrl, out Guid targetId)
	{
		targetUrl = null;
		targetId = Guid.Empty;
		if (deployObject.SPObject != null)
		{
			if (deployObject.SPObject is SPWeb)
			{
				targetUrl = ((SPWeb)deployObject.SPObject).ServerRelativeUrl;
				targetId = ((SPWeb)deployObject.SPObject).ID;
			}
			else if (deployObject.SPObject is SPList)
			{
				targetUrl = ((SPList)deployObject.SPObject).RootFolder.ServerRelativeUrl;
				targetId = ((SPList)deployObject.SPObject).ID;
			}
			else if (deployObject.SPObject is SPListItem)
			{
				targetUrl = (string)((SPListItem)deployObject.SPObject).GetValue("FileRef");
				targetId = ((SPListItem)deployObject.SPObject).UniqueId;
			}
			else if (deployObject.SPObject is SPFolder)
			{
				targetUrl = ((SPFolder)deployObject.SPObject).ServerRelativeUrl;
				targetId = ((SPFolder)deployObject.SPObject).UniqueId;
			}
			else if (deployObject.SPObject is SPFile)
			{
				targetUrl = ((SPFile)deployObject.SPObject).ServerRelativeUrl;
				targetId = ((SPFile)deployObject.SPObject).UniqueId;
			}
		}
	}

	private void VerifyManifestFileForRetry(object sender, SPDeploymentGetDataFileEventArgs e)
	{
		if (Settings.MigrationJobWorkItem == null)
		{
			return;
		}
		if (Settings.InRetryMode)
		{
			if (string.Compare(e.fileName, Settings.LastManifestFileName, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(e.fileContentMD5, Settings.LastManifestContentMD5, StringComparison.Ordinal) != 0)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "Cancel retrying manifest file {0} due to the downloaded manifest content MD5 {1} is different from the value saved by previous job execution which is {2}.", new object[3] { e.fileName, e.fileContentMD5, Settings.LastManifestContentMD5 });
				ULS.SendTraceTag(7628488u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, output);
				Log(DeploymentLogSeverity.FatalError, SPResource.GetString("ManifestFileChangedSinceLastRun", e.fileName, Settings.JobId));
				Cancel();
				CheckCancel();
			}
		}
		else
		{
			Settings.LastManifestFileName = e.fileName;
			Settings.LastManifestContentMD5 = e.fileContentMD5;
		}
	}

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
				Settings.UpdateVersions = SPUpdateVersions.Ignore;
			}
			else
			{
				if (Settings.MigrationType != SPMigrationType.Copy || (!SPKillSwitch.IsActivated(new Guid("386ba888-df4c-45d1-ba80-bf70cb70344b"), "03/15/2018", "HandleNamingConflitMigration") && Settings.NameConflictBehavior == SPMigrationNameConflictBehavior.Replace))
				{
					Settings.UpdateVersions = SPUpdateVersions.Overwrite;
				}
				base.DeploymentSettings.InRetryMode = false;
				m_reachedRetryObject = true;
				ULS.SendTraceTag(7628489u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Reached the last saved checkpoint object {0}. UpdateVersions is set to [{1}]", base.DeploymentSettings.LastObjectId, Settings.UpdateVersions.ToString().ToUpper());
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
		if (ShouldUpdateCheckpoint())
		{
			SaveCheckpointObjectInfo();
			ULS.SendTraceTag(7628490u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Checkpoint update: latest object in process is {0} in manifest file {1}. Object retry count {2}. Total job retry count {3}.", base.DeploymentSettings.LastObjectId, base.DeploymentSettings.LastManifestFileName, base.DeploymentSettings.LastObjectRetryCount, base.DeploymentSettings.TotalJobRetryCount);
			m_lastCheckpointUpdateTime = DateTime.Now;
			if (m_initialCheckpointUpdateTime == DateTime.MinValue)
			{
				m_initialCheckpointUpdateTime = m_lastCheckpointUpdateTime;
			}
		}
		else
		{
			ULS.SendTraceTag(7628491u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Skip saving checkpoint for object {0}.", currentObjectId);
		}
	}

	private void LogJobProgress(object sender, SPObjectBeforeDeserializeEventArgs e)
	{
		Settings.Logger.RealTimeLogger.LogJobProgress(Settings.Logger.Statistics, e.currentObjectId.ToString(), Settings.MigrationType);
	}

	private bool ShouldUpdateCheckpoint()
	{
		if (base.DeploymentSettings.InRetryMode && !m_reachedRetryObject)
		{
			return false;
		}
		if (m_reachedRetryObject && (m_initialCheckpointUpdateTime == DateTime.MinValue || m_initialCheckpointUpdateTime.AddSeconds(base.DeploymentSettings.CheckpointUpdateIntervalInSec).CompareTo(DateTime.Now) >= 0))
		{
			return true;
		}
		if (!(m_lastCheckpointUpdateTime == DateTime.MinValue) && m_lastCheckpointUpdateTime.AddSeconds(base.DeploymentSettings.CheckpointUpdateIntervalInSec).CompareTo(DateTime.Now) > 0)
		{
			return false;
		}
		return true;
	}

	private void FixMissingDocIds()
	{
		SPFeature sPFeature = null;
		try
		{
			sPFeature = base.Site.Features.GetFeature(docIdFeatureId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34996481u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, $"FixMissingDocIds: Failed to retrieve the Doc ID Feature for the site {Settings.SiteUrl}. Exception: {ex.Message}");
			return;
		}
		if (sPFeature != null)
		{
			try
			{
				ULS.SendTraceTag(34996482u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, $"FixMissingDocIds: Retrieved the Feature: {sPFeature.DisplayName} ({sPFeature.DefinitionId}) for the site {Settings.SiteUrl}.");
				string fullName = Assembly.GetExecutingAssembly().FullName;
				fullName = fullName.Replace("Microsoft.SharePoint", "Microsoft.Office.DocumentManagement");
				Assembly assembly = Assembly.Load(fullName);
				Type type = assembly.GetType("Microsoft.Office.DocumentManagement.DocumentId");
				MethodInfo method = type.GetMethod("IsAssignmentEnabled", new Type[1] { typeof(SPSite) });
				bool flag = (bool)method.Invoke(null, new object[1] { base.Site });
				type = assembly.GetType("Microsoft.Office.DocumentManagement.Internal.DocIdEnableWorkitem");
				method = type.GetMethod("ScheduleWorkitem", new Type[6]
				{
					typeof(SPSite),
					typeof(string),
					typeof(bool),
					typeof(bool),
					typeof(bool),
					typeof(bool)
				});
				method.Invoke(null, new object[6] { base.Site, null, flag, true, false, false });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(34996483u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, $"FixMissingDocIds: Failed schedule Doc ID assignment for site {Settings.SiteUrl}. Exception: {ex2.Message}");
			}
		}
	}
}
