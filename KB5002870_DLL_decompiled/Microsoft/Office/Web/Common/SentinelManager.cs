using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.Web.Common;

public static class SentinelManager
{
	private static readonly Dictionary<string, string> _defaultCategories = new Dictionary<string, string> { 
	{
		((object)OfficeServiceType.Sample).ToString(),
		"v1"
	} };

	public static bool CheckSentinelExists(OfficeServiceType ownerAgent)
	{
		return CheckSentinelExists(ownerAgent, GetDefaultCategory(ownerAgent));
	}

	public static bool CheckSentinelExists(OfficeServiceType ownerAgent, string categoryName)
	{
		return GetSentinelStats(ownerAgent, categoryName).Exists;
	}

	public static void DeleteSentinel(OfficeServiceType ownerAgent)
	{
		DeleteSentinel(ownerAgent, GetDefaultCategory(ownerAgent));
	}

	public static void DeleteSentinel(OfficeServiceType ownerAgent, string categoryName)
	{
		try
		{
			GetSentinelStats(ownerAgent, categoryName).Delete();
		}
		catch (DirectoryNotFoundException)
		{
		}
	}

	public static FileInfo GetSentinelStats(OfficeServiceType ownerAgent)
	{
		return GetSentinelStats(ownerAgent, GetDefaultCategory(ownerAgent));
	}

	public static FileInfo GetSentinelStats(OfficeServiceType ownerAgent, string categoryName)
	{
		return new FileInfo(GetSentinelPath(((object)ownerAgent).ToString(), categoryName));
	}

	public static void WriteSentinel(OfficeServiceType ownerAgent)
	{
		WriteSentinel(ownerAgent, GetDefaultCategory(ownerAgent));
	}

	public static void WriteSentinel(OfficeServiceType ownerAgent, string categoryName)
	{
		string sentinelPath = GetSentinelPath(((object)ownerAgent).ToString(), categoryName);
		Directory.CreateDirectory(Path.GetDirectoryName(sentinelPath));
		using (new StreamWriter(sentinelPath))
		{
		}
	}

	private static string GetSentinelPath(string sentinelName, string categoryName)
	{
		if (string.IsNullOrEmpty(sentinelName))
		{
			throw new ArgumentNullException("sentinelName");
		}
		ValidateSentinelComponent(sentinelName, "sentinelName");
		string path;
		if (string.IsNullOrEmpty(categoryName))
		{
			path = sentinelName + ".snt";
		}
		else
		{
			ValidateSentinelComponent(categoryName, "categoryName");
			path = sentinelName + "." + categoryName + ".snt";
		}
		return Path.Combine(Config.DataDirectory, "Sentinels", path);
	}

	private static void ValidateSentinelComponent(string component, string componentName)
	{
		if (component.IndexOf(Path.DirectorySeparatorChar) >= 0)
		{
			throw new ArgumentOutOfRangeException(componentName, component, "Sentinel components may not contain the directory separator character");
		}
		if (component.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			throw new ArgumentOutOfRangeException(componentName, component, "Sentinel components may not contain characters which are invalid file name characters");
		}
		if (component.StartsWith(".", StringComparison.Ordinal) || component.EndsWith(".", StringComparison.Ordinal))
		{
			throw new ArgumentOutOfRangeException(componentName, component, "Sentinel components may not start with, or end with, a '.'");
		}
	}

	private static string GetDefaultCategory(OfficeServiceType ownerAgent)
	{
		return GetDefaultCategory(((object)ownerAgent).ToString());
	}

	private static string GetDefaultCategory(string sentinelName)
	{
		if (_defaultCategories.TryGetValue(sentinelName, out var value))
		{
			return value;
		}
		return null;
	}
}
