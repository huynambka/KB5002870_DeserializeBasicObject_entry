using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

internal class SPWebServiceFeatureEnumerator : SPFeatureEnumeratorBase, IEnumerator<SPFeature>, IDisposable, IEnumerator
{
	private SPFarm m_farm;

	private SPWebService m_webService;

	private IList<SPFeature> m_features;

	private IEnumerator m_servicesEnumerator;

	private IEnumerator m_webAppsEnumerator;

	private IEnumerator m_webAppFeatureEnumerator;

	private IEnumerator m_featuresEnumerator;

	SPFeature IEnumerator<SPFeature>.Current => m_feature;

	object IEnumerator.Current => m_feature;

	internal SPWebServiceFeatureEnumerator(GetFeaturesState state, SPFarm farm)
	{
		if (null == farm)
		{
			throw new ArgumentNullException("farm");
		}
		m_farm = farm;
		ConstructorCore(state);
	}

	internal SPWebServiceFeatureEnumerator(GetFeaturesState state, SPWebService webService)
	{
		if (null == webService)
		{
			throw new ArgumentNullException("webService");
		}
		m_webService = webService;
		ConstructorCore(state);
	}

	private void ConstructorCore(GetFeaturesState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		m_state = state;
		((IEnumerator)this).Reset();
	}

	bool IEnumerator.MoveNext()
	{
		m_feature = null;
		while (m_feature == null)
		{
			if (null == m_webService)
			{
				m_features = null;
				m_webApp = null;
				m_webAppsEnumerator = null;
				if (m_servicesEnumerator != null)
				{
					while (m_servicesEnumerator.MoveNext())
					{
						SPService sPService = (SPService)m_servicesEnumerator.Current;
						m_webService = sPService as SPWebService;
						if (null != m_webService)
						{
							break;
						}
					}
				}
				if (null == m_webService)
				{
					return false;
				}
			}
			if (m_state.FeatureScope != SPFeatureScope.Farm)
			{
				if (null == m_webApp)
				{
					m_features = null;
					m_featuresEnumerator = null;
					m_webAppFeatureEnumerator = null;
					if (m_webAppsEnumerator == null && m_webService.WebApplications != null)
					{
						m_webAppsEnumerator = m_webService.WebApplications.GetEnumerator();
					}
					if (m_webAppsEnumerator != null && m_webAppsEnumerator.MoveNext())
					{
						m_webApp = (SPWebApplication)m_webAppsEnumerator.Current;
					}
				}
				if (null == m_webApp)
				{
					m_webService = null;
					continue;
				}
			}
			if (m_state.FeatureScope == SPFeatureScope.Farm || SPFeatureScope.WebApplication == m_state.FeatureScope)
			{
				if (m_features == null)
				{
					if (m_state.FeatureScope == SPFeatureScope.Farm)
					{
						m_features = ReorderForUpgrade(m_webService.Features);
					}
					else if (null != m_webApp)
					{
						m_features = ReorderForUpgrade(m_webApp.Features);
					}
				}
				if (m_features != null && m_features.Count > 0)
				{
					if (m_state.FilterOnId)
					{
						m_feature = FindFeatureById(m_features, m_state.FeatureId);
						m_feature = FilterFeature(m_feature, m_state);
						m_features = null;
						if (m_state.FeatureScope == SPFeatureScope.Farm)
						{
							m_webService = null;
						}
						else
						{
							m_webApp = null;
						}
					}
					else
					{
						if (m_featuresEnumerator == null)
						{
							m_featuresEnumerator = ((IEnumerable)m_features).GetEnumerator();
						}
						if (m_featuresEnumerator != null)
						{
							do
							{
								if (!m_featuresEnumerator.MoveNext())
								{
									m_features = null;
									m_featuresEnumerator = null;
									break;
								}
								m_feature = (SPFeature)m_featuresEnumerator.Current;
								m_feature = FilterFeature(m_feature, m_state);
							}
							while (m_feature == null);
						}
					}
				}
			}
			else
			{
				if (m_webAppFeatureEnumerator == null)
				{
					m_webAppFeatureEnumerator = new SPWebApplicationFeatureEnumerator(m_state, m_webApp);
				}
				if (m_webAppFeatureEnumerator != null && m_webAppFeatureEnumerator.MoveNext())
				{
					m_feature = (SPFeature)m_webAppFeatureEnumerator.Current;
				}
			}
			if (m_feature == null)
			{
				if (m_state.FeatureScope == SPFeatureScope.Farm)
				{
					m_webService = null;
				}
				else
				{
					m_webApp = null;
				}
			}
		}
		return true;
	}

	void IEnumerator.Reset()
	{
		m_feature = null;
		m_features = null;
		m_featuresEnumerator = null;
		m_webApp = null;
		m_webAppsEnumerator = null;
		m_webAppFeatureEnumerator = null;
		m_servicesEnumerator = null;
		if (!(null != m_farm))
		{
			return;
		}
		m_webService = null;
		if (m_servicesEnumerator == null)
		{
			SPServiceCollection services = m_farm.Services;
			if (services != null)
			{
				m_servicesEnumerator = services.GetEnumerator();
			}
		}
		if (m_servicesEnumerator != null)
		{
			m_servicesEnumerator.Reset();
		}
	}
}
