using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class ProjectEngagementCommentCollection : EngagementCommentCollection<ProjectEngagementComment>
{
	protected override EngagementDataSet.EngagementCommentsDataTable RetrieveEngagementCommentData()
	{
		return CallPSITag(19142489u, (PSI psi) => DataSetProvider.ReadCommentsForProjectEngagement(base.Engagement.Id, psi)).EngagementComments;
	}
}
