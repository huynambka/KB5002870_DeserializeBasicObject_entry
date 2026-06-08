using Cobalt.PerformanceTracing;

namespace Cobalt.Base.IO;

public sealed class MonitoredBytes : Bytes
{
	private readonly Bytes _bytes;

	private readonly ComponentId _id;

	public override bool CanRead => _bytes.CanRead;

	public override bool CanWrite => _bytes.CanRead;

	public override long Length => _bytes.Length;

	public static Bytes Create(Bytes bytes, ComponentId id)
	{
		if (!ThreadTracer.IsTracingEnabledForComponent(id))
		{
			return bytes;
		}
		return new MonitoredBytes(bytes, id);
	}

	public MonitoredBytes(Bytes bytes, ComponentId id)
	{
		_bytes = bytes;
		_id = id;
	}

	public override void Flush()
	{
		using (ComponentTracer.Create(_id, "Flush", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1119))
		{
			_bytes.Flush();
		}
	}

	public override void SetLength(long value)
	{
		using (ComponentTracer.Create(_id, "SetLength", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1127))
		{
			_bytes.SetLength(value);
		}
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		using (ComponentTracer.Create(_id, "Read", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1135))
		{
			return _bytes.Read(rangeToRead, buffer, offset);
		}
	}

	public override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		using (ComponentTracer.Create(_id, "Write", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1143))
		{
			_bytes.Write(rangeToWrite, buffer, offset);
		}
	}

	public override void EnsureConnected()
	{
		using (ComponentTracer.Create(_id, "EnsureConnected", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1169))
		{
			_bytes.EnsureConnected();
		}
	}
}
