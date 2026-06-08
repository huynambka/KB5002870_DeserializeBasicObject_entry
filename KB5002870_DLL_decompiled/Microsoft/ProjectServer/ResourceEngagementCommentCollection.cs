using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class ResourceEngagementCommentCollection : EngagementCommentCollection<ResourceEngagementComment>
{
	protected override EngagementDataSet.EngagementCommentsDataTable RetrieveEngagementCommentData()
	{
		return CallPSITag(19142490u, (PSI psi) => DataSetProvider.ReadCommentsForResourceEngagement(base.Engagement.Id, psi)).EngagementComments;
	}
}
