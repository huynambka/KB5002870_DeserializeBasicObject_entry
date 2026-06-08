using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

public class Resource : TimeScaleClass
{
	[ClientCallableType(ServerTypeId = "2B955205-2E71-44DF-88DB-04B519682F64", Name = "ResourceType")]
	public enum Type
	{
		WinProjScratchpadResource = -1,
		WinProjUnknownResource = -2,
		WinProjUnassignedResource = -3,
		WinProjSummaryResource = -4,
		PureUser = 1,
		WorkResource = 2,
		CAN_LOG_IN_MAXIMUM = 20,
		GenericWorkResource = 20,
		MaterialResource = 21,
		GenericMaterialResource = 22,
		CostResources = 25,
		GenericCostResources = 26,
		IS_NONBUDGET_TYPE_MAXIMUM = 50,
		BudgetWorkResource = 50,
		BudgetCostResource = 51,
		BudgetMaterialResource = 52,
		GenericBudgetWorkResource = 53,
		GenericBudgetCostResource = 54,
		GenericBudgetMaterialResource = 55,
		INACTIVATED_OFFSET = 100
	}

	internal enum CoreType
	{
		Work,
		Material,
		Cost
	}

	public enum BookingType
	{
		Committed,
		Proposed
	}

	public enum AccrueAt
	{
		Start = 1,
		End,
		Prorated
	}

	public enum WorkgroupMessaging
	{
		Default = 0,
		None = 1,
		ProjectServer = 3
	}

	[ClientCallableType(ServerTypeId = "E5B44D05-6A89-429F-A436-92722ABE13EF")]
	public enum StandardRateFormat
	{
		Minute = 1,
		Hour = 2,
		Day = 3,
		Week = 4,
		Month = 5,
		Year = 7,
		Material = 8
	}

	[ClientCallableType(ServerTypeId = "7AA76F86-2AC0-47AF-BE57-C9501040C268")]
	public enum OvertimeRateFormat
	{
		Minute = 1,
		Hour = 2,
		Day = 3,
		Week = 4,
		Month = 5,
		Year = 7,
		Material = 8
	}

	public enum ResourceDataTypes
	{
		BasicResourceData = 1,
		ResourceCustomFieldsData = 2,
		TimePhasedCapacity = 4,
		TimePhasedBaseCapacity = 8,
		ResourceRateTable = 0x10,
		Availability = 0x20,
		MergeUser = 0x40
	}

	public enum DeletionConstratints
	{
		IsProjectOwner,
		IsTimesheetManager,
		IsDefaultAssignmentOwner,
		IsAssignmentOwner,
		IsUsedInResourcePlan,
		IsWorkflowAdmin,
		IsInTimesheetManagersList
	}

	public enum TimePhasedRowType
	{
		Capacity,
		Availability,
		Assignment
	}

	private static readonly Dictionary<char, char> _invalidCharReplacementMap = new Dictionary<char, char>
	{
		{ '[', '{' },
		{ ']', '}' },
		{ ',', '.' },
		{ '「', '.' },
		{ '」', '.' },
		{ '、', '.' }
	};

	public static readonly int MAX_RESOURCE_NAME_LEN = 255;

	public static readonly int MAX_RESOURCES_REQUESTED = 100000;

	public static readonly Guid ReportingLocalResourceUID = new Guid("8847397E-B724-4EBA-949A-DBE03842CF2A");

	public static readonly Guid ReportingUnassignedResourceUID = new Guid("B067CE64-9588-4B18-BF54-3491F76419C9");

	public static readonly Guid ReportingTimesheetUnknownResource = new Guid("907b8efe-a703-4f23-91ca-f6c3bc8da072");

	public static readonly Guid LocalResourceEntityTypeGuid = ReportingLocalResourceUID;

	public static readonly Guid StatusEnterpriseResourceGuid = new Guid("888DC7BE-9217-407A-BCFB-8FD2848CBDC3");

	public static readonly Guid StatusLocalResourceGuid = new Guid("5D376B04-A3C8-4783-9238-5A78A21F075E");

	public static readonly Guid StatusUnassignedResourceGuid = new Guid("51E26663-A460-49F8-976F-216320A957B3");

	public static readonly Guid WinProjScratchResource = new Guid("A0CB8B77-2A8C-436D-0000-0000000000FF");

	public static readonly Guid WinProjUnassignedResource = new Guid("A0CB8B78-2A8C-436D-0000-0000000000FF");

	public static readonly Guid WinProjUnknownResource = new Guid("A0CB8B79-2A8C-436D-0000-0000000000FF");

	public static char[] InvalidCharacters()
	{
		return _invalidCharReplacementMap.Keys.ToArray();
	}

	internal static string ReplaceInvalidCharacters(string s)
	{
		if (s != null && s.IndexOfAny(InvalidCharacters()) != -1)
		{
			foreach (KeyValuePair<char, char> item in _invalidCharReplacementMap)
			{
				s = s.Replace(item.Key, item.Value);
			}
		}
		return s;
	}
}
