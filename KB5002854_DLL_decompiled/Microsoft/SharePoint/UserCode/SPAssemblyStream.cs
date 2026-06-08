namespace Microsoft.SharePoint.UserCode;

internal class SPAssemblyStream
{
	private uint offset;

	private uint size;

	private string name;

	public uint Offset
	{
		get
		{
			return offset;
		}
		set
		{
			offset = value;
		}
	}

	public uint Size
	{
		get
		{
			return size;
		}
		set
		{
			size = value;
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}
}
