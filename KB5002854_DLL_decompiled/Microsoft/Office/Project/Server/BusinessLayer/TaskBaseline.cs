using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TaskBaseline : Baseline
{
	public RelTime duration;

	public AbsDateTime start;

	public AbsDateTime finish;

	public double work;

	public double cost;

	public AbsDateTime commitmentStart;

	public AbsDateTime commitmentFinish;

	public double budgetCost;

	public double budgetWork;

	public TaskBaseline()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		duration = WinConst.s_zero_duration;
		start = AbsDateTime.op_Implicit(WinConst.s_bad_date);
		finish = AbsDateTime.op_Implicit(WinConst.s_bad_date);
		commitmentStart = AbsDateTime.op_Implicit(WinConst.s_bad_date);
		commitmentFinish = AbsDateTime.op_Implicit(WinConst.s_bad_date);
	}
}
