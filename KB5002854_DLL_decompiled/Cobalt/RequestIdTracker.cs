using System;
using System.Collections;
using System.Collections.Generic;

namespace Cobalt;

public class RequestIdTracker : IEnumerable<Request>, IEnumerable
{
	private uint _nextId = 1u;

	private readonly Dictionary<uint, Dictionary<uint, Request>> _groupToDictionary = new Dictionary<uint, Dictionary<uint, Request>>();

	private readonly Dictionary<Request, uint> _objectToId = new Dictionary<Request, uint>();

	private readonly Dictionary<Request, uint> _objectToGroup = new Dictionary<Request, uint>();

	public uint NewId()
	{
		return checked(_nextId++);
	}

	public uint MapRequestToId(Request request, uint id)
	{
		return MapRequestToId(request, 0u, id);
	}

	public uint MapRequestToId(Request request, uint groupId, uint id)
	{
		if (!_groupToDictionary.ContainsKey(groupId))
		{
			_groupToDictionary.Add(groupId, new Dictionary<uint, Request>());
		}
		if (_groupToDictionary[groupId].ContainsKey(id))
		{
			throw new InvalidProgramException("ID cannot already exist in dictionary");
		}
		_groupToDictionary[groupId].Add(id, request);
		_objectToId.Add(request, id);
		_objectToGroup.Add(request, groupId);
		return id;
	}

	public Request GetRequest(uint id, bool okIfNotFound)
	{
		return GetRequest(0u, id, okIfNotFound);
	}

	public Request GetRequest(uint groupId, uint id, bool okIfNotFound)
	{
		if (!_groupToDictionary.TryGetValue(groupId, out var value) || !value.TryGetValue(id, out var value2))
		{
			if (!okIfNotFound)
			{
				throw new ErrorExceptionTag(18994143u, ErrorValue.BadToken);
			}
			return null;
		}
		return value2;
	}

	public uint GetIdForRequest(Request obj)
	{
		if (!_objectToId.TryGetValue(obj, out var value))
		{
			throw new ArgumentException("Object not found in id tracker");
		}
		return value;
	}

	public uint GetGroupForRequest(Request obj)
	{
		if (!_objectToGroup.TryGetValue(obj, out var value))
		{
			throw new ArgumentException("Object not found in id tracker");
		}
		return value;
	}

	public bool TryGetGroupForRequest(Request obj, out uint groupId)
	{
		return _objectToGroup.TryGetValue(obj, out groupId);
	}

	public bool Contains(Request obj)
	{
		return _objectToId.ContainsKey(obj);
	}

	public IEnumerator<Request> GetEnumerator()
	{
		return _objectToId.Keys.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
