using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingCultureCollection : ICollection<DataModelingCulture>, IEnumerable<DataModelingCulture>, IEnumerable, IDisposable
{
	private bool _disposed;

	private DataModelingSandbox _sandbox;

	protected List<DataModelingCulture> _cultureList;

	public IList<string> ExistingCultures => _cultureList.Select((DataModelingCulture x) => x.CultureName).ToList();

	public DataModelingCulture this[string name] => _cultureList.FirstOrDefault((DataModelingCulture x) => x.CultureName == name.ToLower());

	int ICollection<DataModelingCulture>.Count => _cultureList.Count();

	public bool IsReadOnly => false;

	protected DataModelingCultureCollection(DataModelingSandbox sandbox)
	{
		_sandbox = sandbox;
		_cultureList = new List<DataModelingCulture>();
	}

	internal static DataModelingCultureCollection CreateInstance(DataModelingSandbox sandbox)
	{
		if (sandbox.IsTabularMetadata)
		{
			return new DataModelingCultureCollectionTabular(sandbox);
		}
		return null;
	}

	public abstract void RemoveTranslations(DataModelingTable table);

	public abstract void RemoveTranslations(string cultureName);

	public abstract string ImportTranslations(string fileContents, bool overwriteExistingCultures, bool ignoreInvalidObjects, bool logResults, bool saveBackup);

	public abstract void ExportTranslations(IList<string> cultureNames, FileInfo exportFilePath);

	public abstract void Refresh();

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_sandbox = null;
			_disposed = true;
		}
	}

	void ICollection<DataModelingCulture>.Add(DataModelingCulture item)
	{
		_cultureList.Add(item);
	}

	void ICollection<DataModelingCulture>.Clear()
	{
		_cultureList.Clear();
	}

	bool ICollection<DataModelingCulture>.Contains(DataModelingCulture item)
	{
		return _cultureList.Contains(item);
	}

	bool ICollection<DataModelingCulture>.Remove(DataModelingCulture item)
	{
		return _cultureList.Remove(item);
	}

	IEnumerator<DataModelingCulture> IEnumerable<DataModelingCulture>.GetEnumerator()
	{
		return _cultureList.GetEnumerator();
	}

	public void CopyTo(DataModelingCulture[] array, int arrayIndex)
	{
		foreach (DataModelingCulture culture in _cultureList)
		{
			array[arrayIndex++] = culture;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _cultureList.GetEnumerator();
	}
}
