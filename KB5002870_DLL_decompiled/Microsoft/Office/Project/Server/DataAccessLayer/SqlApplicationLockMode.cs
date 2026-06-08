namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal enum SqlApplicationLockMode
{
	Shared,
	Update,
	IntentShared,
	IntentExclusive,
	Exclusive
}
