namespace Microsoft.Office.Access.Server.Data;

internal sealed class UpdateConflictException : AccessServerMessageIdException
{
	internal UpdateConflictException(bool deleted)
		: base(deleted ? AccessServerMessageId.DeleteConflict : AccessServerMessageId.UpdateConflict)
	{
	}
}
