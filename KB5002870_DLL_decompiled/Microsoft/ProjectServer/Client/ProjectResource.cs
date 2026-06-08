using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ProjectResource", ServerTypeId = "{2faf36df-9f78-4e6a-8438-d01689d9600d}")]
public class ProjectResource : ClientObject
{
	[Remote]
	public double ActualCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualCost");
			return (double)((ClientObject)this).ObjectData.Properties["ActualCost"];
		}
	}

	[Remote]
	public string ActualCostWorkPerformed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualCostWorkPerformed");
			return (string)((ClientObject)this).ObjectData.Properties["ActualCostWorkPerformed"];
		}
	}

	[Remote]
	public TimeSpan ActualCostWorkPerformedTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualCostWorkPerformedTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["ActualCostWorkPerformedTimeSpan"];
		}
	}

	[Remote]
	public double ActualOvertimeCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualOvertimeCost");
			return (double)((ClientObject)this).ObjectData.Properties["ActualOvertimeCost"];
		}
	}

	[Remote]
	public string ActualOvertimeWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualOvertimeWork");
			return (string)((ClientObject)this).ObjectData.Properties["ActualOvertimeWork"];
		}
	}

	[Remote]
	public TimeSpan ActualOvertimeWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualOvertimeWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["ActualOvertimeWorkTimeSpan"];
		}
	}

	[Remote]
	public string ActualWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualWork");
			return (string)((ClientObject)this).ObjectData.Properties["ActualWork"];
		}
	}

	[Remote]
	public TimeSpan ActualWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["ActualWorkTimeSpan"];
		}
	}

	[Remote]
	public DateTime AvailableFrom
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AvailableFrom");
			return (DateTime)((ClientObject)this).ObjectData.Properties["AvailableFrom"];
		}
	}

	[Remote]
	public DateTime AvailableTo
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AvailableTo");
			return (DateTime)((ClientObject)this).ObjectData.Properties["AvailableTo"];
		}
	}

	[Remote]
	public double BaselineCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineCost");
			return (double)((ClientObject)this).ObjectData.Properties["BaselineCost"];
		}
	}

	[Remote]
	public string BaselineWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineWork");
			return (string)((ClientObject)this).ObjectData.Properties["BaselineWork"];
		}
	}

	[Remote]
	public TimeSpan BaselineWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["BaselineWorkTimeSpan"];
		}
	}

	[Remote]
	public double BudetCostWorkPerformed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudetCostWorkPerformed");
			return (double)((ClientObject)this).ObjectData.Properties["BudetCostWorkPerformed"];
		}
	}

	[Remote]
	public double BudgetedCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetedCost");
			return (double)((ClientObject)this).ObjectData.Properties["BudgetedCost"];
		}
	}

	[Remote]
	public double BudgetedCostWorkScheduled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetedCostWorkScheduled");
			return (double)((ClientObject)this).ObjectData.Properties["BudgetedCostWorkScheduled"];
		}
	}

	[Remote]
	public string BudgetedWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetedWork");
			return (string)((ClientObject)this).ObjectData.Properties["BudgetedWork"];
		}
	}

	[Remote]
	public TimeSpan BudgetedWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetedWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["BudgetedWorkTimeSpan"];
		}
	}

	[Remote]
	public double Cost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Cost");
			return (double)((ClientObject)this).ObjectData.Properties["Cost"];
		}
	}

	[Remote]
	public double CostVariance
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CostVariance");
			return (double)((ClientObject)this).ObjectData.Properties["CostVariance"];
		}
	}

	[Remote]
	public double CostVarianceAtCompletion
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CostVarianceAtCompletion");
			return (double)((ClientObject)this).ObjectData.Properties["CostVarianceAtCompletion"];
		}
	}

	[Remote]
	public DateTime Created
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Created");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Created"];
		}
	}

	[Remote]
	public double CurrentCostVariance
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CurrentCostVariance");
			return (double)((ClientObject)this).ObjectData.Properties["CurrentCostVariance"];
		}
	}

	[Remote]
	public CustomFieldCollection CustomFields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			CustomFieldCollection customFieldCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CustomFields", out var value))
			{
				customFieldCollection = (CustomFieldCollection)value;
			}
			else
			{
				customFieldCollection = new CustomFieldCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CustomFields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CustomFields"] = customFieldCollection;
			}
			return customFieldCollection;
		}
	}

	[Remote]
	public EnterpriseResource EnterpriseResource
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EnterpriseResource enterpriseResource;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("EnterpriseResource", out var value))
			{
				enterpriseResource = (EnterpriseResource)value;
			}
			else
			{
				enterpriseResource = new EnterpriseResource(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "EnterpriseResource"));
				((ClientObject)this).ObjectData.ClientObjectProperties["EnterpriseResource"] = enterpriseResource;
			}
			return enterpriseResource;
		}
	}

	[Remote]
	public DateTime Finish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Finish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Finish"];
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public bool IsBudgeted
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsBudgeted");
			return (bool)((ClientObject)this).ObjectData.Properties["IsBudgeted"];
		}
	}

	[Remote]
	public bool IsGenericResource
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsGenericResource");
			return (bool)((ClientObject)this).ObjectData.Properties["IsGenericResource"];
		}
	}

	[Remote]
	public bool IsOverAllocated
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsOverAllocated");
			return (bool)((ClientObject)this).ObjectData.Properties["IsOverAllocated"];
		}
	}

	[Remote]
	public DateTime Modified
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Modified");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Modified"];
		}
	}

	[Remote]
	public string Notes
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Notes");
			return (string)((ClientObject)this).ObjectData.Properties["Notes"];
		}
	}

	[Remote]
	public double OvertimeCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OvertimeCost");
			return (double)((ClientObject)this).ObjectData.Properties["OvertimeCost"];
		}
	}

	[Remote]
	public string OvertimeWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OvertimeWork");
			return (string)((ClientObject)this).ObjectData.Properties["OvertimeWork"];
		}
	}

	[Remote]
	public TimeSpan OvertimeWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OvertimeWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["OvertimeWorkTimeSpan"];
		}
	}

	[Remote]
	public string PeakWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PeakWork");
			return (string)((ClientObject)this).ObjectData.Properties["PeakWork"];
		}
	}

	[Remote]
	public TimeSpan PeakWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PeakWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["PeakWorkTimeSpan"];
		}
	}

	[Remote]
	public int PercentWorkComplete
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PercentWorkComplete");
			return (int)((ClientObject)this).ObjectData.Properties["PercentWorkComplete"];
		}
	}

	[Remote]
	public string RegularWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RegularWork");
			return (string)((ClientObject)this).ObjectData.Properties["RegularWork"];
		}
	}

	[Remote]
	public TimeSpan RegularWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RegularWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["RegularWorkTimeSpan"];
		}
	}

	[Remote]
	public double RemainingCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingCost");
			return (double)((ClientObject)this).ObjectData.Properties["RemainingCost"];
		}
	}

	[Remote]
	public double RemainingOvertimeCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingOvertimeCost");
			return (double)((ClientObject)this).ObjectData.Properties["RemainingOvertimeCost"];
		}
	}

	[Remote]
	public string RemainingOvertimeWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingOvertimeWork");
			return (string)((ClientObject)this).ObjectData.Properties["RemainingOvertimeWork"];
		}
	}

	[Remote]
	public TimeSpan RemainingOvertimeWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingOvertimeWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["RemainingOvertimeWorkTimeSpan"];
		}
	}

	[Remote]
	public string RemainingWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingWork");
			return (string)((ClientObject)this).ObjectData.Properties["RemainingWork"];
		}
	}

	[Remote]
	public TimeSpan RemainingWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["RemainingWorkTimeSpan"];
		}
	}

	[Remote]
	public double ScheduleCostVariance
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ScheduleCostVariance");
			return (double)((ClientObject)this).ObjectData.Properties["ScheduleCostVariance"];
		}
	}

	[Remote]
	public DateTime Start
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Start");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Start"];
		}
	}

	[Remote]
	public string Work
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Work");
			return (string)((ClientObject)this).ObjectData.Properties["Work"];
		}
	}

	[Remote]
	public TimeSpan WorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["WorkTimeSpan"];
		}
	}

	[Remote]
	public string WorkVariance
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkVariance");
			return (string)((ClientObject)this).ObjectData.Properties["WorkVariance"];
		}
	}

	[Remote]
	public TimeSpan WorkVarianceTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkVarianceTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["WorkVarianceTimeSpan"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ProjectResource(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "ActualCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualCost"] = reader.ReadDouble();
			break;
		case "ActualCostWorkPerformed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualCostWorkPerformed"] = reader.ReadString();
			break;
		case "ActualCostWorkPerformedTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualCostWorkPerformedTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "ActualOvertimeCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualOvertimeCost"] = reader.ReadDouble();
			break;
		case "ActualOvertimeWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualOvertimeWork"] = reader.ReadString();
			break;
		case "ActualOvertimeWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualOvertimeWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "ActualWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualWork"] = reader.ReadString();
			break;
		case "ActualWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "AvailableFrom":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AvailableFrom"] = reader.ReadDateTime();
			break;
		case "AvailableTo":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AvailableTo"] = reader.ReadDateTime();
			break;
		case "BaselineCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineCost"] = reader.ReadDouble();
			break;
		case "BaselineWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineWork"] = reader.ReadString();
			break;
		case "BaselineWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "BudetCostWorkPerformed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudetCostWorkPerformed"] = reader.ReadDouble();
			break;
		case "BudgetedCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetedCost"] = reader.ReadDouble();
			break;
		case "BudgetedCostWorkScheduled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetedCostWorkScheduled"] = reader.ReadDouble();
			break;
		case "BudgetedWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetedWork"] = reader.ReadString();
			break;
		case "BudgetedWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetedWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Cost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Cost"] = reader.ReadDouble();
			break;
		case "CostVariance":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CostVariance"] = reader.ReadDouble();
			break;
		case "CostVarianceAtCompletion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CostVarianceAtCompletion"] = reader.ReadDouble();
			break;
		case "Created":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Created"] = reader.ReadDateTime();
			break;
		case "CurrentCostVariance":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CurrentCostVariance"] = reader.ReadDouble();
			break;
		case "CustomFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CustomFields", (object)CustomFields, reader);
			((ClientObject)CustomFields).FromJson(reader);
			break;
		case "EnterpriseResource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("EnterpriseResource", (object)EnterpriseResource, reader);
			((ClientObject)EnterpriseResource).FromJson(reader);
			break;
		case "Finish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Finish"] = reader.ReadDateTime();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "IsBudgeted":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsBudgeted"] = reader.ReadBoolean();
			break;
		case "IsGenericResource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsGenericResource"] = reader.ReadBoolean();
			break;
		case "IsOverAllocated":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsOverAllocated"] = reader.ReadBoolean();
			break;
		case "Modified":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Modified"] = reader.ReadDateTime();
			break;
		case "Notes":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Notes"] = reader.ReadString();
			break;
		case "OvertimeCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OvertimeCost"] = reader.ReadDouble();
			break;
		case "OvertimeWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OvertimeWork"] = reader.ReadString();
			break;
		case "OvertimeWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OvertimeWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "PeakWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PeakWork"] = reader.ReadString();
			break;
		case "PeakWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PeakWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "PercentWorkComplete":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PercentWorkComplete"] = reader.ReadInt32();
			break;
		case "RegularWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RegularWork"] = reader.ReadString();
			break;
		case "RegularWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RegularWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "RemainingCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingCost"] = reader.ReadDouble();
			break;
		case "RemainingOvertimeCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingOvertimeCost"] = reader.ReadDouble();
			break;
		case "RemainingOvertimeWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingOvertimeWork"] = reader.ReadString();
			break;
		case "RemainingOvertimeWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingOvertimeWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "RemainingWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingWork"] = reader.ReadString();
			break;
		case "RemainingWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "ScheduleCostVariance":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ScheduleCostVariance"] = reader.ReadDouble();
			break;
		case "Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Start"] = reader.ReadDateTime();
			break;
		case "Work":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Work"] = reader.ReadString();
			break;
		case "WorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "WorkVariance":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkVariance"] = reader.ReadString();
			break;
		case "WorkVarianceTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkVarianceTimeSpan"] = reader.ReadTimeSpan();
			break;
		}
		return flag;
	}
}
