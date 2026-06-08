using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("F5FEA17C-04EC-421B-940A-BB9997E96850")]
internal sealed class PersistedSpellingDictionaryUpdateSettings : SPPersistedObject
{
	[Persisted]
	public double LastRunTime;

	public PersistedSpellingDictionaryUpdateSettings()
	{
	}

	public PersistedSpellingDictionaryUpdateSettings(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}
}
