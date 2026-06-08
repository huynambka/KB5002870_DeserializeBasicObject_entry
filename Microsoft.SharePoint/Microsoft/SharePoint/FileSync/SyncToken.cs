using System;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003471 RID: 13425
	internal class SyncToken
	{
		// Token: 0x1700A193 RID: 41363
		// (get) Token: 0x0601F541 RID: 128321 RVA: 0x00AC33B2 File Offset: 0x00AC15B2
		public int Version
		{
			get
			{
				return this.m_version;
			}
		}

		// Token: 0x1700A194 RID: 41364
		// (get) Token: 0x0601F542 RID: 128322 RVA: 0x00AC33BA File Offset: 0x00AC15BA
		public SyncTokenFormat TokenType
		{
			get
			{
				return this.m_tokenType;
			}
		}

		// Token: 0x1700A195 RID: 41365
		// (get) Token: 0x0601F543 RID: 128323 RVA: 0x00AC33C2 File Offset: 0x00AC15C2
		public SPChangeToken RawChangeToken
		{
			get
			{
				this.EnsureTokenParsed();
				return this.m_rawChangeToken;
			}
		}

		// Token: 0x1700A196 RID: 41366
		// (get) Token: 0x0601F544 RID: 128324 RVA: 0x00AC33D0 File Offset: 0x00AC15D0
		public string RawPageToken
		{
			get
			{
				this.EnsureTokenParsed();
				return this.m_rawPageToken;
			}
		}

		// Token: 0x1700A197 RID: 41367
		// (get) Token: 0x0601F545 RID: 128325 RVA: 0x00AC33DE File Offset: 0x00AC15DE
		public SyncKnowledge SyncKnowledge
		{
			get
			{
				this.EnsureTokenParsed();
				return this.m_syncKnowledge;
			}
		}

		// Token: 0x1700A198 RID: 41368
		// (get) Token: 0x0601F546 RID: 128326 RVA: 0x00AC33EC File Offset: 0x00AC15EC
		// (set) Token: 0x0601F547 RID: 128327 RVA: 0x00AC33F4 File Offset: 0x00AC15F4
		public int MaxItemCount { get; private set; }

		// Token: 0x1700A199 RID: 41369
		// (get) Token: 0x0601F548 RID: 128328 RVA: 0x00AC33FD File Offset: 0x00AC15FD
		// (set) Token: 0x0601F549 RID: 128329 RVA: 0x00AC3405 File Offset: 0x00AC1605
		public int NumItemsReturned { get; private set; }

		// Token: 0x1700A19A RID: 41370
		// (get) Token: 0x0601F54A RID: 128330 RVA: 0x00AC340E File Offset: 0x00AC160E
		// (set) Token: 0x0601F54B RID: 128331 RVA: 0x00AC3416 File Offset: 0x00AC1616
		public bool IsParsableFileEnumeration { get; private set; }

		// Token: 0x1700A19B RID: 41371
		// (get) Token: 0x0601F54C RID: 128332 RVA: 0x00AC341F File Offset: 0x00AC161F
		// (set) Token: 0x0601F54D RID: 128333 RVA: 0x00AC3427 File Offset: 0x00AC1627
		public bool HasMoreData { get; private set; }

		// Token: 0x0601F54E RID: 128334 RVA: 0x00AC3430 File Offset: 0x00AC1630
		private SyncToken()
		{
		}

		// Token: 0x0601F54F RID: 128335 RVA: 0x00AC344C File Offset: 0x00AC164C
		public SyncToken(string SyncToken, int maxItemCount)
		{
			this.m_parsingRequired = true;
			this.m_originalSyncToken = SyncToken;
			int num;
			SyncTokenFormat syncTokenFormat;
			string[] array;
			if (SyncToken.TryParseVersionAndFormat(this.m_originalSyncToken, out num, out syncTokenFormat, out array))
			{
				this.m_tokenType = syncTokenFormat;
				this.m_version = num;
			}
			else
			{
				ULS.SendTraceTag(4485335U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "SyncToken: Unable to parse the SyncToken. SyncTokenStr: [{0}]", new object[] { this.m_originalSyncToken });
			}
			this.m_rawPageToken = null;
			this.m_rawChangeToken = null;
			this.MaxItemCount = maxItemCount;
		}

		// Token: 0x0601F550 RID: 128336 RVA: 0x00AC34E0 File Offset: 0x00AC16E0
		public SyncToken(IPagingKnowledge PagingKnowledge, SyncKnowledge syncKnowledge = null)
		{
			if (PagingKnowledge == null)
			{
				throw new SyncArgumentNullException("PagingKnowledge");
			}
			this.m_syncKnowledge = syncKnowledge ?? this.m_syncKnowledge;
			switch (PagingKnowledge.PageKnowledgeType)
			{
			case PagingKnowledgeType.Web3sPaging:
				this.m_tokenType = SyncTokenFormat.NoToken;
				break;
			case PagingKnowledgeType.SyncPaging:
				this.IsParsableFileEnumeration = this.m_syncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.ParsableFileEnumeration);
				if (PagingKnowledge.HasMoreData)
				{
					this.m_tokenType = SyncTokenFormat.SPQuery;
				}
				else
				{
					this.m_tokenType = SyncTokenFormat.SPChangeQuery;
					if (this.IsParsableFileEnumeration)
					{
						this.m_syncKnowledge.Flags &= ~SyncKnowledgeFlags.ParsableFileEnumeration;
					}
				}
				break;
			case PagingKnowledgeType.ChangeLogPaging:
				if (this.m_syncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.ParsableFileEnumeration))
				{
					this.m_tokenType = SyncTokenFormat.SPQuery;
				}
				else
				{
					this.m_tokenType = SyncTokenFormat.SPChangeQuery;
				}
				break;
			default:
				ULS.SendTraceTag(4485334U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken: Unexpected PageKnowledge Type: [{0}]", new object[] { PagingKnowledge.PageKnowledgeType });
				throw new SyncServerException("Invalid Sync Paging format");
			}
			this.m_rawChangeToken = PagingKnowledge.ChangeToken;
			this.m_rawPageToken = PagingKnowledge.PageKnowledge;
			this.MaxItemCount = PagingKnowledge.MaxItemCount;
			this.NumItemsReturned = PagingKnowledge.NumItemsReturned;
			this.HasMoreData = PagingKnowledge.HasMoreData || this.m_syncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.HasListSchemaChange) || this.m_syncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.ParsableFileEnumeration);
		}

		// Token: 0x0601F551 RID: 128337 RVA: 0x00AC368C File Offset: 0x00AC188C
		public static SyncToken Parse(string SyncToken)
		{
			return SyncToken.Parse(SyncToken, 200);
		}

		// Token: 0x0601F552 RID: 128338 RVA: 0x00AC3699 File Offset: 0x00AC1899
		public static SyncToken Parse(string SyncToken, int MaxItemCount)
		{
			return new SyncToken(SyncToken, MaxItemCount);
		}

		// Token: 0x0601F553 RID: 128339 RVA: 0x00AC36A4 File Offset: 0x00AC18A4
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

		// Token: 0x0601F554 RID: 128340 RVA: 0x00AC374C File Offset: 0x00AC194C
		private void EnsureTokenParsed()
		{
			if (!this.m_parsingRequired)
			{
				return;
			}
			this.m_parsingRequired = false;
			if (string.IsNullOrEmpty(this.m_originalSyncToken))
			{
				this.m_tokenType = SyncTokenFormat.NoToken;
				return;
			}
			this.ParseToken();
		}

		// Token: 0x0601F555 RID: 128341 RVA: 0x00AC377C File Offset: 0x00AC197C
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
			string text = SPHttpUtility.UrlPathDecode(token, false);
			tokenParts = text.Split(SyncConstants.SyncTokenDelimiter, StringSplitOptions.None);
			if (tokenParts.Length < 2)
			{
				return false;
			}
			if (!int.TryParse(tokenParts[0], out version) || !SyncToken.IsValidVersion(version))
			{
				return false;
			}
			string text2 = tokenParts[1];
			return Enum.TryParse<SyncTokenFormat>(text2, out format);
		}

		// Token: 0x0601F556 RID: 128342 RVA: 0x00AC37E6 File Offset: 0x00AC19E6
		private static bool IsValidVersion(int version)
		{
			return version >= 1 && version <= 3;
		}

		// Token: 0x0601F557 RID: 128343 RVA: 0x00AC37F8 File Offset: 0x00AC19F8
		private void ParseToken()
		{
			try
			{
				int num;
				SyncTokenFormat syncTokenFormat;
				string[] array;
				if (!SyncToken.TryParseVersionAndFormat(this.m_originalSyncToken, out num, out syncTokenFormat, out array))
				{
					ULS.SendTraceTag(6334306U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.InternalParse: Unable to parse the SyncToken. SyncTokenStr: [{0}]", new object[] { this.m_originalSyncToken });
					throw new FormatException("Unable to parse the SyncToken");
				}
				this.m_version = num;
				this.m_tokenType = syncTokenFormat;
				switch (this.m_tokenType)
				{
				case SyncTokenFormat.SPQuery:
				case SyncTokenFormat.SPChangeQuery:
					if (string.IsNullOrWhiteSpace(array[3]) && string.IsNullOrWhiteSpace(array[2]))
					{
						ULS.SendTraceTag(4485337U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.InternalParse: Invalid SyncPaging format: Missing RawPageKnowledge and RawChangeToken [{0}]", new object[] { this.m_originalSyncToken });
						throw new FormatException("Invalid SyncPaging format");
					}
					if (!string.IsNullOrWhiteSpace(array[2]))
					{
						string text = array[2];
						this.m_rawChangeToken = new SPChangeToken(text);
					}
					if (!string.IsNullOrWhiteSpace(array[3]))
					{
						string text2 = array[3];
						this.m_rawPageToken = text2;
					}
					if (this.m_version >= 2)
					{
						if (array.Length < 5)
						{
							throw new FormatException("SyncTokenVersion2 requires 5 parts");
						}
						if (!SPKillSwitch.IsActivated(SyncToken.AllowDecodeOfExternalSecurityStateTokenKillSwitch, "20180309", "AllowDecodeOfExternalSecurityStateTokenKillSwitch"))
						{
							string text3 = array[4];
							if (text3 != null && text3.Contains('%'))
							{
								text3 = SPHttpUtility.UrlKeyValueDecode(text3);
							}
							this.m_syncKnowledge.ExternalSecurityStateToken = text3;
						}
						else
						{
							this.m_syncKnowledge.ExternalSecurityStateToken = array[4];
						}
					}
					if (this.m_version >= 3)
					{
						if (array.Length < 6)
						{
							throw new FormatException("SyncTokenVersion3 requires 6 parts");
						}
						string text4 = array[5];
						if (string.IsNullOrEmpty(text4))
						{
							throw new FormatException("Missing SyncKnowledgeFlags");
						}
						this.m_syncKnowledge.Flags = this.ParseSyncKnowledgeFlags(text4);
					}
					if (this.m_tokenType == SyncTokenFormat.SPQuery && string.IsNullOrEmpty(this.RawPageToken))
					{
						this.m_tokenType = SyncTokenFormat.SPChangeQuery;
					}
					break;
				default:
					ULS.SendTraceTag(4485336U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.InternalParse: UnSupported SyncPaging format [{0}]", new object[] { this.m_originalSyncToken });
					throw new FormatException("UnSupported SyncPaging format");
				}
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(4485338U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.InternalParse: Invalid SyncTokenStr (format): [{0}] Exception: {1}", new object[] { this.m_originalSyncToken, ex });
				throw new SyncUnableToProcessQueryResultsException(4017, "SyncTokenStr is not well-formed", ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(5608779U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.InternalParse: Invalid SyncTokenStr (unknown): [{0}] Exception: {1}", new object[] { this.m_originalSyncToken, ex2 });
				throw new SyncUnableToProcessQueryResultsException(4017, "Invalid SyncTokenStr", ex2);
			}
		}

		// Token: 0x0601F558 RID: 128344 RVA: 0x00AC3AB8 File Offset: 0x00AC1CB8
		private SyncKnowledgeFlags ParseSyncKnowledgeFlags(string strFlags)
		{
			int num = 0;
			if (!int.TryParse(strFlags, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out num))
			{
				throw new FormatException("Invalid SyncKnowledgeFlags");
			}
			return (SyncKnowledgeFlags)num;
		}

		// Token: 0x0601F559 RID: 128345 RVA: 0x00AC3AEC File Offset: 0x00AC1CEC
		public static string GetEncodedString(SyncToken syncTokenObject, bool emitPermissions = false)
		{
			string text = null;
			string text2 = ((syncTokenObject.RawChangeToken != null) ? syncTokenObject.RawChangeToken.ToString() : string.Empty);
			int tokenType = (int)syncTokenObject.TokenType;
			switch (syncTokenObject.TokenType)
			{
			case SyncTokenFormat.NoToken:
				ULS.SendTraceTag(4485339U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.GetEncodedString: Internal Error: Missing RawChangeToken Value");
				throw new SyncServerException("SyncToken Format not supported");
			case SyncTokenFormat.SPQuery:
			case SyncTokenFormat.SPChangeQuery:
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "{0};#{1};#{2};#{3};#{4};#{5}", new object[]
				{
					3,
					tokenType,
					text2 ?? string.Empty,
					syncTokenObject.RawPageToken ?? string.Empty,
					SPHttpUtility.UrlKeyValueEncode(syncTokenObject.SyncKnowledge.ExternalSecurityStateToken),
					((int)syncTokenObject.SyncKnowledge.Flags).ToString("X")
				});
				ULS.SendTraceTag(4215839U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncPageKnowledge Output: " + syncTokenObject.TokenType.ToString() + "- PageToken:[{0}] HasMoreData:[{1}] MaxItemCount:[{2}] NumItemsReturnedFromQuery:[{3}]", new object[] { text3, syncTokenObject.HasMoreData, syncTokenObject.MaxItemCount, syncTokenObject.NumItemsReturned });
				if (!string.IsNullOrEmpty(text3))
				{
					text = SPHttpUtility.UrlPathEncode(text3, false);
				}
				return text;
			}
			}
			ULS.SendTraceTag(4485340U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.GetEncodedString: Invalid Sync Paging format: [{0}]", new object[] { syncTokenObject.TokenType });
			throw new SyncBadRequestException("Invalid Sync Paging format");
		}

		// Token: 0x0601F55A RID: 128346 RVA: 0x00AC3CA7 File Offset: 0x00AC1EA7
		public IPagingKnowledge GetPageKnowledge(PagingKnowledgeType pagingKnowledgeType)
		{
			return SyncToken.GetPageKnowledge(pagingKnowledgeType, this);
		}

		// Token: 0x0601F55B RID: 128347 RVA: 0x00AC3CB0 File Offset: 0x00AC1EB0
		private static IPagingKnowledge GetPageKnowledge(PagingKnowledgeType pagingKnowledgeType, SyncToken syncTokenObject)
		{
			if (pagingKnowledgeType == PagingKnowledgeType.SyncPaging)
			{
				return new SyncPageKnowledge(syncTokenObject.RawChangeToken, syncTokenObject.RawPageToken, syncTokenObject.MaxItemCount);
			}
			if (pagingKnowledgeType == PagingKnowledgeType.ChangeLogPaging)
			{
				return new ChangeLogPageKnowledge(syncTokenObject.RawChangeToken, syncTokenObject.RawPageToken, syncTokenObject.MaxItemCount);
			}
			ULS.SendTraceTag(4485341U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncToken.GetPageKnowledge: Invalid PagingKnowledgeType: [{0}]", new object[] { pagingKnowledgeType });
			throw new SyncBadRequestException("Invalid SyncPaging format");
		}

		// Token: 0x04019C06 RID: 105478
		private string m_originalSyncToken;

		// Token: 0x04019C07 RID: 105479
		private bool m_parsingRequired;

		// Token: 0x04019C08 RID: 105480
		private int m_version = -1;

		// Token: 0x04019C09 RID: 105481
		private SPChangeToken m_rawChangeToken;

		// Token: 0x04019C0A RID: 105482
		private string m_rawPageToken;

		// Token: 0x04019C0B RID: 105483
		private SyncTokenFormat m_tokenType;

		// Token: 0x04019C0C RID: 105484
		private SyncKnowledge m_syncKnowledge = new SyncKnowledge();

		// Token: 0x04019C0D RID: 105485
		private static readonly Guid AllowDecodeOfExternalSecurityStateTokenKillSwitch = Guid.Parse("47c999b7-6408-492f-b955-bc0c69340c13");

		// Token: 0x02003472 RID: 13426
		private enum SyncTokenParts
		{
			// Token: 0x04019C13 RID: 105491
			Version,
			// Token: 0x04019C14 RID: 105492
			TokenType,
			// Token: 0x04019C15 RID: 105493
			RawChangeToken,
			// Token: 0x04019C16 RID: 105494
			RawPageKnowledge,
			// Token: 0x04019C17 RID: 105495
			ExternalSecurityStateToken,
			// Token: 0x04019C18 RID: 105496
			SyncKnowledgeFlags
		}
	}
}
