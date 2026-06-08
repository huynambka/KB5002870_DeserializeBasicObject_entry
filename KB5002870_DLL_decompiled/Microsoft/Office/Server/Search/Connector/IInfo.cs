using System;

namespace Microsoft.Office.Server.Search.Connector;

public interface IInfo
{
	Uri AccessUri { get; }

	Uri DisplayUri { get; }

	string ItemId { get; }
}
