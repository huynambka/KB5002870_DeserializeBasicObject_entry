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

namespace Microsoft.SharePoint
{
	// Token: 0x020013C9 RID: 5065
	[SubsetCallableType]
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(ICollection))]
	[ClientCallableType(Name = "FeatureCollection", CollectionChildItemType = typeof(SPFeature), CollectionIndexerMethodClientName = "GetById", ServerTypeId = "{8b9c0015-193d-4062-8e98-8d23c303eedd}", SampleUrl = "{apiroot}/web/features")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFeatureCollection : ICollection, IEnumerable<SPFeature>, IEnumerable
	{
		// Token: 0x17003D2B RID: 15659
		// (get) Token: 0x0600CA67 RID: 51815 RVA: 0x00510940 File Offset: 0x0050EB40
		bool ICollection.IsSynchronized
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x17003D2C RID: 15660
		// (get) Token: 0x0600CA68 RID: 51816 RVA: 0x00510943 File Offset: 0x0050EB43
		object ICollection.SyncRoot
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this;
			}
		}

		// Token: 0x0600CA69 RID: 51817 RVA: 0x00510948 File Offset: 0x0050EB48
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void ICollection.CopyTo(Array array, int index)
		{
			if (array.Rank != 1 || this.Count + index > array.Length)
			{
				throw new ArgumentException();
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this.ItemAtIndex(i), index + i);
			}
		}

		// Token: 0x0600CA6A RID: 51818 RVA: 0x00510998 File Offset: 0x0050EB98
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (this.IsDirty)
			{
				this.Undirty();
			}
			return new SPFeatureCollection.SPFeatureCollectionEnumerator(this);
		}

		// Token: 0x0600CA6B RID: 51819 RVA: 0x005109BC File Offset: 0x0050EBBC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator<SPFeature> IEnumerable<SPFeature>.GetEnumerator()
		{
			if (this.IsDirty)
			{
				this.Undirty();
			}
			return new SPFeatureCollection.SPFeatureCollectionEnumerator(this);
		}

		// Token: 0x17003D2D RID: 15661
		// (get) Token: 0x0600CA6C RID: 51820 RVA: 0x005109DF File Offset: 0x0050EBDF
		internal bool IsAdminScoped
		{
			get
			{
				return this.m_admin != null;
			}
		}

		// Token: 0x17003D2E RID: 15662
		// (get) Token: 0x0600CA6D RID: 51821 RVA: 0x005109ED File Offset: 0x0050EBED
		public int Count
		{
			get
			{
				if (this.IsAdminScoped)
				{
					return this.m_admin.Count;
				}
				this.EnsureFeaturesData(false);
				return this.m_lstfeat.Count;
			}
		}

		// Token: 0x17003D2F RID: 15663
		public SPFeature this[Guid featureId]
		{
			[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
			get
			{
				SPFeature spfeature = null;
				if (this.IsAdminScoped)
				{
					SPAdminFeature spadminFeature = this.m_admin[featureId];
					if (spadminFeature != null)
					{
						spfeature = new SPFeature(spadminFeature);
					}
				}
				else
				{
					this.EnsureFeaturesData(false);
					int num = -1;
					spfeature = this.FindFeature(featureId, out num);
				}
				return spfeature;
			}
		}

		// Token: 0x0600CA6F RID: 51823 RVA: 0x00510A62 File Offset: 0x0050EC62
		public SPFeature Add(Guid featureId)
		{
			return this.AddInternal(featureId, null, null, false, false, SPFeatureDefinitionScope.Farm);
		}

		// Token: 0x0600CA70 RID: 51824 RVA: 0x00510A70 File Offset: 0x0050EC70
		public SPFeature Add(Guid featureId, bool force)
		{
			return this.AddInternal(featureId, null, null, force, false, SPFeatureDefinitionScope.Farm);
		}

		// Token: 0x0600CA71 RID: 51825 RVA: 0x00510A7E File Offset: 0x0050EC7E
		public SPFeature Add(Guid featureId, bool force, SPFeatureDefinitionScope featdefScope)
		{
			return this.AddInternal(featureId, null, null, force, false, featdefScope);
		}

		// Token: 0x0600CA72 RID: 51826 RVA: 0x00510A8C File Offset: 0x0050EC8C
		public SPFeature Add(Guid featureId, int compatibilityLevel, bool force, SPFeatureDefinitionScope featdefScope)
		{
			return this.AddInternal(featureId, compatibilityLevel, null, null, SPFeatureActivateFlags.Activate, force, false, featdefScope);
		}

		// Token: 0x0600CA73 RID: 51827 RVA: 0x00510AA8 File Offset: 0x0050ECA8
		[ClientCallableExceptionConstraint(FixedId = "System.InvalidOperationException$0", Condition = "The given feature is not installed at the scope.", ErrorCode = 0, ErrorType = typeof(InvalidOperationException))]
		[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ResourceUsageHints = ResourceUsageHints.LongOperation)]
		internal SPFeature Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid featureId, bool force, [ClientCallableConstraint(FixedId = "scope", Type = ClientCallableConstraintType.Custom, Value = "It can be FeatureDefinitionScope.Site, FeatureDefinitionScope.Farm or FeatureDefinitionScope.Web")] SPFeatureDefinitionScope featdefScope)
		{
			if (featdefScope == SPFeatureDefinitionScope.None)
			{
				featdefScope = SPFeatureDefinitionScope.Farm;
			}
			return this.Add(featureId, force, featdefScope);
		}

		// Token: 0x0600CA74 RID: 51828 RVA: 0x00510ABC File Offset: 0x0050ECBC
		internal SPFeature AddInternal(Guid featureId, Version version, SPFeaturePropertyCollection properties, bool force, bool fMarkOnly, SPFeatureDefinitionScope featdefScope)
		{
			int num;
			if (this.m_web != null)
			{
				num = this.m_web.Site.CompatibilityLevel;
			}
			else if (this.m_site != null)
			{
				num = this.m_site.CompatibilityLevel;
			}
			else
			{
				num = 15;
			}
			return this.AddInternal(featureId, num, version, properties, SPFeatureActivateFlags.Activate, force, fMarkOnly, featdefScope);
		}

		// Token: 0x0600CA75 RID: 51829 RVA: 0x00510B10 File Offset: 0x0050ED10
		internal SPFeature AddInternal(Guid featureId, int compatibilityLevel, Version version, SPFeaturePropertyCollection properties, SPFeatureActivateFlags activateFlags, bool force, bool fMarkOnly, SPFeatureDefinitionScope featdefScope)
		{
			return this.AddInternalWithName(featureId, compatibilityLevel, null, version, properties, activateFlags, force, fMarkOnly, false, featdefScope);
		}

		// Token: 0x0600CA76 RID: 51830 RVA: 0x00510B34 File Offset: 0x0050ED34
		internal SPFeature AddInternalWithName(Guid featureId, int compatibilityLevel, string featureName, Version version, SPFeaturePropertyCollection properties, SPFeatureActivateFlags activateFlags, bool force, bool fMarkOnly, bool fIgnoreMissing, SPFeatureDefinitionScope featdefScope)
		{
			SPFeatureDefinition featureDefinition = this.GetFeatureDefinition(featureId, featdefScope, compatibilityLevel);
			if (!(featureDefinition == null))
			{
				return this.AddInternal(featureDefinition, version, properties, activateFlags, force, fMarkOnly);
			}
			if (fIgnoreMissing)
			{
				return null;
			}
			if (!string.IsNullOrEmpty(featureName))
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "FeatureNotInstalledActivateFailedName", new object[] { featureId, featureName }));
			}
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "FeatureNotInstalledActivateFailed", new object[] { featureId }));
		}

		// Token: 0x0600CA77 RID: 51831 RVA: 0x00510BC4 File Offset: 0x0050EDC4
		internal SPFeature AddInternal(SPFeatureDefinition featdef, Version version, SPFeaturePropertyCollection properties, SPFeatureActivateFlags activateFlags, bool force, bool fMarkOnly)
		{
			Guid id = featdef.Id;
			SPFeature spfeature = null;
			if (featdef.Scope != this.m_scope)
			{
				throw new InvalidOperationException(SPResource.GetString("FeatureActivatedAtWrongScope", new object[]
				{
					id,
					featdef.Scope.ToString(),
					this.m_scope.ToString()
				}));
			}
			if (null != featdef && (featdef.Scope == SPFeatureScope.Web || featdef.Scope == SPFeatureScope.Site))
			{
				SPFeatureActivationContext spfeatureActivationContext = SPFeatureActivationContext.Current;
				bool flag = SPKillSwitch.IsActivated(SPFeatureCollection.DisableOMBug3148128FixKillSwitchGuid, SPFeatureCollection.DisableOMBug3148128FixKillSwitchLastModifiedDate, SPFeatureCollection.DisableOMBug3148128FixKillSwitchLabel);
				SPActivateFeatureOnSiteMaster spactivateFeatureOnSiteMaster;
				if (!flag)
				{
					ULS.SendTraceTag(20230406U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFeatureCollection.AddInternal: Killswitch DisableOMBug3148128FixKillSwitch is set to [{0}]. Retrieving activateOnSiteMasterOverride value by calling GetActivateOnSiteMasterOverride", new object[] { flag.ToString() });
					spactivateFeatureOnSiteMaster = featdef.GetActivateOnSiteMasterOverride(this.m_site, this.m_web);
				}
				else
				{
					spactivateFeatureOnSiteMaster = featdef.ActivateOnSiteMasterOverride;
				}
				string getSiteTemplateInfo = this.GetSiteTemplateInfo;
				bool flag2 = featdef.AsyncActivationFlightOn && spfeatureActivationContext.IsAsyncFeatureActivationEnabled(getSiteTemplateInfo);
				bool flag3 = flag2 && (spactivateFeatureOnSiteMaster == SPActivateFeatureOnSiteMaster.Async || spactivateFeatureOnSiteMaster == SPActivateFeatureOnSiteMaster.AsyncOrPartial);
				SPActivateFeatureOnSiteMaster spactivateFeatureOnSiteMaster2 = featdef.GetActivateOnSiteMasterRecursive(this.m_site, this.m_web);
				if (flag2 && spactivateFeatureOnSiteMaster == SPActivateFeatureOnSiteMaster.True)
				{
					spactivateFeatureOnSiteMaster2 = spactivateFeatureOnSiteMaster;
				}
				if (spfeatureActivationContext.ActivationPhase == SPFeatureActivationPhase.CreatingSiteMaster && spactivateFeatureOnSiteMaster2 != SPActivateFeatureOnSiteMaster.True)
				{
					bool flag4 = spfeatureActivationContext.IsTwoPhaseFeatureActivationEnabled(featdef.Id);
					Guid guid = ((featdef.Scope == SPFeatureScope.Web && this.m_web != null) ? this.m_web.ID : Guid.Empty);
					string text = ((properties != null) ? SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(properties) : string.Empty);
					SPFeatureActivationInfo spfeatureActivationInfo = new SPFeatureActivationInfo(featdef.Id, guid, text);
					if (flag3)
					{
						spfeatureActivationContext.FeaturesToActivateAsync.Add(spfeatureActivationInfo);
					}
					else
					{
						spfeatureActivationContext.FeaturesToActivateOnCopy.Add(spfeatureActivationInfo);
					}
					if (!flag4 || spactivateFeatureOnSiteMaster2 == SPActivateFeatureOnSiteMaster.False || flag3 || (!flag3 && spactivateFeatureOnSiteMaster == SPActivateFeatureOnSiteMaster.Async))
					{
						ULS.SendTraceTag(3781507U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping activating {0} on site master [isAsync={1}] [activateOnSiteMaster={2}] [activateOnSiteMasterOverride={3}] [template={4}].", new object[]
						{
							featdef.NameAndIdString,
							flag3.ToString(),
							spactivateFeatureOnSiteMaster2.ToString(),
							spactivateFeatureOnSiteMaster.ToString(),
							getSiteTemplateInfo
						});
						return null;
					}
					ULS.SendTraceTag(5574927U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Added feature {0} list of partially activated features [isAsync={1}] [activateOnSiteMaster={2}] [activateOnSiteMasterOverride={3}] [template={4}].", new object[]
					{
						featdef.NameAndIdString,
						flag3.ToString(),
						spactivateFeatureOnSiteMaster2.ToString(),
						spactivateFeatureOnSiteMaster.ToString(),
						getSiteTemplateInfo
					});
				}
				else if (spfeatureActivationContext.ActivationPhase == SPFeatureActivationPhase.CreatingSiteMaster && spactivateFeatureOnSiteMaster2 == SPActivateFeatureOnSiteMaster.True && flag3)
				{
					Guid guid2 = ((featdef.Scope == SPFeatureScope.Web && this.m_web != null) ? this.m_web.ID : Guid.Empty);
					string text2 = ((properties != null) ? SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(properties) : string.Empty);
					SPFeatureActivationInfo spfeatureActivationInfo2 = new SPFeatureActivationInfo(featdef.Id, guid2, text2);
					spfeatureActivationContext.FeaturesToActivateAsync.Add(spfeatureActivationInfo2);
					ULS.SendTraceTag(18384390U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping activating {0} on site master [isAsync={1}] [activateOnSiteMaster={2}] [activateOnSiteMasterOverride={3}] [template={4}].", new object[]
					{
						featdef.NameAndIdString,
						flag3.ToString(),
						spactivateFeatureOnSiteMaster2.ToString(),
						spactivateFeatureOnSiteMaster.ToString(),
						getSiteTemplateInfo
					});
					return null;
				}
			}
			List<SPFeatureDefinition> list = null;
			SPUserCodeFeatureDefinitionContext spuserCodeFeatureDefinitionContext = featdef.SPFeatureDefinitionContext as SPUserCodeFeatureDefinitionContext;
			if (spuserCodeFeatureDefinitionContext != null && !spuserCodeFeatureDefinitionContext.CanActivate)
			{
				throw new InvalidOperationException(SPResource.GetString("ActivatingFeatureNotPossibleWhileUserCodeServiceNotRunning", new object[0]));
			}
			if (!fMarkOnly)
			{
				try
				{
					list = this.CheckFeatureDependencies(featdef, true, true, force, fMarkOnly);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946155626U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Activation: Failed to ensure feature dependencies for feature '{0}' (id: '{1}'), exception thrown: {2}", new object[]
					{
						featdef.DisplayName,
						id.ToString(),
						ex.ToString()
					});
					if (!force)
					{
						throw;
					}
				}
				if (list != null && list.Count > 0)
				{
					SPFeatureDefinition spfeatureDefinition = list[0];
					throw new SPFeatureDependencyNotActivatedException(SPResource.GetString("FeatureActivationDependencyNotPresent", new object[] { spfeatureDefinition.DisplayName, spfeatureDefinition.Id, featdef.DisplayName, featdef.Id }));
				}
			}
			if (SPFeatureScope.Site == this.m_scope || SPFeatureScope.Web == this.m_scope)
			{
				if (this.ConflictWithFarmOrApplicationFeature(featdef))
				{
					throw new SPException(SPResource.GetString("FeatureConflictWithExistingFarmOrWebApplicationFeature", new object[] { id }));
				}
				if (featdef.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm)
				{
					SPSite spsite;
					if (this.m_web != null)
					{
						spsite = this.m_web.Site;
					}
					else
					{
						spsite = this.m_site;
					}
					if (!spsite.AllowFeaturePackBasedFeatureActivation(featdef))
					{
						ULS.SendTraceTag(1668100402U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Activation: Failed to activate feature '{0}' (id: '{1}').  The feature is not a member of the associated feature set.", new object[]
						{
							featdef.DisplayName,
							id.ToString()
						});
						throw new InvalidOperationException(SPResource.GetString("FeatureNotFoundInFeaturePack", new object[] { featdef.DisplayName, featdef.Id }));
					}
				}
			}
			SPFeaturePropertyCollection spfeaturePropertyCollection = SPFeaturePropertyCollection.DetermineActivationProperties(featdef, properties);
			if (this.IsAdminScoped)
			{
				return this.m_admin.Add(id, featdef, version, spfeaturePropertyCollection, force);
			}
			this.EnsureFeaturesData(false);
			bool flag5 = false;
			foreach (SPFeature spfeature2 in this.m_lstfeat)
			{
				if (spfeature2.DefinitionId == featdef.FeatureId)
				{
					flag5 = true;
					spfeature = spfeature2;
					break;
				}
			}
			if (flag5)
			{
				string @string = SPResource.GetString("FeatureAlreadyActivated", new object[] { featdef.DisplayName, id, this.ScopeParentUrl });
				ULS.SendTraceTag(943221360U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, @string);
				if (!force)
				{
					throw new DuplicateNameException(@string);
				}
			}
			else
			{
				spfeature = new SPFeature(featdef, this.m_site, this.m_web, null, spfeaturePropertyCollection);
				this.m_lstfeat.Add(spfeature);
			}
			try
			{
				bool flag6 = fMarkOnly || (spfeature.Definition.Batchable && this.BatchActivator != null);
				if (flag6)
				{
					this.BatchActivator.AddForActivation(spfeature);
				}
				else
				{
					if (this.BatchActivator != null)
					{
						this.BatchActivator.CommitToDatabase(force);
					}
					spfeature.Activate(this.m_site, this.m_web, spfeaturePropertyCollection, activateFlags, force);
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
					this.m_lstfeat.Remove(spfeature);
					throw;
				}
			}
			return spfeature;
		}

		// Token: 0x0600CA78 RID: 51832 RVA: 0x005112C4 File Offset: 0x0050F4C4
		private bool ConflictWithFarmOrApplicationFeature(SPFeatureDefinition featdef)
		{
			bool flag = false;
			if (null != SPFarm.Local)
			{
				SPFeatureDefinitionCollection featureDefinitions = SPFarm.Local.FeatureDefinitions;
				SPFeatureDefinition spfeatureDefinition = featureDefinitions[featdef.FeatureId, featdef.CompatibilityLevel];
				if (null != spfeatureDefinition && (spfeatureDefinition.Scope == SPFeatureScope.Farm || spfeatureDefinition.Scope == SPFeatureScope.WebApplication))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600CA79 RID: 51833 RVA: 0x0051131C File Offset: 0x0050F51C
		[ClientCallableExceptionConstraint(FixedId = "System.InvalidOperationException$0", Condition = "The given feature is not an activated feature or the given feature cannot be deactivated and user does not force the operation", ErrorCode = 0, ErrorType = typeof(InvalidOperationException))]
		[ClientCallableMethod(ResourceUsageHints = ResourceUsageHints.LongOperation)]
		public void Remove([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid featureId, bool force)
		{
			if (this.IsAdminScoped)
			{
				this.m_admin.Remove(featureId, force);
				return;
			}
			SPWeb spweb = null;
			SPSecurity.SPOperationCode spoperationCode = SPSecurity.SPOperationCode.ManageWebFeature;
			if (this.m_web != null)
			{
				spweb = this.m_web;
				spoperationCode = SPSecurity.SPOperationCode.ManageWebFeature;
			}
			else if (this.m_site != null)
			{
				spweb = this.m_site.RootWeb;
				spoperationCode = SPSecurity.SPOperationCode.ManageFeature;
			}
			using (new SPSecurityOnOperationScope(spoperationCode, spweb))
			{
				this.EnsureFeaturesData(false);
				int num = -1;
				SPFeature spfeature = this.FindFeature(featureId, out num);
				if (spfeature == null)
				{
					throw new InvalidOperationException(SPResource.GetString("FeatureNotActivatedAtScope", new object[] { featureId }));
				}
				this.m_lstfeat.RemoveAt(num);
				try
				{
					spfeature.Deactivate(this.m_site, this.m_web, force);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946758498U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Deactivation: Failed to deactivate the Feature '{0}' (id: '{1}'), exception thrown: {2}", new object[]
					{
						(null != spfeature.Definition) ? spfeature.Definition.DisplayName : string.Empty,
						spfeature.DefinitionId.ToString(),
						ex.ToString()
					});
					if (!force)
					{
						throw;
					}
				}
				try
				{
					if (null != spfeature.Definition)
					{
						this.DeactivateHiddenFeatureDependencies(spfeature.Definition, force);
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(946758499U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Deactivation: Failed to deactivate hidden dependencies for the Feature '{0}' (id: '{1}'), exception thrown: {2}", new object[]
					{
						spfeature.Definition.DisplayName,
						spfeature.DefinitionId.ToString(),
						ex2.ToString()
					});
					if (!force)
					{
						throw;
					}
				}
			}
		}

		// Token: 0x0600CA7A RID: 51834 RVA: 0x00511514 File Offset: 0x0050F714
		public void Remove(Guid featureId)
		{
			this.Remove(featureId, false);
		}

		// Token: 0x0600CA7B RID: 51835 RVA: 0x00511520 File Offset: 0x0050F720
		internal object ItemAtIndex(int ifeat)
		{
			this.EnsureFeaturesData(false);
			return this.m_lstfeat[ifeat];
		}

		// Token: 0x17003D30 RID: 15664
		// (get) Token: 0x0600CA7C RID: 51836 RVA: 0x00511542 File Offset: 0x0050F742
		internal object ScopeParent
		{
			get
			{
				if (this.IsAdminScoped)
				{
					return this.m_admin.ScopeParent;
				}
				if (this.m_scope == SPFeatureScope.Site)
				{
					return this.m_site;
				}
				if (this.m_scope == SPFeatureScope.Web)
				{
					return this.m_web;
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x17003D31 RID: 15665
		// (get) Token: 0x0600CA7D RID: 51837 RVA: 0x00511580 File Offset: 0x0050F780
		internal string GetSiteTemplateInfo
		{
			get
			{
				string text = null;
				if (this.m_web != null)
				{
					text = this.m_web.WebTemplate;
				}
				else if (this.m_site != null && this.m_site.RootWeb != null)
				{
					text = this.m_site.RootWeb.WebTemplate;
				}
				else
				{
					Guid guid = Guid.Empty;
					if (this.m_site != null)
					{
						guid = this.m_site.SiteId;
					}
					ULS.SendTraceTag(17367704U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Could not get the Site Template for the Site {0}", new object[] { guid.ToString() });
				}
				return text;
			}
		}

		// Token: 0x17003D32 RID: 15666
		// (get) Token: 0x0600CA7E RID: 51838 RVA: 0x00511618 File Offset: 0x0050F818
		internal string ScopeParentUrl
		{
			get
			{
				if (this.IsAdminScoped)
				{
					return this.m_admin.ScopeParentUrl;
				}
				if (this.m_scope == SPFeatureScope.Site)
				{
					return this.m_site.Url;
				}
				if (this.m_scope == SPFeatureScope.Web)
				{
					return this.m_web.Url;
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x17003D33 RID: 15667
		// (get) Token: 0x0600CA7F RID: 51839 RVA: 0x00511668 File Offset: 0x0050F868
		internal SPFeatureScope Scope
		{
			get
			{
				return this.m_scope;
			}
		}

		// Token: 0x17003D34 RID: 15668
		// (get) Token: 0x0600CA80 RID: 51840 RVA: 0x00511670 File Offset: 0x0050F870
		// (set) Token: 0x0600CA81 RID: 51841 RVA: 0x00511678 File Offset: 0x0050F878
		internal SPFeatureBatchActivator BatchActivator
		{
			get
			{
				return this.m_batchActivator;
			}
			set
			{
				this.m_batchActivator = value;
			}
		}

		// Token: 0x0600CA82 RID: 51842 RVA: 0x00511681 File Offset: 0x0050F881
		internal void Undirty()
		{
		}

		// Token: 0x17003D35 RID: 15669
		// (get) Token: 0x0600CA83 RID: 51843 RVA: 0x00511683 File Offset: 0x0050F883
		internal bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003D36 RID: 15670
		// (get) Token: 0x0600CA84 RID: 51844 RVA: 0x00511688 File Offset: 0x0050F888
		internal int Hash
		{
			get
			{
				if (this.m_hash == Guid.Empty.GetHashCode())
				{
					if (!this.IsAdminScoped)
					{
						this.EnsureFeaturesData(false);
						using (List<SPFeature>.Enumerator enumerator = this.m_lstfeat.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								SPFeature spfeature = enumerator.Current;
								this.m_hash ^= spfeature.Hash;
							}
							goto IL_00B0;
						}
					}
					foreach (SPAdminFeature spadminFeature in this.m_admin)
					{
						this.m_hash ^= spadminFeature.Hash;
					}
				}
				IL_00B0:
				return this.m_hash;
			}
		}

		// Token: 0x0600CA85 RID: 51845 RVA: 0x00511768 File Offset: 0x0050F968
		internal SPFeatureCollection(SPWebService svcScope)
		{
			this.m_scope = SPFeatureScope.Farm;
			this.m_admin = new SPAdminFeatureCollection(this, svcScope);
		}

		// Token: 0x0600CA86 RID: 51846 RVA: 0x005117A8 File Offset: 0x0050F9A8
		internal SPFeatureCollection(SPWebApplication webappScope)
		{
			this.m_scope = SPFeatureScope.WebApplication;
			this.m_admin = new SPAdminFeatureCollection(this, webappScope);
		}

		// Token: 0x0600CA87 RID: 51847 RVA: 0x005117E8 File Offset: 0x0050F9E8
		internal SPFeatureCollection(SPSite siteScope)
		{
			this.m_scope = SPFeatureScope.Site;
			this.m_site = siteScope;
		}

		// Token: 0x0600CA88 RID: 51848 RVA: 0x00511824 File Offset: 0x0050FA24
		internal SPFeatureCollection(SPWeb webScope)
		{
			this.m_scope = SPFeatureScope.Web;
			this.m_web = webScope;
		}

		// Token: 0x0600CA89 RID: 51849 RVA: 0x00511860 File Offset: 0x0050FA60
		internal bool NeedsFeatureUpgradeByType(SPSiteUpgradeType upgradeType, SPManager upgradeManager, int compatibilityLevel)
		{
			if (upgradeManager.Log.ShouldLog(LogLevel.Verbose))
			{
				upgradeManager.Log.VerboseTag(2467092U, string.Format(CultureInfo.InvariantCulture, "Checking NeedsFeatureUpgradeByType [{0}, {1}].", new object[]
				{
					this.ToString(),
					upgradeType.ToString()
				}));
			}
			int num = ((upgradeType == SPSiteUpgradeType.VersionUpgrade) ? 15 : compatibilityLevel);
			foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)this))
			{
				SPFeatureDefinition spfeatureDefinition = spfeature.Definitions[spfeature.DefinitionId, num];
				if (spfeatureDefinition != null && spfeatureDefinition.Version > spfeature.Version)
				{
					if (upgradeManager.Log.ShouldLog(LogLevel.Debug))
					{
						upgradeManager.Log.DebugTag(2467093U, string.Format(CultureInfo.InvariantCulture, "NeedsFeatureUpgradeByType [{0}] true because of feature [{1}] with instance version [{2}] < [{3}] definition version {4}.", new object[]
						{
							upgradeType.ToString(),
							spfeatureDefinition.NameAndIdString,
							spfeature.Version.ToString(),
							spfeatureDefinition.Version.ToString(),
							spfeature.ScopeAndLocationString
						}));
					}
					return true;
				}
				if (spfeatureDefinition == null)
				{
					if (upgradeManager.Log.ShouldLog(LogLevel.Verbose))
					{
						upgradeManager.Log.VerboseTag(2467094U, string.Format(CultureInfo.InvariantCulture, "NeedsFeatureUpgradeByType [{0}] skipping feature [{1}] with instance version {2}] due to missing feature definition {3}.", new object[]
						{
							upgradeType.ToString(),
							spfeature.DefinitionId.ToString(),
							spfeature.Version.ToString(),
							spfeature.ScopeAndLocationString
						}));
					}
				}
				else if (upgradeManager.Log.ShouldLog(LogLevel.Verbose))
				{
					upgradeManager.Log.VerboseTag(2467095U, string.Format(CultureInfo.InvariantCulture, "NeedsFeatureUpgradeByType [{0}] skipping site feature [{1}] with instance version [{2}] >= [{3}] definition version {4}.", new object[]
					{
						upgradeType.ToString(),
						spfeatureDefinition.NameAndIdString,
						spfeature.Version.ToString(),
						spfeatureDefinition.Version.ToString(),
						spfeature.ScopeAndLocationString
					}));
				}
			}
			if (upgradeManager.Log.ShouldLog(LogLevel.Verbose))
			{
				upgradeManager.Log.VerboseTag(2467096U, string.Format(CultureInfo.InvariantCulture, "NeedsFeatureUpgradeByType [{0}] returning false.", new object[] { upgradeType.ToString() }));
			}
			return false;
		}

		// Token: 0x0600CA8A RID: 51850 RVA: 0x00511B0C File Offset: 0x0050FD0C
		private List<SPFeature> FetchActiveFeaturesFromSessionCache(SPWeb webCachedSession)
		{
			List<SPFeature> list = null;
			SP2DSafeArrayWriter sp2DSafeArrayWriter = webCachedSession.FetchActiveFeaturesFromRequest(this.m_scope);
			if (sp2DSafeArrayWriter != null)
			{
				list = new List<SPFeature>();
				object[,] dataArray = sp2DSafeArrayWriter.DataArray;
				int rowCount = sp2DSafeArrayWriter.RowCount;
				int num = 0;
				while (dataArray != null && num < rowCount)
				{
					Guid guid = (Guid)dataArray[0, num];
					string text = dataArray[1, num].ToString();
					Version version = Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion(text);
					string text2 = dataArray[2, num].ToString();
					string text3 = dataArray[3, num].ToString();
					SPSolutionLevel spsolutionLevel = (SPSolutionLevel)dataArray[4, num];
					int num2 = (int)dataArray[5, num];
					string text4 = dataArray[6, num].ToString();
					string text5 = dataArray[7, num].ToString();
					string text6 = dataArray[8, num].ToString();
					int num3 = (int)((short)dataArray[9, num]);
					bool flag = (byte)dataArray[10, num] != 0;
					SPUserSolutionFlags spuserSolutionFlags = (SPUserSolutionFlags)dataArray[11, num];
					SPUserSolutionDelayLoadInformation spuserSolutionDelayLoadInformation = null;
					if (!string.IsNullOrEmpty(text2))
					{
						spuserSolutionDelayLoadInformation = new SPUserSolutionDelayLoadInformation(text5, text4, string.IsNullOrEmpty(text6) ? null : new Guid?(new Guid(text6)), (SPUserSolutionStatus)num3, flag, spuserSolutionFlags);
					}
					SPFeature spfeature = new SPFeature(this.m_scope, null, null, this.m_site, this.m_web, guid, string.IsNullOrEmpty(text2) ? Guid.Empty : new Guid(text2), string.IsNullOrEmpty(text3) ? null : new Guid?(new Guid(text3)), spsolutionLevel, null, version, (SPFeatureFlags)num2, null, spuserSolutionDelayLoadInformation);
					list.Add(spfeature);
					HttpContext httpContext = HttpContext.Current;
					if (httpContext != null && httpContext.Request != null && !Microsoft.SharePoint.Utilities.SPUtility.IsSearchCrawlerRequest(httpContext.Request))
					{
						spfeature.RuntimeUpgrade();
					}
					num++;
				}
			}
			return list;
		}

		// Token: 0x0600CA8B RID: 51851 RVA: 0x00511CFC File Offset: 0x0050FEFC
		internal void EnsureFeaturesData(bool force = false)
		{
			if (this.m_lstfeat == null)
			{
				SPWeb spweb = null;
				if (this.Scope == SPFeatureScope.Web)
				{
					spweb = this.m_web;
				}
				else if (this.Scope == SPFeatureScope.Site)
				{
					spweb = this.m_site.FindWebInOpenedWebs(Guid.Empty);
				}
				if (spweb != null)
				{
					this.m_lstfeat = this.FetchActiveFeaturesFromSessionCache(spweb);
				}
			}
			if (this.m_lstfeat == null || force)
			{
				List<SPFeature> list = new List<SPFeature>();
				SPWeb web = this.m_web;
				SPSite spsite = this.m_site;
				Guid guid;
				if (this.m_scope == SPFeatureScope.Web)
				{
					guid = web.ID;
					spsite = web.Site;
				}
				else
				{
					guid = Guid.Empty;
				}
				SPWeb spweb2;
				if (this.Scope == SPFeatureScope.Web)
				{
					spweb2 = this.m_web;
				}
				else
				{
					spweb2 = this.m_site.RootWeb;
				}
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.AccessFeatureListAndProps, spweb2))
				{
					SqlSession sqlSession = spsite.SqlSession;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetWebFeatureList(new Guid?(spsite.ID), new Guid?(guid), new int?(1), null))
					{
						using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
						{
							while (sqlDataReader.Read())
							{
								string text = sqlDataReader[0].ToString();
								Guid guid2 = new Guid(text);
								text = sqlDataReader[1].ToString();
								Version version = Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion(text);
								text = sqlDataReader[2].ToString();
								Guid guid3 = (string.IsNullOrEmpty(text) ? Guid.Empty : new Guid(text));
								string text2 = sqlDataReader[3].ToString();
								text = sqlDataReader[4].ToString();
								Guid? guid4 = (string.IsNullOrEmpty(text) ? null : new Guid?(new Guid(text)));
								SPSolutionLevel spsolutionLevel = (SPSolutionLevel)sqlDataReader[5];
								int num = (int)sqlDataReader[6];
								string text3 = sqlDataReader[7].ToString();
								Guid? guid5 = (sqlDataReader.IsDBNull(8) ? null : new Guid?(sqlDataReader.GetGuid(8)));
								int num2 = (int)(sqlDataReader.IsDBNull(9) ? 0 : sqlDataReader.GetInt16(9));
								bool flag = !sqlDataReader.IsDBNull(10) && sqlDataReader.GetByte(10) != 0;
								SPUserSolutionFlags spuserSolutionFlags = (sqlDataReader.IsDBNull(11) ? SPUserSolutionFlags.None : ((SPUserSolutionFlags)sqlDataReader[11]));
								SPUserSolutionDelayLoadInformation spuserSolutionDelayLoadInformation = null;
								if (Guid.Empty != guid3)
								{
									spuserSolutionDelayLoadInformation = new SPUserSolutionDelayLoadInformation(text3, text2, guid5, (SPUserSolutionStatus)num2, flag, spuserSolutionFlags);
								}
								SPFeature spfeature = new SPFeature(this.m_scope, null, null, this.m_site, this.m_web, guid2, guid3, guid4, spsolutionLevel, null, version, (SPFeatureFlags)num, null, spuserSolutionDelayLoadInformation);
								list.Add(spfeature);
							}
						}
					}
					this.m_lstfeat = list;
				}
			}
		}

		// Token: 0x0600CA8C RID: 51852 RVA: 0x00512028 File Offset: 0x00510228
		internal SPFeature GetFeature(Guid featid)
		{
			if (this.IsAdminScoped)
			{
				return this.m_admin.GetFeature(featid);
			}
			this.EnsureFeaturesData(false);
			int num;
			return this.FindFeature(featid, out num);
		}

		// Token: 0x0600CA8D RID: 51853 RVA: 0x0051205C File Offset: 0x0051025C
		private SPFeature FindFeature(Guid featid, out int ifeatFound)
		{
			ifeatFound = -1;
			for (int i = 0; i < this.m_lstfeat.Count; i++)
			{
				SPFeature spfeature = this.m_lstfeat[i];
				if (featid == spfeature.DefinitionId)
				{
					ifeatFound = i;
					return spfeature;
				}
			}
			return null;
		}

		// Token: 0x0600CA8E RID: 51854 RVA: 0x005120A4 File Offset: 0x005102A4
		internal List<SPFeatureDefinition> CheckFeatureDependencies(SPFeatureDefinition featdef, bool fActivateHidden, bool fUpgrade, bool fForce, bool fMarkOnly)
		{
			List<SPRequiredFeature> list = null;
			return this.CheckFeatureDependencies(featdef, fActivateHidden, fUpgrade, fForce, true, fMarkOnly, ref list);
		}

		// Token: 0x0600CA8F RID: 51855 RVA: 0x005120C4 File Offset: 0x005102C4
		internal List<SPFeatureDefinition> CheckFeatureDependencies(SPFeatureDefinition featdef, bool fActivateHidden, bool fUpgrade, bool fForce, bool fThrowError, bool fMarkOnly, ref List<SPRequiredFeature> missingFeatures)
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			SPRequiredFeature.FailureReason failureReason = SPRequiredFeature.FailureReason.Other;
			string text = string.Empty;
			SPSite site = this.m_site;
			foreach (object obj in featdef.ActivationDependencies)
			{
				SPFeatureDependency spfeatureDependency = (SPFeatureDependency)obj;
				SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(spfeatureDependency.FeatureId, site, this.m_web);
				bool flag = false;
				try
				{
					flag = this.CheckFeatureDependency(featdef, spfeatureDependency, fActivateHidden, fUpgrade, fForce, fMarkOnly, out failureReason);
				}
				catch (Exception ex)
				{
					if (fThrowError)
					{
						string text2 = SPResource.GetString("FeatureDependencyException", new object[] { featdef.DisplayName, featdef.Id }) + ": " + ex.ToString();
						ULS.SendTraceTag(926246503U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { text2 });
						if (!fForce)
						{
							throw;
						}
					}
					if (missingFeatures != null)
					{
						if (null == definition)
						{
							failureReason = SPRequiredFeature.FailureReason.NotFound;
						}
						SPRequiredFeature.FailureReason failureReason2 = failureReason;
						if (failureReason2 == SPRequiredFeature.FailureReason.NotFound)
						{
							missingFeatures.Add(new SPRequiredFeature(spfeatureDependency.FeatureId, spfeatureDependency.FeatureTitle, spfeatureDependency.FeatureDescription, spfeatureDependency.SolutionId, spfeatureDependency.SolutionName, spfeatureDependency.SolutionTitle, spfeatureDependency.SolutionUrl, "NOSCOPE", failureReason));
						}
						else
						{
							SPUserSolution spuserSolution = site.Solutions[definition.SolutionId];
							text = ((spuserSolution == null) ? string.Empty : spuserSolution.Name);
							missingFeatures.Add(new SPRequiredFeature(spfeatureDependency.FeatureId, definition.GetTitle(SPContext.Current.Web.LanguageCulture), definition.GetDescription(SPContext.Current.Web.LanguageCulture), definition.SolutionId, text, "SOLUTIONTITLE", "SOLUTIONURL", definition.Scope.ToString(), failureReason));
						}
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

		// Token: 0x0600CA90 RID: 51856 RVA: 0x0051230C File Offset: 0x0051050C
		private bool CheckSameScopeDependency(SPFeatureDefinition featdefDependant, SPFeatureDependency featdep, SPFeatureDefinition featdefDependency, bool fActivateHidden, bool fUpgrade, bool fForce, bool fMarkOnly)
		{
			bool flag = false;
			SPFeature spfeature = this.GetFeature(featdefDependency.Id);
			if (spfeature != null)
			{
				try
				{
					if (spfeature.Version < featdep.MinimumVersion && ((fForce && featdefDependency.Version > spfeature.Version) || (fUpgrade && featdefDependency.Version >= featdep.MinimumVersion)))
					{
						spfeature.Upgrade(fForce);
					}
				}
				catch (Exception ex)
				{
					string text = SPResource.GetString("ExceptionOnFeatureUpgrade", new object[]
					{
						spfeature.Definition.DisplayName,
						spfeature.Definition.Id.ToString()
					}) + ": " + ex.ToString();
					ULS.SendTraceTag(963014262U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { text });
					if (!fForce)
					{
						throw;
					}
				}
				flag = fForce || spfeature.Version >= featdep.MinimumVersion;
			}
			else if (fActivateHidden && featdefDependency.Hidden)
			{
				try
				{
					this.AddInternal(featdefDependency, null, null, SPFeatureActivateFlags.Activate, fForce, fMarkOnly);
				}
				catch (DuplicateNameException ex2)
				{
					string @string = SPResource.GetString(CultureInfo.InvariantCulture, "FeatureAlreadyActivated", new object[]
					{
						featdefDependency.DisplayName,
						featdefDependency.Id,
						this.ScopeParentUrl + " : " + ex2.ToString()
					});
					ULS.SendTraceTag(2123226U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "{0}", new object[] { @string });
				}
				catch (Exception ex3)
				{
					string text2 = SPResource.GetString("FeatureActivationDependencyThrew", new object[] { featdefDependant.Id, featdefDependency.Id }) + ": " + ex3.ToString();
					ULS.SendTraceTag(946303610U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { text2 });
					if (!fForce)
					{
						throw;
					}
				}
				if (fForce)
				{
					flag = true;
				}
				else
				{
					spfeature = this.GetFeature(featdefDependency.Id);
					if (spfeature != null && spfeature.Version >= featdep.MinimumVersion)
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600CA91 RID: 51857 RVA: 0x00512588 File Offset: 0x00510788
		private bool CheckUpScopeDependency(SPFeatureDefinition featdefDependant, SPFeatureDependency featdep, SPFeatureDefinition featdefDependency, bool fUpgrade, bool fForce)
		{
			bool flag = false;
			SPFeatureCollection spfeatureCollection = null;
			if (this.Scope == SPFeatureScope.Web)
			{
				SPWeb spweb = (SPWeb)this.ScopeParent;
				if (featdefDependency.Scope == SPFeatureScope.Site)
				{
					spfeatureCollection = spweb.Site.Features;
				}
				else if (featdefDependency.Scope == SPFeatureScope.WebApplication)
				{
					spfeatureCollection = spweb.Site.WebApplication.Features;
				}
				else
				{
					SPWebService spwebService = (SPWebService)spweb.Site.WebApplication.Parent;
					spfeatureCollection = spwebService.Features;
				}
			}
			else if (this.Scope == SPFeatureScope.Site)
			{
				SPSite spsite = (SPSite)this.ScopeParent;
				if (featdefDependency.Scope == SPFeatureScope.WebApplication)
				{
					spfeatureCollection = spsite.WebApplication.Features;
				}
				else
				{
					SPWebService spwebService2 = (SPWebService)spsite.WebApplication.Parent;
					spfeatureCollection = spwebService2.Features;
				}
			}
			else if (this.Scope == SPFeatureScope.WebApplication)
			{
				SPWebApplication spwebApplication = (SPWebApplication)this.ScopeParent;
				SPWebService spwebService3 = (SPWebService)spwebApplication.Parent;
				spfeatureCollection = spwebService3.Features;
			}
			SPFeature spfeature = spfeatureCollection[featdefDependency.Id];
			if (spfeature != null)
			{
				if (spfeature.Version < featdep.MinimumVersion && ((fForce && featdefDependency.Version > spfeature.Version) || (fUpgrade && featdefDependency.Version >= featdep.MinimumVersion)))
				{
					spfeature.Upgrade(fForce);
				}
				flag = fForce || spfeature.Version >= featdep.MinimumVersion;
			}
			return flag;
		}

		// Token: 0x0600CA92 RID: 51858 RVA: 0x005126F8 File Offset: 0x005108F8
		private bool CheckFeatureDependency(SPFeatureDefinition featdefDependant, SPFeatureDependency featdep, bool fActivateHidden, bool fUpgrade, bool fForce, bool fMarkOnly, out SPRequiredFeature.FailureReason errType)
		{
			Guid featureId = featdep.FeatureId;
			SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(featdep.FeatureId, this.m_site, this.m_web);
			if (definition == null)
			{
				errType = SPRequiredFeature.FailureReason.NotFound;
				throw new SPException(SPResource.GetString("FeatureActivationDependencyNotInstalled", new object[] { featureId, featdefDependant.DisplayName, featdefDependant.Id }));
			}
			if (definition.Hidden && definition.ActivationDependencies.Count != 0)
			{
				errType = SPRequiredFeature.FailureReason.HiddenHasDependent;
				throw new SPException(SPResource.GetString("FeatureHiddenDependencyHasDependencies", new object[] { definition.DisplayName, definition.Id, featdefDependant.DisplayName, featdefDependant.Id }));
			}
			if (definition.Scope > featdefDependant.Scope)
			{
				errType = SPRequiredFeature.FailureReason.DependentHasLowerScope;
				throw new SPException(SPResource.GetString("FeatureActivationDependencyNotUpScope", new object[]
				{
					definition.DisplayName,
					featureId,
					featdefDependant.DisplayName,
					featdefDependant.Id,
					definition.Scope.ToString(),
					featdefDependant.Scope.ToString()
				}));
			}
			bool flag;
			if (definition.Scope == featdefDependant.Scope)
			{
				flag = this.CheckSameScopeDependency(featdefDependant, featdep, definition, fActivateHidden, fUpgrade, fForce, fMarkOnly);
			}
			else
			{
				flag = this.CheckUpScopeDependency(featdefDependant, featdep, definition, fUpgrade, fForce);
			}
			errType = SPRequiredFeature.FailureReason.Other;
			return flag;
		}

		// Token: 0x0600CA93 RID: 51859 RVA: 0x00512888 File Offset: 0x00510A88
		internal void DeactivateHiddenFeatureDependencies(SPFeatureDefinition featdefDependent, bool fForce)
		{
			if (featdefDependent == null)
			{
				return;
			}
			if (featdefDependent.Hidden)
			{
				return;
			}
			foreach (object obj in featdefDependent.ActivationDependencies)
			{
				SPFeatureDependency spfeatureDependency = (SPFeatureDependency)obj;
				SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(spfeatureDependency.FeatureId, this.m_site, this.m_web);
				if (!(definition == null) && this.GetFeature(spfeatureDependency.FeatureId) != null && definition.Hidden && definition.Scope == this.Scope)
				{
					bool flag = this.FeatureHasActiveDependants(spfeatureDependency.FeatureId);
					bool flag2 = this.FeatureIsStapled(spfeatureDependency.FeatureId);
					if (!flag && !flag2)
					{
						this.DeactivateHiddenFeatureDependency(featdefDependent, definition, fForce);
					}
				}
			}
		}

		// Token: 0x0600CA94 RID: 51860 RVA: 0x00512968 File Offset: 0x00510B68
		private void DeactivateHiddenFeatureDependency(SPFeatureDefinition featdefDependant, SPFeatureDefinition featdefDependency, bool fForce)
		{
			try
			{
				this.Remove(featdefDependency.Id, fForce);
			}
			catch (Exception ex)
			{
				string text = SPResource.GetString("FeatureDeactivationDependencyException", new object[] { featdefDependant.DisplayName, featdefDependant.Id, featdefDependency.DisplayName, featdefDependency.Id }) + ": " + ex.ToString();
				ULS.SendTraceTag(930363491U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { text });
				if (!fForce)
				{
					throw;
				}
			}
		}

		// Token: 0x0600CA95 RID: 51861 RVA: 0x00512A10 File Offset: 0x00510C10
		private bool FeatureHasActiveDependants(Guid featidDependee)
		{
			bool flag = false;
			foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)this))
			{
				if (!(null == spfeature.Definition) && !spfeature.Definition.Hidden)
				{
					SPFeatureDependencyCollection activationDependencies = spfeature.Definition.ActivationDependencies;
					if (activationDependencies.Contains(featidDependee))
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600CA96 RID: 51862 RVA: 0x00512A88 File Offset: 0x00510C88
		private bool FeatureIsStapled(Guid featid)
		{
			if (this.IsAdminScoped)
			{
				return false;
			}
			List<SPTemplateAssociationElement> list;
			if (this.Scope == SPFeatureScope.Web)
			{
				SPWeb web = this.m_web;
				string webTemplateConfiguration = web.WebTemplateConfiguration;
				list = SPTemplateAssociationElement.DetermineWebScopedTemplateAssociations(web.Site, web, webTemplateConfiguration);
			}
			else
			{
				SPSite site = this.m_site;
				string webTemplateConfiguration2 = site.RootWeb.WebTemplateConfiguration;
				list = SPTemplateAssociationElement.DetermineSiteScopedTemplateAssociations(site, webTemplateConfiguration2);
			}
			foreach (SPTemplateAssociationElement sptemplateAssociationElement in list)
			{
				if (sptemplateAssociationElement.FeatureId == featid)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600CA97 RID: 51863 RVA: 0x00512B3C File Offset: 0x00510D3C
		internal SPFeatureDefinition GetFeatureDefinition(Guid featureId, SPFeatureDefinitionScope featdefScope)
		{
			int num = 15;
			if (this.m_site != null)
			{
				num = this.m_site.CompatibilityLevel;
			}
			return this.GetFeatureDefinition(featureId, featdefScope, num);
		}

		// Token: 0x0600CA98 RID: 51864 RVA: 0x00512B6C File Offset: 0x00510D6C
		internal SPFeatureDefinition GetFeatureDefinition(Guid featureId, SPFeatureDefinitionScope featdefScope, int compatibilityLevel)
		{
			SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(featureId, featdefScope, this.m_site, this.m_web, compatibilityLevel);
			if (null != definition && definition.Scope != this.m_scope)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "FeatureActivatedAtWrongScope", new object[]
				{
					featureId,
					definition.Scope.ToString(),
					this.m_scope.ToString()
				}));
			}
			return definition;
		}

		// Token: 0x04008290 RID: 33424
		private static readonly Guid DisableOMBug3148128FixKillSwitchGuid = new Guid("107a88a6-835a-4a7c-bd6c-0a67bfca9e53");

		// Token: 0x04008291 RID: 33425
		private static readonly string DisableOMBug3148128FixKillSwitchLastModifiedDate = "09/21/2016";

		// Token: 0x04008292 RID: 33426
		private static readonly string DisableOMBug3148128FixKillSwitchLabel = "SPFeatureCollection_DisableOMBug3148128FixKillSwitch";

		// Token: 0x04008293 RID: 33427
		private SPFeatureScope m_scope;

		// Token: 0x04008294 RID: 33428
		private SPSite m_site;

		// Token: 0x04008295 RID: 33429
		private SPWeb m_web;

		// Token: 0x04008296 RID: 33430
		private List<SPFeature> m_lstfeat;

		// Token: 0x04008297 RID: 33431
		private SPAdminFeatureCollection m_admin;

		// Token: 0x04008298 RID: 33432
		private SPFeatureBatchActivator m_batchActivator;

		// Token: 0x04008299 RID: 33433
		private int m_hash = Guid.Empty.GetHashCode();

		// Token: 0x020013CA RID: 5066
		private class SPFeatureCollectionEnumerator : IEnumerator<SPFeature>, IEnumerator, IDisposable
		{
			// Token: 0x0600CA9A RID: 51866 RVA: 0x00512C17 File Offset: 0x00510E17
			internal SPFeatureCollectionEnumerator(SPFeatureCollection featcoll)
			{
				this.m_featcoll = featcoll;
				this.m_ifeat = -1;
				if (featcoll.IsAdminScoped)
				{
					this.m_ienumAdmin = featcoll.m_admin.GetEnumerator();
				}
			}

			// Token: 0x17003D37 RID: 15671
			// (get) Token: 0x0600CA9B RID: 51867 RVA: 0x00512C48 File Offset: 0x00510E48
			object IEnumerator.Current
			{
				get
				{
					if (this.m_ienumAdmin != null)
					{
						SPAdminFeature spadminFeature = this.m_ienumAdmin.Current;
						return new SPFeature(spadminFeature);
					}
					return this.m_featcoll.ItemAtIndex(this.m_ifeat);
				}
			}

			// Token: 0x17003D38 RID: 15672
			// (get) Token: 0x0600CA9C RID: 51868 RVA: 0x00512C84 File Offset: 0x00510E84
			SPFeature IEnumerator<SPFeature>.Current
			{
				get
				{
					SPFeature spfeature = ((IEnumerator)this).Current as SPFeature;
					while (spfeature == null && ((IEnumerator)this).MoveNext())
					{
						spfeature = ((IEnumerator)this).Current as SPFeature;
					}
					return spfeature;
				}
			}

			// Token: 0x0600CA9D RID: 51869 RVA: 0x00512CB8 File Offset: 0x00510EB8
			bool IEnumerator.MoveNext()
			{
				if (this.m_ienumAdmin != null)
				{
					return this.m_ienumAdmin.MoveNext();
				}
				this.m_ifeat++;
				if (this.m_featcoll.IsDirty)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				return this.m_ifeat < this.m_featcoll.Count;
			}

			// Token: 0x0600CA9E RID: 51870 RVA: 0x00512D12 File Offset: 0x00510F12
			void IEnumerator.Reset()
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600CA9F RID: 51871 RVA: 0x00512D19 File Offset: 0x00510F19
			void IDisposable.Dispose()
			{
				if (this.m_ienumAdmin != null)
				{
					this.m_ienumAdmin.Dispose();
				}
			}

			// Token: 0x0400829A RID: 33434
			private SPFeatureCollection m_featcoll;

			// Token: 0x0400829B RID: 33435
			private IEnumerator<SPAdminFeature> m_ienumAdmin;

			// Token: 0x0400829C RID: 33436
			private int m_ifeat;
		}
	}
}
