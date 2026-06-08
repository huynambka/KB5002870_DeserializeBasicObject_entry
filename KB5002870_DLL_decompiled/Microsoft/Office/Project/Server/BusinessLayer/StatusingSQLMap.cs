using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Properties;
using Microsoft.Office.Project.DataEdit.Properties.AssnProperties;
using Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class StatusingSQLMap : PropertyDescriptorCollection
{
	private Dictionary<uint, Property> PidToPropMap;

	private static Property[] props = new Property[33]
	{
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.CostActual("Actual Cost"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.ActualFinish("Actual Finish"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.CostOvt("Overtime Cost"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.CostActualOvt("Actual Overtime Cost"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkActualOvt("Actual Overtime Work"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.ActualStart("Actual Start"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkActual("Actual Work"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.CostTotal("Cost"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.DurDelay("Delay"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.Finish("Finish"),
		new IsConfirmed("Confirmed"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkOvt("Overtime Work"),
		new PctWorkComplete("% Work Complete"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkRegular("Regular Work"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.CostRemainingOvt("Remaining Overtime Cost"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkRemainingOvt("Remaining Overtime Work"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkRemaining("Remaining Work"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.Start("Start"),
		new Units("Finish"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.WorkTotal("Work"),
		new Microsoft.Office.Project.DataEdit.Properties.AssnProperties.Name("Task Name"),
		new SubmitNote("Notes"),
		new DurActual("Actual Duration"),
		new Microsoft.Office.Project.DataEdit.Properties.TaskProperties.Name("Task Name"),
		new PctComplete("% Complete"),
		new PhyWrkComplete("Physical % Complete"),
		new Microsoft.Office.Project.DataEdit.Properties.TaskProperties.Start("Start"),
		new ScheduledStart("Start"),
		new Microsoft.Office.Project.DataEdit.Properties.TaskProperties.Finish("Finish"),
		new FreeForm("Task Mode"),
		new ScheduledFinish("Finish"),
		new DurTotal("Duration"),
		new ScheduledDuration("Duration")
	};

	public StatusingSQLMap()
		: base(new PropertyDescriptor[0])
	{
		PidToPropMap = new Dictionary<uint, Property>();
		InitProp();
	}

	private void InitProp()
	{
		Property[] array = props;
		foreach (Property property in array)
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
}
