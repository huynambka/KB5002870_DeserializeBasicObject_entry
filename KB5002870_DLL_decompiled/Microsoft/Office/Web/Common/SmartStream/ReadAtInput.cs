using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.SmartStream;

public class ReadAtInput
{
	[DataMember]
	public ulong OffsetInStream;

	[DataMember]
	public uint NumberOfBytesToRead;

	[DataMember]
	public string StreamName;

	public override bool Equals(object other)
	{
		if (other is ReadAtInput readAtInput)
		{
			if (readAtInput.NumberOfBytesToRead == NumberOfBytesToRead && readAtInput.OffsetInStream == OffsetInStream)
			{
				return readAtInput.StreamName == StreamName;
			}
			return false;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((57 * 31 + StreamName.GetHashCode()) * 31 + OffsetInStream.GetHashCode()) * 31 + NumberOfBytesToRead.GetHashCode();
	}
}
