using System.IO;

namespace AbsBlobStore;

public static class StreamExtensions
{
	public static int ReadIfPossible(this Stream stream, byte[] buffer, int offset, int count)
	{
		int num = 0;
		checked
		{
			int num2;
			do
			{
				num2 = stream.Read(buffer, offset, count);
				offset += num2;
				count -= num2;
				num += num2;
			}
			while (num2 > 0 && count > 0);
			return num;
		}
	}
}
