using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPFeatureReceiver
{
	public SPFeatureReceiver()
	{
	}

	internal static Assembly LoadAssembly(string assemblyName)
	{
		return Assembly.Load(assemblyName);
	}

	public virtual void FeatureActivated(SPFeatureReceiverProperties properties)
	{
	}

	public virtual void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public virtual void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public virtual void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public virtual void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
	}
}
