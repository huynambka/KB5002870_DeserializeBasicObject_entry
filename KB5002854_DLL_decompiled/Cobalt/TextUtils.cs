using System.IO;
using System.Text;
using Cobalt.Base.IO;

namespace Cobalt;

public static class TextUtils
{
	public static bool IsText(Bytes data, int windowSize, out Encoding encoding)
	{
		StreamFromBytes streamFromBytes = new StreamFromBytes(data);
		byte[] array = new byte[windowSize];
		int num = streamFromBytes.Read(array, 0, array.Length);
		streamFromBytes.Seek(0L, SeekOrigin.Begin);
		if (array[0] == 239 && array[1] == 187 && array[2] == 191)
		{
			encoding = Encoding.UTF8;
		}
		else if (array[0] == 254 && array[1] == byte.MaxValue)
		{
			encoding = Encoding.Unicode;
		}
		else if (array[0] == 0 && array[1] == 0 && array[2] == 254 && array[3] == byte.MaxValue)
		{
			encoding = Encoding.UTF32;
		}
		else if (array[0] == 43 && array[1] == 47 && array[2] == 118)
		{
			encoding = Encoding.UTF7;
		}
		else
		{
			encoding = Encoding.Default;
		}
		char[] array2 = new char[windowSize];
		using (StreamReader streamReader = new StreamReader(streamFromBytes))
		{
			streamReader.Read(array2, 0, array2.Length);
		}
		bool flag = true;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using StreamWriter streamWriter = new StreamWriter(memoryStream, encoding);
			streamWriter.Write(array2);
			streamWriter.Flush();
			byte[] buffer = memoryStream.GetBuffer();
			for (int i = 0; i < num; i = checked(i + 1))
			{
				if (!flag)
				{
					break;
				}
				flag = array[i] == buffer[i];
			}
		}
		return flag;
	}
}
