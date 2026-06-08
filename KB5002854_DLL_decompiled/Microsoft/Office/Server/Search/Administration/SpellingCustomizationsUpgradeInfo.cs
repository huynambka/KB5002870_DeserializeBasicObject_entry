using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("9C6BED70-5584-4F17-A40E-341871B06F0E")]
internal sealed class SpellingCustomizationsUpgradeInfo : SPPersistedObject
{
	[Persisted]
	public int _totalRuns;

	public int TotalRuns
	{
		get
		{
			return _totalRuns;
		}
		internal set
		{
			_totalRuns = value;
			((SPPersistedObject)this).Update();
		}
	}

	public SpellingCustomizationsUpgradeInfo()
	{
	}

	public SpellingCustomizationsUpgradeInfo(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}
}
