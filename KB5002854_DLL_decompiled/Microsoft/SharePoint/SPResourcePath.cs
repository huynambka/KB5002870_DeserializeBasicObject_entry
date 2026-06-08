using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ResourcePath", ServerTypeId = "{a265a356-274b-4e6c-b0ef-bbc22bd0969a}", IsBeta = true, ValueObject = true, ConstraintTargetPropertyName = "DecodedUrl")]
[Serializable]
[SubsetCallableType]
public class SPResourcePath
{
	private static readonly char[] InspectChars = new char[3] { '%', '#', '?' };

	internal static readonly SPResourcePath EmptyPath = new SPResourcePath(string.Empty);

	internal static readonly SPResourcePath DirectorySeparator = new SPResourcePath("/");

	private static string[] ExcludedPaths = new string[3] { "/_api/", "/_layouts/", "/_vti_bin/" };

	private string m_path;

	[ClientCallable(IsBeta = true)]
	public string DecodedUrl => m_path;

	public override string ToString()
	{
		return m_path;
	}

	public Uri ToUri()
	{
		return ToUri(this);
	}

	public Uri ToUri(UriKind uriKind)
	{
		return ToUri(this, uriKind);
	}

	public static bool operator ==(SPResourcePath path1, SPResourcePath path2)
	{
		return Equals(path1, path2);
	}

	public static bool operator !=(SPResourcePath path1, SPResourcePath path2)
	{
		return !Equals(path1, path2);
	}

	public static bool Equals(SPResourcePath path1, SPResourcePath path2)
	{
		return Equals(path1, path2, StringComparison.Ordinal);
	}

	public static bool Equals(SPResourcePath path1, SPResourcePath path2, StringComparison comparison)
	{
		if (!object.ReferenceEquals(path1, path2))
		{
			if (!object.ReferenceEquals(path1, null) && !object.ReferenceEquals(path2, null))
			{
				return string.Equals(path1.m_path, path2.m_path, comparison);
			}
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		if (m_path == null)
		{
			return 0;
		}
		return m_path.GetHashCode();
	}

	public override bool Equals(object other)
	{
		SPResourcePath sPResourcePath = other as SPResourcePath;
		if (!object.ReferenceEquals(sPResourcePath, null))
		{
			return Equals(this, sPResourcePath);
		}
		return false;
	}

	public bool Equals(SPResourcePath other)
	{
		return Equals(this, other);
	}

	public bool Equals(SPResourcePath other, StringComparison comparison)
	{
		return Equals(this, other, comparison);
	}

	internal static SPResourcePath Concat(SPResourcePath path1, SPResourcePath path2)
	{
		return new SPResourcePath(GetDecodedUrlOrDefault(path1) + GetDecodedUrlOrDefault(path2));
	}

	internal static SPResourcePath Concat(SPResourcePath path1, SPResourcePath path2, SPResourcePath path3)
	{
		return new SPResourcePath(GetDecodedUrlOrDefault(path1) + GetDecodedUrlOrDefault(path2) + GetDecodedUrlOrDefault(path3));
	}

	internal static SPResourcePath Concat(SPResourcePath path1, SPResourcePath path2, SPResourcePath path3, SPResourcePath path4)
	{
		return new SPResourcePath(GetDecodedUrlOrDefault(path1) + GetDecodedUrlOrDefault(path2) + GetDecodedUrlOrDefault(path3) + GetDecodedUrlOrDefault(path4));
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public static SPResourcePath FromDecodedUrl(string path)
	{
		if (path == null)
		{
			return null;
		}
		return new SPResourcePath(path);
	}

	internal static SPResourcePath FromDecodedUrlUnsafe(string path, bool bNoTrace = false)
	{
		if (path == null)
		{
			return null;
		}
		return new SPResourcePath(path);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public static SPResourcePath FromLegacyUrl(string url)
	{
		return FromNonCanonicalUrl(url);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public static SPResourcePath FromUri(Uri uri)
	{
		return FromUriToString(uri);
	}

	internal static SPResourcePath FromNonCanonicalUrl(string url)
	{
		if (url == null)
		{
			return null;
		}
		return FromDecodedUrl(SPHttpUtility.UrlPathDecode(Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(url, includeQueryString: false), allowHashParameter: false));
	}

	internal static SPResourcePath FromNonCanonicalDecodedUrl(string url)
	{
		if (url == null)
		{
			return null;
		}
		if (!string.Equals(url, "/", StringComparison.Ordinal))
		{
			url = url.TrimEnd('/');
		}
		return FromDecodedUrl(url);
	}

	internal static SPResourcePath FromStorePath(StorePath sp)
	{
		if (sp.strPath == null)
		{
			return null;
		}
		return new SPResourcePath(sp.strPath);
	}

	internal static string GetDecodedUrlOrDefault(SPResourcePath path)
	{
		if (!(path != null))
		{
			return null;
		}
		return path.DecodedUrl;
	}

	public static string ToDecodedUrl(SPResourcePath path)
	{
		if (!(path != null))
		{
			return null;
		}
		return path.DecodedUrl;
	}

	internal static SPResourcePath FromUriToString(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		return FromDecodedUrl(SPHttpUtility.UrlPathDecode(uri.ToString(), allowHashParameter: false));
	}

	internal static StorePath ToStorePath(SPResourcePath path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		StorePath result = default(StorePath);
		if (path != null)
		{
			result.strPath = path.m_path;
		}
		return result;
	}

	internal static Uri ToUri(SPResourcePath path)
	{
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		string uriString = SPHttpUtility.UrlPathEncode(path.DecodedUrl, allowHashParameter: false);
		return new Uri(uriString);
	}

	internal static Uri ToUri(SPResourcePath path, UriKind uriKind)
	{
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		string uriString = SPHttpUtility.UrlPathEncode(path.DecodedUrl, allowHashParameter: false);
		return new Uri(uriString, uriKind);
	}

	public static bool IsNullOrEmpty(SPResourcePath path)
	{
		if (!(path == null))
		{
			return string.IsNullOrEmpty(path.DecodedUrl);
		}
		return true;
	}

	private SPResourcePath(string path)
	{
		InspectInputChars(path);
		m_path = path;
	}

	private static void InspectInputChars(string path)
	{
		int num = -1;
		if (!SPFarm.CheckFlag((ServerDebugFlags)25070) || path == null || (num = path.IndexOfAny(InspectChars)) < 0)
		{
			return;
		}
		string[] excludedPaths = ExcludedPaths;
		foreach (string value in excludedPaths)
		{
			int num2 = path.IndexOf(value, StringComparison.OrdinalIgnoreCase);
			if (num2 >= 0 && num2 < num)
			{
				return;
			}
		}
		ULS.SendTraceTag(19207619u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Path contains inspectable characters [BadChar:{0}][CallStack:{1}]", path[num], Environment.StackTrace);
	}
}
