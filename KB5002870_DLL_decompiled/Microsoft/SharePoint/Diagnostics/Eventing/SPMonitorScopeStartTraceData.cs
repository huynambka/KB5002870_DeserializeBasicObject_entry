using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPMonitorScopeStartTraceData : TraceEvent
{
	public string Name => GetUnicodeStringAt(0);

	public long Id => GetInt64At(SkipUnicodeString(0));

	public long ParentId => GetInt64At(SkipUnicodeString(0) + 8);

	public override string[] PayloadNames
	{
		get
		{
			if (payloadNames == null)
			{
				payloadNames = new string[3] { "Name", "Id", "Parent" };
			}
			return payloadNames;
		}
	}

	private event Action<SPMonitorScopeStartTraceData> Action;

	internal SPMonitorScopeStartTraceData(Action<SPMonitorScopeStartTraceData> action, int eventID, int task, string taskName, Guid taskGuid, int opcode, string opcodeName, Guid providerGuid, string providerName)
		: base(eventID, task, taskName, taskGuid, opcode, opcodeName, providerGuid, providerName)
	{
		this.Action = action;
	}

	public override void Dispatch()
	{
		this.Action(this);
	}

	public override object PayloadValue(int index)
	{
		return index switch
		{
			0 => Name, 
			1 => Id, 
			2 => ParentId, 
			_ => throw new InvalidOperationException(SPResource.GetString("InvalidPayloadIndex")), 
		};
	}
}
