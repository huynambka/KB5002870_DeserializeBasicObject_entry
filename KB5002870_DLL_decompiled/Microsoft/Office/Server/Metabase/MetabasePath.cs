using System;
using System.Text;

namespace Microsoft.Office.Server.Metabase;

internal sealed class MetabasePath
{
	private const string Scheme = "IIS";

	private const string SchemeDelimiter = "://";

	private const string AbsolutePrefix = "IIS://";

	private const string LocalHost = "localhost";

	private const string LocalRootPath = "IIS://localhost";

	private const string LocalRootBasePath = "IIS://localhost/";

	public static readonly MetabasePath LocalRoot = new MetabasePath("IIS://localhost");

	private string m_Path;

	public bool IsLocalhost => m_Path.StartsWith("IIS://localhost/", StringComparison.OrdinalIgnoreCase);

	public MetabasePath(string path)
	{
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		if (path.Length == 0)
		{
			m_Path = "IIS://localhost";
		}
		else if ('/' == path[0])
		{
			if (1 < path.Length && '/' == path[1])
			{
				m_Path = Canonicalize("IIS" + path);
			}
			else
			{
				m_Path = Canonicalize("IIS://localhost" + path);
			}
		}
		else
		{
			m_Path = Canonicalize("IIS://localhost/" + path);
		}
		if (!path.StartsWith("IIS://localhost", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentOutOfRangeException("path");
		}
		m_Path = Canonicalize(path);
	}

	public MetabasePath(MetabasePath basePath, string relativePath)
	{
		if (basePath == null)
		{
			throw new ArgumentNullException("basePath");
		}
		if (relativePath == null || relativePath.Length == 0)
		{
			m_Path = basePath.ToString();
			return;
		}
		if ('/' == relativePath[0])
		{
			throw new ArgumentOutOfRangeException(relativePath);
		}
		if (relativePath.Contains("://"))
		{
			throw new ArgumentOutOfRangeException(relativePath);
		}
		StringBuilder stringBuilder = new StringBuilder(basePath.ToString());
		if ('/' != stringBuilder[checked(stringBuilder.Length - 1)])
		{
			stringBuilder.Append('/');
		}
		stringBuilder.Append(relativePath);
		m_Path = Canonicalize(stringBuilder.ToString());
	}

	public string GetRelativePath()
	{
		int num = m_Path.IndexOf('/', "IIS://".Length);
		if (0 >= num)
		{
			return string.Empty;
		}
		return m_Path.Substring(num);
	}

	public override string ToString()
	{
		return m_Path;
	}

	private static string Canonicalize(string path)
	{
		return path.TrimEnd('/');
	}
}
