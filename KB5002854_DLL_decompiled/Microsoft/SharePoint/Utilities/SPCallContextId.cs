using System;
using System.Runtime.Remoting.Messaging;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

[Serializable]
internal class SPCallContextId : ILogicalThreadAffinative
{
	public Guid Value { get; set; }

	public static SPCallContextId Current
	{
		get
		{
			object data = CallContext.GetData("USERCODE_CALL_CONTEXT_ID_KEY");
			return data as SPCallContextId;
		}
	}

	public SPCallContextId()
	{
		Value = Guid.NewGuid();
	}

	public static SPCallContextId TryCreateAndOverwriteCurrent()
	{
		SPCallContextId sPCallContextId = null;
		try
		{
			sPCallContextId = new SPCallContextId();
			SetCurrent(sPCallContextId);
			ULS.SendTraceTag(18720028u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Created new SPCallContextId: {0}", sPCallContextId.Value);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18720029u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to create a new SPCallContextId. Exception will be ignored and operation will continue. Exception: {0}", ex.ToString());
		}
		return sPCallContextId;
	}

	public static void SetCurrent(SPCallContextId callContext)
	{
		CallContext.SetData("USERCODE_CALL_CONTEXT_ID_KEY", callContext);
	}

	public override string ToString()
	{
		return Value.ToString();
	}
}
