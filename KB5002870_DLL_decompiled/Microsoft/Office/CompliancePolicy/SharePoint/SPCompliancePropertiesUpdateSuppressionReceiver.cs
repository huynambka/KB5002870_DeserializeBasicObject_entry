using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPCompliancePropertiesUpdateSuppressionReceiver : SPItemEventReceiver
{
	private class DisabledCompliancePropertiesSuppressionScope : IDisposable
	{
		private static IDictionary<int, object> lookupTable = new ConcurrentDictionary<int, object>();

		private bool initialState;

		internal static bool IsActive()
		{
			return lookupTable.ContainsKey(Thread.CurrentThread.ManagedThreadId);
		}

		internal DisabledCompliancePropertiesSuppressionScope()
		{
			if (lookupTable.ContainsKey(Thread.CurrentThread.ManagedThreadId))
			{
				initialState = true;
			}
			else
			{
				lookupTable[Thread.CurrentThread.ManagedThreadId] = null;
			}
		}

		public void Dispose()
		{
			if (!initialState && lookupTable.ContainsKey(Thread.CurrentThread.ManagedThreadId))
			{
				lookupTable.Remove(Thread.CurrentThread.ManagedThreadId);
			}
		}
	}

	private static readonly string[] ComplianceProperties = new string[4]
	{
		IPFieldInternalNames.UnifiedCompliancePolicyProperties,
		IPFieldInternalNames.UnifiedCompliancePolicyUIAction,
		IPFieldInternalNames.UnifiedCompliancePolicyProperties.Substring(0, 32),
		IPFieldInternalNames.UnifiedCompliancePolicyUIAction.Substring(0, 32)
	};

	internal static IDisposable GetDisabledCompliancePropertiesSuppressionScope()
	{
		return new DisabledCompliancePropertiesSuppressionScope();
	}

	public override void ItemAdding(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemAdding(properties);
		if (properties != null)
		{
			SuppressUpdate(null, properties.AfterProperties, null);
		}
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemUpdating(properties);
		if (properties != null)
		{
			SuppressUpdate(properties.BeforeProperties, properties.AfterProperties, properties.ListItem);
		}
	}

	private static void SuppressUpdate(SPItemEventDataCollection beforeProperties, SPItemEventDataCollection afterProperties, SPListItem item)
	{
		if (!IsReceiverFlightEnabled() || afterProperties == null || DisabledCompliancePropertiesSuppressionScope.IsActive())
		{
			return;
		}
		object obj = null;
		string[] complianceProperties = ComplianceProperties;
		foreach (string text in complianceProperties)
		{
			obj = afterProperties[text];
			if (obj != null)
			{
				obj = null;
				if (beforeProperties != null)
				{
					obj = beforeProperties[text];
				}
				if (obj == null && item != null)
				{
					obj = ((SPItem)item)[text];
				}
				if (obj != null)
				{
					afterProperties[text] = obj;
					ULS.SendTraceTag(7619855u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPCompliancePropertiesUpdateSuppressorItemReciever.SuppressUpdate: Property [{0}] reverted", text);
				}
				else
				{
					afterProperties[text] = string.Empty;
					ULS.SendTraceTag(7619856u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPCompliancePropertiesUpdateSuppressorItemReciever.SuppressUpdate: Property [{0}] cleared", text);
				}
			}
		}
	}

	private static bool IsReceiverFlightEnabled()
	{
		VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
		return globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPCompliancePropertiesUpdateSuppression, new KeyValuePair<string, string>[0])?.Enabled ?? false;
	}
}
