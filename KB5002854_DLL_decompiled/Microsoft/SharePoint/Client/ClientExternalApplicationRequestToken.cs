using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Client;

internal class ClientExternalApplicationRequestToken
{
	internal const int TokenVersion1 = 1;

	private const int TotalParts1 = 8;

	private const char TokenPartSeparator = ';';

	private int m_tokenVersion;

	private Guid m_siteId;

	private int m_userId;

	private Guid m_appId;

	private string m_appPrincipal;

	private DateTime m_dateTime;

	private byte[] m_clientHash;

	private byte[] m_serverHash;

	private string m_tokenString;

	private string m_tokenPrefix;

	public int Version => m_tokenVersion;

	public Guid SiteId => m_siteId;

	public int UserId => m_userId;

	public Guid ApplicationId => m_appId;

	public string ApplicationPrincipalLogOnName => m_appPrincipal;

	public DateTime DateTime => m_dateTime;

	public byte[] ClientHash
	{
		get
		{
			return m_clientHash;
		}
		internal set
		{
			m_clientHash = value;
			m_tokenString = null;
		}
	}

	public byte[] ServerHash
	{
		get
		{
			return m_serverHash;
		}
		internal set
		{
			m_serverHash = value;
			m_tokenString = null;
		}
	}

	public string TokenPrefix
	{
		get
		{
			if (m_tokenPrefix == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0};{1};{2};{3};{4};{5}", m_tokenVersion.ToString(CultureInfo.InvariantCulture), m_siteId.ToString("D"), m_userId.ToString(CultureInfo.InvariantCulture), m_appId.ToString("D"), m_appPrincipal, m_dateTime.ToString(CultureInfo.InvariantCulture));
				m_tokenPrefix = stringBuilder.ToString();
			}
			return m_tokenPrefix;
		}
	}

	private string TokenString
	{
		get
		{
			if (m_tokenString == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0};{1};{2};{3};{4};{5};{6};{7}", m_tokenVersion.ToString(CultureInfo.InvariantCulture), m_siteId.ToString("D"), m_userId.ToString(CultureInfo.InvariantCulture), m_appId.ToString("D"), m_appPrincipal, m_dateTime.ToString(CultureInfo.InvariantCulture), (ClientHash == null) ? string.Empty : Convert.ToBase64String(ClientHash), (ServerHash == null) ? string.Empty : Convert.ToBase64String(ServerHash));
				m_tokenString = stringBuilder.ToString();
			}
			return m_tokenString;
		}
	}

	internal ClientExternalApplicationRequestToken(int tokenVersion, Guid siteId, int userId, Guid appId, string appPrincipal, DateTime dateTime, byte[] clientHash, byte[] serverHash)
	{
		m_tokenVersion = tokenVersion;
		m_siteId = siteId;
		m_userId = userId;
		m_appId = appId;
		m_appPrincipal = appPrincipal;
		m_dateTime = dateTime;
		m_clientHash = clientHash;
		m_serverHash = serverHash;
	}

	public override string ToString()
	{
		return TokenString;
	}

	public static ClientExternalApplicationRequestToken TryParse(string str)
	{
		ClientExternalApplicationRequestToken result = null;
		try
		{
			result = TryParsePrivate(str);
		}
		catch (Exception)
		{
		}
		return result;
	}

	private static ClientExternalApplicationRequestToken TryParsePrivate(string str)
	{
		ClientExternalApplicationRequestToken result = null;
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		string[] array = str.Split(';');
		if (array.Length < 2)
		{
			return null;
		}
		if (!int.TryParse(array[0], out var result2))
		{
			return null;
		}
		if (result2 == 1)
		{
			return TryParseToken1(array);
		}
		return result;
	}

	private static ClientExternalApplicationRequestToken TryParseToken1(string[] parts)
	{
		if (parts.Length != 8)
		{
			return null;
		}
		int num = 1;
		if (!TryParseGuid(parts[num++], out var guid))
		{
			return null;
		}
		if (!int.TryParse(parts[num++], out var result))
		{
			return null;
		}
		if (!TryParseGuid(parts[num++], out var guid2))
		{
			return null;
		}
		string appPrincipal = parts[num++];
		if (!DateTime.TryParse(parts[num++], CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result2))
		{
			return null;
		}
		byte[] clientHash = Convert.FromBase64String(parts[num++]);
		byte[] serverHash = Convert.FromBase64String(parts[num++]);
		return new ClientExternalApplicationRequestToken(1, guid, result, guid2, appPrincipal, result2, clientHash, serverHash);
	}

	private static bool TryParseGuid(string str, out Guid guid)
	{
		guid = Guid.Empty;
		if (string.IsNullOrEmpty(str))
		{
			return false;
		}
		try
		{
			guid = new Guid(str);
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}
}
