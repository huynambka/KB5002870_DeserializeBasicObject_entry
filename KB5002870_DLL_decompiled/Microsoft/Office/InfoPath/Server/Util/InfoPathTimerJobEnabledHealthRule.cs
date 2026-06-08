using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class InfoPathTimerJobEnabledHealthRule : BaseHealthRule
{
	public override long KnowledgeBaseArticleId => 142649L;

	public override InfoPathResourceManager.Ids DerivedExplanation => InfoPathResourceManager.Ids.TimerServiceIsNotEnableExplanation;

	public override InfoPathResourceManager.Ids DerivedRemedy => InfoPathResourceManager.Ids.TimerServiceIsNotEnableRemedy;

	public override InfoPathResourceManager.Ids DerivedSummary => InfoPathResourceManager.Ids.TimerServiceIsNotEnableSummary;

	public override SPHealthCheckStatus Check()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				return (SPHealthCheckStatus)1;
			}
			SPJobDefinition value = (SPJobDefinition)(object)((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local.TimerService).JobDefinitions).GetValue<FormsMaintenanceJobDefinition>("FormsMaintenanceJobDefinition");
			if ((SPPersistedObject)null != (SPPersistedObject)(object)value && !value.IsDisabled)
			{
				return (SPHealthCheckStatus)0;
			}
		}
		catch (InfoPathException)
		{
			throw;
		}
		return (SPHealthCheckStatus)1;
	}
}
