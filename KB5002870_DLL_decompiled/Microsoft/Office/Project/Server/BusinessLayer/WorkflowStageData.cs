using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WorkflowStageData
{
	internal class CustomFieldUsage
	{
		public const int RequiredCustomFieldFlag = 1;

		public const int ReadOnlyCustomFieldFlag = 2;

		public int flags;

		public bool IsRequired => 0 != (flags & 1);

		public bool IsReadOnly => 0 != (flags & 2);
	}

	public readonly Guid PhaseUid;

	public readonly Guid StageUid;

	public readonly string Name;

	public readonly string Description;

	public readonly string SubmitButtonText;

	public readonly byte StrategicImpactBehavior;

	public readonly string StatusPDPUrl;

	public readonly List<string> PdpsInStage;

	public readonly Dictionary<Guid, CustomFieldUsage> CustomFields;

	private readonly List<string> pdpsThatRequireAttention;

	internal static WorkflowStageData GetInstance(Guid phaseUid, Guid stageUid, string name, string description, string submitButtonText, byte strategicImpact, string statusPdpUrl, List<string> listOfPdpsInStage, List<string> listOfPdpsThatNeedAttention, List<string> requiredCFList, List<string> readonlyCFList)
	{
		return new WorkflowStageData(phaseUid, stageUid, name, description, submitButtonText, strategicImpact, statusPdpUrl, listOfPdpsInStage, listOfPdpsThatNeedAttention, StringListToGuidList(requiredCFList), StringListToGuidList(readonlyCFList));
	}

	private static List<Guid> StringListToGuidList(List<string> stringList)
	{
		List<Guid> list = new List<Guid>();
		foreach (string @string in stringList)
		{
			list.Add(new Guid(@string));
		}
		return list;
	}

	protected WorkflowStageData(Guid phaseUid, Guid stageUid, string name, string description, string submitButtonText, byte strategicImpact, string statusPdpUrl, List<string> listOfPdpsInStage, List<string> listOfPdpsThatNeedAttention, List<Guid> requiredCFs, List<Guid> readonlyCFs)
	{
		PhaseUid = phaseUid;
		StageUid = stageUid;
		Name = name;
		Description = description;
		SubmitButtonText = submitButtonText;
		StrategicImpactBehavior = strategicImpact;
		StatusPDPUrl = statusPdpUrl;
		PdpsInStage = listOfPdpsInStage;
		pdpsThatRequireAttention = listOfPdpsThatNeedAttention;
		CustomFields = new Dictionary<Guid, CustomFieldUsage>();
		AddCustomFields(requiredCFs, 1);
		AddCustomFields(readonlyCFs, 2);
	}

	private void AddCustomFields(List<Guid> customFieldUids, int customFieldUsageFlag)
	{
		foreach (Guid customFieldUid in customFieldUids)
		{
			if (CustomFields.ContainsKey(customFieldUid))
			{
				throw new InvalidOperationException(string.Concat("The custom field (", customFieldUid, ") cannot be both required and read-only in stage ", Name));
			}
			CustomFieldUsage customFieldUsage = new CustomFieldUsage();
			customFieldUsage.flags |= customFieldUsageFlag;
			CustomFields[customFieldUid] = customFieldUsage;
		}
	}

	public bool DoesPDPRequireAttention(string pdpUrl)
	{
		if (pdpsThatRequireAttention == null)
		{
			return false;
		}
		return pdpsThatRequireAttention.Contains(pdpUrl);
	}
}
