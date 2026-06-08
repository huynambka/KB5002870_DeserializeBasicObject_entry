using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.Common.Utils.Collections;

namespace Microsoft.Office.Server.Search.Cmdlet;

public sealed class SearchStatusInfo
{
	private readonly Dictionary<string, string> details = new Dictionary<string, string>();

	private readonly ReadOnlyDictionary<string, string> readOnlyDetails;

	public string Name { get; internal set; }

	public string State { get; internal set; }

	public string Level { get; internal set; }

	public string Message { get; internal set; }

	public ReadOnlyDictionary<string, string> Details => readOnlyDetails;

	internal SearchStatusInfo()
	{
		readOnlyDetails = new ReadOnlyDictionary<string, string>((IDictionary<string, string>)details);
	}

	internal SearchStatusInfo(string name, long value)
		: this(name, value.ToString(CultureInfo.CurrentCulture))
	{
	}

	internal SearchStatusInfo(string name, DateTime value)
		: this(name, value.ToString(CultureInfo.CurrentCulture))
	{
	}

	internal SearchStatusInfo(string name, string status, Dictionary<string, string> details)
		: this()
	{
		Name = name;
		State = status;
		foreach (KeyValuePair<string, string> detail in details)
		{
			AddDetail(detail.Key, detail.Value);
		}
	}

	internal SearchStatusInfo(string name, string status, string description, Dictionary<string, string> details = null)
		: this()
	{
		Name = name;
		State = status;
		Message = description;
		if (details == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> detail in details)
		{
			AddDetail(detail.Key, detail.Value);
		}
	}

	internal SearchStatusInfo(string name, string message)
		: this()
	{
		Name = name;
		Message = message;
	}

	internal void AddDetail(string key, string value)
	{
		details[key] = value;
	}
}
