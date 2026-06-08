using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class PartialBulkReadException : RuntimeException
{
	private ICollection<Identity> requested;

	private ICollection<Identity> received;

	public IList<Identity> RequestedIdentities => new List<Identity>(requested);

	public IList<Identity> ReceivedIdentities => new List<Identity>(received);

	public PartialBulkReadException()
	{
	}

	public PartialBulkReadException(string message)
		: base(message)
	{
	}

	public PartialBulkReadException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected PartialBulkReadException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		received = new List<Identity>();
		requested = new List<Identity>();
		if (info != null)
		{
			int @int = info.GetInt32("requestCount");
			for (int i = 0; i < @int; i++)
			{
				requested.Add(Identity.Deserialize(info.GetString(string.Format(CultureInfo.InvariantCulture, "inidentity{0}", new object[1] { i }))));
			}
			@int = info.GetInt32("receiveCount");
			for (int j = 0; j < @int; j++)
			{
				received.Add(Identity.Deserialize(info.GetString(string.Format(CultureInfo.InvariantCulture, "outidentity{0}", new object[1] { j }))));
			}
		}
	}

	public PartialBulkReadException(string message, Exception inner, ICollection<Identity> requested, ICollection<Identity> received)
		: base(message, inner)
	{
		this.requested = requested;
		this.received = received;
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221269;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		if (info == null)
		{
			return;
		}
		info.AddValue("requestCount", requested.Count);
		int num = 0;
		foreach (Identity item in requested)
		{
			info.AddValue(string.Format(CultureInfo.InvariantCulture, "inidentity{0}", new object[1] { num }), item.Serialize());
			num++;
		}
		info.AddValue("receiveCount", received.Count);
		num = 0;
		foreach (Identity item2 in received)
		{
			info.AddValue(string.Format(CultureInfo.InvariantCulture, "outidentity{0}", new object[1] { num }), item2.Serialize());
			num++;
		}
	}
}
