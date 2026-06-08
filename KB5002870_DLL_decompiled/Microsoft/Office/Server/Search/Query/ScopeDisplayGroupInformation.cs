using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class ScopeDisplayGroupInformation
{
	private string name;

	private List<ScopeInformation> scopes;

	private int defaultScopeID;

	private int defaultScopeIndex;

	internal string Name => name;

	internal List<ScopeInformation> Scopes => scopes;

	internal int DefaultScopeIndex => defaultScopeIndex;

	internal ScopeInformation DefaultScope
	{
		get
		{
			if (defaultScopeIndex == -1)
			{
				return null;
			}
			return scopes[defaultScopeIndex];
		}
	}

	internal ScopeDisplayGroupInformation(string name, int defaultScopeID)
	{
		this.name = name;
		scopes = new List<ScopeInformation>();
		this.defaultScopeID = defaultScopeID;
		defaultScopeIndex = -1;
	}

	internal void Add(ScopeInformation scope)
	{
		scopes.Add(scope);
		if (scope.ID == defaultScopeID)
		{
			defaultScopeIndex = scopes.Count - 1;
		}
	}
}
