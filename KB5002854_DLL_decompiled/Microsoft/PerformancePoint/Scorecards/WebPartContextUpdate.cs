using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class WebPartContextUpdate
{
	private readonly IList<BIData> _legacyFilterSelections;

	private DictionaryWrapper<string, string> _clientViewStateWrapper;

	public IList<BIData> LegacyFilterSelections => _legacyFilterSelections;

	public DictionaryWrapper<string, string> ClientViewStateWrapper
	{
		get
		{
			return _clientViewStateWrapper;
		}
		set
		{
			_clientViewStateWrapper = value;
		}
	}

	[XmlIgnore]
	public Dictionary<string, string> ClientViewState
	{
		get
		{
			if (_clientViewStateWrapper == null)
			{
				return null;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string key in _clientViewStateWrapper.Keys)
			{
				dictionary.Add(key, _clientViewStateWrapper[key]);
			}
			return dictionary;
		}
	}

	public WebPartContextUpdate()
	{
	}

	public WebPartContextUpdate(WebPartContext webPartContext, DictionaryWrapper<string, string> clientViewStateWrapper)
	{
		_legacyFilterSelections = webPartContext.LegacyFilterSelections;
		_clientViewStateWrapper = clientViewStateWrapper;
	}
}
