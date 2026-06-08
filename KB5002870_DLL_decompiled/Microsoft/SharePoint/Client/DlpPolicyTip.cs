using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.DlpPolicyTip", ServerTypeId = "{4fc085d6-53cb-4668-bc9b-ae1e54209812}")]
public class DlpPolicyTip : ClientObject
{
	[Remote]
	public string AppliedActionsText
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AppliedActionsText");
			return (string)((ClientObject)this).ObjectData.Properties["AppliedActionsText"];
		}
	}

	[Remote]
	public string ComplianceUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ComplianceUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ComplianceUrl"];
		}
	}

	[Remote]
	public string GeneralText
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GeneralText");
			return (string)((ClientObject)this).ObjectData.Properties["GeneralText"];
		}
	}

	[Remote]
	public DateTime LastProcessedTime
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastProcessedTime");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LastProcessedTime"];
		}
	}

	[Remote]
	public IEnumerable<string> MatchedConditionDescriptions
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MatchedConditionDescriptions");
			return (IEnumerable<string>)((ClientObject)this).ObjectData.Properties["MatchedConditionDescriptions"];
		}
	}

	[Remote]
	public RuleOverrideOptions OverrideOptions
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OverrideOptions");
			return (RuleOverrideOptions)((ClientObject)this).ObjectData.Properties["OverrideOptions"];
		}
	}

	[Remote]
	public string TwoLetterISOLanguageName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TwoLetterISOLanguageName");
			return (string)((ClientObject)this).ObjectData.Properties["TwoLetterISOLanguageName"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DlpPolicyTip(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AppliedActionsText":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AppliedActionsText"] = reader.ReadString();
			break;
		case "ComplianceUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ComplianceUrl"] = reader.ReadString();
			break;
		case "GeneralText":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GeneralText"] = reader.ReadString();
			break;
		case "LastProcessedTime":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LastProcessedTime"] = reader.ReadDateTime();
			break;
		case "MatchedConditionDescriptions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MatchedConditionDescriptions"] = reader.ReadList<string>();
			break;
		case "OverrideOptions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OverrideOptions"] = reader.ReadEnum<RuleOverrideOptions>();
			break;
		case "TwoLetterISOLanguageName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TwoLetterISOLanguageName"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
