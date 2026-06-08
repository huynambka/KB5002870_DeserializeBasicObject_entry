using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Guid("543DD7B9-6E48-438d-86D8-200000000000")]
public sealed class FormTemplate : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
{
	internal sealed class TemplateInformation : SPAutoSerializingObject
	{
		internal sealed class AssemblyRecord : SPAutoSerializingObject
		{
			[Persisted]
			private string _assembyFileName;

			[Persisted]
			private string _clrIdentity;

			[Persisted]
			private string _fileHash;

			internal string AssembyFileName
			{
				get
				{
					return _assembyFileName;
				}
				set
				{
					_assembyFileName = value;
				}
			}

			internal string ClrIdentity
			{
				get
				{
					return _clrIdentity;
				}
				set
				{
					_clrIdentity = value;
				}
			}

			internal string FileHash
			{
				get
				{
					return _fileHash;
				}
				set
				{
					_fileHash = value;
				}
			}
		}

		[Persisted]
		private Guid _convertedBytesId;

		[Persisted]
		private ConversionStatus _conversionStatus;

		[Persisted]
		private string _solutionVersion;

		[Persisted]
		private bool _isStaleVersion;

		[Persisted]
		private Dictionary<string, AssemblyRecord> _assemblyRecords;

		[Persisted]
		private List<ListProps> _arrayListProps;

		[Persisted]
		private Dictionary<string, string> _manifestNamespaces;

		[Persisted]
		private bool _IsMergable;

		[Persisted]
		private List<string> _dataConnectionFileReferences;

		[Persisted]
		private bool _isMobileEnabled;

		[Persisted]
		private string _originalFilePathOffSetToVersionFolder;

		[Persisted]
		private bool _isOperational = true;

		private FormTemplate _parent;

		internal ConversionStatus ConversionStatus
		{
			get
			{
				return _conversionStatus;
			}
			set
			{
				_conversionStatus = value;
			}
		}

		internal Guid ConvertedBytesId => _convertedBytesId;

		internal FormTemplate Parent => _parent;

		internal string Version
		{
			get
			{
				return _solutionVersion;
			}
			set
			{
				if (_solutionVersion != null)
				{
					throw new InfoPathException("Modification of this property not allowed: Version");
				}
				_solutionVersion = SolutionInformation.NormalizeVersionString(value);
			}
		}

		internal bool IsOperational
		{
			get
			{
				return _isOperational;
			}
			set
			{
				_isOperational = value;
			}
		}

		internal Dictionary<string, AssemblyRecord> AssemblyIdentities
		{
			get
			{
				if (_assemblyRecords == null)
				{
					if (!_parent.CanAccessPhysicalFiles())
					{
						throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorReconvertAllRequired);
					}
					ULS.SendTraceTag(1832005988u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate.TemplateInformation computing assembly hashes on the fly for form={0}", _parent.FormId);
					EnsureAssemblyHashes(GetBaseFilePath());
				}
				return _assemblyRecords;
			}
		}

		internal string PhysicalFilePath => Path.Combine(GetBaseFilePath(), _parent.PhysicalFileName);

		internal bool IsStaleVersion
		{
			get
			{
				return _isStaleVersion;
			}
			set
			{
				_isStaleVersion = value;
			}
		}

		internal List<ListProps> ListProperties
		{
			get
			{
				return _arrayListProps;
			}
			set
			{
				_arrayListProps = value;
			}
		}

		internal Dictionary<string, string> ManifestNameSpaces
		{
			get
			{
				return _manifestNamespaces;
			}
			set
			{
				_manifestNamespaces = value;
			}
		}

		internal bool IsMergable
		{
			get
			{
				return _IsMergable;
			}
			set
			{
				_IsMergable = value;
			}
		}

		internal bool IsMobileEnabled
		{
			get
			{
				return _isMobileEnabled;
			}
			set
			{
				_isMobileEnabled = value;
			}
		}

		internal List<string> DataConnectionFileReferences
		{
			get
			{
				return _dataConnectionFileReferences;
			}
			set
			{
				_dataConnectionFileReferences = value;
			}
		}

		public TemplateInformation()
		{
		}

		internal TemplateInformation(FormTemplate parent)
		{
			_parent = parent;
		}

		internal SolutionStreams GetConvertedFile()
		{
			Stream stream = null;
			if (_convertedBytesId != Guid.Empty)
			{
				stream = PersistedFileCache.GetStream(((SPPersistedObject)_parent).Farm, this);
			}
			if (stream != null)
			{
				return new SolutionStreams.ReadableSolutionStreams(stream);
			}
			return null;
		}

		internal void SetConvertedData(byte[] uncompressedData)
		{
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Expected O, but got Unknown
			if (_convertedBytesId != Guid.Empty)
			{
				SPPersistedObject val = ((SPPersistedObject)_parent).Farm.GetObject(_convertedBytesId);
				if (val != (SPPersistedObject)null)
				{
					val.Delete();
				}
				_convertedBytesId = Guid.Empty;
			}
			string path = ((SPPersistedObject)_parent).Id.ToString("D") + "." + ((SPPersistedObject)_parent).Version.ToString(CultureInfo.InvariantCulture) + "." + Version.ToString(CultureInfo.InvariantCulture);
			using TemporaryFolder temporaryFolder = TemporaryFolder.Create();
			string text = Path.Combine(temporaryFolder.Location, path);
			using (Stream stream = new FileStream(text, FileMode.CreateNew, FileAccess.Write))
			{
				stream.Write(uncompressedData, 0, uncompressedData.Length);
			}
			SPPersistedFile val2 = new SPPersistedFile(text, (SPPersistedObject)(object)_parent);
			ULS.SendTraceTag(1832005942u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate - SetConvertedData - creating SPPersistedFile for XSN version {0}, SPersistedFile.Parent:Id={1}, Name={2}, Version={3}", Version, ((SPPersistedObject)val2).Parent.Id, ((SPPersistedObject)val2).Parent.Name, ((SPPersistedObject)val2).Parent.Version);
			((SPPersistedObject)val2).Update();
			_convertedBytesId = ((SPPersistedObject)val2).Id;
		}

		internal void ComputeOffsetToPhysicalFile(string absoluteSolutionFileName)
		{
			int num = 15;
			for (int num2 = 15; num2 >= 14; num2--)
			{
				string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(string.Empty, num2);
				if (absoluteSolutionFileName.StartsWith(versionedGenericSetupPath, StringComparison.OrdinalIgnoreCase))
				{
					num = num2;
					break;
				}
			}
			SPFeatureDefinition persistedFeatureDefinition = ((SPPersistedObject)_parent).Farm.GetPersistedFeatureDefinition(_parent.FeatureId, num);
			string text = persistedFeatureDefinition.RootDirectory + "\\";
			string text2 = Path.GetDirectoryName(absoluteSolutionFileName) + "\\";
			if (!text2.StartsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(627422u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "FormTemplate - ComputeOffsetToPhysicalFile - for FeatureID: {0}, featureDefinition.RootDirectory={1}, absoluteSolutionFileName={2}", _parent.FeatureId.ToString(), persistedFeatureDefinition.RootDirectory, absoluteSolutionFileName);
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorAbsolutePathRequired);
			}
			string offsetToPhysicalFile = text2.Substring(text.Length);
			SetOffsetToPhysicalFile(offsetToPhysicalFile);
		}

		internal void SetOffsetToPhysicalFile(string originalFilePathOffSetToVersionFolder)
		{
			_ = _parent.InternallyDeployed;
			_originalFilePathOffSetToVersionFolder = originalFilePathOffSetToVersionFolder;
			ULS.SendTraceTag(1832005944u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "ComputeOffsetToPhysicalFile: solution:{0}, offsetPath:{1}", ((SPPersistedObject)_parent).Id.ToString(), _originalFilePathOffSetToVersionFolder);
		}

		internal ConverterLog Reconvert(string xsnFilePath)
		{
			if (IsStaleVersion)
			{
				ULS.SendTraceTag(1832005985u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Reconversion skipped for stale veriosn: solution:{0}, version:{1}", ((SPPersistedObject)_parent).Id.ToString(), Version);
				return null;
			}
			ConversionStatus = ConversionStatus.InProgress;
			EnsureAssemblyHashes(GetBaseFilePath());
			ConverterLog converterLog;
			try
			{
				string fullPath = (string.IsNullOrEmpty(xsnFilePath) ? PhysicalFilePath : xsnFilePath);
				ULS.SendTraceTag(1832005987u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Reconversion: solution:{0}, version:{1}", ((SPPersistedObject)_parent).Id.ToString(), Version);
				converterLog = null;
				SolutionCabinet solutionCabinet = new SolutionCabinet(fullPath, GetBaseFilePath());
				SolutionInformation solutionInformation = AnalyzeXsnForInformation(solutionCabinet, _parent.GetProperty("OriginalFileName"));
				SolutionIdentity solutionId = SolutionIdentity.CreateAdminDeployed(_parent, solutionInformation.Version);
				ConversionContext conversionContext = ConversionContext.AdminConversionContext();
				byte[] convertedData = ConversionAppDomain.RunConversion(conversionContext, solutionCabinet, solutionId);
				SetConvertedData(convertedData);
				converterLog = conversionContext.ConverterLog;
			}
			catch (Exception)
			{
				ConversionStatus = ConversionStatus.Failed;
				throw;
			}
			ConversionStatus = (converterLog.Failed() ? ConversionStatus.Failed : ConversionStatus.Normal);
			return converterLog;
		}

		internal ConverterLog Reconvert()
		{
			return Reconvert(null);
		}

		internal void EnsureParent(FormTemplate parent)
		{
			_parent = parent;
		}

		internal string GetBaseFilePath()
		{
			SPFeatureDefinition persistedFeatureDefinition = _parent.GetPersistedFeatureDefinition(_parent.FeatureId);
			string text = persistedFeatureDefinition.RootDirectory;
			if (!string.IsNullOrEmpty(_originalFilePathOffSetToVersionFolder))
			{
				text = Path.Combine(text, _originalFilePathOffSetToVersionFolder);
			}
			string path = _parent.PhysicalFileName + _parent.FeatureVersion + "." + Version;
			string text2 = Path.Combine(text, path);
			if (Directory.Exists(text2))
			{
				return text2;
			}
			_ = _parent.SolutionVersions.Count;
			_ = 1;
			return text;
		}

		internal void EnsureAssemblyHashes(string baseFilePath)
		{
			if (_assemblyRecords != null)
			{
				return;
			}
			if (string.IsNullOrEmpty(baseFilePath))
			{
				_assemblyRecords = new Dictionary<string, AssemblyRecord>(StringComparer.OrdinalIgnoreCase);
				return;
			}
			Dictionary<string, AssemblyRecord> dictionary = new Dictionary<string, AssemblyRecord>(StringComparer.OrdinalIgnoreCase);
			FileInfo[] files = new DirectoryInfo(baseFilePath).GetFiles("*.dll");
			foreach (FileInfo fileInfo in files)
			{
				AssemblyRecord assemblyRecord = new AssemblyRecord();
				assemblyRecord.ClrIdentity = AssemblyCompatibilityVerifier.ComputeAssemblyIdentity(fileInfo.FullName);
				assemblyRecord.FileHash = AssemblyCompatibilityVerifier.ComputeAssemblyFileHash(fileInfo.FullName);
				assemblyRecord.AssembyFileName = fileInfo.Name;
				dictionary.Add(fileInfo.Name, assemblyRecord);
			}
			_assemblyRecords = dictionary;
		}

		internal bool HasConvertedData()
		{
			return _convertedBytesId != Guid.Empty;
		}

		internal void ClearConvertedData()
		{
			ULS.SendTraceTag(1832005993u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Clearing converted data for form {0}, version {1}.", ((SPPersistedObject)Parent).Name, Version);
			if (!(_convertedBytesId == Guid.Empty))
			{
				SPPersistedObject obj = ((SPPersistedObject)_parent).Farm.GetObject(_convertedBytesId);
				SPPersistedFile val = (SPPersistedFile)(object)((obj is SPPersistedFile) ? obj : null);
				if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
				{
					((SPPersistedObject)val).Delete();
				}
				_convertedBytesId = Guid.Empty;
			}
		}
	}

	public enum QuiesceMode
	{
		Normal,
		Quiescing,
		Quiesced
	}

	internal enum InternalStates
	{
		MinStates,
		Created,
		SolutionDeployment,
		Operational,
		Broken,
		Deleting,
		SolutionDeleting,
		Upgrading,
		UpgradeConfiguration,
		UpgradeSolutionUpload,
		ReconversionScheduled,
		ReconversionInProgress,
		ReconversionFailed,
		MaxStates
	}

	public enum FormTemplateState
	{
		Normal,
		Uploading,
		Quiescing,
		Quiesced,
		PendingConversion,
		Converting,
		Error,
		UploadFailed,
		Removing,
		Upgrading
	}

	internal sealed class UpgradeVersionEntry
	{
		private string _version;

		private bool _new;

		private string _localPath;

		internal string Version
		{
			get
			{
				return _version;
			}
			set
			{
				_version = value;
			}
		}

		internal string LocalPath
		{
			get
			{
				return _localPath;
			}
			set
			{
				_localPath = value;
			}
		}

		internal bool New => _new;

		internal UpgradeVersionEntry(TemplateInformation exisitngVersion)
		{
			_version = exisitngVersion.Version;
		}

		internal UpgradeVersionEntry(string newVersion, string localPath)
		{
			_version = newVersion;
			_new = true;
			_localPath = localPath;
		}
	}

	internal const string CaptionPropertyName = "Caption";

	internal const string CategoryPropertyName = "Category";

	internal const string TrustLevelPropertyName = "TrustLevel";

	internal const string TrustSettingsPropertyName = "TrustSettings";

	private const string VersionPropertyName = "SolutionVersion";

	internal const string OriginalFileNamePropertyName = "OriginalFileName";

	internal const string ClrVersionPropertyName = "ClrVersion";

	internal const string ClientVersionPropertyName = "ClientVersion";

	internal const string DescriptionPropertyName = "Description";

	internal const string LocalePropertyName = "Locale";

	internal const string IsSignedPropertyName = "IsSigned";

	internal const string IsFullTrustPropertyName = "IsFullTrust";

	private const string OriginalPersistedNamePropertyName = "OriginalPersistedName";

	internal const int MaxDuration = 1440;

	private const string VersionXPath = "/sp:Feature/sp:Properties/sp:Property[@Key='FeatureVersion']/@Value";

	[Persisted]
	private string _urn;

	[Persisted]
	private Dictionary<string, string> _properties;

	[Persisted]
	private Dictionary<string, TemplateInformation> _solutionVersions;

	[Persisted]
	private Guid _featureId;

	[Persisted]
	private Guid _solutionId;

	[Persisted]
	private bool _createFormCTT;

	[Persisted]
	private bool _quiescing;

	[Persisted]
	private bool _globallyAvailable;

	[Persisted]
	private string _formFolderPath = "FormServerTemplates";

	[Persisted]
	private bool _isO14WorkflowFormEnabled;

	[Persisted]
	private string _quiesceEndTimeUtc;

	[Persisted]
	private string _modifiedDateTimeUtc;

	[Persisted]
	private string _createdDateTimeUtc;

	[Persisted]
	private bool _internallyDeployed;

	[Persisted]
	private string _perSolutionCanarySalt;

	[Persisted]
	private string _perSolutionViewStateSalt;

	[Persisted]
	private string _physicalFileName;

	[Persisted]
	private int _state = 3;

	private string _featureVersion;

	private Lazy<Dictionary<string, string>> _details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	private bool _isUpdate = true;

	private bool _skip;

	private Dictionary<string, string> Details => _details.Value;

	internal InternalStates CurrentState
	{
		get
		{
			if (_state == 2)
			{
				SPFeatureDefinition persistedFeatureDefinition = GetPersistedFeatureDefinition(FeatureId);
				if ((SPPersistedObject)(object)persistedFeatureDefinition != (SPPersistedObject)null)
				{
					LatestVersionAvailable();
					_state = 3;
					ULS.SendTraceTag(1832005996u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormTemplate.get_CurrentState - autoadvance from deployment to operational: Id={0} (SPPersistedObjectVersion={1})", FormId, ((SPPersistedObject)this).Version);
				}
			}
			return (InternalStates)_state;
		}
		set
		{
			ULS.SendTraceTag(1832005997u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormTemplate.set_CurrentState: Id={0} (SPPersistedObjectVersion={1}) currentState={2}, newState={3} ", FormId, ((SPPersistedObject)this).Version, _state, (int)value);
			_state = (int)value;
		}
	}

	public override string DisplayName
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			string originalFileName = OriginalFileName;
			if (!string.IsNullOrEmpty(originalFileName))
			{
				return Path.GetFileNameWithoutExtension(originalFileName);
			}
			return string.Empty;
		}
	}

	internal Dictionary<string, TemplateInformation> SolutionVersions
	{
		get
		{
			EnsureParentForVersions();
			return _solutionVersions;
		}
	}

	public string FormId => _urn;

	public string Category
	{
		get
		{
			return _properties["Category"];
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && value.Length > 255)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (Category != value)
			{
				_properties["Category"] = value;
				Details["Category"] = value;
				SPAdministratorActionProvider.LogAdministratorAction("Administration.FormTemplate.Set", FormId, Details);
			}
		}
	}

	public string Description => _properties["Description"];

	public string Locale => _properties["Locale"];

	public bool Signed => _properties["IsSigned"] == "yes";

	public bool FullTrust => _properties["IsFullTrust"] == "yes";

	public Guid FeatureId => _featureId;

	public Guid SolutionId => _solutionId;

	internal string OriginalFileName => GetProperty("OriginalFileName");

	internal string PhysicalFileName
	{
		get
		{
			if (string.IsNullOrEmpty(_physicalFileName))
			{
				return OriginalFileName;
			}
			return _physicalFileName;
		}
	}

	internal string FeatureVersion
	{
		get
		{
			if (_featureVersion == null)
			{
				SPFeatureDefinition persistedFeatureDefinition = GetPersistedFeatureDefinition(FeatureId);
				_featureVersion = string.Empty;
				using XmlTextReader xmlTextReader = new XmlTextReader(Path.Combine(persistedFeatureDefinition.RootDirectory, "feature.xml"));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				XPathDocument xPathDocument = new XPathDocument(xmlTextReader);
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
				xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
				XPathNavigator xPathNavigator = xPathDocument.CreateNavigator().SelectSingleNode("/sp:Feature/sp:Properties/sp:Property[@Key='FeatureVersion']/@Value", xmlNamespaceManager);
				if (xPathNavigator != null)
				{
					_featureVersion = xPathNavigator.Value;
				}
			}
			return _featureVersion;
		}
	}

	public bool WorkflowEnabled => _globallyAvailable;

	public bool UserWorkflowEnabled => _isO14WorkflowFormEnabled;

	public string FormFolderPath => _formFolderPath;

	internal bool CreateFormCTT
	{
		get
		{
			return _createFormCTT;
		}
		set
		{
			_createFormCTT = value;
		}
	}

	internal byte[] PerSolutionCanarySalt
	{
		get
		{
			if (string.IsNullOrEmpty(_perSolutionCanarySalt))
			{
				return null;
			}
			return Convert.FromBase64String(_perSolutionCanarySalt);
		}
	}

	internal byte[] PerSolutionViewStateSalt
	{
		get
		{
			if (string.IsNullOrEmpty(_perSolutionViewStateSalt))
			{
				return null;
			}
			return Convert.FromBase64String(_perSolutionViewStateSalt);
		}
	}

	internal static string MinimalActiveXToOpen => "SharePoint.OpenXmlDocuments.2";

	internal bool InternallyDeployed => _internallyDeployed;

	public DateTime ModifiedTimeUtc => DateTimeFromString(_modifiedDateTimeUtc);

	public DateTime CreatedTimeUtc => DateTimeFromString(_createdDateTimeUtc);

	private DateTime QuiesceEndTimeUtc
	{
		get
		{
			if (!DateTime.TryParseExact(_quiesceEndTimeUtc, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
			{
				return DateTime.MinValue;
			}
			return result;
		}
		set
		{
			if (value.Kind != DateTimeKind.Utc)
			{
				value = value.ToUniversalTime();
			}
			_quiesceEndTimeUtc = value.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
		}
	}

	internal bool PhysicalFilesAvailable
	{
		get
		{
			switch (FormTemplateStatus)
			{
			case FormTemplateState.Normal:
			case FormTemplateState.Quiescing:
			case FormTemplateState.Quiesced:
			case FormTemplateState.PendingConversion:
			case FormTemplateState.Converting:
				return true;
			default:
				return false;
			}
		}
	}

	public FormTemplateState FormTemplateStatus
	{
		get
		{
			FormTemplateState result = FormTemplateState.Normal;
			DetectSolutionUploadForUpgradeDone();
			switch (CurrentState)
			{
			case InternalStates.Upgrading:
			case InternalStates.UpgradeConfiguration:
			case InternalStates.UpgradeSolutionUpload:
				result = FormTemplateState.Upgrading;
				break;
			case InternalStates.Created:
				result = FormTemplateState.Uploading;
				break;
			case InternalStates.SolutionDeployment:
				result = ((!SolutionDeploymentFailed()) ? FormTemplateState.Uploading : FormTemplateState.UploadFailed);
				break;
			case InternalStates.Deleting:
			case InternalStates.SolutionDeleting:
				result = FormTemplateState.Removing;
				break;
			case InternalStates.Broken:
				result = FormTemplateState.Error;
				break;
			case InternalStates.Operational:
				switch (QuiesceStatus)
				{
				case QuiesceMode.Normal:
					result = FormTemplateState.Normal;
					break;
				case QuiesceMode.Quiesced:
					result = FormTemplateState.Quiesced;
					break;
				case QuiesceMode.Quiescing:
					result = FormTemplateState.Quiescing;
					break;
				}
				break;
			case InternalStates.ReconversionScheduled:
			case InternalStates.ReconversionInProgress:
			case InternalStates.ReconversionFailed:
				if (SolutionVersions.Count == 0)
				{
					result = FormTemplateState.Error;
					break;
				}
				switch (GetLatestVersion().ConversionStatus)
				{
				case ConversionStatus.Normal:
					result = FormTemplateState.Normal;
					break;
				case ConversionStatus.Pending:
					result = FormTemplateState.PendingConversion;
					break;
				case ConversionStatus.InProgress:
					result = FormTemplateState.Converting;
					break;
				case ConversionStatus.Failed:
					result = FormTemplateState.Error;
					break;
				}
				break;
			}
			return result;
		}
	}

	public QuiesceMode QuiesceStatus
	{
		get
		{
			if (!_quiescing)
			{
				return QuiesceMode.Normal;
			}
			int num = QuiesceEndTimeUtc.CompareTo(DateTime.Now.ToUniversalTime());
			if (num > 0)
			{
				return QuiesceMode.Quiescing;
			}
			return QuiesceMode.Quiesced;
		}
	}

	public Collection<string> DataConnectionFileReferences
	{
		get
		{
			Collection<string> collection = new Collection<string>();
			foreach (KeyValuePair<string, TemplateInformation> solutionVersion in SolutionVersions)
			{
				TemplateInformation value = solutionVersion.Value;
				foreach (string dataConnectionFileReference in value.DataConnectionFileReferences)
				{
					if (!collection.Contains(dataConnectionFileReference))
					{
						collection.Add(dataConnectionFileReference);
					}
				}
			}
			return collection;
		}
	}

	bool IBackupRestore.CanRenameOnRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	bool IBackupRestore.CanSelectForBackup
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	bool IBackupRestore.CanSelectForRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return 0uL;
		}
	}

	Guid IBackupRestore.Id
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ((SPPersistedObject)this).Id;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			((SPPersistedObject)this).Id = value;
		}
	}

	string IBackupRestore.Name
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			if (_properties != null)
			{
				return OriginalFileName;
			}
			return ((SPPersistedObject)this).Name;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	bool IBackupRestoreConfiguration.CanBackupRestoreAsConfiguration
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public FormTemplate()
	{
	}

	internal static FormTemplate CreateRegistered(SPPersistedObject parent, string filePath, string formForlderPath, SPFeatureDefinition featureDefinition, bool createFormCTT)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		bool flag = false;
		if ((int)featureDefinition.Scope != 2)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FeatureIsNotSupported, featureDefinition.GetTitle(CultureInfo.CurrentCulture));
		}
		if (!Path.IsPathRooted(filePath))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorAbsolutePathRequired);
		}
		string originalFileName = Path.GetFileName(filePath);
		for (int i = 0; i < featureDefinition.Properties.Count; i++)
		{
			SPFeatureProperty val = (SPFeatureProperty)featureDefinition.Properties[i];
			if (val.Name == "GloballyAvailable")
			{
				flag = bool.Parse(val.Value);
			}
			else if (val.Name == "OriginalFileName")
			{
				originalFileName = val.Value;
			}
		}
		SolutionInformation solutionInformation = AnalyzeXsnForInformation(new SolutionCabinet(filePath), originalFileName);
		if (!FormServer.IsPremium && ((!solutionInformation.IsWorkflowForm && !flag) || createFormCTT))
		{
			ULS.SendTraceTag(1832005998u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Cannot register solution that was created through feature infrastructure on standard sku.");
			throw new UnsupportedFeatureException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorRequiresPremium));
		}
		FormTemplate formTemplate = CreateInternal(parent, filePath, null, createFormCTT, originalFileName, featureDefinition.Id, featureDefinition.SolutionId, internallyDeployed: false, flag);
		formTemplate._formFolderPath = formForlderPath;
		formTemplate.CurrentState = InternalStates.Operational;
		formTemplate.LatestVersionAvailable();
		((SPPersistedObject)formTemplate).Update();
		return formTemplate;
	}

	internal static FormTemplate Create(SPPersistedObject parent, string originalSolutionFilePath, bool globallyAvailable, bool createFormCTT, byte[] convertedData, Guid expectedSolutionId, Guid expectedFeatureId, string physicalSolutionName)
	{
		if (!FormServer.IsPremium)
		{
			throw new UnsupportedFeatureException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorRequiresPremium));
		}
		FormTemplate formTemplate = CreateInternal(parent, originalSolutionFilePath, convertedData, createFormCTT, null, Guid.Empty, expectedSolutionId, internallyDeployed: true, globallyAvailable);
		formTemplate._physicalFileName = physicalSolutionName;
		formTemplate._featureId = expectedFeatureId;
		formTemplate._formFolderPath = "FormServerTemplates";
		formTemplate.Details["PhysicalFileName"] = formTemplate._physicalFileName;
		formTemplate.Details["FormFolderPath"] = formTemplate._formFolderPath;
		formTemplate.CurrentState = InternalStates.SolutionDeployment;
		((SPPersistedObject)formTemplate).Update();
		return formTemplate;
	}

	internal void UpdateFeatureInformation(SPFeatureDefinition featureDefinition)
	{
		ULS.SendTraceTag(1832006001u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate.UpdateFeatureInformation name:{0} ({1}), OM deployed={2}, featureId={3} (expected={4}), properWSP={5}, versions={6}", FormId, OriginalFileName, InternallyDeployed ? "true" : "false", featureDefinition.Id.ToString(), (_featureId == featureDefinition.Id) ? "true" : "false", (_solutionId == featureDefinition.SolutionId) ? "true" : "false", SolutionVersions.Count);
		bool flag = false;
		if (InternallyDeployed && _solutionId == Guid.Empty)
		{
			ULS.SendTraceTag(1832006002u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate.UpdateFeatureInformation: Form {0} (ID {1}) had no solution ID; using {2} from the feature.", ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id, featureDefinition.SolutionId);
			flag = true;
			_solutionId = featureDefinition.SolutionId;
		}
		if (!InternallyDeployed || _solutionId != featureDefinition.SolutionId)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMUnexpectedRegistration);
		}
		foreach (TemplateInformation value in SolutionVersions.Values)
		{
			if (!value.HasConvertedData() && !value.IsStaleVersion)
			{
				flag = true;
				ULS.SendTraceTag(1832006004u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate.UpdateFeatureInformation: Reconverting version {0}", value.Version);
				ConverterLog converterLog = value.Reconvert();
				ULS.ShipAssertTag(1832006005u, ULSCat.msoulscat_formservices_deployment, !converterLog.Failed(), "Conversion of solution={0} version={1} failed.", ((SPPersistedObject)this).Name, value.Version);
			}
		}
		if (flag)
		{
			((SPPersistedObject)this).Update();
		}
	}

	private static FormTemplate CreateInternal(SPPersistedObject parent, string filePath, byte[] convertedData, bool createFormCTT, string originalFileName, Guid featureId, Guid solutionId, bool internallyDeployed, bool globallyAvailable)
	{
		SolutionInformation information = null;
		Exception nonWatsonException = null;
		string fileName = Path.GetFileName(filePath);
		if (string.IsNullOrEmpty(originalFileName))
		{
			originalFileName = fileName;
		}
		ULS.SendTraceTag(1832006006u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate.Create - creating FormTemplate for {0}. File location:{1}, featureId:{2}, solutionId:{3}, OM deployed: {4}.", originalFileName, filePath, featureId, solutionId, internallyDeployed ? "true" : "false");
		information = ValidateSolutionForFarm(filePath, originalFileName);
		FormTemplate formTemplate = new FormTemplate((SPPersistedObject)(object)parent.Farm, information.Name.ToString());
		formTemplate.Details["OriginalFileName"] = originalFileName;
		formTemplate.Details["FileLocation"] = filePath;
		formTemplate.Details["OMDeployed"] = (internallyDeployed ? "true" : "false");
		formTemplate.Details["FeatureId"] = featureId.ToString();
		formTemplate.Details["SolutionId"] = solutionId.ToString();
		formTemplate._featureId = featureId;
		formTemplate._solutionId = solutionId;
		formTemplate._internallyDeployed = internallyDeployed;
		SetPropertiesFromSolutionInformation(formTemplate, information);
		SetPropertiesFromFilePath(formTemplate, filePath);
		formTemplate._properties["OriginalFileName"] = originalFileName;
		formTemplate._physicalFileName = fileName;
		formTemplate._createdDateTimeUtc = formTemplate._modifiedDateTimeUtc;
		formTemplate.CreateFormCTT = createFormCTT;
		byte[] array = new byte[64];
		RandomNumberGenerator randomNumberGenerator = new RNGCryptoServiceProvider();
		randomNumberGenerator.GetBytes(array);
		formTemplate._perSolutionCanarySalt = Convert.ToBase64String(array);
		byte[] array2 = new byte[64];
		randomNumberGenerator.GetBytes(array2);
		formTemplate._perSolutionViewStateSalt = Convert.ToBase64String(array2);
		formTemplate._solutionVersions = new Dictionary<string, TemplateInformation>(StringComparer.Ordinal);
		formTemplate._globallyAvailable = globallyAvailable;
		formTemplate._skip = true;
		formTemplate._isUpdate = false;
		((SPPersistedObject)formTemplate).Update();
		ULS.SendWatsonOnExceptionTag(1832006007u, ULSCat.msoulscat_formservices_runtime, "Creation of form template failed", fRethrowException: true, delegate
		{
			try
			{
				formTemplate.AddSolutionTemplateInformation(information, convertedData, filePath, null);
			}
			catch (ConverterException ex)
			{
				nonWatsonException = ex;
			}
		}, delegate(Exception exception)
		{
			if (exception is SecurityException ex && ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High))
			{
				ULS.SendTraceTag(1832006008u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "SecurityException: Action:{0} *AssemblyName:{1} *PermissionFailed:{2} *Granted:{3} *Method:{4} *Refused:{5} *Url:{6}.", ex.Action.ToString(), (ex.FailedAssemblyInfo == null) ? "null" : ((ex.FailedAssemblyInfo.FullName == null) ? "null" : ex.FailedAssemblyInfo.FullName), (ex.FirstPermissionThatFailed == null) ? "null" : ex.FirstPermissionThatFailed.ToString(), (ex.GrantedSet == null) ? "null" : ex.GrantedSet, (ex.Method == null) ? "null" : ((ex.Method.Name == null) ? "null" : ex.Method.Name), (ex.RefusedSet == null) ? "null" : ex.RefusedSet, (ex.Url == null) ? "null" : ex.Url);
			}
			DeleteFormTemplateAfterException(formTemplate, exception);
			formTemplate = null;
		}, null);
		if (nonWatsonException != null)
		{
			DeleteFormTemplateAfterException(formTemplate, nonWatsonException);
			formTemplate = null;
			throw nonWatsonException;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(1832006009u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate.Create - New FormTemplate created: {0} ({1}), id: {2}.", formTemplate.FormId, formTemplate.OriginalFileName, ((SPPersistedObject)formTemplate).Id);
		}
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSNUMFORMTEMPLATESUPLOADED);
		if (formTemplate.FullTrust)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSTRUSTLEVEL);
		}
		FormsMaintenanceJobDefinition.EnsureOneTimeJob(parent.Farm);
		return formTemplate;
	}

	private static void DeleteFormTemplateAfterException(FormTemplate formTemplate, Exception e)
	{
		if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1832006010u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "New solution failed conversion with exception {2}. Removing formTemplate: FormId = {0}, FormTemplate.Id= {1}.", formTemplate.FormId, ((SPPersistedObject)formTemplate).Id, e.ToString());
			((SPPersistedObject)formTemplate).Delete();
			formTemplate = null;
		}
	}

	internal void InPlaceUpgrade()
	{
		ULS.SendTraceTag(1832006192u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "InPlaceUpgrade() called on Form Template: {0} (ID {1})", ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id.ToString());
		SPFeatureDefinition persistedFeatureDefinition = GetPersistedFeatureDefinition(FeatureId);
		if ((SPPersistedObject)(object)persistedFeatureDefinition == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1832006194u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Feature id {0} referenced by form template {1} ({2}) was not found.", FeatureId.ToString(), ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id.ToString());
			return;
		}
		if (FormTemplateStatus == FormTemplateState.Upgrading)
		{
			ULS.SendTraceTag(1832006195u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Template is already in the process of upgrade; not upgrading again.");
			return;
		}
		if (!PhysicalFilesAvailable)
		{
			ULS.SendTraceTag(1832006196u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Template is not in a state suitable for upgrading. State is: {0}", Enum.GetName(typeof(FormTemplateState), FormTemplateStatus));
			return;
		}
		string text = Path.Combine(persistedFeatureDefinition.RootDirectory, "solution.xsn");
		if (!File.Exists(text))
		{
			ULS.SendTraceTag(1832006198u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Solution file {0} referenced by form template {1} ({2}) was not found.", FeatureId.ToString(), ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id.ToString());
			return;
		}
		using TemporaryFolder temporaryFolder = TemporaryFolder.Create();
		string text2 = Path.Combine(temporaryFolder.Location, OriginalFileName);
		File.Copy(text, text2);
		FormsService.GetService(((SPPersistedObject)this).Farm).FormTemplates.UpgradeFormTemplate(text2, FormTemplateCollection.UpgradeType.OverwriteNoVersionCheck);
	}

	internal static SolutionInformation ValidateSolutionForFarm(string absoluteLocalFilePath, string originalFileName)
	{
		if (!Path.IsPathRooted(absoluteLocalFilePath))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorAbsolutePathRequired);
		}
		SolutionCabinet solutionCabinet = new SolutionCabinet(absoluteLocalFilePath);
		SolutionInformation solutionInformation = AnalyzeXsnForInformation(solutionCabinet, originalFileName);
		if (solutionInformation.ClrVersion != ClrVersion.None)
		{
			using TemporaryFolder temporaryFolder = TemporaryFolder.Create();
			solutionCabinet.ExtractAssembliesTo(temporaryFolder);
			AssemblyCompatibilityVerifier.CheckForConflicts(temporaryFolder.Location, solutionInformation.Name.ToString(), originalFileName);
			solutionCabinet = null;
		}
		return solutionInformation;
	}

	private void AddSolutionTemplateInformation(SolutionInformation solutionInformation, byte[] convertedData, string solutionPath, string originalFilePathOffSetToVersionFolder)
	{
		TemporaryFolder temporaryFolder = null;
		SolutionCabinet solutionCabinet = new SolutionCabinet(solutionPath);
		try
		{
			TemplateInformation templateInformation = new TemplateInformation(this);
			templateInformation.Version = solutionInformation.Version;
			templateInformation.ListProperties = ListProps.Create(solutionInformation.ListProperties);
			templateInformation.ManifestNameSpaces = solutionInformation.ManifestNameSpaces;
			templateInformation.IsMergable = solutionInformation.IsMergable;
			templateInformation.IsMobileEnabled = solutionInformation.IsMobileEnabled;
			if (templateInformation.IsMobileEnabled)
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSMOBILECOUNTFORMENABLED);
			}
			if (solutionInformation.ClrVersion != ClrVersion.None)
			{
				temporaryFolder = TemporaryFolder.Create();
				solutionCabinet.ExtractAssembliesTo(temporaryFolder);
				templateInformation.EnsureAssemblyHashes(solutionCabinet.GetAssemblyRoot());
				if (_solutionVersions.Count != 0)
				{
					AssemblyCompatibilityVerifier.CheckForConflicts(solutionCabinet.GetAssemblyRoot(), FormId, OriginalFileName);
				}
			}
			else
			{
				templateInformation.EnsureAssemblyHashes(null);
			}
			if (!string.IsNullOrEmpty(originalFilePathOffSetToVersionFolder))
			{
				templateInformation.SetOffsetToPhysicalFile(originalFilePathOffSetToVersionFolder);
			}
			else if (!InternallyDeployed)
			{
				templateInformation.ComputeOffsetToPhysicalFile(solutionPath);
			}
			if (convertedData == null)
			{
				SolutionIdentity solutionId = SolutionIdentity.CreateAdminDeployed(this, templateInformation.Version);
				convertedData = ConversionAppDomain.RunConversion(ConversionContext.AdminConversionContext(), solutionCabinet, solutionId);
			}
			templateInformation.SetConvertedData(convertedData);
			templateInformation.DataConnectionFileReferences = solutionInformation.DataConnectionFileFileReferences;
			_solutionVersions.Add(solutionInformation.Version, templateInformation);
		}
		finally
		{
			((IDisposable)temporaryFolder)?.Dispose();
		}
	}

	internal static void SetPropertiesFromSolutionInformation(FormTemplate formTemplate, SolutionInformation information)
	{
		formTemplate._urn = information.Name.ToString();
		formTemplate._properties["Caption"] = information.Caption;
		formTemplate._properties["Category"] = information.Category;
		formTemplate._properties["TrustLevel"] = information.TrustLevel;
		formTemplate._properties["TrustSettings"] = information.TrustSettings;
		formTemplate._properties["ClrVersion"] = ((int)information.ClrVersion).ToString(CultureInfo.InvariantCulture);
		formTemplate._properties["ClientVersion"] = ((int)information.MinimalClientToOpen).ToString(CultureInfo.InvariantCulture);
		formTemplate._properties["Description"] = information.Description;
		formTemplate._isO14WorkflowFormEnabled = information.IsWorkflowForm;
		formTemplate._properties["Locale"] = CultureInfo.CurrentCulture.Name;
		formTemplate._properties["IsFullTrust"] = ((information.RequestedSecurityLevel == SecurityLevel.FullTrust) ? "yes" : "no");
		formTemplate._modifiedDateTimeUtc = DateTime.Now.ToUniversalTime().ToString(DateTimeFormatInfo.InvariantInfo);
	}

	internal void LatestVersionAvailable()
	{
		string text = string.Empty;
		foreach (TemplateInformation value in _solutionVersions.Values)
		{
			if (!value.IsStaleVersion && SolutionInformation.VersionStringComparer.Compare(value.Version, text) > 0)
			{
				text = value.Version;
			}
		}
		_properties["SolutionVersion"] = text;
	}

	internal static void SetPropertiesFromFilePath(FormTemplate formTemplate, string filePath)
	{
		X509Certificate x509Certificate = null;
		try
		{
			x509Certificate = X509Certificate.CreateFromSignedFile(filePath);
		}
		catch (CryptographicException)
		{
		}
		formTemplate._properties["IsSigned"] = ((x509Certificate != null) ? "yes" : "no");
	}

	internal static SolutionInformation GetSolutionInformation(string filePath)
	{
		SolutionCabinet solutionCabinet;
		try
		{
			solutionCabinet = new SolutionCabinet(filePath);
		}
		catch (InfoPathException ex)
		{
			ULS.SendTraceTag(1832006200u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "GetSolutionInformation failure: {0}", ex.Message);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.GenericCorruptXsn, ex);
		}
		return AnalyzeXsnForInformation(solutionCabinet, Path.GetFileName(filePath));
	}

	private FormTemplate(SPPersistedObject parent, string templateName)
		: base(NormalizeTemplateName(templateName), parent)
	{
		CurrentState = InternalStates.Created;
		_properties = new Dictionary<string, string>(StringComparer.Ordinal);
		_urn = templateName;
		Details["Templatename"] = templateName;
	}

	internal TemplateInformation GetLatestVersion()
	{
		DetectSolutionUploadForUpgradeDone();
		InternalStates currentState = CurrentState;
		string property = GetProperty("SolutionVersion");
		if (!string.IsNullOrEmpty(property) && SolutionVersions.TryGetValue(property, out var value))
		{
			ULS.SendTraceTag(1832006201u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "FormTemplate.GetLatestVersion for: {0}, latestVersion={1}, versionCount={2}, state={3}", FormId, property, SolutionVersions.Count, (int)currentState);
			return value;
		}
		ULS.SendTraceTag(1832006241u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Failig FormTemplate.GetLatestVersion for: {0}, latestVersion={1}, versionCount={2}", FormId, string.IsNullOrEmpty(property) ? string.Empty : property, SolutionVersions.Count);
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
	}

	private void DetectSolutionUploadForUpgradeDone()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		if (CurrentState == InternalStates.UpgradeSolutionUpload)
		{
			SPSolution sPSolution = FormTemplateCollection.GetSPSolution(this);
			if ((SPPersistedObject)(object)sPSolution == (SPPersistedObject)null)
			{
				CurrentState = InternalStates.Broken;
			}
			else if (!FormTemplateCollection.IsDeploymentDefinitionPresentForSolution(sPSolution) && !sPSolution.JobExists && (int)sPSolution.DeploymentState != 0)
			{
				UpgradeUploadFinishedNoUpdate();
			}
		}
	}

	private void EnsureParentForVersions()
	{
		foreach (string key in _solutionVersions.Keys)
		{
			_solutionVersions[key].EnsureParent(this);
		}
	}

	internal SPFeatureDefinition GetPersistedFeatureDefinition(Guid id)
	{
		int num = 15;
		SPSite val = null;
		try
		{
			if (HttpContext.Current != null)
			{
				val = SiteAndWebCache.Fetch().EnsureRequestSite();
			}
			if (val == null && SPContext.Current != null)
			{
				val = SPContext.Current.Site;
			}
			if (val != null)
			{
				num = val.CompatibilityLevel;
			}
		}
		catch (SPException)
		{
		}
		catch (InfoPathException)
		{
		}
		return ((SPPersistedObject)this).Farm.GetPersistedFeatureDefinition(id, num, true);
	}

	internal static Guid FormIdToGuid(string formId, string fileName)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(formId + fileName);
		byte[] array;
		using (SHA256 sHA = new SHA256Managed())
		{
			array = sHA.ComputeHash(bytes);
		}
		byte[] array2 = new byte[16];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = array[i % array.Length];
		}
		return new Guid(array2);
	}

	internal static string NormalizeTemplateName(string templateName)
	{
		if (templateName.Length < 128)
		{
			return templateName;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(templateName);
		byte[] inArray;
		using (SHA256 sHA = new SHA256Managed())
		{
			inArray = sHA.ComputeHash(bytes);
		}
		string text = Convert.ToBase64String(inArray, 0, (bytes.Length < 32) ? bytes.Length : 32);
		return templateName.Substring(0, 83) + text;
	}

	internal static SolutionInformation AnalyzeXsnForInformation(SolutionCabinet solutionCabinet, string originalFileName)
	{
		XmlDocument xmlDocument = new InfoPathXmlDocument();
		XmlNamespaceManager builtInManifestNamespaceManager = XPathNamespaceManager.GetBuiltInManifestNamespaceManager();
		try
		{
			using XmlReader reader = XmlReader.Create(solutionCabinet.GetManifestStream(), SafeXmlDocument.CreateSafeReaderSettings(SafeXmlSetting.BlockExternalInput));
			xmlDocument.Load(reader);
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(1832006243u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "AnalyzeXsnForInformation failed due to invalid XML: {0}", ex.Message);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.GenericCorruptXsn, ex);
		}
		using (new InfoPathXmlDocument.InternalBehaviorPermitted(xmlDocument, permitInternalBehavior: true))
		{
			if (!SolutionXsfValidator.IsXsfDocument(xmlDocument))
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.GenericCorruptXsn);
			}
		}
		SolutionInformation solutionInformation = new SolutionInformation();
		XPathNavigator xPathNavigator = xmlDocument.CreateNavigator();
		xPathNavigator = xPathNavigator.SelectSingleNode("/xsf:xDocumentClass", builtInManifestNamespaceManager);
		((ISolutionComponent)solutionInformation).Parse(xPathNavigator, builtInManifestNamespaceManager, ConversionContext.AdminConversionContext());
		if (solutionInformation.Name == null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorNoUrn, originalFileName);
		}
		return solutionInformation;
	}

	private static DateTime DateTimeFromString(string dateString)
	{
		try
		{
			return DateTime.Parse(dateString, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			ULS.ShipAssertTag(1832006244u, ULSCat.msoulscat_formservices_deployment, false, "Invalid date format '{0}' read from template properties", dateString);
			return DateTime.MinValue;
		}
		catch (ArgumentNullException)
		{
			ULS.ShipAssertTag(1832006245u, ULSCat.msoulscat_formservices_deployment, false, "date not found in persisted FormTemplate object");
			return DateTime.MinValue;
		}
	}

	public Uri GetAbsoluteUrl(SPSite site)
	{
		if (site == null)
		{
			throw OMExceptionManager.CreateOMArgumentException("site");
		}
		try
		{
			Uri baseUri = new Uri(site.Url + "/", UriKind.Absolute);
			Uri relativeUri = new Uri(FormFolderPath + "/", UriKind.Relative);
			Uri baseUri2 = new Uri(baseUri, relativeUri);
			Uri relativeUri2 = new Uri(OriginalFileName, UriKind.Relative);
			return new Uri(baseUri2, relativeUri2);
		}
		catch (UriFormatException)
		{
			ULS.SendTraceTag(1832006246u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Unable to build a url: {0}", site.Url + "/" + FormFolderPath + "/" + OriginalFileName);
			throw;
		}
	}

	public void Activate(SPSite site)
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormTemplateActivate);
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSMANAGEFORMTEMPLATESACTIVATIONS);
		if (!FormServer.IsPremium)
		{
			throw new UnsupportedFeatureException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorRequiresPremium));
		}
		if (site == null || site.Features == null)
		{
			throw OMExceptionManager.CreateOMArgumentException("site");
		}
		((SPPersistedObject)this).Validate();
		ValidateStateForActivation();
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			try
			{
				InstalledSolutions.EnsureSolutionsLibrary(site);
				ULS.SendTraceTag(1832006247u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate.Activate - starting for FormTemplate {0} ({1}) on site: {2}", FormId, OriginalFileName, site.Url);
				if (IsActivatedOnSite(site))
				{
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorActivateAlreadyActivated, OriginalFileName, site.Url);
				}
				site.Features.Add(FeatureId);
				ULS.SendTraceTag(1832006248u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate.Activate - finished for FormTemplate {0} ({1}) on site: {2}", FormId, OriginalFileName, site.Url);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("OriginalFileName", OriginalFileName);
				dictionary.Add("Site", site.Url);
				Dictionary<string, string> dictionary2 = dictionary;
				SPAdministratorActionProvider.LogAdministratorAction("Administration.FormTemplate.Enable", FormId, dictionary2);
			}
			catch (UnauthorizedAccessException)
			{
				ReportActivationAccessDenied(site);
			}
		}
	}

	internal void ValidateStateForActivation()
	{
		if (_globallyAvailable)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ActivationErrorWorkflowEnabled);
		}
		switch (CurrentState)
		{
		case InternalStates.Operational:
		case InternalStates.Upgrading:
		case InternalStates.UpgradeConfiguration:
		case InternalStates.UpgradeSolutionUpload:
		case InternalStates.ReconversionScheduled:
		case InternalStates.ReconversionInProgress:
			return;
		}
		ULS.SendTraceTag(1832006249u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate.ValidateStateForActivation {0} (Id={1}, SPPersistedObjectVersion={2}) could not be activated because its status is not ready ({3}).", OriginalFileName, FormId, ((SPPersistedObject)this).Version, (int)CurrentState);
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorActivateNotReady);
	}

	private void ReportActivationAccessDenied(SPSite site)
	{
		string userName = Environment.UserName;
		string siteUrl = string.Empty;
		try
		{
			if (HttpContext.Current != null)
			{
				SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
				SPWeb val2 = ((val != null) ? val.OpenWeb() : null);
				try
				{
					if (val2 != null)
					{
						userName = ((SPPrincipal)val2.CurrentUser).Name;
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		catch (SPException)
		{
		}
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
		{
			siteUrl = site.Url;
			ULS.SendTraceTag(1832006250u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Form template {0} ({1}) could not be activated to site collection {2} because the user {3} does not have the correct permissions.", OriginalFileName, FormId, siteUrl, userName);
		});
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorActivateAccessDeniedToSite);
	}

	public void Deactivate(SPSite site)
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormTemplateDeactivate);
		if (!FormServer.IsPremium)
		{
			throw new UnsupportedFeatureException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorRequiresPremium));
		}
		if (site == null || site.Features == null)
		{
			throw OMExceptionManager.CreateOMArgumentException("site");
		}
		if (_globallyAvailable)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.DeactivationErrorWorkflowEnabled);
		}
		if (!IsActivatedOnSite(site))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorNotActivatedWhenDeactivating, GetProperty("Caption"));
		}
		site.Features.Remove(FeatureId);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("OriginalFileName", OriginalFileName);
		dictionary.Add("Site", site.Url);
		Dictionary<string, string> dictionary2 = dictionary;
		SPAdministratorActionProvider.LogAdministratorAction("Administration.FormTemplate.Disable", FormId, dictionary2);
	}

	internal bool IsActivatedOnSite(SPSite site)
	{
		foreach (SPFeature item in (IEnumerable<SPFeature>)site.Features)
		{
			if (item.DefinitionId == FeatureId)
			{
				return true;
			}
		}
		return false;
	}

	internal bool IsActivatedOnSiteCached(SPSite site)
	{
		SortedList<Guid, object> featureIds = SiteObjectsCache.EnsureFeaturesPerSite(site).FeatureIds;
		if (featureIds.ContainsKey(FeatureId))
		{
			return true;
		}
		SiteObjectsCache.ClearCache(site);
		featureIds = SiteObjectsCache.EnsureFeaturesPerSite(site).FeatureIds;
		return featureIds.ContainsKey(FeatureId);
	}

	internal string GetProperty(string propertyName)
	{
		if (_properties.TryGetValue(propertyName, out var value))
		{
			return value;
		}
		return null;
	}

	private bool SolutionDeploymentFailed()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected I4, but got Unknown
		SPSolution sPSolution = FormTemplateCollection.GetSPSolution(this);
		bool result = false;
		if ((SPPersistedObject)(object)sPSolution == (SPPersistedObject)null)
		{
			result = false;
		}
		else
		{
			SPSolutionOperationResult lastOperationResult = sPSolution.LastOperationResult;
			SPSolutionOperationResult val = lastOperationResult;
			switch (val - 5)
			{
			case 0:
			case 1:
			case 2:
			case 3:
				result = true;
				break;
			}
		}
		return result;
	}

	public void Quiesce(TimeSpan maxDuration)
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormTemplateQuiesce);
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		if (QuiesceStatus != QuiesceMode.Normal)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ErrorFormIsAlreadyQuiescing);
		}
		double totalMinutes = maxDuration.TotalMinutes;
		if (totalMinutes < 0.0 || totalMinutes > 1440.0)
		{
			string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ErrorQuiesceInvalidMaxDuration);
			throw new ArgumentException(message);
		}
		QuiesceEndTimeUtc = DateTime.Now.ToUniversalTime().AddMinutes(totalMinutes);
		_quiescing = true;
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPERFORMQUIESCINGCOUNTER);
		if (maxDuration.Minutes == 0)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPERFORMQUIESCINGDURATION0);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("OriginalFileName", OriginalFileName);
		Dictionary<string, string> dictionary2 = dictionary;
		SPAdministratorActionProvider.LogAdministratorAction("Administration.FormTemplate.Stop", FormId, dictionary2);
	}

	public void Unquiesce()
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormTemplateUnquiesce);
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		if (QuiesceStatus == QuiesceMode.Normal)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ErrorFormIsNotQuiescing);
		}
		QuiesceEndTimeUtc = DateTime.MaxValue;
		_quiescing = false;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("OriginalFileName", OriginalFileName);
		Dictionary<string, string> dictionary2 = dictionary;
		SPAdministratorActionProvider.LogAdministratorAction("Administration.FormTemplate.Start", FormId, dictionary2);
	}

	public DateTime QuiesceEndTime()
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormTemplateQuiesceEndTime);
		if (QuiesceStatus == QuiesceMode.Normal)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ErrorFormIsNotQuiescing);
		}
		return QuiesceEndTimeUtc;
	}

	internal void UpgradeConfigure(List<UpgradeVersionEntry> newSupportedVersions)
	{
		ULS.SendTraceTag(1832006255u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate.UpgradeConfigure called for: URN: {0} with {1} new versions, latest:{2}", FormId, newSupportedVersions.Count, (newSupportedVersions.Count > 0) ? newSupportedVersions[newSupportedVersions.Count - 1].Version : "NONE");
		newSupportedVersions.Sort((UpgradeVersionEntry left, UpgradeVersionEntry right) => SolutionInformation.VersionStringComparer.Compare(left.Version, right.Version));
		UpgradeVersionEntry upgradeVersionEntry = newSupportedVersions[newSupportedVersions.Count - 1];
		SolutionInformation solutionInformation = GetSolutionInformation(upgradeVersionEntry.LocalPath);
		SetPropertiesFromSolutionInformation(this, solutionInformation);
		SetPropertiesFromFilePath(this, upgradeVersionEntry.LocalPath);
		AddSolutionTemplateInformation(solutionInformation, null, upgradeVersionEntry.LocalPath, null);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832006259u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormTemplate:UpgradeConfigure: Added TemplateInformation for version: {0}, URN: {1}", solutionInformation.Version, FormId);
		}
		Dictionary<string, TemplateInformation> dictionary = new Dictionary<string, TemplateInformation>(StringComparer.Ordinal);
		List<string> list = new List<string>();
		foreach (TemplateInformation verTemplate in _solutionVersions.Values)
		{
			dictionary[verTemplate.Version] = verTemplate;
			Predicate<UpgradeVersionEntry> match = (UpgradeVersionEntry entry) => SolutionInformation.VersionStringComparer.Compare(entry.Version, verTemplate.Version) == 0;
			if (newSupportedVersions.Find(match) != null)
			{
				if (!verTemplate.IsStaleVersion)
				{
					list.Add(verTemplate.Version);
				}
			}
			else
			{
				verTemplate.IsStaleVersion = true;
			}
		}
		list.Sort(SolutionInformation.VersionStringComparer.Comparer);
		if (list.Count > 3)
		{
			for (int num = 0; num < list.Count - 3; num++)
			{
				dictionary[list[num]].IsStaleVersion = true;
				ULS.SendTraceTag(1832006260u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormTemplate:UpgradeConfigure: This version:{0} is older than {1} versions deployed, so marking it as version stale, URN: {2}", list[num], 3, FormId);
			}
		}
		_solutionVersions = dictionary;
		if (list.Count == 1)
		{
			string text = list[0];
			_properties["SolutionVersion"] = text;
			_solutionVersions[text].IsOperational = false;
		}
		else
		{
			_properties["SolutionVersion"] = list[list.Count - 2];
		}
		CurrentState = InternalStates.UpgradeConfiguration;
		((SPPersistedObject)this).Update();
		FormsMaintenanceJobDefinition.EnsureOneTimeJob(((SPPersistedObject)this).Farm);
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSNUMFORMTEMPLATESUPLOADED);
	}

	internal void UpgradeUploadFinished()
	{
		ULS.SendTraceTag(1832006261u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate.UpgradeUploadFinished called for: URN: {0}", FormId);
		UpgradeUploadFinishedNoUpdate();
		CurrentState = InternalStates.Operational;
		((SPPersistedObject)this).Update();
	}

	private void UpgradeUploadFinishedNoUpdate()
	{
		string latestInstalledVersionName = GetLatestInstalledVersionName();
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(1832006263u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate.UpgradeFinishedNoUpdate called for: URN: {0}, version:{1}", FormId, latestInstalledVersionName);
		}
		_properties["SolutionVersion"] = latestInstalledVersionName;
		_solutionVersions[latestInstalledVersionName].IsOperational = true;
		CurrentState = InternalStates.Operational;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void Update()
	{
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		ULS.SendTraceTag(1832006264u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormTemplate.Update: {0} (SPPersistedObjectVersion={1})", ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Version);
		((SPPersistedObject)this).Update();
		if (_skip)
		{
			_skip = false;
		}
		else if (!_isUpdate)
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.FormTemplate.New", ((SPPersistedObject)this).DisplayName, Details);
			_isUpdate = true;
		}
		else if (Details.Count != 0)
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.FormTemplate.Update", ((SPPersistedObject)this).DisplayName, Details);
		}
		ULS.SendTraceTag(1832006265u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplate.Update: finished Name={0}, FormId={1} ({2})(SPPersistedObjectVersion={3})", ((SPPersistedObject)this).Name, FormId, OriginalFileName, ((SPPersistedObject)this).Version);
	}

	internal string GetLatestInstalledVersionName()
	{
		string text = string.Empty;
		foreach (string key in _solutionVersions.Keys)
		{
			if (SolutionInformation.VersionStringComparer.Compare(key, text) > 0)
			{
				text = key;
			}
		}
		return text;
	}

	internal bool CanAccessPhysicalFiles()
	{
		switch (CurrentState)
		{
		case InternalStates.Operational:
		case InternalStates.Upgrading:
		case InternalStates.UpgradeConfiguration:
		case InternalStates.UpgradeSolutionUpload:
		case InternalStates.ReconversionScheduled:
		case InternalStates.ReconversionInProgress:
		case InternalStates.ReconversionFailed:
			return true;
		default:
			return false;
		}
	}

	internal bool IsOperational()
	{
		switch (CurrentState)
		{
		case InternalStates.Operational:
		case InternalStates.Upgrading:
		case InternalStates.UpgradeConfiguration:
		case InternalStates.UpgradeSolutionUpload:
		case InternalStates.ReconversionScheduled:
		case InternalStates.ReconversionInProgress:
		case InternalStates.ReconversionFailed:
			return true;
		default:
			return false;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		if (!InternallyDeployed)
		{
			ULS.SendTraceTag(1832006448u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Medium, "Form Template {0} ({1}) is not interntally deployed and therefore not participating in backup/restore.", ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id.ToString());
		}
		else
		{
			if (!(((object)parent.IBackupRestore).GetType() == typeof(FormTemplateCollection)))
			{
				return;
			}
			SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
			val.Information.SetParameter("SPTypeName", (object)InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIFormTemplateType));
			val.Information.SetParameter("SPDescription", (object)InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIFormTemplateDescription));
			SPBackupRestoreObject val2 = parent.Parent.Parent.FindObject(SolutionId);
			if (val2 != null)
			{
				val2.IBackupRestore.CanSelectForBackup = false;
				val2.IBackupRestore.CanSelectForRestore = false;
				val2.Reparent(val);
				val.Information.ObjectGroup = ((IBackupRestore)this).Name;
				val2.Information.ObjectGroup = ((IBackupRestore)this).Name;
				{
					foreach (SPBackupRestoreObject child in val2.Children)
					{
						SPBackupRestoreObject val3 = child;
						val3.Information.ObjectGroup = ((IBackupRestore)this).Name;
					}
					return;
				}
			}
			ULS.SendTraceTag(1832006449u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Unexpected, "Solution object for form template {0} was not found in the backup/restore tree.", ((SPPersistedObject)this).Name);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackup(object sender, SPBackupInformation args)
	{
		((SPBackupRestoreInformation)args).SetParameter("OriginalPersistedName", (object)((SPPersistedObject)this).Name);
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation args)
	{
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Invalid comparison between Unknown and I4
		((SPBackupRestoreInformation)args).CurrentProgress = 50;
		FormTemplateCollection formTemplates = FormsService.GetLocal().FormTemplates;
		FormTemplate formTemplate = ((SPBackupRestoreInformation)args).Self.IBackupRestore as FormTemplate;
		FormTemplate formTemplate2 = SPFarm.Local.GetObject(((SPPersistedObject)formTemplate).Id) as FormTemplate;
		if ((SPPersistedObject)(object)formTemplate2 == (SPPersistedObject)null)
		{
			formTemplate2 = SPFarm.Local.GetObject(((SPPersistedObject)formTemplate).Name, ((SPPersistedObject)formTemplates.Farm).Id, typeof(FormTemplate)) as FormTemplate;
		}
		if ((SPPersistedObject)(object)formTemplate2 == (SPPersistedObject)null)
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreLogItemRestoredNoLive));
			ULS.SendTraceTag(1832006450u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Medium, "Removing solution ID from form {0}, ID={1}", ((SPPersistedObject)formTemplate).Name, ((SPPersistedObject)formTemplate).Id);
			formTemplate._solutionId = Guid.Empty;
			ULS.SendTraceTag(1832006451u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Medium, "Removing converted data from form {0}, ID={1} ({2} Versions)", ((SPPersistedObject)formTemplate).Name, ((SPPersistedObject)formTemplate).Id, formTemplate.SolutionVersions.Values.Count);
			foreach (TemplateInformation value in formTemplate.SolutionVersions.Values)
			{
				value.ClearConvertedData();
			}
			ULS.SendTraceTag(1832006452u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Medium, "Changing state to SolutionDeployment for form {0}, ID={1}", ((SPPersistedObject)formTemplate).Name, ((SPPersistedObject)formTemplate).Id);
			formTemplate.CurrentState = InternalStates.SolutionDeployment;
			((SPPersistedObject)formTemplate).Name = ((SPBackupRestoreInformation)args).GetParameter("OriginalPersistedName");
			((SPPersistedChildCollection<FormTemplate>)formTemplates).Add(formTemplate);
			((SPPersistedObject)formTemplate).Update();
		}
		else if ((int)args.RestoreMethod == 1)
		{
			ULS.SendTraceTag(1832006453u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Medium, "Restoring form {0}, ID={1}", ((SPPersistedObject)formTemplate).Name, ((SPPersistedObject)formTemplate).Id);
			formTemplate2._solutionVersions = null;
			args.MergeSPPersistedObjectState((SPPersistedObject)(object)formTemplate2);
			formTemplate2.CurrentState = InternalStates.SolutionDeployment;
			((SPPersistedObject)formTemplate2).Update();
		}
		else
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreLogItemRestoredLive));
		}
		((SPBackupRestoreInformation)args).CurrentProgress = 100;
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}
