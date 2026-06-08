using System;
using System.Collections.Generic;
using Microsoft.Office.DocumentManagement;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Preservation;

public class PreservationFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		((SPFeatureReceiver)this).FeatureUpgrading(properties, upgradeActionName, parameters);
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		if (string.Equals(upgradeActionName, "EnsureEventReceivers", StringComparison.Ordinal))
		{
			EnsurePreservationEventReceivers(val);
		}
		if (string.Equals(upgradeActionName, "RegisterSiteMovingFromGeoLocationEvent", StringComparison.Ordinal))
		{
			RegisterSiteMovingFromGeoLocationEvent(val);
		}
	}

	private static void EnsurePreservationEventReceivers(SPSite site)
	{
		HoldSettings holdSettings = new HoldSettings(site);
		if (holdSettings.GetAllHolds().Count > 0)
		{
			HoldSettings.EnsurePreservationEventReceivers(site, force: true);
		}
	}

	private static void RegisterSiteMovingFromGeoLocationEvent(SPSite site)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		bool flag = false;
		SPEventReceiverDefinitionCollection eventReceivers = site.EventReceivers;
		foreach (SPEventReceiverDefinition item in (SPBaseCollection)eventReceivers)
		{
			SPEventReceiverDefinition val = item;
			if (val.Name == "PreservationSiteEventReceiver" && (int)val.Type == 206)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			CommonUtility.AddEventHandler(eventReceivers, "PreservationWebEventReceiver", typeof(PreservationWebEventReceiver), (SPEventReceiverType)206, 1000);
		}
	}
}
