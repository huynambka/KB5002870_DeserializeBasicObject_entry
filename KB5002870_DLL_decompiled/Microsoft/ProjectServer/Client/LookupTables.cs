using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.LookupTables", ServerTypeId = "{17d4153d-a3d7-4c5e-9282-23e76d25197d}")]
public class LookupTables : ClientObject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public LookupTables(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public static ClientArrayResult<char> InvalidNameCharacters(ClientRuntimeContext context)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{17d4153d-a3d7-4c5e-9282-23e76d25197d}", "InvalidNameCharacters", (object[])null);
		context.AddQuery(val);
		ClientArrayResult<char> val2 = new ClientArrayResult<char>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
