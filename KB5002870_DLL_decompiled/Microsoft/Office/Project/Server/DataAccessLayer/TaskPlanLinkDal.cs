using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class TaskPlanLinkDal : TaskPlanLinkDalBase
{
	private static readonly DataStoreEnum _taskPlanLinksStore = DataStoreEnum.PublishedStore;

	internal TaskPlanLinkDal(DAL dal)
		: base(dal, _taskPlanLinksStore)
	{
	}
}
