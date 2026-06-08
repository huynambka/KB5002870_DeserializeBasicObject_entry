using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(IEnumerator))]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(IEnumerator<SPFeature>))]
[SubsetCallableType]
public sealed class SPFeatureQueryResultCollection : IEnumerator<SPFeature>, IDisposable, IEnumerator, IEnumerable<SPFeature>, IEnumerable
{
	private IEnumerator m_enumerator;

	private SPWebApplication m_webApp;

	private SPSite m_site;

	private SPWeb m_web;

	private Dictionary<Guid, Version> m_upgradedDependencies;

	SPFeature IEnumerator<SPFeature>.Current
	{
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
		get
		{
			SPFeature sPFeature = (SPFeature)m_enumerator.Current;
			if (sPFeature != null)
			{
				sPFeature.ParentQueryResultCollection = this;
				UpdateVersionIfAlreadyUpgraded(sPFeature);
			}
			return sPFeature;
		}
	}

	object IEnumerator.Current
	{
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
		get
		{
			SPFeature sPFeature = (SPFeature)m_enumerator.Current;
			if (sPFeature != null)
			{
				try
				{
					sPFeature.ParentQueryResultCollection = this;
					UpdateVersionIfAlreadyUpgraded(sPFeature);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(963014264u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Error flagging already upgraded {0} {1} as upgraded, exception thrown: {2}", sPFeature.Definition.NameAndIdString, sPFeature.ScopeAndLocationString, ex.ToString());
				}
			}
			return sPFeature;
		}
	}

	internal event EventHandler<SPExceptionEventArgs> MoveNextException;

	internal SPFeatureQueryResultCollection(IEnumerator<SPFeature> enumerator)
	{
		if (enumerator == null)
		{
			throw new ArgumentNullException("enumerator");
		}
		m_enumerator = enumerator;
	}

	public IEnumerator<SPFeature> GetEnumerator()
	{
		return this;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return this;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
	bool IEnumerator.MoveNext()
	{
		bool result = false;
		for (int i = 0; i < 1000; i++)
		{
			try
			{
				result = m_enumerator.MoveNext();
			}
			catch (Exception exception)
			{
				if (this.MoveNextException != null)
				{
					OnMoveNextException(new SPExceptionEventArgs(exception));
					continue;
				}
				throw;
			}
			break;
		}
		return result;
	}

	internal void OnMoveNextException(SPExceptionEventArgs eventArgs)
	{
		this.MoveNextException?.Invoke(this, eventArgs);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
	void IEnumerator.Reset()
	{
		m_enumerator?.Reset();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDisposable.Dispose()
	{
		if (m_enumerator is IEnumerator<SPFeature> enumerator)
		{
			enumerator.Dispose();
		}
	}

	internal void AddUpgradedDependency(SPFeature feature, SPWebApplication webApp, SPSite site, SPWeb web)
	{
		if (m_upgradedDependencies == null || (m_webApp != webApp && (!(null != m_webApp) || !(null != webApp) || !(m_webApp.Id == webApp.Id))) || (m_site != site && (m_site == null || site == null || !(m_site.ID == site.ID))) || (m_web != web && (m_web == null || web == null || !(m_web.ID == web.ID))))
		{
			m_webApp = webApp;
			m_site = site;
			m_web = web;
			m_upgradedDependencies = new Dictionary<Guid, Version>();
		}
		if (feature != null)
		{
			m_upgradedDependencies[feature.Definition.Id] = feature.Version;
		}
	}

	internal void UpdateVersionIfAlreadyUpgraded(SPFeature feature)
	{
		if (m_upgradedDependencies != null && m_upgradedDependencies.TryGetValue(feature.Definition.Id, out var value))
		{
			SPWebApplication currentWebApplication = ((SPFeatureEnumeratorBase)m_enumerator).CurrentWebApplication;
			SPSite currentSite = ((SPFeatureEnumeratorBase)m_enumerator).CurrentSite;
			SPWeb currentWeb = ((SPFeatureEnumeratorBase)m_enumerator).CurrentWeb;
			if ((m_webApp == currentWebApplication || (null != m_webApp && null != currentWebApplication && m_webApp.Id == currentWebApplication.Id)) && (m_site == currentSite || (m_site != null && currentSite != null && m_site.ID == currentSite.ID)) && (m_web == currentWeb || (m_web != null && currentWeb != null && m_web.ID == currentWeb.ID)))
			{
				feature.Version = value;
			}
		}
	}
}
