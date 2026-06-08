using System;

namespace Microsoft.Office.Server.Search.Administration.Topology;

public sealed class ImportTopologyException : Exception
{
	public ImportTopologyException(string message)
		: base(message)
	{
	}
}
