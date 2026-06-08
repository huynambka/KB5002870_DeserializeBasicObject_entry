using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.PageSizes", ServerTypeId = "{154360b4-899f-4237-b0ed-3e35f014c748}")]
public class PageSizes : ClientObject
{
	[Remote]
	public int EngagementsTimephased
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EngagementsTimephased");
			return (int)((ClientObject)this).ObjectData.Properties["EngagementsTimephased"];
		}
	}

	[Remote]
	public int EnterpriseResources
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnterpriseResources");
			return (int)((ClientObject)this).ObjectData.Properties["EnterpriseResources"];
		}
	}

	[Remote]
	public int Projects
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Projects");
			return (int)((ClientObject)this).ObjectData.Properties["Projects"];
		}
	}

	public PageSizes(ClientRuntimeContext context, ProjectServer server)
		: this(context, (ObjectPath)new ObjectPathConstructor(context, "{154360b4-899f-4237-b0ed-3e35f014c748}", new object[1] { server }))
	{
	}//IL_0014: Unknown result type (might be due to invalid IL or missing references)
	//IL_001e: Expected O, but got Unknown


	[EditorBrowsable(EditorBrowsableState.Never)]
	public PageSizes(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "EngagementsTimephased":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EngagementsTimephased"] = reader.ReadInt32();
			break;
		case "EnterpriseResources":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnterpriseResources"] = reader.ReadInt32();
			break;
		case "Projects":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Projects"] = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
