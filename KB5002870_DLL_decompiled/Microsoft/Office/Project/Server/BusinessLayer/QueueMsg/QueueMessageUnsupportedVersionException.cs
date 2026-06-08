using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QueueMessageUnsupportedVersionException : Exception
{
	private ushort _version;

	internal ushort Version => _version;

	internal QueueMessageUnsupportedVersionException(string message, ushort version)
		: base(message)
	{
		_version = version;
	}
}
