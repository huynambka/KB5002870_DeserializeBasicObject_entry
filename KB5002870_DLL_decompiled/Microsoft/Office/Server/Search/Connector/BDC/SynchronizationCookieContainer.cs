using System;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

public class SynchronizationCookieContainer
{
	private Dictionary<string, SynchronizationCookie> syncCookieMap;

	public SynchronizationCookie[] Cookies
	{
		get
		{
			List<SynchronizationCookie> list = new List<SynchronizationCookie>();
			foreach (KeyValuePair<string, SynchronizationCookie> item in syncCookieMap)
			{
				list.Add(item.Value);
			}
			return list.ToArray();
		}
		set
		{
			syncCookieMap.Clear();
			if (value != null)
			{
				foreach (SynchronizationCookie synchronizationCookie in value)
				{
					syncCookieMap[synchronizationCookie.Name] = synchronizationCookie;
				}
			}
		}
	}

	public SynchronizationCookieContainer()
	{
		syncCookieMap = new Dictionary<string, SynchronizationCookie>();
	}

	internal void SetCookiesFromFilters(IFilterCollection filters)
	{
		if (filters == null)
		{
			throw new ArgumentNullException("filters");
		}
		object obj = default(object);
		foreach (IFilter item in (IEnumerable<IFilter>)filters)
		{
			IInputOutputFilter val = (IInputOutputFilter)(object)((item is IInputOutputFilter) ? item : null);
			if (val != null)
			{
				INamedPropertyDictionary properties = ((IMetadataObject)((IFilter)val).FilterDescriptor).GetProperties();
				((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("SynchronizationCookie", ref obj);
				if (obj != null)
				{
					string text = obj.ToString();
					syncCookieMap[text] = new SynchronizationCookie(text, ((IOutputFilter)val).Value);
				}
			}
		}
	}

	internal void SetFiltersFromCookie(IFilterCollection filters)
	{
		if (filters == null)
		{
			throw new ArgumentNullException("filters");
		}
		object obj = default(object);
		foreach (IFilter item in (IEnumerable<IFilter>)filters)
		{
			IInputOutputFilter val = (IInputOutputFilter)(object)((item is IInputOutputFilter) ? item : null);
			if (val != null)
			{
				INamedPropertyDictionary properties = ((IMetadataObject)((IFilter)val).FilterDescriptor).GetProperties();
				((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("SynchronizationCookie", ref obj);
				if (obj != null && syncCookieMap.ContainsKey(obj.ToString()))
				{
					((IUserInputFilter)val)[0] = syncCookieMap[obj.ToString()].Value;
				}
			}
		}
	}
}
