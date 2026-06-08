using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

internal class LocalizedNameEnumerator : MarshalByRefObject, IEnumerator<KeyValuePair<int, string>>, IDisposable, IEnumerator
{
	private IEnumerator dictionaryEntryEnumerator;

	public KeyValuePair<int, string> Current
	{
		get
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)dictionaryEntryEnumerator.Current;
			return new KeyValuePair<int, string>((int)dictionaryEntry.Key, (string)dictionaryEntry.Value);
		}
	}

	object IEnumerator.Current
	{
		get
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)dictionaryEntryEnumerator.Current;
			return new KeyValuePair<int, string>((int)dictionaryEntry.Key, (string)dictionaryEntry.Value);
		}
	}

	internal LocalizedNameEnumerator(IEnumerator dictionaryEntryEnumerator)
	{
		this.dictionaryEntryEnumerator = dictionaryEntryEnumerator;
	}

	public void Dispose()
	{
	}

	public bool MoveNext()
	{
		return dictionaryEntryEnumerator.MoveNext();
	}

	public void Reset()
	{
		dictionaryEntryEnumerator.Reset();
	}
}
