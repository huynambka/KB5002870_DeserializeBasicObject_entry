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

namespace Microsoft.SharePoint
{
	// Token: 0x020013C6 RID: 5062
	[ClientCallableType(Name = "Feature", ServerTypeId = "{4e46b28c-e27f-4964-a8d4-fc25658d86d1}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "ObjectUrlPath", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/features({featureid})")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPFeature
	{
		// Token: 0x17003D0B RID: 15627
		// (get) Token: 0x0600CA11 RID: 51729 RVA: 0x0050D3CE File Offset: 0x0050B5CE
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public Guid DefinitionId
		{
			get
			{
				return this.m_featid;
			}
		}

		// Token: 0x17003D0C RID: 15628
		// (get) Token: 0x0600CA12 RID: 51730 RVA: 0x0050D3D6 File Offset: 0x0050B5D6
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		internal string DisplayName
		{
			get
			{
				if (!(this.Definition == null))
				{
					return this.Definition.DisplayName;
				}
				return string.Empty;
			}
		}

		// Token: 0x17003D0D RID: 15629
		// (get) Token: 0x0600CA13 RID: 51731 RVA: 0x0050D3F8 File Offset: 0x0050B5F8
		public object Parent
		{
			get
			{
				switch (this.m_scope)
				{
				case SPFeatureScope.Farm:
					return this.m_svc;
				case SPFeatureScope.WebApplication:
					return this.m_webapp;
				case SPFeatureScope.Site:
					return this.m_site;
				case SPFeatureScope.Web:
					return this.m_web;
				default:
					throw new NotImplementedException();
				}
			}
		}

		// Token: 0x17003D0E RID: 15630
		// (get) Token: 0x0600CA14 RID: 51732 RVA: 0x0050D448 File Offset: 0x0050B648
		internal string ParentName
		{
			get
			{
				switch (this.m_scope)
				{
				case SPFeatureScope.Farm:
					return SPFeatureScope.Farm.ToString();
				case SPFeatureScope.WebApplication:
					return ((SPWebApplication)this.Parent).Name;
				case SPFeatureScope.Site:
				case SPFeatureScope.Web:
					return this.m_urlScope;
				default:
					throw new NotImplementedException();
				}
			}
		}

		// Token: 0x17003D0F RID: 15631
		// (get) Token: 0x0600CA15 RID: 51733 RVA: 0x0050D49D File Offset: 0x0050B69D
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetFeatureCanonicalId(this, this.m_scope, this.Parent);
			}
		}

		// Token: 0x17003D10 RID: 15632
		// (get) Token: 0x0600CA16 RID: 51734 RVA: 0x0050D4B1 File Offset: 0x0050B6B1
		internal Uri ObjectUrlPath
		{
			get
			{
				return SPObjectUrlPath.GetUrlPath(this, this.m_scope, this.Parent);
			}
		}

		// Token: 0x17003D11 RID: 15633
		// (get) Token: 0x0600CA17 RID: 51735 RVA: 0x0050D4C5 File Offset: 0x0050B6C5
		// (set) Token: 0x0600CA18 RID: 51736 RVA: 0x0050D4D3 File Offset: 0x0050B6D3
		public SPFeaturePropertyCollection Properties
		{
			get
			{
				this.EnsureProperties();
				return this.m_props;
			}
			internal set
			{
				this.m_props = value;
				this.CommitProperties();
			}
		}

		// Token: 0x17003D12 RID: 15634
		// (get) Token: 0x0600CA19 RID: 51737 RVA: 0x0050D4E4 File Offset: 0x0050B6E4
		public SPFeatureDefinition Definition
		{
			get
			{
				SPSite spsite = this.m_site;
				if (spsite == null && this.m_web != null)
				{
					spsite = this.m_web.Site;
				}
				int num = ((spsite != null) ? spsite.CompatibilityLevel : 15);
				if (this.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm && this.m_contextCompatibilityLevel != num)
				{
					this.m_contextCompatibilityLevel = num;
					this.m_featdef = null;
				}
				if (this.m_featdef == null)
				{
					this.m_featdef = this.Definitions.GetDefintionForFeatureWithFallback(this, this.m_contextCompatibilityLevel, false);
					null != this.m_featdef;
				}
				return this.m_featdef;
			}
		}

		// Token: 0x17003D13 RID: 15635
		// (get) Token: 0x0600CA1A RID: 51738 RVA: 0x0050D577 File Offset: 0x0050B777
		private SPFeatureDefinition QuickDefinition
		{
			get
			{
				if (this.m_featdef == null)
				{
					this.m_featdef = this.Definitions.GetDefintionForFeatureWithFallback(this, this.m_contextCompatibilityLevel, true);
				}
				return this.m_featdef;
			}
		}

		// Token: 0x17003D14 RID: 15636
		// (get) Token: 0x0600CA1B RID: 51739 RVA: 0x0050D5A8 File Offset: 0x0050B7A8
		internal SPFeatureDefinitionCollection Definitions
		{
			get
			{
				if (this.m_definitions == null)
				{
					if (SPFeatureFlags.SiteDeployedSolution == (SPFeatureFlags.SiteDeployedSolution & this.Flags))
					{
						SPSite spsite = this.m_site;
						if (spsite == null && this.m_web != null)
						{
							spsite = this.m_web.Site;
						}
						this.m_definitions = spsite.FeatureDefinitions;
					}
					else if (SPFeatureFlags.WebDeployedSolution == (SPFeatureFlags.WebDeployedSolution & this.Flags))
					{
						this.m_definitions = this.m_web.FeatureDefinitions;
					}
					else
					{
						this.m_definitions = this.m_svc.Farm.FeatureDefinitions;
					}
				}
				return this.m_definitions;
			}
		}

		// Token: 0x0600CA1C RID: 51740 RVA: 0x0050D630 File Offset: 0x0050B830
		internal bool IsMatchingFeatureDefinition(SPFeatureDefinition featdef, bool ignoreSolutionLevel)
		{
			return this.DefinitionId == featdef.FeatureId && this.SolutionId == featdef.SolutionId && this.SolutionWebId == featdef.SPFeatureDefinitionContext.SolutionWebId && (ignoreSolutionLevel || this.SolutionLevel == featdef.SPFeatureDefinitionContext.SolutionLevel);
		}

		// Token: 0x0600CA1D RID: 51741 RVA: 0x0050D6C4 File Offset: 0x0050B8C4
		internal bool IsFeatureFromSolution(SPUserSolution solution, bool ignoreSolutionLevel)
		{
			return this.IsFeatureFromSolution(solution.SolutionId, solution.SolutionWebId, solution.SolutionLevel, ignoreSolutionLevel);
		}

		// Token: 0x0600CA1E RID: 51742 RVA: 0x0050D6E0 File Offset: 0x0050B8E0
		internal bool IsFeatureFromSolution(Guid solutionId, Guid? solutionWebId, SPSolutionLevel level, bool ignoreSolutionLevel)
		{
			return this.SolutionId == solutionId && this.SolutionWebId == solutionWebId && (ignoreSolutionLevel || this.SolutionLevel == level);
		}

		// Token: 0x17003D15 RID: 15637
		// (get) Token: 0x0600CA1F RID: 51743 RVA: 0x0050D749 File Offset: 0x0050B949
		internal SPFeatureScope Scope
		{
			get
			{
				return this.m_scope;
			}
		}

		// Token: 0x17003D16 RID: 15638
		// (get) Token: 0x0600CA20 RID: 51744 RVA: 0x0050D754 File Offset: 0x0050B954
		// (set) Token: 0x0600CA21 RID: 51745 RVA: 0x0050D7A2 File Offset: 0x0050B9A2
		public Version Version
		{
			get
			{
				if (null == this.m_version)
				{
					SPFeatureDefinition definition = this.Definition;
					if (definition != null)
					{
						this.m_version = definition.Version;
					}
					else
					{
						this.m_version = new Version(0, 0, 0, 0);
					}
				}
				return this.m_version;
			}
			internal set
			{
				this.m_version = value;
			}
		}

		// Token: 0x17003D17 RID: 15639
		// (get) Token: 0x0600CA22 RID: 51746 RVA: 0x0050D7AB File Offset: 0x0050B9AB
		// (set) Token: 0x0600CA23 RID: 51747 RVA: 0x0050D7B3 File Offset: 0x0050B9B3
		private bool IsUpgrading
		{
			get
			{
				return this.m_isUpgrading;
			}
			set
			{
				this.m_isUpgrading = value;
				this.m_upgradeExceptions = null;
				this.m_updateVersion = true;
			}
		}

		// Token: 0x17003D18 RID: 15640
		// (get) Token: 0x0600CA24 RID: 51748 RVA: 0x0050D7CA File Offset: 0x0050B9CA
		// (set) Token: 0x0600CA25 RID: 51749 RVA: 0x0050D7D2 File Offset: 0x0050B9D2
		internal IEnumerable<Exception> UpgradeExceptions
		{
			get
			{
				return this.m_upgradeExceptions;
			}
			set
			{
				this.m_upgradeExceptions = (IList<Exception>)value;
			}
		}

		// Token: 0x17003D19 RID: 15641
		// (get) Token: 0x0600CA26 RID: 51750 RVA: 0x0050D7E0 File Offset: 0x0050B9E0
		public SPFeatureDefinitionScope FeatureDefinitionScope
		{
			get
			{
				return this.m_featureDefinitionScope;
			}
		}

		// Token: 0x17003D1A RID: 15642
		// (get) Token: 0x0600CA27 RID: 51751 RVA: 0x0050D7E8 File Offset: 0x0050B9E8
		internal SPAdminFeature AdminFeature
		{
			get
			{
				return this.m_admfeat;
			}
		}

		// Token: 0x17003D1B RID: 15643
		// (get) Token: 0x0600CA28 RID: 51752 RVA: 0x0050D7F0 File Offset: 0x0050B9F0
		internal string ScopeUrl
		{
			get
			{
				return this.m_urlScope;
			}
		}

		// Token: 0x17003D1C RID: 15644
		// (get) Token: 0x0600CA29 RID: 51753 RVA: 0x0050D7F8 File Offset: 0x0050B9F8
		public DateTime TimeActivated
		{
			get
			{
				this.EnsureProperties();
				return this.m_dtActivated;
			}
		}

		// Token: 0x17003D1D RID: 15645
		// (get) Token: 0x0600CA2A RID: 51754 RVA: 0x0050D806 File Offset: 0x0050BA06
		internal Guid SolutionId
		{
			get
			{
				return this.m_solutionId;
			}
		}

		// Token: 0x17003D1E RID: 15646
		// (get) Token: 0x0600CA2B RID: 51755 RVA: 0x0050D80E File Offset: 0x0050BA0E
		internal SPFeatureFlags Flags
		{
			get
			{
				return this.m_flags;
			}
		}

		// Token: 0x17003D1F RID: 15647
		// (get) Token: 0x0600CA2C RID: 51756 RVA: 0x0050D816 File Offset: 0x0050BA16
		internal Guid? SolutionWebId
		{
			get
			{
				return this.m_solutionWebId;
			}
		}

		// Token: 0x17003D20 RID: 15648
		// (get) Token: 0x0600CA2D RID: 51757 RVA: 0x0050D81E File Offset: 0x0050BA1E
		internal SPSolutionLevel SolutionLevel
		{
			get
			{
				return this.m_solutionLevel;
			}
		}

		// Token: 0x17003D21 RID: 15649
		// (get) Token: 0x0600CA2E RID: 51758 RVA: 0x0050D826 File Offset: 0x0050BA26
		internal SPUserSolutionDelayLoadInformation SolutionDelayLoadInformation
		{
			get
			{
				return this.m_solutionDelayLoadInformation;
			}
		}

		// Token: 0x17003D22 RID: 15650
		// (get) Token: 0x0600CA2F RID: 51759 RVA: 0x0050D82E File Offset: 0x0050BA2E
		// (set) Token: 0x0600CA30 RID: 51760 RVA: 0x0050D836 File Offset: 0x0050BA36
		internal SPFeatureQueryResultCollection ParentQueryResultCollection
		{
			get
			{
				return this.m_SPFeatureQueryResultCollection;
			}
			set
			{
				this.m_SPFeatureQueryResultCollection = value;
			}
		}

		// Token: 0x17003D23 RID: 15651
		// (get) Token: 0x0600CA31 RID: 51761 RVA: 0x0050D840 File Offset: 0x0050BA40
		internal string ScopeAndLocationString
		{
			get
			{
				if (this.m_scopeAndLocationString == null)
				{
					this.m_scopeAndLocationString = string.Format(CultureInfo.InvariantCulture, "in {0} '{1}'", new object[]
					{
						this.Scope.ToString(),
						this.ParentName
					});
				}
				return this.m_scopeAndLocationString;
			}
		}

		// Token: 0x17003D24 RID: 15652
		// (get) Token: 0x0600CA32 RID: 51762 RVA: 0x0050D894 File Offset: 0x0050BA94
		internal int Hash
		{
			get
			{
				if (this.Version != null)
				{
					return this.Version.GetHashCode() ^ this.DefinitionId.GetHashCode();
				}
				return this.DefinitionId.GetHashCode();
			}
		}

		// Token: 0x0600CA33 RID: 51763 RVA: 0x0050D8E4 File Offset: 0x0050BAE4
		[SubsetCallableIncludeInternalMember]
		internal SPFeature(SPFeatureScope scope, SPSite siteScope, SPWeb webScope, Guid featid, Guid solutionId, SPFeatureFlags flags)
			: this(scope, null, null, siteScope, webScope, featid, solutionId, null, SPSolutionLevel.Active, null, null, flags, null, null)
		{
		}

		// Token: 0x0600CA34 RID: 51764 RVA: 0x0050D910 File Offset: 0x0050BB10
		internal SPFeature(SPFeatureDefinition featdef, SPSite siteScope, SPWeb webScope, Version version, SPFeaturePropertyCollection props)
			: this(featdef.Scope, null, null, siteScope, webScope, featdef.FeatureId, (featdef.SPFeatureDefinitionContext.FeatureDefinitionScope != SPFeatureDefinitionScope.Farm) ? featdef.SolutionId : Guid.Empty, featdef.SPFeatureDefinitionContext.SolutionWebId, featdef.SPFeatureDefinitionContext.SolutionLevel, featdef, version, SPFeature.BuildSPFeatureFlagsForDefinition(featdef), props, null)
		{
		}

		// Token: 0x0600CA35 RID: 51765 RVA: 0x0050D970 File Offset: 0x0050BB70
		internal SPFeature(SPFeatureScope scope, SPWebService svcScope, SPWebApplication webappScope, SPSite siteScope, SPWeb webScope, Guid featid, Guid solutionId, Guid? solutionWebId, SPSolutionLevel solutionLevel, SPFeatureDefinition featdef, Version version, SPFeatureFlags flags, SPFeaturePropertyCollection props, SPUserSolutionDelayLoadInformation solutionDelayLoadInformation)
		{
			this.m_scope = scope;
			this.m_svc = svcScope;
			this.m_webapp = webappScope;
			this.m_site = siteScope;
			this.m_web = webScope;
			this.m_featid = featid;
			this.m_featdef = featdef;
			this.m_solutionId = solutionId;
			this.m_solutionWebId = solutionWebId;
			this.m_solutionLevel = solutionLevel;
			this.m_version = version;
			this.SetFeatureFlags(flags);
			this.m_props = props;
			this.m_solutionDelayLoadInformation = solutionDelayLoadInformation;
			if (this.m_props != null)
			{
				this.m_props.Feature = this;
			}
			if (this.m_scope == SPFeatureScope.Site)
			{
				this.m_urlScope = this.m_site.Url;
				this.m_svc = (SPWebService)this.m_site.WebApplication.Parent;
				this.m_contextCompatibilityLevel = this.m_site.CompatibilityLevel;
				return;
			}
			if (this.m_scope == SPFeatureScope.Web)
			{
				this.m_urlScope = this.m_web.Url;
				this.m_svc = (SPWebService)this.m_web.Site.WebApplication.Parent;
				this.m_contextCompatibilityLevel = this.m_web.Site.CompatibilityLevel;
				return;
			}
			if (this.m_scope == SPFeatureScope.WebApplication)
			{
				this.m_svc = (SPWebService)this.m_webapp.Parent;
				this.m_admfeat = new SPAdminFeature(this.m_webapp, this, this.m_webapp.Id);
				this.m_contextCompatibilityLevel = 15;
				return;
			}
			this.m_admfeat = new SPAdminFeature(this.m_svc, this, Guid.Empty);
			this.m_contextCompatibilityLevel = 15;
		}

		// Token: 0x0600CA36 RID: 51766 RVA: 0x0050DB00 File Offset: 0x0050BD00
		internal void RuntimeUpgrade()
		{
			try
			{
				SPFeatureDefinition quickDefinition = this.QuickDefinition;
				if ((this.m_scope == SPFeatureScope.Web || this.m_scope == SPFeatureScope.Site) && this.m_version != null && quickDefinition != null && quickDefinition.Version != null && this.m_version < quickDefinition.Version)
				{
					if (quickDefinition.ExpFeatureFlightOn)
					{
						SPSite spsite = this.m_site;
						if (spsite == null && this.m_web != null)
						{
							spsite = this.m_web.Site;
						}
						if (spsite != null && spsite.ContentDatabase.SupportsRuntimeFeatureUpgrade && !spsite.QueuedForUpgrade && !spsite.DatabaseReadOnly && !spsite.MaintenanceMode && spsite.QueuedForUpgradeBuildVersion != spsite.BuildVersion && spsite.SchemaVersion.Major > 14)
						{
							ULS.SendTraceTag(4490324U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Runtime Queue site collection for upgrade. Site Url=[{0}], becausae of Feature ID=[{1}]", new object[] { spsite.Url, this.m_featid });
							SPSiteUpgradeManager.QueueSiteForUpgrade(spsite);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4313613U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Runtime Upgrade Failed with errors {0}.", new object[] { ex });
			}
		}

		// Token: 0x0600CA37 RID: 51767 RVA: 0x0050DC60 File Offset: 0x0050BE60
		internal SPFeature(SPAdminFeature admfeat)
		{
			if (admfeat.WebAppId == Guid.Empty)
			{
				this.m_scope = SPFeatureScope.Farm;
				this.m_svc = admfeat.Farm.Services.GetValue<SPWebService>();
			}
			else
			{
				this.m_scope = SPFeatureScope.WebApplication;
				this.m_webapp = (SPWebApplication)admfeat.Farm.GetObject(admfeat.WebAppId);
				this.m_svc = this.m_webapp.WebService;
			}
			this.m_featid = admfeat.FeatureId;
			this.m_version = admfeat.FeatureVersion;
			this.m_solutionLevel = SPSolutionLevel.Active;
			this.SetFeatureFlags(SPFeatureFlags.None);
			this.m_admfeat = admfeat;
			this.m_props = new SPFeaturePropertyCollection(this);
			this.m_props.BuildPropertyCollectionFromXml(admfeat.Properties);
		}

		// Token: 0x17003D25 RID: 15653
		// (get) Token: 0x0600CA38 RID: 51768 RVA: 0x0050DD22 File Offset: 0x0050BF22
		internal bool IsAdminScoped
		{
			get
			{
				return this.m_admfeat != null;
			}
		}

		// Token: 0x0600CA39 RID: 51769 RVA: 0x0050DD30 File Offset: 0x0050BF30
		internal void AddDatabaseFeatureInformation(SPFeaturePropertyCollection props, SPSite site, SPWeb web, bool fForce)
		{
			if (this.Definition.Scope == SPFeatureScope.Web)
			{
				web.ClearFeatureSessionCache(this.Definition.Scope);
			}
			else
			{
				site.ClearFeatureSessionCache();
			}
			this.AddRowToFeaturesTable(props, site, web, fForce);
		}

		// Token: 0x0600CA3A RID: 51770 RVA: 0x0050DD64 File Offset: 0x0050BF64
		internal void UpdateCachedFeatureDefinitionInformation(SPSite site, SPWeb web, bool fForce)
		{
			if (this.Definition.Scope == SPFeatureScope.Web)
			{
				if (web == null)
				{
					ULS.SendTraceTag(2184130U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Upgrade on Web called without a spWeb.");
					throw new ArgumentNullException("web");
				}
				site = web.Site;
			}
			else if (this.Definition.Scope == SPFeatureScope.Site)
			{
				web = null;
				if (site == null)
				{
					ULS.SendTraceTag(2184132U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Upgrade on Site called without an SPSite.");
					throw new ArgumentNullException("site");
				}
			}
			CultureInfo cultureInfo = this.GetCultureInfo(web, site, this.Scope);
			SPCustomActionElement.UpdateCustomActionsTable(this, site, web, cultureInfo, fForce);
		}

		// Token: 0x0600CA3B RID: 51771 RVA: 0x0050DDFB File Offset: 0x0050BFFB
		internal void RemoveDatabaseFeatureInformation(SPSite site, SPWeb web, bool fForce, bool fDefinitionPresent)
		{
			if (!SPSolutionExporter.ContainsGeneratedBySaveAsTemplateProperty(this))
			{
				SPCustomActionElement.DeleteCustomActionsForFeature(this, site, web, fForce);
			}
			this.RemoveRowFromFeaturesTable(site, web, fForce, fDefinitionPresent);
		}

		// Token: 0x0600CA3C RID: 51772 RVA: 0x0050DE1C File Offset: 0x0050C01C
		private void AddRowToFeaturesTable(SPFeaturePropertyCollection props, SPSite site, SPWeb web, bool fForce)
		{
			SPWeb spweb;
			SPSecurity.SPOperationCode spoperationCode;
			if (this.Definition.Scope == SPFeatureScope.Web)
			{
				spweb = web;
				spoperationCode = SPSecurity.SPOperationCode.ManageWebFeature;
			}
			else
			{
				spweb = site.RootWeb;
				spoperationCode = SPSecurity.SPOperationCode.ManageFeature;
			}
			using (new SPSecurityOnOperationScope(spoperationCode, spweb))
			{
				Guid guid = ((web != null) ? web.ID : Guid.Empty);
				SqlSession sqlSession = site.SqlSession;
				string text = SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(props);
				CultureInfo cultureInfo = CultureInfo.InvariantCulture;
				if (spweb != null)
				{
					cultureInfo = spweb.LanguageCulture;
				}
				string title = this.Definition.GetTitle(cultureInfo);
				string description = this.Definition.GetDescription(cultureInfo);
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ActivateFeature(new Guid?(site.ID), new Guid?(guid), new Guid?(this.DefinitionId), Guid.Empty.Equals(this.SolutionId) ? null : new Guid?(this.SolutionId), this.SolutionWebId, new int?((int)this.SolutionLevel), new int?((int)this.Flags), this.Version.ToString(4), text, title, description, this.Definition.DisplayName))
				{
					try
					{
						sqlSession.ExecuteNonQuery(spsqlCommand);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(946155620U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { "Feature Activation: Failed to execute SQL query to add Feature to the Features table. The Feature may still appear inactive. Exception: " + ex.ToString() });
						if (!fForce)
						{
							throw;
						}
					}
					if (spsqlCommand.ReturnValue != 0)
					{
						SPFeature.HandleActivateError(this, spsqlCommand.ReturnValue, false);
					}
				}
			}
		}

		// Token: 0x0600CA3D RID: 51773 RVA: 0x0050DFF8 File Offset: 0x0050C1F8
		private void RemoveRowFromFeaturesTable(SPSite site, SPWeb web, bool fForce, bool fDefinitionPresent)
		{
			if (fDefinitionPresent)
			{
				SPWeb spweb;
				SPSecurity.SPOperationCode spoperationCode;
				if (this.Definition.Scope == SPFeatureScope.Web)
				{
					spweb = web;
					spoperationCode = SPSecurity.SPOperationCode.ManageWebFeature;
				}
				else
				{
					spweb = site.RootWeb;
					spoperationCode = SPSecurity.SPOperationCode.ManageFeature;
				}
				SPSecurity.ValidateSecurityOnOperation(spoperationCode, spweb);
			}
			Guid guid = ((web != null) ? web.ID : Guid.Empty);
			SqlSession sqlSession = site.SqlSession;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeactivateFeature(new Guid?(site.ID), new Guid?(guid), new Guid?(this.DefinitionId), new int?((int)this.SolutionLevel)))
			{
				try
				{
					sqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946155621U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { "Feature Deactivation: Failed to execute SQL query to remove Feature from the Features table. The Feature may still appear active. Exception: " + ex.ToString() });
					if (!fForce)
					{
						throw;
					}
				}
				if (spsqlCommand.ReturnValue != 0)
				{
					if (spsqlCommand.ReturnValue == 3)
					{
						ULS.SendTraceTag(946155622U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { "Feature Deactivation: Attempt to delete non-existent entry from the Features table." });
					}
					if (!fForce)
					{
						string text = (fDefinitionPresent ? this.Definition.DisplayName : SPResource.GetString("Unknown", new object[0]));
						string @string = SPResource.GetString("FailedToDeactivateFeature", new object[] { text, this.m_featid, this.m_urlScope });
						throw new InvalidOperationException(@string);
					}
				}
			}
		}

		// Token: 0x0600CA3E RID: 51774 RVA: 0x0050E194 File Offset: 0x0050C394
		internal void ProvisionElements(SPElementDefinitionCollection elemdefcoll, SPFeaturePropertyCollection props, SPWebApplication webapp, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
		{
			elemdefcoll.ProvisionElements(props, webapp, site, web, activateFlags, fForce);
		}

		// Token: 0x0600CA3F RID: 51775 RVA: 0x0050E1A8 File Offset: 0x0050C3A8
		internal void UnprovisionElements(SPElementDefinitionCollection elemdefcoll, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
		{
			try
			{
				elemdefcoll.UnprovisionElements(this, webapp, site, web, fForce);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(926048886U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Deactivation: Threw an exception while unprovisioning elements: {0}", new object[] { ex.ToString() });
				if (!fForce)
				{
					throw;
				}
			}
		}

		// Token: 0x0600CA40 RID: 51776 RVA: 0x0050E204 File Offset: 0x0050C404
		internal void Activate(SPSite siteParent, SPWeb webParent, SPFeaturePropertyCollection props, SPFeatureActivateFlags activateFlags, bool fForce)
		{
			bool flag = false;
			if (null != this.Definition && this.Definition.Scope == SPFeatureScope.Web)
			{
				SPAppFeatureActivationManager.EnsureAppFeatureStatus(webParent, fForce, out flag, this.Definition);
				if (flag)
				{
					return;
				}
			}
			if (fForce)
			{
				try
				{
					this.Upgrade(siteParent, webParent, fForce);
				}
				catch
				{
				}
			}
			SPSite spsite = siteParent;
			SPWeb spweb = webParent;
			string text = null;
			if (this.Definition.Scope == SPFeatureScope.Web)
			{
				text = spweb.Url;
				spsite = spweb.Site;
			}
			else if (this.Definition.Scope == SPFeatureScope.Site)
			{
				text = spsite.Url;
				spweb = null;
			}
			bool flag2 = false;
			bool flag3 = false;
			string text2 = string.Format(CultureInfo.InvariantCulture, "Feature Activation: Activating Feature '{0}' (ID: '{1}'){2}.", new object[]
			{
				this.Definition.DisplayName,
				this.m_featid,
				string.IsNullOrEmpty(text) ? null : (" at URL " + text)
			});
			ULS.SendTraceTag(943221346U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { text2 });
			SPElementDefinitionCollection spelementDefinitionCollection = null;
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope(text2, 60000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter(),
				new SPServiceCallCounter(int.MaxValue),
				new SPCPUCycleCounter()
			}))
			{
				try
				{
					if (!this.IsAdminScoped)
					{
						try
						{
							this.AddDatabaseFeatureInformation(props, spsite, spweb, fForce);
							flag2 = true;
						}
						catch (DuplicateNameException)
						{
							if (!fForce)
							{
								throw;
							}
						}
					}
					CultureInfo cultureInfo = this.GetCultureInfo(spweb, spsite, this.m_scope);
					spelementDefinitionCollection = this.Definition.GetElementDefinitions(cultureInfo);
					flag3 = true;
					this.ProvisionElements(spelementDefinitionCollection, props, this.m_webapp, spsite, spweb, activateFlags, fForce);
					this.UpdateCachedFeatureDefinitionInformation(spsite, spweb, fForce);
					this.DoActivationCallout(true, fForce);
					ULS.SendTraceTag(926246456U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Feature Activation: Feature '{0}' (ID: '{1}') was activated{2}.", new object[]
					{
						this.Definition.DisplayName,
						this.m_featid,
						this.IsAdminScoped ? null : (" at URL " + text)
					}) });
					Dictionary<string, string> dictionary = new Dictionary<string, string>
					{
						{
							"FeatureScope",
							Convert.ToString(this.Definition.Scope)
						},
						{
							"IsAdminScoped",
							Convert.ToString(this.IsAdminScoped)
						},
						{
							"Id",
							Convert.ToString(this.Definition.Id)
						},
						{ "Url", text }
					};
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Feature.Enable", this.DisplayName, dictionary);
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							Guid guid = Guid.Empty;
							string text3 = string.Empty;
							Guid guid2 = Guid.Empty;
							string text4 = string.Empty;
							text3 = spsite.RootWebTemplateId.ToString();
							if (spsite != null)
							{
								guid = spsite.SiteId;
							}
							if (spweb != null)
							{
								guid2 = spweb.ID;
								text4 = spweb.WebTemplate;
							}
							SPFeatureActivationPhase effectiveFeatureActivationPhase = SPFeatureActivationContext.Current.GetEffectiveFeatureActivationPhase(this.DefinitionId);
							bool isAsynchronousFeatureActivationPhase = SPFeatureActivationContext.Current.IsAsynchronousFeatureActivationPhase;
							SPFeatureActivationUsageProvider.LogUsage(spmonitoredScope, guid, text3, guid2, text4, this.Definition.DisplayName, this.m_featid, effectiveFeatureActivationPhase, isAsynchronousFeatureActivationPhase);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(16868552U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Activation Usage Logging threw an exception: {0}", new object[] { ex.ToString() });
						}
					}
				}
				catch (SPContentTypeValidationException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(926048889U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Activation: Threw an exception, attempting to roll back.  Feature '{0}' (ID: '{1}').  Exception: {2}", new object[]
					{
						this.Definition.DisplayName,
						this.Definition.Id,
						ex2.ToString()
					});
					if (flag3 && !fForce)
					{
						try
						{
							this.UnprovisionElements(spelementDefinitionCollection, this.m_webapp, spsite, spweb, true);
						}
						catch (Exception ex3)
						{
							ULS.SendTraceTag(946155623U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Activation: Activation failed, and roll back of element provisioning also failed.  Feature '{0}' (ID: '{1}').  Exception: {2}", new object[]
							{
								this.Definition.DisplayName,
								this.Definition.Id,
								ex3.ToString()
							});
						}
					}
					if (flag2 && !fForce)
					{
						try
						{
							this.RemoveDatabaseFeatureInformation(spsite, spweb, true, true);
						}
						catch (Exception ex4)
						{
							ULS.SendTraceTag(946155624U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Activation: Activation failed, and roll back of activation also failed.  Feature '{0}' (ID: '{1}').  Exception: {2}", new object[]
							{
								this.Definition.DisplayName,
								this.Definition.Id,
								ex4.ToString()
							});
						}
					}
					if (!fForce)
					{
						throw;
					}
				}
			}
		}

		// Token: 0x0600CA41 RID: 51777 RVA: 0x0050E7AC File Offset: 0x0050C9AC
		internal void Deactivate(SPSite siteParent, SPWeb webParent, bool fForce)
		{
			SPSite spsite = siteParent;
			SPWeb spweb = webParent;
			string text = null;
			if (webParent != null)
			{
				text = webParent.Url;
				spsite = webParent.Site;
			}
			else if (siteParent != null)
			{
				text = siteParent.Url;
				spweb = null;
			}
			if (!(this.Definition == null))
			{
				ULS.SendTraceTag(943157299U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Feature Deactivation: Deactivating Feature '{0}' (ID: '{1}'){2}.", new object[]
				{
					this.Definition.DisplayName,
					this.m_featid,
					this.IsAdminScoped ? null : (" at URL " + text)
				}));
				try
				{
					this.DoActivationCallout(false, fForce);
					CultureInfo cultureInfo = this.GetCultureInfo(spweb, spsite, this.m_scope);
					SPElementDefinitionCollection elementDefinitions = this.Definition.GetElementDefinitions(cultureInfo);
					this.UnprovisionElements(elementDefinitions, this.m_webapp, spsite, spweb, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943157300U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Deactivation: callout or unprovisioning elements threw an exception.  Feature '{0}' (ID: '{1}').  Exception: {2}", new object[]
					{
						this.Definition.DisplayName,
						this.Definition.Id,
						ex.ToString()
					});
					if (!fForce)
					{
						throw;
					}
				}
				try
				{
					if (!this.IsAdminScoped)
					{
						this.RemoveDatabaseFeatureInformation(spsite, spweb, fForce, true);
					}
					ULS.SendTraceTag(926246497U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Feature Deactivation: Feature '{0}' (ID: '{1}') was deactivated{2}.", new object[]
					{
						this.Definition.DisplayName,
						this.m_featid,
						this.IsAdminScoped ? null : (" at URL " + text)
					}) });
					Dictionary<string, string> dictionary = new Dictionary<string, string>
					{
						{
							"FeatureScope",
							Convert.ToString(this.Definition.Scope)
						},
						{
							"IsAdminScoped",
							Convert.ToString(this.IsAdminScoped)
						},
						{
							"Id",
							Convert.ToString(this.Definition.Id)
						},
						{ "Url", text }
					};
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Feature.Disable", this.DisplayName, dictionary);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(946155625U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Deactivation: Threw an exception in removing row  Feature '{0}' (ID: '{1}').  Exception: {2}", new object[]
					{
						this.Definition.DisplayName,
						this.Definition.Id,
						ex2.ToString()
					});
					throw;
				}
				this.Definition.SPFeatureDefinitionContext.Invalidate(this.Definition, "feature.xml", CultureInfo.InvariantCulture);
				CultureInfo cultureInfo2 = this.Definition.GetCultureInfo(spweb, spsite, this.Definition.Scope);
				this.Definition.SPFeatureDefinitionContext.Invalidate(this.Definition, "feature.xml", cultureInfo2);
				return;
			}
			ULS.SendTraceTag(943221347U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Feature Deactivation: No feature definition was found for feature with ID '{0}'; the feature is not installed. Deactivating with best effort only{1}.", new object[]
			{
				this.m_featid,
				this.IsAdminScoped ? null : (" at URL " + text)
			}) });
			if (!fForce)
			{
				throw new ArgumentException(SPResource.GetString("FeatureNotInstalledDeactivateFailed", new object[] { this.m_featid }));
			}
			if (!this.IsAdminScoped)
			{
				try
				{
					this.RemoveDatabaseFeatureInformation(spsite, spweb, fForce, false);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(929456487U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Deactivation: Threw an exception in removing row, feature with ID '{0}'.  Exception: {1}", new object[]
					{
						this.m_featid,
						ex3.ToString()
					});
					throw;
				}
			}
		}

		// Token: 0x0600CA42 RID: 51778 RVA: 0x0050EBC8 File Offset: 0x0050CDC8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
		public IEnumerable<Exception> Upgrade(bool force)
		{
			return this.Upgrade(this.m_site, this.m_web, force);
		}

		// Token: 0x0600CA43 RID: 51779 RVA: 0x0050EBE0 File Offset: 0x0050CDE0
		private IEnumerable<Exception> Upgrade(SPSite site, SPWeb web, bool fForce)
		{
			IEnumerable<Exception> enumerable;
			try
			{
				this.IsUpgrading = true;
				if (null == this.Definition)
				{
					ULS.SendTraceTag(1439695U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Upgrade called on orphaned feature. DefinitionId: {0} SolutionId: {1} SolutionWebId: {2} SolutionLevel: {3}.", new object[] { this.DefinitionId, this.SolutionId, this.SolutionWebId, this.SolutionLevel });
					string @string = SPResource.GetString("FeatureUpgradeOnOrphanedFeature", new object[] { this.DefinitionId });
					throw new SPException(@string);
				}
				enumerable = this.Definition.Upgrade(this, this.m_svc, this.m_webapp, site, web, fForce);
			}
			finally
			{
				this.IsUpgrading = false;
			}
			return enumerable;
		}

		// Token: 0x0600CA44 RID: 51780 RVA: 0x0050ECB8 File Offset: 0x0050CEB8
		internal void HandleProvisioningException(Exception e, bool force)
		{
			if (this.IsUpgrading)
			{
				this.HandleUpgradeException(e, true, false, force);
				return;
			}
			if (!force)
			{
				throw e;
			}
		}

		// Token: 0x0600CA45 RID: 51781 RVA: 0x0050ECD4 File Offset: 0x0050CED4
		internal void HandleUpgradeException(Exception e, bool continueUpgrade, bool markAsUpgraded, bool force)
		{
			if (!this.IsUpgrading)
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
			ULS.SendTraceTag(1731225466U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Feature Upgrade: " + ((continueUpgrade && markAsUpgraded) ? "Warning" : "Error") + " exception thrown upgrading {0} {1}: {2}", new object[]
			{
				this.Definition.NameAndIdString,
				this.ScopeAndLocationString,
				e.ToString()
			}));
			if (continueUpgrade)
			{
				if (this.m_upgradeExceptions == null)
				{
					this.m_upgradeExceptions = new List<Exception>(2);
				}
				this.m_upgradeExceptions.Add(e);
				if (!markAsUpgraded && !force)
				{
					this.m_updateVersion = false;
					return;
				}
			}
			else if (!force)
			{
				throw e;
			}
		}

		// Token: 0x0600CA46 RID: 51782 RVA: 0x0050EDAC File Offset: 0x0050CFAC
		internal void UpdateFeatureVersion(bool fForce)
		{
			if (!this.m_updateVersion)
			{
				return;
			}
			try
			{
				if (this.IsAdminScoped)
				{
					if (this.m_admfeat.FeatureVersion < this.Definition.Version)
					{
						this.Version = this.Definition.Version;
						this.m_admfeat.FeatureVersion = this.Definition.Version;
						this.m_admfeat.Update();
					}
				}
				else if (!(this.Version >= this.Definition.Version))
				{
					this.m_version = this.Definition.Version;
					SPSite spsite;
					Guid guid;
					SPWeb spweb;
					SPSecurity.SPOperationCode spoperationCode;
					if (this.Definition.Scope == SPFeatureScope.Web)
					{
						spsite = this.m_web.Site;
						guid = this.m_web.ID;
						spweb = this.m_web;
						spoperationCode = SPSecurity.SPOperationCode.ManageWebFeature;
					}
					else
					{
						spsite = this.m_site;
						guid = Guid.Empty;
						spweb = spsite.RootWeb;
						spoperationCode = SPSecurity.SPOperationCode.ManageFeature;
					}
					using (new SPSecurityOnOperationScope(spoperationCode, spweb))
					{
						SqlSession sqlSession = spsite.SqlSession;
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateFeatureVersion(new Guid?(spsite.ID), new Guid?(guid), new Guid?(this.DefinitionId), new int?((int)this.SolutionLevel), this.Definition.Version.ToString(4)))
						{
							sqlSession.ExecuteNonQuery(spsqlCommand);
							if (spsqlCommand.ReturnValue != 0)
							{
								throw new SPException(SPResource.GetString("FeatureUpgradeInvalidSiteWebFeature", new object[0]));
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963014261U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Feature Upgrade: Exception thrown updating content database with new version number for {0} {1}: {2}", new object[]
				{
					this.Definition.NameAndIdString,
					this.ScopeAndLocationString,
					ex.Message
				}));
				if (!fForce)
				{
					throw;
				}
			}
		}

		// Token: 0x0600CA47 RID: 51783 RVA: 0x0050EFDC File Offset: 0x0050D1DC
		internal static SPFeatureScope StringToScope(string scope)
		{
			if (scope == "Farm")
			{
				return SPFeatureScope.Farm;
			}
			if (scope == "WebApplication" || scope == "WssWebApplication")
			{
				return SPFeatureScope.WebApplication;
			}
			if (scope == "Site")
			{
				return SPFeatureScope.Site;
			}
			if (scope == "Web")
			{
				return SPFeatureScope.Web;
			}
			throw new ArgumentException(SPResource.GetString("InvalidFeatureScope", new object[] { scope }));
		}

		// Token: 0x0600CA48 RID: 51784 RVA: 0x0050F050 File Offset: 0x0050D250
		internal static void HandleActivateError(SPFeature featError, int iRetVal, bool fForce)
		{
			if (iRetVal == 80)
			{
				string @string = SPResource.GetString("FeatureAlreadyActivated", new object[]
				{
					featError.Definition.DisplayName,
					featError.DefinitionId,
					featError.ScopeUrl
				});
				ULS.SendTraceTag(926246453U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { @string });
				throw new DuplicateNameException(@string);
			}
			if (iRetVal == 3)
			{
				ULS.SendTraceTag(926246454U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { "Feature Activation: The web or site was not found." });
			}
			else if (iRetVal == 1168)
			{
				ULS.SendTraceTag(926246455U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { "Feature Activation: Insertion into the Features table failed." });
			}
			if (!fForce)
			{
				throw new InvalidOperationException(SPResource.GetString("FailedToActivateFeature", new object[]
				{
					featError.Definition.DisplayName,
					featError.DefinitionId,
					featError.ScopeUrl
				}));
			}
		}

		// Token: 0x0600CA49 RID: 51785 RVA: 0x0050F168 File Offset: 0x0050D368
		internal void CommitProperties()
		{
			if (this.m_props != null)
			{
				string text = SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(this.m_props);
				this.CommitPropertiesFromXml(text);
			}
		}

		// Token: 0x0600CA4A RID: 51786 RVA: 0x0050F190 File Offset: 0x0050D390
		internal void SerializeAsXml(ref StringBuilder sbxml)
		{
			string text = this.DefinitionId.ToString("D");
			string text2 = SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(this.Properties);
			sbxml.Append("<Feature ID=\"");
			sbxml.Append(text);
			sbxml.Append("\" Version=\"");
			sbxml.Append(this.Version.ToString(4));
			if (string.IsNullOrEmpty(text2))
			{
				sbxml.Append("\" />");
				return;
			}
			sbxml.Append("\">\n");
			sbxml.Append(text2);
			sbxml.Append("</Feature>");
		}

		// Token: 0x0600CA4B RID: 51787 RVA: 0x0050F230 File Offset: 0x0050D430
		internal static SPFeature ActivateDeactivateFeatureAtScope(bool fActivate, Guid featid, SPFeatureDefinition featdef, string urlScope, bool fForce)
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			if (featdef == null)
			{
				if (!fActivate && fForce)
				{
					SPFeature.TryForceDeactivateFeatureAnyway(featid, urlScope);
					return null;
				}
				string text = (fActivate ? "FeatureNotInstalledActivateFailed" : "FeatureNotInstalledDeactivateFailed");
				throw new InvalidOperationException(SPResource.GetString(text, new object[] { featid }));
			}
			else
			{
				if (featdef.Scope != SPFeatureScope.Farm && string.IsNullOrEmpty(urlScope))
				{
					string text2 = (fActivate ? "FeatureUrlNotSpecifiedActivationFailed" : "FeatureUrlNotSpecifiedDeactivationFailed");
					string @string = SPResource.GetString(text2, new object[] { featid });
					throw new ArgumentException(@string);
				}
				SPFeature spfeature;
				switch (featdef.Scope)
				{
				case SPFeatureScope.Farm:
					spfeature = SPFeature.ActivateDeactivateFeatureAtFarm(fActivate, false, featid, featdef, fForce);
					break;
				case SPFeatureScope.WebApplication:
					spfeature = SPFeature.ActivateDeactivateFeatureAtWebApplication(fActivate, false, featid, featdef, urlScope, fForce);
					break;
				case SPFeatureScope.Site:
					spfeature = SPFeature.ActivateDeactivateFeatureAtSite(fActivate, false, featid, featdef, urlScope, null, fForce);
					break;
				case SPFeatureScope.Web:
					spfeature = SPFeature.ActivateDeactivateFeatureAtWeb(fActivate, false, featid, featdef, urlScope, null, fForce);
					break;
				default:
					throw new NotImplementedException();
				}
				return spfeature;
			}
		}

		// Token: 0x0600CA4C RID: 51788 RVA: 0x0050F358 File Offset: 0x0050D558
		internal static SPFeature ActivateDeactivateFeatureAtFarm(bool fActivate, bool fEnsure, Guid featid, SPFeatureDefinition featdef, bool fForce)
		{
			SPWebService value = SPFarm.Local.Services.GetValue<SPWebService>(SPConstants.DefaultLocalObjectName);
			SPFeature spfeature = null;
			if (fActivate)
			{
				if (!fEnsure || value.Features[featid] == null)
				{
					spfeature = value.Features.AddInternal(featdef, null, null, SPFeatureActivateFlags.Activate, fForce, false);
				}
			}
			else if (!fEnsure || value.Features[featid] != null)
			{
				value.Features.Remove(featid, fForce);
			}
			return spfeature;
		}

		// Token: 0x0600CA4D RID: 51789 RVA: 0x0050F3C8 File Offset: 0x0050D5C8
		internal static SPFeature ActivateDeactivateFeatureAtWebApplication(bool fActivate, bool fEnsure, Guid featid, SPFeatureDefinition featdef, string urlScope, bool fForce)
		{
			SPWebApplication spwebApplication = SPWebApplication.Lookup(new Uri(urlScope));
			if (spwebApplication != null)
			{
				SPWebApplication spwebApplication2 = spwebApplication;
				SPFeature spfeature = null;
				if (fActivate)
				{
					if (!fEnsure || spwebApplication2.Features[featid] == null)
					{
						spfeature = spwebApplication2.Features.AddInternal(featdef, null, null, SPFeatureActivateFlags.Activate, fForce, false);
					}
				}
				else if (!fEnsure || spwebApplication2.Features[featid] != null)
				{
					spwebApplication2.Features.Remove(featid, fForce);
				}
				return spfeature;
			}
			throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", new object[] { urlScope }));
		}

		// Token: 0x0600CA4E RID: 51790 RVA: 0x0050F45C File Offset: 0x0050D65C
		internal static SPFeature ActivateDeactivateFeatureAtSite(bool fActivate, bool fEnsure, Guid featid, SPFeatureDefinition featdef, string urlScope, string sProperties, bool fForce)
		{
			SPSite spsite = new SPSite(urlScope);
			string serverRelUrlFromFullUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(urlScope);
			SPWeb spweb = spsite.OpenWeb(serverRelUrlFromFullUrl, true);
			SPFeature spfeature = null;
			try
			{
				if (!spweb.IsRootWeb)
				{
					throw new SPException(SPResource.GetString("FeatureActivateDeactivateScopeAmbiguous", new object[] { spsite.Url }));
				}
				spsite.AdministratorOperationMode = true;
				if (fActivate)
				{
					if (!fEnsure || spsite.Features[featid] == null)
					{
						SPFeaturePropertyCollection spfeaturePropertyCollection = new SPFeaturePropertyCollection(null);
						spfeaturePropertyCollection.BuildPropertyCollectionFromXml(sProperties);
						spfeature = spsite.Features.AddInternal(featdef, null, spfeaturePropertyCollection, SPFeatureActivateFlags.Activate, fForce, false);
					}
				}
				else if (!fEnsure || spsite.Features[featid] != null)
				{
					spsite.Features.Remove(featid, fForce);
				}
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
				if (spweb != null)
				{
					spweb.Dispose();
				}
			}
			return spfeature;
		}

		// Token: 0x0600CA4F RID: 51791 RVA: 0x0050F538 File Offset: 0x0050D738
		internal static SPFeature ActivateDeactivateFeatureAtWeb(bool fActivate, bool fEnsure, Guid featid, SPFeatureDefinition featdef, string urlScope, string sProperties, bool fForce)
		{
			SPSite spsite = new SPSite(urlScope);
			SPWeb spweb = null;
			SPFeature spfeature = null;
			try
			{
				spsite.AdministratorOperationMode = true;
				spweb = spsite.OpenWeb();
				if (fActivate)
				{
					if (!fEnsure || spweb.Features[featid] == null)
					{
						SPFeaturePropertyCollection spfeaturePropertyCollection = new SPFeaturePropertyCollection(null);
						spfeaturePropertyCollection.BuildPropertyCollectionFromXml(sProperties);
						spfeature = spweb.Features.AddInternal(featdef, null, spfeaturePropertyCollection, SPFeatureActivateFlags.Activate, fForce, false);
					}
				}
				else if (!fEnsure || spweb.Features[featid] != null)
				{
					spweb.Features.Remove(featid, fForce);
				}
			}
			finally
			{
				if (spweb != null)
				{
					spweb.Dispose();
				}
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
			return spfeature;
		}

		// Token: 0x0600CA50 RID: 51792 RVA: 0x0050F5DC File Offset: 0x0050D7DC
		internal void GetSiteAndWeb(out SPSite site, out SPWeb web, out bool shouldDisposeSite, out bool shouldDisposeWeb)
		{
			shouldDisposeWeb = (shouldDisposeSite = false);
			if (this.m_scope != SPFeatureScope.Web && this.m_scope != SPFeatureScope.Site)
			{
				web = null;
				site = null;
				return;
			}
			if (!SPFarm.Joined)
			{
				if (this.m_scope == SPFeatureScope.Web)
				{
					web = this.m_web;
					site = web.Site;
					return;
				}
				site = this.m_site;
				web = null;
				return;
			}
			else
			{
				if (this.m_site != null && this.m_site.ContentDatabase != null && !this.m_site.ContentDatabase.IsAttachedToFarm)
				{
					site = this.m_site;
				}
				else
				{
					site = new SPSite(this.m_urlScope);
					shouldDisposeSite = true;
				}
				site.AdministratorOperationMode = true;
				if (this.m_scope == SPFeatureScope.Web)
				{
					web = site.OpenWeb();
					shouldDisposeWeb = true;
					return;
				}
				web = null;
				return;
			}
		}

		// Token: 0x0600CA51 RID: 51793 RVA: 0x0050F6A4 File Offset: 0x0050D8A4
		internal static SPFeatureFlags BuildSPFeatureFlagsForDefinition(SPFeatureDefinition featdef)
		{
			SPFeatureFlags spfeatureFlags = SPFeatureFlags.None;
			if (featdef.FeatureDefinitionScope == SPFeatureDefinitionScope.Web)
			{
				spfeatureFlags = SPFeatureFlags.WebDeployedSolution;
			}
			else if (featdef.FeatureDefinitionScope == SPFeatureDefinitionScope.Site)
			{
				spfeatureFlags = SPFeatureFlags.SiteDeployedSolution;
			}
			return spfeatureFlags;
		}

		// Token: 0x0600CA52 RID: 51794 RVA: 0x0050F6CC File Offset: 0x0050D8CC
		private void SetFeatureFlags(SPFeatureFlags flags)
		{
			this.m_flags = flags;
			if (SPFeatureFlags.SiteDeployedSolution == (SPFeatureFlags.SiteDeployedSolution & flags))
			{
				this.m_featureDefinitionScope = SPFeatureDefinitionScope.Site;
				return;
			}
			if (SPFeatureFlags.WebDeployedSolution == (SPFeatureFlags.WebDeployedSolution & flags))
			{
				this.m_featureDefinitionScope = SPFeatureDefinitionScope.Web;
				return;
			}
			this.m_featureDefinitionScope = SPFeatureDefinitionScope.Farm;
		}

		// Token: 0x0600CA53 RID: 51795 RVA: 0x0050F6F8 File Offset: 0x0050D8F8
		private CultureInfo GetCultureInfo(SPWeb web, SPSite site, SPFeatureScope scope)
		{
			switch (scope)
			{
			case SPFeatureScope.Site:
				return site.RootWeb.LanguageCulture;
			case SPFeatureScope.Web:
				return web.LanguageCulture;
			default:
				return CultureInfo.CurrentCulture;
			}
		}

		// Token: 0x0600CA54 RID: 51796 RVA: 0x0050F734 File Offset: 0x0050D934
		private void EnsureProperties()
		{
			if (this.m_props == null)
			{
				this.m_props = new SPFeaturePropertyCollection(this);
				string text = null;
				if (this.m_admfeat != null)
				{
					text = this.m_admfeat.Properties;
				}
				else
				{
					SPWeb spweb;
					SPSite spsite;
					SPWeb spweb2;
					if (this.m_scope == SPFeatureScope.Web)
					{
						spweb = this.m_web;
						spsite = spweb.Site;
						spweb2 = this.m_web;
					}
					else
					{
						spweb = null;
						spsite = this.m_site;
						spweb2 = this.m_site.RootWeb;
					}
					using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.AccessFeatureListAndProps, spweb2))
					{
						Guid guid = ((spweb != null) ? spweb.ID : Guid.Empty);
						SqlSession sqlSession = spsite.SqlSession;
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetFeatureProperties(new Guid?(spsite.ID), new Guid?(guid), new Guid?(this.DefinitionId), new int?((int)this.SolutionLevel)))
						{
							using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
							{
								if (sqlDataReader.Read())
								{
									this.m_dtActivated = (DateTime)sqlDataReader[0];
									text = sqlDataReader[2].ToString();
								}
							}
							if (spsqlCommand.ReturnValue != 0)
							{
								throw new InvalidOperationException(SPResource.GetString("FailedToGetFeatureProperties", new object[]
								{
									this.Definition.DisplayName,
									this.DefinitionId,
									this.m_urlScope
								}));
							}
						}
					}
				}
				this.m_props.BuildPropertyCollectionFromXml(text);
			}
		}

		// Token: 0x0600CA55 RID: 51797 RVA: 0x0050F8EC File Offset: 0x0050DAEC
		private void CommitPropertiesFromXml(string xmlProperties)
		{
			if (this.m_admfeat != null)
			{
				this.m_admfeat.CommitPropertiesFromXml(xmlProperties);
				return;
			}
			SPSite spsite = null;
			SPWeb spweb = null;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			try
			{
				this.GetSiteAndWeb(out spsite, out spweb, out flag, out flag2);
				SPWeb spweb2;
				SPSecurity.SPOperationCode spoperationCode;
				if (this.Definition.Scope == SPFeatureScope.Web)
				{
					spweb2 = spweb;
					spoperationCode = SPSecurity.SPOperationCode.ManageWebFeature;
					if (spweb != null && this.m_web != null)
					{
						flag3 = spweb.AllowUnsafeUpdates;
						spweb.AllowUnsafeUpdates = this.m_web.AllowUnsafeUpdates;
						flag4 = true;
					}
				}
				else
				{
					spweb2 = spsite.RootWeb;
					spoperationCode = SPSecurity.SPOperationCode.ManageFeature;
				}
				using (new SPSecurityOnOperationScope(spoperationCode, spweb2))
				{
					Guid guid = ((spweb != null) ? spweb.ID : Guid.Empty);
					SqlSession sqlSession = spsite.SqlSession;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateFeatureProperties(new Guid?(spsite.ID), new Guid?(guid), new Guid?(this.DefinitionId), new int?((int)this.SolutionLevel), new int?(0), xmlProperties))
					{
						sqlSession.ExecuteNonQuery(spsqlCommand);
						if (spsqlCommand.ReturnValue != 0)
						{
							throw new InvalidOperationException(SPResource.GetString("FailedToUpdateFeatureProperties", new object[]
							{
								this.Definition.DisplayName,
								this.DefinitionId,
								this.m_urlScope
							}));
						}
					}
				}
			}
			finally
			{
				if (spweb != null && flag4)
				{
					spweb.AllowUnsafeUpdates = flag3;
				}
				if (spweb != null && flag2)
				{
					spweb.Dispose();
				}
				if (spsite != null && flag)
				{
					spsite.Dispose();
				}
			}
		}

		// Token: 0x0600CA56 RID: 51798 RVA: 0x0050FAC4 File Offset: 0x0050DCC4
		private static bool TryForceDeactivateFeatureAnyway(Guid featid, string urlScope)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(urlScope))
			{
				try
				{
					SPFeature.ActivateDeactivateFeatureAtFarm(false, false, featid, null, true);
					return true;
				}
				catch (InvalidOperationException)
				{
					return flag;
				}
			}
			try
			{
				SPFeature.ActivateDeactivateFeatureAtWebApplication(false, false, featid, null, urlScope, true);
				flag = true;
			}
			catch (InvalidOperationException)
			{
			}
			if (!flag)
			{
				try
				{
					SPFeature.ActivateDeactivateFeatureAtSite(false, false, featid, null, urlScope, null, true);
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
					SPFeature.ActivateDeactivateFeatureAtWeb(false, false, featid, null, urlScope, null, true);
					flag = true;
				}
				catch (InvalidOperationException)
				{
				}
			}
			return flag;
		}

		// Token: 0x0600CA57 RID: 51799 RVA: 0x0050FB64 File Offset: 0x0050DD64
		internal void DoActivationCallout(bool fActivate, bool fForce)
		{
			SPFeatureDefinition definition = this.Definition;
			string text = "FeatureActivated";
			if (!fActivate)
			{
				text = "FeatureDeactivating";
			}
			if (definition.ReceiverAssembly != null && definition.ReceiverClass != null)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Calling '{0}' method of SPFeatureReceiver for Feature '{1}' (ID: '{2}').", new object[]
				{
					text,
					this.Definition.DisplayName,
					this.m_featid
				});
				ULS.SendTraceTag(926246498U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { text2 });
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
					Verify.IsTrueTag(1717908534U, ULSCat.msoulscat_WSS_UserCode, this.m_scope == SPFeatureScope.Site || this.m_scope == SPFeatureScope.Web, SPResource.GetString("OnlySiteAndWebScopedFeaturesSupported", new object[0]), new object[0]);
					SPSite spsite = ((this.m_scope == SPFeatureScope.Web) ? this.m_web.Site : this.m_site);
					string solutionSignature = definition.SPFeatureDefinitionContext.SolutionSignature;
					SPFeatureCallOutOperation spfeatureCallOutOperation = (fActivate ? SPFeatureCallOutOperation.FeatureActivated : SPFeatureCallOutOperation.FeatureDeactivating);
					definition.DoSPUserFeatureCallout(spsite, this.m_web, spfeatureCallOutOperation, solutionSignature);
					return;
				}
				try
				{
					using (SPFeatureReceiverProperties spfeatureReceiverProperties = new SPFeatureReceiverProperties())
					{
						spfeatureReceiverProperties.SetFeature(this);
						if (fActivate)
						{
							definition.ReceiverObject.FeatureActivated(spfeatureReceiverProperties);
						}
						else
						{
							definition.ReceiverObject.FeatureDeactivating(spfeatureReceiverProperties);
						}
					}
				}
				catch (Exception ex)
				{
					text2 = string.Format(CultureInfo.InvariantCulture, "Feature receiver assembly '{0}', class '{1}', method '{2}' for feature '{3}' threw an exception: {4}", new object[]
					{
						definition.ReceiverAssembly,
						definition.ReceiverClass,
						text,
						this.m_featid,
						ex.ToString()
					});
					ULS.SendTraceTag(943221357U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { text2 });
					if (!fForce)
					{
						throw;
					}
				}
			}
		}

		// Token: 0x0600CA58 RID: 51800 RVA: 0x0050FDB0 File Offset: 0x0050DFB0
		internal static void AddFeatureIdsToList(CultureInfo ciElements, int compatibilityLevel, SPFeatureCollection featcoll, Type typeElementOfInterest, ref List<SPFeatureDefinition> lstfeatdefs)
		{
			SPFeature.AddFeatureIdsToList(ciElements, compatibilityLevel, featcoll, typeElementOfInterest, false, ref lstfeatdefs);
		}

		// Token: 0x0600CA59 RID: 51801 RVA: 0x0050FDC0 File Offset: 0x0050DFC0
		internal static void AddFeatureIdsToList(CultureInfo ciElements, int compatibilityLevel, SPFeatureCollection featcoll, Type typeElementOfInterest, bool querySiteFeatures, ref List<SPFeatureDefinition> lstfeatid)
		{
			if (!featcoll.IsAdminScoped)
			{
				featcoll.EnsureFeaturesData(false);
			}
			foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)featcoll))
			{
				if (querySiteFeatures || ((spfeature.Flags & SPFeatureFlags.SiteDeployedSolution) == SPFeatureFlags.None && (spfeature.Flags & SPFeatureFlags.WebDeployedSolution) == SPFeatureFlags.None))
				{
					if (spfeature.Definition == null)
					{
						ULS.SendTraceTag(926246501U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Failed to determine definition for Feature with ID '{0}'.  Skipping this feature for element querying consideration.", new object[] { spfeature.DefinitionId }) });
					}
					else
					{
						try
						{
							SPFeatureDefinition spfeatureDefinition = spfeature.Definition;
							if (compatibilityLevel < spfeatureDefinition.CompatibilityLevel)
							{
								spfeatureDefinition = spfeature.Definitions.GetFeatureDefinition(spfeatureDefinition.FeatureId, compatibilityLevel);
								if (spfeatureDefinition == null)
								{
									ULS.SendTraceTag(923082U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Failed to fallback to the definition of version '{0}' for Feature with ID '{1}'.  Skipping this feature for element querying consideration.", new object[] { compatibilityLevel, spfeature.DefinitionId }) });
									continue;
								}
							}
							bool flag = false;
							if (spfeatureDefinition.SupportsLanguage(ciElements) && (typeElementOfInterest == null || spfeatureDefinition.HasElementType(typeElementOfInterest)))
							{
								flag = true;
							}
							if (flag)
							{
								lstfeatid.Add(spfeatureDefinition);
							}
						}
						catch (Exception ex)
						{
							XmlException ex2 = ex as XmlException;
							if (ex2 != null)
							{
								ULS.SendTraceTag(946303609U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.", new object[]
								{
									spfeature.DefinitionId,
									ex2.ToString()
								}) });
							}
							else if (!(ex is SPException))
							{
								throw;
							}
						}
					}
				}
			}
		}

		// Token: 0x0400826C RID: 33388
		internal const string m_msgFeatureActivationElementThrew = "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}";

		// Token: 0x0400826D RID: 33389
		internal const string m_msgFeatureDeactivationElementThrew = "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during deactivation: {4}";

		// Token: 0x0400826E RID: 33390
		private SPFeatureQueryResultCollection m_SPFeatureQueryResultCollection;

		// Token: 0x0400826F RID: 33391
		private Guid m_featid;

		// Token: 0x04008270 RID: 33392
		private SPFeatureDefinition m_featdef;

		// Token: 0x04008271 RID: 33393
		private int m_contextCompatibilityLevel;

		// Token: 0x04008272 RID: 33394
		private SPFeatureScope m_scope;

		// Token: 0x04008273 RID: 33395
		private string m_urlScope;

		// Token: 0x04008274 RID: 33396
		private SPWebService m_svc;

		// Token: 0x04008275 RID: 33397
		private SPWebApplication m_webapp;

		// Token: 0x04008276 RID: 33398
		private SPSite m_site;

		// Token: 0x04008277 RID: 33399
		private SPWeb m_web;

		// Token: 0x04008278 RID: 33400
		private SPAdminFeature m_admfeat;

		// Token: 0x04008279 RID: 33401
		private Version m_version;

		// Token: 0x0400827A RID: 33402
		private bool m_isUpgrading;

		// Token: 0x0400827B RID: 33403
		private bool m_updateVersion;

		// Token: 0x0400827C RID: 33404
		private IList<Exception> m_upgradeExceptions;

		// Token: 0x0400827D RID: 33405
		private Guid m_solutionId;

		// Token: 0x0400827E RID: 33406
		private Guid? m_solutionWebId;

		// Token: 0x0400827F RID: 33407
		private SPSolutionLevel m_solutionLevel;

		// Token: 0x04008280 RID: 33408
		private SPUserSolutionDelayLoadInformation m_solutionDelayLoadInformation;

		// Token: 0x04008281 RID: 33409
		private SPFeatureFlags m_flags;

		// Token: 0x04008282 RID: 33410
		private SPFeatureDefinitionScope m_featureDefinitionScope;

		// Token: 0x04008283 RID: 33411
		private string m_scopeAndLocationString;

		// Token: 0x04008284 RID: 33412
		private SPFeatureDefinitionCollection m_definitions;

		// Token: 0x04008285 RID: 33413
		private SPFeaturePropertyCollection m_props;

		// Token: 0x04008286 RID: 33414
		private DateTime m_dtActivated;
	}
}
