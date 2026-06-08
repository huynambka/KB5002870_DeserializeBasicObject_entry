using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Workflow;

internal class SPWorkflowExtendedFieldException : Exception, ISerializable
{
	internal SPWorkflowExtendedFieldException()
	{
	}

	internal SPWorkflowExtendedFieldException(string message)
		: base(message)
	{
	}

	protected SPWorkflowExtendedFieldException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
