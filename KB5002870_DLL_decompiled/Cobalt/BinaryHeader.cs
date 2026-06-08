using System.Linq;
using Cobalt.Base.IO;

namespace Cobalt;

public abstract class BinaryHeader
{
	public abstract byte[] Signature { get; }

	public abstract bool HasVersionNumbers { get; }

	public virtual ushort VersionNumber => 1;

	public virtual ushort VersionNumberOldestCompatible => 1;

	public virtual ushort OldestVersionNumberWeCanParse => 1;

	protected virtual Error SignatureError => new Error(ErrorValue.InvalidSerialization);

	protected virtual Error VersionTooOld => new Error(ErrorValue.IncompatibleVersion);

	protected virtual Error VersionTooNew => new Error(ErrorValue.IncompatibleVersion);

	protected virtual Error InvalidData => new Error(ErrorValue.InvalidSerialization);

	public void Write(CobaltBinaryWriter writer)
	{
		writer.Write(Signature);
		if (HasVersionNumbers)
		{
			writer.Write(VersionNumber);
			writer.Write(VersionNumberOldestCompatible);
		}
	}

	public bool Check(Atom data)
	{
		CobaltBinaryReader reader = new CobaltBinaryReader(data);
		return Read(reader, falseIfWrongSignature: true);
	}

	public bool Read(CobaltBinaryReader reader, bool falseIfWrongSignature = false)
	{
		byte[] array = new byte[Signature.Length];
		checked
		{
			int num;
			for (int i = 0; i < array.Length; i += num)
			{
				num = reader.Read(array, i, array.Length - i);
				if (num == 0)
				{
					if (falseIfWrongSignature)
					{
						return false;
					}
					throw new ErrorExceptionTag(23621702u, InvalidData);
				}
			}
			if (!array.SequenceEqual(Signature))
			{
				if (falseIfWrongSignature)
				{
					return false;
				}
				throw new ErrorExceptionTag(23621703u, SignatureError);
			}
			if (HasVersionNumbers)
			{
				ushort num2 = reader.ReadUInt16();
				ushort num3 = reader.ReadUInt16();
				if (num3 > num2)
				{
					throw new ErrorExceptionTag(23621704u, InvalidData);
				}
				if (OldestVersionNumberWeCanParse > num2)
				{
					throw new ErrorExceptionTag(23621705u, VersionTooOld);
				}
				if (VersionNumber < num3)
				{
					throw new ErrorExceptionTag(23621706u, VersionTooNew);
				}
			}
			return true;
		}
	}
}
