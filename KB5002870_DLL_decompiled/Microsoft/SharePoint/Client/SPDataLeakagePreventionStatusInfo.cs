using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SPDataLeakagePreventionStatusInfo", ServerTypeId = "{3d7f9e23-8100-41f1-96a8-d272093463f8}")]
public class SPDataLeakagePreventionStatusInfo : ClientObject
{
	[Remote]
	public bool ContainsConfidentialInfo
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ContainsConfidentialInfo");
			return (bool)((ClientObject)this).ObjectData.Properties["ContainsConfidentialInfo"];
		}
	}

	[Remote]
	public string ContainsConfidentialInfoLearnMoreUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ContainsConfidentialInfoLearnMoreUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ContainsConfidentialInfoLearnMoreUrl"];
		}
	}

	[Remote]
	public bool ExternalSharingTipsEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ExternalSharingTipsEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["ExternalSharingTipsEnabled"];
		}
	}

	[Remote]
	public string ExternalSharingTipsLearnMoreUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ExternalSharingTipsLearnMoreUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ExternalSharingTipsLearnMoreUrl"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPDataLeakagePreventionStatusInfo(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ContainsConfidentialInfo":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ContainsConfidentialInfo"] = reader.ReadBoolean();
			break;
		case "ContainsConfidentialInfoLearnMoreUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ContainsConfidentialInfoLearnMoreUrl"] = reader.ReadString();
			break;
		case "ExternalSharingTipsEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ExternalSharingTipsEnabled"] = reader.ReadBoolean();
			break;
		case "ExternalSharingTipsLearnMoreUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ExternalSharingTipsLearnMoreUrl"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
