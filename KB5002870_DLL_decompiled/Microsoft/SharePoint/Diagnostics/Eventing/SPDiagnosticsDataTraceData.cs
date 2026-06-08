using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDiagnosticsDataTraceData : TraceEvent
{
	public long ScopeId => GetInt64At(0);

	public string Name => GetUnicodeStringAt(8);

	public int DataType => GetByteAt(SkipUnicodeString(8));

	public object Value
	{
		get
		{
			if (DataType == 1)
			{
				return GetDoubleAt(SkipUnicodeString(8) + 1);
			}
			if (DataType == 0)
			{
				return GetInt64At(SkipUnicodeString(8) + 1);
			}
			return GetUnicodeStringAt(SkipUnicodeString(8) + 1);
		}
	}

	public override string[] PayloadNames
	{
		get
		{
			if (payloadNames == null)
			{
				payloadNames = new string[3] { "ScopeId", "Name", "Value" };
			}
			return payloadNames;
		}
	}

	private event Action<SPDiagnosticsDataTraceData> Action;

	internal SPDiagnosticsDataTraceData(Action<SPDiagnosticsDataTraceData> action, int eventID, int task, string taskName, Guid taskGuid, int opcode, string opcodeName, Guid providerGuid, string providerName)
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
			0 => ScopeId, 
			1 => Name, 
			2 => Value, 
			_ => throw new InvalidOperationException(SPResource.GetString("InvalidPayloadIndex")), 
		};
	}
}
