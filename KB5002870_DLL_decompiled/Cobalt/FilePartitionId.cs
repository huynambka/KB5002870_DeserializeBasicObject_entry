using System;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

[AutoRandomUsingConstructor]
public struct FilePartitionId : IEquatable<FilePartitionId>, IBinaryPrimitive
{
	public enum Known : uint
	{
		Unknown,
		Content,
		O14EditorsTable,
		CoauthMetadata,
		WordWacConvertedDocument,
		WordWacUpdate,
		Preview,
		DurableMetadata
	}

	public static readonly FilePartitionId Content = new FilePartitionId(ArrayGuid.Empty);

	public static readonly FilePartitionId O14EditorsTable = new FilePartitionId(new ArrayGuid("7808F4DD-2385-49d6-B7CE-37ACA5E43602"));

	public static readonly FilePartitionId CoauthMetadata = new FilePartitionId(new ArrayGuid("383ADC0B-E66E-4438-95E6-E39EF9720122"));

	public static readonly FilePartitionId WordWacConvertedDocument = new FilePartitionId(new ArrayGuid("4EC1EF13-0B47-4707-9376-3F0F10D0228D"));

	public static readonly FilePartitionId WordWacUpdate = new FilePartitionId(new ArrayGuid("BBD4E3C0-21B4-463D-9279-9C5A9406AA8F"));

	public static readonly FilePartitionId Preview = new FilePartitionId(new ArrayGuid("D2C27836-A007-460B-9187-63C9D0B840C0"));

	public static readonly FilePartitionId DurableMetadata = new FilePartitionId(new ArrayGuid("6bf3db55-3570-4fab-9e87-0ddab3d487e9"));

	private readonly ArrayGuid _guidId;

	public ArrayGuid GuidId => _guidId;

	public Known AsKnown
	{
		get
		{
			if (this == Content)
			{
				return Known.Content;
			}
			if (this == O14EditorsTable)
			{
				return Known.O14EditorsTable;
			}
			if (this == CoauthMetadata)
			{
				return Known.CoauthMetadata;
			}
			if (this == WordWacConvertedDocument)
			{
				return Known.WordWacConvertedDocument;
			}
			if (this == WordWacUpdate)
			{
				return Known.WordWacUpdate;
			}
			if (this == Preview)
			{
				return Known.Preview;
			}
			if (this == DurableMetadata)
			{
				return Known.DurableMetadata;
			}
			return Known.Unknown;
		}
	}

	[AutoRandomConstructor]
	public FilePartitionId(ArrayGuid guidId)
	{
		_guidId = guidId;
	}

	public FilePartitionId(Known known)
	{
		switch (known)
		{
		case Known.Content:
			_guidId = Content.GuidId;
			break;
		case Known.O14EditorsTable:
			_guidId = O14EditorsTable.GuidId;
			break;
		case Known.CoauthMetadata:
			_guidId = CoauthMetadata.GuidId;
			break;
		case Known.WordWacConvertedDocument:
			_guidId = WordWacConvertedDocument.GuidId;
			break;
		case Known.WordWacUpdate:
			_guidId = WordWacUpdate.GuidId;
			break;
		case Known.Preview:
			_guidId = Preview.GuidId;
			break;
		case Known.DurableMetadata:
			_guidId = DurableMetadata.GuidId;
			break;
		default:
			throw new MissingCodeException("Missing case for Known value");
		}
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		return Equals((FilePartitionId)right);
	}

	public bool Equals(FilePartitionId other)
	{
		return GuidId.Equals(other.GuidId);
	}

	public int CompareTo(FilePartitionId other)
	{
		return GuidId.CompareTo(other.GuidId);
	}

	public override int GetHashCode()
	{
		return GuidId.GetHashCode();
	}

	public static bool operator ==(FilePartitionId compare1, FilePartitionId compare2)
	{
		return compare1.Equals(compare2);
	}

	public static bool operator !=(FilePartitionId compare1, FilePartitionId compare2)
	{
		return !compare1.Equals(compare2);
	}

	public override string ToString()
	{
		return GuidId.ToString();
	}

	public static FilePartitionId ReadFromBinary(CobaltBinaryReader reader)
	{
		return new FilePartitionId(ArrayGuid.ReadFromBinary(reader));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, FilePartitionId value)
	{
		ArrayGuid.WriteToBinary(writer, value.GuidId);
	}

	public static ulong GetBinarySerializedSize(FilePartitionId value)
	{
		return ArrayGuid.GetBinarySerializedSize(value.GuidId);
	}

	public string ToDiagnosticString()
	{
		if (this == Content)
		{
			return "Content";
		}
		if (this == O14EditorsTable)
		{
			return "O14EditorsTable";
		}
		if (this == CoauthMetadata)
		{
			return "CoauthMetadata";
		}
		if (this == WordWacConvertedDocument)
		{
			return "WordWacConvertedDocument";
		}
		if (this == WordWacUpdate)
		{
			return "WordWacUpdate";
		}
		if (this == Preview)
		{
			return "Preview";
		}
		if (this == DurableMetadata)
		{
			return "DurableMetadata";
		}
		return ToString();
	}
}
