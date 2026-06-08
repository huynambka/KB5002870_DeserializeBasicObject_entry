using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;

namespace Cobalt.BlobStorage;

public class StoreMap : ICobaltSerializable, IDiagnosticDumpable
{
	public class Builder
	{
		private readonly HashSet<ulong> _blobs;

		public Builder(StoreMap previous)
		{
			_blobs = new HashSet<ulong>(previous.Blobs);
		}

		public void AddBlobAdded(ulong hostBlobId)
		{
			_blobs.Add(hostBlobId);
		}

		public void AddBlobDeleted(ulong hostBlobId)
		{
			_blobs.Remove(hostBlobId);
		}

		public StoreMap Finish()
		{
			return new StoreMap(_blobs.ToArray());
		}
	}

	public static StoreMap Empty = new StoreMap(new ulong[0]);

	public IList<ulong> Blobs { get; private set; }

	public FormattedString DiagnosticDumpName => "Store Map";

	private StoreMap(IList<ulong> blobs)
	{
		Blobs = blobs;
	}

	public static StoreMap Deserialize(SerializationReader reader)
	{
		return new StoreMap(StoreMapSerializationElement.Deserialize(reader));
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new StoreMapSerializationElement
		{
			HostBlobIds = Blobs.ToList()
		}, idOfRootElement);
	}

	private StoreMap(StoreMapSerializationElement element)
	{
		if (element.HostBlobIds == null)
		{
			throw new ErrorExceptionTag(35129364u, ErrorValue.InvalidSerialization);
		}
		Blobs = element.HostBlobIds.ToList();
	}

	public object ToDiagnosticDump()
	{
		return Blobs.Select((ulong id) => $"Id={id}").ToArray();
	}
}
