using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.TranslationServices;

[Guid("147d539e-dc98-4271-b6d9-62c1c43c0f30")]
[TargetUpgradableObject(typeof(TranslationServiceApplication))]
internal sealed class ServiceAppSequence : SPSequence
{
	public override void AddNextLevelObjects()
	{
		((SPSequence)this).AddNextLevelObjects();
		TranslationServiceApplication translationServiceApplication = (TranslationServiceApplication)((SPSequence)this).UpgradableObject;
		if ((SPPersistedObject)(object)translationServiceApplication != (SPPersistedObject)null)
		{
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)translationServiceApplication, (object)translationServiceApplication.Database);
		}
	}
}
