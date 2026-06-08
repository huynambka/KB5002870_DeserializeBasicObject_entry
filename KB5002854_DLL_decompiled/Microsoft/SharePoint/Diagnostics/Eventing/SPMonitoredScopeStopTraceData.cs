using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPMonitoredScopeStopTraceData : TraceEvent
{
	public string Name => GetUnicodeStringAt(0);

	public long Id => GetInt64At(SkipUnicodeString(0));

	public override string[] PayloadNames
	{
		get
		{
			if (payloadNames == null)
			{
				payloadNames = new string[2] { "Name", "Id" };
			}
			return payloadNames;
		}
	}

	private event Action<SPMonitoredScopeStopTraceData> Action;

	internal SPMonitoredScopeStopTraceData(Action<SPMonitoredScopeStopTraceData> action, int eventID, int task, string taskName, Guid taskGuid, int opcode, string opcodeName, Guid providerGuid, string providerName)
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
			_ => throw new InvalidOperationException(SPResource.GetString("InvalidPayloadIndex")), 
		};
	}
}
