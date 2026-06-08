using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPSolutionPackage
{
	internal struct SafeControlEntry
	{
		public string AssemblyFullName;

		public string ControlNamespace;

		public string TypeName;

		public bool Safe;

		public bool? SafeForAppWeb;

		public bool? SafeAgainstScript;
	}

	internal enum SolutionFileType
	{
		GlobalAssembly,
		ApplicationAssembly,
		ApplicationResource,
		ClassResource,
		DwpFile,
		FeatureElement,
		FeatureFile,
		SiteDefinitionTemplate,
		TemplateFile,
		RootFile,
		ApplicationGlobalResource
	}

	internal enum SPResetOnUpgrade
	{
		Recycle,
		StartStop
	}

	protected enum SolutionType
	{
		WebPartPackage,
		WspSolution
	}

	protected class CasPolicy
	{
		private XmlElement m_xePermSet;

		private List<XmlElement> m_lstXeCodeGroups;

		public List<XmlElement> CodeGroups => m_lstXeCodeGroups;

		public XmlElement PermissionSet => m_xePermSet;

		public CasPolicy(XmlElement permSet)
		{
			m_xePermSet = permSet;
			m_lstXeCodeGroups = new List<XmlElement>();
		}
	}

	protected class WspSolutionFeature
	{
		private SPSolutionPackage _parentPackage;

		public string FeatureXmlPath;

		public string FeatureXmlFilename;

		public string FeatureDir;

		public Guid FeatureId;

		public SPFeatureScope Scope;

		private XmlDocument _xdFeature;

		public WspSolutionFeature(SPSolutionPackage package, string location)
		{
			_parentPackage = package;
			FeatureXmlPath = location;
			SPFeatureDefinition.ValidatePath(FeatureXmlPath);
			int num = FeatureXmlPath.IndexOf("\\");
			if (num < 0 || num == 0)
			{
				throw new SPException(SPResource.GetString("SolutionFeatureManifestNeedsFeatureDir", FeatureXmlPath));
			}
			FeatureDir = FeatureXmlPath.Substring(0, num);
			FeatureXmlFilename = FeatureXmlPath.Substring(num + 1);
			Scope = SPFeatureScope.WebApplication;
			FeatureId = Guid.Empty;
		}

		public void ProcessFeatureXml()
		{
			if (!_parentPackage.FileExists(FeatureXmlPath))
			{
				throw new SPException(SPResource.GetString("FileNotFoundInPackage", FeatureXmlPath));
			}
			try
			{
				_xdFeature = _parentPackage.LoadFileAsXmlDocument(FeatureXmlPath);
			}
			catch (Exception innerEx)
			{
				throw new SPException(SPResource.GetString("FeatureManifestLoadError", FeatureXmlPath), innerEx);
			}
			XmlNode documentElement = _xdFeature.DocumentElement;
			SPFeatureDefinition.GetFeatureIdAndScope(FeatureXmlPath, documentElement, out FeatureId, out Scope);
			if (FeatureId.Equals(_parentPackage.SolutionId))
			{
				throw new SPException(SPResource.GetString("SolutionIdFeatureIdSame", FeatureId, FeatureXmlPath));
			}
			_parentPackage.AddFeatureElements(documentElement, FeatureDir, FeatureXmlFilename, FeatureId);
		}
	}

	internal class SolutionDependencies
	{
		public Guid SolutionId;

		public string SolutionTitle;

		public string SolutionName;

		public string SolutionUrl;

		internal SolutionDependencies(Guid id, string title, string name, string url)
		{
			SolutionId = id;
			SolutionTitle = title;
			SolutionName = name;
			SolutionUrl = url;
		}
	}

	internal class SolutionFile
	{
		private SPSolutionPackage _parentPackage;

		private AssemblyName _assemblyName;

		private SolutionFileType _fileType;

		public Guid FeatureId = Guid.Empty;

		private string m_filedir = string.Empty;

		private string m_filename = string.Empty;

		public SolutionFile ParentFile;

		public List<SafeControlEntry> SafeControlEntries;

		public List<string> BindingRedirectOldVersions;

		public SolutionFileType FileType
		{
			get
			{
				return _fileType;
			}
			set
			{
				_fileType = value;
			}
		}

		internal string FileName => m_filename;

		internal string FileDir => m_filedir;

		internal SPSolutionPackage ParentPackage => _parentPackage;

		public AssemblyName AssemblyName
		{
			get
			{
				if (_assemblyName == null)
				{
					string solutionRelativePath = ((!string.IsNullOrEmpty(FileDir)) ? Path.Combine(FileDir, FileName) : FileName);
					_assemblyName = _parentPackage.GetAssemblyName(solutionRelativePath);
				}
				return _assemblyName;
			}
		}

		public bool HasStrongName
		{
			get
			{
				AssemblyName assemblyName = AssemblyName;
				byte[] array = null;
				array = (((assemblyName.Flags & AssemblyNameFlags.PublicKey) == 0) ? assemblyName.GetPublicKeyToken() : assemblyName.GetPublicKey());
				if (array != null)
				{
					return array.Length > 0;
				}
				return false;
			}
		}

		public SolutionFile(string name, string filedir, SPSolutionPackage package, SolutionFileType fileType)
		{
			m_filename = name;
			m_filedir = filedir;
			_fileType = fileType;
			_parentPackage = package;
			if (name.Length > 0 && fileType != SolutionFileType.SiteDefinitionTemplate)
			{
				if (!package.FileExists(filedir + "\\" + name))
				{
					string text = ((filedir.Length == 0) ? name : (filedir + "\\" + name));
					throw new SPException(SPResource.GetString("FileNotFoundInPackage", text));
				}
				return;
			}
			if (fileType != SolutionFileType.SiteDefinitionTemplate)
			{
				throw new SPException(SPResource.GetString("FileNotFoundInPackage", filedir));
			}
			if (!package.DirectoryExists(filedir))
			{
				throw new SPException(SPResource.GetString("DirectoryNotFoundInPackage", filedir));
			}
		}

		public void ValidateFeatureXmlFile(string rootTagElement)
		{
			string solutionRelativePath = Path.Combine(FileDir, FileName);
			XmlTextReader xmlStreamReader = _parentPackage.LoadFileAsXmlTextReader(solutionRelativePath);
			FeatureXmlValidationCallback featureXmlValidationCallback = new FeatureXmlValidationCallback(FileDir + "\\" + FileName, FeatureId);
			SPUtility.XsdValidateXml(xmlStreamReader, FileName, _parentPackage.DefaultFeatureAndElementsManifestXsd, rootTagElement, featureXmlValidationCallback.XmlValidationCallBack);
		}
	}

	internal class FeatureXmlValidationCallback
	{
		private string m_filePathForErrorMessage;

		private Guid m_featureId;

		internal FeatureXmlValidationCallback(string filePathForErrorMessage, Guid featureId)
		{
			m_filePathForErrorMessage = filePathForErrorMessage;
			m_featureId = featureId;
		}

		internal void XmlValidationCallBack(object sender, ValidationEventArgs evtargs)
		{
			XmlSchemaException exception = evtargs.Exception;
			string strMessage = ((exception != null) ? ((!(Guid.Empty == m_featureId)) ? (SPResource.GetString("FeatureFailedValidationWithDetails", m_featureId, m_filePathForErrorMessage, exception.LineNumber, exception.LinePosition) + ": " + evtargs.Message) : (SPResource.GetString("FeatureFailedValidationWithDetailsNoId", m_filePathForErrorMessage, exception.LineNumber, exception.LinePosition) + ": " + evtargs.Message)) : ((!(Guid.Empty == m_featureId)) ? (SPResource.GetString("FeatureFailedValidation", m_featureId, m_filePathForErrorMessage) + ": " + evtargs.Message) : (SPResource.GetString("FeatureFailedValidationNoId", m_filePathForErrorMessage) + ": " + evtargs.Message)));
			throw new SPException(strMessage);
		}
	}

	internal const string ManifestFileName = "manifest.xml";

	private const string ManifestNsPrefix = "wpm";

	private const string WebPartManifestRootName = "WebPartManifest";

	private const string DwpFileRootName = "WebPart";

	private const string WebpartFileRootName = "webParts";

	internal const string strSolutionLocationAttribute = "Location";

	private const string strWppLocationAttribute = "FileName";

	private const string strAssemblyStringAttribute = "ReceiverAssembly";

	private const string strTypeNameAttribute = "ReceiverClass";

	private const string strSolutionIdAttribute = "SolutionId";

	private const string strSharePointProductVersion = "SharePointProductVersion";

	private const string strServerTypeAttribute = "DeploymentServerType";

	private const string strApplicationServerTypeValue = "ApplicationServer";

	private const string strResetWebServerAttribute = "ResetWebServer";

	private const string strResetWebServerModeOnUpgradeAttribute = "ResetWebServerModeOnUpgrade";

	private const string strResetWebServerModeOnUpgradeValueRecycle = "Recycle";

	private const string strTargetAttribute = "DeploymentTarget";

	private const string strTargetLocationGAC = "GlobalAssemblyCache";

	private const string strTargetLocationBin = "WebApplication";

	private const string strSolutionIdAttr = "SolutionId";

	private const string strSolutionTitleAttr = "SolutionTitle";

	private const string strSolutionNameAttr = "SolutionName";

	private const string strSolutionUrlAttr = "SolutionUrl";

	private const string WebPartManifestRootXPath = "wpm:WebPartManifest";

	private const string WebPartAssemblyXPath = "wpm:Assemblies/wpm:Assembly";

	private const string WspSolutionAssemblyXPath = "sln:Assemblies/sln:Assembly";

	private const string WebPartDwpFilesXPath = "wpm:DwpFiles/wpm:DwpFile";

	private const string WspSolutionManifestRootXPath = "sln:Solution";

	private const string WspSolutionDwpFilesXPath = "sln:DwpFiles/sln:DwpFile";

	private const string WebPartSafeControlsXPath = "wpm:SafeControls/wpm:SafeControl";

	private const string WspSolutionSafeControlsXPath = "sln:SafeControls/sln:SafeControl";

	private const string WspSolutionBindingRedirectXPath = "sln:BindingRedirects/sln:BindingRedirect";

	private const string WebPartClassResourcesXPath = "wpm:ClassResources/wpm:ClassResource";

	private const string WspSolutionClassResourcesXPath = "sln:ClassResources/sln:ClassResource";

	private const string WspSolutionTemplateFileXPath = "sln:TemplateFiles/sln:TemplateFile";

	private const string WspSolutionRootFileXPath = "sln:RootFiles/sln:RootFile";

	private const string WspSolutionFeatureElementXPath = "sln:ElementManifests/sln:ElementManifest| sln:ElementManifests/sln:ElementFile";

	private const string WspSolutionCasXPath = "sln:CodeAccessSecurity/sln:PolicyItem";

	private const string WspSolutionCasPermSetXPath = "sln:PermissionSet";

	private const string WspSolutionCasPermSetAssembliesXPath = "sln:Assemblies/sln:Assembly";

	private const string WspSolutionManifestNsPrefix = "sln";

	internal const string WspSolutionRootName = "Solution";

	private const string FeatureXmlRootName = "Feature";

	private const string ElementXmlRootName = "Elements";

	protected const string attrPermissionSet = "PermissionSetName";

	internal const string WspSolutionFeatureManifestXPath = "sln:FeatureManifests/sln:FeatureManifest";

	internal const string WspSolutionActivationDependencies = "sln:ActivationDependencies/sln:ActivationDependency";

	private const string WspSolutionSiteDefnManifestXPath = "sln:SiteDefinitionManifests/sln:SiteDefinitionManifest";

	private const string WspSolutionFeatureResourceXPath = "sln:Resources/sln:Resource";

	private const string WspSolutionApplicationResourceXPath = "sln:ApplicationResourceFiles/sln:ApplicationResourceFile";

	private const string WspSolutionAppGlobalResourceXPath = "sln:ApplicationResourceFiles/sln:App_GlobalResourceFile";

	private const string WspWebTempXPath = "sln:WebTempFile";

	private string _name;

	private XmlDocument _xdManifest;

	private XmlNamespaceManager _nsMgr;

	private SolutionType _solutionType;

	private List<SolutionFile> _solutionPackageFiles;

	private List<WspSolutionFeature> _wspFeatures = new List<WspSolutionFeature>();

	private List<SolutionDependencies> solutionDependencies = new List<SolutionDependencies>();

	private List<CasPolicy> _wspCasPolicies = new List<CasPolicy>();

	private string _calloutAssemblyString = string.Empty;

	private string _calloutTypeName = string.Empty;

	private bool _hasCallout;

	public string ErrorMessage;

	public string WarningMessage;

	public Guid SolutionId;

	internal Guid WppackId = Guid.Empty;

	private bool _bTemplateFiles;

	private bool _bGlobalAssembly;

	private bool _bBinAssembly;

	private bool _bContainsAssemblies;

	private bool _bWebAppResource;

	private bool _bWebConfigEntities;

	private bool _bCasPolicies;

	private SPServerRole _DeployedServerType = SPServerRole.WebFrontEnd;

	private bool _bResetWebServer = true;

	private Version _SharePointProductVersion;

	private SPResetOnUpgrade _ResetModeOnUpgrade = SPResetOnUpgrade.StartStop;

	internal abstract string DefaultFeatureAndElementsManifestXsd { get; }

	protected string SiteDefinitionDir => SPUtility.GetTemplatesSetupPath() + "\\SiteTemplates";

	protected Version SharePointProductVersion => _SharePointProductVersion;

	internal int CompatibilityLevel
	{
		get
		{
			if (null == SharePointProductVersion)
			{
				return 14;
			}
			if (SharePointProductVersion.Major > 14)
			{
				return 15;
			}
			return 14;
		}
	}

	protected SolutionType PackageSolutionType => _solutionType;

	internal List<SolutionFile> SolutionPackageFiles => _solutionPackageFiles;

	internal List<SolutionDependencies> WspSolutionDependencies => solutionDependencies;

	protected List<WspSolutionFeature> WspFeatures => _wspFeatures;

	protected List<CasPolicy> WspCasPolicies => _wspCasPolicies;

	protected string CalloutAssemblyString => _calloutAssemblyString;

	protected string CalloutTypeName => _calloutTypeName;

	protected bool HasCallout => _hasCallout;

	protected XmlNamespaceManager NamespaceManager
	{
		get
		{
			if (_nsMgr == null)
			{
				InitNamespaceMgr();
			}
			return _nsMgr;
		}
	}

	public bool ContainsTemplateFiles => _bTemplateFiles;

	public bool ContainsGlobalAssembly => _bGlobalAssembly;

	public bool ContainsBinAssembly => _bBinAssembly;

	internal bool ContainsAssemblies => _bContainsAssemblies;

	public bool ContainsWebApplicationResource => _bWebAppResource;

	public bool ContainsWebConfigEntities => _bWebConfigEntities;

	public bool ContainsCasPolicy => _bCasPolicies;

	public string Name => _name;

	public SPServerRole DeploymentServerType => _DeployedServerType;

	public bool ResetWebServer => _bResetWebServer;

	internal SPResetOnUpgrade ResetModeOnUpgrade => _ResetModeOnUpgrade;

	public bool WebPartPackage => PackageSolutionType == SolutionType.WebPartPackage;

	internal virtual string SolutionHash => null;

	protected SPSolutionPackage(string name)
	{
		_name = name;
	}

	internal void Load()
	{
		LoadManifest();
		InitNamespaceMgr();
		InitSolutionPackageFiles();
		if (DeploymentServerType == SPServerRole.Application && ContainsWebApplicationResource)
		{
			throw new SPException(SPResource.GetString("SolutionAppServerWebAppResource"));
		}
	}

	protected abstract bool FileExists(string solutionRelativePath);

	protected abstract bool DirectoryExists(string solutionRelativePath);

	protected abstract XmlDocument LoadFileAsXmlDocument(string solutionRelativePath);

	protected abstract XmlTextReader LoadFileAsXmlTextReader(string solutionRelativePath);

	protected abstract Stream LoadFileAsStream(string solutionRelativePath);

	protected abstract AssemblyName GetAssemblyName(string solutionRelativePath);

	protected abstract bool ShouldRemoveFileWebConfigEntries(SolutionFile file);

	protected abstract void LogError(string error);

	protected abstract void ValidateSolutionManifest();

	private void LoadManifest()
	{
		try
		{
			_xdManifest = LoadFileAsXmlDocument("manifest.xml");
		}
		catch (Exception ex)
		{
			if (ex is FileNotFoundException)
			{
				throw new SPException(SPResource.GetString("ManifestFileNotFound", Name));
			}
			throw new SPException(SPResource.GetString("BadManifestFile", Name));
		}
	}

	private void AddSafeControlEntries(XmlNode parentNode, SolutionFile solutionFile)
	{
		string xpath = ((PackageSolutionType == SolutionType.WebPartPackage) ? "wpm:SafeControls/wpm:SafeControl" : "sln:SafeControls/sln:SafeControl");
		XmlNodeList xmlNodeList = parentNode.SelectNodes(xpath, _nsMgr);
		if (xmlNodeList == null || 0 >= xmlNodeList.Count)
		{
			return;
		}
		SafeControlEntry item = default(SafeControlEntry);
		foreach (XmlNode item2 in xmlNodeList)
		{
			AssemblyName assemblyName = new AssemblyName(solutionFile.AssemblyName.FullName);
			string text = SPUtility.XmlGetAttrVal(item2, "Assembly");
			if (!string.IsNullOrEmpty(text))
			{
				AssemblyName assemblyName2 = null;
				try
				{
					assemblyName2 = new AssemblyName(text);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1668231290u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error parsing manifest.xml SafeControl entry's Assembly attribute in solution {0}. SafeControlEntry: {1}. Exception: {2}", Name, item2.OuterXml, ex.ToString());
					if (!(ex is ArgumentException) && !(ex is FileLoadException))
					{
						throw;
					}
				}
				if (assemblyName2 != null)
				{
					if (null != assemblyName2.Version)
					{
						assemblyName.Version = assemblyName2.Version;
					}
					if (string.Compare(assemblyName2.Name, assemblyName.Name, StringComparison.OrdinalIgnoreCase) != 0 || (solutionFile.HasStrongName && string.Compare(assemblyName2.ToString(), assemblyName.ToString(), StringComparison.OrdinalIgnoreCase) != 0))
					{
						ULS.SendTraceTag(1668231472u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error parsing manifest.xml SafeControl entry's Assembly attribute in solution {0}. The Assembly name doesn't match the the parent Assembly tag. SafeControlEntry: {1}.", Name, item2.OuterXml);
						assemblyName = new AssemblyName(solutionFile.AssemblyName.FullName);
					}
				}
			}
			item.AssemblyFullName = assemblyName.ToString();
			item.ControlNamespace = item2.Attributes["Namespace"].Value;
			item.TypeName = item2.Attributes["TypeName"].Value;
			item.Safe = GetValueForSafeControlBoolAttribute("Safe", item2, true, true).Value;
			item.SafeForAppWeb = GetValueForSafeControlBoolAttribute("SafeForAppWeb", item2, null, null);
			item.SafeAgainstScript = GetValueForSafeControlBoolAttribute("SafeAgainstScript", item2, null, null);
			if (solutionFile.SafeControlEntries == null)
			{
				solutionFile.SafeControlEntries = new List<SafeControlEntry>();
			}
			solutionFile.SafeControlEntries.Add(item);
			_bWebConfigEntities = true;
			_bWebAppResource = true;
		}
	}

	private bool? GetValueForSafeControlBoolAttribute(string attribName, XmlNode node, bool? defaultValue, bool? defaultOnError)
	{
		bool? result = defaultValue;
		XmlAttribute xmlAttribute = node.Attributes[attribName];
		if (xmlAttribute != null)
		{
			if (!bool.TryParse(xmlAttribute.Value, out var result2))
			{
				ULS.SendTraceTag(1410951u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error parsing manifest.xml SafeControl entry's " + attribName + " attribute in solution {0}. SafeControlEntry: {1}.", Name, node.OuterXml);
				result = defaultOnError;
			}
			else
			{
				result = result2;
			}
		}
		return result;
	}

	private void AddBindingRedirectEntries(XmlNode parentNode, SolutionFile solutionFile)
	{
		if (SolutionType.WspSolution != PackageSolutionType)
		{
			return;
		}
		XmlNodeList xmlNodeList = parentNode.SelectNodes("sln:BindingRedirects/sln:BindingRedirect", _nsMgr);
		if (xmlNodeList == null || 0 >= xmlNodeList.Count || !solutionFile.HasStrongName)
		{
			return;
		}
		foreach (XmlNode item in xmlNodeList)
		{
			if (solutionFile.BindingRedirectOldVersions == null)
			{
				solutionFile.BindingRedirectOldVersions = new List<string>();
			}
			solutionFile.BindingRedirectOldVersions.Add(item.Attributes["OldVersion"].Value);
			_bWebConfigEntities = true;
			_bWebAppResource = true;
		}
	}

	private void AddClassResources(XmlNode parentNode, SolutionFile parentFile, string strFileDirRelativeToCabFile)
	{
		string xpath = ((PackageSolutionType == SolutionType.WebPartPackage) ? "wpm:ClassResources/wpm:ClassResource" : "sln:ClassResources/sln:ClassResource");
		string text = ((PackageSolutionType == SolutionType.WebPartPackage) ? "FileName" : "Location");
		XmlNodeList xmlNodeList = parentNode.SelectNodes(xpath, _nsMgr);
		foreach (XmlNode item in xmlNodeList)
		{
			string text2 = SPUtility.XmlGetAttrVal(item, text);
			if (string.IsNullOrEmpty(text2))
			{
				throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", text, item.Name, "manifest.xml"));
			}
			SolutionFile solutionFile = new SolutionFile(text2, strFileDirRelativeToCabFile, this, SolutionFileType.ClassResource);
			solutionFile.ParentFile = parentFile;
			_solutionPackageFiles.Add(solutionFile);
		}
	}

	private void AddDwpFiles(XmlNode root, string strFileDirRelativeToCabFile)
	{
		string xpath = ((PackageSolutionType == SolutionType.WebPartPackage) ? "wpm:DwpFiles/wpm:DwpFile" : "sln:DwpFiles/sln:DwpFile");
		string text = ((PackageSolutionType == SolutionType.WebPartPackage) ? "FileName" : "Location");
		XmlNodeList xmlNodeList = root.SelectNodes(xpath, _nsMgr);
		foreach (XmlNode item2 in xmlNodeList)
		{
			string text2 = SPUtility.XmlGetAttrVal(item2, text);
			if (string.IsNullOrEmpty(text2))
			{
				throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", text, item2.Name, "manifest.xml"));
			}
			ValidateDwpXmlFile(text2);
			SolutionFile item = new SolutionFile(text2, strFileDirRelativeToCabFile, this, SolutionFileType.DwpFile);
			_solutionPackageFiles.Add(item);
			_bWebAppResource = true;
		}
	}

	private void ValidateDwpXmlFile(string filename)
	{
		if (!FileExists(filename))
		{
			throw new SPException(SPResource.GetString("FileNotFoundInPackage", filename));
		}
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument = LoadFileAsXmlDocument(filename);
		}
		catch (XmlException ex)
		{
			throw new SPException(SPResource.GetString("XmlExceptionLoadingXMLFile", filename) + ": " + ex.Message);
		}
		XmlNode documentElement = xmlDocument.DocumentElement;
		if (documentElement.Name.Equals("WebPart"))
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v2");
			XmlNode xmlNode = xmlDocument.SelectSingleNode("wp:WebPart/wp:Assembly", xmlNamespaceManager);
			if (xmlNode == null)
			{
				throw new SPException(SPResource.GetString("UseDwpNamespace", "WebPart/Assembly", filename, "http://schemas.microsoft.com/WebPart/v2"));
			}
			return;
		}
		if (documentElement.Name.Equals("webParts"))
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v3");
			XmlNodeList xmlNodeList = documentElement.SelectNodes("wp:webPart", xmlNamespaceManager);
			if (xmlNodeList.Count == 0)
			{
				throw new SPException(SPResource.GetString("UseDwpNamespace", "webParts/webPart", filename, "http://schemas.microsoft.com/WebPart/v3"));
			}
			return;
		}
		throw new SPException(SPResource.GetString("DwpFileRootTagMismatch", "WebPart", "webParts", filename, documentElement.Name));
	}

	public void AddTemplateFiles(XmlNode root, string strFileDirRelativeToCabFile)
	{
		XmlNodeList xmlNodeList = root.SelectNodes("sln:TemplateFiles/sln:TemplateFile", _nsMgr);
		foreach (XmlNode item2 in xmlNodeList)
		{
			string text = SPUtility.XmlGetAttrVal(item2, "Location");
			if (string.IsNullOrEmpty(text))
			{
				throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", "Location", item2.Name, "manifest.xml"));
			}
			SolutionFile item = new SolutionFile(text, strFileDirRelativeToCabFile, this, SolutionFileType.TemplateFile);
			_solutionPackageFiles.Add(item);
			_bTemplateFiles = true;
		}
	}

	public void AddRootFiles(XmlNode root, string strFileDirRelativeToCabFile)
	{
		XmlNodeList xmlNodeList = root.SelectNodes("sln:RootFiles/sln:RootFile", _nsMgr);
		foreach (XmlNode item2 in xmlNodeList)
		{
			string text = SPUtility.XmlGetAttrVal(item2, "Location");
			if (string.IsNullOrEmpty(text))
			{
				throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", "Location", item2.Name, "manifest.xml"));
			}
			SolutionFile item = new SolutionFile(text, strFileDirRelativeToCabFile, this, SolutionFileType.RootFile);
			_solutionPackageFiles.Add(item);
			_bTemplateFiles = true;
		}
	}

	private void AddCasPolicySettings(XmlNode xnParent)
	{
		XmlNodeList xmlNodeList = xnParent.SelectNodes("sln:CodeAccessSecurity/sln:PolicyItem", _nsMgr);
		if (xmlNodeList != null && xmlNodeList.Count >= 1)
		{
			ULS.SendTraceTag(1417946u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Code Access Security (CAS) policy detected in the solution manifest and skipped, solutions no longer support deploying CAS policy.");
			return;
		}
		int num = 0;
		foreach (XmlNode item in xmlNodeList)
		{
			num++;
			XmlNode xmlNode2 = item.SelectSingleNode("sln:PermissionSet", _nsMgr);
			if (xmlNode2 == null)
			{
				ULS.SendTraceTag(947154551u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : PolicyItem Node ({0}) does not have PermissionSet ", num);
				continue;
			}
			XmlNodeList xmlNodeList2 = item.SelectNodes("sln:Assemblies/sln:Assembly", _nsMgr);
			if (xmlNodeList2.Count == 0)
			{
				ULS.SendTraceTag(947154552u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : PolicyItem Node ({0}) does not have Assemblies ", num);
				continue;
			}
			XmlElement xmlElement = CreateCasPermSetElement(xmlNode2, num);
			if (xmlElement == null)
			{
				ULS.SendTraceTag(947154553u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Null permissionSet node for PolicyItem Node ({0})", num);
				continue;
			}
			List<XmlElement> list = CreateCodeGroupElements(xmlNodeList2, num);
			if (list == null || list.Count == 0)
			{
				ULS.SendTraceTag(947154554u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Null CodeGroup node for PolicyItem Node ({0})", num);
				continue;
			}
			CasPolicy casPolicy = new CasPolicy(xmlElement);
			foreach (XmlElement item2 in list)
			{
				casPolicy.CodeGroups.Add(item2);
			}
			_wspCasPolicies.Add(casPolicy);
			_bCasPolicies = true;
			_bWebAppResource = true;
		}
	}

	private List<XmlElement> CreateCodeGroupElements(XmlNodeList xnAssemblies, int i)
	{
		List<XmlElement> list = new List<XmlElement>();
		string value = string.Concat(Name, "-", SolutionId, "-", i.ToString(NumberFormatInfo.InvariantInfo));
		foreach (XmlNode xnAssembly in xnAssemblies)
		{
			XmlElement xmlElement = xnAssembly.OwnerDocument.CreateElement("CodeGroup");
			xmlElement.SetAttribute("class", "UnionCodeGroup");
			xmlElement.SetAttribute("version", "1");
			xmlElement.SetAttribute("PermissionSetName", value);
			XmlElement xmlElement2 = xnAssembly.OwnerDocument.CreateElement("IMembershipCondition");
			xmlElement2.SetAttribute("version", "1");
			string text = SPUtility.XmlGetAttrVal(xnAssembly, "Name");
			string value2 = SPUtility.XmlGetAttrVal(xnAssembly, "PublicKeyBlob");
			if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(value2))
			{
				ULS.SendTraceTag(947154736u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CAS Deployment : Assembly in PolicyItem node {0} does not have a name or keyblob", i);
				continue;
			}
			if (!string.IsNullOrEmpty(text))
			{
				xmlElement2.SetAttribute("Name", text);
			}
			if (!string.IsNullOrEmpty(value2))
			{
				xmlElement2.SetAttribute("class", "StrongNameMembershipCondition");
				xmlElement2.SetAttribute("PublicKeyBlob", value2);
				string value3 = SPUtility.XmlGetAttrVal(xnAssembly, "Version");
				if (!string.IsNullOrEmpty(value3))
				{
					xmlElement2.SetAttribute("AssemblyVersion", value3);
				}
			}
			else
			{
				xmlElement2.SetAttribute("class", "UrlMembershipCondition");
				xmlElement2.SetAttribute("Url", "$AppDirUrl$/bin/" + text + ".dll");
			}
			ULS.SendTraceTag(947154737u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "CAS Deployment : Created IMembershipCondition node. Xml : {0} ", xmlElement2.OuterXml);
			xmlElement.AppendChild(xmlElement2);
			list.Add(xmlElement);
		}
		return list;
	}

	private XmlElement CreateCasPermSetElement(XmlNode xnManifest, int i)
	{
		string value = string.Concat(Name, "-", SolutionId, "-", i.ToString(NumberFormatInfo.InvariantInfo));
		XmlElement xmlElement = CloneRemoveNamespace(xnManifest);
		xmlElement.SetAttribute("Name", value);
		return xmlElement;
	}

	private XmlElement CloneRemoveNamespace(XmlNode xnSrc)
	{
		XmlElement xmlElement = xnSrc.OwnerDocument.CreateElement(xnSrc.Name);
		foreach (XmlAttribute attribute in xnSrc.Attributes)
		{
			xmlElement.SetAttribute(attribute.Name, attribute.Value);
		}
		foreach (XmlNode childNode in xnSrc.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Element)
			{
				xmlElement.AppendChild(CloneRemoveNamespace(childNode));
			}
			else
			{
				xmlElement.AppendChild(childNode);
			}
		}
		return xmlElement;
	}

	public void AddFeatureElements(XmlNode root, string strFeatureDirRelativeToCabFile, string strFeatureXmlFilename, Guid featureId)
	{
		SolutionFile solutionFile = new SolutionFile(strFeatureXmlFilename, strFeatureDirRelativeToCabFile, this, SolutionFileType.FeatureElement);
		solutionFile.FeatureId = featureId;
		solutionFile.ValidateFeatureXmlFile("Feature");
		_solutionPackageFiles.Add(solutionFile);
		XmlNodeList nodeList = root.SelectNodes("sln:ElementManifests/sln:ElementManifest| sln:ElementManifests/sln:ElementFile", _nsMgr);
		Dictionary<string, bool> filesAdded = new Dictionary<string, bool>();
		AddFeatureElementsCore(nodeList, strFeatureDirRelativeToCabFile, featureId, filesAdded);
		List<XmlNodeList> list = SPFeatureUpgradeActionsDefinition.BuildUpgradeManifestList(root);
		foreach (XmlNodeList item in list)
		{
			AddFeatureElementsCore(item, strFeatureDirRelativeToCabFile, featureId, filesAdded);
		}
	}

	private void AddFeatureElementsCore(XmlNodeList nodeList, string strFeatureDirRelativeToCabFile, Guid featureId, Dictionary<string, bool> filesAdded)
	{
		foreach (XmlNode node in nodeList)
		{
			string text = SPUtility.XmlGetAttrVal(node, "Location");
			if (string.IsNullOrEmpty(text))
			{
				throw new SPException(SPResource.GetString("RequiredFeatureAttribute", "Location", node.Name, featureId.ToString()));
			}
			if (filesAdded.ContainsKey(text + strFeatureDirRelativeToCabFile))
			{
				continue;
			}
			SolutionFile solutionFile = new SolutionFile(text, strFeatureDirRelativeToCabFile, this, (node.LocalName == "ElementFile") ? SolutionFileType.FeatureFile : SolutionFileType.FeatureElement);
			solutionFile.FeatureId = featureId;
			if (solutionFile.FileType == SolutionFileType.FeatureElement)
			{
				try
				{
					solutionFile.ValidateFeatureXmlFile("Elements");
				}
				catch (XmlException ex)
				{
					string strMessage = SPResource.GetString("XmlExceptionForFeatureElementManifest", text, strFeatureDirRelativeToCabFile, featureId, ex.Message);
					throw new SPException(strMessage, ex);
				}
			}
			_solutionPackageFiles.Add(solutionFile);
			filesAdded[text + strFeatureDirRelativeToCabFile] = true;
		}
	}

	private void AddSiteDefinitionWebTempFiles(XmlNode node, string siteDefn)
	{
		XmlNodeList xmlNodeList = node.SelectNodes("sln:WebTempFile", _nsMgr);
		if (xmlNodeList.Count == 0)
		{
			throw new SPException(SPResource.GetString("SolutionSiteDefnNeedsWebTemp", siteDefn));
		}
		foreach (XmlNode item2 in xmlNodeList)
		{
			string text = SPUtility.XmlGetAttrVal(item2, "Location");
			if (string.IsNullOrEmpty(text))
			{
				throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", "Location", item2.Name, "manifest.xml"));
			}
			int num = text.IndexOf("\\");
			if (num < 0 || num == 0)
			{
				throw new SPException(SPResource.GetString("SolutionWebTempFileInRoot", text, siteDefn));
			}
			SolutionFile item = new SolutionFile(text, string.Empty, this, SolutionFileType.TemplateFile);
			_solutionPackageFiles.Add(item);
		}
	}

	private void AddApplicationResourceFiles(XmlNode root, bool bAppGlobalResource)
	{
		XmlNodeList xmlNodeList = root.SelectNodes(bAppGlobalResource ? "sln:ApplicationResourceFiles/sln:App_GlobalResourceFile" : "sln:ApplicationResourceFiles/sln:ApplicationResourceFile", _nsMgr);
		foreach (XmlNode item2 in xmlNodeList)
		{
			string text = SPUtility.XmlGetAttrVal(item2, "Location");
			if (string.IsNullOrEmpty(text))
			{
				throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", "Location", item2.Name, "manifest.xml"));
			}
			SolutionFile item = new SolutionFile(text, string.Empty, this, bAppGlobalResource ? SolutionFileType.ApplicationGlobalResource : SolutionFileType.ApplicationResource);
			_solutionPackageFiles.Add(item);
			_bWebAppResource = true;
		}
	}

	private void AddFeatureResourceFiles(XmlNode root)
	{
		XmlNodeList xmlNodeList = root.SelectNodes("sln:Resources/sln:Resource", _nsMgr);
		foreach (XmlNode item2 in xmlNodeList)
		{
			string text = SPUtility.XmlGetAttrVal(item2, "Location");
			if (string.IsNullOrEmpty(text))
			{
				throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", "Location", item2.Name, "manifest.xml"));
			}
			int num = text.IndexOf("\\");
			if (num < 0 || num == 0)
			{
				throw new SPException(SPResource.GetString("SolutionFeatureResourceInRoot", text));
			}
			string filedir = text.Substring(0, num);
			string name = text.Substring(num + 1);
			SolutionFile item = new SolutionFile(name, filedir, this, SolutionFileType.FeatureElement);
			_solutionPackageFiles.Add(item);
		}
	}

	private void AddSiteDefinitions(XmlNode root)
	{
		XmlNodeList xmlNodeList = root.SelectNodes("sln:SiteDefinitionManifests/sln:SiteDefinitionManifest", _nsMgr);
		foreach (XmlNode item2 in xmlNodeList)
		{
			string text = SPUtility.XmlGetAttrVal(item2, "Location");
			if (string.IsNullOrEmpty(text))
			{
				throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", "Location", item2.Name, "manifest.xml"));
			}
			SolutionFile item = new SolutionFile(string.Empty, text, this, SolutionFileType.SiteDefinitionTemplate);
			_solutionPackageFiles.Add(item);
			AddSiteDefinitionWebTempFiles(item2, text);
		}
	}

	protected bool IsDwpExtension(string extension)
	{
		if (!IsDwpFileExtension(extension))
		{
			return IsWebpartFileExtension(extension);
		}
		return true;
	}

	protected bool IsWebpartFileExtension(string extension)
	{
		return string.Compare(extension, ".webpart", StringComparison.InvariantCultureIgnoreCase) == 0;
	}

	protected bool IsDwpFileExtension(string extension)
	{
		return string.Compare(extension, ".dwp", StringComparison.InvariantCultureIgnoreCase) == 0;
	}

	protected string GetDwpPrefix(string sourcePath, string sourceFileName)
	{
		string url = sourcePath + "\\" + sourceFileName;
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(url))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v2");
		XmlNode xmlNode = xmlDocument.SelectSingleNode("wp:WebPart/wp:Assembly", xmlNamespaceManager);
		if (xmlNode != null)
		{
			return GetDwpFilePrefix(xmlNode);
		}
		return GetWebpartFilePrefix();
	}

	private string GetDwpFilePrefix(XmlNode assemblyNode)
	{
		byte[] array = null;
		AssemblyName assemblyName = SPAssemblyLoader.AssemblyNameFromString(assemblyNode.InnerText);
		array = assemblyName.GetPublicKeyToken();
		string classResourceSubDir = WebPart.GetClassResourceSubDir(assemblyName, array != null && array.Length != 0, localPath: true);
		return classResourceSubDir.Replace('\\', '_');
	}

	private string GetWebpartFilePrefix()
	{
		if (WebPartPackage)
		{
			return WppackId.ToString();
		}
		return SolutionId.ToString();
	}

	private bool IsWspSolutionCab()
	{
		XmlNode documentElement = _xdManifest.DocumentElement;
		if (string.Compare(documentElement.Name, "Solution", StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			_solutionType = SolutionType.WspSolution;
			return true;
		}
		_solutionType = SolutionType.WebPartPackage;
		return false;
	}

	private void InitNamespaceMgr()
	{
		_nsMgr = GetSolutionPackageNamespaceMgr(_xdManifest);
	}

	internal static XmlNamespaceManager GetSolutionPackageNamespaceMgr(XmlDocument xmlDoc)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDoc.NameTable);
		xmlNamespaceManager.AddNamespace("wpm", "http://schemas.microsoft.com/WebPart/v2/Manifest");
		xmlNamespaceManager.AddNamespace("sln", "http://schemas.microsoft.com/sharepoint/");
		return xmlNamespaceManager;
	}

	private void AddAssemblies(XmlNode root, string strFileDirRelativeToCabFile)
	{
		string xpath = ((PackageSolutionType == SolutionType.WebPartPackage) ? "wpm:Assemblies/wpm:Assembly" : "sln:Assemblies/sln:Assembly");
		string text = ((PackageSolutionType == SolutionType.WebPartPackage) ? "FileName" : "Location");
		XmlNodeList xmlNodeList = root.SelectNodes(xpath, _nsMgr);
		foreach (XmlNode item in xmlNodeList)
		{
			string text2 = SPUtility.XmlGetAttrVal(item, text);
			if (string.IsNullOrEmpty(text2))
			{
				throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", text, item.Name, "manifest.xml"));
			}
			SolutionFile solutionFile = new SolutionFile(text2, strFileDirRelativeToCabFile, this, SolutionFileType.ApplicationAssembly);
			_bContainsAssemblies = true;
			XmlAttribute xmlAttribute = item.Attributes["DeploymentTarget"];
			if (xmlAttribute != null && string.Compare(xmlAttribute.Value, "WebApplication", StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				solutionFile.FileType = SolutionFileType.ApplicationAssembly;
				_bWebAppResource = true;
				_bBinAssembly = true;
			}
			else if (xmlAttribute != null && string.Compare(xmlAttribute.Value, "GlobalAssemblyCache", StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				if (!solutionFile.HasStrongName)
				{
					throw new SPException(SPResource.GetString("SolutionFarmFeatureNoStrongNameAssembly"));
				}
				solutionFile.FileType = SolutionFileType.GlobalAssembly;
				_bGlobalAssembly = true;
			}
			else if (PackageSolutionType == SolutionType.WebPartPackage && solutionFile.HasStrongName)
			{
				solutionFile.FileType = SolutionFileType.GlobalAssembly;
				_bGlobalAssembly = true;
			}
			else
			{
				solutionFile.FileType = SolutionFileType.ApplicationAssembly;
				_bWebAppResource = true;
				_bBinAssembly = true;
			}
			_solutionPackageFiles.Add(solutionFile);
			AddSafeControlEntries(item, solutionFile);
			AddBindingRedirectEntries(item, solutionFile);
			AddClassResources(item, solutionFile, strFileDirRelativeToCabFile);
		}
	}

	private void InitWebPartPackageFiles()
	{
		XmlNode documentElement = _xdManifest.DocumentElement;
		if (string.Compare(documentElement.Name, "WebPartManifest", StringComparison.InvariantCultureIgnoreCase) != 0)
		{
			throw new SPException(SPResource.GetString("RequiredXmlRootTagMismatch", "WebPartManifest", Name, documentElement.Name));
		}
		XmlNode xmlNode = _xdManifest.SelectSingleNode("wpm:WebPartManifest", _nsMgr);
		if (xmlNode == null)
		{
			throw new SPException(SPResource.GetString("UseWebPartManifestNamespace", "http://schemas.microsoft.com/WebPart/v2/Manifest"));
		}
		AddAssemblies(documentElement, string.Empty);
		AddDwpFiles(documentElement, string.Empty);
	}

	private void ProcessSolutionManifest()
	{
		XmlNode documentElement = _xdManifest.DocumentElement;
		if (string.Compare(documentElement.Name, "Solution", StringComparison.InvariantCultureIgnoreCase) != 0)
		{
			throw new SPException(SPResource.GetString("RequiredXmlRootTagMismatch", "Solution", Name, documentElement.Name));
		}
		XmlNode xmlNode = _xdManifest.SelectSingleNode("sln:Solution", _nsMgr);
		if (xmlNode == null)
		{
			throw new SPException(SPResource.GetString("UseSolutionManifestNamespace", "http://schemas.microsoft.com/sharepoint/"));
		}
		string text = SPUtility.XmlGetAttrVal(documentElement, "SolutionId");
		if (string.IsNullOrEmpty(text))
		{
			throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", "SolutionId", documentElement.Name, "manifest.xml"));
		}
		string text2 = SPUtility.XmlGetAttrVal(documentElement, "SharePointProductVersion");
		if (!string.IsNullOrEmpty(text2))
		{
			_SharePointProductVersion = new Version(text2);
		}
		try
		{
			SolutionId = new Guid(text);
			ULS.SendTraceTag(943220536u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Id : {0} ", text);
		}
		catch (Exception innerEx)
		{
			throw new SPException(SPResource.GetString("SolutionInvalidId"), innerEx);
		}
		if (SolutionId == Guid.Empty)
		{
			throw new SPException(SPResource.GetString("SolutionInvalidId"));
		}
		XmlAttribute xmlAttribute = documentElement.Attributes["DeploymentServerType"];
		if (xmlAttribute != null && string.Compare(xmlAttribute.Value, "ApplicationServer", StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			ULS.SendTraceTag(943220537u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "ServerType is ApplicationServer");
			_DeployedServerType = SPServerRole.Application;
		}
		_bResetWebServer = !SPUtility.XmlIsAttrFalse(documentElement, "ResetWebServer");
		XmlAttribute xmlAttribute2 = documentElement.Attributes["ResetWebServerModeOnUpgrade"];
		if (xmlAttribute2 != null && string.Equals(xmlAttribute2.Value, "Recycle", StringComparison.Ordinal))
		{
			_ResetModeOnUpgrade = SPResetOnUpgrade.Recycle;
		}
		else
		{
			_ResetModeOnUpgrade = SPResetOnUpgrade.StartStop;
		}
		ValidateSolutionManifest();
		BuildSolutionDependencies(documentElement);
		DetectCallout(documentElement);
		InitSolutionFeatures(documentElement);
		AddSiteDefinitions(documentElement);
		AddFeatureResourceFiles(documentElement);
		AddApplicationResourceFiles(documentElement, bAppGlobalResource: false);
		AddApplicationResourceFiles(documentElement, bAppGlobalResource: true);
		AddAssemblies(documentElement, string.Empty);
		AddDwpFiles(documentElement, string.Empty);
		AddTemplateFiles(documentElement, string.Empty);
		AddRootFiles(documentElement, string.Empty);
		AddCasPolicySettings(documentElement);
	}

	private void BuildSolutionDependencies(XmlNode root)
	{
		XmlNodeList xmlNodeList = root.SelectNodes("sln:ActivationDependencies/sln:ActivationDependency", _nsMgr);
		if (xmlNodeList == null || xmlNodeList.Count <= 0)
		{
			return;
		}
		foreach (XmlNode item2 in xmlNodeList)
		{
			string text = SPUtility.XmlGetAttrVal(item2, "SolutionId");
			string title = SPUtility.XmlGetAttrVal(item2, "SolutionTitle");
			string name = SPUtility.XmlGetAttrVal(item2, "SolutionName");
			string url = SPUtility.XmlGetAttrVal(item2, "SolutionUrl");
			if (string.IsNullOrEmpty(text))
			{
				SolutionDependencies item = new SolutionDependencies(Guid.Empty, title, name, url);
				solutionDependencies.Add(item);
			}
			else
			{
				solutionDependencies.Add(new SolutionDependencies(new Guid(text), title, name, url));
			}
		}
	}

	private void DetectCallout(XmlNode root)
	{
		if (root != null)
		{
			ULS.SendTraceTag(1970102628u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Looking for '{0}' attribute in manifest root node for solution '{1}'.", "ReceiverAssembly", Name);
			_calloutAssemblyString = SPUtility.XmlGetAttrVal(root, "ReceiverAssembly");
			ULS.SendTraceTag(1970102629u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Looking for '{0}' attribute in manifest root node for solution '{1}'.", "ReceiverClass", Name);
			_calloutTypeName = SPUtility.XmlGetAttrVal(root, "ReceiverClass");
			if (!string.IsNullOrEmpty(_calloutAssemblyString) && !string.IsNullOrEmpty(_calloutTypeName))
			{
				_hasCallout = true;
				ULS.SendTraceTag(1970102635u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Found solution receiver in solution {0}: assembly '{1}', type '{2}'.", Name, _calloutAssemblyString, _calloutTypeName);
			}
			else
			{
				ULS.SendTraceTag(1970102636u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Missing one or more of the following attributes from the root node in solution {0}: assembly '{1}', type '{2}'.", Name, _calloutAssemblyString, _calloutTypeName);
			}
		}
	}

	private void InitSolutionFeatures(XmlNode root)
	{
		XmlNodeList xmlNodeList = root.SelectNodes("sln:FeatureManifests/sln:FeatureManifest", _nsMgr);
		foreach (XmlNode item in xmlNodeList)
		{
			string text = SPUtility.XmlGetAttrVal(item, "Location");
			if (string.IsNullOrEmpty(text))
			{
				throw new SPException(SPResource.GetString("SolutionManifestMissingAttribute", "Location", item.Name, "manifest.xml"));
			}
			WspSolutionFeature wspSolutionFeature = new WspSolutionFeature(this, text);
			wspSolutionFeature.ProcessFeatureXml();
			foreach (WspSolutionFeature wspFeature in _wspFeatures)
			{
				if (wspFeature.FeatureId.Equals(wspSolutionFeature.FeatureId))
				{
					throw new SPException(SPResource.GetString("SolutionFeatureIdsNotUnique", wspSolutionFeature.FeatureId, wspSolutionFeature.FeatureXmlPath, wspFeature.FeatureXmlPath));
				}
				if (wspFeature.FeatureDir.Equals(wspSolutionFeature.FeatureDir, StringComparison.CurrentCultureIgnoreCase))
				{
					throw new SPException(SPResource.GetString("SolutionFeatureDirNotUnique", wspSolutionFeature.FeatureDir, wspSolutionFeature.FeatureId, wspFeature.FeatureId));
				}
			}
			foreach (SPFeatureDefinition featureDefinition in SPFarm.Local.FeatureDefinitions)
			{
				if (wspSolutionFeature.FeatureId != featureDefinition.Id)
				{
					if (wspSolutionFeature.FeatureDir.Equals(featureDefinition.DisplayName, StringComparison.CurrentCultureIgnoreCase))
					{
						throw new SPException(SPResource.GetString("SolutionFeatureDirAlreadyInstalled", wspSolutionFeature.FeatureDir, wspSolutionFeature.FeatureId, featureDefinition.Id));
					}
				}
				else if (!wspSolutionFeature.FeatureDir.Equals(featureDefinition.DisplayName, StringComparison.CurrentCultureIgnoreCase))
				{
					throw new SPException(SPResource.GetString("SolutionFeatureInstalledDirNotSame", wspSolutionFeature.FeatureId, wspSolutionFeature.FeatureDir, featureDefinition.DisplayName));
				}
			}
			_wspFeatures.Add(wspSolutionFeature);
		}
	}

	private void InitSolutionPackageFiles()
	{
		_solutionPackageFiles = new List<SolutionFile>();
		if (IsWspSolutionCab())
		{
			ProcessSolutionManifest();
		}
		else
		{
			InitWebPartPackageFiles();
		}
	}

	protected internal void AddFeatureDefinitions(SPFeatureDefinitionCollection featdefCollection, SPFeatureDefinitionContext context, bool force, SPSite site, SPWeb web, int compatibilityLevel = 0)
	{
		if (PackageSolutionType != SolutionType.WspSolution)
		{
			return;
		}
		if (compatibilityLevel == 0)
		{
			compatibilityLevel = site?.CompatibilityLevel ?? web?.Site.CompatibilityLevel ?? CompatibilityLevel;
		}
		foreach (WspSolutionFeature wspFeature in _wspFeatures)
		{
			featdefCollection.AddInternal(wspFeature.FeatureXmlPath, compatibilityLevel, DefaultFeatureAndElementsManifestXsd, SolutionId, SolutionHash, site, force, fDoValidation: true, context);
		}
	}

	public static bool PathIsUnderDirectory(string dirPath, string path)
	{
		string text = dirPath;
		if (text[text.Length - 1] == '\\')
		{
			text = text.Substring(0, text.Length - 1);
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(Path.GetFullPath(text));
		DirectoryInfo directoryInfo2 = new DirectoryInfo(Path.GetDirectoryName(Path.GetFullPath(path)));
		while (directoryInfo2 != null && string.Compare(directoryInfo2.FullName, directoryInfo.FullName, StringComparison.OrdinalIgnoreCase) != 0)
		{
			directoryInfo2 = directoryInfo2.Parent;
		}
		return directoryInfo2 != null;
	}

	protected bool UpdateSafeControlEntries(XmlDocument webConfig, bool install)
	{
		bool result = false;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(webConfig.NameTable);
		xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/SharePoint/SafeControls", xmlNamespaceManager);
		if (xmlNode == null)
		{
			if (install)
			{
				LogError(SPResource.GetString("NoSafeControlsSection"));
				return false;
			}
			return false;
		}
		foreach (SolutionFile solutionPackageFile in SolutionPackageFiles)
		{
			if (solutionPackageFile.SafeControlEntries == null)
			{
				continue;
			}
			foreach (SafeControlEntry safeControlEntry in solutionPackageFile.SafeControlEntries)
			{
				List<XmlNode> list = FindMatchingSafeControlEntries(xmlNode, safeControlEntry);
				bool flag = list != null && list.Count > 0;
				if ((flag && install) || (!flag && !install))
				{
					continue;
				}
				if (install)
				{
					XmlNode xmlNode2 = webConfig.CreateNode(XmlNodeType.Element, "SafeControl", null);
					XmlAttribute xmlAttribute = webConfig.CreateAttribute(null, "Assembly", null);
					xmlAttribute.Value = safeControlEntry.AssemblyFullName;
					xmlNode2.Attributes.Append(xmlAttribute);
					xmlAttribute = webConfig.CreateAttribute(null, "Namespace", null);
					xmlAttribute.Value = safeControlEntry.ControlNamespace;
					xmlNode2.Attributes.Append(xmlAttribute);
					xmlAttribute = webConfig.CreateAttribute(null, "TypeName", null);
					xmlAttribute.Value = safeControlEntry.TypeName;
					xmlNode2.Attributes.Append(xmlAttribute);
					xmlAttribute = webConfig.CreateAttribute(null, "Safe", null);
					XmlAttribute xmlAttribute2 = xmlAttribute;
					bool safe = safeControlEntry.Safe;
					xmlAttribute2.Value = safe.ToString();
					xmlNode2.Attributes.Append(xmlAttribute);
					bool? safeForAppWeb = safeControlEntry.SafeForAppWeb;
					if (safeForAppWeb.HasValue)
					{
						xmlAttribute = webConfig.CreateAttribute(null, "SafeForAppWeb", null);
						XmlAttribute xmlAttribute3 = xmlAttribute;
						bool? safeForAppWeb2 = safeControlEntry.SafeForAppWeb;
						xmlAttribute3.Value = safeForAppWeb2.ToString();
						xmlNode2.Attributes.Append(xmlAttribute);
					}
					bool? safeAgainstScript = safeControlEntry.SafeAgainstScript;
					if (safeAgainstScript.HasValue)
					{
						xmlAttribute = webConfig.CreateAttribute(null, "SafeAgainstScript", null);
						XmlAttribute xmlAttribute4 = xmlAttribute;
						bool? safeAgainstScript2 = safeControlEntry.SafeAgainstScript;
						xmlAttribute4.Value = safeAgainstScript2.ToString();
						xmlNode2.Attributes.Append(xmlAttribute);
					}
					xmlNode.AppendChild(xmlNode2);
					ULS.SendTraceTag(1667707494u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Added safe control entry {0}", xmlNode2.OuterXml);
					result = true;
				}
				else
				{
					if (!ShouldRemoveFileWebConfigEntries(solutionPackageFile))
					{
						continue;
					}
					foreach (XmlNode item in list)
					{
						xmlNode.RemoveChild(item);
						ULS.SendTraceTag(1667707495u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Removed safe control entry {0}", item.OuterXml);
					}
					result = true;
				}
			}
		}
		return result;
	}

	private List<XmlNode> FindMatchingSafeControlEntries(XmlNode safeControlsNode, SafeControlEntry entry)
	{
		List<XmlNode> list = new List<XmlNode>();
		XmlNodeList xmlNodeList = safeControlsNode.SelectNodes("SafeControl");
		if (xmlNodeList != null)
		{
			string strB = entry.ControlNamespace.Trim();
			string strB2 = entry.TypeName.Trim();
			string strB3 = new AssemblyName(entry.AssemblyFullName).ToString();
			foreach (XmlNode item in xmlNodeList)
			{
				string text = SPUtility.XmlGetAttrVal(item, "Assembly");
				string text2 = SPUtility.XmlGetAttrVal(item, "Namespace");
				string text3 = SPUtility.XmlGetAttrVal(item, "TypeName");
				if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3) || string.Compare(text2.Trim(), strB, StringComparison.Ordinal) != 0 || string.Compare(text3.Trim(), strB2, StringComparison.Ordinal) != 0)
				{
					continue;
				}
				string text4 = null;
				try
				{
					text4 = new AssemblyName(text).ToString();
				}
				catch (Exception ex)
				{
					if (!(ex is ArgumentException) && !(ex is FileLoadException))
					{
						throw;
					}
					ULS.SendTraceTag(1668231474u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error parsing existing web.config SafeControl Entry {0}. Exception - {1}.", text, ex.ToString());
				}
				if (!string.IsNullOrEmpty(text4) && string.Compare(text4, strB3, StringComparison.OrdinalIgnoreCase) == 0)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	protected bool UpdateBindingRedirectEntries(XmlDocument webConfig, bool install)
	{
		bool result = false;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(webConfig.NameTable);
		xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/runtime/msasm:assemblyBinding", xmlNamespaceManager);
		if (xmlNode == null)
		{
			if (install)
			{
				LogError(SPResource.GetString("NoAssemblyBindingSection"));
				return false;
			}
			return false;
		}
		foreach (SolutionFile solutionPackageFile in SolutionPackageFiles)
		{
			if ((solutionPackageFile.FileType != SolutionFileType.ApplicationAssembly && solutionPackageFile.FileType != SolutionFileType.GlobalAssembly) || solutionPackageFile.BindingRedirectOldVersions == null || solutionPackageFile.BindingRedirectOldVersions.Count == 0)
			{
				continue;
			}
			AssemblyName assemblyName = solutionPackageFile.AssemblyName;
			byte[] publicKeyToken = assemblyName.GetPublicKeyToken();
			if (publicKeyToken == null || assemblyName.CultureInfo == null)
			{
				continue;
			}
			AssemblyName assemblyName2 = new AssemblyName(assemblyName.FullName);
			Version version = assemblyName2.Version;
			if (install || ShouldRemoveFileWebConfigEntries(solutionPackageFile))
			{
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("msasm:dependentAssembly/msasm:assemblyIdentity", xmlNamespaceManager);
				if (xmlNodeList != null)
				{
					assemblyName2.Version = null;
					string strB = assemblyName2.ToString();
					int count = xmlNodeList.Count;
					while (0 < count--)
					{
						XmlNode xmlNode2 = xmlNodeList[count];
						string text = SPUtility.XmlGetAttrVal(xmlNode2, "name");
						string text2 = SPUtility.XmlGetAttrVal(xmlNode2, "publicKeyToken");
						string text3 = SPUtility.XmlGetAttrVal(xmlNode2, "culture");
						if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
						{
							continue;
						}
						string assemblyName3 = string.Format(CultureInfo.InvariantCulture, "{0}, publicKeyToken={1}, culture={2}", new object[3] { text, text2, text3 });
						try
						{
							if (string.Compare(new AssemblyName(assemblyName3).ToString(), strB, StringComparison.OrdinalIgnoreCase) == 0)
							{
								XmlNode parentNode = xmlNode2.ParentNode;
								parentNode.ParentNode.RemoveChild(parentNode);
								result = true;
							}
						}
						catch (Exception ex)
						{
							if (ex is ArgumentException || ex is FileLoadException)
							{
								ULS.SendTraceTag(1668231475u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error parsing existing web.config BindingRedirect assemblyIdentity element {0}. Exception - {1}.", xmlNode2.OuterXml, ex.ToString());
								continue;
							}
							throw;
						}
					}
				}
			}
			if (!install || solutionPackageFile.BindingRedirectOldVersions == null)
			{
				continue;
			}
			XmlElement xmlElement = webConfig.CreateElement("dependentAssembly", "urn:schemas-microsoft-com:asm.v1");
			XmlElement xmlElement2 = webConfig.CreateElement("assemblyIdentity", "urn:schemas-microsoft-com:asm.v1");
			SPGlobal.SetNamedStringItem(webConfig, xmlElement2, "name", assemblyName2.Name);
			StringBuilder stringBuilder = new StringBuilder(16);
			byte[] array = publicKeyToken;
			foreach (byte b in array)
			{
				stringBuilder.Append(b.ToString("x2", CultureInfo.InvariantCulture));
			}
			SPGlobal.SetNamedStringItem(webConfig, xmlElement2, "publicKeyToken", stringBuilder.ToString());
			SPGlobal.SetNamedStringItem(webConfig, xmlElement2, "culture", (!string.IsNullOrEmpty(assemblyName2.CultureInfo.Name)) ? assemblyName2.CultureInfo.Name : "neutral");
			xmlElement.AppendChild(xmlElement2);
			foreach (string bindingRedirectOldVersion in solutionPackageFile.BindingRedirectOldVersions)
			{
				XmlElement xmlElement3 = webConfig.CreateElement("bindingRedirect", "urn:schemas-microsoft-com:asm.v1");
				SPGlobal.SetNamedStringItem(webConfig, xmlElement3, "oldVersion", bindingRedirectOldVersion);
				SPGlobal.SetNamedStringItem(webConfig, xmlElement3, "newVersion", version.ToString());
				xmlElement.AppendChild(xmlElement3);
			}
			xmlNode.AppendChild(xmlElement);
			result = true;
		}
		return result;
	}
}
