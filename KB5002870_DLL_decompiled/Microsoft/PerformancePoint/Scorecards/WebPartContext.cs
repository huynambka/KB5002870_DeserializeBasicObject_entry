using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class WebPartContext
{
	private IList<BIData> _filterSelections;

	private IList<BIData> _legacyFilterSelections;

	private List<string> _inUseProviderParameterNames;

	private DictionaryWrapper<string, List<string>> _providerParameterSelections;

	private DictionaryWrapper<string, string> _clientViewState;

	public DictionaryWrapper<string, string> ClientViewState
	{
		get
		{
			if (_clientViewState == null)
			{
				_clientViewState = new DictionaryWrapper<string, string>();
			}
			return _clientViewState;
		}
		set
		{
			_clientViewState = value;
		}
	}

	public IList<BIData> FilterSelections
	{
		get
		{
			if (_filterSelections == null)
			{
				_filterSelections = new List<BIData>();
			}
			return _filterSelections;
		}
	}

	public IList<BIData> LegacyFilterSelections
	{
		get
		{
			if (_legacyFilterSelections == null)
			{
				_legacyFilterSelections = new List<BIData>();
			}
			return _legacyFilterSelections;
		}
	}

	public List<string> InUseProviderParameterNames
	{
		get
		{
			return _inUseProviderParameterNames;
		}
		set
		{
			_inUseProviderParameterNames = value;
		}
	}

	public DictionaryWrapper<string, List<string>> ProviderParameterSelections
	{
		get
		{
			if (_providerParameterSelections == null)
			{
				_providerParameterSelections = new DictionaryWrapper<string, List<string>>();
			}
			return _providerParameterSelections;
		}
		set
		{
			_providerParameterSelections = value;
		}
	}

	public WebPartContext()
	{
	}

	public WebPartContext(IList<BIData> legacyFilterSelections, Dictionary<string, string> clientViewState)
	{
		_legacyFilterSelections = legacyFilterSelections;
		_inUseProviderParameterNames = new List<string>();
		_clientViewState = CreateDictionaryWrapper(clientViewState);
	}

	public WebPartContext(IList<BIData> filterSelections, IList<BIData> legacyFilterSelections, List<string> inUseProviderParameterNames, Dictionary<string, List<string>> providerParameterSelections, Dictionary<string, string> clientViewState)
	{
		_filterSelections = filterSelections;
		_legacyFilterSelections = legacyFilterSelections;
		_inUseProviderParameterNames = inUseProviderParameterNames;
		_providerParameterSelections = CreateDictionaryWrapper(providerParameterSelections);
		_clientViewState = CreateDictionaryWrapper(clientViewState);
	}

	private static DictionaryWrapper<K, V> CreateDictionaryWrapper<K, V>(Dictionary<K, V> dictionary)
	{
		if (dictionary == null)
		{
			return null;
		}
		DictionaryWrapper<K, V> val = new DictionaryWrapper<K, V>();
		foreach (KeyValuePair<K, V> item in dictionary)
		{
			val[item.Key] = item.Value;
		}
		return val;
	}
}
