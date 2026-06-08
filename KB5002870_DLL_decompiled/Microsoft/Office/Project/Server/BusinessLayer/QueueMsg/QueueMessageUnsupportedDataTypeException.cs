using System;
using System.Data;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QueueMessageUnsupportedDataTypeException : Exception
{
	private DbType _dbType;

	internal DbType DbType => _dbType;

	internal QueueMessageUnsupportedDataTypeException(string message, DbType dbType)
		: base(message)
	{
		_dbType = dbType;
	}
}
