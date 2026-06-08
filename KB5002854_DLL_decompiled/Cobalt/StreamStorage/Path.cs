using System;
using System.Collections.Generic;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;

namespace Cobalt.StreamStorage;

public abstract class Path : IBinaryPrimitive, ICloneable
{
	public abstract FilePartitionId PartitionId { get; }

	public bool IsUnder(Path parent)
	{
		string text = ToString();
		string value = parent.ToString();
		if (text.StartsWith(value))
		{
			return !text.Equals(value, StringComparison.InvariantCultureIgnoreCase);
		}
		return false;
	}

	public bool IsUnderOrEqual(Path other)
	{
		string text = ToString();
		string value = other.ToString();
		if (!text.Equals(value, StringComparison.OrdinalIgnoreCase))
		{
			if (text.StartsWith(value))
			{
				return !text.Equals(value, StringComparison.InvariantCultureIgnoreCase);
			}
			return false;
		}
		return true;
	}

	public abstract object Clone();

	public static Path ReadFromBinary(CobaltBinaryReader reader)
	{
		string text = StringBinarySerializer.ReadFromBinary(reader);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return Create(text);
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, Path value)
	{
		StringBinarySerializer.WriteToBinary(writer, (value != null) ? value.ToString() : "");
	}

	public static ulong GetBinarySerializedSize(Path value)
	{
		return StringBinarySerializer.GetBinarySerializedSize((value != null) ? value.ToString() : "");
	}

	public static Path Create(string path)
	{
		if (path.EndsWith("/"))
		{
			return new ScopePath(path);
		}
		return new StreamPath(path);
	}

	public static IDictionary<ScopePath, ISet<Path>> SortByScope(IEnumerable<Path> paths)
	{
		return SortByScope(paths, (Path x) => x);
	}

	public static IDictionary<ScopePath, ISet<T>> SortByScope<T>(IEnumerable<T> objs, Func<T, Path> pathSelector)
	{
		Dictionary<ScopePath, ISet<T>> dictionary = new Dictionary<ScopePath, ISet<T>>();
		foreach (T obj in objs)
		{
			Path path = pathSelector(obj);
			ScopePath scopePath = path as ScopePath;
			StreamPath streamPath = path as StreamPath;
			if (scopePath != null)
			{
				((IDictionary<ScopePath, ISet<T>>)dictionary).GetAddIfNot(scopePath, (Func<ISet<T>>)(() => new HashSet<T>())).Add(obj);
				continue;
			}
			if (streamPath != null)
			{
				((IDictionary<ScopePath, ISet<T>>)dictionary).GetAddIfNot(streamPath.Scope, (Func<ISet<T>>)(() => new HashSet<T>())).Add(obj);
				continue;
			}
			throw new MissingCodeException();
		}
		return dictionary;
	}
}
