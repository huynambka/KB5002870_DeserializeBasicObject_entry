using System;
using System.Data;
using System.Globalization;
using System.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x020013CB RID: 5067
	internal class SPAdminFeatureCollection : SPPersistedChildCollection<SPAdminFeature>
	{
		// Token: 0x0600CAA0 RID: 51872 RVA: 0x00512D2E File Offset: 0x00510F2E
		internal SPAdminFeatureCollection(SPFeatureCollection featcoll, SPWebService svc)
			: base(svc)
		{
			this.m_featcoll = featcoll;
			this.m_svc = svc;
		}

		// Token: 0x0600CAA1 RID: 51873 RVA: 0x00512D45 File Offset: 0x00510F45
		internal SPAdminFeatureCollection(SPFeatureCollection featcoll, SPWebApplication webapp)
			: base(webapp)
		{
			this.m_featcoll = featcoll;
			this.m_webapp = webapp;
		}

		// Token: 0x17003D39 RID: 15673
		// (get) Token: 0x0600CAA2 RID: 51874 RVA: 0x00512D5C File Offset: 0x00510F5C
		internal object ScopeParent
		{
			get
			{
				if (this.m_svc != null)
				{
					return this.m_svc;
				}
				return this.m_webapp;
			}
		}

		// Token: 0x17003D3A RID: 15674
		// (get) Token: 0x0600CAA3 RID: 51875 RVA: 0x00512D7C File Offset: 0x00510F7C
		internal string ScopeParentUrl
		{
			get
			{
				if (this.m_svc != null)
				{
					return SPResource.GetString("FarmTypeName", new object[0]);
				}
				SPUrlZone spurlZone = SPUrlZone.Default;
				if (SPContext.Current != null)
				{
					spurlZone = SPContext.Current.Site.Zone;
				}
				return this.m_webapp.GetResponseUri(spurlZone).ToString();
			}
		}

		// Token: 0x17003D3B RID: 15675
		internal SPAdminFeature this[Guid featid]
		{
			get
			{
				Guid guid = Guid.Empty;
				if (this.m_webapp != null)
				{
					guid = this.m_webapp.Id;
				}
				string text = SPAdminFeature.BuildAdminFeatureName(featid, guid);
				return base.GetValue<SPAdminFeature>(text);
			}
		}

		// Token: 0x0600CAA5 RID: 51877 RVA: 0x00512E14 File Offset: 0x00511014
		internal SPFeature GetFeature(Guid featid)
		{
			SPAdminFeature spadminFeature = this[featid];
			if (spadminFeature == null)
			{
				return null;
			}
			return new SPFeature(spadminFeature);
		}

		// Token: 0x0600CAA6 RID: 51878 RVA: 0x00512E3C File Offset: 0x0051103C
		internal SPFeature Add(Guid featid, Version version, SPFeaturePropertyCollection props, bool fForce)
		{
			return this.Add(featid, null, version, props, fForce);
		}

		// Token: 0x0600CAA7 RID: 51879 RVA: 0x00512E4C File Offset: 0x0051104C
		internal SPFeature Add(Guid featid, SPFeatureDefinition featdef, Version version, SPFeaturePropertyCollection props, bool fForce)
		{
			SPFeatureScope spfeatureScope = ((this.m_svc != null) ? SPFeatureScope.Farm : SPFeatureScope.WebApplication);
			SPFeature spfeature = null;
			if (fForce)
			{
				if (null != this.m_svc)
				{
					spfeature = this.m_svc.Features[featid];
				}
				else if (null != this.m_webapp)
				{
					spfeature = this.m_webapp.Features[featid];
				}
				if (spfeature != null)
				{
					spfeature.Properties = props;
				}
			}
			if (spfeature == null)
			{
				spfeature = new SPFeature(spfeatureScope, this.m_svc, this.m_webapp, null, null, featid, Guid.Empty, null, SPSolutionLevel.Active, featdef, version, SPFeatureFlags.None, props, null);
			}
			SPAdminFeature spadminFeature = null;
			try
			{
				spadminFeature = base.Add(spfeature.AdminFeature);
			}
			catch (Exception ex)
			{
				if (ex is SPDuplicateObjectException)
				{
					string @string = SPResource.GetString(CultureInfo.InvariantCulture, "FeatureAlreadyActivated", new object[]
					{
						spfeature.Definition.DisplayName,
						spfeature.DefinitionId,
						this.ScopeParentUrl
					});
					ULS.SendTraceTag(943221557U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { @string });
					if (!fForce)
					{
						throw new DuplicateNameException(@string);
					}
				}
				else
				{
					ULS.SendTraceTag(943221558U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Activation: Failed to add the admin-scoped Feature '{0}' (id: '{1}') to the base collection, exception thrown: {2}", new object[]
					{
						spfeature.Definition.DisplayName,
						spfeature.DefinitionId.ToString(),
						ex.ToString()
					});
				}
				if (!fForce)
				{
					throw;
				}
			}
			try
			{
				spfeature.Activate(null, null, props, SPFeatureActivateFlags.Activate, fForce);
			}
			catch (Exception)
			{
				if (!fForce)
				{
					if (spadminFeature != null)
					{
						base.Remove(spadminFeature.Id);
					}
					throw;
				}
			}
			return spfeature;
		}

		// Token: 0x0600CAA8 RID: 51880 RVA: 0x00513024 File Offset: 0x00511224
		public override void Remove(Guid featid)
		{
			this.Remove(featid, false);
		}

		// Token: 0x0600CAA9 RID: 51881 RVA: 0x00513030 File Offset: 0x00511230
		public void Remove(Guid featidToRemove, bool fForce)
		{
			SPFarm local = SPFarm.Local;
			if (local != null && !local.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			Guid guid = ((this.m_webapp != null) ? this.m_webapp.Id : Guid.Empty);
			string text = SPAdminFeature.BuildAdminFeatureName(featidToRemove, guid);
			SPAdminFeature value = base.GetValue<SPAdminFeature>(text);
			if (value == null)
			{
				throw new InvalidOperationException(SPResource.GetString("FeatureNotActivatedAtScope", new object[] { featidToRemove }));
			}
			SPFeature spfeature = new SPFeature(value);
			if (!SPFarm.CheckFlag(ServerDebugFlags.DisableAMSIFilterFeatureAlwaysOn))
			{
				Guid guid2 = Guid.Parse("4CF046F3-38C7-495F-A7DA-A1292D32E8E9");
				if (featidToRemove == guid2)
				{
					ULS.SendTraceTag(504963232U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Deactivation: AMSI Integration feature cannot be disabled.");
					throw new InvalidOperationException(SPResource.GetString("ExceptionOnFeatureForbidToRemove", new object[]
					{
						(spfeature != null && null != spfeature.Definition) ? spfeature.Definition.DisplayName : string.Empty,
						featidToRemove
					}));
				}
			}
			try
			{
				spfeature.Deactivate(null, null, fForce);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946758501U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Deactivation: Failed to deactivate the admin-scoped Feature '{0}' (id: '{1}'), exception thrown: {2}", new object[]
				{
					(null != spfeature.Definition) ? spfeature.Definition.DisplayName : string.Empty,
					spfeature.DefinitionId.ToString(),
					ex.ToString()
				});
				if (!fForce)
				{
					throw;
				}
			}
			try
			{
				base.Remove(value.Id);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(946758502U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Deactivation: Failed to remove the admin-scoped Feature '{0}' (id: '{1}') from the collection, exception thrown: {2}", new object[]
				{
					(null != spfeature.Definition) ? spfeature.Definition.DisplayName : string.Empty,
					spfeature.DefinitionId.ToString(),
					ex2.ToString()
				});
				if (!fForce)
				{
					throw;
				}
			}
			try
			{
				if (null != spfeature.Definition)
				{
					this.m_featcoll.DeactivateHiddenFeatureDependencies(spfeature.Definition, fForce);
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(946758503U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Deactivation: Failed to deactivate hidden dependencies for the admin-scoped Feature '{0}' (id: '{1}'), exception thrown: {2}", new object[]
				{
					(null != spfeature.Definition) ? spfeature.Definition.DisplayName : string.Empty,
					spfeature.DefinitionId.ToString(),
					ex3.ToString()
				});
				if (!fForce)
				{
					throw;
				}
			}
		}

		// Token: 0x0400829D RID: 33437
		private SPFeatureCollection m_featcoll;

		// Token: 0x0400829E RID: 33438
		private SPWebService m_svc;

		// Token: 0x0400829F RID: 33439
		private SPWebApplication m_webapp;
	}
}
