using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Word.Server.Service.Upgrade;

[Guid("0B857428-AD8D-4400-91E2-615F010268C1")]
[TargetUpgradableObject(typeof(WordServiceApplication))]
internal sealed class ServiceAppSequence : SPSequence
{
	private WordServiceApplication WordServiceApplication => (WordServiceApplication)((SPSequence)this).UpgradableObject;

	public override void AddNextLevelObjects()
	{
		((SPSequence)this).AddNextLevelObjects();
		WordServiceApplication wordServiceApplication = WordServiceApplication;
		if ((SPPersistedObject)(object)wordServiceApplication != (SPPersistedObject)null)
		{
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)wordServiceApplication, (object)wordServiceApplication.Database);
		}
	}
}
