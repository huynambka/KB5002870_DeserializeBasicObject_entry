using System;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class SyncToken
{
	private enum SyncTokenParts
	{
		Version,
		TokenType,
		RawChangeToken,
		RawPageKnowledge,
		ExternalSecurityStateToken,
		SyncKnowledgeFlags
	}

	private string m_originalSyncToken;

	private bool m_parsingRequired;

	private int m_version = -1;

	private SPChangeToken m_rawChangeToken;

	private string m_rawPageToken;

	private SyncTokenFormat m_tokenType;

	private SyncKnowledge m_syncKnowledge = new SyncKnowledge();

	private static readonly Guid AllowDecodeOfExternalSecurityStateTokenKillSwitch = Guid.Parse("47c999b7-6408-492f-b955-bc0c69340c13");

	public int Version => m_version;

	public SyncTokenFormat TokenType => m_tokenType;

	public SPChangeToken RawChangeToken
	{
		get
		{
			EnsureTokenParsed();
			return m_rawChangeToken;
		}
	}

	public string RawPageToken
	{
		get
		{
			EnsureTokenParsed();
			return m_rawPageToken;
		}
	}

	public SyncKnowledge SyncKnowledge
	{
		get
		{
			EnsureTokenParsed();
			return m_syncKnowledge;
		}
	}

	public int MaxItemCount { get; private set; }

	public int NumItemsReturned { get; private set; }

	public bool IsParsableFileEnumeration { get; private set; }

	public bool HasMoreData { get; private set; }

	private SyncToken()
	{
	}

	public SyncToken(string SyncToken, int maxItemCount)
	{
		m_parsingRequired = true;
		m_originalSyncToken = SyncToken;
		if (TryParseVersionAndFormat(m_originalSyncToken, out var version, out var format, out var _))
		{
			m_tokenType = format;
			m_version = version;
		}
		else
		{
			ULS.SendTraceTag(4485335u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "SyncToken: Unable to parse the SyncToken. SyncTokenStr: [{0}]", m_originalSyncToken);
		}
		m_rawPageToken = null;
		m_rawChangeToken = null;
		MaxItemCount = maxItemCount;
	}

	public SyncToken(IPagingKnowledge PagingKnowledge, SyncKnowledge syncKnowledge = null)
	{
		if (PagingKnowledge == null)
		{
			throw new SyncArgumentNullException("PagingKnowledge");
		}
		m_syncKnowledge = syncKnowledge ?? m_syncKnowledge;
		switch (PagingKnowledge.PageKnowledgeType)
		{
		case PagingKnowledgeType.ChangeLogPaging:
			if (m_syncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.ParsableFileEnumeration))
			{
				m_tokenType = SyncTokenFormat.SPQuery;
			}
			else
			{
				m_tokenType = SyncTokenFormat.SPChangeQuery;
			}
			break;
		case PagingKnowledgeType.SyncPaging:
			IsParsableFileEnumeration = m_syncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.ParsableFileEnumeration);
			if (PagingKnowledge.HasMoreData)
			{
				m_tokenType = SyncTokenFormat.SPQuery;
				break;
			}
			m_tokenType = SyncTokenFormat.SPChangeQuery;
			if (IsParsableFileEnumeration)
			{
				m_syncKnowledge.Flags &= ~SyncKnowledgeFlags.ParsableFileEnumeration;
			}
			break;
		case PagingKnowledgeType.Web3sPaging:
			m_tokenType = SyncTokenFormat.NoToken;
			break;
		default:
			ULS.SendTraceTag(4485334u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken: Unexpected PageKnowledge Type: [{0}]", PagingKnowledge.PageKnowledgeType);
			throw new SyncServerException("Invalid Sync Paging format");
		}
		m_rawChangeToken = PagingKnowledge.ChangeToken;
		m_rawPageToken = PagingKnowledge.PageKnowledge;
		MaxItemCount = PagingKnowledge.MaxItemCount;
		NumItemsReturned = PagingKnowledge.NumItemsReturned;
		HasMoreData = PagingKnowledge.HasMoreData || m_syncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.HasListSchemaChange) || m_syncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.ParsableFileEnumeration);
	}

	public static SyncToken Parse(string SyncToken)
	{
		return Parse(SyncToken, 200);
	}

	public static SyncToken Parse(string SyncToken, int MaxItemCount)
	{
		return new SyncToken(SyncToken, MaxItemCount);
	}

	public static SyncToken GetTombstoneEnumerationToken(SPList list, int maxItemCount)
	{
		if (!list.ParentWeb.Site.ContentDatabase.SupportsExtendedPropertiesForDeletedItems)
		{
			throw SPUtility.GetDatabaseNeedsUpgradeException(list.ParentWeb.Site.ContentDatabase);
		}
		if (list.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary)
		{
			throw new InvalidOperationException();
		}
		if (!list.ParentWeb.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		SyncToken syncToken = new SyncToken();
		syncToken.m_version = 3;
		syncToken.m_tokenType = SyncTokenFormat.SPChangeQuery;
		syncToken.MaxItemCount = maxItemCount;
		syncToken.m_parsingRequired = false;
		syncToken.m_rawChangeToken = list.EarliestChangeToken;
		syncToken.m_syncKnowledge.Flags |= SyncKnowledgeFlags.TombstoneEnumeration;
		return syncToken;
	}

	private void EnsureTokenParsed()
	{
		if (m_parsingRequired)
		{
			m_parsingRequired = false;
			if (string.IsNullOrEmpty(m_originalSyncToken))
			{
				m_tokenType = SyncTokenFormat.NoToken;
			}
			else
			{
				ParseToken();
			}
		}
	}

	public static bool TryParseVersionAndFormat(string token, out int version, out SyncTokenFormat format, out string[] tokenParts)
	{
		format = SyncTokenFormat.Unknown;
		version = -1;
		if (string.IsNullOrEmpty(token))
		{
			format = SyncTokenFormat.NoToken;
			tokenParts = null;
			return true;
		}
		string text = SPHttpUtility.UrlPathDecode(token, allowHashParameter: false);
		tokenParts = text.Split(SyncConstants.SyncTokenDelimiter, StringSplitOptions.None);
		if (tokenParts.Length < 2)
		{
			return false;
		}
		if (!int.TryParse(tokenParts[0], out version) || !IsValidVersion(version))
		{
			return false;
		}
		string value = tokenParts[1];
		if (!Enum.TryParse<SyncTokenFormat>(value, out format))
		{
			return false;
		}
		return true;
	}

	private static bool IsValidVersion(int version)
	{
		if (version >= 1)
		{
			return version <= 3;
		}
		return false;
	}

	private void ParseToken()
	{
		try
		{
			if (!TryParseVersionAndFormat(m_originalSyncToken, out var version, out var format, out var tokenParts))
			{
				ULS.SendTraceTag(6334306u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.InternalParse: Unable to parse the SyncToken. SyncTokenStr: [{0}]", m_originalSyncToken);
				throw new FormatException("Unable to parse the SyncToken");
			}
			m_version = version;
			m_tokenType = format;
			switch (m_tokenType)
			{
			default:
				ULS.SendTraceTag(4485336u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.InternalParse: UnSupported SyncPaging format [{0}]", m_originalSyncToken);
				throw new FormatException("UnSupported SyncPaging format");
			case SyncTokenFormat.SPQuery:
			case SyncTokenFormat.SPChangeQuery:
				if (string.IsNullOrWhiteSpace(tokenParts[3]) && string.IsNullOrWhiteSpace(tokenParts[2]))
				{
					ULS.SendTraceTag(4485337u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.InternalParse: Invalid SyncPaging format: Missing RawPageKnowledge and RawChangeToken [{0}]", m_originalSyncToken);
					throw new FormatException("Invalid SyncPaging format");
				}
				if (!string.IsNullOrWhiteSpace(tokenParts[2]))
				{
					string strChangeToken = tokenParts[2];
					m_rawChangeToken = new SPChangeToken(strChangeToken);
				}
				if (!string.IsNullOrWhiteSpace(tokenParts[3]))
				{
					string rawPageToken = tokenParts[3];
					m_rawPageToken = rawPageToken;
				}
				if (m_version >= 2)
				{
					if (tokenParts.Length < 5)
					{
						throw new FormatException("SyncTokenVersion2 requires 5 parts");
					}
					if (!SPKillSwitch.IsActivated(AllowDecodeOfExternalSecurityStateTokenKillSwitch, "20180309", "AllowDecodeOfExternalSecurityStateTokenKillSwitch"))
					{
						string text = tokenParts[4];
						if (text != null && text.Contains('%'))
						{
							text = SPHttpUtility.UrlKeyValueDecode(text);
						}
						m_syncKnowledge.ExternalSecurityStateToken = text;
					}
					else
					{
						m_syncKnowledge.ExternalSecurityStateToken = tokenParts[4];
					}
				}
				if (m_version >= 3)
				{
					if (tokenParts.Length < 6)
					{
						throw new FormatException("SyncTokenVersion3 requires 6 parts");
					}
					string text2 = tokenParts[5];
					if (string.IsNullOrEmpty(text2))
					{
						throw new FormatException("Missing SyncKnowledgeFlags");
					}
					m_syncKnowledge.Flags = ParseSyncKnowledgeFlags(text2);
				}
				if (m_tokenType == SyncTokenFormat.SPQuery && string.IsNullOrEmpty(RawPageToken))
				{
					m_tokenType = SyncTokenFormat.SPChangeQuery;
				}
				break;
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(4485338u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.InternalParse: Invalid SyncTokenStr (format): [{0}] Exception: {1}", m_originalSyncToken, ex);
			throw new SyncUnableToProcessQueryResultsException(4017, "SyncTokenStr is not well-formed", ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(5608779u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.InternalParse: Invalid SyncTokenStr (unknown): [{0}] Exception: {1}", m_originalSyncToken, ex2);
			throw new SyncUnableToProcessQueryResultsException(4017, "Invalid SyncTokenStr", ex2);
		}
	}

	private SyncKnowledgeFlags ParseSyncKnowledgeFlags(string strFlags)
	{
		int result = 0;
		if (!int.TryParse(strFlags, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result))
		{
			throw new FormatException("Invalid SyncKnowledgeFlags");
		}
		return (SyncKnowledgeFlags)result;
	}

	public static string GetEncodedString(SyncToken syncTokenObject, bool emitPermissions = false)
	{
		string text = null;
		string result = null;
		string text2 = ((syncTokenObject.RawChangeToken != null) ? syncTokenObject.RawChangeToken.ToString() : string.Empty);
		int tokenType = (int)syncTokenObject.TokenType;
		switch (syncTokenObject.TokenType)
		{
		case SyncTokenFormat.SPQuery:
		case SyncTokenFormat.SPChangeQuery:
			text = string.Format(CultureInfo.InvariantCulture, "{0};#{1};#{2};#{3};#{4};#{5}", 3, tokenType, text2 ?? string.Empty, syncTokenObject.RawPageToken ?? string.Empty, SPHttpUtility.UrlKeyValueEncode(syncTokenObject.SyncKnowledge.ExternalSecurityStateToken), ((int)syncTokenObject.SyncKnowledge.Flags).ToString("X"));
			ULS.SendTraceTag(4215839u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncPageKnowledge Output: " + syncTokenObject.TokenType.ToString() + "- PageToken:[{0}] HasMoreData:[{1}] MaxItemCount:[{2}] NumItemsReturnedFromQuery:[{3}]", text, syncTokenObject.HasMoreData, syncTokenObject.MaxItemCount, syncTokenObject.NumItemsReturned);
			if (!string.IsNullOrEmpty(text))
			{
				result = SPHttpUtility.UrlPathEncode(text, allowHashParameter: false);
			}
			return result;
		case SyncTokenFormat.NoToken:
			ULS.SendTraceTag(4485339u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.GetEncodedString: Internal Error: Missing RawChangeToken Value");
			throw new SyncServerException("SyncToken Format not supported");
		default:
			ULS.SendTraceTag(4485340u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.GetEncodedString: Invalid Sync Paging format: [{0}]", syncTokenObject.TokenType);
			throw new SyncBadRequestException("Invalid Sync Paging format");
		}
	}

	public IPagingKnowledge GetPageKnowledge(PagingKnowledgeType pagingKnowledgeType)
	{
		return GetPageKnowledge(pagingKnowledgeType, this);
	}

	private static IPagingKnowledge GetPageKnowledge(PagingKnowledgeType pagingKnowledgeType, SyncToken syncTokenObject)
	{
		switch (pagingKnowledgeType)
		{
		case PagingKnowledgeType.SyncPaging:
			return new SyncPageKnowledge(syncTokenObject.RawChangeToken, syncTokenObject.RawPageToken, syncTokenObject.MaxItemCount);
		case PagingKnowledgeType.ChangeLogPaging:
			return new ChangeLogPageKnowledge(syncTokenObject.RawChangeToken, syncTokenObject.RawPageToken, syncTokenObject.MaxItemCount);
		default:
			ULS.SendTraceTag(4485341u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.GetPageKnowledge: Invalid PagingKnowledgeType: [{0}]", pagingKnowledgeType);
			throw new SyncBadRequestException("Invalid SyncPaging format");
		}
	}
}
