using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class LobSystemInstanceAccessCheckQueue
{
	private ILobSystemInstance lsi;

	private readonly List<Identity> idValueList;

	private readonly List<int> indexIntoResultList;

	internal ILobSystemInstance LobSystemInstance => lsi;

	internal List<Identity> IdValueList => idValueList;

	public List<int> IndexIntoResultList => indexIntoResultList;

	internal LobSystemInstanceAccessCheckQueue(ILobSystemInstance lsi)
	{
		Util.EnsureNotNull("lsi", lsi);
		this.lsi = lsi;
		idValueList = new List<Identity>();
		indexIntoResultList = new List<int>();
	}
}
