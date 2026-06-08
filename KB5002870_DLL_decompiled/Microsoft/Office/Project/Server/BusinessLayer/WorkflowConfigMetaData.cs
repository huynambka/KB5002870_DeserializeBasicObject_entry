using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WorkflowConfigMetaData
{
	protected const string StagesNodeName = "WorkflowStages";

	protected const string PhasesNodeName = "WorkflowPhases";

	protected const string CustomFieldsName = "CustomFields";

	protected const string PhaseUid = "PhaseUid";

	protected const string Uid = "Uid";

	protected const string Name = "Name";

	protected const string Description = "Description";

	protected const string StatusPDPUrl = "StatusPDP";

	protected const string PDPUrls = "ListOfPDPs";

	protected const string RequiredCFList = "RequiredCFs";

	protected const string ReadOnlyCFList = "ReadOnlyCFs";

	protected const string EntityTypeUid = "EntityTypeUid";

	protected const string FieldType = "FieldType";

	protected const string MaxValue = "MaxValue";

	protected const string LookupTableUid = "LookupTableUid";

	protected const string WorkflowControlled = "WorkflowControlled";

	protected const string StrategicImpactBehavior = "StrategicImpact";

	protected const string SubmitDescription = "SubmitDesc";

	protected const string PDPsThatNeedAttention = "PDPsThatNeedAttention";

	private XmlDocument document;

	private ConfigMacroHandler macroStrings;

	private List<WorkflowStageData> stages;

	private List<WorkflowPhaseData> phases;

	private List<CustomFieldData> customFields;

	protected static readonly char[] StringListSplitDelimiters = new char[1] { ';' };

	protected static string OutOfTheBoxMetaData => "<MetaData><WorkflowPhases><phase Uid=\"$(CreateUid)\" Name=\"$(WORKFLOW_SAMPLE_WORKFLOW_CREATE_PHASE_NAME)\" Description=\"$(WORKFLOW_SAMPLE_WORKFLOW_CREATE_PHASE_DESC)\" /><phase Uid=\"$(SelectUid)\" Name=\"$(WORKFLOW_SAMPLE_WORKFLOW_SELECT_PHASE_NAME)\" Description=\"$(WORKFLOW_SAMPLE_WORKFLOW_SELECT_PHASE_DESC)\" /><phase Uid=\"$(PlanUid)\" Name=\"$(WORKFLOW_SAMPLE_WORKFLOW_PLAN_PHASE_NAME)\" Description=\"$(WORKFLOW_SAMPLE_WORKFLOW_PLAN_PHASE_DESC)\" /><phase Uid=\"$(ManageUid)\" Name=\"$(WORKFLOW_SAMPLE_WORKFLOW_MANAGE_PHASE_NAME)\" Description=\"$(WORKFLOW_SAMPLE_WORKFLOW_MANAGE_PHASE_DESC)\" /><phase Uid=\"$(FinishUid)\" Name=\"$(WORKFLOW_SAMPLE_WORKFLOW_FINISHED_PHASE_NAME)\" Description=\"$(WORKFLOW_SAMPLE_WORKFLOW_FINISHED_PHASE_DESC)\" /></WorkflowPhases></MetaData>";

	protected XmlDocument Document => document;

	protected ConfigMacroHandler MacroStrings => macroStrings;

	public List<WorkflowStageData> Stages => stages;

	public List<WorkflowPhaseData> Phases => phases;

	public List<CustomFieldData> CustomFields => customFields;

	public static WorkflowConfigMetaData GetInstance(CultureInfo cultureInfo)
	{
		return GetInstance(OutOfTheBoxMetaData, ConfigMacroHandler.GetInstance(cultureInfo));
	}

	public static WorkflowConfigMetaData GetInstance(string xmlContents, ConfigMacroHandler macroHandler)
	{
		return new WorkflowConfigMetaData(xmlContents, macroHandler);
	}

	protected WorkflowConfigMetaData(string xmlContents, ConfigMacroHandler macroHandler)
	{
		macroStrings = macroHandler;
		InitializeXmlDocument(xmlContents);
		InitializeLists();
		ReadPhases();
		ReadStages();
		ReadCustomFields();
	}

	private void InitializeLists()
	{
		stages = new List<WorkflowStageData>();
		phases = new List<WorkflowPhaseData>();
		customFields = new List<CustomFieldData>();
	}

	private void InitializeXmlDocument(string xmlContents)
	{
		document = new XmlDocument();
		using XmlReader reader = XmlReader.Create(new StringReader(xmlContents));
		document.Load(reader);
	}

	private XmlNode FindFirstXmlNodeByName(string nodeName)
	{
		XmlNodeList elementsByTagName = Document.GetElementsByTagName(nodeName);
		if (elementsByTagName.Count < 0)
		{
			return null;
		}
		return elementsByTagName[0];
	}

	private string GetAttributeValueByName(XmlNode node, string attributeName)
	{
		return GetAttributeValueByName(node, attributeName, null, attributeRequired: true);
	}

	private string GetAttributeValueByName(XmlNode node, string attributeName, string provider, bool attributeRequired)
	{
		XmlNode namedItem = node.Attributes.GetNamedItem(attributeName);
		if (namedItem == null)
		{
			if (attributeRequired)
			{
				throw new ArgumentException(attributeName);
			}
			return null;
		}
		return MacroStrings.ReplaceMacros(provider, namedItem.InnerText);
	}

	private void ReadStages()
	{
		XmlNode xmlNode = FindFirstXmlNodeByName("WorkflowStages");
		if (xmlNode == null)
		{
			return;
		}
		foreach (XmlNode item in xmlNode)
		{
			stages.Add(WorkflowStageData.GetInstance(GuidFromString(GetAttributeValueByName(item, "PhaseUid", "Phase", attributeRequired: true)), GuidFromString(GetAttributeValueByName(item, "Uid", "Stage", attributeRequired: true)), GetAttributeValueByName(item, "Name"), GetAttributeValueByName(item, "Description"), GetAttributeValueByName(item, "SubmitDesc", null, attributeRequired: false), System.Convert.ToByte(GetAttributeValueByName(item, "StrategicImpact")), GetAttributeValueByName(item, "StatusPDP"), StringListFromString(GetAttributeValueByName(item, "ListOfPDPs")), StringListFromString(GetAttributeValueByName(item, "PDPsThatNeedAttention", null, attributeRequired: false)), StringListFromString(GetAttributeValueByName(item, "RequiredCFs", "CF", attributeRequired: false)), StringListFromString(GetAttributeValueByName(item, "ReadOnlyCFs", "CF", attributeRequired: false))));
		}
	}

	private void ReadPhases()
	{
		XmlNode xmlNode = FindFirstXmlNodeByName("WorkflowPhases");
		if (xmlNode == null)
		{
			return;
		}
		foreach (XmlNode item in xmlNode)
		{
			phases.Add(WorkflowPhaseData.GetInstance(GuidFromString(GetAttributeValueByName(item, "Uid", "Phase", attributeRequired: true)), GetAttributeValueByName(item, "Name"), GetAttributeValueByName(item, "Description")));
		}
	}

	private void ReadCustomFields()
	{
		XmlNode xmlNode = FindFirstXmlNodeByName("CustomFields");
		if (xmlNode == null)
		{
			return;
		}
		foreach (XmlNode item in xmlNode)
		{
			customFields.Add(CustomFieldData.GetInstance(GuidFromString(GetAttributeValueByName(item, "Uid", "CF", attributeRequired: true)), GetAttributeValueByName(item, "Name"), GetAttributeValueByName(item, "Description"), ByteFromString(GetAttributeValueByName(item, "FieldType", "CFType", attributeRequired: true)), NullableIntFromString(GetAttributeValueByName(item, "MaxValue", "CFMaxVals", attributeRequired: false)), NullableIGuidFromString(GetAttributeValueByName(item, "LookupTableUid", "WFCFLookupTbl", attributeRequired: false))));
		}
	}

	private static Guid GuidFromString(string uid)
	{
		return new Guid(uid);
	}

	private static List<string> StringListFromString(string stringList)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(stringList))
		{
			list.AddRange(stringList.Split(StringListSplitDelimiters, StringSplitOptions.RemoveEmptyEntries));
		}
		return list;
	}

	private static Guid? NullableIGuidFromString(string guidValue)
	{
		if (string.IsNullOrEmpty(guidValue))
		{
			return null;
		}
		return GuidFromString(guidValue);
	}

	private static int? NullableIntFromString(string integerValue)
	{
		if (string.IsNullOrEmpty(integerValue))
		{
			return null;
		}
		return IntFromString(integerValue);
	}

	private static int IntFromString(string integerValue)
	{
		return System.Convert.ToInt32(integerValue);
	}

	private static byte ByteFromString(string byteValue)
	{
		return System.Convert.ToByte(byteValue);
	}
}
