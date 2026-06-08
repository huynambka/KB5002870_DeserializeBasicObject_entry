using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[Guid("6E1C9830-02C2-4d54-B843-8451F3890669")]
[TargetUpgradableObject(typeof(MetadataWebServiceApplication))]
internal sealed class MetadataWebServiceApplicationSequence : SPSequence
{
	private MetadataWebServiceApplication serviceApp;

	private static readonly Guid dbCheckKillSwitch = new Guid("bad55362-25c3-40ee-a9ee-2f23ff0c1ba2");

	public override bool PlaceHolderSequence => true;

	internal MetadataWebServiceApplication metadataApplication
	{
		get
		{
			if ((SPPersistedObject)(object)serviceApp == (SPPersistedObject)null)
			{
				serviceApp = ((SPSequence)this).UpgradableObject as MetadataWebServiceApplication;
			}
			return serviceApp;
		}
	}

	public override void AddNextLevelObjects()
	{
		((SPSequence)this).AddNextLevelObjects();
		if (!SPKillSwitch.IsActivated(dbCheckKillSwitch, "4/19/2018", "CheckTaxonomyDBBeforeAdding"))
		{
			if ((SPPersistedObject)(object)metadataApplication != (SPPersistedObject)null && (SPPersistedObject)(object)metadataApplication.Database != (SPPersistedObject)null)
			{
				((SPDelegate)this).Log.InfoTag(36978845u, "MetadataWebServiceApplicationSequence: Adding Metadata Application Database to the hierarchy tree. Metadata service application name : {0}", new object[1] { ((SPPersistedObject)metadataApplication).Name });
				((SPSequence)this).HierarchyManager.AddNextLevelObject((object)metadataApplication, (object)metadataApplication.Database);
			}
			else
			{
				((SPDelegate)this).Log.WarningTag(36978846u, "MetadataWebServiceApplicationSequence: Unable to add MetadataWebServiceApplication.Database to the hierarchy, either MetadataWebServiceApplication or MetadataWebServiceApplication.Database is null");
			}
		}
		else
		{
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)metadataApplication, (object)metadataApplication.Database);
		}
	}
}
