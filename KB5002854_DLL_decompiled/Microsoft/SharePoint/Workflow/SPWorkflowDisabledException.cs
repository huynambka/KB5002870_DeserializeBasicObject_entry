using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Workflow;

[Serializable]
internal class SPWorkflowDisabledException : Exception
{
	internal SPWorkflowDisabledException()
	{
	}

	protected SPWorkflowDisabledException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
