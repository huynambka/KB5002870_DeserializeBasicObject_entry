using System;
using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime.PartToPartScript;

internal sealed class PartToPartScript
{
	private List<IPartToPartScriptEntry> _entries = new List<IPartToPartScriptEntry>();

	internal PartToPartScript()
	{
	}

	internal void Execute(Document document)
	{
		foreach (IPartToPartScriptEntry entry in _entries)
		{
			entry.Execute(document);
		}
	}

	internal bool TryExecute(Document document, out List<Exception> exceptions)
	{
		exceptions = null;
		foreach (IPartToPartScriptEntry entry in _entries)
		{
			if (!entry.TryExecute(document, out var exception))
			{
				if (exceptions == null)
				{
					exceptions = new List<Exception>();
				}
				exceptions.Add(exception);
			}
		}
		return exceptions == null;
	}

	internal void Add(IPartToPartScriptEntry entry)
	{
		_entries.Add(entry);
	}
}
