using System;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

[Serializable]
internal class NodeConsistencyChangesException : Exception
{
	private PSErrorID _errorId;

	internal PSErrorID ErrorId => _errorId;

	internal NodeConsistencyChangesException(string message, PSErrorID errorId)
		: base(message)
	{
		_errorId = errorId;
	}

	protected NodeConsistencyChangesException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public NodeConsistencyChangesException(string message)
		: base(message)
	{
	}

	public NodeConsistencyChangesException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
