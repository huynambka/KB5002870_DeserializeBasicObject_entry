using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.SecureStoreService.Server.Upgrade;

[ActionBaseType(typeof(SecureStoreServiceApplicationAction))]
[Guid("ADC196D3-9771-4fef-8FDF-ECEF6EA5A22F")]
[TargetSchemaVersion("14.0.1.0")]
[TargetUpgradableObject(typeof(SecureStoreServiceApplication))]
internal sealed class SecureStoreServiceApplicationSequence : SPPersistedObjectSequence
{
	private SecureStoreServiceApplication serviceApplication;

	internal SecureStoreServiceApplication SecureStoreServiceApplication
	{
		get
		{
			if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
			{
				serviceApplication = ((SPSequence)this).UpgradableObject as SecureStoreServiceApplication;
			}
			return serviceApplication;
		}
	}

	public override void AddNextLevelObjects()
	{
		((SPSequence)this).AddNextLevelObjects();
		if ((SPPersistedObject)(object)SecureStoreServiceApplication != (SPPersistedObject)null && (SPPersistedObject)(object)SecureStoreServiceApplication.Database != (SPPersistedObject)null)
		{
			((SPDelegate)this).Log.Info("SecureStoreServiceApplicationSequence: Adding SecureStoreDatabase to the hierarchy tree. Secure store service application name : {0}", new object[1] { ((SPPersistedObject)SecureStoreServiceApplication).Name });
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)SecureStoreServiceApplication, (object)SecureStoreServiceApplication.Database);
		}
		else
		{
			((SPDelegate)this).Log.Warning("SecureStoreServiceApplicationSequence: Unable to add SecureStoreServiceApplication.Database to the hierarchy, either SecureStoreServiceApplication or SecureStoreServiceApplication.Database is null");
		}
	}
}
