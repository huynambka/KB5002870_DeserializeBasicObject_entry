using System;
using System.IO;
using System.Security.Cryptography;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class FileSystemWrapper : IFileSystemWrapper
{
	private static SHA256 mySHA256 = SHA256.Create("System.Security.Cryptography.SHA256CryptoServiceProvider");

	public bool TryGetHashOfFile(string fullPath, out byte[] hash)
	{
		try
		{
			if (!FileExists(fullPath))
			{
				Log.TraceTag(18958098u, (LogCategory)385, Log.Level.Info, "FileSystemWrapper.TryGetHashOfFile file does not exist at path {0}", fullPath);
				hash = new byte[0];
				return false;
			}
			using FileStream fileStream = new FileInfo(fullPath).Open(FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
			fileStream.Position = 0L;
			hash = mySHA256.ComputeHash(fileStream);
			return true;
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			Log.TraceTag(18958099u, (LogCategory)385, Log.Level.Info, "FileSystemWrapper.TryGetHashOfFile hit exception: {0}", ex);
		}
		hash = new byte[0];
		return false;
	}

	public bool FileExists(string fullPath)
	{
		return File.Exists(fullPath);
	}

	public string ReadAllText(string path)
	{
		return File.ReadAllText(path);
	}

	public string ReadAllText(string path, FileShare fileShare)
	{
		using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, fileShare);
		using StreamReader streamReader = new StreamReader(stream);
		return streamReader.ReadToEnd();
	}

	public string[] GetFilesUnderDirectory(string path, string searchPattern)
	{
		return Directory.GetFiles(path, searchPattern);
	}

	public bool DirectoryExists(string path)
	{
		return Directory.Exists(path);
	}
}
