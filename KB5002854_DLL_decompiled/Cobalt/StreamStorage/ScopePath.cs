using System;
using System.Collections.Immutable;
using Cobalt.Base.IO;

namespace Cobalt.StreamStorage;

public class ScopePath : Path, IEquatable<ScopePath>
{
	private enum ScopeKind
	{
		Root,
		Content,
		Preview,
		DurableMetadata
	}

	private readonly ScopeKind _scopeKind;

	public static readonly ScopePath Root = new ScopePath("/");

	public static readonly ScopePath Content = new ScopePath("/content/");

	public static readonly ScopePath Preview = new ScopePath("/preview/");

	public static readonly ScopePath DurableMetadata = new ScopePath("/durableMetadata/");

	public static readonly ImmutableList<ScopePath> AllScopes = ImmutableList.Create<ScopePath>(new ScopePath[3] { Content, Preview, DurableMetadata });

	public override FilePartitionId PartitionId => _scopeKind switch
	{
		ScopeKind.Content => FilePartitionId.Content, 
		ScopeKind.Preview => FilePartitionId.Preview, 
		ScopeKind.DurableMetadata => FilePartitionId.DurableMetadata, 
		_ => throw new InvalidOperationException(), 
	};

	public ScopePath(string scope)
	{
		if (!scope.StartsWith("/") || !scope.EndsWith("/"))
		{
			throw new ErrorExceptionTag(23660565u, ErrorValue.InvalidStreamPath);
		}
		scope = scope.TrimStart('/');
		if (scope.Length == 0)
		{
			_scopeKind = ScopeKind.Root;
			return;
		}
		if (scope.Equals("content/", StringComparison.OrdinalIgnoreCase))
		{
			_scopeKind = ScopeKind.Content;
			return;
		}
		if (scope.Equals("preview/", StringComparison.OrdinalIgnoreCase))
		{
			_scopeKind = ScopeKind.Preview;
			return;
		}
		if (scope.Equals("durableMetadata/", StringComparison.OrdinalIgnoreCase))
		{
			_scopeKind = ScopeKind.DurableMetadata;
			return;
		}
		throw new ErrorExceptionTag(23660566u, ErrorValue.UnknownStreamPathOrScope);
	}

	internal ScopePath(FilePartitionId filePartitionId)
	{
		if (filePartitionId == FilePartitionId.Content)
		{
			_scopeKind = ScopeKind.Content;
			return;
		}
		if (filePartitionId == FilePartitionId.Preview)
		{
			_scopeKind = ScopeKind.Preview;
			return;
		}
		if (filePartitionId == FilePartitionId.DurableMetadata)
		{
			_scopeKind = ScopeKind.DurableMetadata;
			return;
		}
		throw new ArgumentOutOfRangeException();
	}

	public override int GetHashCode()
	{
		if (_scopeKind != ScopeKind.Root)
		{
			return PartitionId.GetHashCode();
		}
		return 1;
	}

	public override bool Equals(object other)
	{
		if (other == null)
		{
			return false;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		return Equals((ScopePath)other);
	}

	public bool Equals(ScopePath other)
	{
		if (other == null)
		{
			return false;
		}
		return _scopeKind == other._scopeKind;
	}

	public static bool operator ==(ScopePath compare1, ScopePath compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return true;
		}
		if (object.ReferenceEquals(compare1, null))
		{
			return false;
		}
		return compare1.Equals(compare2);
	}

	public static bool operator !=(ScopePath compare1, ScopePath compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return false;
		}
		if (object.ReferenceEquals(compare1, null))
		{
			return true;
		}
		return !compare1.Equals(compare2);
	}

	public override string ToString()
	{
		return _scopeKind switch
		{
			ScopeKind.Root => "/", 
			ScopeKind.Content => "/content/", 
			ScopeKind.Preview => "/preview/", 
			ScopeKind.DurableMetadata => "/durableMetadata/", 
			_ => throw new MissingCodeException(), 
		};
	}

	public override object Clone()
	{
		return this;
	}

	public new static ScopePath ReadFromBinary(CobaltBinaryReader reader)
	{
		Path path = Path.ReadFromBinary(reader);
		if (path == null)
		{
			return null;
		}
		ScopePath scopePath = path as ScopePath;
		if (scopePath == null)
		{
			throw new ErrorExceptionTag(23660567u, ErrorValue.InvalidSerialization);
		}
		return scopePath;
	}
}
