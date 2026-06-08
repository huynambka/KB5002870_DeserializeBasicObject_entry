using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("6F6F021A-1055-4718-AB6E-FE85743C5FD9")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPFeatureDefinition : SPPersistedObject
{
	internal class ActivationDependencyComparer : IComparer<SPFeatureDefinition>
	{
		private SPSite m_site;

		private SPWeb m_web;

		internal ActivationDependencyComparer(SPSite site, SPWeb web)
		{
			m_site = site;
			m_web = web;
		}

		int IComparer<SPFeatureDefinition>.Compare(SPFeatureDefinition featdef1, SPFeatureDefinition featdef2)
		{
			int result = 0;
			if (featdef1 == null)
			{
				result = ((!(featdef2 == null)) ? 1 : 0);
			}
			else if (featdef2 == null)
			{
				result = -1;
			}
			else if (featdef1.Scope < featdef2.Scope)
			{
				result = -1;
			}
			else if (featdef1.Scope > featdef2.Scope)
			{
				result = 1;
			}
			else
			{
				foreach (SPFeatureDependency item in featdef1.TransitiveClosureActivationDependencies(m_site, m_web, throwOnMissingDef: false))
				{
					if (item.FeatureId == featdef2.Id)
					{
						result = 1;
					}
				}
				foreach (SPFeatureDependency item2 in featdef2.TransitiveClosureActivationDependencies(m_site, m_web, throwOnMissingDef: false))
				{
					if (item2.FeatureId == featdef1.Id)
					{
						result = -1;
					}
				}
			}
			return result;
		}
	}

	internal class ActivationDependencyComparerUsingDep : IComparer<SPFeatureDependency>
	{
		private SPSite m_site;

		private SPWeb m_web;

		internal ActivationDependencyComparerUsingDep(SPSite site, SPWeb web)
		{
			m_site = site;
			m_web = web;
		}

		int IComparer<SPFeatureDependency>.Compare(SPFeatureDependency featdep1, SPFeatureDependency featdep2)
		{
			int result = 0;
			if (featdep1 == null)
			{
				result = ((featdep2 != null) ? 1 : 0);
			}
			else if (featdep2 == null)
			{
				result = -1;
			}
			else
			{
				SPFeatureDefinition definition = GetDefinition(featdep1.FeatureId, m_site, m_web);
				SPFeatureDefinition definition2 = GetDefinition(featdep2.FeatureId, m_site, m_web);
				if (definition.Scope < definition2.Scope)
				{
					result = -1;
				}
				else if (definition.Scope > definition2.Scope)
				{
					result = 1;
				}
				else
				{
					foreach (SPFeatureDependency item in definition.TransitiveClosureActivationDependencies(m_site, m_web, throwOnMissingDef: false))
					{
						if (item.FeatureId == featdep2.FeatureId)
						{
							result = 1;
						}
					}
					foreach (SPFeatureDependency item2 in definition2.TransitiveClosureActivationDependencies(m_site, m_web, throwOnMissingDef: false))
					{
						if (item2.FeatureId == featdep1.FeatureId)
						{
							result = -1;
						}
					}
				}
			}
			return result;
		}
	}

	internal const string m_tagActivationDependency = "ActivationDependency";

	internal const string m_tagActivationDependencies = "ActivationDependencies";

	internal const string m_tagFeature = "Feature";

	internal const string m_tagProperties = "Properties";

	internal const string m_tagProperty = "Property";

	internal const string m_tagElementFile = "ElementFile";

	internal const string m_tagElementManifests = "ElementManifests";

	internal const string m_tagElementManifest = "ElementManifest";

	internal const string m_tagUpgradeActions = "UpgradeActions";

	internal const string m_tagAppDisplayData = "AppDisplayData";

	internal const string m_attrActivateOnDefault = "ActivateOnDefault";

	internal const string m_attrActivateOnSiteMaster = "ActivateOnSiteMaster";

	internal const string m_attrAlwaysForceInstall = "AlwaysForceInstall";

	internal const string m_attrAutoActivateInCentralAdmin = "AutoActivateInCentralAdmin";

	internal const string m_attrDefaultResourceFile = "DefaultResourceFile";

	internal const string m_attrDescription = "Description";

	internal const string m_attrFeatureId = "FeatureId";

	internal const string m_attrHidden = "Hidden";

	internal const string m_attrReceiverAssembly = "ReceiverAssembly";

	internal const string m_attrReceiverClass = "ReceiverClass";

	internal const string m_attrImageUrl = "ImageUrl";

	internal const string m_attrImageUrlAltText = "ImageUrlAltText";

	internal const string m_attrId = "Id";

	internal const string m_attrVisibilityFlight = "VisibilityFlight";

	internal const string m_attrKey = "Key";

	internal const string m_attrLocation = "Location";

	internal const string m_attrRequireResources = "RequireResources";

	internal const string m_attrScope = "Scope";

	internal const string m_attrSolutionId = "SolutionId";

	internal const string m_attrTitle = "Title";

	internal const string m_attrValue = "Value";

	internal const string m_attrVersion = "Version";

	internal const string m_attrUIVersion = "UIVersion";

	internal const string m_attrSkipForGhostedViews = "MayExcludeGhostedViews";

	internal const string m_attrExpFeatureToggle = "CustomActionsFlightId";

	internal const string s_attrAsyncActivationFlightId = "AsyncActivationFlightId";

	internal const string s_attrActivateOnSiteMasterOverride = "ActivateOnSiteMasterOverride";

	internal const string m_pathFeatureXml = "feature.xml";

	internal const string m_pathFeatures = "Features";

	internal const string m_pathTemplate = "Template";

	internal const int MinimumFeatureLocation = 12;

	internal const int MinimumCompatibilityLevel = 14;

	private const string s_pathResourcesBaseFileName = "Resources";

	private const string s_pathResourcesSubdir = "Resources";

	internal const string m_msgFeatureReceiverThrewException = "Feature receiver assembly '{0}', class '{1}', method '{2}' for feature '{3}' threw an exception: {4}";

	internal const string m_msgElementManifestSchemaException = "Schema validation failed for feature '{0}', element manifest '{1}': {2}";

	internal const string m_msgFailedToAddFeatureIdsToList = "Feature collection is null when adding feature IDs in element querying, web '{1}'. Skipping.";

	internal const string m_msgNoDefinitionSkipFeature = "Failed to determine definition for Feature with ID '{0}'.  Skipping this feature for element querying consideration.";

	internal const string m_msgFallbackFailedSkipFeature = "Failed to fallback to the definition of version '{0}' for Feature with ID '{1}'.  Skipping this feature for element querying consideration.";

	internal const string m_msgExceptionThrownSkipFeature = "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.";

	internal const string m_msgFeatureUpgrade = "Feature Upgrade: Upgrading Feature '{0}' (ID: '{1}').  ";

	private string m_upgradeAssemblyName;

	private string m_upgradeClassName;

	[Persisted]
	private string m_pathDefinition;

	private XmlNode m_xnGlobalDefinition;

	private XmlNamespaceManager m_nsmgr;

	[Persisted]
	private Guid m_guidSolutionId;

	private SPFeatureDefinitionContext m_featureDefinitionContext;

	private string m_directoryName;

	private string m_rootDirectory;

	private string m_setupFullPath;

	[Persisted]
	private Guid m_featid;

	[Persisted]
	private int m_compatibilityLevel;

	private List<SPElementManifest> m_lstmfstActivate;

	private SPFeatureUpgradeActionsDefinition m_upgradeActionsDefinition;

	private IList<SPFeatureUpgradeAction> m_upgradeActions;

	private bool? m_fShowInStorefront;

	private bool? m_fBatchable;

	private string m_nameAndIdString;

	private bool m_activationDependenciesSorted;

	private SPFeatureReceiver m_frcv;

	private SPFeaturePropertyCollection m_props;

	private SPFeatureDependencyCollection m_featdepcoll;

	private List<SPFeatureDependency> m_lstfeatDependenciesTransitiveClosure;

	private SPVolatileCache<string, SPElementDefinitionCollection> m_dictElementCollections = new SPVolatileCache<string, SPElementDefinitionCollection>();

	private SPVolatileCache<Type, bool> m_dictHasElement;

	private SPVolatileCache<int, bool> m_dictSupportsLanguage;

	private SPActivateFeatureOnSiteMaster? m_activateOnSiteMaster;

	internal static Guid ms_featidTeamCollab = new Guid("00BFEA71-4EA5-48D4-A4AD-7EA5C011ABE5");

	[SubsetCallableForceNewKeyword]
	public new string Name => base.Name;

	[SubsetCallableForceNewKeyword]
	public new Guid Id => m_featid;

	public override string DisplayName
	{
		get
		{
			int length = m_pathDefinition.LastIndexOf('\\');
			return m_pathDefinition.Substring(0, length);
		}
	}

	public Guid SolutionId => m_guidSolutionId;

	public int CompatibilityLevel => m_compatibilityLevel;

	public string ReceiverAssembly
	{
		get
		{
			EnsureGlobalDefinition();
			return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(m_xnGlobalDefinition, "ReceiverAssembly");
		}
	}

	public string ReceiverClass
	{
		get
		{
			EnsureGlobalDefinition();
			return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(m_xnGlobalDefinition, "ReceiverClass");
		}
	}

	internal string ExpFeatureToggle
	{
		get
		{
			EnsureGlobalDefinition();
			return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(m_xnGlobalDefinition, "CustomActionsFlightId");
		}
	}

	internal bool ExpFeatureFlightOn
	{
		get
		{
			if (!string.IsNullOrEmpty(ExpFeatureToggle))
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, (ExpFeatureId)Enum.Parse(typeof(ExpFeatureId), ExpFeatureToggle));
			}
			return true;
		}
	}

	internal string AsyncActivationFlightId
	{
		get
		{
			EnsureGlobalDefinition();
			return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(m_xnGlobalDefinition, "AsyncActivationFlightId");
		}
	}

	internal bool AsyncActivationFlightOn
	{
		get
		{
			if (!string.IsNullOrEmpty(AsyncActivationFlightId))
			{
				try
				{
					return VariantConfiguration.IsGlobalExpFeatureToggleEnabled((ExpFeatureId)Enum.Parse(typeof(ExpFeatureId), AsyncActivationFlightId));
				}
				catch
				{
					ULS.SendTraceTag(17846359u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Flight Definition {0} is not Found in the Farm", AsyncActivationFlightId);
					return false;
				}
			}
			return true;
		}
	}

	internal SPActivateFeatureOnSiteMaster ActivateOnSiteMasterOverride
	{
		get
		{
			try
			{
				EnsureGlobalDefinition();
				string value = Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(m_xnGlobalDefinition, "ActivateOnSiteMasterOverride");
				if (!string.IsNullOrEmpty(value))
				{
					return (SPActivateFeatureOnSiteMaster)Enum.Parse(typeof(SPActivateFeatureOnSiteMaster), value, ignoreCase: true);
				}
			}
			catch
			{
				ULS.SendTraceTag(18384389u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Failed to retrieve  ActivateOnSiteMasterOverride Setting for feature {0} [{1}]", DisplayName, m_featid.ToString());
			}
			return ActivateOnSiteMaster;
		}
	}

	public string UIVersion
	{
		get
		{
			EnsureGlobalDefinition();
			return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(m_xnGlobalDefinition, "UIVersion");
		}
	}

	public string UpgradeReceiverAssembly
	{
		get
		{
			EnsureUpgradeActionsDefinition();
			if (m_upgradeAssemblyName == null)
			{
				m_upgradeAssemblyName = m_upgradeActionsDefinition.ReceiverAssembly;
			}
			return m_upgradeAssemblyName;
		}
	}

	public string UpgradeReceiverClass
	{
		get
		{
			EnsureUpgradeActionsDefinition();
			if (m_upgradeClassName == null)
			{
				m_upgradeClassName = m_upgradeActionsDefinition.ReceiverClass;
			}
			return m_upgradeClassName;
		}
	}

	[SubsetCallableForceNewKeyword]
	public new SPFeaturePropertyCollection Properties
	{
		get
		{
			if (m_props == null)
			{
				EnsureGlobalDefinition();
				SPFeaturePropertyCollection sPFeaturePropertyCollection = new SPFeaturePropertyCollection(null);
				string xpath = "*[name()='Properties']";
				XmlNode xmlNode = m_xnGlobalDefinition.SelectSingleNode(xpath);
				if (xmlNode != null)
				{
					sPFeaturePropertyCollection.BuildPropertyCollectionFromXmlNode(xmlNode);
				}
				m_props = sPFeaturePropertyCollection;
			}
			return m_props;
		}
	}

	[SubsetCallableForceNewKeyword]
	public new Version Version
	{
		get
		{
			EnsureGlobalDefinition();
			XmlAttributeCollection attributes = m_xnGlobalDefinition.Attributes;
			return Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion(attributes["Version"]?.Value);
		}
	}

	public SPFeatureScope Scope
	{
		get
		{
			EnsureGlobalDefinition();
			XmlAttributeCollection attributes = m_xnGlobalDefinition.Attributes;
			XmlAttribute xmlAttribute = attributes["Scope"];
			if (xmlAttribute == null)
			{
				throw new ArgumentException(SPResource.GetString("RequiredFeatureAttribute", "Scope", m_xnGlobalDefinition.Name, m_featid.ToString()));
			}
			return SPFeature.StringToScope(xmlAttribute.Value);
		}
	}

	internal string VisibilityFlight
	{
		get
		{
			EnsureGlobalDefinition();
			return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(m_xnGlobalDefinition, "VisibilityFlight");
		}
	}

	internal string LocalizedScope => GetLocalizedScope(Scope);

	public bool AutoActivateInCentralAdmin
	{
		get
		{
			EnsureGlobalDefinition();
			return Microsoft.SharePoint.Utilities.SPUtility.XmlIsAttrTrue(m_xnGlobalDefinition, "AutoActivateInCentralAdmin");
		}
	}

	public bool ActivateOnDefault
	{
		get
		{
			EnsureGlobalDefinition();
			return !Microsoft.SharePoint.Utilities.SPUtility.XmlIsAttrFalse(m_xnGlobalDefinition, "ActivateOnDefault");
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public SPActivateFeatureOnSiteMaster ActivateOnSiteMaster
	{
		get
		{
			EnsureGlobalDefinition();
			if (Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(m_xnGlobalDefinition, "ActivateOnSiteMaster") == null)
			{
				return (SPActivateFeatureOnSiteMaster)Enum.Parse(typeof(SPActivateFeatureOnSiteMaster), SPWebService.ContentService.DefaultActivateOnSiteMasterValue.ToString(), ignoreCase: true);
			}
			string value = Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(m_xnGlobalDefinition, "ActivateOnSiteMaster");
			return (SPActivateFeatureOnSiteMaster)Enum.Parse(typeof(SPActivateFeatureOnSiteMaster), value, ignoreCase: true);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public string RootDirectory
	{
		get
		{
			if (m_rootDirectory == null)
			{
				m_rootDirectory = SPFeatureDefinitionContext.GetRootDirectoryFullPath(this);
			}
			return m_rootDirectory;
		}
	}

	public bool Hidden
	{
		get
		{
			EnsureGlobalDefinition();
			return Microsoft.SharePoint.Utilities.SPUtility.XmlIsAttrTrue(m_xnGlobalDefinition, "Hidden");
		}
	}

	public SPFeatureDependencyCollection ActivationDependencies
	{
		get
		{
			if (m_featdepcoll == null)
			{
				EnsureGlobalDefinition();
				string xpath = WssPrefix + "ActivationDependencies/" + WssPrefix + "ActivationDependency";
				XmlNamespaceManager namespaceManager = NamespaceManager;
				XmlNodeList xnlDependencies = m_xnGlobalDefinition.SelectNodes(xpath, namespaceManager);
				SPFeatureDependencyCollection featdepcoll = new SPFeatureDependencyCollection(this, xnlDependencies);
				m_featdepcoll = featdepcoll;
			}
			return m_featdepcoll;
		}
	}

	public bool AlwaysForceInstall
	{
		get
		{
			EnsureGlobalDefinition();
			return Microsoft.SharePoint.Utilities.SPUtility.XmlIsAttrTrue(m_xnGlobalDefinition, "AlwaysForceInstall");
		}
	}

	public bool RequireResources
	{
		get
		{
			EnsureGlobalDefinition();
			return Microsoft.SharePoint.Utilities.SPUtility.XmlIsAttrTrue(m_xnGlobalDefinition, "RequireResources");
		}
	}

	public string DefaultResourceFile
	{
		get
		{
			EnsureGlobalDefinition();
			return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(m_xnGlobalDefinition, "DefaultResourceFile");
		}
	}

	internal bool ShowInStoreFront
	{
		get
		{
			if (!m_fShowInStorefront.HasValue)
			{
				m_fShowInStorefront = GetAppDisplayDataDefinition(null) != null;
			}
			return m_fShowInStorefront.Value;
		}
	}

	internal string ManifestPath => m_pathDefinition;

	internal Guid FeatureId => m_featid;

	internal SPFeatureDefinitionContext SPFeatureDefinitionContext
	{
		get
		{
			if (m_featureDefinitionContext == null)
			{
				m_featureDefinitionContext = new SPFarmFeatureDefinitionContext();
			}
			return m_featureDefinitionContext;
		}
	}

	internal IList<SPFeatureUpgradeAction> UpgradeActions
	{
		get
		{
			EnsureUpgradeActionsList(fForce: true);
			return m_upgradeActions;
		}
	}

	internal SPFeatureReceiver ReceiverObject
	{
		get
		{
			if (m_frcv == null)
			{
				Assembly assembly = null;
				Type type = null;
				try
				{
					assembly = SPFeatureReceiver.LoadAssembly(ReceiverAssembly);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943219322u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", SPResource.GetString("FeatureLoadAssemblyFailed", ReceiverAssembly, DisplayName, m_featid.ToString()) + ": " + ex.ToString());
				}
				if (null == assembly)
				{
					int num = m_compatibilityLevel;
					if (m_compatibilityLevel == 15)
					{
						num = 16;
					}
					string oldValue = string.Format(CultureInfo.InvariantCulture, "{0}.0.0.0", new object[1] { num });
					string newValue = string.Format(CultureInfo.InvariantCulture, "{0}.0.0.0", new object[1] { (14 == m_compatibilityLevel) ? 16 : 14 });
					string text = ReceiverAssembly.Replace(oldValue, newValue);
					ULS.SendTraceTag(591523u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Trying to load assembly {0} for feature {1} [{2}] as fallback", text, DisplayName, m_featid.ToString());
					try
					{
						assembly = Assembly.Load(text);
					}
					catch (Exception ex2)
					{
						throw new ArgumentException(SPResource.GetString("FeatureLoadAssemblyFailed", text, DisplayName, m_featid.ToString()) + ": " + ex2.ToString());
					}
				}
				try
				{
					type = assembly.GetType(ReceiverClass);
					object obj = Activator.CreateInstance(type);
					m_frcv = (SPFeatureReceiver)obj;
				}
				catch (Exception ex3)
				{
					throw new InvalidOperationException(SPResource.GetString("FeatureCreateReceiverFailed", ReceiverAssembly, ReceiverClass, DisplayName, m_featid.ToString()) + ": " + ex3.ToString());
				}
			}
			return m_frcv;
		}
	}

	internal string NameAndIdString
	{
		get
		{
			if (m_nameAndIdString == null)
			{
				m_nameAndIdString = string.Format(CultureInfo.InvariantCulture, "Feature '{0}' (Id: {1}/'{2}')", new object[3] { DisplayName, CompatibilityLevel, Id });
			}
			return m_nameAndIdString;
		}
	}

	internal string SetupFullPath
	{
		get
		{
			if (m_setupFullPath == null)
			{
				m_setupFullPath = SPFeatureDefinitionContext.GetSetupFullPath(this);
			}
			return m_setupFullPath;
		}
	}

	internal bool ForceUnghost => SPFeatureDefinitionContext.ForceUnghost;

	internal SPFeatureDefinitionScope FeatureDefinitionScope => SPFeatureDefinitionContext.FeatureDefinitionScope;

	internal static string FarmFeaturesRoot => GetFarmFeaturesRoot(15);

	internal bool IsAdminScoped
	{
		get
		{
			SPFeatureScope scope = Scope;
			if (scope != SPFeatureScope.WebApplication)
			{
				return scope == SPFeatureScope.Farm;
			}
			return true;
		}
	}

	internal bool Batchable
	{
		get
		{
			if (!m_fBatchable.HasValue)
			{
				m_fBatchable = (ReceiverAssembly == null || ReceiverClass == null) && !HasElementType(typeof(SPFieldElement)) && !HasElementType(typeof(SPContentTypeElement)) && !HasElementType(typeof(SPListInstanceElement)) && !HasElementType(typeof(SPContentTypeBindingElement)) && !HasElementType(typeof(SPEventElement)) && !HasElementType(typeof(SPModuleElement)) && !HasElementType(typeof(SPDocumentConverterElement)) && !HasElementType(typeof(SPWorkflowAssociationElement)) && !HasElementType(typeof(SPPropertyBagElement));
				if (HasElementType(typeof(SPCustomActionElement)) && FeatureDefinitionScope != SPFeatureDefinitionScope.Farm)
				{
					m_fBatchable = false;
				}
			}
			return m_fBatchable.Value;
		}
	}

	internal XmlNamespaceManager NamespaceManager
	{
		get
		{
			if (m_nsmgr == null)
			{
				m_nsmgr = CreateNamespaceManager();
			}
			return m_nsmgr;
		}
	}

	internal static string WssPrefix => "wss:";

	internal bool HasActivations
	{
		get
		{
			if (FeatureDefinitionScope != SPFeatureDefinitionScope.Farm)
			{
				throw new InvalidOperationException();
			}
			bool flag = false;
			if (Scope == SPFeatureScope.Farm)
			{
				SPWebService value = base.Parent.Farm.Services.GetValue<SPWebService>(SPConstants.DefaultLocalObjectName);
				if (value.Features[Id] != null)
				{
					flag = true;
				}
			}
			else if (Scope == SPFeatureScope.WebApplication || Scope == SPFeatureScope.Site || Scope == SPFeatureScope.Web)
			{
				foreach (SPService service in base.Parent.Farm.Services)
				{
					SPWebService sPWebService = service as SPWebService;
					if (!(sPWebService != null))
					{
						continue;
					}
					foreach (SPWebApplication webApplication in sPWebService.WebApplications)
					{
						if (Scope == SPFeatureScope.WebApplication)
						{
							SPFeature feature = webApplication.Features.GetFeature(Id);
							if (feature != null)
							{
								flag = true;
							}
							continue;
						}
						foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
						{
							SqlSession sqlSession = contentDatabase.SqlSession;
							using SPSqlCommand sPSqlCommand = new SPSqlCommand();
							sPSqlCommand.SetQuery("SELECT TOP 1 SiteId, WebId FROM Features where FeatureId='" + Id.ToString() + "'");
							using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
							flag = flag || sqlDataReader.HasRows;
						}
					}
				}
			}
			return flag;
		}
	}

	internal string DirectoryName
	{
		get
		{
			if (m_directoryName == null)
			{
				m_directoryName = Path.GetDirectoryName(ManifestPath);
			}
			return m_directoryName;
		}
	}

	internal int Hash
	{
		get
		{
			if (Version != null)
			{
				return Version.GetHashCode() ^ Id.GetHashCode();
			}
			return Id.GetHashCode();
		}
	}

	internal SPActivateFeatureOnSiteMaster GetActivateOnSiteMasterOverride(SPSite site, SPWeb web)
	{
		try
		{
			EnsureGlobalDefinition();
			string value = Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(m_xnGlobalDefinition, "ActivateOnSiteMasterOverride");
			if (!string.IsNullOrEmpty(value))
			{
				return (SPActivateFeatureOnSiteMaster)Enum.Parse(typeof(SPActivateFeatureOnSiteMaster), value, ignoreCase: true);
			}
		}
		catch
		{
			ULS.SendTraceTag(20230405u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "GetActivateOnSiteMasterOverride: Failed to retrieve  ActivateOnSiteMasterOverride Setting for feature {0} [{1}]", DisplayName, m_featid.ToString());
		}
		return GetActivateOnSiteMasterRecursive(site, web);
	}

	internal static string GetLocalizedScope(SPFeatureScope scope)
	{
		return scope switch
		{
			SPFeatureScope.Farm => SPResource.GetString("FarmScopeFeature"), 
			SPFeatureScope.Web => SPResource.GetString("WebScopeFeature"), 
			SPFeatureScope.Site => SPResource.GetString("SiteScopeFeature"), 
			SPFeatureScope.WebApplication => SPResource.GetString("WebApplicationScopeFeature"), 
			_ => SPResource.GetString("InvalidScopeFeature"), 
		};
	}

	public string GetImageUrl(CultureInfo culture)
	{
		XmlNode xmlDefinition = GetXmlDefinition(culture);
		XmlAttributeCollection attributes = xmlDefinition.Attributes;
		return attributes["ImageUrl"]?.Value;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public Stream GetFile(string featureRelativePath)
	{
		if (string.IsNullOrEmpty(featureRelativePath))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1647600185u, ULSCat.msoulscat_WSS_General, "featureRelativePath", typeof(ArgumentNullException));
		}
		return SPFeatureDefinitionContext.LoadFileAsStream(this, featureRelativePath);
	}

	internal string GetImageUrlWithDefault(CultureInfo ci)
	{
		string text = GetImageUrl(ci);
		if (string.IsNullOrEmpty(text))
		{
			text = GetImageUrlDefault();
		}
		return text;
	}

	internal static string GetImageUrlDefault()
	{
		return "GenericFeature.gif";
	}

	public string GetImageAltText(CultureInfo culture)
	{
		XmlNode xmlDefinition = GetXmlDefinition(culture);
		XmlAttributeCollection attributes = xmlDefinition.Attributes;
		XmlAttribute xmlAttribute = attributes["ImageUrlAltText"];
		if (xmlAttribute == null)
		{
			return string.Empty;
		}
		return xmlAttribute.Value;
	}

	public string GetTitle(CultureInfo culture)
	{
		XmlNode xmlDefinition = GetXmlDefinition(culture);
		XmlAttributeCollection attributes = xmlDefinition.Attributes;
		return attributes["Title"]?.Value;
	}

	internal string GetTitleWithDefault(CultureInfo ci)
	{
		string text = GetTitle(ci);
		if (string.IsNullOrEmpty(text))
		{
			text = SPResource.GetString("UntitledFeature");
		}
		return text;
	}

	public string GetDescription(CultureInfo culture)
	{
		XmlNode xmlDefinition = GetXmlDefinition(culture);
		XmlAttributeCollection attributes = xmlDefinition.Attributes;
		return attributes["Description"]?.Value;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public XmlNode GetXmlDefinition(CultureInfo culture)
	{
		XmlDocument xmlDocument = SPFeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(this, "feature.xml", culture);
		XmlNode result = null;
		if (xmlDocument != null)
		{
			result = xmlDocument.DocumentElement;
		}
		return result;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPElementDefinitionCollection GetElementDefinitions(CultureInfo ciElements)
	{
		EnsureElementManifestList();
		return GetCachedElementDefinitions(ciElements, m_lstmfstActivate, null);
	}

	internal SPElementDefinitionCollection GetCachedElementDefinitions(CultureInfo ciElements, IList<SPElementManifest> lstmfst, string hashKeySuffix)
	{
		SPElementDefinitionCollection sPElementDefinitionCollection = null;
		int num = 0;
		if (ciElements != null && ciElements != CultureInfo.InvariantCulture)
		{
			num = ciElements.LCID;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[2]
		{
			m_compatibilityLevel.ToString(CultureInfo.InvariantCulture),
			num.ToString(CultureInfo.InvariantCulture)
		});
		if (!string.IsNullOrEmpty(hashKeySuffix))
		{
			text = text + "_" + hashKeySuffix;
		}
		sPElementDefinitionCollection = m_dictElementCollections[text];
		if (sPElementDefinitionCollection == null)
		{
			sPElementDefinitionCollection = new SPElementDefinitionCollection(this, ciElements);
			AddElementDefinitionsToCollection(ciElements, sPElementDefinitionCollection, lstmfst);
			m_dictElementCollections[text] = sPElementDefinitionCollection;
		}
		return sPElementDefinitionCollection;
	}

	public bool SupportsLanguage(CultureInfo culture)
	{
		if (!RequireResources)
		{
			return true;
		}
		if (culture == null)
		{
			return false;
		}
		if (m_dictSupportsLanguage == null)
		{
			SPVolatileCache<int, bool> dictSupportsLanguage = new SPVolatileCache<int, bool>("Feature Required Resources Cache");
			m_dictSupportsLanguage = dictSupportsLanguage;
		}
		int lCID = culture.LCID;
		bool flag = false;
		if (m_dictSupportsLanguage.ContainsKey(lCID))
		{
			flag = m_dictSupportsLanguage[lCID];
		}
		else
		{
			flag = SPFeatureDefinitionContext.SupportsLanguage(this, culture);
			m_dictSupportsLanguage[lCID] = flag;
		}
		return flag;
	}

	internal SPAppDisplayData GetAppDisplayData(CultureInfo cultureInfo)
	{
		if (cultureInfo == null)
		{
			throw new ArgumentNullException("cultureInfo");
		}
		XmlNode appDisplayDataDefinition = GetAppDisplayDataDefinition(cultureInfo);
		return new SPAppDisplayData(appDisplayDataDefinition);
	}

	public SPFeatureDefinition()
	{
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public override void Delete()
	{
		base.Delete();
		if (FeatureDefinitionScope == SPFeatureDefinitionScope.Farm)
		{
			SPXmlDocCacheRefreshSentinel.FlushAllCachesInFarm(base.Farm);
		}
		SPAdministratorActionProvider.LogAdministratorAction("Administration.Feature.Remove", DisplayName, null);
	}

	private List<SPFeatureDependency> TransitiveClosureActivationDependencies(SPSite site, SPWeb web, bool throwOnMissingDef)
	{
		if (m_lstfeatDependenciesTransitiveClosure == null)
		{
			List<SPFeatureDependency> list = new List<SPFeatureDependency>();
			foreach (SPFeatureDependency activationDependency in ActivationDependencies)
			{
				SPFeatureDefinition definition = GetDefinition(activationDependency.FeatureId, site, web);
				if (definition != null)
				{
					list.Add(activationDependency);
					foreach (SPFeatureDependency item in definition.TransitiveClosureActivationDependencies(site, web, throwOnMissingDef))
					{
						list.Add(item);
					}
				}
				else if (throwOnMissingDef)
				{
					throw new ArgumentException(SPResource.GetString("FeatureActivationDependencyNotInstalled", activationDependency.FeatureId, DisplayName, Id));
				}
			}
			m_lstfeatDependenciesTransitiveClosure = list;
		}
		return m_lstfeatDependenciesTransitiveClosure;
	}

	private IList<SPFeatureDependency> UniqueSortedActivationDepedencies(SPSite site, SPWeb web, bool throwOnMissingDef)
	{
		List<SPFeatureDependency> list = TransitiveClosureActivationDependencies(site, web, throwOnMissingDef);
		if (!m_activationDependenciesSorted)
		{
			if (list.Count > 1)
			{
				ActivationDependencyComparerUsingDep activationDependencyComparerUsingDep = new ActivationDependencyComparerUsingDep(site, web);
				IComparer<SPFeatureDependency> comparer = activationDependencyComparerUsingDep;
				list.Sort(comparer);
				IDictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
				List<int> list2 = null;
				int num = 0;
				foreach (SPFeatureDependency item in list)
				{
					if (dictionary.ContainsKey(item.FeatureId))
					{
						if (list2 == null)
						{
							list2 = new List<int>(2);
						}
						list2.Add(num);
					}
					else
					{
						dictionary[item.FeatureId] = true;
					}
					num++;
				}
				if (list2 != null)
				{
					list2.Reverse();
					foreach (int item2 in list2)
					{
						list.RemoveAt(item2);
					}
				}
			}
			m_activationDependenciesSorted = true;
		}
		return list;
	}

	internal static SPFeatureDefinition GetDefinition(Guid featureId, SPFeatureDefinitionScope featdefScope, SPSite site, SPWeb web)
	{
		int compatibilityLevel = site?.CompatibilityLevel ?? ((web == null || web.Site == null) ? 15 : web.Site.CompatibilityLevel);
		return GetDefinition(featureId, featdefScope, site, web, compatibilityLevel);
	}

	internal static SPFeatureDefinition GetDefinition(Guid featureId, SPFeatureDefinitionScope featdefScope, SPSite site, SPWeb web, int compatibilityLevel)
	{
		if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		SPFeatureDefinition result = null;
		switch (featdefScope)
		{
		case SPFeatureDefinitionScope.Site:
			if (site != null || web != null)
			{
				if (site == null)
				{
					site = web.Site;
				}
				result = site.FeatureDefinitions[featureId, site.CompatibilityLevel];
			}
			break;
		case SPFeatureDefinitionScope.Web:
			if (web != null)
			{
				result = web.FeatureDefinitions[featureId];
			}
			break;
		case SPFeatureDefinitionScope.Farm:
			result = SPFarm.Local.FeatureDefinitions[featureId, compatibilityLevel];
			break;
		default:
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1668232559u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "featdefScope", typeof(ArgumentException));
			break;
		case SPFeatureDefinitionScope.None:
			break;
		}
		return result;
	}

	internal static SPFeatureDefinition GetDefinition(Guid featureId, SPSite site, SPWeb web)
	{
		int compatibilityLevel = site?.CompatibilityLevel ?? ((web == null || web.Site == null) ? 15 : web.Site.CompatibilityLevel);
		return GetDefinition(featureId, site, web, compatibilityLevel);
	}

	internal static SPFeatureDefinition GetDefinition(Guid featureId, SPSite site, SPWeb web, int compatibilityLevel)
	{
		SPFeatureDefinition sPFeatureDefinition = null;
		SPFeature sPFeature = null;
		if (web != null)
		{
			site = web.Site;
			sPFeature = web.Features[featureId];
		}
		if (sPFeature == null && site != null)
		{
			sPFeature = site.Features[featureId];
		}
		if (sPFeature != null)
		{
			return sPFeature.Definition;
		}
		SPFeatureDefinitionScope featdefScope = DetermineFeatureDefinitionScopeToActivateFeature(featureId, site, web, compatibilityLevel);
		return GetDefinition(featureId, featdefScope, site, web, compatibilityLevel);
	}

	internal static SPFeatureDefinitionScope DetermineFeatureDefinitionScopeToActivateFeature(Guid featureId, SPSite site, SPWeb web)
	{
		int compatibilityLevel = site?.CompatibilityLevel ?? ((web == null || web.Site == null) ? 15 : web.Site.CompatibilityLevel);
		return DetermineFeatureDefinitionScopeToActivateFeature(featureId, site, web, compatibilityLevel);
	}

	internal static SPFeatureDefinitionScope DetermineFeatureDefinitionScopeToActivateFeature(Guid featureId, SPSite site, SPWeb web, int compatibilityLevel)
	{
		if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		SPFeatureDefinitionScope result = SPFeatureDefinitionScope.None;
		if (null != SPFarm.Local.FeatureDefinitions[featureId, compatibilityLevel])
		{
			result = SPFeatureDefinitionScope.Farm;
		}
		else if (web != null && null != web.FeatureDefinitions[featureId, web.Site.CompatibilityLevel])
		{
			result = SPFeatureDefinitionScope.Web;
		}
		else if (site != null && null != site.FeatureDefinitions[featureId, site.CompatibilityLevel])
		{
			result = SPFeatureDefinitionScope.Site;
		}
		return result;
	}

	internal void SetIdFromXml(XmlNode xnFeature)
	{
		GetFeatureIdAndScope(m_pathDefinition, m_compatibilityLevel, xnFeature, out var featid, out var _);
		m_featid = featid;
	}

	internal bool HasElementType(Type typeElementOfInterest)
	{
		bool flag = false;
		if (m_dictHasElement == null)
		{
			SPVolatileCache<Type, bool> dictHasElement = ConstructHasElementDict();
			m_dictHasElement = dictHasElement;
		}
		return m_dictHasElement[typeElementOfInterest];
	}

	internal SPFeatureDefinition(SPPersistedObject objParent, string pathFeatureDefinition, int compatibilityLevel, Guid guidSolutionId, SPFeatureDefinitionContext featureDefinitionContext)
		: base("", objParent)
	{
		if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		m_featureDefinitionContext = featureDefinitionContext;
		m_compatibilityLevel = compatibilityLevel;
		m_guidSolutionId = guidSolutionId;
		ValidatePath(pathFeatureDefinition);
		m_pathDefinition = pathFeatureDefinition;
		EnsureGlobalDefinition();
		base.Name = BuildFeatureDefintionName(m_featid, m_compatibilityLevel);
	}

	internal static string BuildFeatureDefintionName(Guid featId, int compatibilityLevel)
	{
		if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		return "FeatureDefinition/" + compatibilityLevel + "/" + featId;
	}

	internal void Install()
	{
		Install(null, null);
	}

	internal void Install(SPSite site, string solutionHash)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "Feature Installation: Installing Feature '{0}' (ID: '{1}') into the farm.", new object[2] { DisplayName, m_featid });
		ULS.SendTraceTag(946108784u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Id", Convert.ToString(Id));
		Dictionary<string, string> dictionary2 = dictionary;
		if (site != null)
		{
			dictionary2["Site"] = site.Url;
		}
		SPAdministratorActionProvider.LogAdministratorAction("Administration.Feature.Install", DisplayName, dictionary2);
		using (new SPMonitoredScope(text, TraceSeverity.High, new SPExecutionTimeCounter(60000u), new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			DoInstallationCallout(site, solutionHash, fInstall: true);
		}
		if (AutoActivateInCentralAdmin)
		{
			SPUpgradeSession sPUpgradeSession = SPManager.FindActiveFarmUpgradeSession();
			if (sPUpgradeSession == null || !sPUpgradeSession.MajorVersionUpgrade)
			{
				ActivateInCentralAdmin();
			}
		}
	}

	internal void Uninstall()
	{
		Uninstall(null);
	}

	internal void Uninstall(SPSite site)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "Feature Uninstallation: Uninstalling Feature '{0}' (ID: '{1}') from the farm.", new object[2] { DisplayName, m_featid });
		ULS.SendTraceTag(946108786u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
		if (FeatureDefinitionScope != SPFeatureDefinitionScope.Web)
		{
			if (FeatureDefinitionScope == SPFeatureDefinitionScope.Site && site == null)
			{
				throw new ArgumentNullException("site");
			}
			string solutionHash = string.Empty;
			if (FeatureDefinitionScope == SPFeatureDefinitionScope.Site)
			{
				solutionHash = site.Solutions[SolutionId].Signature;
			}
			using (new SPMonitoredScope(text, TraceSeverity.High, new SPExecutionTimeCounter(60000u), new SPSqlQueryCounter(), new SPRequestUsageCounter()))
			{
				DoInstallationCallout(site, solutionHash, fInstall: false);
			}
			SPFeatureDefinitionContext.Invalidate(this, "feature.xml", CultureInfo.InvariantCulture);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("FeatureDefinitionScope", Convert.ToString(Scope));
			dictionary.Add("IsAdminScoped", Convert.ToString(IsAdminScoped));
			Dictionary<string, string> details = dictionary;
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Feature.Uninstall", DisplayName, details);
		}
	}

	internal IEnumerable<Exception> Upgrade(SPFeature feature, SPWebService webService, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
		SPLog instance = SPLog.GetInstance(GetType());
		if (!ExpFeatureFlightOn)
		{
			instance.VerboseTag(4490323u, string.Format(CultureInfo.InvariantCulture, "Skipping upgrade of feature [{0}] when flight {1} is off, {2}", new object[3] { NameAndIdString, ExpFeatureToggle, feature.ScopeAndLocationString }));
			return null;
		}
		if (feature.Version >= Version)
		{
			try
			{
				if (instance != null && instance.ShouldLog(LogLevel.Verbose))
				{
					instance.VerboseTag(2474014u, string.Format(CultureInfo.InvariantCulture, "Skipping upgrade of feature [{0}] with instance version {1} >= {2} definition version {3}", NameAndIdString, feature.Version.ToString(), Version.ToString(), feature.ScopeAndLocationString));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(800338u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing skip of feature upgrade: {0}.", ex.ToString());
			}
			return null;
		}
		using (SPMonitoredScope sPMonitoredScope = new SPMonitoredScope(NameAndIdString, 120000u, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			try
			{
				if (instance != null && instance.ShouldLog(LogLevel.Info))
				{
					instance.InfoTag(2474015u, string.Format(CultureInfo.InvariantCulture, "Beginning upgrade for [{0}] with instance version {1} < {2} definition version {3}", NameAndIdString, feature.Version.ToString(), Version.ToString(), feature.ScopeAndLocationString));
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(800339u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing beginning of feature upgrade: {0}.", ex2.ToString());
			}
			GetWebSiteAppService(web, site, webApp, webService, out web, out site, out webApp, out webService);
			try
			{
				try
				{
					if (instance != null && instance.ShouldLog(LogLevel.Debug))
					{
						instance.DebugTag(2474016u, string.Format(CultureInfo.InvariantCulture, "Beginning feature activation dependency checks for feature [{0}] {1}", new object[2] { NameAndIdString, feature.ScopeAndLocationString }));
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(899295u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing beginning of feature upgrade activation dependency checks: {0}.", ex3.ToString());
				}
				IList<SPFeatureDependency> list = UniqueSortedActivationDepedencies(site, web, throwOnMissingDef: true);
				if (list.Count > 0)
				{
					foreach (SPFeatureDependency item in list)
					{
						SPFeatureDefinition definition = GetDefinition(item.FeatureId, site, web);
						try
						{
							if (instance != null && instance.ShouldLog(LogLevel.Verbose))
							{
								instance.VerboseTag(2474017u, string.Format(CultureInfo.InvariantCulture, "Beginning feature activation dependency check of feature dependency {0} for feature [{1}] {2}", new object[3] { definition.NameAndIdString, NameAndIdString, feature.ScopeAndLocationString }));
							}
						}
						catch (Exception ex4)
						{
							ULS.SendTraceTag(899296u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing beginning of individual feature upgrade activation dependency checks: {0}.", ex4.ToString());
						}
						if (definition.Hidden && definition.ActivationDependencies.Count != 0)
						{
							SPException e = new SPException(SPResource.GetString("FeatureHiddenDependencyHasDependencies", definition.DisplayName, definition.Id, DisplayName, Id));
							feature.HandleUpgradeException(e, continueUpgrade: true, markAsUpgraded: true, fForce);
						}
						if (definition.Scope > Scope)
						{
							SPException e2 = new SPException(SPResource.GetString("FeatureActivationDependencyNotUpScope", definition.DisplayName, definition.Id, DisplayName, Id, definition.Scope.ToString(), Scope.ToString()));
							feature.HandleUpgradeException(e2, continueUpgrade: true, markAsUpgraded: true, fForce);
						}
						SPFeatureCollection features = GetFeatures(definition.Scope, web, site, webApp, webService);
						SPFeature sPFeature = features[definition.Id];
						if (sPFeature == null)
						{
							try
							{
								if (instance != null && instance.ShouldLog(LogLevel.Verbose))
								{
									instance.VerboseTag(2474018u, string.Format(CultureInfo.InvariantCulture, "Feature dependency {0} not currently activated for feature [{1}] {2}", new object[3] { definition.NameAndIdString, NameAndIdString, feature.ScopeAndLocationString }));
								}
							}
							catch (Exception ex5)
							{
								ULS.SendTraceTag(899297u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing non-activated feature dependency: {0}.", ex5.ToString());
							}
							if (definition.Hidden)
							{
								if (definition.Version < item.MinimumVersion)
								{
									SPException e3 = new SPException(SPResource.GetString("FeatureDependencyInsufficentVersion", definition.DisplayName, definition.Id, DisplayName, Id, definition.Version, item.MinimumVersion));
									feature.HandleUpgradeException(e3, continueUpgrade: false, markAsUpgraded: false, fForce);
								}
								try
								{
									if (instance != null && instance.ShouldLog(LogLevel.Verbose))
									{
										instance.VerboseTag(2474019u, string.Format(CultureInfo.InvariantCulture, "Activating feature dependency {0} for feature [{1}] {2}", new object[3] { definition.NameAndIdString, NameAndIdString, feature.ScopeAndLocationString }));
									}
								}
								catch (Exception ex6)
								{
									ULS.SendTraceTag(899298u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing activation feature dependency: {0}.", ex6.ToString());
								}
								try
								{
									features.AddInternal(definition, null, null, SPFeatureActivateFlags.Activate, fForce, fMarkOnly: false);
								}
								catch (Exception ex7)
								{
									string output = string.Format(CultureInfo.InvariantCulture, "Feature Upgrade: Hidden activation dependency {0} could not be activated.  Exception: {1}.", new object[2] { definition.NameAndIdString, ex7.Message });
									try
									{
										if (instance != null && instance.ShouldLog(LogLevel.Warning))
										{
											instance.WarningTag(2474048u, output);
										}
									}
									catch (Exception ex8)
									{
										ULS.SendTraceTag(899299u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing error activating hidden feature dependency: {0}.", ex8.ToString());
									}
									ULS.SendTraceTag(1731225464u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, output);
									feature.HandleUpgradeException(ex7, continueUpgrade: true, markAsUpgraded: false, fForce);
								}
							}
							else
							{
								SPException e4 = new SPFeatureDependencyNotActivatedException(SPResource.GetString("FeatureActivationDependencyNotPresent", definition.DisplayName, definition.Id, DisplayName, Id));
								feature.HandleUpgradeException(e4, continueUpgrade: true, markAsUpgraded: true, fForce);
							}
						}
						else
						{
							try
							{
								if (instance != null && instance.ShouldLog(LogLevel.Verbose))
								{
									instance.VerboseTag(2474049u, string.Format(CultureInfo.InvariantCulture, "Found feature activation dependency [{0}] {1} with instance version {2} vs. definition version {3} and minimum dependency version {4} for feature [{5}] {6}", definition.NameAndIdString, sPFeature.ScopeAndLocationString, sPFeature.Version.ToString(), definition.Version.ToString(), item.MinimumVersion.ToString(), NameAndIdString, feature.ScopeAndLocationString));
								}
							}
							catch (Exception ex9)
							{
								ULS.SendTraceTag(901120u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing feature activation dependency version check: {0}.", ex9.ToString());
							}
							if (sPFeature.Version < item.MinimumVersion)
							{
								if (definition.Version < item.MinimumVersion)
								{
									SPException e5 = new SPException(SPResource.GetString("FeatureDependencyInsufficentVersion", definition.DisplayName, definition.Id, DisplayName, Id, definition.Version, item.MinimumVersion));
									feature.HandleUpgradeException(e5, continueUpgrade: false, markAsUpgraded: false, fForce);
								}
								try
								{
									if (definition.Version > sPFeature.Version)
									{
										definition.UpgradeCore(sPFeature, webApp, site, web, fForce);
										if (feature.ParentQueryResultCollection != null)
										{
											feature.ParentQueryResultCollection.AddUpgradedDependency(sPFeature, webApp, site, web);
										}
									}
								}
								catch (Exception e6)
								{
									feature.HandleUpgradeException(e6, continueUpgrade: true, markAsUpgraded: true, fForce);
								}
							}
						}
						try
						{
							if (instance != null && instance.ShouldLog(LogLevel.Verbose))
							{
								instance.VerboseTag(2474050u, string.Format(CultureInfo.InvariantCulture, "Ending feature activation dependency check of feature dependency {0} for feature [{1}] {2}", new object[3] { definition.NameAndIdString, NameAndIdString, feature.ScopeAndLocationString }));
							}
						}
						catch (Exception ex10)
						{
							ULS.SendTraceTag(901121u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing ending of individual feature upgrade activation dependency checks: {0}.", ex10.ToString());
						}
					}
				}
				try
				{
					if (instance != null && instance.ShouldLog(LogLevel.Debug))
					{
						instance.DebugTag(2474051u, string.Format(CultureInfo.InvariantCulture, "Ending feature activation dependency checks for feature [{0}] {1}", new object[2] { NameAndIdString, feature.ScopeAndLocationString }));
					}
				}
				catch (Exception ex11)
				{
					ULS.SendTraceTag(901122u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing ending of feature upgrade activation dependency checks: {0}.", ex11.ToString());
				}
				UpgradeCore(feature, webApp, site, web, fForce);
			}
			catch (Exception e7)
			{
				feature.HandleUpgradeException(e7, continueUpgrade: false, markAsUpgraded: false, fForce);
			}
			finally
			{
				try
				{
					if (instance != null && instance.ShouldLog(LogLevel.Info))
					{
						instance.InfoTag(2474052u, string.Format(CultureInfo.InvariantCulture, "Ending upgrade for [{0}] with instance version {1} and definition version {2} {3}", NameAndIdString, feature.Version.ToString(), Version.ToString(), feature.ScopeAndLocationString));
						foreach (ISPScopedPerformanceMonitor monitor in sPMonitoredScope.Monitors)
						{
							instance.DebugTag(2479201u, string.Format(CultureInfo.InvariantCulture, "[{0}={1}] for [{2}] with instance version {3} and definition version {4} {5}", monitor.Name, monitor.Value.ToString(), NameAndIdString, feature.Version.ToString(), Version.ToString(), feature.ScopeAndLocationString));
						}
						if (sPMonitoredScope.m_ExecutionTime.ValueIsExcessive)
						{
							instance.DebugTag(2479202u, string.Format(CultureInfo.InvariantCulture, "Upgrading [{0}] with instance version {1} and definition version {2} {3} took longer than the allowed threshold [{4}].", NameAndIdString, feature.Version.ToString(), Version.ToString(), feature.ScopeAndLocationString, 120u));
						}
					}
				}
				catch (Exception ex12)
				{
					ULS.SendTraceTag(800340u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while ending tracing for feature upgrade: {0}.", ex12.ToString());
				}
			}
		}
		return feature.UpgradeExceptions;
	}

	private static void GetWebSiteAppService(SPWeb inWeb, SPSite inSite, SPWebApplication inWebApp, SPWebService inWebService, out SPWeb web, out SPSite site, out SPWebApplication webApp, out SPWebService webService)
	{
		web = inWeb;
		site = inSite;
		webApp = inWebApp;
		webService = inWebService;
		if (inWeb == null && inSite == null && null == inWebApp && null == inWebService)
		{
			throw new ArgumentNullException("inWeb, inSite, inWebApp, inWebService");
		}
		if (site == null && web != null)
		{
			site = web.Site;
		}
		if (null == webApp && site != null)
		{
			webApp = site.WebApplication;
		}
		if (null == webService)
		{
			webService = webApp.WebService;
		}
	}

	private static SPFeatureCollection GetFeatures(SPFeatureScope scope, SPWeb web, SPSite site, SPWebApplication webApp, SPWebService webService)
	{
		SPFeatureCollection sPFeatureCollection = null;
		return scope switch
		{
			SPFeatureScope.Farm => webService.Features, 
			SPFeatureScope.WebApplication => webApp.Features, 
			SPFeatureScope.Site => site.Features, 
			SPFeatureScope.Web => web.Features, 
			_ => throw new NotImplementedException(), 
		};
	}

	private void UpgradeCore(SPFeature feature, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
		EnsureUpgradeActionsList(fForce);
		foreach (SPFeatureUpgradeAction upgradeAction in m_upgradeActions)
		{
			SPLog instance = SPLog.GetInstance(GetType());
			TimeSpan actionTimeThresholdInCompatibleMode = SPManager.ActionTimeThresholdInCompatibleMode;
			using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope(NameAndIdString, (uint)actionTimeThresholdInCompatibleMode.TotalMilliseconds, new SPSqlQueryCounter(), new SPRequestUsageCounter());
			try
			{
				try
				{
					if (instance != null && instance.ShouldLog(LogLevel.Verbose))
					{
						instance.VerboseTag(2474053u, string.Format(CultureInfo.InvariantCulture, "Inspecting feature upgrade action {0} applying to version range [{1}, {2}) for [{3}] with instance version {4} {5}", upgradeAction.ActionName, (upgradeAction.VersionRange == null || upgradeAction.VersionRange.BeginVersion == null) ? "null" : upgradeAction.VersionRange.BeginVersion.ToString(), (upgradeAction.VersionRange == null || upgradeAction.VersionRange.EndVersion == null) ? "null" : upgradeAction.VersionRange.EndVersion.ToString(), NameAndIdString, feature.Version.ToString(), feature.ScopeAndLocationString));
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(800341u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing feature upgrade action: {0}.", ex.ToString());
				}
				try
				{
					if (!SPVersionRange.InRange(upgradeAction.VersionRange, feature.Version))
					{
						try
						{
							if (instance != null && instance.ShouldLog(LogLevel.Verbose))
							{
								instance.VerboseTag(2474054u, string.Format(CultureInfo.InvariantCulture, "Skipping feature upgrade action {0} applying to version range [{1}, {2}) for [{3}] with instance version {4} {5}", upgradeAction.ActionName, (upgradeAction.VersionRange == null || upgradeAction.VersionRange.BeginVersion == null) ? "null" : upgradeAction.VersionRange.BeginVersion.ToString(), (upgradeAction.VersionRange == null || upgradeAction.VersionRange.EndVersion == null) ? "null" : upgradeAction.VersionRange.EndVersion.ToString(), NameAndIdString, feature.Version.ToString(), feature.ScopeAndLocationString));
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(800342u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing skip of feature upgrade action: {0}.", ex2.ToString());
						}
						continue;
					}
					using SPFeatureReceiverProperties sPFeatureReceiverProperties = new SPFeatureReceiverProperties();
					try
					{
						instance?.InfoTag(2474055u, string.Format(CultureInfo.InvariantCulture, "Performing feature upgrade action {0} applying to version range [{1}, {2}) for [{3}] with instance version {4} {5}", upgradeAction.ActionName, (upgradeAction.VersionRange == null || upgradeAction.VersionRange.BeginVersion == null) ? "null" : upgradeAction.VersionRange.BeginVersion.ToString(), (upgradeAction.VersionRange == null || upgradeAction.VersionRange.EndVersion == null) ? "null" : upgradeAction.VersionRange.EndVersion.ToString(), NameAndIdString, feature.Version.ToString(), feature.ScopeAndLocationString));
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(800343u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing feature upgrade action: {0}.", ex3.ToString());
					}
					sPFeatureReceiverProperties.SetFeature(feature);
					sPFeatureReceiverProperties.Definition = this;
					upgradeAction.Upgrading(sPFeatureReceiverProperties, webApp, site, web, fForce);
					try
					{
						instance?.InfoTag(2474056u, string.Format(CultureInfo.InvariantCulture, "Completed feature upgrade action {0} applying to version range [{1}, {2}) for [{3}] with instance version {4} {5}", upgradeAction.ActionName, (upgradeAction.VersionRange == null || upgradeAction.VersionRange.BeginVersion == null) ? "null" : upgradeAction.VersionRange.BeginVersion.ToString(), (upgradeAction.VersionRange == null || upgradeAction.VersionRange.EndVersion == null) ? "null" : upgradeAction.VersionRange.EndVersion.ToString(), NameAndIdString, feature.Version.ToString(), feature.ScopeAndLocationString));
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(2134102u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing feature upgrade action completion: {0}.", ex4.ToString());
					}
				}
				catch (Exception ex5)
				{
					string output = string.Format(CultureInfo.InvariantCulture, "Feature upgrade action '{0}' threw an exception upgrading {1} {2}: {3}", upgradeAction.ActionName, NameAndIdString, feature.ScopeAndLocationString, ex5.Message);
					bool flag = ex5 is SPFeatureUpgradeInformativeWarningException;
					ULS.SendTraceTag(963014247u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, flag ? ULSTraceLevel.Medium : ULSTraceLevel.High, output);
					if (instance != null)
					{
						if (flag)
						{
							instance.WarningTag(3457999u, output);
						}
						else
						{
							instance.ErrorTag(2474057u, output);
						}
					}
					feature.HandleUpgradeException(ex5, continueUpgrade: true, markAsUpgraded: false, fForce);
				}
			}
			finally
			{
				foreach (ISPScopedPerformanceMonitor monitor in sPMonitoredScope.Monitors)
				{
					instance.DebugTag(2479203u, string.Format(CultureInfo.InvariantCulture, "[{0}={1}] for feature upgrade action {2} applying to version range [{3}, {4}) for [{5}] with instance version {6} {7}", monitor.Name, monitor.Value.ToString(), upgradeAction.ActionName, (upgradeAction.VersionRange == null || upgradeAction.VersionRange.BeginVersion == null) ? "null" : upgradeAction.VersionRange.BeginVersion.ToString(), (upgradeAction.VersionRange == null || upgradeAction.VersionRange.EndVersion == null) ? "null" : upgradeAction.VersionRange.EndVersion.ToString(), NameAndIdString, feature.Version.ToString(), feature.ScopeAndLocationString));
				}
				if (sPMonitoredScope.m_ExecutionTime.ValueIsExcessive)
				{
					instance.DebugTag(2479232u, string.Format(CultureInfo.InvariantCulture, "Upgrade action {0} applying to version range [{1}, {2}) for [{3}] with instance version {4} {5} took longer than the allowed threshold [{6}]", upgradeAction.ActionName, (upgradeAction.VersionRange == null || upgradeAction.VersionRange.BeginVersion == null) ? "null" : upgradeAction.VersionRange.BeginVersion.ToString(), (upgradeAction.VersionRange == null || upgradeAction.VersionRange.EndVersion == null) ? "null" : upgradeAction.VersionRange.EndVersion.ToString(), NameAndIdString, feature.Version.ToString(), feature.ScopeAndLocationString, actionTimeThresholdInCompatibleMode));
				}
			}
		}
		feature.UpdateCachedFeatureDefinitionInformation(site, web, fForce);
		feature.UpdateFeatureVersion(fForce);
	}

	internal CultureInfo GetCultureInfo(SPWeb web, SPSite site, SPFeatureScope scope)
	{
		return scope switch
		{
			SPFeatureScope.Web => web.LanguageCulture, 
			SPFeatureScope.Site => site.RootWeb.LanguageCulture, 
			_ => CultureInfo.CurrentCulture, 
		};
	}

	internal void ProvisionElements(SPFeature feature, CultureInfo culture, IList<SPElementManifest> lstmfst, SPWebApplication webapp, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce, string hashKeySuffix)
	{
		if (lstmfst != null && lstmfst.Count > 0)
		{
			SPElementDefinitionCollection cachedElementDefinitions = GetCachedElementDefinitions(culture, lstmfst, SPElementManifestOperation.Activate.ToString() + "_" + hashKeySuffix);
			feature.ProvisionElements(cachedElementDefinitions, feature.Properties, webapp, site, web, activateFlags, fForce);
		}
	}

	internal void UnprovisionElements(SPFeature feature, CultureInfo culture, IList<SPElementManifest> lstmfst, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce, string hashKeySuffix)
	{
		if (lstmfst != null && lstmfst.Count > 0)
		{
			GetCachedElementDefinitions(culture, lstmfst, SPElementManifestOperation.Deactivate.ToString() + "_" + hashKeySuffix);
		}
	}

	internal void ValidateFeatureXml(string pathToFeatureAndElementManifestXsdFile)
	{
		XmlTextReader xmlStreamReader = SPFeatureDefinitionContext.LoadFileAsXmlTextReader(this, "feature.xml");
		Microsoft.SharePoint.Utilities.SPUtility.XsdValidateXml(xmlStreamReader, "feature.xml", pathToFeatureAndElementManifestXsdFile, "Feature", FeatureXmlValidationCallBack);
	}

	private void ValidateElementManifestXml(string pathToFeatureAndElementManifestXsdFile)
	{
		EnsureElementManifestList();
		foreach (SPElementManifest item in m_lstmfstActivate)
		{
			item.ValidateDefinition(pathToFeatureAndElementManifestXsdFile);
		}
	}

	private void ValidateElementFiles()
	{
		EnsureGlobalDefinition();
		string xpath = WssPrefix + "ElementManifests/" + WssPrefix + "ElementFile";
		XmlNamespaceManager namespaceManager = NamespaceManager;
		XmlNodeList xmlNodeList = m_xnGlobalDefinition.SelectNodes(xpath, namespaceManager);
		foreach (XmlNode item in xmlNodeList)
		{
			string text = Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(item, "Location");
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentException(SPResource.GetString("RequiredFeatureAttribute", "Location", item.Name, Id.ToString()));
			}
			if (!SPFeatureDefinitionContext.FileExists(this, text))
			{
				throw new ArgumentException(SPResource.GetString("MissingFeatureElementFile", text, DisplayName, Id));
			}
		}
	}

	private void ValidateElements()
	{
		SPElementDefinitionCollection elementDefinitions = GetElementDefinitions(CultureInfo.InvariantCulture);
		foreach (SPElementDefinition item in (IEnumerable)elementDefinitions)
		{
			item.Validate();
		}
	}

	private void ValidateActivationDependencies()
	{
		if (ActivationDependencies.Count > 0 && Hidden && FeatureId != new Guid("695B6570-A48B-4A8E-8EA5-26EA7FC1D162"))
		{
			string message = SPResource.GetString("IllegalHiddenFeatureWithDependencies", DisplayName, Id);
			throw new ArgumentException(message);
		}
	}

	internal void ValidateDefinition(string pathToFeatureAndElementManifestXsdFile)
	{
		ValidateFeatureXml(pathToFeatureAndElementManifestXsdFile);
		ValidateElementManifestXml(pathToFeatureAndElementManifestXsdFile);
		ValidateElements();
		ValidateElementFiles();
		ValidateActivationDependencies();
		if ((FeatureDefinitionScope == SPFeatureDefinitionScope.Site || FeatureDefinitionScope == SPFeatureDefinitionScope.Web) && ((FeatureDefinitionScope == SPFeatureDefinitionScope.Site && Scope != SPFeatureScope.Site && Scope != SPFeatureScope.Web) || (FeatureDefinitionScope == SPFeatureDefinitionScope.Web && Scope != SPFeatureScope.Web)))
		{
			string text = SPResource.GetString(CultureInfo.CurrentCulture, "FeatureActivatedAtWrongScope", Id, Scope.ToString(), (FeatureDefinitionScope == SPFeatureDefinitionScope.Site) ? SPFeatureScope.Site : SPFeatureScope.Web);
			string message = SPResource.GetString(CultureInfo.CurrentCulture, "FeatureFailedValidation", Id, m_pathDefinition) + ":\n" + text;
			throw new XmlSchemaException(message);
		}
	}

	internal static void GetFarmFeatureIdSolutionIdAndScope(string pathFeatureDefinition, int compatibilityLevel, out Guid featureId, out Guid solutionId, out SPFeatureScope scope)
	{
		string pathTemplateRelativeXml = "Features" + Path.DirectorySeparatorChar + pathFeatureDefinition;
		XmlDocument globalXmlDocument = SPXmlDocCache.GetGlobalXmlDocument(pathTemplateRelativeXml, null, compatibilityLevel);
		GetFarmFeatureIdSolutionIdAndScope(pathFeatureDefinition, compatibilityLevel, globalXmlDocument.DocumentElement, out featureId, out solutionId, out scope);
	}

	internal static void GetFarmFeatureIdSolutionIdAndScope(string pathFeatureDefinition, int compatibilityLevel, XmlNode xnFeature, out Guid featid, out Guid solid, out SPFeatureScope scope)
	{
		featid = Guid.Empty;
		solid = Guid.Empty;
		scope = SPFeatureScope.ScopeInvalid;
		GetFeatureIdAndScope(pathFeatureDefinition, compatibilityLevel, xnFeature, out featid, out scope);
		XmlAttributeCollection attributes = xnFeature.Attributes;
		XmlAttribute xmlAttribute = attributes["SolutionId"];
		if (xmlAttribute != null)
		{
			try
			{
				solid = new Guid(xmlAttribute.Value);
			}
			catch (FormatException)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "IllegalSolutionIdentifier", xmlAttribute.Value));
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ShimmedTypeOutParam)]
	public static void GetFeatureIdAndScope(string pathFeatureDefinition, out Guid featid, out SPFeatureScope scope)
	{
		GetFeatureIdAndScope(pathFeatureDefinition, 15, out featid, out scope);
	}

	internal static void GetFeatureIdAndScope(string pathFeatureDefinition, int compatibilityLevel, out Guid featid, out SPFeatureScope scope)
	{
		if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		string pathTemplateRelativeXml = "Features" + Path.DirectorySeparatorChar + pathFeatureDefinition;
		XmlDocument globalXmlDocument = SPXmlDocCache.GetGlobalXmlDocument(pathTemplateRelativeXml, null, compatibilityLevel);
		GetFeatureIdAndScope(pathFeatureDefinition, compatibilityLevel, globalXmlDocument.DocumentElement, out featid, out scope);
	}

	internal static void GetFeatureIdAndScope(string featureDefinitionPathForErrorMessage, XmlNode xnFeature, out Guid featid, out SPFeatureScope scope)
	{
		GetFeatureIdAndScope(featureDefinitionPathForErrorMessage, 15, xnFeature, out featid, out scope);
	}

	internal static void GetFeatureIdAndScope(string featureDefinitionPathForErrorMessage, int compatibilityLevel, XmlNode xnFeature, out Guid featid, out SPFeatureScope scope)
	{
		if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		featid = Guid.Empty;
		scope = SPFeatureScope.ScopeInvalid;
		if (xnFeature.Name != "Feature")
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "RequiredFeatureTag", "Feature"));
		}
		XmlAttributeCollection attributes = xnFeature.Attributes;
		XmlAttribute xmlAttribute = attributes["Id"];
		XmlAttribute xmlAttribute2 = attributes["Scope"];
		if (xmlAttribute == null)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "RequiredFeatureAttribute", "Id", xnFeature.Name, Guid.Empty.ToString()));
		}
		if (xmlAttribute2 == null)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "RequiredFeatureAttribute", "Scope", xnFeature.Name, xmlAttribute.Value));
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0}|{1}", new object[2] { compatibilityLevel, featureDefinitionPathForErrorMessage });
		try
		{
			featid = new Guid(xmlAttribute.Value);
		}
		catch (FormatException)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "IllegalFeatureIdentifier", text, xmlAttribute.Value));
		}
		if (featid == Guid.Empty)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "NullFeatureIdentifier", text));
		}
		scope = SPFeature.StringToScope(xmlAttribute2.Value);
	}

	internal void ActivateInCentralAdmin()
	{
		ULS.SendTraceTag(1668232560u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Feature Activation: Auto-activating Feature '{0}' (ID: '{1}') in Central Admin context.", DisplayName, m_featid);
		string urlScope = null;
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		if (local != null)
		{
			urlScope = SPAdministrationWebApplication.Local.GetResponseUri(SPUrlZone.Default).ToString();
		}
		switch (Scope)
		{
		case SPFeatureScope.Web:
			SPFeature.ActivateDeactivateFeatureAtWeb(fActivate: true, fEnsure: true, FeatureId, this, urlScope, null, fForce: false);
			break;
		case SPFeatureScope.Site:
			SPFeature.ActivateDeactivateFeatureAtSite(fActivate: true, fEnsure: true, FeatureId, this, urlScope, null, fForce: false);
			break;
		case SPFeatureScope.WebApplication:
			SPFeature.ActivateDeactivateFeatureAtWebApplication(fActivate: true, fEnsure: true, FeatureId, this, urlScope, fForce: false);
			break;
		}
	}

	internal void DeactivateOnAllScopes(bool fForce)
	{
		if (Scope == SPFeatureScope.Farm)
		{
			SPWebService value = base.Parent.Farm.Services.GetValue<SPWebService>(SPConstants.DefaultLocalObjectName);
			if (value.Features[Id] != null && value.Features[Id].Definition.CompatibilityLevel == CompatibilityLevel)
			{
				value.Features.Remove(Id, fForce);
			}
		}
		else
		{
			if (Scope != SPFeatureScope.WebApplication)
			{
				return;
			}
			foreach (SPService service in base.Parent.Farm.Services)
			{
				SPWebService sPWebService = service as SPWebService;
				if (!(sPWebService != null))
				{
					continue;
				}
				foreach (SPWebApplication webApplication in sPWebService.WebApplications)
				{
					SPFeature feature = webApplication.Features.GetFeature(Id);
					if (feature != null && feature.Definition.CompatibilityLevel == CompatibilityLevel)
					{
						webApplication.Features.Remove(Id, fForce);
					}
				}
			}
		}
	}

	internal static void ValidatePath(string pathFeatureDefinition)
	{
		if (pathFeatureDefinition != null)
		{
			int num = pathFeatureDefinition.LastIndexOf('\\');
			if (num > 0 && num == pathFeatureDefinition.IndexOf('\\'))
			{
				string text = pathFeatureDefinition.Substring(num + 1);
				if (!string.IsNullOrEmpty(text) && string.Compare(text, "feature.xml", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					return;
				}
			}
		}
		throw new ArgumentException(SPResource.GetString("InvalidFeatureDefinitionPath", pathFeatureDefinition));
	}

	internal static string GetResourceFileFeatureRelativePath(CultureInfo ci)
	{
		string text = "Resources." + ci.Name + ".resx";
		return "Resources" + Path.DirectorySeparatorChar + text;
	}

	internal static string GetFarmFeaturesRoot(int compatibilityLevel)
	{
		return Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template" + Path.DirectorySeparatorChar + "Features", compatibilityLevel);
	}

	internal static int GetFeatureManifestVersionFallback(string relativePathToFeatureManifest)
	{
		int result = 15;
		for (int num = 15; num >= 14; num--)
		{
			string path = GetFarmFeaturesRoot(num) + Path.DirectorySeparatorChar + relativePathToFeatureManifest;
			new FileIOPermission(FileIOPermissionAccess.Read, path).Assert();
			try
			{
				if (File.Exists(path))
				{
					result = num;
					break;
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}
		return result;
	}

	internal static string GetFeaturesRoot(int version, string preVersion)
	{
		if (preVersion == null)
		{
			return GetFarmFeaturesRoot(version);
		}
		if (version > 15)
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", version));
		}
		version = Microsoft.SharePoint.Utilities.SPUtility.GetSetupPathNumberFromCompatibilityLevel((VcompatibilityLevel)version);
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append(preVersion);
		stringBuilder.Append(version.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append(Path.DirectorySeparatorChar);
		stringBuilder.Append("Template");
		stringBuilder.Append(Path.DirectorySeparatorChar);
		stringBuilder.Append("Features");
		return stringBuilder.ToString();
	}

	internal static XmlNamespaceManager CreateNamespaceManager()
	{
		XmlNameTable nameTable = new NameTable();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(nameTable);
		xmlNamespaceManager.AddNamespace("wss", "http://schemas.microsoft.com/sharepoint/");
		return xmlNamespaceManager;
	}

	private void FeatureXmlValidationCallBack(object sender, ValidationEventArgs evtargs)
	{
		XmlSchemaException exception = evtargs.Exception;
		string message = ((exception == null) ? (SPResource.GetString("FeatureFailedValidation", Id, m_pathDefinition) + ":\n" + evtargs.Message) : (SPResource.GetString("FeatureFailedValidationWithDetails", Id, m_pathDefinition, exception.LineNumber, exception.LinePosition) + ":\n" + evtargs.Message));
		throw new XmlSchemaException(message, exception);
	}

	internal void EnsureGlobalDefinition()
	{
		if (m_xnGlobalDefinition == null)
		{
			XmlDocument xmlDocument = SPFeatureDefinitionContext.LoadFileAsXmlDocument(this, "feature.xml");
			m_xnGlobalDefinition = xmlDocument.DocumentElement;
			SetIdFromXml(m_xnGlobalDefinition);
		}
	}

	private void EnsureElementManifestList()
	{
		if (m_lstmfstActivate == null)
		{
			EnsureGlobalDefinition();
			List<SPElementManifest> lstmfstActivate = new List<SPElementManifest>();
			string xpath = WssPrefix + "ElementManifests/" + WssPrefix + "ElementManifest";
			XmlNamespaceManager namespaceManager = NamespaceManager;
			XmlNodeList xnlElementManifests = m_xnGlobalDefinition.SelectNodes(xpath, namespaceManager);
			AddElementManifestsToList(xnlElementManifests, lstmfstActivate, null);
			m_lstmfstActivate = lstmfstActivate;
		}
	}

	private void AddElementManifestsToList(XmlNodeList xnlElementManifests, List<SPElementManifest> lstmfstActivate, List<SPElementManifest> lstmfstDeactivate)
	{
		foreach (XmlNode xnlElementManifest in xnlElementManifests)
		{
			string text = Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(xnlElementManifest, "Location");
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentException(SPResource.GetString("RequiredFeatureAttribute", "Location", xnlElementManifest.Name, Id.ToString()));
			}
			if (!SPFeatureDefinitionContext.IsPathSubsumed(this, text))
			{
				throw new ArgumentException(SPResource.GetString("ElementManifestPathInvalidFeatureAttribute", text, DisplayName, Id.ToString()));
			}
			SPElementManifest item = new SPElementManifest(this, text, SPElementManifestOperation.Activate);
			lstmfstActivate.Add(item);
		}
	}

	internal static XmlNode GetUpgradeActionsDefinition(XmlNode xnGlobalDefinition, XmlNamespaceManager namespaceManager)
	{
		if (xnGlobalDefinition == null)
		{
			throw new ArgumentNullException("xnGlobalDefinition");
		}
		if (namespaceManager == null)
		{
			throw new ArgumentNullException("namespaceManager");
		}
		string xpath = WssPrefix + "UpgradeActions";
		return xnGlobalDefinition.SelectSingleNode(xpath, namespaceManager);
	}

	private void EnsureUpgradeActionsDefinition()
	{
		if (m_upgradeActionsDefinition == null)
		{
			EnsureGlobalDefinition();
			XmlNode upgradeActionsDefinition = GetUpgradeActionsDefinition(m_xnGlobalDefinition, NamespaceManager);
			m_upgradeActionsDefinition = new SPFeatureUpgradeActionsDefinition(this, upgradeActionsDefinition);
		}
	}

	private void EnsureUpgradeActionsList(bool fForce)
	{
		if (m_upgradeActions == null)
		{
			EnsureUpgradeActionsDefinition();
			m_upgradeActions = m_upgradeActionsDefinition.GetUpgradeActions(fForce);
		}
	}

	internal void DoSPUserFeatureCallout(SPSite site, SPWeb web, SPFeatureCallOutOperation operation, string solutionHash)
	{
		DoSPUserFeatureCallout(site, web, operation, solutionHash, null, null, null, null, null);
	}

	internal void DoSPUserFeatureCallout(SPSite site, SPWeb web, SPFeatureCallOutOperation operation, string solutionHash, string solutionValidatorHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, string customActionName, IDictionary<string, string> parameters)
	{
		Verify.ArgumentNotNullTag(1717908341u, ULSCat.msoulscat_WSS_UserCode, site, "site");
		SPUserCodeFeatureCallOutContext context = new SPUserCodeFeatureCallOutContext();
		context.AssemblyName = ReceiverAssembly;
		context.TypeName = ReceiverClass;
		context.Operation = operation;
		context.SiteId = site.ID;
		if (solutionHash == null)
		{
			double resourceValue = 0.0;
			bool resourceQuotaExceeded = false;
			SPUserCodeSolutionPackage.GetSolutionInfo(site, null, m_guidSolutionId, SPSolutionLevel.Active, out solutionHash, out solutionValidatorHash, out solutionValidationErrorUrl, out solutionValidationErrorMessage, out resourceValue, out resourceQuotaExceeded);
			context.ResourceValue = resourceValue;
			context.ResourceQuotaExceeded = resourceQuotaExceeded;
		}
		context.SolutionId = m_guidSolutionId;
		context.SolutionHash = solutionHash;
		context.SolutionValidatorsHash = solutionValidatorHash;
		context.SolutionValidationErrorUrl = solutionValidationErrorUrl;
		context.SolutionValidationErrorMessage = solutionValidationErrorMessage;
		context.FeatureScope = Scope;
		context.FeatureId = FeatureId;
		if (web != null)
		{
			context.WebId = web.ID;
		}
		context.CustomActionName = customActionName;
		context.SetParameters(parameters);
		Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
		{
			SPUserCodeExecutionManager.Current.Execute(typeof(SPUserCodeFeatureCallOutWrapper), site, context);
		});
	}

	private void DoInstallationCallout(SPSite site, string solutionHash, bool fInstall)
	{
		if (ReceiverAssembly == null || ReceiverClass == null)
		{
			return;
		}
		string text = "FeatureInstalled";
		if (!fInstall)
		{
			text = "FeatureUninstalling";
		}
		ULS.SendTraceTag(946614383u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Feature Installation: Calling {0} method for Feature '{1}' (ID: '{2}', Compatibility Level: {3}).", text, DisplayName, m_featid, m_compatibilityLevel));
		bool flag = false;
		try
		{
			if (ReceiverObject != null)
			{
				flag = true;
			}
		}
		catch (ArgumentException)
		{
		}
		catch (InvalidOperationException)
		{
		}
		if (!flag && FeatureDefinitionScope == SPFeatureDefinitionScope.Site)
		{
			SPFeatureCallOutOperation operation = ((!fInstall) ? SPFeatureCallOutOperation.FeatureUninstalling : SPFeatureCallOutOperation.FeatureInstalled);
			DoSPUserFeatureCallout(site, null, operation, solutionHash);
			return;
		}
		try
		{
			using SPFeatureReceiverProperties sPFeatureReceiverProperties = new SPFeatureReceiverProperties();
			sPFeatureReceiverProperties.Definition = this;
			if (fInstall)
			{
				ReceiverObject.FeatureInstalled(sPFeatureReceiverProperties);
			}
			else
			{
				ReceiverObject.FeatureUninstalling(sPFeatureReceiverProperties);
			}
		}
		catch (Exception ex3)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "Feature receiver assembly '{0}', class '{1}', method '{2}' for feature '{3}' threw an exception: {4}", ReceiverAssembly, ReceiverClass, text, m_featid, ex3.ToString());
			ULS.SendTraceTag(591552u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", text2);
			throw;
		}
	}

	internal static void AddElementDefinitionsToCollection(CultureInfo culture, SPElementDefinitionCollection elemdefcoll, IList<SPElementManifest> lstmfst)
	{
		foreach (SPElementManifest item in lstmfst)
		{
			XmlNodeList nodesList = null;
			XmlNodeList nodesListUnlocalized = null;
			item.GetElementNodes(culture, out nodesList, out nodesListUnlocalized);
			if (nodesList == null || nodesListUnlocalized == null)
			{
				continue;
			}
			for (int i = 0; i < nodesList.Count; i++)
			{
				XmlNode xmlNode = nodesList.Item(i);
				XmlNode xnElementDefinitionUnlocalized = nodesListUnlocalized.Item(i);
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					elemdefcoll.AddFromXml(xmlNode, xnElementDefinitionUnlocalized, item);
				}
			}
		}
	}

	internal void FlushCachedDefinition()
	{
		m_xnGlobalDefinition = null;
	}

	internal void RemoveSolutionId()
	{
		m_guidSolutionId = Guid.Empty;
	}

	internal SPActivateFeatureOnSiteMaster GetActivateOnSiteMasterRecursive(SPSite site, SPWeb web)
	{
		if (!m_activateOnSiteMaster.HasValue)
		{
			m_activateOnSiteMaster = ActivateOnSiteMaster;
			SPActivateFeatureOnSiteMaster? activateOnSiteMaster = m_activateOnSiteMaster;
			if (activateOnSiteMaster.GetValueOrDefault() != SPActivateFeatureOnSiteMaster.False || !activateOnSiteMaster.HasValue)
			{
				IList<SPFeatureDependency> list = UniqueSortedActivationDepedencies(site, web, throwOnMissingDef: true);
				foreach (SPFeatureDependency item in list)
				{
					SPFeatureDefinition definition = GetDefinition(item.FeatureId, site, web);
					if (definition.Scope != SPFeatureScope.Web && definition.Scope != SPFeatureScope.Site)
					{
						continue;
					}
					if (definition.ActivateOnSiteMaster == SPActivateFeatureOnSiteMaster.False)
					{
						m_activateOnSiteMaster = SPActivateFeatureOnSiteMaster.False;
						break;
					}
					if (definition.ActivateOnSiteMaster == SPActivateFeatureOnSiteMaster.Partial)
					{
						if (m_activateOnSiteMaster == SPActivateFeatureOnSiteMaster.True)
						{
							throw new ArgumentException(SPResource.GetString("FeatureActivateOnSiteMasterDependencyException", DisplayName, Id, definition.DisplayName, definition.Id));
						}
						m_activateOnSiteMaster = SPActivateFeatureOnSiteMaster.Partial;
					}
				}
			}
		}
		return m_activateOnSiteMaster.Value;
	}

	private SPVolatileCache<Type, bool> ConstructHasElementDict()
	{
		SPElementDefinitionCollection elementDefinitions = GetElementDefinitions(CultureInfo.InvariantCulture);
		SPVolatileCache<Type, bool> sPVolatileCache = new SPVolatileCache<Type, bool>();
		Dictionary<string, Type> elementTypesDict = SPElementDefinition.ElementTypesDict;
		foreach (Type value in elementTypesDict.Values)
		{
			sPVolatileCache[value] = false;
		}
		foreach (SPElementDefinition item in (IEnumerable)elementDefinitions)
		{
			Type type = item.GetType();
			sPVolatileCache[type] = true;
		}
		return sPVolatileCache;
	}

	private XmlNode GetAppDisplayDataDefinition(CultureInfo cultureInfo)
	{
		if (SPFeatureDefinitionScope.Farm != FeatureDefinitionScope)
		{
			return null;
		}
		XmlNode xmlNode = null;
		if (cultureInfo == null)
		{
			EnsureGlobalDefinition();
			xmlNode = m_xnGlobalDefinition;
		}
		else
		{
			xmlNode = GetXmlDefinition(cultureInfo);
		}
		string xpath = WssPrefix + "AppDisplayData";
		XmlNamespaceManager namespaceManager = NamespaceManager;
		return xmlNode.SelectSingleNode(xpath, namespaceManager);
	}
}
