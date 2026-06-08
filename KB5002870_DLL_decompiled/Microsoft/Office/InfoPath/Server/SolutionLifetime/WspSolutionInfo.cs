using System;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class WspSolutionInfo
{
	private string _wspSolutionName;

	private string _wspSolutionHash;

	private Guid _wspSolutionId;

	private Guid _siteId;

	internal string Name => _wspSolutionName;

	internal string Hash => _wspSolutionHash;

	internal Guid Id => _wspSolutionId;

	internal Guid SiteId => _siteId;

	internal WspSolutionInfo(string solutionName, string solutionHash, Guid solutionId, Guid siteId)
	{
		_wspSolutionName = solutionName;
		_wspSolutionHash = solutionHash;
		_wspSolutionId = solutionId;
		_siteId = siteId;
	}
}
