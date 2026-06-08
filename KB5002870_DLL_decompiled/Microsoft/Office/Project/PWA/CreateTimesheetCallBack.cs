using System;
using System.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA;

internal class CreateTimesheetCallBack : PJServerCallBack
{
	protected string tsName;

	protected string tsComment;

	protected Guid periodUID;

	protected Guid ownerResUID;

	protected Guid tsUID = Guid.Empty;

	protected Guid creatorResUID;

	protected TimesheetEnum.PreloadType preLoadType;

	protected string action;

	protected string nextAction = string.Empty;

	protected override void ProcessRequest()
	{
		tsName = GetInputAsString("_name");
		tsComment = GetInputAsString("_comment");
		periodUID = GetInputAsGuid("_periodUID");
		ownerResUID = GetInputAsGuid("_ownerResUID");
		preLoadType = (TimesheetEnum.PreloadType)Enum.Parse(TimesheetEnum.PreloadType.Default.GetType(), GetInputAsString("_preloadType"), ignoreCase: true);
		action = GetInputAsString("_action");
		creatorResUID = base.PjContext.ContextInfo.UserGuid;
		base.PjContext.TryPSITag(1979520u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			TimesheetDataSet timesheetDataSet = psi.TimeSheetWebService.ReadTimesheetByPeriod(ownerResUID, periodUID, TimesheetEnum.Navigation.Current);
			if (timesheetDataSet.Headers.Count != 0)
			{
				tsUID = timesheetDataSet.Headers[0].TS_UID;
				base.Error = 20008;
				SetData("_TSUID", tsUID.ToString());
				if (!(action == "Create"))
				{
					if (action == "Inherit")
					{
						timesheetDataSet.Headers[0].TS_CREATOR_RES_UID = creatorResUID;
						timesheetDataSet.Headers[0].TS_IS_CONTROLLED_BY_OWNER = false;
						Guid jobUID = PSUtility.NewSequentialUid();
						psi.TimeSheetWebService.QueueUpdateTimesheet(jobUID, tsUID, timesheetDataSet.GetChanges() as TimesheetDataSet);
						SetData("_jobUID", jobUID.ToString());
						nextAction = "SpinAfterInherit";
						SetData("_nextAction", nextAction);
					}
					else
					{
						Guid jobUID2 = PSUtility.NewSequentialUid();
						psi.TimeSheetWebService.QueueDeleteTimesheet(jobUID2, tsUID);
						SetData("_jobUID", jobUID2.ToString());
						nextAction = "SpinAfterDelete";
						SetData("_nextAction", nextAction);
					}
					return;
				}
				if (timesheetDataSet.Headers[0].TS_STATUS_ENUM != 0 && timesheetDataSet.Headers[0].TS_STATUS_ENUM != 4)
				{
					nextAction = "Stop";
				}
				else if (timesheetDataSet.Headers[0].TS_CREATOR_RES_UID != creatorResUID || timesheetDataSet.Headers[0].TS_IS_CONTROLLED_BY_OWNER)
				{
					nextAction = "Inherit";
				}
				else
				{
					nextAction = "Delete";
				}
				SetData("_nextAction", nextAction);
			}
			if (base.Error == 0)
			{
				tsUID = PSUtility.NewSequentialUid();
				SetData("_TSUID", tsUID.ToString());
				TimesheetDataSet timesheetDataSet2 = new TimesheetDataSet();
				TimesheetDataSet.HeadersRow headersRow = timesheetDataSet2.Headers.NewHeadersRow();
				headersRow.TS_UID = tsUID;
				headersRow.TS_NAME = tsName;
				headersRow.TS_COMMENTS = tsComment;
				headersRow.WPRD_UID = periodUID;
				headersRow.RES_UID = ownerResUID;
				headersRow.TS_CREATOR_RES_UID = creatorResUID;
				WebAdminDataSet.WebAdminDataTable webAdmin = psi.PWAWebService.AdminReadServerConfigSettings().WebAdmin;
				headersRow.TS_ENTRY_MODE_ENUM = (byte)PJUtility.GetWebAdminSettings(webAdmin, "WADMIN_TS_DEF_ENTRY_MODE_ENUM");
				timesheetDataSet2.Headers.AddHeadersRow(headersRow);
				psi.TimeSheetWebService.CreateTimesheet(timesheetDataSet2, preLoadType);
			}
		}, delegate(PSI psi, PSClientError errors)
		{
			base.Error = -1;
			if (errors.HasGeneralErrors)
			{
				PSErrorInfo[] allGeneralErrors = errors.GetAllGeneralErrors();
				if (allGeneralErrors[0].ErrId == PSErrorID.GeneralObjectAlreadyExists)
				{
					base.Error = 20008;
					tsUID = new Guid(allGeneralErrors[0].ErrorAttributes[0]);
					SetData("_TSUID", tsUID.ToString());
				}
			}
		}, () => false);
	}
}
