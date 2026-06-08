using System;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal sealed class AccessArgumentException : AccessServerMessageIdException
{
	internal AccessArgumentException(string argumentName)
		: base(AccessServerMessageId.InvalidArgument, argumentName)
	{
	}

	internal AccessArgumentException(ArgumentException inner)
		: base(AccessServerMessageId.InvalidArgument, inner)
	{
	}
}
