namespace Microsoft.Office.Visio.Server.Model;

internal struct BufferPosition
{
	private int byteOffset;

	private ushort refOffset;

	public int ByteOffset
	{
		get
		{
			return byteOffset;
		}
		set
		{
			byteOffset = value;
		}
	}

	public int RefOffset
	{
		get
		{
			return refOffset;
		}
		set
		{
			refOffset = checked((ushort)value);
		}
	}

	public BufferPosition(int byteOffset, int refOffset)
	{
		this.byteOffset = byteOffset;
		this.refOffset = checked((ushort)refOffset);
	}
}
