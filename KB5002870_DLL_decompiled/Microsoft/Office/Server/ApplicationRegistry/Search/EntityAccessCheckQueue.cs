using System;
using System.Collections.Generic;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.SharedService;

namespace Microsoft.Office.Server.ApplicationRegistry.Search;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class EntityAccessCheckQueue
{
	public ApplicationRegistryServiceApplicationProxy proxy;

	public LobSystemInstance lsi;

	public IList<object[]> idValueList;

	public IList<int> indexIntoResultList;
}
