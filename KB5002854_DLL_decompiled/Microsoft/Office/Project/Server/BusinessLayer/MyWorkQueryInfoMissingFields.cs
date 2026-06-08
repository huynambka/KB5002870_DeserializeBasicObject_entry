using Microsoft.Office.Project.Server.Utility.JsGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class MyWorkQueryInfoMissingFields : FilterDalQueryInfoMissingFields
{
	public MyWorkQueryInfoMissingFields()
	{
		Add("AB_BASE_WORK_0");
		Add("AB_BASE_COST_0");
		Add("AB_BASE_FINISH_0");
		Add("AB_BASE_START_0");
		Add("TB_BASE_COMMITMENT_FINISH_0");
		Add("TB_BASE_COMMITMENT_START_0");
		Add("TB_BASE_DUR_0");
		Add("TB_BASE_EST_DUR_0");
		Add("TB_BASE_EST_FINISH_0");
		Add("TB_BASE_EST_START_0");
		Add("TB_BASE_FINISH_0");
		Add("TB_BASE_START_0");
	}
}
