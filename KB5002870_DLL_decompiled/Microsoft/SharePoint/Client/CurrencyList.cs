using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CurrencyList", ServerTypeId = "{b952f329-c588-4eac-b193-7b598875c88e}")]
public class CurrencyList : ClientObject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public CurrencyList(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public static ClientResult<CurrencyInformationCollection> GetList(ClientRuntimeContext context)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{b952f329-c588-4eac-b193-7b598875c88e}", "GetList", (object[])null);
		context.AddQuery(val);
		ClientResult<CurrencyInformationCollection> val2 = new ClientResult<CurrencyInformationCollection>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
