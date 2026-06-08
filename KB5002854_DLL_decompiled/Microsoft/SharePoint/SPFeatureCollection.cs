using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FeatureCollection", CollectionChildItemType = typeof(SPFeature), CollectionIndexerMethodClientName = "GetById", ServerTypeId = "{8b9c0015-193d-4062-8e98-8d23c303eedd}", SampleUrl = "{apiroot}/web/features")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(ICollection))]
[SubsetCallableType]
public sealed class SPFeatureCollection : ICollection, IEnumerable<SPFeature>, IEnumerable
{
	private class SPFeatureCollectionEnumerator : IEnumerator<SPFeature>, IEnumerator, IDisposable
	{
		private SPFeatureCollection m_featcoll;

		private IEnumerator<SPAdminFeature> m_ienumAdmin;

		private int m_ifeat;

		object IEnumerator.Current
		{
			get
			{
				if (m_ienumAdmin != null)
				{
					SPAdminFeature current = m_ienumAdmin.Current;
					return new SPFeature(current);
				}
				return m_featcoll.ItemAtIndex(m_ifeat);
			}
		}

		SPFeature IEnumerator<SPFeature>.Current
		{
			get
			{
				SPFeature sPFeature = ((IEnumerator)this).Current as SPFeature;
				while (sPFeature == null && ((IEnumerator)this).MoveNext())
				{
					sPFeature = ((IEnumerator)this).Current as SPFeature;
				}
				return sPFeature;
			}
		}

		internal SPFeatureCollectionEnumerator(SPFeatureCollection featcoll)
		{
			m_featcoll = featcoll;
			m_ifeat = -1;
			if (featcoll.IsAdminScoped)
			{
				m_ienumAdmin = featcoll.m_admin.GetEnumerator();
			}
		}

		bool IEnumerator.MoveNext()
		{
			if (m_ienumAdmin != null)
			{
				return m_ienumAdmin.MoveNext();
			}
			m_ifeat++;
			if (m_featcoll.IsDirty)
			{
				throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
			}
			return m_ifeat < m_featcoll.Count;
		}

		void IEnumerator.Reset()
		{
			throw new NotImplementedException();
		}

		void IDisposable.Dispose()
		{
			if (m_ienumAdmin != null)
			{
				m_ienumAdmin.Dispose();
			}
		}
	}

	private static readonly Guid DisableOMBug3148128FixKillSwitchGuid = new Guid("107a88a6-835a-4a7c-bd6c-0a67bfca9e53");

	private static readonly string DisableOMBug3148128FixKillSwitchLastModifiedDate = "09/21/2016";

	private static readonly string DisableOMBug3148128FixKillSwitchLabel = "SPFeatureCollection_DisableOMBug3148128FixKillSwitch";

	private SPFeatureScope m_scope;

	private SPSite m_site;

	private SPWeb m_web;

	private List<SPFeature> m_lstfeat;

	private SPAdminFeatureCollection m_admin;

	private SPFeatureBatchActivator m_batchActivator;

	private int m_hash = Guid.Empty.GetHashCode();

	bool ICollection.IsSynchronized
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
		get
		{
			return false;
		}
	}

	object ICollection.SyncRoot
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
		get
		{
			return this;
		}
	}

	internal bool IsAdminScoped => m_admin != null;

	public int Count
	{
		get
		{
			if (IsAdminScoped)
			{
				return m_admin.Count;
			}
			EnsureFeaturesData();
			return m_lstfeat.Count;
		}
	}

	public SPFeature this[Guid featureId]
	{
		[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
		get
		{
			SPFeature result = null;
			if (IsAdminScoped)
			{
				SPAdminFeature sPAdminFeature = m_admin[featureId];
				if (sPAdminFeature != null)
				{
					result = new SPFeature(sPAdminFeature);
				}
			}
			else
			{
				EnsureFeaturesData();
				int ifeatFound = -1;
				result = FindFeature(featureId, out ifeatFound);
			}
			return result;
		}
	}

	internal object ScopeParent
	{
		get
		{
			if (IsAdminScoped)
			{
				return m_admin.ScopeParent;
			}
			if (m_scope == SPFeatureScope.Site)
			{
				return m_site;
			}
			if (m_scope == SPFeatureScope.Web)
			{
				return m_web;
			}
			throw new NotImplementedException();
		}
	}

	internal string GetSiteTemplateInfo
	{
		get
		{
			string result = null;
			if (m_web != null)
			{
				result = m_web.WebTemplate;
			}
			else if (m_site != null && m_site.RootWeb != null)
			{
				result = m_site.RootWeb.WebTemplate;
			}
			else
			{
				Guid guid = Guid.Empty;
				if (m_site != null)
				{
					guid = m_site.SiteId;
				}
				ULS.SendTraceTag(17367704u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Could not get the Site Template for the Site {0}", guid.ToString());
			}
			return result;
		}
	}

	internal string ScopeParentUrl
	{
		get
		{
			if (IsAdminScoped)
			{
				return m_admin.ScopeParentUrl;
			}
			if (m_scope == SPFeatureScope.Site)
			{
				return m_site.Url;
			}
			if (m_scope == SPFeatureScope.Web)
			{
				return m_web.Url;
			}
			throw new NotImplementedException();
		}
	}

	internal SPFeatureScope Scope => m_scope;

	internal SPFeatureBatchActivator BatchActivator
	{
		get
		{
			return m_batchActivator;
		}
		set
		{
			m_batchActivator = value;
		}
	}

	internal bool IsDirty => false;

	internal int Hash
	{
		get
		{
			if (m_hash == Guid.Empty.GetHashCode())
			{
				if (!IsAdminScoped)
				{
					EnsureFeaturesData();
					foreach (SPFeature item in m_lstfeat)
					{
						m_hash ^= item.Hash;
					}
				}
				else
				{
					foreach (SPAdminFeature item2 in m_admin)
					{
						m_hash ^= item2.Hash;
					}
				}
			}
			return m_hash;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
	void ICollection.CopyTo(Array array, int index)
	{
		if (array.Rank != 1 || Count + index > array.Length)
		{
			throw new ArgumentException();
		}
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(ItemAtIndex(i), index + i);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		if (IsDirty)
		{
			Undirty();
		}
		return new SPFeatureCollectionEnumerator(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator<SPFeature> IEnumerable<SPFeature>.GetEnumerator()
	{
		if (IsDirty)
		{
			Undirty();
		}
		return new SPFeatureCollectionEnumerator(this);
	}

	public SPFeature Add(Guid featureId)
	{
		return AddInternal(featureId, null, null, force: false, fMarkOnly: false, SPFeatureDefinitionScope.Farm);
	}

	public SPFeature Add(Guid featureId, bool force)
	{
		return AddInternal(featureId, null, null, force, fMarkOnly: false, SPFeatureDefinitionScope.Farm);
	}

	public SPFeature Add(Guid featureId, bool force, SPFeatureDefinitionScope featdefScope)
	{
		return AddInternal(featureId, null, null, force, fMarkOnly: false, featdefScope);
	}

	public SPFeature Add(Guid featureId, int compatibilityLevel, bool force, SPFeatureDefinitionScope featdefScope)
	{
		return AddInternal(featureId, compatibilityLevel, null, null, SPFeatureActivateFlags.Activate, force, fMarkOnly: false, featdefScope);
	}

	[ClientCallableExceptionConstraint(FixedId = "System.InvalidOperationException$0", Condition = "The given feature is not installed at the scope.", ErrorCode = 0, ErrorType = typeof(InvalidOperationException))]
	[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ResourceUsageHints = ResourceUsageHints.LongOperation)]
	internal SPFeature Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid featureId, bool force, [ClientCallableConstraint(FixedId = "scope", Type = ClientCallableConstraintType.Custom, Value = "It can be FeatureDefinitionScope.Site, FeatureDefinitionScope.Farm or FeatureDefinitionScope.Web")] SPFeatureDefinitionScope featdefScope)
	{
		if (featdefScope == SPFeatureDefinitionScope.None)
		{
			featdefScope = SPFeatureDefinitionScope.Farm;
		}
		return Add(featureId, force, featdefScope);
	}

	internal SPFeature AddInternal(Guid featureId, Version version, SPFeaturePropertyCollection properties, bool force, bool fMarkOnly, SPFeatureDefinitionScope featdefScope)
	{
		int compatibilityLevel = ((m_web != null) ? m_web.Site.CompatibilityLevel : ((m_site == null) ? 15 : m_site.CompatibilityLevel));
		return AddInternal(featureId, compatibilityLevel, version, properties, SPFeatureActivateFlags.Activate, force, fMarkOnly, featdefScope);
	}

	internal SPFeature AddInternal(Guid featureId, int compatibilityLevel, Version version, SPFeaturePropertyCollection properties, SPFeatureActivateFlags activateFlags, bool force, bool fMarkOnly, SPFeatureDefinitionScope featdefScope)
	{
		return AddInternalWithName(featureId, compatibilityLevel, null, version, properties, activateFlags, force, fMarkOnly, fIgnoreMissing: false, featdefScope);
	}

	internal SPFeature AddInternalWithName(Guid featureId, int compatibilityLevel, string featureName, Version version, SPFeaturePropertyCollection properties, SPFeatureActivateFlags activateFlags, bool force, bool fMarkOnly, bool fIgnoreMissing, SPFeatureDefinitionScope featdefScope)
	{
		SPFeatureDefinition featureDefinition = GetFeatureDefinition(featureId, featdefScope, compatibilityLevel);
		if (featureDefinition == null)
		{
			if (!fIgnoreMissing)
			{
				if (!string.IsNullOrEmpty(featureName))
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "FeatureNotInstalledActivateFailedName", featureId, featureName));
				}
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "FeatureNotInstalledActivateFailed", featureId));
			}
			return null;
		}
		return AddInternal(featureDefinition, version, properties, activateFlags, force, fMarkOnly);
	}

	internal SPFeature AddInternal(SPFeatureDefinition featdef, Version version, SPFeaturePropertyCollection properties, SPFeatureActivateFlags activateFlags, bool force, bool fMarkOnly)
	{
		Guid id = featdef.Id;
		SPFeature sPFeature = null;
		if (featdef.Scope != m_scope)
		{
			throw new InvalidOperationException(SPResource.GetString("FeatureActivatedAtWrongScope", id, featdef.Scope.ToString(), m_scope.ToString()));
		}
		if (null != featdef && (featdef.Scope == SPFeatureScope.Web || featdef.Scope == SPFeatureScope.Site))
		{
			SPFeatureActivationContext current = SPFeatureActivationContext.Current;
			bool flag = SPKillSwitch.IsActivated(DisableOMBug3148128FixKillSwitchGuid, DisableOMBug3148128FixKillSwitchLastModifiedDate, DisableOMBug3148128FixKillSwitchLabel);
			SPActivateFeatureOnSiteMaster activateOnSiteMasterOverride;
			if (!flag)
			{
				ULS.SendTraceTag(20230406u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFeatureCollection.AddInternal: Killswitch DisableOMBug3148128FixKillSwitch is set to [{0}]. Retrieving activateOnSiteMasterOverride value by calling GetActivateOnSiteMasterOverride", flag.ToString());
				activateOnSiteMasterOverride = featdef.GetActivateOnSiteMasterOverride(m_site, m_web);
			}
			else
			{
				activateOnSiteMasterOverride = featdef.ActivateOnSiteMasterOverride;
			}
			string getSiteTemplateInfo = GetSiteTemplateInfo;
			bool flag2 = featdef.AsyncActivationFlightOn && current.IsAsyncFeatureActivationEnabled(getSiteTemplateInfo);
			bool flag3 = flag2 && (activateOnSiteMasterOverride == SPActivateFeatureOnSiteMaster.Async || activateOnSiteMasterOverride == SPActivateFeatureOnSiteMaster.AsyncOrPartial);
			SPActivateFeatureOnSiteMaster sPActivateFeatureOnSiteMaster = featdef.GetActivateOnSiteMasterRecursive(m_site, m_web);
			if (flag2 && activateOnSiteMasterOverride == SPActivateFeatureOnSiteMaster.True)
			{
				sPActivateFeatureOnSiteMaster = activateOnSiteMasterOverride;
			}
			if (current.ActivationPhase == SPFeatureActivationPhase.CreatingSiteMaster && sPActivateFeatureOnSiteMaster != SPActivateFeatureOnSiteMaster.True)
			{
				bool flag4 = current.IsTwoPhaseFeatureActivationEnabled(featdef.Id);
				Guid webId = ((featdef.Scope == SPFeatureScope.Web && m_web != null) ? m_web.ID : Guid.Empty);
				string properties2 = ((properties != null) ? SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(properties) : string.Empty);
				SPFeatureActivationInfo item = new SPFeatureActivationInfo(featdef.Id, webId, properties2);
				if (flag3)
				{
					current.FeaturesToActivateAsync.Add(item);
				}
				else
				{
					current.FeaturesToActivateOnCopy.Add(item);
				}
				if (!flag4 || sPActivateFeatureOnSiteMaster == SPActivateFeatureOnSiteMaster.False || flag3 || (!flag3 && activateOnSiteMasterOverride == SPActivateFeatureOnSiteMaster.Async))
				{
					ULS.SendTraceTag(3781507u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping activating {0} on site master [isAsync={1}] [activateOnSiteMaster={2}] [activateOnSiteMasterOverride={3}] [template={4}].", featdef.NameAndIdString, flag3.ToString(), sPActivateFeatureOnSiteMaster.ToString(), activateOnSiteMasterOverride.ToString(), getSiteTemplateInfo);
					return null;
				}
				ULS.SendTraceTag(5574927u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Added feature {0} list of partially activated features [isAsync={1}] [activateOnSiteMaster={2}] [activateOnSiteMasterOverride={3}] [template={4}].", featdef.NameAndIdString, flag3.ToString(), sPActivateFeatureOnSiteMaster.ToString(), activateOnSiteMasterOverride.ToString(), getSiteTemplateInfo);
			}
			else if (current.ActivationPhase == SPFeatureActivationPhase.CreatingSiteMaster && sPActivateFeatureOnSiteMaster == SPActivateFeatureOnSiteMaster.True && flag3)
			{
				Guid webId2 = ((featdef.Scope == SPFeatureScope.Web && m_web != null) ? m_web.ID : Guid.Empty);
				string properties3 = ((properties != null) ? SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(properties) : string.Empty);
				SPFeatureActivationInfo item2 = new SPFeatureActivationInfo(featdef.Id, webId2, properties3);
				current.FeaturesToActivateAsync.Add(item2);
				ULS.SendTraceTag(18384390u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping activating {0} on site master [isAsync={1}] [activateOnSiteMaster={2}] [activateOnSiteMasterOverride={3}] [template={4}].", featdef.NameAndIdString, flag3.ToString(), sPActivateFeatureOnSiteMaster.ToString(), activateOnSiteMasterOverride.ToString(), getSiteTemplateInfo);
				return null;
			}
		}
		List<SPFeatureDefinition> list = null;
		if (featdef.SPFeatureDefinitionContext is SPUserCodeFeatureDefinitionContext { CanActivate: false })
		{
			throw new InvalidOperationException(SPResource.GetString("ActivatingFeatureNotPossibleWhileUserCodeServiceNotRunning"));
		}
		if (!fMarkOnly)
		{
			try
			{
				list = CheckFeatureDependencies(featdef, fActivateHidden: true, fUpgrade: true, force, fMarkOnly);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946155626u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Activation: Failed to ensure feature dependencies for feature '{0}' (id: '{1}'), exception thrown: {2}", featdef.DisplayName, id.ToString(), ex.ToString());
				if (!force)
				{
					throw;
				}
			}
			if (list != null && list.Count > 0)
			{
				SPFeatureDefinition sPFeatureDefinition = list[0];
				throw new SPFeatureDependencyNotActivatedException(SPResource.GetString("FeatureActivationDependencyNotPresent", sPFeatureDefinition.DisplayName, sPFeatureDefinition.Id, featdef.DisplayName, featdef.Id));
			}
		}
		if (SPFeatureScope.Site == m_scope || SPFeatureScope.Web == m_scope)
		{
			if (ConflictWithFarmOrApplicationFeature(featdef))
			{
				throw new SPException(SPResource.GetString("FeatureConflictWithExistingFarmOrWebApplicationFeature", id));
			}
			if (featdef.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm)
			{
				SPSite sPSite = null;
				sPSite = ((m_web == null) ? m_site : m_web.Site);
				if (!sPSite.AllowFeaturePackBasedFeatureActivation(featdef))
				{
					ULS.SendTraceTag(1668100402u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Activation: Failed to activate feature '{0}' (id: '{1}').  The feature is not a member of the associated feature set.", featdef.DisplayName, id.ToString());
					throw new InvalidOperationException(SPResource.GetString("FeatureNotFoundInFeaturePack", featdef.DisplayName, featdef.Id));
				}
			}
		}
		SPFeaturePropertyCollection props = SPFeaturePropertyCollection.DetermineActivationProperties(featdef, properties);
		if (IsAdminScoped)
		{
			return m_admin.Add(id, featdef, version, props, force);
		}
		EnsureFeaturesData();
		bool flag5 = false;
		foreach (SPFeature item3 in m_lstfeat)
		{
			if (item3.DefinitionId == featdef.FeatureId)
			{
				flag5 = true;
				sPFeature = item3;
				break;
			}
		}
		if (flag5)
		{
			string text = SPResource.GetString("FeatureAlreadyActivated", featdef.DisplayName, id, ScopeParentUrl);
			ULS.SendTraceTag(943221360u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, text);
			if (!force)
			{
				throw new DuplicateNameException(text);
			}
		}
		else
		{
			sPFeature = new SPFeature(featdef, m_site, m_web, null, props);
			m_lstfeat.Add(sPFeature);
		}
		try
		{
			if (fMarkOnly || (sPFeature.Definition.Batchable && BatchActivator != null))
			{
				BatchActivator.AddForActivation(sPFeature);
			}
			else
			{
				if (BatchActivator != null)
				{
					BatchActivator.CommitToDatabase(force);
				}
				sPFeature.Activate(m_site, m_web, props, activateFlags, force);
			}
		}
		catch (SPContentTypeValidationException)
		{
			throw;
		}
		catch (Exception)
		{
			if (!force)
			{
				m_lstfeat.Remove(sPFeature);
				throw;
			}
		}
		return sPFeature;
	}

	private bool ConflictWithFarmOrApplicationFeature(SPFeatureDefinition featdef)
	{
		bool result = false;
		if (null != SPFarm.Local)
		{
			SPFeatureDefinitionCollection featureDefinitions = SPFarm.Local.FeatureDefinitions;
			SPFeatureDefinition sPFeatureDefinition = featureDefinitions[featdef.FeatureId, featdef.CompatibilityLevel];
			if (null != sPFeatureDefinition && (sPFeatureDefinition.Scope == SPFeatureScope.Farm || sPFeatureDefinition.Scope == SPFeatureScope.WebApplication))
			{
				result = true;
			}
		}
		return result;
	}

	[ClientCallableExceptionConstraint(FixedId = "System.InvalidOperationException$0", Condition = "The given feature is not an activated feature or the given feature cannot be deactivated and user does not force the operation", ErrorCode = 0, ErrorType = typeof(InvalidOperationException))]
	[ClientCallableMethod(ResourceUsageHints = ResourceUsageHints.LongOperation)]
	public void Remove([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid featureId, bool force)
	{
		if (IsAdminScoped)
		{
			m_admin.Remove(featureId, force);
			return;
		}
		SPWeb obj = null;
		SPSecurity.SPOperationCode code = SPSecurity.SPOperationCode.ManageWebFeature;
		if (m_web != null)
		{
			obj = m_web;
			code = SPSecurity.SPOperationCode.ManageWebFeature;
		}
		else if (m_site != null)
		{
			obj = m_site.RootWeb;
			code = SPSecurity.SPOperationCode.ManageFeature;
		}
		using (new SPSecurityOnOperationScope(code, obj))
		{
			EnsureFeaturesData();
			int ifeatFound = -1;
			SPFeature sPFeature = FindFeature(featureId, out ifeatFound);
			if (sPFeature == null)
			{
				throw new InvalidOperationException(SPResource.GetString("FeatureNotActivatedAtScope", featureId));
			}
			m_lstfeat.RemoveAt(ifeatFound);
			try
			{
				sPFeature.Deactivate(m_site, m_web, force);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946758498u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Deactivation: Failed to deactivate the Feature '{0}' (id: '{1}'), exception thrown: {2}", (null != sPFeature.Definition) ? sPFeature.Definition.DisplayName : string.Empty, sPFeature.DefinitionId.ToString(), ex.ToString());
				if (!force)
				{
					throw;
				}
			}
			try
			{
				if (null != sPFeature.Definition)
				{
					DeactivateHiddenFeatureDependencies(sPFeature.Definition, force);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(946758499u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Deactivation: Failed to deactivate hidden dependencies for the Feature '{0}' (id: '{1}'), exception thrown: {2}", sPFeature.Definition.DisplayName, sPFeature.DefinitionId.ToString(), ex2.ToString());
				if (!force)
				{
					throw;
				}
			}
		}
	}

	public void Remove(Guid featureId)
	{
		Remove(featureId, force: false);
	}

	internal object ItemAtIndex(int ifeat)
	{
		EnsureFeaturesData();
		return m_lstfeat[ifeat];
	}

	internal void Undirty()
	{
	}

	internal SPFeatureCollection(SPWebService svcScope)
	{
		m_scope = SPFeatureScope.Farm;
		m_admin = new SPAdminFeatureCollection(this, svcScope);
	}

	internal SPFeatureCollection(SPWebApplication webappScope)
	{
		m_scope = SPFeatureScope.WebApplication;
		m_admin = new SPAdminFeatureCollection(this, webappScope);
	}

	internal SPFeatureCollection(SPSite siteScope)
	{
		m_scope = SPFeatureScope.Site;
		m_site = siteScope;
	}

	internal SPFeatureCollection(SPWeb webScope)
	{
		m_scope = SPFeatureScope.Web;
		m_web = webScope;
	}

	internal bool NeedsFeatureUpgradeByType(SPSiteUpgradeType upgradeType, SPManager upgradeManager, int compatibilityLevel)
	{
		if (upgradeManager.Log.ShouldLog(LogLevel.Verbose))
		{
			upgradeManager.Log.VerboseTag(2467092u, string.Format(CultureInfo.InvariantCulture, "Checking NeedsFeatureUpgradeByType [{0}, {1}].", new object[2]
			{
				ToString(),
				upgradeType.ToString()
			}));
		}
		int compatibilityLevel2 = ((upgradeType == SPSiteUpgradeType.VersionUpgrade) ? 15 : compatibilityLevel);
		foreach (SPFeature item in (IEnumerable<SPFeature>)this)
		{
			SPFeatureDefinition sPFeatureDefinition = item.Definitions[item.DefinitionId, compatibilityLevel2];
			if (sPFeatureDefinition != null && sPFeatureDefinition.Version > item.Version)
			{
				if (upgradeManager.Log.ShouldLog(LogLevel.Debug))
				{
					upgradeManager.Log.DebugTag(2467093u, string.Format(CultureInfo.InvariantCulture, "NeedsFeatureUpgradeByType [{0}] true because of feature [{1}] with instance version [{2}] < [{3}] definition version {4}.", upgradeType.ToString(), sPFeatureDefinition.NameAndIdString, item.Version.ToString(), sPFeatureDefinition.Version.ToString(), item.ScopeAndLocationString));
				}
				return true;
			}
			if (sPFeatureDefinition == null)
			{
				if (upgradeManager.Log.ShouldLog(LogLevel.Verbose))
				{
					upgradeManager.Log.VerboseTag(2467094u, string.Format(CultureInfo.InvariantCulture, "NeedsFeatureUpgradeByType [{0}] skipping feature [{1}] with instance version {2}] due to missing feature definition {3}.", upgradeType.ToString(), item.DefinitionId.ToString(), item.Version.ToString(), item.ScopeAndLocationString));
				}
			}
			else if (upgradeManager.Log.ShouldLog(LogLevel.Verbose))
			{
				upgradeManager.Log.VerboseTag(2467095u, string.Format(CultureInfo.InvariantCulture, "NeedsFeatureUpgradeByType [{0}] skipping site feature [{1}] with instance version [{2}] >= [{3}] definition version {4}.", upgradeType.ToString(), sPFeatureDefinition.NameAndIdString, item.Version.ToString(), sPFeatureDefinition.Version.ToString(), item.ScopeAndLocationString));
			}
		}
		if (upgradeManager.Log.ShouldLog(LogLevel.Verbose))
		{
			upgradeManager.Log.VerboseTag(2467096u, string.Format(CultureInfo.InvariantCulture, "NeedsFeatureUpgradeByType [{0}] returning false.", new object[1] { upgradeType.ToString() }));
		}
		return false;
	}

	private List<SPFeature> FetchActiveFeaturesFromSessionCache(SPWeb webCachedSession)
	{
		List<SPFeature> list = null;
		SP2DSafeArrayWriter sP2DSafeArrayWriter = webCachedSession.FetchActiveFeaturesFromRequest(m_scope);
		if (sP2DSafeArrayWriter != null)
		{
			list = new List<SPFeature>();
			object[,] dataArray = sP2DSafeArrayWriter.DataArray;
			int rowCount = sP2DSafeArrayWriter.RowCount;
			int num = 0;
			while (dataArray != null && num < rowCount)
			{
				Guid featid = (Guid)dataArray[0, num];
				string versionString = dataArray[1, num].ToString();
				Version version = Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion(versionString);
				string text = dataArray[2, num].ToString();
				string text2 = dataArray[3, num].ToString();
				SPSolutionLevel solutionLevel = (SPSolutionLevel)dataArray[4, num];
				int flags = (int)dataArray[5, num];
				string solutionHash = dataArray[6, num].ToString();
				string name = dataArray[7, num].ToString();
				string text3 = dataArray[8, num].ToString();
				int status = (short)dataArray[9, num];
				bool hasAssemblies = (((byte)dataArray[10, num] != 0) ? true : false);
				SPUserSolutionFlags solutionFlags = (SPUserSolutionFlags)dataArray[11, num];
				SPUserSolutionDelayLoadInformation solutionDelayLoadInformation = null;
				if (!string.IsNullOrEmpty(text))
				{
					solutionDelayLoadInformation = new SPUserSolutionDelayLoadInformation(name, solutionHash, string.IsNullOrEmpty(text3) ? ((Guid?)null) : new Guid?(new Guid(text3)), (SPUserSolutionStatus)status, hasAssemblies, solutionFlags);
				}
				SPFeature sPFeature = new SPFeature(m_scope, null, null, m_site, m_web, featid, string.IsNullOrEmpty(text) ? Guid.Empty : new Guid(text), string.IsNullOrEmpty(text2) ? ((Guid?)null) : new Guid?(new Guid(text2)), solutionLevel, null, version, (SPFeatureFlags)flags, null, solutionDelayLoadInformation);
				list.Add(sPFeature);
				HttpContext current = HttpContext.Current;
				if (current != null && current.Request != null && !Microsoft.SharePoint.Utilities.SPUtility.IsSearchCrawlerRequest(current.Request))
				{
					sPFeature.RuntimeUpgrade();
				}
				num++;
			}
		}
		return list;
	}

	internal void EnsureFeaturesData(bool force = false)
	{
		if (m_lstfeat == null)
		{
			SPWeb sPWeb = null;
			if (Scope == SPFeatureScope.Web)
			{
				sPWeb = m_web;
			}
			else if (Scope == SPFeatureScope.Site)
			{
				sPWeb = m_site.FindWebInOpenedWebs(Guid.Empty);
			}
			if (sPWeb != null)
			{
				m_lstfeat = FetchActiveFeaturesFromSessionCache(sPWeb);
			}
		}
		if (m_lstfeat != null && !force)
		{
			return;
		}
		List<SPFeature> list = new List<SPFeature>();
		SPWeb web = m_web;
		SPSite site = m_site;
		Guid value;
		if (m_scope == SPFeatureScope.Web)
		{
			value = web.ID;
			site = web.Site;
		}
		else
		{
			value = Guid.Empty;
		}
		SPWeb sPWeb2 = null;
		sPWeb2 = ((Scope != SPFeatureScope.Web) ? m_site.RootWeb : m_web);
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.AccessFeatureListAndProps, sPWeb2))
		{
			SqlSession sqlSession = site.SqlSession;
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetWebFeatureList(site.ID, value, 1, null))
			{
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
				while (sqlDataReader.Read())
				{
					string g = sqlDataReader[0].ToString();
					Guid featid = new Guid(g);
					g = sqlDataReader[1].ToString();
					Version version = Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion(g);
					g = sqlDataReader[2].ToString();
					Guid guid = (string.IsNullOrEmpty(g) ? Guid.Empty : new Guid(g));
					string solutionHash = sqlDataReader[3].ToString();
					g = sqlDataReader[4].ToString();
					Guid? solutionWebId = (string.IsNullOrEmpty(g) ? ((Guid?)null) : new Guid?(new Guid(g)));
					SPSolutionLevel solutionLevel = (SPSolutionLevel)sqlDataReader[5];
					int flags = (int)sqlDataReader[6];
					string name = sqlDataReader[7].ToString();
					Guid? appInstanceId = (sqlDataReader.IsDBNull(8) ? ((Guid?)null) : new Guid?(sqlDataReader.GetGuid(8)));
					int status = ((!sqlDataReader.IsDBNull(9)) ? sqlDataReader.GetInt16(9) : 0);
					bool hasAssemblies = !sqlDataReader.IsDBNull(10) && ((sqlDataReader.GetByte(10) != 0) ? true : false);
					SPUserSolutionFlags solutionFlags = ((!sqlDataReader.IsDBNull(11)) ? ((SPUserSolutionFlags)sqlDataReader[11]) : SPUserSolutionFlags.None);
					SPUserSolutionDelayLoadInformation solutionDelayLoadInformation = null;
					if (Guid.Empty != guid)
					{
						solutionDelayLoadInformation = new SPUserSolutionDelayLoadInformation(name, solutionHash, appInstanceId, (SPUserSolutionStatus)status, hasAssemblies, solutionFlags);
					}
					SPFeature item = new SPFeature(m_scope, null, null, m_site, m_web, featid, guid, solutionWebId, solutionLevel, null, version, (SPFeatureFlags)flags, null, solutionDelayLoadInformation);
					list.Add(item);
				}
			}
			m_lstfeat = list;
		}
	}

	internal SPFeature GetFeature(Guid featid)
	{
		if (IsAdminScoped)
		{
			return m_admin.GetFeature(featid);
		}
		EnsureFeaturesData();
		int ifeatFound;
		return FindFeature(featid, out ifeatFound);
	}

	private SPFeature FindFeature(Guid featid, out int ifeatFound)
	{
		ifeatFound = -1;
		for (int i = 0; i < m_lstfeat.Count; i++)
		{
			SPFeature sPFeature = m_lstfeat[i];
			if (featid == sPFeature.DefinitionId)
			{
				ifeatFound = i;
				return sPFeature;
			}
		}
		return null;
	}

	internal List<SPFeatureDefinition> CheckFeatureDependencies(SPFeatureDefinition featdef, bool fActivateHidden, bool fUpgrade, bool fForce, bool fMarkOnly)
	{
		List<SPRequiredFeature> missingFeatures = null;
		return CheckFeatureDependencies(featdef, fActivateHidden, fUpgrade, fForce, fThrowError: true, fMarkOnly, ref missingFeatures);
	}

	internal List<SPFeatureDefinition> CheckFeatureDependencies(SPFeatureDefinition featdef, bool fActivateHidden, bool fUpgrade, bool fForce, bool fThrowError, bool fMarkOnly, ref List<SPRequiredFeature> missingFeatures)
	{
		List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
		SPRequiredFeature.FailureReason errType = SPRequiredFeature.FailureReason.Other;
		string empty = string.Empty;
		SPSite site = m_site;
		foreach (SPFeatureDependency activationDependency in featdef.ActivationDependencies)
		{
			SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(activationDependency.FeatureId, site, m_web);
			bool flag = false;
			try
			{
				flag = CheckFeatureDependency(featdef, activationDependency, fActivateHidden, fUpgrade, fForce, fMarkOnly, out errType);
			}
			catch (Exception ex)
			{
				if (fThrowError)
				{
					string text = SPResource.GetString("FeatureDependencyException", featdef.DisplayName, featdef.Id) + ": " + ex.ToString();
					ULS.SendTraceTag(926246503u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", text);
					if (!fForce)
					{
						throw;
					}
				}
				if (missingFeatures != null)
				{
					if (null == definition)
					{
						errType = SPRequiredFeature.FailureReason.NotFound;
					}
					if (errType == SPRequiredFeature.FailureReason.NotFound)
					{
						missingFeatures.Add(new SPRequiredFeature(activationDependency.FeatureId, activationDependency.FeatureTitle, activationDependency.FeatureDescription, activationDependency.SolutionId, activationDependency.SolutionName, activationDependency.SolutionTitle, activationDependency.SolutionUrl, "NOSCOPE", errType));
						continue;
					}
					SPUserSolution sPUserSolution = site.Solutions[definition.SolutionId];
					empty = ((sPUserSolution == null) ? string.Empty : sPUserSolution.Name);
					missingFeatures.Add(new SPRequiredFeature(activationDependency.FeatureId, definition.GetTitle(SPContext.Current.Web.LanguageCulture), definition.GetDescription(SPContext.Current.Web.LanguageCulture), definition.SolutionId, empty, "SOLUTIONTITLE", "SOLUTIONURL", definition.Scope.ToString(), errType));
					continue;
				}
			}
			if (!flag && null != definition)
			{
				list.Add(definition);
			}
		}
		return list;
	}

	private bool CheckSameScopeDependency(SPFeatureDefinition featdefDependant, SPFeatureDependency featdep, SPFeatureDefinition featdefDependency, bool fActivateHidden, bool fUpgrade, bool fForce, bool fMarkOnly)
	{
		bool result = false;
		SPFeature feature = GetFeature(featdefDependency.Id);
		if (feature != null)
		{
			try
			{
				if (feature.Version < featdep.MinimumVersion && ((fForce && featdefDependency.Version > feature.Version) || (fUpgrade && featdefDependency.Version >= featdep.MinimumVersion)))
				{
					feature.Upgrade(fForce);
				}
			}
			catch (Exception ex)
			{
				string text = SPResource.GetString("ExceptionOnFeatureUpgrade", feature.Definition.DisplayName, feature.Definition.Id.ToString()) + ": " + ex.ToString();
				ULS.SendTraceTag(963014262u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", text);
				if (!fForce)
				{
					throw;
				}
			}
			result = fForce || feature.Version >= featdep.MinimumVersion;
		}
		else if (fActivateHidden && featdefDependency.Hidden)
		{
			try
			{
				AddInternal(featdefDependency, null, null, SPFeatureActivateFlags.Activate, fForce, fMarkOnly);
			}
			catch (DuplicateNameException ex2)
			{
				string text2 = SPResource.GetString(CultureInfo.InvariantCulture, "FeatureAlreadyActivated", featdefDependency.DisplayName, featdefDependency.Id, ScopeParentUrl + " : " + ex2.ToString());
				ULS.SendTraceTag(2123226u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "{0}", text2);
			}
			catch (Exception ex3)
			{
				string text3 = SPResource.GetString("FeatureActivationDependencyThrew", featdefDependant.Id, featdefDependency.Id) + ": " + ex3.ToString();
				ULS.SendTraceTag(946303610u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", text3);
				if (!fForce)
				{
					throw;
				}
			}
			if (fForce)
			{
				result = true;
			}
			else
			{
				feature = GetFeature(featdefDependency.Id);
				if (feature != null && feature.Version >= featdep.MinimumVersion)
				{
					result = true;
				}
			}
		}
		return result;
	}

	private bool CheckUpScopeDependency(SPFeatureDefinition featdefDependant, SPFeatureDependency featdep, SPFeatureDefinition featdefDependency, bool fUpgrade, bool fForce)
	{
		bool result = false;
		SPFeatureCollection sPFeatureCollection = null;
		if (Scope == SPFeatureScope.Web)
		{
			SPWeb sPWeb = (SPWeb)ScopeParent;
			if (featdefDependency.Scope == SPFeatureScope.Site)
			{
				sPFeatureCollection = sPWeb.Site.Features;
			}
			else if (featdefDependency.Scope == SPFeatureScope.WebApplication)
			{
				sPFeatureCollection = sPWeb.Site.WebApplication.Features;
			}
			else
			{
				SPWebService sPWebService = (SPWebService)sPWeb.Site.WebApplication.Parent;
				sPFeatureCollection = sPWebService.Features;
			}
		}
		else if (Scope == SPFeatureScope.Site)
		{
			SPSite sPSite = (SPSite)ScopeParent;
			if (featdefDependency.Scope == SPFeatureScope.WebApplication)
			{
				sPFeatureCollection = sPSite.WebApplication.Features;
			}
			else
			{
				SPWebService sPWebService2 = (SPWebService)sPSite.WebApplication.Parent;
				sPFeatureCollection = sPWebService2.Features;
			}
		}
		else if (Scope == SPFeatureScope.WebApplication)
		{
			SPWebApplication sPWebApplication = (SPWebApplication)ScopeParent;
			SPWebService sPWebService3 = (SPWebService)sPWebApplication.Parent;
			sPFeatureCollection = sPWebService3.Features;
		}
		SPFeature sPFeature = sPFeatureCollection[featdefDependency.Id];
		if (sPFeature != null)
		{
			if (sPFeature.Version < featdep.MinimumVersion && ((fForce && featdefDependency.Version > sPFeature.Version) || (fUpgrade && featdefDependency.Version >= featdep.MinimumVersion)))
			{
				sPFeature.Upgrade(fForce);
			}
			result = fForce || sPFeature.Version >= featdep.MinimumVersion;
		}
		return result;
	}

	private bool CheckFeatureDependency(SPFeatureDefinition featdefDependant, SPFeatureDependency featdep, bool fActivateHidden, bool fUpgrade, bool fForce, bool fMarkOnly, out SPRequiredFeature.FailureReason errType)
	{
		bool flag = false;
		Guid featureId = featdep.FeatureId;
		SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(featdep.FeatureId, m_site, m_web);
		if (definition == null)
		{
			errType = SPRequiredFeature.FailureReason.NotFound;
			throw new SPException(SPResource.GetString("FeatureActivationDependencyNotInstalled", featureId, featdefDependant.DisplayName, featdefDependant.Id));
		}
		if (definition.Hidden && definition.ActivationDependencies.Count != 0)
		{
			errType = SPRequiredFeature.FailureReason.HiddenHasDependent;
			throw new SPException(SPResource.GetString("FeatureHiddenDependencyHasDependencies", definition.DisplayName, definition.Id, featdefDependant.DisplayName, featdefDependant.Id));
		}
		if (definition.Scope > featdefDependant.Scope)
		{
			errType = SPRequiredFeature.FailureReason.DependentHasLowerScope;
			throw new SPException(SPResource.GetString("FeatureActivationDependencyNotUpScope", definition.DisplayName, featureId, featdefDependant.DisplayName, featdefDependant.Id, definition.Scope.ToString(), featdefDependant.Scope.ToString()));
		}
		flag = ((definition.Scope != featdefDependant.Scope) ? CheckUpScopeDependency(featdefDependant, featdep, definition, fUpgrade, fForce) : CheckSameScopeDependency(featdefDependant, featdep, definition, fActivateHidden, fUpgrade, fForce, fMarkOnly));
		errType = SPRequiredFeature.FailureReason.Other;
		return flag;
	}

	internal void DeactivateHiddenFeatureDependencies(SPFeatureDefinition featdefDependent, bool fForce)
	{
		if (featdefDependent == null || featdefDependent.Hidden)
		{
			return;
		}
		foreach (SPFeatureDependency activationDependency in featdefDependent.ActivationDependencies)
		{
			SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(activationDependency.FeatureId, m_site, m_web);
			if (!(definition == null) && GetFeature(activationDependency.FeatureId) != null && definition.Hidden && definition.Scope == Scope)
			{
				bool flag = FeatureHasActiveDependants(activationDependency.FeatureId);
				bool flag2 = FeatureIsStapled(activationDependency.FeatureId);
				if (!flag && !flag2)
				{
					DeactivateHiddenFeatureDependency(featdefDependent, definition, fForce);
				}
			}
		}
	}

	private void DeactivateHiddenFeatureDependency(SPFeatureDefinition featdefDependant, SPFeatureDefinition featdefDependency, bool fForce)
	{
		try
		{
			Remove(featdefDependency.Id, fForce);
		}
		catch (Exception ex)
		{
			string text = SPResource.GetString("FeatureDeactivationDependencyException", featdefDependant.DisplayName, featdefDependant.Id, featdefDependency.DisplayName, featdefDependency.Id) + ": " + ex.ToString();
			ULS.SendTraceTag(930363491u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", text);
			if (!fForce)
			{
				throw;
			}
		}
	}

	private bool FeatureHasActiveDependants(Guid featidDependee)
	{
		bool result = false;
		foreach (SPFeature item in (IEnumerable<SPFeature>)this)
		{
			if (!(null == item.Definition) && !item.Definition.Hidden)
			{
				SPFeatureDependencyCollection activationDependencies = item.Definition.ActivationDependencies;
				if (activationDependencies.Contains(featidDependee))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private bool FeatureIsStapled(Guid featid)
	{
		if (IsAdminScoped)
		{
			return false;
		}
		List<SPTemplateAssociationElement> list = null;
		if (Scope == SPFeatureScope.Web)
		{
			SPWeb web = m_web;
			string webTemplateConfiguration = web.WebTemplateConfiguration;
			list = SPTemplateAssociationElement.DetermineWebScopedTemplateAssociations(web.Site, web, webTemplateConfiguration);
		}
		else
		{
			SPSite site = m_site;
			string webTemplateConfiguration2 = site.RootWeb.WebTemplateConfiguration;
			list = SPTemplateAssociationElement.DetermineSiteScopedTemplateAssociations(site, webTemplateConfiguration2);
		}
		foreach (SPTemplateAssociationElement item in list)
		{
			if (item.FeatureId == featid)
			{
				return true;
			}
		}
		return false;
	}

	internal SPFeatureDefinition GetFeatureDefinition(Guid featureId, SPFeatureDefinitionScope featdefScope)
	{
		int compatibilityLevel = 15;
		if (m_site != null)
		{
			compatibilityLevel = m_site.CompatibilityLevel;
		}
		return GetFeatureDefinition(featureId, featdefScope, compatibilityLevel);
	}

	internal SPFeatureDefinition GetFeatureDefinition(Guid featureId, SPFeatureDefinitionScope featdefScope, int compatibilityLevel)
	{
		SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(featureId, featdefScope, m_site, m_web, compatibilityLevel);
		if (null != definition && definition.Scope != m_scope)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "FeatureActivatedAtWrongScope", featureId, definition.Scope.ToString(), m_scope.ToString()));
		}
		return definition;
	}
}
