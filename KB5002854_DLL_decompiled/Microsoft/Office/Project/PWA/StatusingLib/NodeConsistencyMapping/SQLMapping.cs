using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Properties;
using Microsoft.Office.Project.DataEdit.Properties.AssnProperties;
using Microsoft.Office.Project.DataEdit.Properties.TaskProperties;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.StatusingLib.NodeConsistencyMapping;

[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SQLMapping : PropertyDescriptorCollection
{
	private struct CustomField
	{
		public Guid ID;

		public string Name;

		public ConversionType ConvType;

		public CustomField(Guid id, string name, ConversionType convtype)
		{
			ID = id;
			Name = name;
			ConvType = convtype;
		}
	}

	private Dictionary<uint, Property> PidToPropMap;

	private Dictionary<Guid, CustomField> CustomFieldMap;

	private PJContext pjContext;

	public SQLMapping(PJContext pjContext)
		: base(new PropertyDescriptor[0])
	{
		this.pjContext = pjContext;
		PidToPropMap = new Dictionary<uint, Property>();
		Property[] props = new Property[39]
		{
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.CostActual(PJUtility.GetLocalizedString("CORE_STATUSING_ACTUALCOST_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.ActualFinish(PJUtility.GetLocalizedString("CORE_STATUSING_ACTUALFINISH_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.CostOvt(PJUtility.GetLocalizedString("CORE_STATUSING_OVTCOST_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.CostActualOvt(PJUtility.GetLocalizedString("CORE_STATUSING_ACTUALOVTCOST_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkActualOvt(PJUtility.GetLocalizedString("CORE_STATUSING_ACTUALOVTWORK_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.ActualStart(PJUtility.GetLocalizedString("CORE_STATUSING_ACTUALSTART_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkActual(PJUtility.GetLocalizedString("CORE_STATUSING_ACTUALWORK_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.CostTotal(PJUtility.GetLocalizedString("CORE_STATUSING_COST_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.DurDelay(PJUtility.GetLocalizedString("CORE_STATUSING_DELAY_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.Finish(PJUtility.GetLocalizedString("CORE_STATUSING_FINISH_FIELD_LBL")),
			new IsConfirmed(PJUtility.GetLocalizedString("CORE_STATUSING_CONFIRMED_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkOvt(PJUtility.GetLocalizedString("CORE_STATUSING_WORKOVT_FIELD_LBL")),
			new PctWorkComplete(PJUtility.GetLocalizedString("CORE_STATUSING_PCTWORKCOMP_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkRegular(PJUtility.GetLocalizedString("CORE_STATUSING_REGULARWORK_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.CostRemainingOvt(PJUtility.GetLocalizedString("CORE_STATUSING_REMOVTCOST_FIELD_LABEL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkRemainingOvt(PJUtility.GetLocalizedString("CORE_STATUSING_REMOVTWORK_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkRemaining(PJUtility.GetLocalizedString("CORE_STATUSING_WORKREM_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.Start(PJUtility.GetLocalizedString("CORE_STATUSING_START_FIELD_LBL")),
			new Units(PJUtility.GetLocalizedString("CORE_STATUSING_UNITS_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkTotal(PJUtility.GetLocalizedString("CORE_STATUSING_WORK_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.Name(PJUtility.GetLocalizedString("CORE_STATUSING_TASKNAME_FIELD_LBL")),
			new SubmitNote(PJUtility.GetLocalizedString("CORE_STATUSING_COMMENTS_FIELD_LBL")),
			new DurActual(PJUtility.GetLocalizedString("CORE_STATUSING_ACTDURATION_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.TaskProperties.Name(PJUtility.GetLocalizedString("CORE_STATUSING_TASKNAME_FIELD_LBL")),
			new PctComplete(PJUtility.GetLocalizedString("CORE_STATUSING_PCTCOMP_FIELD_LBL")),
			new PhyWrkComplete(PJUtility.GetLocalizedString("CORE_STATUSING_PHYPCTCOMP_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.TaskProperties.Start(PJUtility.GetLocalizedString("CORE_STATUSING_START_FIELD_LBL")),
			new ScheduledStart(PJUtility.GetLocalizedString("CORE_STATUSING_START_FIELD_LBL")),
			new Microsoft.Office.Project.DataEdit.Properties.TaskProperties.Finish(PJUtility.GetLocalizedString("CORE_STATUSING_FINISH_FIELD_LBL")),
			new FreeForm(PJUtility.GetLocalizedString("CORE_STATUSING_TASK_MODE")),
			new ScheduledFinish(PJUtility.GetLocalizedString("CORE_STATUSING_FINISH_FIELD_LBL")),
			new DurTotal(PJUtility.GetLocalizedString("CORE_STATUSING_DURATION_FIELD_LBL")),
			new ScheduledDuration(PJUtility.GetLocalizedString("CORE_STATUSING_DURATION_FIELD_LBL")),
			new TaskID(string.Empty),
			new OutlineNumber(string.Empty),
			new WinprojUniqueID(string.Empty),
			new DetailProgress(),
			new ResName(),
			new SubmittedOn()
		};
		InitProp(props);
	}

	private void InitProp(Property[] props)
	{
		foreach (Property property in props)
		{
			if (!PidToPropMap.ContainsKey(property.PID))
			{
				PidToPropMap.Add(property.PID, property);
			}
			if (!Contains(property))
			{
				Add(property);
			}
		}
	}

	public void GetPidName(uint pid, out string name, out ConversionType type)
	{
		if (PidToPropMap.ContainsKey(pid))
		{
			Property property = PidToPropMap[pid];
			name = property.DisplayName;
			type = property.ConvType;
		}
		else
		{
			name = string.Empty;
			type = ConversionType.Invalid;
		}
	}

	public void GetPidName(Guid pid, out string name, out ConversionType type)
	{
		if (CustomFieldMap != null && CustomFieldMap.ContainsKey(pid))
		{
			name = CustomFieldMap[pid].Name;
			type = CustomFieldMap[pid].ConvType;
		}
		else
		{
			name = string.Empty;
			type = ConversionType.Invalid;
		}
	}

	public void LoadCustomFields(Guid[] fields)
	{
		if (CustomFieldMap == null)
		{
			CustomFieldMap = new Dictionary<Guid, CustomField>();
		}
		CustomFieldDataSet customFieldDataSet = pjContext.PSI.CustomFieldsWebService.ReadCustomFieldsByMdPropUids(fields, autoCheckOut: false);
		CacheCustomFields(customFieldDataSet.CustomFields);
	}

	private void CacheCustomFields(CustomFieldDataSet.CustomFieldsDataTable fields)
	{
		if (fields.Rows.Count <= 0)
		{
			return;
		}
		foreach (CustomFieldDataSet.CustomFieldsRow row in fields.Rows)
		{
			if (!CustomFieldMap.ContainsKey(row.MD_PROP_UID))
			{
				CustomFieldMap.Add(row.MD_PROP_UID, new CustomField(row.MD_PROP_UID, row.MD_PROP_NAME, (ConversionType)row.MD_PROP_TYPE_ENUM));
			}
		}
	}

	public bool GetPIDForColumn(string col, out uint pid, out int entity)
	{
		if (Find(col, ignoreCase: false) is Property property)
		{
			pid = property.PID;
			entity = property.Entity;
			return true;
		}
		entity = 0;
		pid = uint.MaxValue;
		return false;
	}

	public string GetColumnForPID(uint pid)
	{
		if (PidToPropMap.ContainsKey(pid))
		{
			return PidToPropMap[pid].SQLName;
		}
		return null;
	}
}
