using System;
using System.Data;
using System.Globalization;
using System.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

internal class SPAdminFeatureCollection : SPPersistedChildCollection<SPAdminFeature>
{
	private SPFeatureCollection m_featcoll;

	private SPWebService m_svc;

	private SPWebApplication m_webapp;

	internal object ScopeParent
	{
		get
		{
			if (m_svc != null)
			{
				return m_svc;
			}
			return m_webapp;
		}
	}

	internal string ScopeParentUrl
	{
		get
		{
			if (m_svc != null)
			{
				return SPResource.GetString("FarmTypeName");
			}
			SPUrlZone zone = SPUrlZone.Default;
			if (SPContext.Current != null)
			{
				zone = SPContext.Current.Site.Zone;
			}
			return m_webapp.GetResponseUri(zone).ToString();
		}
	}

	internal new SPAdminFeature this[Guid featid]
	{
		get
		{
			Guid guidWebApp = Guid.Empty;
			if (m_webapp != null)
			{
				guidWebApp = m_webapp.Id;
			}
			string name = SPAdminFeature.BuildAdminFeatureName(featid, guidWebApp);
			return GetValue<SPAdminFeature>(name);
		}
	}

	internal SPAdminFeatureCollection(SPFeatureCollection featcoll, SPWebService svc)
		: base((SPPersistedObject)svc)
	{
		m_featcoll = featcoll;
		m_svc = svc;
	}

	internal SPAdminFeatureCollection(SPFeatureCollection featcoll, SPWebApplication webapp)
		: base((SPPersistedObject)webapp)
	{
		m_featcoll = featcoll;
		m_webapp = webapp;
	}

	internal SPFeature GetFeature(Guid featid)
	{
		SPAdminFeature sPAdminFeature = this[featid];
		if (sPAdminFeature == null)
		{
			return null;
		}
		return new SPFeature(sPAdminFeature);
	}

	internal SPFeature Add(Guid featid, Version version, SPFeaturePropertyCollection props, bool fForce)
	{
		return Add(featid, null, version, props, fForce);
	}

	internal SPFeature Add(Guid featid, SPFeatureDefinition featdef, Version version, SPFeaturePropertyCollection props, bool fForce)
	{
		SPFeatureScope scope = ((!(m_svc != null)) ? SPFeatureScope.WebApplication : SPFeatureScope.Farm);
		SPFeature sPFeature = null;
		if (fForce)
		{
			if (null != m_svc)
			{
				sPFeature = m_svc.Features[featid];
			}
			else if (null != m_webapp)
			{
				sPFeature = m_webapp.Features[featid];
			}
			if (sPFeature != null)
			{
				sPFeature.Properties = props;
			}
		}
		if (sPFeature == null)
		{
			sPFeature = new SPFeature(scope, m_svc, m_webapp, null, null, featid, Guid.Empty, null, SPSolutionLevel.Active, featdef, version, SPFeatureFlags.None, props, null);
		}
		SPAdminFeature sPAdminFeature = null;
		try
		{
			sPAdminFeature = base.Add(sPFeature.AdminFeature);
		}
		catch (Exception ex)
		{
			if (ex is SPDuplicateObjectException)
			{
				string text = SPResource.GetString(CultureInfo.InvariantCulture, "FeatureAlreadyActivated", sPFeature.Definition.DisplayName, sPFeature.DefinitionId, ScopeParentUrl);
				ULS.SendTraceTag(943221557u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", text);
				if (!fForce)
				{
					throw new DuplicateNameException(text);
				}
			}
			else
			{
				ULS.SendTraceTag(943221558u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Activation: Failed to add the admin-scoped Feature '{0}' (id: '{1}') to the base collection, exception thrown: {2}", sPFeature.Definition.DisplayName, sPFeature.DefinitionId.ToString(), ex.ToString());
			}
			if (!fForce)
			{
				throw;
			}
		}
		try
		{
			sPFeature.Activate(null, null, props, SPFeatureActivateFlags.Activate, fForce);
		}
		catch (Exception)
		{
			if (!fForce)
			{
				if (sPAdminFeature != null)
				{
					base.Remove(sPAdminFeature.Id);
				}
				throw;
			}
		}
		return sPFeature;
	}

	public override void Remove(Guid featid)
	{
		Remove(featid, fForce: false);
	}

	public void Remove(Guid featidToRemove, bool fForce)
	{
		SPFarm local = SPFarm.Local;
		if (local != null && !local.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		Guid guidWebApp = ((m_webapp != null) ? m_webapp.Id : Guid.Empty);
		string name = SPAdminFeature.BuildAdminFeatureName(featidToRemove, guidWebApp);
		SPAdminFeature value = GetValue<SPAdminFeature>(name);
		if (value == null)
		{
			throw new InvalidOperationException(SPResource.GetString("FeatureNotActivatedAtScope", featidToRemove));
		}
		SPFeature sPFeature = new SPFeature(value);
		if (!SPFarm.CheckFlag((ServerDebugFlags)53508))
		{
			Guid guid = Guid.Parse("4CF046F3-38C7-495F-A7DA-A1292D32E8E9");
			if (featidToRemove == guid)
			{
				ULS.SendTraceTag(504963232u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Deactivation: AMSI Integration feature cannot be disabled.");
				throw new InvalidOperationException(SPResource.GetString("ExceptionOnFeatureForbidToRemove", (sPFeature != null && null != sPFeature.Definition) ? sPFeature.Definition.DisplayName : string.Empty, featidToRemove));
			}
		}
		try
		{
			sPFeature.Deactivate(null, null, fForce);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946758501u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Deactivation: Failed to deactivate the admin-scoped Feature '{0}' (id: '{1}'), exception thrown: {2}", (null != sPFeature.Definition) ? sPFeature.Definition.DisplayName : string.Empty, sPFeature.DefinitionId.ToString(), ex.ToString());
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
			ULS.SendTraceTag(946758502u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Deactivation: Failed to remove the admin-scoped Feature '{0}' (id: '{1}') from the collection, exception thrown: {2}", (null != sPFeature.Definition) ? sPFeature.Definition.DisplayName : string.Empty, sPFeature.DefinitionId.ToString(), ex2.ToString());
			if (!fForce)
			{
				throw;
			}
		}
		try
		{
			if (null != sPFeature.Definition)
			{
				m_featcoll.DeactivateHiddenFeatureDependencies(sPFeature.Definition, fForce);
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(946758503u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Deactivation: Failed to deactivate hidden dependencies for the admin-scoped Feature '{0}' (id: '{1}'), exception thrown: {2}", (null != sPFeature.Definition) ? sPFeature.Definition.DisplayName : string.Empty, sPFeature.DefinitionId.ToString(), ex3.ToString());
			if (!fForce)
			{
				throw;
			}
		}
	}
}
