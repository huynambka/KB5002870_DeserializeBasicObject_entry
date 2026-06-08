using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.Office.Web.Common.Encryption;

public class KeyPathGenerator : IKeyPathGenerator
{
	private string _rootDirectory;

	protected KeyPathGenerator(string rootDirectory)
	{
		_rootDirectory = rootDirectory;
	}

	public static IKeyPathGenerator CreateInstance(IKeyPathGeneratorSettings settings)
	{
		return new KeyPathGenerator(settings.RootDirectorySetting);
	}

	public virtual PrivateKey KeyFromBaseName(string fileNameWithExtension)
	{
		if (string.IsNullOrEmpty(fileNameWithExtension))
		{
			return null;
		}
		string[] array = fileNameWithExtension.Split('.');
		if (array.Length < 1 || array.Length > 2)
		{
			return null;
		}
		string text = array[0];
		if (text == null || text.Length != 96)
		{
			return null;
		}
		byte[] array2 = new byte[48];
		checked
		{
			for (int i = 0; i < 48; i++)
			{
				if (!byte.TryParse(text.Substring(i * 2, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var result))
				{
					Log.TraceTag(19511301u, (LogCategory)671, Log.Level.Verbose, "KeyPathGenerator: Parse exception in bytes on filename {0}", fileNameWithExtension);
					return null;
				}
				array2[i] = result;
			}
			if (array.Length != 2)
			{
				return new PrivateKey(array2);
			}
			long result2 = 0L;
			if (!long.TryParse(array[1], out result2))
			{
				Log.TraceTag(19511302u, (LogCategory)671, Log.Level.Verbose, "KeyPathGenerator: Parse exception in extension on filename {0}", fileNameWithExtension);
				return null;
			}
			return new PrivateKey(array2, result2);
		}
	}

	public virtual string PathFromKey(PrivateKey key)
	{
		byte[] keyBytes = key.KeyBytes;
		if (keyBytes == null || keyBytes.Length != 48)
		{
			return string.Empty;
		}
		string path = DirectoryPathFromKeyBytes(keyBytes);
		string path2 = FileNameFromKeyBytes(keyBytes, key.EncryptionKeyTimeStampTick);
		return Path.Combine(path, path2);
	}

	public virtual string[] MakeDirectoryList()
	{
		string[] array = new string[1024];
		byte[] array2 = new byte[48];
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				array2[30] = (byte)unchecked(i / 256);
				array2[31] = (byte)unchecked(i % 256);
				array[i] = DirectoryPathFromKeyBytes(array2);
			}
			return array;
		}
	}

	internal virtual string DirectoryPathFromKeyBytes(byte[] keyBytes)
	{
		byte b = keyBytes[31];
		byte b2 = keyBytes[30];
		checked
		{
			b2 = (byte)unchecked(b2 % 4);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(b2.ToString("X", CultureInfo.InvariantCulture));
			stringBuilder.Append(b.ToString("X2", CultureInfo.InvariantCulture));
			return Path.Combine(_rootDirectory, stringBuilder.ToString());
		}
	}

	internal virtual string FileNameFromKeyBytes(byte[] keyBytes, long? keyTimeStampTick)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < keyBytes.Length; i = checked(i + 1))
		{
			stringBuilder.Append(keyBytes[i].ToString("X2", CultureInfo.InvariantCulture));
		}
		if (keyTimeStampTick.HasValue)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ".{0}", new object[1] { keyTimeStampTick.GetValueOrDefault() });
		}
		return stringBuilder.ToString();
	}
}
