using System;
using System.Text;
using System.Text.RegularExpressions;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamStorage;

public class StreamPath : Path, IEquatable<StreamPath>
{
	private static class MediaServicesStreamPathMappings
	{
		private const int MaxStreamNameLength = 11;

		private const int StreamSegmentStartingIndexInGuid = 12;

		private const string DefaultDocVizStreamName = "0";

		private const byte StreamGuidPrefix = byte.MaxValue;

		private const string ItemStream_OriginalContentName = "content";

		private static readonly Regex ItemStreamIdentifierPattern = new Regex("^((?<streamName>content)|(content)_(?<partition>preview)_(?<streamName>[A-Za-z0-9][A-Za-z0-9\\-]{0,10})\\.(?<segment>\\d{1,6})\\.(?<index>\\d{1,5}))$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

		public static bool GetExtendedGuidFromStreamName(string fullName, out ArrayGuid streamGuid, out uint streamIndex)
		{
			streamGuid = ArrayGuid.Empty;
			streamIndex = 0u;
			Match match = ItemStreamIdentifierPattern.Match(fullName);
			if (match.Success)
			{
				string value = match.Groups["streamName"].Value;
				if (value.Equals("content", StringComparison.OrdinalIgnoreCase))
				{
					streamGuid = ArrayGuid.Empty;
					streamIndex = 0u;
					return true;
				}
				int segment = int.Parse(match.Groups["segment"].Value);
				streamIndex = uint.Parse(match.Groups["index"].Value);
				if (TransformStringToGuid(value, segment, out streamGuid))
				{
					return true;
				}
			}
			Log.WriteTag(23660564u, ComponentId.StreamStorage, Log.Level.Error, "Parsing stream name failed unexpectedly [name={0}]", fullName);
			return false;
		}

		private static bool TransformStringToGuid(string name, int segment, out ArrayGuid guid)
		{
			guid = ArrayGuid.Empty;
			if (name.Equals("0", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			byte[] array = guid.ToByteArrayCopy();
			byte[] bytes = Encoding.ASCII.GetBytes(name);
			if (bytes.Length > 11)
			{
				return false;
			}
			array[0] = byte.MaxValue;
			Buffer.BlockCopy(bytes, 0, array, 1, bytes.Length);
			byte[] bytes2 = BitConverter.GetBytes(segment);
			Buffer.BlockCopy(bytes2, 0, array, 12, bytes2.Length);
			guid = new ArrayGuid(array);
			return true;
		}
	}

	public static readonly StreamPath Content = new StreamPath("/content/main");

	public ScopePath Scope { get; private set; }

	public BinaryId StreamId { get; private set; }

	public override FilePartitionId PartitionId => Scope.PartitionId;

	public StreamPath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			Scope = ScopePath.Content;
			StreamId = new BinaryId(GenericFda.ContentStreamId);
			return;
		}
		if (!path.StartsWith("/"))
		{
			throw new ErrorExceptionTag(23660558u, ErrorValue.InvalidStreamPath);
		}
		int num = path.LastIndexOf("/", StringComparison.InvariantCultureIgnoreCase);
		if (num < 0)
		{
			throw new CatastrophicBugException();
		}
		checked
		{
			string scope = path.Substring(0, num + 1);
			string text = path.Substring(num + 1, path.Length - num - 1);
			ScopePath scopePath = new ScopePath(scope);
			if (string.IsNullOrEmpty(text))
			{
				throw new ErrorExceptionTag(23660559u, ErrorValue.InvalidStreamPath);
			}
			if (scopePath == ScopePath.Content)
			{
				ExtendedGuid extendedGuid;
				if (text.Equals("main", StringComparison.OrdinalIgnoreCase))
				{
					StreamId = new BinaryId(GenericFda.ContentStreamId);
				}
				else if (ExtendedGuid.TryParse(text, out extendedGuid))
				{
					StreamId = new BinaryId(extendedGuid);
				}
				else
				{
					StreamId = new BinaryId(text, Encoding.UTF8);
				}
			}
			else
			{
				if (!(scopePath == ScopePath.Preview) && !(scopePath == ScopePath.DurableMetadata))
				{
					throw new ErrorExceptionTag(23660562u, ErrorValue.UnknownStreamPathOrScope);
				}
				ArrayGuid streamGuid;
				uint streamIndex;
				if (ExtendedGuid.TryParse(text, out var extendedGuid2))
				{
					StreamId = new BinaryId(extendedGuid2);
				}
				else if (MediaServicesStreamPathMappings.GetExtendedGuidFromStreamName(text, out streamGuid, out streamIndex))
				{
					StreamId = new BinaryId(new ExtendedGuid(streamGuid, streamIndex));
				}
				else
				{
					StreamId = new BinaryId(text, Encoding.UTF8);
				}
			}
			Scope = scopePath;
		}
	}

	internal StreamPath(FilePartitionId partitionId, ExtendedGuid streamId)
	{
		if (partitionId == FilePartitionId.Content)
		{
			Scope = ScopePath.Content;
			StreamId = new BinaryId(streamId.IsNil ? GenericFda.ContentStreamId : streamId);
			return;
		}
		if (partitionId == FilePartitionId.Preview)
		{
			Scope = ScopePath.Preview;
			StreamId = new BinaryId(streamId);
			return;
		}
		if (partitionId == FilePartitionId.DurableMetadata)
		{
			Scope = ScopePath.DurableMetadata;
			StreamId = new BinaryId(streamId);
			return;
		}
		throw new ArgumentException();
	}

	internal StreamPath(FilePartitionId partitionId, BinaryId streamId)
	{
		if (partitionId == FilePartitionId.Content)
		{
			Scope = ScopePath.Content;
			StreamId = streamId;
			return;
		}
		if (partitionId == FilePartitionId.Preview)
		{
			Scope = ScopePath.Preview;
			StreamId = streamId;
			return;
		}
		if (partitionId == FilePartitionId.DurableMetadata)
		{
			Scope = ScopePath.DurableMetadata;
			StreamId = streamId;
			return;
		}
		throw new ArgumentException();
	}

	public static StreamPath TryCreate(string path)
	{
		try
		{
			return new StreamPath(path);
		}
		catch (ErrorException)
		{
			return null;
		}
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(Scope.GetHashCode(), StreamId.GetHashCode());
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
		return Equals((StreamPath)other);
	}

	public bool Equals(StreamPath other)
	{
		if (other == null)
		{
			return false;
		}
		if (Scope == other.Scope)
		{
			return StreamId == other.StreamId;
		}
		return false;
	}

	public static bool operator ==(StreamPath compare1, StreamPath compare2)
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

	public static bool operator !=(StreamPath compare1, StreamPath compare2)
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
		if (Scope == ScopePath.Content)
		{
			if (StreamId.IsExtendedGuid)
			{
				if (StreamId.AsExtendedGuid == GenericFda.ContentStreamId)
				{
					return "/content/main";
				}
				return $"/content/{StreamId.AsExtendedGuid}";
			}
			return $"/content/{StreamId.GetAsText(Encoding.UTF8)}";
		}
		if (Scope == ScopePath.Preview && !StreamId.IsNil)
		{
			if (StreamId.IsExtendedGuid)
			{
				return $"/preview/{StreamId.AsExtendedGuid}";
			}
			return $"/preview/{StreamId.GetAsText(Encoding.UTF8)}";
		}
		if (Scope == ScopePath.DurableMetadata && !StreamId.IsNil)
		{
			if (StreamId.IsExtendedGuid)
			{
				return $"/durableMetadata/{StreamId.AsExtendedGuid}";
			}
			return $"/durableMetadata/{StreamId.GetAsText(Encoding.UTF8)}";
		}
		return "/unknown";
	}

	public override object Clone()
	{
		return this;
	}

	public new static StreamPath ReadFromBinary(CobaltBinaryReader reader)
	{
		Path path = Path.ReadFromBinary(reader);
		if (path == null)
		{
			return null;
		}
		StreamPath streamPath = path as StreamPath;
		if (streamPath == null)
		{
			throw new ErrorExceptionTag(23660563u, ErrorValue.InvalidSerialization);
		}
		return streamPath;
	}

	public static StreamPath GetContentStream(ExtendedGuid streamId)
	{
		if (streamId == GenericFda.ContentStreamId)
		{
			return Content;
		}
		return new StreamPath($"/content/{streamId}");
	}

	public static StreamPath GetPreviewStream(ExtendedGuid streamId)
	{
		return new StreamPath($"/preview/{streamId}");
	}

	public static StreamPath GetPreviewStream(BinaryId streamId)
	{
		if (streamId.IsExtendedGuid)
		{
			return new StreamPath($"/preview/{streamId}");
		}
		return new StreamPath($"/preview/{streamId.GetAsText(Encoding.UTF8)}");
	}

	public static StreamPath GetDurableMetadataStream(ExtendedGuid streamId)
	{
		return new StreamPath($"/durableMetadata/{streamId}");
	}

	public static StreamPath GetDurableMetadataStream(BinaryId streamId)
	{
		if (streamId.IsExtendedGuid)
		{
			return new StreamPath($"/durableMetadata/{streamId}");
		}
		return new StreamPath($"/durableMetadata/{streamId.GetAsText(Encoding.UTF8)}");
	}
}
