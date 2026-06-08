using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "Feature", ServerTypeId = "{4e46b28c-e27f-4964-a8d4-fc25658d86d1}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "ObjectUrlPath", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/features({featureid})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPFeature
{
	internal const string m_msgFeatureActivationElementThrew = "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}";

	internal const string m_msgFeatureDeactivationElementThrew = "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during deactivation: {4}";

	private SPFeatureQueryResultCollection m_SPFeatureQueryResultCollection;

	private Guid m_featid;

	private SPFeatureDefinition m_featdef;

	private int m_contextCompatibilityLevel;

	private SPFeatureScope m_scope;

	private string m_urlScope;

	private SPWebService m_svc;

	private SPWebApplication m_webapp;

	private SPSite m_site;

	private SPWeb m_web;

	private SPAdminFeature m_admfeat;

	private Version m_version;

	private bool m_isUpgrading;

	private bool m_updateVersion;

	private IList<Exception> m_upgradeExceptions;

	private Guid m_solutionId;

	private Guid? m_solutionWebId;

	private SPSolutionLevel m_solutionLevel;

	private SPUserSolutionDelayLoadInformation m_solutionDelayLoadInformation;

	private SPFeatureFlags m_flags;

	private SPFeatureDefinitionScope m_featureDefinitionScope;

	private string m_scopeAndLocationString;

	private SPFeatureDefinitionCollection m_definitions;

	private SPFeaturePropertyCollection m_props;

	private DateTime m_dtActivated;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public Guid DefinitionId => m_featid;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	internal string DisplayName
	{
		get
		{
			if (!(Definition == null))
			{
				return Definition.DisplayName;
			}
			return string.Empty;
		}
	}

	public object Parent => m_scope switch
	{
		SPFeatureScope.Site => m_site, 
		SPFeatureScope.Web => m_web, 
		SPFeatureScope.WebApplication => m_webapp, 
		SPFeatureScope.Farm => m_svc, 
		_ => throw new NotImplementedException(), 
	};

	internal string ParentName
	{
		get
		{
			switch (m_scope)
			{
			case SPFeatureScope.Site:
			case SPFeatureScope.Web:
				return m_urlScope;
			case SPFeatureScope.WebApplication:
				return ((SPWebApplication)Parent).Name;
			case SPFeatureScope.Farm:
				return SPFeatureScope.Farm.ToString();
			default:
				throw new NotImplementedException();
			}
		}
	}

	internal string CanonicalId => SPObjectFactory.GetFeatureCanonicalId(this, m_scope, Parent);

	internal Uri ObjectUrlPath => SPObjectUrlPath.GetUrlPath(this, m_scope, Parent);

	public SPFeaturePropertyCollection Properties
	{
		get
		{
			EnsureProperties();
			return m_props;
		}
		internal set
		{
			m_props = value;
			CommitProperties();
		}
	}

	public SPFeatureDefinition Definition
	{
		get
		{
			SPSite site = m_site;
			if (site == null && m_web != null)
			{
				site = m_web.Site;
			}
			int num = site?.CompatibilityLevel ?? 15;
			if (FeatureDefinitionScope == SPFeatureDefinitionScope.Farm && m_contextCompatibilityLevel != num)
			{
				m_contextCompatibilityLevel = num;
				m_featdef = null;
			}
			if (m_featdef == null)
			{
				m_featdef = Definitions.GetDefintionForFeatureWithFallback(this, m_contextCompatibilityLevel, bStandardOnly: false);
				_ = null != m_featdef;
			}
			return m_featdef;
		}
	}

	private SPFeatureDefinition QuickDefinition
	{
		get
		{
			if (m_featdef == null)
			{
				m_featdef = Definitions.GetDefintionForFeatureWithFallback(this, m_contextCompatibilityLevel, bStandardOnly: true);
			}
			return m_featdef;
		}
	}

	internal SPFeatureDefinitionCollection Definitions
	{
		get
		{
			if (m_definitions == null)
			{
				if (SPFeatureFlags.SiteDeployedSolution == (SPFeatureFlags.SiteDeployedSolution & Flags))
				{
					SPSite site = m_site;
					if (site == null && m_web != null)
					{
						site = m_web.Site;
					}
					m_definitions = site.FeatureDefinitions;
				}
				else if (SPFeatureFlags.WebDeployedSolution == (SPFeatureFlags.WebDeployedSolution & Flags))
				{
					m_definitions = m_web.FeatureDefinitions;
				}
				else
				{
					m_definitions = m_svc.Farm.FeatureDefinitions;
				}
			}
			return m_definitions;
		}
	}

	internal SPFeatureScope Scope => m_scope;

	public Version Version
	{
		get
		{
			if (null == m_version)
			{
				SPFeatureDefinition definition = Definition;
				if (definition != null)
				{
					m_version = definition.Version;
				}
				else
				{
					m_version = new Version(0, 0, 0, 0);
				}
			}
			return m_version;
		}
		internal set
		{
			m_version = value;
		}
	}

	private bool IsUpgrading
	{
		get
		{
			return m_isUpgrading;
		}
		set
		{
			m_isUpgrading = value;
			m_upgradeExceptions = null;
			m_updateVersion = true;
		}
	}

	internal IEnumerable<Exception> UpgradeExceptions
	{
		get
		{
			return m_upgradeExceptions;
		}
		set
		{
			m_upgradeExceptions = (IList<Exception>)value;
		}
	}

	public SPFeatureDefinitionScope FeatureDefinitionScope => m_featureDefinitionScope;

	internal SPAdminFeature AdminFeature => m_admfeat;

	internal string ScopeUrl => m_urlScope;

	public DateTime TimeActivated
	{
		get
		{
			EnsureProperties();
			return m_dtActivated;
		}
	}

	internal Guid SolutionId => m_solutionId;

	internal SPFeatureFlags Flags => m_flags;

	internal Guid? SolutionWebId => m_solutionWebId;

	internal SPSolutionLevel SolutionLevel => m_solutionLevel;

	internal SPUserSolutionDelayLoadInformation SolutionDelayLoadInformation => m_solutionDelayLoadInformation;

	internal SPFeatureQueryResultCollection ParentQueryResultCollection
	{
		get
		{
			return m_SPFeatureQueryResultCollection;
		}
		set
		{
			m_SPFeatureQueryResultCollection = value;
		}
	}

	internal string ScopeAndLocationString
	{
		get
		{
			if (m_scopeAndLocationString == null)
			{
				m_scopeAndLocationString = string.Format(CultureInfo.InvariantCulture, "in {0} '{1}'", new object[2]
				{
					Scope.ToString(),
					ParentName
				});
			}
			return m_scopeAndLocationString;
		}
	}

	internal int Hash
	{
		get
		{
			if (Version != null)
			{
				return Version.GetHashCode() ^ DefinitionId.GetHashCode();
			}
			return DefinitionId.GetHashCode();
		}
	}

	internal bool IsAdminScoped => m_admfeat != null;

	internal bool IsMatchingFeatureDefinition(SPFeatureDefinition featdef, bool ignoreSolutionLevel)
	{
		if (DefinitionId == featdef.FeatureId && SolutionId == featdef.SolutionId && SolutionWebId == featdef.SPFeatureDefinitionContext.SolutionWebId)
		{
			if (!ignoreSolutionLevel)
			{
				return SolutionLevel == featdef.SPFeatureDefinitionContext.SolutionLevel;
			}
			return true;
		}
		return false;
	}

	internal bool IsFeatureFromSolution(SPUserSolution solution, bool ignoreSolutionLevel)
	{
		return IsFeatureFromSolution(solution.SolutionId, solution.SolutionWebId, solution.SolutionLevel, ignoreSolutionLevel);
	}

	internal bool IsFeatureFromSolution(Guid solutionId, Guid? solutionWebId, SPSolutionLevel level, bool ignoreSolutionLevel)
	{
		if (SolutionId == solutionId && SolutionWebId == solutionWebId)
		{
			if (!ignoreSolutionLevel)
			{
				return SolutionLevel == level;
			}
			return true;
		}
		return false;
	}

	[SubsetCallableIncludeInternalMember]
	internal SPFeature(SPFeatureScope scope, SPSite siteScope, SPWeb webScope, Guid featid, Guid solutionId, SPFeatureFlags flags)
		: this(scope, null, null, siteScope, webScope, featid, solutionId, null, SPSolutionLevel.Active, null, null, flags, null, null)
	{
	}

	internal SPFeature(SPFeatureDefinition featdef, SPSite siteScope, SPWeb webScope, Version version, SPFeaturePropertyCollection props)
		: this(featdef.Scope, null, null, siteScope, webScope, featdef.FeatureId, (featdef.SPFeatureDefinitionContext.FeatureDefinitionScope != SPFeatureDefinitionScope.Farm) ? featdef.SolutionId : Guid.Empty, featdef.SPFeatureDefinitionContext.SolutionWebId, featdef.SPFeatureDefinitionContext.SolutionLevel, featdef, version, BuildSPFeatureFlagsForDefinition(featdef), props, null)
	{
	}

	internal SPFeature(SPFeatureScope scope, SPWebService svcScope, SPWebApplication webappScope, SPSite siteScope, SPWeb webScope, Guid featid, Guid solutionId, Guid? solutionWebId, SPSolutionLevel solutionLevel, SPFeatureDefinition featdef, Version version, SPFeatureFlags flags, SPFeaturePropertyCollection props, SPUserSolutionDelayLoadInformation solutionDelayLoadInformation)
	{
		m_scope = scope;
		m_svc = svcScope;
		m_webapp = webappScope;
		m_site = siteScope;
		m_web = webScope;
		m_featid = featid;
		m_featdef = featdef;
		m_solutionId = solutionId;
		m_solutionWebId = solutionWebId;
		m_solutionLevel = solutionLevel;
		m_version = version;
		SetFeatureFlags(flags);
		m_props = props;
		m_solutionDelayLoadInformation = solutionDelayLoadInformation;
		if (m_props != null)
		{
			m_props.Feature = this;
		}
		if (m_scope == SPFeatureScope.Site)
		{
			m_urlScope = m_site.Url;
			m_svc = (SPWebService)m_site.WebApplication.Parent;
			m_contextCompatibilityLevel = m_site.CompatibilityLevel;
		}
		else if (m_scope == SPFeatureScope.Web)
		{
			m_urlScope = m_web.Url;
			m_svc = (SPWebService)m_web.Site.WebApplication.Parent;
			m_contextCompatibilityLevel = m_web.Site.CompatibilityLevel;
		}
		else if (m_scope == SPFeatureScope.WebApplication)
		{
			m_svc = (SPWebService)m_webapp.Parent;
			m_admfeat = new SPAdminFeature(m_webapp, this, m_webapp.Id);
			m_contextCompatibilityLevel = 15;
		}
		else
		{
			m_admfeat = new SPAdminFeature(m_svc, this, Guid.Empty);
			m_contextCompatibilityLevel = 15;
		}
	}

	internal void RuntimeUpgrade()
	{
		try
		{
			SPFeatureDefinition quickDefinition = QuickDefinition;
			if ((m_scope == SPFeatureScope.Web || m_scope == SPFeatureScope.Site) && m_version != null && quickDefinition != null && quickDefinition.Version != null && m_version < quickDefinition.Version && quickDefinition.ExpFeatureFlightOn)
			{
				SPSite site = m_site;
				if (site == null && m_web != null)
				{
					site = m_web.Site;
				}
				if (site != null && site.ContentDatabase.SupportsRuntimeFeatureUpgrade && !site.QueuedForUpgrade && !site.DatabaseReadOnly && !site.MaintenanceMode && site.QueuedForUpgradeBuildVersion != site.BuildVersion && site.SchemaVersion.Major > 14)
				{
					ULS.SendTraceTag(4490324u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Runtime Queue site collection for upgrade. Site Url=[{0}], becausae of Feature ID=[{1}]", site.Url, m_featid);
					SPSiteUpgradeManager.QueueSiteForUpgrade(site);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4313613u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Runtime Upgrade Failed with errors {0}.", ex);
		}
	}

	internal SPFeature(SPAdminFeature admfeat)
	{
		if (admfeat.WebAppId == Guid.Empty)
		{
			m_scope = SPFeatureScope.Farm;
			m_svc = admfeat.Farm.Services.GetValue<SPWebService>();
		}
		else
		{
			m_scope = SPFeatureScope.WebApplication;
			m_webapp = (SPWebApplication)admfeat.Farm.GetObject(admfeat.WebAppId);
			m_svc = m_webapp.WebService;
		}
		m_featid = admfeat.FeatureId;
		m_version = admfeat.FeatureVersion;
		m_solutionLevel = SPSolutionLevel.Active;
		SetFeatureFlags(SPFeatureFlags.None);
		m_admfeat = admfeat;
		m_props = new SPFeaturePropertyCollection(this);
		m_props.BuildPropertyCollectionFromXml(admfeat.Properties);
	}

	internal void AddDatabaseFeatureInformation(SPFeaturePropertyCollection props, SPSite site, SPWeb web, bool fForce)
	{
		if (Definition.Scope == SPFeatureScope.Web)
		{
			web.ClearFeatureSessionCache(Definition.Scope);
		}
		else
		{
			site.ClearFeatureSessionCache();
		}
		AddRowToFeaturesTable(props, site, web, fForce);
	}

	internal void UpdateCachedFeatureDefinitionInformation(SPSite site, SPWeb web, bool fForce)
	{
		if (Definition.Scope == SPFeatureScope.Web)
		{
			if (web == null)
			{
				ULS.SendTraceTag(2184130u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Upgrade on Web called without a spWeb.");
				throw new ArgumentNullException("web");
			}
			site = web.Site;
		}
		else if (Definition.Scope == SPFeatureScope.Site)
		{
			web = null;
			if (site == null)
			{
				ULS.SendTraceTag(2184132u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Upgrade on Site called without an SPSite.");
				throw new ArgumentNullException("site");
			}
		}
		CultureInfo cultureInfo = GetCultureInfo(web, site, Scope);
		SPCustomActionElement.UpdateCustomActionsTable(this, site, web, cultureInfo, fForce);
	}

	internal void RemoveDatabaseFeatureInformation(SPSite site, SPWeb web, bool fForce, bool fDefinitionPresent)
	{
		if (!SPSolutionExporter.ContainsGeneratedBySaveAsTemplateProperty(this))
		{
			SPCustomActionElement.DeleteCustomActionsForFeature(this, site, web, fForce);
		}
		RemoveRowFromFeaturesTable(site, web, fForce, fDefinitionPresent);
	}

	private void AddRowToFeaturesTable(SPFeaturePropertyCollection props, SPSite site, SPWeb web, bool fForce)
	{
		SPWeb sPWeb = null;
		SPSecurity.SPOperationCode code;
		if (Definition.Scope == SPFeatureScope.Web)
		{
			sPWeb = web;
			code = SPSecurity.SPOperationCode.ManageWebFeature;
		}
		else
		{
			sPWeb = site.RootWeb;
			code = SPSecurity.SPOperationCode.ManageFeature;
		}
		using (new SPSecurityOnOperationScope(code, sPWeb))
		{
			Guid value = web?.ID ?? Guid.Empty;
			SqlSession sqlSession = site.SqlSession;
			string properties = SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(props);
			CultureInfo culture = CultureInfo.InvariantCulture;
			if (sPWeb != null)
			{
				culture = sPWeb.LanguageCulture;
			}
			string title = Definition.GetTitle(culture);
			string description = Definition.GetDescription(culture);
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ActivateFeature(site.ID, value, DefinitionId, Guid.Empty.Equals(SolutionId) ? ((Guid?)null) : new Guid?(SolutionId), SolutionWebId, (int)SolutionLevel, (int)Flags, Version.ToString(4), properties, title, description, Definition.DisplayName);
			try
			{
				sqlSession.ExecuteNonQuery(sPSqlCommand);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946155620u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", "Feature Activation: Failed to execute SQL query to add Feature to the Features table. The Feature may still appear inactive. Exception: " + ex.ToString());
				if (!fForce)
				{
					throw;
				}
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				HandleActivateError(this, sPSqlCommand.ReturnValue, fForce: false);
			}
		}
	}

	private void RemoveRowFromFeaturesTable(SPSite site, SPWeb web, bool fForce, bool fDefinitionPresent)
	{
		if (fDefinitionPresent)
		{
			SPWeb sPWeb = null;
			SPSecurity.SPOperationCode code;
			if (Definition.Scope == SPFeatureScope.Web)
			{
				sPWeb = web;
				code = SPSecurity.SPOperationCode.ManageWebFeature;
			}
			else
			{
				sPWeb = site.RootWeb;
				code = SPSecurity.SPOperationCode.ManageFeature;
			}
			SPSecurity.ValidateSecurityOnOperation(code, sPWeb);
		}
		Guid value = web?.ID ?? Guid.Empty;
		SqlSession sqlSession = site.SqlSession;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeactivateFeature(site.ID, value, DefinitionId, (int)SolutionLevel);
		try
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946155621u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", "Feature Deactivation: Failed to execute SQL query to remove Feature from the Features table. The Feature may still appear active. Exception: " + ex.ToString());
			if (!fForce)
			{
				throw;
			}
		}
		if (sPSqlCommand.ReturnValue != 0)
		{
			if (sPSqlCommand.ReturnValue == 3)
			{
				ULS.SendTraceTag(946155622u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", "Feature Deactivation: Attempt to delete non-existent entry from the Features table.");
			}
			if (!fForce)
			{
				string text = null;
				string text2 = (fDefinitionPresent ? Definition.DisplayName : SPResource.GetString("Unknown"));
				text = SPResource.GetString("FailedToDeactivateFeature", text2, m_featid, m_urlScope);
				throw new InvalidOperationException(text);
			}
		}
	}

	internal void ProvisionElements(SPElementDefinitionCollection elemdefcoll, SPFeaturePropertyCollection props, SPWebApplication webapp, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
	{
		elemdefcoll.ProvisionElements(props, webapp, site, web, activateFlags, fForce);
	}

	internal void UnprovisionElements(SPElementDefinitionCollection elemdefcoll, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
	{
		try
		{
			elemdefcoll.UnprovisionElements(this, webapp, site, web, fForce);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926048886u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Deactivation: Threw an exception while unprovisioning elements: {0}", ex.ToString());
			if (!fForce)
			{
				throw;
			}
		}
	}

	internal void Activate(SPSite siteParent, SPWeb webParent, SPFeaturePropertyCollection props, SPFeatureActivateFlags activateFlags, bool fForce)
	{
		bool fromRevokedApp = false;
		if (null != Definition && Definition.Scope == SPFeatureScope.Web)
		{
			SPAppFeatureActivationManager.EnsureAppFeatureStatus(webParent, fForce, out fromRevokedApp, Definition);
			if (fromRevokedApp)
			{
				return;
			}
		}
		if (fForce)
		{
			try
			{
				Upgrade(siteParent, webParent, fForce);
			}
			catch
			{
			}
		}
		SPSite sPSite = siteParent;
		SPWeb sPWeb = webParent;
		string text = null;
		if (Definition.Scope == SPFeatureScope.Web)
		{
			text = sPWeb.Url;
			sPSite = sPWeb.Site;
		}
		else if (Definition.Scope == SPFeatureScope.Site)
		{
			text = sPSite.Url;
			sPWeb = null;
		}
		bool flag = false;
		bool flag2 = false;
		string text2 = string.Format(CultureInfo.InvariantCulture, "Feature Activation: Activating Feature '{0}' (ID: '{1}'){2}.", new object[3]
		{
			Definition.DisplayName,
			m_featid,
			string.IsNullOrEmpty(text) ? null : (" at URL " + text)
		});
		ULS.SendTraceTag(943221346u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", text2);
		SPElementDefinitionCollection elemdefcoll = null;
		using SPMonitoredScope scope = new SPMonitoredScope(text2, 60000u, new SPSqlQueryCounter(), new SPRequestUsageCounter(), new SPServiceCallCounter(int.MaxValue), new SPCPUCycleCounter());
		try
		{
			if (!IsAdminScoped)
			{
				try
				{
					AddDatabaseFeatureInformation(props, sPSite, sPWeb, fForce);
					flag = true;
				}
				catch (DuplicateNameException)
				{
					if (!fForce)
					{
						throw;
					}
				}
			}
			CultureInfo cultureInfo = GetCultureInfo(sPWeb, sPSite, m_scope);
			elemdefcoll = Definition.GetElementDefinitions(cultureInfo);
			flag2 = true;
			ProvisionElements(elemdefcoll, props, m_webapp, sPSite, sPWeb, activateFlags, fForce);
			UpdateCachedFeatureDefinitionInformation(sPSite, sPWeb, fForce);
			DoActivationCallout(fActivate: true, fForce);
			ULS.SendTraceTag(926246456u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Feature Activation: Feature '{0}' (ID: '{1}') was activated{2}.", new object[3]
			{
				Definition.DisplayName,
				m_featid,
				IsAdminScoped ? null : (" at URL " + text)
			}));
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("FeatureScope", Convert.ToString(Definition.Scope));
			dictionary.Add("IsAdminScoped", Convert.ToString(IsAdminScoped));
			dictionary.Add("Id", Convert.ToString(Definition.Id));
			dictionary.Add("Url", text);
			Dictionary<string, string> details = dictionary;
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Feature.Enable", DisplayName, details);
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					Guid siteId = Guid.Empty;
					string empty = string.Empty;
					Guid webId = Guid.Empty;
					string webTemplate = string.Empty;
					empty = sPSite.RootWebTemplateId.ToString();
					if (sPSite != null)
					{
						siteId = sPSite.SiteId;
					}
					if (sPWeb != null)
					{
						webId = sPWeb.ID;
						webTemplate = sPWeb.WebTemplate;
					}
					SPFeatureActivationPhase effectiveFeatureActivationPhase = SPFeatureActivationContext.Current.GetEffectiveFeatureActivationPhase(DefinitionId);
					bool isAsynchronousFeatureActivationPhase = SPFeatureActivationContext.Current.IsAsynchronousFeatureActivationPhase;
					SPFeatureActivationUsageProvider.LogUsage(scope, siteId, empty, webId, webTemplate, Definition.DisplayName, m_featid, effectiveFeatureActivationPhase, isAsynchronousFeatureActivationPhase);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(16868552u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Activation Usage Logging threw an exception: {0}", ex2.ToString());
				}
			}
		}
		catch (SPContentTypeValidationException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(926048889u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Activation: Threw an exception, attempting to roll back.  Feature '{0}' (ID: '{1}').  Exception: {2}", Definition.DisplayName, Definition.Id, ex4.ToString());
			if (flag2 && !fForce)
			{
				try
				{
					UnprovisionElements(elemdefcoll, m_webapp, sPSite, sPWeb, fForce: true);
				}
				catch (Exception ex5)
				{
					ULS.SendTraceTag(946155623u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Activation: Activation failed, and roll back of element provisioning also failed.  Feature '{0}' (ID: '{1}').  Exception: {2}", Definition.DisplayName, Definition.Id, ex5.ToString());
				}
			}
			if (flag && !fForce)
			{
				try
				{
					RemoveDatabaseFeatureInformation(sPSite, sPWeb, fForce: true, fDefinitionPresent: true);
				}
				catch (Exception ex6)
				{
					ULS.SendTraceTag(946155624u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Activation: Activation failed, and roll back of activation also failed.  Feature '{0}' (ID: '{1}').  Exception: {2}", Definition.DisplayName, Definition.Id, ex6.ToString());
				}
			}
			if (!fForce)
			{
				throw;
			}
		}
	}

	internal void Deactivate(SPSite siteParent, SPWeb webParent, bool fForce)
	{
		SPSite site = siteParent;
		SPWeb web = webParent;
		string text = null;
		if (webParent != null)
		{
			text = webParent.Url;
			site = webParent.Site;
		}
		else if (siteParent != null)
		{
			text = siteParent.Url;
			web = null;
		}
		if (Definition == null)
		{
			ULS.SendTraceTag(943221347u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Feature Deactivation: No feature definition was found for feature with ID '{0}'; the feature is not installed. Deactivating with best effort only{1}.", new object[2]
			{
				m_featid,
				IsAdminScoped ? null : (" at URL " + text)
			}));
			if (!fForce)
			{
				throw new ArgumentException(SPResource.GetString("FeatureNotInstalledDeactivateFailed", m_featid));
			}
			if (!IsAdminScoped)
			{
				try
				{
					RemoveDatabaseFeatureInformation(site, web, fForce, fDefinitionPresent: false);
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(929456487u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Deactivation: Threw an exception in removing row, feature with ID '{0}'.  Exception: {1}", m_featid, ex.ToString());
					throw;
				}
			}
			return;
		}
		ULS.SendTraceTag(943157299u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Feature Deactivation: Deactivating Feature '{0}' (ID: '{1}'){2}.", new object[3]
		{
			Definition.DisplayName,
			m_featid,
			IsAdminScoped ? null : (" at URL " + text)
		}));
		try
		{
			DoActivationCallout(fActivate: false, fForce);
			CultureInfo cultureInfo = GetCultureInfo(web, site, m_scope);
			SPElementDefinitionCollection elementDefinitions = Definition.GetElementDefinitions(cultureInfo);
			UnprovisionElements(elementDefinitions, m_webapp, site, web, fForce);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(943157300u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Deactivation: callout or unprovisioning elements threw an exception.  Feature '{0}' (ID: '{1}').  Exception: {2}", Definition.DisplayName, Definition.Id, ex2.ToString());
			if (!fForce)
			{
				throw;
			}
		}
		try
		{
			if (!IsAdminScoped)
			{
				RemoveDatabaseFeatureInformation(site, web, fForce, fDefinitionPresent: true);
			}
			ULS.SendTraceTag(926246497u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Feature Deactivation: Feature '{0}' (ID: '{1}') was deactivated{2}.", new object[3]
			{
				Definition.DisplayName,
				m_featid,
				IsAdminScoped ? null : (" at URL " + text)
			}));
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("FeatureScope", Convert.ToString(Definition.Scope));
			dictionary.Add("IsAdminScoped", Convert.ToString(IsAdminScoped));
			dictionary.Add("Id", Convert.ToString(Definition.Id));
			dictionary.Add("Url", text);
			Dictionary<string, string> details = dictionary;
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Feature.Disable", DisplayName, details);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(946155625u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Deactivation: Threw an exception in removing row  Feature '{0}' (ID: '{1}').  Exception: {2}", Definition.DisplayName, Definition.Id, ex3.ToString());
			throw;
		}
		Definition.SPFeatureDefinitionContext.Invalidate(Definition, "feature.xml", CultureInfo.InvariantCulture);
		CultureInfo cultureInfo2 = Definition.GetCultureInfo(web, site, Definition.Scope);
		Definition.SPFeatureDefinitionContext.Invalidate(Definition, "feature.xml", cultureInfo2);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
	public IEnumerable<Exception> Upgrade(bool force)
	{
		return Upgrade(m_site, m_web, force);
	}

	private IEnumerable<Exception> Upgrade(SPSite site, SPWeb web, bool fForce)
	{
		try
		{
			IsUpgrading = true;
			if (null == Definition)
			{
				ULS.SendTraceTag(1439695u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Upgrade called on orphaned feature. DefinitionId: {0} SolutionId: {1} SolutionWebId: {2} SolutionLevel: {3}.", DefinitionId, SolutionId, SolutionWebId, SolutionLevel);
				string strMessage = SPResource.GetString("FeatureUpgradeOnOrphanedFeature", DefinitionId);
				throw new SPException(strMessage);
			}
			return Definition.Upgrade(this, m_svc, m_webapp, site, web, fForce);
		}
		finally
		{
			IsUpgrading = false;
		}
	}

	internal void HandleProvisioningException(Exception e, bool force)
	{
		if (IsUpgrading)
		{
			HandleUpgradeException(e, continueUpgrade: true, markAsUpgraded: false, force);
		}
		else if (!force)
		{
			throw e;
		}
	}

	internal void HandleUpgradeException(Exception e, bool continueUpgrade, bool markAsUpgraded, bool force)
	{
		if (!IsUpgrading)
		{
			throw new InvalidOperationException();
		}
		if (e is SPFeatureUpgradeFatalErrorException)
		{
			continueUpgrade = false;
			markAsUpgraded = false;
		}
		else if (e is SPFeatureUpgradeInformativeWarningException)
		{
			continueUpgrade = true;
			markAsUpgraded = true;
		}
		ULS.SendTraceTag(1731225466u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Feature Upgrade: " + ((continueUpgrade && markAsUpgraded) ? "Warning" : "Error") + " exception thrown upgrading {0} {1}: {2}", new object[3]
		{
			Definition.NameAndIdString,
			ScopeAndLocationString,
			e.ToString()
		}));
		if (continueUpgrade)
		{
			if (m_upgradeExceptions == null)
			{
				m_upgradeExceptions = new List<Exception>(2);
			}
			m_upgradeExceptions.Add(e);
			if (!markAsUpgraded && !force)
			{
				m_updateVersion = false;
			}
		}
		else if (!force)
		{
			throw e;
		}
	}

	internal void UpdateFeatureVersion(bool fForce)
	{
		if (!m_updateVersion)
		{
			return;
		}
		try
		{
			if (IsAdminScoped)
			{
				if (m_admfeat.FeatureVersion < Definition.Version)
				{
					Version = Definition.Version;
					m_admfeat.FeatureVersion = Definition.Version;
					m_admfeat.Update();
				}
			}
			else
			{
				if (Version >= Definition.Version)
				{
					return;
				}
				m_version = Definition.Version;
				SPSite sPSite = null;
				SPWeb sPWeb = null;
				Guid value;
				SPSecurity.SPOperationCode code;
				if (Definition.Scope == SPFeatureScope.Web)
				{
					sPSite = m_web.Site;
					value = m_web.ID;
					sPWeb = m_web;
					code = SPSecurity.SPOperationCode.ManageWebFeature;
				}
				else
				{
					sPSite = m_site;
					value = Guid.Empty;
					sPWeb = sPSite.RootWeb;
					code = SPSecurity.SPOperationCode.ManageFeature;
				}
				using (new SPSecurityOnOperationScope(code, sPWeb))
				{
					SqlSession sqlSession = sPSite.SqlSession;
					using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateFeatureVersion(sPSite.ID, value, DefinitionId, (int)SolutionLevel, Definition.Version.ToString(4));
					sqlSession.ExecuteNonQuery(sPSqlCommand);
					if (sPSqlCommand.ReturnValue != 0)
					{
						throw new SPException(SPResource.GetString("FeatureUpgradeInvalidSiteWebFeature"));
					}
					return;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963014261u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Feature Upgrade: Exception thrown updating content database with new version number for {0} {1}: {2}", new object[3] { Definition.NameAndIdString, ScopeAndLocationString, ex.Message }));
			if (!fForce)
			{
				throw;
			}
		}
	}

	internal static SPFeatureScope StringToScope(string scope)
	{
		switch (scope)
		{
		case "Farm":
			return SPFeatureScope.Farm;
		case "WebApplication":
		case "WssWebApplication":
			return SPFeatureScope.WebApplication;
		case "Site":
			return SPFeatureScope.Site;
		case "Web":
			return SPFeatureScope.Web;
		default:
			throw new ArgumentException(SPResource.GetString("InvalidFeatureScope", scope));
		}
	}

	internal static void HandleActivateError(SPFeature featError, int iRetVal, bool fForce)
	{
		switch (iRetVal)
		{
		case 80:
		{
			string text = SPResource.GetString("FeatureAlreadyActivated", featError.Definition.DisplayName, featError.DefinitionId, featError.ScopeUrl);
			ULS.SendTraceTag(926246453u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", text);
			throw new DuplicateNameException(text);
		}
		case 3:
			ULS.SendTraceTag(926246454u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", "Feature Activation: The web or site was not found.");
			break;
		case 1168:
			ULS.SendTraceTag(926246455u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", "Feature Activation: Insertion into the Features table failed.");
			break;
		}
		if (!fForce)
		{
			throw new InvalidOperationException(SPResource.GetString("FailedToActivateFeature", featError.Definition.DisplayName, featError.DefinitionId, featError.ScopeUrl));
		}
	}

	internal void CommitProperties()
	{
		if (m_props != null)
		{
			string xmlProperties = SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(m_props);
			CommitPropertiesFromXml(xmlProperties);
		}
	}

	internal void SerializeAsXml(ref StringBuilder sbxml)
	{
		string value = DefinitionId.ToString("D");
		string value2 = SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(Properties);
		sbxml.Append("<Feature ID=\"");
		sbxml.Append(value);
		sbxml.Append("\" Version=\"");
		sbxml.Append(Version.ToString(4));
		if (string.IsNullOrEmpty(value2))
		{
			sbxml.Append("\" />");
			return;
		}
		sbxml.Append("\">\n");
		sbxml.Append(value2);
		sbxml.Append("</Feature>");
	}

	internal static SPFeature ActivateDeactivateFeatureAtScope(bool fActivate, Guid featid, SPFeatureDefinition featdef, string urlScope, bool fForce)
	{
		SPFeature sPFeature = null;
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			throw new InvalidOperationException(SPResource.GetString("NoFarmObject"));
		}
		if (featdef == null)
		{
			if (!fActivate && fForce)
			{
				TryForceDeactivateFeatureAnyway(featid, urlScope);
				return null;
			}
			string name = (fActivate ? "FeatureNotInstalledActivateFailed" : "FeatureNotInstalledDeactivateFailed");
			throw new InvalidOperationException(SPResource.GetString(name, featid));
		}
		if (featdef.Scope != SPFeatureScope.Farm && string.IsNullOrEmpty(urlScope))
		{
			string name2 = (fActivate ? "FeatureUrlNotSpecifiedActivationFailed" : "FeatureUrlNotSpecifiedDeactivationFailed");
			string message = SPResource.GetString(name2, featid);
			throw new ArgumentException(message);
		}
		return featdef.Scope switch
		{
			SPFeatureScope.Farm => ActivateDeactivateFeatureAtFarm(fActivate, fEnsure: false, featid, featdef, fForce), 
			SPFeatureScope.WebApplication => ActivateDeactivateFeatureAtWebApplication(fActivate, fEnsure: false, featid, featdef, urlScope, fForce), 
			SPFeatureScope.Site => ActivateDeactivateFeatureAtSite(fActivate, fEnsure: false, featid, featdef, urlScope, null, fForce), 
			SPFeatureScope.Web => ActivateDeactivateFeatureAtWeb(fActivate, fEnsure: false, featid, featdef, urlScope, null, fForce), 
			_ => throw new NotImplementedException(), 
		};
	}

	internal static SPFeature ActivateDeactivateFeatureAtFarm(bool fActivate, bool fEnsure, Guid featid, SPFeatureDefinition featdef, bool fForce)
	{
		SPWebService value = SPFarm.Local.Services.GetValue<SPWebService>(SPConstants.DefaultLocalObjectName);
		SPFeature result = null;
		if (fActivate)
		{
			if (!fEnsure || value.Features[featid] == null)
			{
				result = value.Features.AddInternal(featdef, null, null, SPFeatureActivateFlags.Activate, fForce, fMarkOnly: false);
			}
		}
		else if (!fEnsure || value.Features[featid] != null)
		{
			value.Features.Remove(featid, fForce);
		}
		return result;
	}

	internal static SPFeature ActivateDeactivateFeatureAtWebApplication(bool fActivate, bool fEnsure, Guid featid, SPFeatureDefinition featdef, string urlScope, bool fForce)
	{
		SPWebApplication sPWebApplication = null;
		SPWebApplication sPWebApplication2 = SPWebApplication.Lookup(new Uri(urlScope));
		if (sPWebApplication2 != null)
		{
			sPWebApplication = sPWebApplication2;
			SPFeature result = null;
			if (fActivate)
			{
				if (!fEnsure || sPWebApplication.Features[featid] == null)
				{
					result = sPWebApplication.Features.AddInternal(featdef, null, null, SPFeatureActivateFlags.Activate, fForce, fMarkOnly: false);
				}
			}
			else if (!fEnsure || sPWebApplication.Features[featid] != null)
			{
				sPWebApplication.Features.Remove(featid, fForce);
			}
			return result;
		}
		throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", urlScope));
	}

	internal static SPFeature ActivateDeactivateFeatureAtSite(bool fActivate, bool fEnsure, Guid featid, SPFeatureDefinition featdef, string urlScope, string sProperties, bool fForce)
	{
		SPSite sPSite = new SPSite(urlScope);
		string serverRelUrlFromFullUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(urlScope);
		SPWeb sPWeb = sPSite.OpenWeb(serverRelUrlFromFullUrl, requireExactUrl: true);
		SPFeature result = null;
		try
		{
			if (!sPWeb.IsRootWeb)
			{
				throw new SPException(SPResource.GetString("FeatureActivateDeactivateScopeAmbiguous", sPSite.Url));
			}
			sPSite.AdministratorOperationMode = true;
			if (fActivate)
			{
				if (!fEnsure || sPSite.Features[featid] == null)
				{
					SPFeaturePropertyCollection sPFeaturePropertyCollection = new SPFeaturePropertyCollection(null);
					sPFeaturePropertyCollection.BuildPropertyCollectionFromXml(sProperties);
					result = sPSite.Features.AddInternal(featdef, null, sPFeaturePropertyCollection, SPFeatureActivateFlags.Activate, fForce, fMarkOnly: false);
				}
			}
			else if (!fEnsure || sPSite.Features[featid] != null)
			{
				sPSite.Features.Remove(featid, fForce);
			}
		}
		finally
		{
			sPSite?.Dispose();
			sPWeb?.Dispose();
		}
		return result;
	}

	internal static SPFeature ActivateDeactivateFeatureAtWeb(bool fActivate, bool fEnsure, Guid featid, SPFeatureDefinition featdef, string urlScope, string sProperties, bool fForce)
	{
		SPSite sPSite = new SPSite(urlScope);
		SPWeb sPWeb = null;
		SPFeature result = null;
		try
		{
			sPSite.AdministratorOperationMode = true;
			sPWeb = sPSite.OpenWeb();
			if (fActivate)
			{
				if (!fEnsure || sPWeb.Features[featid] == null)
				{
					SPFeaturePropertyCollection sPFeaturePropertyCollection = new SPFeaturePropertyCollection(null);
					sPFeaturePropertyCollection.BuildPropertyCollectionFromXml(sProperties);
					result = sPWeb.Features.AddInternal(featdef, null, sPFeaturePropertyCollection, SPFeatureActivateFlags.Activate, fForce, fMarkOnly: false);
				}
			}
			else if (!fEnsure || sPWeb.Features[featid] != null)
			{
				sPWeb.Features.Remove(featid, fForce);
			}
		}
		finally
		{
			sPWeb?.Dispose();
			sPSite?.Dispose();
		}
		return result;
	}

	internal void GetSiteAndWeb(out SPSite site, out SPWeb web, out bool shouldDisposeSite, out bool shouldDisposeWeb)
	{
		shouldDisposeWeb = (shouldDisposeSite = false);
		if (m_scope != SPFeatureScope.Web && m_scope != SPFeatureScope.Site)
		{
			web = null;
			site = null;
			return;
		}
		if (!SPFarm.Joined)
		{
			if (m_scope == SPFeatureScope.Web)
			{
				web = m_web;
				site = web.Site;
			}
			else
			{
				site = m_site;
				web = null;
			}
			return;
		}
		if (m_site != null && m_site.ContentDatabase != null && !m_site.ContentDatabase.IsAttachedToFarm)
		{
			site = m_site;
		}
		else
		{
			site = new SPSite(m_urlScope);
			shouldDisposeSite = true;
		}
		site.AdministratorOperationMode = true;
		if (m_scope == SPFeatureScope.Web)
		{
			web = site.OpenWeb();
			shouldDisposeWeb = true;
		}
		else
		{
			web = null;
		}
	}

	internal static SPFeatureFlags BuildSPFeatureFlagsForDefinition(SPFeatureDefinition featdef)
	{
		SPFeatureFlags result = SPFeatureFlags.None;
		if (featdef.FeatureDefinitionScope == SPFeatureDefinitionScope.Web)
		{
			result = SPFeatureFlags.WebDeployedSolution;
		}
		else if (featdef.FeatureDefinitionScope == SPFeatureDefinitionScope.Site)
		{
			result = SPFeatureFlags.SiteDeployedSolution;
		}
		return result;
	}

	private void SetFeatureFlags(SPFeatureFlags flags)
	{
		m_flags = flags;
		if (SPFeatureFlags.SiteDeployedSolution == (SPFeatureFlags.SiteDeployedSolution & flags))
		{
			m_featureDefinitionScope = SPFeatureDefinitionScope.Site;
		}
		else if (SPFeatureFlags.WebDeployedSolution == (SPFeatureFlags.WebDeployedSolution & flags))
		{
			m_featureDefinitionScope = SPFeatureDefinitionScope.Web;
		}
		else
		{
			m_featureDefinitionScope = SPFeatureDefinitionScope.Farm;
		}
	}

	private CultureInfo GetCultureInfo(SPWeb web, SPSite site, SPFeatureScope scope)
	{
		return scope switch
		{
			SPFeatureScope.Web => web.LanguageCulture, 
			SPFeatureScope.Site => site.RootWeb.LanguageCulture, 
			_ => CultureInfo.CurrentCulture, 
		};
	}

	private void EnsureProperties()
	{
		if (m_props != null)
		{
			return;
		}
		m_props = new SPFeaturePropertyCollection(this);
		string sProperties = null;
		if (m_admfeat != null)
		{
			sProperties = m_admfeat.Properties;
		}
		else
		{
			SPSite sPSite = null;
			SPWeb sPWeb = null;
			SPWeb sPWeb2 = null;
			if (m_scope == SPFeatureScope.Web)
			{
				sPWeb = m_web;
				sPSite = sPWeb.Site;
				sPWeb2 = m_web;
			}
			else
			{
				sPWeb = null;
				sPSite = m_site;
				sPWeb2 = m_site.RootWeb;
			}
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.AccessFeatureListAndProps, sPWeb2))
			{
				Guid value = sPWeb?.ID ?? Guid.Empty;
				SqlSession sqlSession = sPSite.SqlSession;
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetFeatureProperties(sPSite.ID, value, DefinitionId, (int)SolutionLevel);
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand))
				{
					if (sqlDataReader.Read())
					{
						m_dtActivated = (DateTime)sqlDataReader[0];
						sProperties = sqlDataReader[2].ToString();
					}
				}
				if (sPSqlCommand.ReturnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("FailedToGetFeatureProperties", Definition.DisplayName, DefinitionId, m_urlScope));
				}
			}
		}
		m_props.BuildPropertyCollectionFromXml(sProperties);
	}

	private void CommitPropertiesFromXml(string xmlProperties)
	{
		if (m_admfeat != null)
		{
			m_admfeat.CommitPropertiesFromXml(xmlProperties);
			return;
		}
		SPSite site = null;
		SPWeb web = null;
		bool shouldDisposeSite = false;
		bool shouldDisposeWeb = false;
		bool allowUnsafeUpdates = false;
		bool flag = false;
		try
		{
			GetSiteAndWeb(out site, out web, out shouldDisposeSite, out shouldDisposeWeb);
			SPWeb sPWeb = null;
			SPSecurity.SPOperationCode code;
			if (Definition.Scope == SPFeatureScope.Web)
			{
				sPWeb = web;
				code = SPSecurity.SPOperationCode.ManageWebFeature;
				if (web != null && m_web != null)
				{
					allowUnsafeUpdates = web.AllowUnsafeUpdates;
					web.AllowUnsafeUpdates = m_web.AllowUnsafeUpdates;
					flag = true;
				}
			}
			else
			{
				sPWeb = site.RootWeb;
				code = SPSecurity.SPOperationCode.ManageFeature;
			}
			using (new SPSecurityOnOperationScope(code, sPWeb))
			{
				Guid value = web?.ID ?? Guid.Empty;
				SqlSession sqlSession = site.SqlSession;
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateFeatureProperties(site.ID, value, DefinitionId, (int)SolutionLevel, 0, xmlProperties);
				sqlSession.ExecuteNonQuery(sPSqlCommand);
				if (sPSqlCommand.ReturnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("FailedToUpdateFeatureProperties", Definition.DisplayName, DefinitionId, m_urlScope));
				}
			}
		}
		finally
		{
			if (web != null && flag)
			{
				web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			if (web != null && shouldDisposeWeb)
			{
				web.Dispose();
			}
			if (site != null && shouldDisposeSite)
			{
				site.Dispose();
			}
		}
	}

	private static bool TryForceDeactivateFeatureAnyway(Guid featid, string urlScope)
	{
		bool flag = false;
		if (string.IsNullOrEmpty(urlScope))
		{
			try
			{
				ActivateDeactivateFeatureAtFarm(fActivate: false, fEnsure: false, featid, null, fForce: true);
				flag = true;
			}
			catch (InvalidOperationException)
			{
			}
		}
		else
		{
			try
			{
				ActivateDeactivateFeatureAtWebApplication(fActivate: false, fEnsure: false, featid, null, urlScope, fForce: true);
				flag = true;
			}
			catch (InvalidOperationException)
			{
			}
			if (!flag)
			{
				try
				{
					ActivateDeactivateFeatureAtSite(fActivate: false, fEnsure: false, featid, null, urlScope, null, fForce: true);
					flag = true;
				}
				catch (InvalidOperationException)
				{
				}
			}
			if (!flag)
			{
				try
				{
					ActivateDeactivateFeatureAtWeb(fActivate: false, fEnsure: false, featid, null, urlScope, null, fForce: true);
					flag = true;
				}
				catch (InvalidOperationException)
				{
				}
			}
		}
		return flag;
	}

	internal void DoActivationCallout(bool fActivate, bool fForce)
	{
		SPFeatureDefinition definition = Definition;
		string text = "FeatureActivated";
		if (!fActivate)
		{
			text = "FeatureDeactivating";
		}
		if (definition.ReceiverAssembly == null || definition.ReceiverClass == null)
		{
			return;
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, "Calling '{0}' method of SPFeatureReceiver for Feature '{1}' (ID: '{2}').", new object[3] { text, Definition.DisplayName, m_featid });
		ULS.SendTraceTag(926246498u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", text2);
		bool flag = false;
		try
		{
			if (definition.ReceiverObject != null)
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
		if (!flag && definition.SPFeatureDefinitionContext.FeatureDefinitionScope == SPFeatureDefinitionScope.Web)
		{
			return;
		}
		if (!flag && definition.SPFeatureDefinitionContext.FeatureDefinitionScope == SPFeatureDefinitionScope.Site)
		{
			Verify.IsTrueTag(1717908534u, ULSCat.msoulscat_WSS_UserCode, m_scope == SPFeatureScope.Site || m_scope == SPFeatureScope.Web, SPResource.GetString("OnlySiteAndWebScopedFeaturesSupported"));
			SPSite site = ((m_scope == SPFeatureScope.Web) ? m_web.Site : m_site);
			string solutionSignature = definition.SPFeatureDefinitionContext.SolutionSignature;
			SPFeatureCallOutOperation sPFeatureCallOutOperation = SPFeatureCallOutOperation.InvalidOperation;
			sPFeatureCallOutOperation = (fActivate ? SPFeatureCallOutOperation.FeatureActivated : SPFeatureCallOutOperation.FeatureDeactivating);
			definition.DoSPUserFeatureCallout(site, m_web, sPFeatureCallOutOperation, solutionSignature);
			return;
		}
		try
		{
			using SPFeatureReceiverProperties sPFeatureReceiverProperties = new SPFeatureReceiverProperties();
			sPFeatureReceiverProperties.SetFeature(this);
			if (fActivate)
			{
				definition.ReceiverObject.FeatureActivated(sPFeatureReceiverProperties);
			}
			else
			{
				definition.ReceiverObject.FeatureDeactivating(sPFeatureReceiverProperties);
			}
		}
		catch (Exception ex3)
		{
			text2 = string.Format(CultureInfo.InvariantCulture, "Feature receiver assembly '{0}', class '{1}', method '{2}' for feature '{3}' threw an exception: {4}", definition.ReceiverAssembly, definition.ReceiverClass, text, m_featid, ex3.ToString());
			ULS.SendTraceTag(943221357u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", text2);
			if (!fForce)
			{
				throw;
			}
		}
	}

	internal static void AddFeatureIdsToList(CultureInfo ciElements, int compatibilityLevel, SPFeatureCollection featcoll, Type typeElementOfInterest, ref List<SPFeatureDefinition> lstfeatdefs)
	{
		AddFeatureIdsToList(ciElements, compatibilityLevel, featcoll, typeElementOfInterest, querySiteFeatures: false, ref lstfeatdefs);
	}

	internal static void AddFeatureIdsToList(CultureInfo ciElements, int compatibilityLevel, SPFeatureCollection featcoll, Type typeElementOfInterest, bool querySiteFeatures, ref List<SPFeatureDefinition> lstfeatid)
	{
		if (!featcoll.IsAdminScoped)
		{
			featcoll.EnsureFeaturesData();
		}
		foreach (SPFeature item in (IEnumerable<SPFeature>)featcoll)
		{
			if (!querySiteFeatures && ((item.Flags & SPFeatureFlags.SiteDeployedSolution) != SPFeatureFlags.None || (item.Flags & SPFeatureFlags.WebDeployedSolution) != SPFeatureFlags.None))
			{
				continue;
			}
			if (item.Definition == null)
			{
				ULS.SendTraceTag(926246501u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Failed to determine definition for Feature with ID '{0}'.  Skipping this feature for element querying consideration.", new object[1] { item.DefinitionId }));
				continue;
			}
			try
			{
				SPFeatureDefinition sPFeatureDefinition = item.Definition;
				if (compatibilityLevel >= sPFeatureDefinition.CompatibilityLevel)
				{
					goto IL_0128;
				}
				sPFeatureDefinition = item.Definitions.GetFeatureDefinition(sPFeatureDefinition.FeatureId, compatibilityLevel);
				if (!(sPFeatureDefinition == null))
				{
					goto IL_0128;
				}
				ULS.SendTraceTag(923082u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Failed to fallback to the definition of version '{0}' for Feature with ID '{1}'.  Skipping this feature for element querying consideration.", new object[2] { compatibilityLevel, item.DefinitionId }));
				goto end_IL_00a1;
				IL_0128:
				bool flag = false;
				if (sPFeatureDefinition.SupportsLanguage(ciElements) && (typeElementOfInterest == null || sPFeatureDefinition.HasElementType(typeElementOfInterest)))
				{
					flag = true;
				}
				if (flag)
				{
					lstfeatid.Add(sPFeatureDefinition);
				}
				end_IL_00a1:;
			}
			catch (Exception ex)
			{
				if (ex is XmlException ex2)
				{
					ULS.SendTraceTag(946303609u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.", new object[2]
					{
						item.DefinitionId,
						ex2.ToString()
					}));
				}
				else if (!(ex is SPException))
				{
					throw;
				}
			}
		}
	}
}
