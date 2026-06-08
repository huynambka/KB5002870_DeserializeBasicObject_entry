using System.IO;

namespace Microsoft.Office.Access.Services;

internal class NonClosingMemoryStream : MemoryStream
{
	public NonClosingMemoryStream()
	{
	}

	public NonClosingMemoryStream(int capacity)
		: base(capacity)
	{
	}

	public NonClosingMemoryStream(byte[] buffer)
		: base(buffer)
	{
	}

	public NonClosingMemoryStream(byte[] buffer, bool writable)
		: base(buffer, writable)
	{
	}

	public NonClosingMemoryStream(byte[] buffer, int index, int count)
		: base(buffer, index, count)
	{
	}

	public NonClosingMemoryStream(byte[] buffer, int index, int count, bool writable)
		: base(buffer, index, count, writable)
	{
	}

	public NonClosingMemoryStream(byte[] buffer, int index, int count, bool writable, bool publiclyVisible)
		: base(buffer, index, count, writable, publiclyVisible)
	{
	}

	public override void Close()
	{
	}

	public void ExplicitClose()
	{
		base.Close();
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing)
			{
				ExplicitClose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}
