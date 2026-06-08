using System.Collections.Generic;

namespace Cobalt.DeltaClient2;

public class ClientState
{
	public static readonly ClientState Nil = new ClientState(Knowledge.Empty, StoreRoot.Nil, new Dictionary<CellId, RevisionId>(0));

	public Knowledge Knowledge { get; private set; }

	public StoreRoot StoreRoot { get; private set; }

	public IDictionary<CellId, RevisionId> CellStates { get; private set; }

	public ClientState(Knowledge knowledge, StoreRoot storeRoot, IDictionary<CellId, RevisionId> cellStates)
	{
		Knowledge = knowledge;
		StoreRoot = storeRoot;
		CellStates = cellStates;
	}
}
