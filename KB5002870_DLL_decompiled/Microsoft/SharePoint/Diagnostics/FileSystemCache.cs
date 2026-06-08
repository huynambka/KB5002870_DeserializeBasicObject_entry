using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class FileSystemCache
{
	private long maxSize;

	private int currentSize;

	private HashSet<string> keys = new HashSet<string>();

	private bool isFull;

	private string directoryPath;

	public FileSystemCache(string name, long maxSize)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		this.maxSize = maxSize;
		try
		{
			directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft\\SharePoint", name);
			if (Directory.Exists(directoryPath))
			{
				Directory.Delete(directoryPath, recursive: true);
			}
			Directory.CreateDirectory(directoryPath);
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(1079261u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Failed to clear the Plan cache: {0}", ex.Message);
		}
	}

	public bool TryGet(string key, out string value)
	{
		bool result = false;
		value = null;
		if (string.IsNullOrEmpty(key) || !keys.Contains(key))
		{
			return result;
		}
		string path = Path.Combine(directoryPath, key + ".sqlplan");
		if (File.Exists(path))
		{
			try
			{
				using (StreamReader streamReader = new StreamReader(path))
				{
					value = streamReader.ReadToEnd();
				}
				result = true;
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(1079262u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Failed to clear the Plan cache: {0}", ex.Message);
			}
		}
		return result;
	}

	public bool TryAdd(string key, string plan)
	{
		bool result = false;
		if (isFull)
		{
			return result;
		}
		if (keys.Contains(key))
		{
			return true;
		}
		string path = Path.Combine(directoryPath, key + ".sqlplan");
		if (!File.Exists(path))
		{
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(path))
				{
					streamWriter.Write(plan);
				}
				result = true;
				keys.Add(key);
				currentSize += plan.Length;
				isFull = currentSize > maxSize;
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(1079263u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Failed to clear the Plan cache: {0}", ex.Message);
			}
		}
		return result;
	}
}
