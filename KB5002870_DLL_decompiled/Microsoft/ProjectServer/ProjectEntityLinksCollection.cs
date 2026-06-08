using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class ProjectEntityLinksCollection : EntityLinksCollection
{
	internal ProjectEntityLinksCollection(PublishedProject project)
		: base(project)
	{
	}

	protected override EntityLinksDataSet RetrieveEntityLinkData()
	{
		return CallPSITag(19519445u, (PSI psi) => DataSetProvider.ReadEntityLinksForProject(base.Parent.Id, psi));
	}

	protected override void Update(EntityLinksDataSet dataset)
	{
		CallPSITag(19519446u, delegate(PSI psi)
		{
			psi.CSOMWebService.AddDeleteEntityLinksForProjects(dataset);
		});
	}
}
