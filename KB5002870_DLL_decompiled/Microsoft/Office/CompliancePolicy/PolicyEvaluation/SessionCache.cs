using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class SessionCache
{
	private const int InitializeSize = 5;

	private readonly Dictionary<Guid, long> longCache = new Dictionary<Guid, long>(5);

	private readonly Dictionary<Guid, string> stringCache = new Dictionary<Guid, string>(5);

	private readonly Dictionary<Guid, bool> boolCache = new Dictionary<Guid, bool>(5);

	private readonly Dictionary<Guid, object> objectCache = new Dictionary<Guid, object>(5);

	public void AddValue(Guid key, long value)
	{
		longCache[key] = value;
	}

	public bool TryGetLongValue(Guid key, out long value)
	{
		return longCache.TryGetValue(key, out value);
	}

	public void AddValue(Guid key, string value)
	{
		stringCache[key] = value;
	}

	public bool TryGetStringValue(Guid key, out string value)
	{
		return stringCache.TryGetValue(key, out value);
	}

	public void AddValue(Guid key, bool value)
	{
		boolCache[key] = value;
	}

	public bool TryGetBoolValue(Guid key, out bool value)
	{
		return boolCache.TryGetValue(key, out value);
	}

	public void AddValue(Guid key, object value)
	{
		objectCache[key] = value;
	}

	public bool TryGetObjectValue(Guid key, out object value)
	{
		return objectCache.TryGetValue(key, out value);
	}

	public void Clear()
	{
		longCache.Clear();
		stringCache.Clear();
		boolCache.Clear();
		objectCache.Clear();
	}
}
