using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

[Guid("47e9abba-3198-40e5-9fcd-aa4afd5345b7")]
internal class PersistedChangeToken : SPPersistedObject
{
	[Persisted]
	private string changeToken;

	internal string ChangeToken
	{
		get
		{
			return changeToken;
		}
		set
		{
			changeToken = value;
		}
	}

	public PersistedChangeToken()
	{
	}

	internal PersistedChangeToken(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}
}
