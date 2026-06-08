namespace Microsoft.Office.Access.Services.Host;

internal interface ITrustedLocation
{
	string Location { get; }

	int MaxRequestDuration { get; }

	long MaxWorkbookSize { get; }

	int ShortSessionTimeout { get; }

	int SessionTimeout { get; }

	int NewWorkbookSessionTimeout { get; }
}
