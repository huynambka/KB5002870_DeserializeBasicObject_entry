using System;
using Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;

namespace Microsoft.Office.Server.Search.SearchSettings;

internal interface ISearchSettingsConfiguration : IDisposable
{
	IDbSession DbSession { get; set; }

	void Initialize(IDbSession dbSession);
}
