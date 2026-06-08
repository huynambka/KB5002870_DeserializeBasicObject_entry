using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Spatial;

internal sealed class GeoJsonObjectWriter : GeoJsonWriterBase
{
	private readonly Stack<object> containers = new Stack<object>();

	private string currentPropertyName;

	private object lastCompletedObject;

	internal IDictionary<string, object> JsonObject => lastCompletedObject as IDictionary<string, object>;

	private bool IsArray => containers.Peek() is IList;

	protected override void StartObjectScope()
	{
		object obj = new Dictionary<string, object>(StringComparer.Ordinal);
		if (containers.Count > 0)
		{
			AddToScope(obj);
		}
		containers.Push(obj);
	}

	protected override void StartArrayScope()
	{
		object obj = new List<object>();
		AddToScope(obj);
		containers.Push(obj);
	}

	protected override void AddPropertyName(string name)
	{
		currentPropertyName = name;
	}

	protected override void AddValue(string value)
	{
		AddToScope(value);
	}

	protected override void AddValue(double value)
	{
		AddToScope(value);
	}

	protected override void EndArrayScope()
	{
		containers.Pop();
	}

	protected override void EndObjectScope()
	{
		object obj = containers.Pop();
		if (containers.Count == 0)
		{
			lastCompletedObject = obj;
		}
	}

	private void AddToScope(object jsonObject)
	{
		if (IsArray)
		{
			AsList().Add(jsonObject);
			return;
		}
		string andClearCurrentPropertyName = GetAndClearCurrentPropertyName();
		AsDictionary().Add(andClearCurrentPropertyName, jsonObject);
	}

	private string GetAndClearCurrentPropertyName()
	{
		string result = currentPropertyName;
		currentPropertyName = null;
		return result;
	}

	private IList AsList()
	{
		return containers.Peek() as IList;
	}

	private IDictionary<string, object> AsDictionary()
	{
		return containers.Peek() as IDictionary<string, object>;
	}
}
