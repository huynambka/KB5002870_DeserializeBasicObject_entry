using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel;

[ScriptType("SP.BusinessData.MethodExecutionResult", ServerTypeId = "{ea36af83-3d6a-4ae3-9eb1-4ed8e85eb179}")]
public class MethodExecutionResult : ClientObject
{
	[Remote]
	public ReturnParameterCollection ReturnParameterCollection
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ReturnParameterCollection returnParameterCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ReturnParameterCollection", out var value))
			{
				returnParameterCollection = (ReturnParameterCollection)value;
			}
			else
			{
				returnParameterCollection = new ReturnParameterCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ReturnParameterCollection"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ReturnParameterCollection"] = returnParameterCollection;
			}
			return returnParameterCollection;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public MethodExecutionResult(ClientRuntimeContext context, ObjectPath objectPath)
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
		string text;
		if ((text = peekedName) != null && text == "ReturnParameterCollection")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ReturnParameterCollection", (object)ReturnParameterCollection, reader);
			((ClientObject)ReturnParameterCollection).FromJson(reader);
		}
		return flag;
	}
}
