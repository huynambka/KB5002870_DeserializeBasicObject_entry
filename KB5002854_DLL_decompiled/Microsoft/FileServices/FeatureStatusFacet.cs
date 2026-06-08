using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "featureStatus", RequiredRight = ResourceRight.None, ServerTypeId = "39ea884b-88b3-460a-97a4-b37d927688e2", ClientLibraryTargets = ClientLibraryTargets.RESTful, ExpandoFieldsPropertyName = "FeatureNames", GetExpandoFieldValueMethodName = "GetFeatureStatus")]
internal class FeatureStatusFacet
{
	private interface IFeature
	{
		bool GetStatus();
	}

	private class FlightFeature : IFeature
	{
		private readonly ExpFeatureId m_feature;

		public FlightFeature(ExpFeatureId feature)
		{
			m_feature = feature;
		}

		public bool GetStatus()
		{
			return FeatureHelper.Instance.IsEnabled(m_feature);
		}
	}

	private class KillSwitchFeature : IFeature
	{
		private readonly Guid m_killSwitch;

		public KillSwitchFeature(Guid killSwitch)
		{
			m_killSwitch = killSwitch;
		}

		public bool GetStatus()
		{
			return FeatureHelper.Instance.IsKilled(m_killSwitch, "00000000", m_killSwitch.ToString("n"));
		}
	}

	private readonly IDictionary<string, IFeature> m_features = new Dictionary<string, IFeature>();

	public string[] FeatureNames => m_features.Keys.ToArray();

	public FeatureStatusFacet(IEnumerable<string> requestedFeatures)
	{
		foreach (string requestedFeature in requestedFeatures)
		{
			if (!string.IsNullOrEmpty(requestedFeature))
			{
				IFeature feature = null;
				long result2;
				ExpFeatureId result3;
				if (((requestedFeature.Length == 33) & (requestedFeature[0] == 'k')) && Guid.TryParse(requestedFeature.Substring(1), out var result))
				{
					feature = new KillSwitchFeature(result);
				}
				else if (requestedFeature.Length > 1 && requestedFeature[0] == 'f' && requestedFeature[1] >= '0' && requestedFeature[1] <= '9' && long.TryParse(requestedFeature.Substring(1), out result2))
				{
					feature = new FlightFeature((ExpFeatureId)result2);
				}
				else if (Enum.TryParse<ExpFeatureId>(requestedFeature, out result3))
				{
					feature = new FlightFeature(result3);
				}
				if (feature != null)
				{
					m_features.Add(requestedFeature, feature);
				}
			}
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public object GetFeatureStatus(string fieldName)
	{
		if (m_features.TryGetValue(fieldName, out var value))
		{
			return value.GetStatus();
		}
		return null;
	}
}
