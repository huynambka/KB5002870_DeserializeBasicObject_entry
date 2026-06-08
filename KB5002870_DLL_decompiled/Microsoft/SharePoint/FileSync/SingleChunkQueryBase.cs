using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal abstract class SingleChunkQueryBase : IChunkableQuery
{
	public abstract SPQuery.SPQueryOpt QueryOpt { get; }

	public abstract string Query { get; }

	public IEnumerable<string> ChunkedQuery
	{
		get
		{
			yield return Query;
		}
	}

	public virtual SPFolder Folder => null;
}
