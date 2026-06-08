using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel.Collections;

[ScriptType("SP.BusinessData.Collections.FilterCollection", ServerTypeId = "{508617ea-e4bd-4ec7-817c-b8335c6384a2}")]
public sealed class FilterCollection : ClientObjectCollection<Filter>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public FilterCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public void SetFilterValue(string inputFilterName, int valueIndex, object value)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (inputFilterName == null)
			{
				throw ClientUtility.CreateArgumentNullException("inputFilterName");
			}
			if (inputFilterName != null && inputFilterName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("inputFilterName");
			}
			if (valueIndex < 0)
			{
				throw ClientUtility.CreateArgumentException("valueIndex");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetFilterValue", new object[3] { inputFilterName, valueIndex, value });
		context.AddQuery(val);
	}
}
