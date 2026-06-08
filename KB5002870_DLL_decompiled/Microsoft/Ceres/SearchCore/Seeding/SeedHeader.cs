using System;
using Microsoft.Ceres.SearchCore.Services.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.Seeding;

namespace Microsoft.Ceres.SearchCore.Seeding;

internal class SeedHeader : ISeedHeader, IEquatable<SeedHeader>
{
	public int HeaderVersion { get; private set; }

	public string Source { get; private set; }

	public long ApproximateSize { get; private set; }

	public bool Repartitioning { get; set; }

	public Version IndexVersion { get; private set; }

	public void UpdateHeaderVersion(int newVersion)
	{
		HeaderVersion = Math.Min(HeaderVersion, newVersion);
	}

	private SeedHeader()
	{
	}

	public SeedHeader(string source, long approximateSize, Version indexVersion)
	{
		HeaderVersion = 1;
		Source = source;
		ApproximateSize = approximateSize;
		IndexVersion = indexVersion;
	}

	public SeedHeader(string source, long approximateSize)
		: this(0, source, approximateSize, null)
	{
	}

	public SeedHeader(int targetVersion, string source, long approximateSize, Version indexVersion)
		: this(source, approximateSize, indexVersion)
	{
		UpdateHeaderVersion(targetVersion);
	}

	public static void WriteTo(ISeedHeader header, ITcpChannel channel, bool continued = false)
	{
		if (header.HeaderVersion == 0)
		{
			if (continued)
			{
				SendMessage(channel, SeedMessage.Continue);
			}
			else if (header.Repartitioning)
			{
				SendMessage(channel, SeedMessage.InitiateRepartitionSeeding);
			}
			else
			{
				SendMessage(channel, SeedMessage.Initiate);
			}
			ChannelSerializer.WriteString(channel, header.Source);
			ChannelSerializer.WriteInt64(channel, header.ApproximateSize);
			return;
		}
		if (header.HeaderVersion <= 1)
		{
			SendMessage(channel, continued ? SeedMessage.ContinueVersioned : SeedMessage.InitiateVersioned);
			ChannelSerializer.WriteInt32(channel, header.HeaderVersion);
			ChannelSerializer.WriteString(channel, header.Source);
			ChannelSerializer.WriteInt64(channel, header.ApproximateSize);
			ChannelSerializer.WriteVersion(channel, header.IndexVersion);
			ChannelSerializer.WriteBoolean(channel, header.Repartitioning);
			return;
		}
		throw new NotSupportedException($"Header version {header.HeaderVersion} is larger than the highest supported version {1}");
	}

	private static void SendMessage(ITcpChannel channel, SeedMessage message)
	{
		channel.WriteAndFlush(new byte[1] { (byte)message }, 0, 1);
	}

	public static SeedHeader ReadFrom(SeedMessage originalMessage, ITcpChannel channel)
	{
		SeedHeader seedHeader = new SeedHeader();
		switch (originalMessage)
		{
		case SeedMessage.InitiateRepartitionSeeding:
			seedHeader.Repartitioning = true;
			seedHeader.Source = ChannelSerializer.ReadString(channel);
			seedHeader.ApproximateSize = ChannelSerializer.ReadInt64(channel);
			break;
		case SeedMessage.Initiate:
		case SeedMessage.Continue:
			seedHeader.Source = ChannelSerializer.ReadString(channel);
			seedHeader.ApproximateSize = ChannelSerializer.ReadInt64(channel);
			break;
		case SeedMessage.InitiateVersioned:
		case SeedMessage.ContinueVersioned:
			seedHeader.HeaderVersion = ChannelSerializer.ReadInt32(channel);
			if (seedHeader.HeaderVersion > 1)
			{
				throw new NotSupportedException($"Header version {seedHeader.HeaderVersion} is larger than the highest supported version {1}");
			}
			seedHeader.Source = ChannelSerializer.ReadString(channel);
			seedHeader.ApproximateSize = ChannelSerializer.ReadInt64(channel);
			if (seedHeader.HeaderVersion > 0)
			{
				seedHeader.IndexVersion = ChannelSerializer.ReadVersion(channel);
				seedHeader.Repartitioning = ChannelSerializer.ReadBoolean(channel);
			}
			break;
		default:
			throw new ArgumentException($"SeedMessage {originalMessage} was unexpected at this time");
		}
		return seedHeader;
	}

	public bool Equals(SeedHeader other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (string.Equals(Source, other.Source) && ApproximateSize == other.ApproximateSize && Repartitioning.Equals(other.Repartitioning))
		{
			return object.Equals(IndexVersion, other.IndexVersion);
		}
		return false;
	}

	public override bool Equals(object other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return Equals(other as SeedHeader);
	}

	public override int GetHashCode()
	{
		int num = ((Source != null) ? Source.GetHashCode() : 0);
		num = (num * 397) ^ ApproximateSize.GetHashCode();
		num = (num * 397) ^ Repartitioning.GetHashCode();
		return (num * 397) ^ ((IndexVersion != null) ? IndexVersion.GetHashCode() : 0);
	}

	public override string ToString()
	{
		return $"SeedHeader[HeaderVersion={HeaderVersion},Source={Source},ApproximateSize={ApproximateSize},IndexVersion={IndexVersion},Repartitioning={Repartitioning}]";
	}
}
