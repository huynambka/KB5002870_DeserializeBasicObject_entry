using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Server.Search.Query;

internal class ImportMap
{
	private Dictionary<Guid, ImportMapRecord> _mapOriginal;

	private Dictionary<Guid, ImportMapRecord> _mapImported;

	public int Count => _mapImported.Count;

	public List<ImportMapRecord> Records => _mapImported.Values.ToList();

	public ImportMap()
	{
		_mapOriginal = new Dictionary<Guid, ImportMapRecord>();
		_mapImported = new Dictionary<Guid, ImportMapRecord>();
	}

	public void Add(ImportMapRecord record)
	{
		_mapOriginal.Add(record.OriginalId, record);
		_mapImported.Add(record.ImportedId, record);
	}

	public ImportMapRecord GetOriginal(Guid originalId)
	{
		if (!_mapOriginal.TryGetValue(originalId, out var value))
		{
			return null;
		}
		return value;
	}

	public ImportMapRecord GetImported(Guid importedId)
	{
		if (!_mapImported.TryGetValue(importedId, out var value))
		{
			return null;
		}
		return value;
	}
}
