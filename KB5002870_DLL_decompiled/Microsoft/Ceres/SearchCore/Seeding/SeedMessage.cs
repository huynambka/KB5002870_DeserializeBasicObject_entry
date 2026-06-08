namespace Microsoft.Ceres.SearchCore.Seeding;

internal enum SeedMessage
{
	Initiate = 1,
	Chunk = 2,
	Abort = 3,
	Complete = 4,
	Continue = 5,
	InitiateRepartitionSeeding = 6,
	InitiateVersioned = 7,
	ContinueVersioned = 8,
	Accepted = 101,
	Rejected = 102
}
