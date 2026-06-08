using Microsoft.Ceres.SearchCore.Admin;

namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public interface ISignalStore
{
	string Name { get; }

	ActorIdentifiers GetActorIds(long fromActorId);

	ActorIdentifiers GetActorIds(long fromActorId, long toActorId);
}
