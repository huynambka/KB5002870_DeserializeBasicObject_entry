using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ListPolicyFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		((SPFeatureReceiver)this).FeatureActivated(properties);
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentNullException("properties.Feature");
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null || val.RootWeb == null)
		{
			throw new ArgumentNullException("properties.Feature.Parent");
		}
		if (!((StringDictionary)(object)val.RootWeb.Properties).ContainsKey(ListPolicySettings.AllowsListPolicySiteKey))
		{
			((StringDictionary)(object)val.RootWeb.Properties).Add(ListPolicySettings.AllowsListPolicySiteKey, bool.TrueString);
			val.RootWeb.Properties.Update();
		}
	}
}
