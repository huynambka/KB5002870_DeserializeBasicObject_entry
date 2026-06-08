using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[Serializable]
public class SqlServerPcsException : PcsManagerException
{
	public int SqlError { get; private set; }

	public SqlServerPcsException()
	{
	}

	public SqlServerPcsException(string errorMessage)
		: base(errorMessage)
	{
	}

	public SqlServerPcsException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public SqlServerPcsException(string message, int sqlError)
		: base(message)
	{
		SqlError = sqlError;
	}

	protected SqlServerPcsException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
