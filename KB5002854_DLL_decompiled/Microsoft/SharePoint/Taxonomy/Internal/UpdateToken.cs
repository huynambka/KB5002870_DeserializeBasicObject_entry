using System;
using System.Globalization;
using System.Threading;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal struct UpdateToken : IEquatable<UpdateToken>
{
	private const long EmptyId = 0L;

	private long id;

	private static long nextId = 4096L;

	public static readonly UpdateToken Empty = default(UpdateToken);

	public bool IsEmpty => id == 0;

	public static UpdateToken CreateUnique()
	{
		long num = Interlocked.Increment(ref nextId);
		if (num == 0)
		{
			num = Interlocked.Increment(ref nextId);
		}
		return new UpdateToken(num);
	}

	private UpdateToken(long id)
	{
		this.id = id;
	}

	public override int GetHashCode()
	{
		return id.GetHashCode();
	}

	public override string ToString()
	{
		string text = (IsEmpty ? "(empty)" : ((int)id).ToString("x", CultureInfo.InvariantCulture));
		return "token:" + text;
	}

	public override bool Equals(object obj)
	{
		if (obj is UpdateToken)
		{
			return (UpdateToken)obj == this;
		}
		return base.Equals(obj);
	}

	public bool Equals(UpdateToken other)
	{
		return other == this;
	}

	public static bool operator ==(UpdateToken x, UpdateToken y)
	{
		return x.id == y.id;
	}

	public static bool operator !=(UpdateToken x, UpdateToken y)
	{
		return x.id != y.id;
	}
}
