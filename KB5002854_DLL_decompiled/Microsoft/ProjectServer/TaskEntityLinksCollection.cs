using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class TaskEntityLinksCollection : EntityLinksCollection
{
	internal TaskEntityLinksCollection(PublishedTask task)
		: base(task)
	{
	}

	protected override EntityLinksDataSet RetrieveEntityLinkData()
	{
		return CallPSITag(19519447u, (PSI psi) => DataSetProvider.ReadEntityLinksForTask(base.Parent.Id, psi));
	}

	protected override void Update(EntityLinksDataSet dataset)
	{
		CallPSITag(19519448u, delegate(PSI psi)
		{
			psi.CSOMWebService.AddDeleteEntityLinksForChildEntitiesOfProject(((PublishedTask)base.Parent).TaskRow.PROJ_UID, dataset);
		});
	}
}
