using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy;

[Guid("9D207585-B744-4df9-8719-FBEE3AA60B0D")]
internal class PersistedInstalledLCIDs : SPPersistedObject
{
	[Persisted]
	private List<int> lcids;

	internal List<int> Lcids
	{
		get
		{
			return lcids;
		}
		set
		{
			lcids = value;
		}
	}

	public PersistedInstalledLCIDs()
	{
	}

	internal PersistedInstalledLCIDs(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}
}
