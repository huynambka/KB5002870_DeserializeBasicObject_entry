using System;
using Cobalt.Base.Collections;

namespace Cobalt;

public class DateTimeNowOverride : PushToCallContext<DateTimeNowOverride>
{
	private readonly DateTime _utcNowOverride;

	public static DateTime UtcNow
	{
		get
		{
			if (PushToCallContext<DateTimeNowOverride>.CurrentInstance == null)
			{
				return DateTime.UtcNow;
			}
			return PushToCallContext<DateTimeNowOverride>.CurrentInstance._utcNowOverride;
		}
	}

	public static DateTime Now
	{
		get
		{
			if (PushToCallContext<DateTimeNowOverride>.CurrentInstance == null)
			{
				return DateTime.Now;
			}
			return PushToCallContext<DateTimeNowOverride>.CurrentInstance._utcNowOverride.ToLocalTime();
		}
	}

	public DateTimeNowOverride(DateTime nowOverride, DateTimeKind nowKind = DateTimeKind.Utc)
	{
		switch (nowKind)
		{
		case DateTimeKind.Utc:
			_utcNowOverride = nowOverride;
			break;
		case DateTimeKind.Local:
			_utcNowOverride = nowOverride.ToUniversalTime();
			break;
		default:
			throw new ArgumentException("Invalid or unsupported DateTimeKind.", "nowKind");
		}
	}

	public override StackItem<DateTimeNowOverride> Clone(ItemManagedStack<DateTimeNowOverride> stack)
	{
		return new DateTimeNowOverride(stack, this);
	}

	private DateTimeNowOverride(ItemManagedStack<DateTimeNowOverride> stack, DateTimeNowOverride source)
		: base(stack)
	{
		_utcNowOverride = source._utcNowOverride;
	}
}
