namespace Microsoft.Office.Access.Services.Database;

internal enum DatabaseValidationCheckError
{
	NoError,
	UnsupportedVersion,
	AlreadyExists,
	NotEmpty,
	NotFound,
	ServerNotFound,
	InvalidSchema,
	InsufficientAccess,
	SqlAuthDisabled,
	FtsNotInstalled
}
