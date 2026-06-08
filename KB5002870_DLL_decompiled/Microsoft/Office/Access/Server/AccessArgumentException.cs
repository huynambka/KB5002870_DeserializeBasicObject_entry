using System;

namespace Microsoft.Office.Access.Server;

[Serializable]
internal sealed class AccessArgumentException : AccessServerMessageIdException
{
	internal AccessArgumentException(ArgumentException inner)
		: base(AccessServerMessageId.InvalidArgument, inner)
	{
	}
}
