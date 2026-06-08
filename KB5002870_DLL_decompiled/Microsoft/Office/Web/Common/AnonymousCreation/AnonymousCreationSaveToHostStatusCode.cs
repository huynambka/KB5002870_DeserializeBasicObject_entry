namespace Microsoft.Office.Web.Common.AnonymousCreation;

public enum AnonymousCreationSaveToHostStatusCode
{
	UnknownError,
	Success,
	InvalidCanary,
	ParseRequestFailure,
	GetBaseDocumentFileUnknown,
	GetBaseDocumentFailure,
	RetrieveFileStreamFailure,
	InvalidBaseUser,
	SavingToHostFailure,
	RedirUrlInvalid,
	HttpFailure,
	BrsDisabledGlobally,
	BrsDisabledByApp,
	HealthCheck
}
