using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.Assignment", ServerTypeId = "{aaced30f-e1e9-484f-b262-ae4e62b3359a}")]
public class Assignment : ClientObject
{
	[Remote]
	public double ActualCostWorkPerformed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualCostWorkPerformed");
			return (double)((ClientObject)this).ObjectData.Properties["ActualCostWorkPerformed"];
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
	public double BaselineCost
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineCost");
			return (double)((ClientObject)this).ObjectData.Properties["BaselineCost"];
		}
	}

	[Remote]
	public double BaselineCostPerUse
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineCostPerUse");
			return (double)((ClientObject)this).ObjectData.Properties["BaselineCostPerUse"];
		}
	}

	[Remote]
	public DateTime BaselineFinish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineFinish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["BaselineFinish"];
		}
	}

	[Remote]
	public DateTime BaselineStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaselineStart");
			return (DateTime)((ClientObject)this).ObjectData.Properties["BaselineStart"];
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
	public double BudgetedCostWorkPerformed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BudgetedCostWorkPerformed");
			return (double)((ClientObject)this).ObjectData.Properties["BudgetedCostWorkPerformed"];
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
	public DateTime Finish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Finish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Finish"];
		}
	}

	[Remote]
	public string FinishVariance
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FinishVariance");
			return (string)((ClientObject)this).ObjectData.Properties["FinishVariance"];
		}
	}

	[Remote]
	public TimeSpan FinishVarianceTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FinishVarianceTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["FinishVarianceTimeSpan"];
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
	public bool IsConfirmed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsConfirmed");
			return (bool)((ClientObject)this).ObjectData.Properties["IsConfirmed"];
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
	public bool IsPublished
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsPublished");
			return (bool)((ClientObject)this).ObjectData.Properties["IsPublished"];
		}
	}

	[Remote]
	public bool IsResponsePending
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsResponsePending");
			return (bool)((ClientObject)this).ObjectData.Properties["IsResponsePending"];
		}
	}

	[Remote]
	public bool IsUpdateNeeded
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsUpdateNeeded");
			return (bool)((ClientObject)this).ObjectData.Properties["IsUpdateNeeded"];
		}
	}

	[Remote]
	public string LevelingDelay
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LevelingDelay");
			return (string)((ClientObject)this).ObjectData.Properties["LevelingDelay"];
		}
	}

	[Remote]
	public TimeSpan LevelingDelayTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LevelingDelayTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["LevelingDelayTimeSpan"];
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
	public DateTime Resume
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Resume");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Resume"];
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
	public string StartVariance
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StartVariance");
			return (string)((ClientObject)this).ObjectData.Properties["StartVariance"];
		}
	}

	[Remote]
	public TimeSpan StartVarianceTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StartVarianceTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["StartVarianceTimeSpan"];
		}
	}

	[Remote]
	public DateTime Stop
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Stop");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Stop"];
		}
	}

	[Remote]
	public WorkContourType WorkContourType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkContourType");
			return (WorkContourType)((ClientObject)this).ObjectData.Properties["WorkContourType"];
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
	public Assignment(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ActualCostWorkPerformed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualCostWorkPerformed"] = reader.ReadDouble();
			break;
		case "ActualOvertimeCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualOvertimeCost"] = reader.ReadDouble();
			break;
		case "BaselineCost":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineCost"] = reader.ReadDouble();
			break;
		case "BaselineCostPerUse":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineCostPerUse"] = reader.ReadDouble();
			break;
		case "BaselineFinish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineFinish"] = reader.ReadDateTime();
			break;
		case "BaselineStart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaselineStart"] = reader.ReadDateTime();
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
		case "BudgetedCostWorkPerformed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetedCostWorkPerformed"] = reader.ReadDouble();
			break;
		case "BudgetedCostWorkScheduled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BudgetedCostWorkScheduled"] = reader.ReadDouble();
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
		case "Finish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Finish"] = reader.ReadDateTime();
			break;
		case "FinishVariance":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FinishVariance"] = reader.ReadString();
			break;
		case "FinishVarianceTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FinishVarianceTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "IsConfirmed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsConfirmed"] = reader.ReadBoolean();
			break;
		case "IsOverAllocated":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsOverAllocated"] = reader.ReadBoolean();
			break;
		case "IsPublished":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsPublished"] = reader.ReadBoolean();
			break;
		case "IsResponsePending":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsResponsePending"] = reader.ReadBoolean();
			break;
		case "IsUpdateNeeded":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsUpdateNeeded"] = reader.ReadBoolean();
			break;
		case "LevelingDelay":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LevelingDelay"] = reader.ReadString();
			break;
		case "LevelingDelayTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LevelingDelayTimeSpan"] = reader.ReadTimeSpan();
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
		case "Resume":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Resume"] = reader.ReadDateTime();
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
		case "StartVariance":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StartVariance"] = reader.ReadString();
			break;
		case "StartVarianceTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StartVarianceTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Stop":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Stop"] = reader.ReadDateTime();
			break;
		case "WorkContourType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkContourType"] = reader.ReadEnum<WorkContourType>();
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
