#define DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using _003CCppImplementationDetails_003E;
using ATL;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Security;
using Microsoft.Office.Server.Search.Monitoring;
using Microsoft.Office.Server.Search.Query.LanguageResources;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class QueryInternal : ISearchQueryServiceApplication, IDisposable
{
	internal static string s_HiddenConstraints = "HiddenConstraint";

	internal static string s_Culture = "Culture";

	internal static string s_EnableStemming = "EnableStemming";

	internal static string s_EnablePhonetic = "EnablePhonetic";

	internal static string s_EnableNicknames = "EnableNicknames";

	internal static string s_IgnoreAllNoiseQuery = "IgnoreAllNoiseQuery";

	internal static string s_SummaryLength = "SummaryLength";

	internal static string s_KeywordInclusion = "KeywordInclusion";

	internal static string s_QueryText = "QueryText";

	internal static string s_TrimDuplicates = "TrimDuplicate";

	internal static string s_Site = "Site";

	internal static string s_QueryString = "QueryString";

	internal static string s_KeywordType = "KeywordType";

	private static CommandCreator s_cmdCreator = null;

	private string m_strAppName;

	private SearchServiceApplication m_pSearchApp;

	private QueryProperties m_QueryProperties;

	private Dictionary<string, string> m_QueryTokens;

	private ArrayList m_wbQueryTokens;

	private string m_pLastQueryToken;

	internal CultureInfo ParsingCulture => (!m_QueryProperties.Culture.IsNeutralCulture) ? m_QueryProperties.Culture : CultureInfo.InvariantCulture;

	public PagingCookie PagingCookie
	{
		get
		{
			return PagingCookieCache.Instance.PagingCookie;
		}
		set
		{
			PagingCookieCache.Instance.PagingCookie = value;
		}
	}

	public SearchServiceApplication SearchApplication => m_pSearchApp;

	public QueryProperties QueryProperties
	{
		get
		{
			return m_QueryProperties;
		}
		set
		{
			m_QueryProperties = value;
		}
	}

	public string Application => m_strAppName;

	internal static CommandCreator CmdCreator => s_cmdCreator;

	internal QueryInternal(SearchServiceApplication searchApp)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApp");
		}
		m_pSearchApp = searchApp;
		FinishConstruction(searchApp.ApplicationName);
	}

	internal QueryInternal(string strApp)
	{
		m_pSearchApp = null;
		FinishConstruction(strApp);
	}

	protected QueryInternal()
	{
	}

	public virtual string GetSearchTerms(KeywordQueryProperties A_0)
	{
		throw new NotSupportedException();
	}

	public virtual KeywordsInterpretation GetKeywordsInterpretation(KeywordQueryProperties A_0)
	{
		throw new NotSupportedException();
	}

	public abstract ResultTableCollection Execute();

	public virtual ResultTableCollection Execute(QueryProperties properties)
	{
		QueryProperties = properties;
		return Execute();
	}

	public PropertyInformation[] GetProperties()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		List<PropertyInformation> list = new List<PropertyInformation>();
		SecurityContext securityContext = null;
		try
		{
			securityContext = SecurityContext.RevertToSelf();
			IEnumerator enumerator = new Schema(m_pSearchApp).AllManagedProperties.GetEnumerator();
			while (enumerator.MoveNext())
			{
				ManagedProperty val = (ManagedProperty)enumerator.Current;
				Type type = null;
				ManagedDataType managedType = val.ManagedType;
				if ((int)managedType != 1)
				{
					if ((int)managedType != 2)
					{
						if ((int)managedType != 3)
						{
							if ((int)managedType != 4)
							{
								if ((int)managedType != 5)
								{
									if ((int)managedType == 6)
									{
										type = typeof(byte[]);
									}
								}
								else
								{
									type = typeof(bool);
								}
							}
							else
							{
								type = typeof(DateTime);
							}
						}
						else
						{
							type = typeof(double);
						}
					}
					else
					{
						type = typeof(long);
					}
				}
				else
				{
					type = typeof(string);
				}
				if (type != null && string.Compare(val.Name, "RankDetail", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
				{
					PropertyInformation item = new PropertyInformation(val.Name, val.Description, type, val.Retrievable, val.FullTextQueriable);
					list.Add(item);
				}
			}
		}
		finally
		{
			((IDisposable)securityContext)?.Dispose();
		}
		return list.ToArray();
	}

	public virtual PropertyInformation[] GetProperties(QueryProperties properties)
	{
		QueryProperties = properties;
		return GetProperties();
	}

	public ScopeInformation[] GetScopes()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		List<ScopeInformation> list = new List<ScopeInformation>();
		SecurityContext securityContext = null;
		try
		{
			securityContext = SecurityContext.RevertToSelf();
			ScopeCache scopeCache = ScopeCache.GetScopeCache(m_pSearchApp);
			IEnumerator enumerator = scopeCache.GetSharedScopes().GetEnumerator();
			while (enumerator.MoveNext())
			{
				ScopeInformation item = (ScopeInformation)enumerator.Current;
				list.Add(item);
			}
			if (m_QueryProperties.SiteId != Guid.Empty)
			{
				Guid siteId = m_QueryProperties.SiteId;
				IEnumerator enumerator2 = scopeCache.GetScopes(siteId).GetEnumerator();
				while (enumerator2.MoveNext())
				{
					ScopeInformation item2 = (ScopeInformation)enumerator2.Current;
					list.Add(item2);
				}
			}
		}
		finally
		{
			((IDisposable)securityContext)?.Dispose();
		}
		return list.ToArray();
	}

	public virtual ScopeInformation[] GetScopes(QueryProperties properties)
	{
		QueryProperties = properties;
		return GetScopes();
	}

	public QuerySuggestionResults GetQuerySuggestions(int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, [MarshalAs(UnmanagedType.U1)] bool fPreQuerySuggestions, [MarshalAs(UnmanagedType.U1)] bool fHitHighlighting, [MarshalAs(UnmanagedType.U1)] bool fCapitalizeFirstLetters, [MarshalAs(UnmanagedType.U1)] bool fPrefixMatchAllTerms, [MarshalAs(UnmanagedType.U1)] bool fZeroTermsSuggestions)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return new QuerySuggestions(this, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms, fZeroTermsSuggestions, m_pSearchApp).GetSuggestions();
	}

	public virtual StringCollection GetQuerySuggestions(QueryProperties A_0, int A_1, [MarshalAs(UnmanagedType.U1)] bool A_2, [MarshalAs(UnmanagedType.U1)] bool A_3, [MarshalAs(UnmanagedType.U1)] bool A_4)
	{
		return null;
	}

	public virtual QuerySuggestionResults GetQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, [MarshalAs(UnmanagedType.U1)] bool fPreQuerySuggestions, [MarshalAs(UnmanagedType.U1)] bool fHitHighlighting, [MarshalAs(UnmanagedType.U1)] bool fCapitalizeFirstLetters, [MarshalAs(UnmanagedType.U1)] bool fPrefixMatchAllTerms)
	{
		QueryProperties = properties;
		return GetQuerySuggestions(iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms, fZeroTermsSuggestions: false);
	}

	public virtual QuerySuggestionResults GetZeroTermsQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, [MarshalAs(UnmanagedType.U1)] bool fCapitalizeFirstLetters)
	{
		QueryProperties = properties;
		return GetQuerySuggestions(iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions: true, fHitHighlighting: false, fCapitalizeFirstLetters, fPrefixMatchAllTerms: false, fZeroTermsSuggestions: true);
	}

	public virtual QueryAutoCompletionResults GetQueryCompletions(QueryProperties A_0, int A_1, string A_2, int A_3)
	{
		throw new NotSupportedException();
	}

	public unsafe HighlightedString[] HighlightStringValue(string[] strValues, uint[] arrPids, [MarshalAs(UnmanagedType.U1)] bool fLastTermByPrefix, [MarshalAs(UnmanagedType.U1)] bool fQuerySuggestions, [MarshalAs(UnmanagedType.U1)] bool fAllTermsByPrefix, IMSSSummarizer* pSummarizer)
	{
		WordBreaker wordBreaker = CreateWordBreaker(fQuerySuggestions);
		int num = strValues.Length;
		HighlightedString[] array = (HighlightedString[])(object)new HighlightedString[num];
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				wordBreaker.BreakText(strValues[num2]);
				ArrayList tokens = wordBreaker.GetTokens();
				if (pSummarizer != null)
				{
					array[num2] = HighlightStringValueSummarizer(strValues[num2], arrPids[num2], tokens, pSummarizer);
				}
				else
				{
					array[num2] = HighlightStringValueTokens(strValues[num2], tokens, wordBreaker, fLastTermByPrefix, fAllTermsByPrefix);
				}
				num2++;
			}
			while (num2 < (nint)strValues.LongLength);
		}
		return array;
	}

	public unsafe HighlightedString HighlightStringValue(string strValue, uint pid, [MarshalAs(UnmanagedType.U1)] bool fLastTermByPrefix, [MarshalAs(UnmanagedType.U1)] bool fQuerySuggestions, [MarshalAs(UnmanagedType.U1)] bool fAllTermsByPrefix, IMSSSummarizer* pSummarizer)
	{
		return HighlightStringValue(new string[1] { strValue }, new uint[1] { pid }, fLastTermByPrefix, fQuerySuggestions, fAllTermsByPrefix, pSummarizer)[0];
	}

	public unsafe HighlightedString HighlightStringValue(string strValue, [MarshalAs(UnmanagedType.U1)] bool fLastTermByPrefix, [MarshalAs(UnmanagedType.U1)] bool fQuerySuggestions, [MarshalAs(UnmanagedType.U1)] bool fAllTermsByPrefix)
	{
		//IL_000e: Expected I, but got I8
		return HighlightStringValue(strValue, 0u, fLastTermByPrefix, fQuerySuggestions, fAllTermsByPrefix, null);
	}

	public unsafe virtual HighlightedString HighlightStringValue(QueryProperties properties, string strValue, [MarshalAs(UnmanagedType.U1)] bool fLastTermByPrefix)
	{
		//IL_0014: Expected I, but got I8
		QueryProperties = properties;
		return HighlightStringValue(strValue, 0u, fLastTermByPrefix, fQuerySuggestions: false, fAllTermsByPrefix: false, null);
	}

	public unsafe virtual HighlightedString HighlightStringValueQuerySuggestions(QueryProperties properties, string strValue, [MarshalAs(UnmanagedType.U1)] bool fLastTermByPrefix)
	{
		//IL_0014: Expected I, but got I8
		QueryProperties = properties;
		return HighlightStringValue(strValue, 0u, fLastTermByPrefix, fQuerySuggestions: true, fAllTermsByPrefix: false, null);
	}

	public virtual int[] GetClickFrequenciesForUrl(string A_0, DateTime A_1)
	{
		throw new InvalidOperationException();
	}

	public virtual string[] GetTopQueryStringsForUrl(string A_0, int A_1)
	{
		throw new InvalidOperationException();
	}

	public virtual void RecordClick(QueryInfo Info)
	{
		if (Info == null)
		{
			throw new ArgumentNullException("Info");
		}
		Info.QueryString = QueryLogger.NormalizeQueryString(Info.QueryString);
		QueryLogger.RecordClick(SearchApplication, Info);
	}

	public virtual void RecordPageClick(QueryLogPageClick click, QueryLogImmediacyInfo immediacy)
	{
		if (click == null)
		{
			throw new ArgumentNullException("click");
		}
		QueryLogger.RecordPageClick(SearchApplication, click, immediacy);
	}

	public virtual SearchServiceApplicationInfo GetSearchServiceApplicationInfo()
	{
		return SearchApplication.GetSearchServiceApplicationInfo();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public virtual bool RecordUIQueryDoneEvent(UIQueryLatencyDataBuffer A_0)
	{
		throw new InvalidOperationException();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public virtual bool RecordWebPartQueryDoneEvent(WebPartQueryLatencyDataBuffer A_0)
	{
		throw new InvalidOperationException();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public virtual bool RecordOMQueryDoneEvent(OMQueryLatencyDataBuffer A_0)
	{
		throw new InvalidOperationException();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public virtual bool RecordQueryErrorEvent(QueryErrorDataBuffer A_0)
	{
		throw new InvalidOperationException();
	}

	public virtual List<Uri> GetImsEndpointAddresses()
	{
		throw new NotSupportedException();
	}

	public virtual int IsUrlMappingCached(Guid A_0, SPUrlZone A_1)
	{
		throw new NotSupportedException();
	}

	public virtual int IsUrlMappingCachedWithHash(Guid A_0, SPUrlZone A_1, string A_2)
	{
		throw new NotSupportedException();
	}

	public virtual IAzureApiConfiguration GetAzureApiConfiguration()
	{
		throw new NotSupportedException();
	}

	private void _007EQueryInternal()
	{
	}

	public abstract QueryProperties CreateQueryProperties();

	internal unsafe virtual void SetProperties(ICommandProperties* pICmdProps)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected I4, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Invalid comparison between Unknown and I4
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected I4, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected I4, but got Unknown
		//IL_02e7: Expected I4, but got I8
		//IL_033f: Expected I4, but got I8
		//IL_03af: Expected I4, but got I8
		//IL_041f: Expected I4, but got I8
		//IL_048f: Expected I4, but got I8
		//IL_0500: Expected I4, but got I8
		//IL_0571: Expected I4, but got I8
		//IL_05e2: Expected I4, but got I8
		//IL_0653: Expected I4, but got I8
		//IL_06c4: Expected I4, but got I8
		//IL_073d: Expected I4, but got I8
		//IL_0796: Expected I4, but got I8
		//IL_07e3: Expected I4, but got I8
		//IL_083a: Expected I4, but got I8
		//IL_089d: Expected I4, but got I8
		//IL_0918: Expected I4, but got I8
		//IL_0993: Expected I4, but got I8
		//IL_0a0e: Expected I4, but got I8
		//IL_0a89: Expected I4, but got I8
		//IL_0afa: Expected I4, but got I8
		//IL_0b6b: Expected I4, but got I8
		//IL_0c2b: Expected I4, but got I8
		//IL_0cb2: Expected I4, but got I8
		//IL_0cc2: Expected I, but got I8
		//IL_0cea: Expected I, but got I8
		//IL_0d02: Expected I, but got I8
		//IL_0d1a: Expected I, but got I8
		//IL_0d32: Expected I, but got I8
		//IL_0d4a: Expected I, but got I8
		ref byte reference = ref *(byte*)m_QueryProperties.Culture.Name;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			ref byte reference2 = ref *(byte*)((!(m_QueryProperties.SiteId != Guid.Empty)) ? "" : m_QueryProperties.SiteId.ToString());
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
			{
				reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
			}
			fixed (char* ptr2 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference2))
			{
				ref byte reference3 = ref *(byte*)m_QueryProperties.RankingModelId;
				if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3) != null)
				{
					reference3 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference3)));
				}
				fixed (char* ptr3 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference3))
				{
					ref byte reference4 = ref *(byte*)ULS.CorrelationGetVisibleID().ToString();
					if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference4) != null)
					{
						reference4 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference4)));
					}
					fixed (char* ptr4 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference4))
					{
						char* pSrc = ptr;
						char* pSrc2 = ptr2;
						char* pSrc3 = ptr3;
						char* pSrc4 = ptr4;
						System.Runtime.CompilerServices.Unsafe.SkipInit(out CComBSTR cComBSTR);
						global::_003CModule_003E.ATL_002ECComBSTR_002E_007Bctor_007D(&cComBSTR, pSrc);
						try
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out CComBSTR cComBSTR2);
							global::_003CModule_003E.ATL_002ECComBSTR_002E_007Bctor_007D(&cComBSTR2, pSrc2);
							try
							{
								System.Runtime.CompilerServices.Unsafe.SkipInit(out CComBSTR cComBSTR3);
								global::_003CModule_003E.ATL_002ECComBSTR_002E_007Bctor_007D(&cComBSTR3, pSrc3);
								try
								{
									System.Runtime.CompilerServices.Unsafe.SkipInit(out CComBSTR cComBSTR4);
									global::_003CModule_003E.ATL_002ECComBSTR_002E_007Bctor_007D(&cComBSTR4, pSrc4);
									try
									{
										uint num = (uint)(int)m_QueryProperties.ResultTypes;
										uint timeout = (uint)m_QueryProperties.Timeout;
										int ignoreAllNoiseQuery = (m_QueryProperties.IgnoreAllNoiseQuery ? 1 : 0);
										uint totalRowsExactMinimum = (uint)m_QueryProperties.TotalRowsExactMinimum;
										uint startRow = (uint)m_QueryProperties.StartRow;
										uint rowLimit = (uint)m_QueryProperties.RowLimit;
										uint summaryLength = (uint)m_QueryProperties.SummaryLength;
										int num2 = (((int)m_QueryProperties.KeywordInclusion == 1) ? 1 : 0);
										int enableStemming = (m_QueryProperties.EnableStemming ? 1 : 0);
										int enablePhonetic = (m_QueryProperties.EnablePhonetic ? 1 : 0);
										int enableNicknames = (m_QueryProperties.EnableNicknames ? 1 : 0);
										int trimDuplicates = (m_QueryProperties.TrimDuplicates ? 1 : 0);
										uint num3 = (uint)(int)m_QueryProperties.Hint;
										uint num4 = (uint)(int)m_QueryProperties.AlertInfo.ChangeType;
										double num5 = 0.0;
										if (m_QueryProperties.AlertInfo.LastUpdateTime != DateTime.MinValue)
										{
											long num6 = m_QueryProperties.AlertInfo.LastUpdateTime.ToFileTime();
											System.Runtime.CompilerServices.Unsafe.SkipInit(out global::_FILETIME fILETIME);
											System.Runtime.CompilerServices.Unsafe.As<global::_FILETIME, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref fILETIME, 4)) = (int)(num6 >> 32);
											*(int*)(&fILETIME) = (int)num6;
											System.Runtime.CompilerServices.Unsafe.SkipInit(out _SYSTEMTIME sYSTEMTIME);
											if (global::_003CModule_003E.FileTimeToSystemTime(&fILETIME, &sYSTEMTIME) == 0)
											{
												uint lastError = global::_003CModule_003E.GetLastError();
												Marshal.ThrowExceptionForHR(((int)lastError > 0) ? ((int)(lastError & 0xFFFF) | -2147024896) : ((int)lastError));
											}
											if (global::_003CModule_003E.SystemTimeToVariantTime(&sYSTEMTIME, &num5) == 0)
											{
												uint lastError2 = global::_003CModule_003E.GetLastError();
												Marshal.ThrowExceptionForHR(((int)lastError2 > 0) ? ((int)(lastError2 & 0xFFFF) | -2147024896) : ((int)lastError2));
											}
										}
										ref byte reference5 = ref *(byte*)((m_QueryProperties.PersonalizationData == null) ? "" : m_QueryProperties.PersonalizationData.UserId.ToString());
										if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference5) != null)
										{
											reference5 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference5)));
										}
										fixed (char* pSrc5 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference5))
										{
											System.Runtime.CompilerServices.Unsafe.SkipInit(out CComBSTR cComBSTR5);
											global::_003CModule_003E.ATL_002ECComBSTR_002E_007Bctor_007D(&cComBSTR5, pSrc5);
											try
											{
												System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040 _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040);
												*(int*)(&_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040) = 5;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 4)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 8)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 16), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 48)) = 11;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 50)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 52)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 54)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 56)) = -1L;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 64), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 72)) = 6;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 76)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 80)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 88), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 120)) = 3;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 122)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 124)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 126)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 128)) = totalRowsExactMinimum;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 136), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 144)) = 7;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 148)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 152)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 160), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 192)) = 3;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 194)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 196)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 198)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 200)) = num;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 208), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 216)) = 8;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 220)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 224)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 232), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 264)) = 8;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 266)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 268)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 270)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 272)) = *(long*)(&cComBSTR2);
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 280), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 288)) = 3;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 292)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 296)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 304), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 336)) = 3;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 338)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 340)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 342)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 344)) = startRow;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 352), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 360)) = 9;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 364)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 368)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 376), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 408)) = 3;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 410)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 412)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 414)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 416)) = summaryLength;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 424), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 432)) = 11;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 436)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 440)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 448), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 480)) = 7;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 482)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 484)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 486)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 488)) = (ulong)num5;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 496), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 504)) = 12;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 508)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 512)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 520), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 552)) = 3;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 554)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 556)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 558)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 560)) = num4;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 568), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 576)) = 14;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 580)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 584)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 592), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 624)) = 3;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 626)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 628)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 630)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 632)) = num3;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 640), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 648)) = 16;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 652)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 656)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 664), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 696)) = 8;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 698)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 700)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 702)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 704)) = *(long*)(&cComBSTR4);
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 712), 0, 8);
												byte condition = ((System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 432)) == 11) ? ((byte)1) : ((byte)0));
												ULS.AssertTag(1651650931u, ULSCat.msoulscat_SEARCH_Query, condition != 0);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040, 488)) = num5;
												System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040 _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040);
												*(int*)(&_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040) = 34;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 4)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 8)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 16), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 48)) = 3;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 50)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 52)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 54)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 56)) = timeout;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 64), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 72)) = 73;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 76)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 80)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 88), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 120)) = 3;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 122)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 124)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 126)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 128)) = rowLimit;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040, 136), 0, 8);
												System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040 _0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040);
												*(int*)(&_0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040) = 3;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, 4)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, 8)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, 16), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, 48)) = 8;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, 50)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, 52)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, 54)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, 56)) = *(long*)(&cComBSTR);
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040, 64), 0, 8);
												System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040 _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040);
												*(int*)(&_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040) = 5;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 4)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 8)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 16), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 48)) = 11;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 50)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 52)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 54)) = 0;
												int num7 = -1;
												if (ignoreAllNoiseQuery == 0)
												{
													num7 = ~num7;
												}
												short num8 = (short)num7;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 56)) = num8;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 64), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 72)) = 13;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 76)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 80)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 88), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 120)) = 11;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 122)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 124)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 126)) = 0;
												int num9 = -1;
												if (enableStemming == 0)
												{
													num9 = ~num9;
												}
												short num10 = (short)num9;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 128)) = num10;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 136), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 144)) = 14;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 148)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 152)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 160), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 192)) = 11;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 194)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 196)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 198)) = 0;
												int num11 = -1;
												if (enablePhonetic == 0)
												{
													num11 = ~num11;
												}
												short num12 = (short)num11;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 200)) = num12;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 208), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 216)) = 15;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 220)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 224)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 232), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 264)) = 11;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 266)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 268)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 270)) = 0;
												int num13 = -1;
												if (enableNicknames == 0)
												{
													num13 = ~num13;
												}
												short num14 = (short)num13;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 272)) = num14;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 280), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 288)) = 16;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 292)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 296)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 304), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 336)) = 11;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 338)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 340)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 342)) = 0;
												int num15 = -1;
												if (trimDuplicates == 0)
												{
													num15 = ~num15;
												}
												short num16 = (short)num15;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 344)) = num16;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 352), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 360)) = 12;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 364)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 368)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 376), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 408)) = 11;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 410)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 412)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 414)) = 0;
												int num17 = -1;
												if (num2 == 0)
												{
													num17 = ~num17;
												}
												short num18 = (short)num17;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 416)) = num18;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 424), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 432)) = 17;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 436)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 440)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 448), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 480)) = 8;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 482)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 484)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 486)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 488)) = *(long*)(&cComBSTR3);
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 496), 0, 8);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 504)) = 18;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 508)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 512)) = 0;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 520), ref global::_003CModule_003E.DB_NULLID, 32);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 552)) = 8;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 554)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 556)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 558)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 560)) = *(long*)(&cComBSTR5);
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlock(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040, 568), 0, 8);
												System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040 _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040);
												*(long*)(&_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040) = (nint)(&_0024ArrayType_0024_0024_0024BY09UtagDBPROP_0040_0040);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 8)) = 10;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 12), ref global::_003CModule_003E.DBPROPSET_NLCOMMAND, 16);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 32)) = (nint)(&_0024ArrayType_0024_0024_0024BY01UtagDBPROP_0040_0040);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 40)) = 2;
												// IL cpblk instruction
												System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 44), ref global::_003CModule_003E.DBPROPSET_ROWSET, 16);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 64)) = (nint)(&_0024ArrayType_0024_0024_0024BY00UtagDBPROP_0040_0040);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 72)) = 1;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 76)) = -1435572560;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 80)) = -6104;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 82)) = 4560;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 84)) = -78;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 85)) = 62;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 86)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 87)) = -86;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 88)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 89)) = 71;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 90)) = -4;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 91)) = 1;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlockUnaligned(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 92), 0, 4);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 96)) = (nint)(&_0024ArrayType_0024_0024_0024BY07UtagDBPROP_0040_0040);
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 104)) = 8;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 108)) = -1481869331;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 112)) = -1833;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, short>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 114)) = 4558;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 116)) = -89;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 117)) = -104;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 118)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 119)) = 32;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 120)) = -8;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 121)) = 0;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 122)) = sbyte.MinValue;
												System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 123)) = 37;
												// IL initblk instruction
												System.Runtime.CompilerServices.Unsafe.InitBlockUnaligned(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040, 124), 0, 4);
												int num19 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, tagDBPROPSET*, int>)(*(ulong*)(*(long*)pICmdProps + 32)))((nint)pICmdProps, 4u, (tagDBPROPSET*)(&_0024ArrayType_0024_0024_0024BY03UtagDBPROPSET_0040_0040));
												if (num19 < 0)
												{
													Marshal.ThrowExceptionForHR(num19);
												}
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComBSTR*, void>)(&global::_003CModule_003E.ATL_002ECComBSTR_002E_007Bdtor_007D), &cComBSTR5);
												throw;
											}
											global::_003CModule_003E.SysFreeString((char*)(*(ulong*)(&cComBSTR5)));
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComBSTR*, void>)(&global::_003CModule_003E.ATL_002ECComBSTR_002E_007Bdtor_007D), &cComBSTR4);
										throw;
									}
									global::_003CModule_003E.SysFreeString((char*)(*(ulong*)(&cComBSTR4)));
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComBSTR*, void>)(&global::_003CModule_003E.ATL_002ECComBSTR_002E_007Bdtor_007D), &cComBSTR3);
									throw;
								}
								global::_003CModule_003E.SysFreeString((char*)(*(ulong*)(&cComBSTR3)));
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComBSTR*, void>)(&global::_003CModule_003E.ATL_002ECComBSTR_002E_007Bdtor_007D), &cComBSTR2);
								throw;
							}
							global::_003CModule_003E.SysFreeString((char*)(*(ulong*)(&cComBSTR2)));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComBSTR*, void>)(&global::_003CModule_003E.ATL_002ECComBSTR_002E_007Bdtor_007D), &cComBSTR);
							throw;
						}
						global::_003CModule_003E.SysFreeString((char*)(*(ulong*)(&cComBSTR)));
					}
				}
			}
		}
	}

	public unsafe void GetResults(IMSSMultipleDataReader* pIMultiDataReader, ResultTableCollection result)
	{
		//IL_0004: Expected I8, but got I
		//IL_0025: Expected I, but got I8
		//IL_0013: Expected I, but got I8
		//IL_0057: Expected I, but got I8
		//IL_0078: Expected I, but got I8
		//IL_00b5: Expected I, but got I8
		//IL_00fa: Expected I, but got I8
		//IL_018c: Expected I, but got I8
		//IL_014d: Expected I, but got I8
		//IL_01be: Expected I, but got I8
		//IL_01df: Expected I, but got I8
		//IL_026e: Expected I, but got I8
		//IL_023b: Expected I, but got I8
		//IL_0306: Expected I, but got I8
		//IL_03db: Expected I, but got I8
		//IL_0481: Expected I, but got I8
		//IL_044d: Expected I, but got I8
		//IL_052d: Expected I, but got I8
		//IL_04f1: Expected I, but got I8
		//IL_05bf: Expected I, but got I8
		//IL_0584: Expected I, but got I8
		//IL_05a2: Expected I, but got I8
		//IL_0612: Expected I, but got I8
		//IL_0649: Expected I, but got I8
		//IL_0668: Expected I, but got I8
		//IL_0668: Expected I, but got I8
		//IL_068d: Expected I, but got I8
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Expected O, but got Unknown
		//IL_06b0: Expected I, but got I8
		//IL_06c0: Expected I, but got I8
		//IL_06ec: Expected I, but got I8
		//IL_06ec: Expected I, but got I8
		//IL_070a: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIMSSMultipleDataReader_003E cComPtr_003CIMSSMultipleDataReader_003E);
		*(long*)(&cComPtr_003CIMSSMultipleDataReader_003E) = (nint)pIMultiDataReader;
		if (pIMultiDataReader != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pIMultiDataReader + 8)))((nint)pIMultiDataReader);
		}
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out tagPROPVARIANT* ptr);
			int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagMSS_PROPERTY, tagPROPVARIANT**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 32)))((nint)pIMultiDataReader, (tagMSS_PROPERTY)12, &ptr);
			string errDescription;
			if (num < 0)
			{
				errDescription = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2947), errDescription);
				Marshal.ThrowExceptionForHR(num);
			}
			IntPtr ptr2 = new IntPtr((void*)(*(ulong*)((ulong)(nint)ptr + 8uL)));
			errDescription = Marshal.PtrToStringAuto(ptr2);
			result.QueryMachine = errDescription;
			int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagMSS_PROPERTY, tagPROPVARIANT**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 32)))((nint)pIMultiDataReader, (tagMSS_PROPERTY)2, &ptr);
			if (num2 < 0)
			{
				errDescription = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2947), errDescription);
				Marshal.ThrowExceptionForHR(num2);
			}
			int num3 = *(int*)((ulong)(nint)ptr + 8uL);
			int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagMSS_PROPERTY, tagPROPVARIANT**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 32)))((nint)pIMultiDataReader, (tagMSS_PROPERTY)6, &ptr);
			if (num4 < 0)
			{
				string errDescription2 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2947), errDescription2);
				Marshal.ThrowExceptionForHR(num4);
			}
			int databaseTime = *(int*)((ulong)(nint)ptr + 8uL);
			result.DatabaseTime = databaseTime;
			int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagMSS_PROPERTY, tagPROPVARIANT**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 32)))((nint)pIMultiDataReader, (tagMSS_PROPERTY)0, &ptr);
			if (num5 < 0)
			{
				string errDescription3 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2947), errDescription3);
				Marshal.ThrowExceptionForHR(num5);
			}
			int num6 = *(int*)((ulong)(nint)ptr + 8uL);
			string[] array = new string[num6];
			uint num7 = 0u;
			if (0u < (uint)num6)
			{
				do
				{
					IntPtr ptr3 = new IntPtr((void*)(*(ulong*)((long)num7 * 8L + *(long*)((ulong)(nint)ptr + 16uL))));
					array[num7] = Marshal.PtrToStringAuto(ptr3);
					num7++;
				}
				while (num7 < (uint)(*(int*)((ulong)(nint)ptr + 8uL)));
			}
			result.IgnoredNoiseWords = array;
			result.SearchApp = m_pSearchApp;
			int num8 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagMSS_PROPERTY, tagPROPVARIANT**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 32)))((nint)pIMultiDataReader, (tagMSS_PROPERTY)1, &ptr);
			string errDescription4;
			if (num8 < 0)
			{
				errDescription4 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2947), errDescription4);
				Marshal.ThrowExceptionForHR(num8);
			}
			IntPtr ptr4 = new IntPtr((void*)(*(ulong*)((ulong)(nint)ptr + 8uL)));
			errDescription4 = Marshal.PtrToStringAuto(ptr4);
			result.SetSpellingSuggestion(errDescription4);
			int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagMSS_PROPERTY, tagPROPVARIANT**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 32)))((nint)pIMultiDataReader, (tagMSS_PROPERTY)7, &ptr);
			ResultDefinition[] array2 = null;
			if (num9 < 0)
			{
				string errDescription5 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2947), errDescription5);
				Marshal.ThrowExceptionForHR(num9);
			}
			uint num10 = 0u;
			if (ptr != null)
			{
				num6 = *(int*)((ulong)(nint)ptr + 8uL);
				num10 = (uint)num6;
				array2 = (ResultDefinition[])(object)new ResultDefinition[num6];
				uint num11 = 0u;
				if (0u < (uint)num6)
				{
					do
					{
						IntPtr ptr5 = new IntPtr((void*)(*(ulong*)((long)num11 * 8L + *(long*)((ulong)(nint)ptr + 16uL))));
						array2[num11].Sentence = Marshal.PtrToStringAuto(ptr5);
						num11++;
					}
					while (num11 < (uint)(*(int*)((ulong)(nint)ptr + 8uL)));
				}
			}
			int num12 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagMSS_PROPERTY, tagPROPVARIANT**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 32)))((nint)pIMultiDataReader, (tagMSS_PROPERTY)8, &ptr);
			if (num12 < 0)
			{
				string errDescription6 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2947), errDescription6);
				Marshal.ThrowExceptionForHR(num12);
			}
			if (ptr == null)
			{
				if (num10 == 0)
				{
					goto IL_02a4;
				}
			}
			else if (num10 == (uint)(*(int*)((ulong)(nint)ptr + 8uL)))
			{
				goto IL_02a4;
			}
			byte condition = 0;
			goto IL_02ac;
			IL_04b7:
			byte condition2 = 1;
			goto IL_04bf;
			IL_0419:
			byte condition3;
			ULS.AssertTag(1651650935u, ULSCat.msoulscat_SEARCH_Query, condition3 != 0);
			if (ptr != null)
			{
				uint num13 = 0u;
				if (0u < (uint)(*(int*)((ulong)(nint)ptr + 8uL)))
				{
					do
					{
						IntPtr ptr6 = new IntPtr((void*)(*(ulong*)((long)num13 * 8L + *(long*)((ulong)(nint)ptr + 16uL))));
						array2[num13].DocHref = Marshal.PtrToStringAuto(ptr6);
						num13++;
					}
					while (num13 < (uint)(*(int*)((ulong)(nint)ptr + 8uL)));
				}
			}
			int num14 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagMSS_PROPERTY, tagPROPVARIANT**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 32)))((nint)pIMultiDataReader, (tagMSS_PROPERTY)11, &ptr);
			if (num14 < 0)
			{
				string errDescription7 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2947), errDescription7);
				Marshal.ThrowExceptionForHR(num14);
			}
			if (ptr == null)
			{
				if (num10 == 0)
				{
					goto IL_04b7;
				}
			}
			else if (num10 == (uint)(*(int*)((ulong)(nint)ptr + 8uL)))
			{
				goto IL_04b7;
			}
			condition2 = 0;
			goto IL_04bf;
			IL_0411:
			condition3 = 1;
			goto IL_0419;
			IL_04bf:
			ULS.AssertTag(1651650936u, ULSCat.msoulscat_SEARCH_Query, condition2 != 0);
			if (ptr != null)
			{
				uint num15 = 0u;
				if (0u < (uint)(*(int*)((ulong)(nint)ptr + 8uL)))
				{
					do
					{
						IntPtr ptr7 = (IntPtr)(void*)(*(ulong*)((long)num15 * 8L + *(long*)((ulong)(nint)ptr + 16uL)));
						array2[num15].DocTitle = Marshal.PtrToStringAuto(ptr7);
						num15++;
					}
					while (num15 < (uint)(*(int*)((ulong)(nint)ptr + 8uL)));
				}
			}
			result.Definitions = array2;
			int num16 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagMSS_PROPERTY, tagPROPVARIANT**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 32)))((nint)pIMultiDataReader, (tagMSS_PROPERTY)3, &ptr);
			if (num16 < 0)
			{
				string errDescription8 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2947), errDescription8);
				Marshal.ThrowExceptionForHR(num16);
			}
			byte condition4 = ((*(int*)((ulong)(nint)ptr + 8uL) == 2) ? ((byte)1) : ((byte)0));
			ULS.AssertTag(1651650937u, ULSCat.msoulscat_SEARCH_Query, condition4 != 0);
			if ((uint)(*(int*)((ulong)(nint)ptr + 8uL)) > 1u)
			{
				IntPtr ptr8 = new IntPtr((void*)(*(ulong*)(*(ulong*)((ulong)(nint)ptr + 16uL))));
				result.KeywordTerm = Marshal.PtrToStringAuto(ptr8);
				IntPtr ptr9 = new IntPtr((void*)(*(ulong*)(*(long*)((ulong)(nint)ptr + 16uL) + 8)));
				result.KeywordDefinition = Marshal.PtrToStringAuto(ptr9);
			}
			int num17 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagMSS_PROPERTY, tagPROPVARIANT**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 32)))((nint)pIMultiDataReader, (tagMSS_PROPERTY)4, &ptr);
			if (num17 < 0)
			{
				string errDescription9 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2947), errDescription9);
				Marshal.ThrowExceptionForHR(num17);
			}
			int num18 = *(int*)((ulong)(nint)ptr + 8uL);
			string[] array3 = new string[num18];
			uint num19 = 0u;
			if (0u < (uint)num18)
			{
				do
				{
					IntPtr ptr10 = new IntPtr((void*)(*(ulong*)((long)num19 * 8L + *(long*)((ulong)(nint)ptr + 16uL))));
					array3[num19] = Marshal.PtrToStringAuto(ptr10);
					num19++;
				}
				while (num19 < (uint)(*(int*)((ulong)(nint)ptr + 8uL)));
			}
			result.QueryTerms = array3;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIMSSDataReader_003E cComPtr_003CIMSSDataReader_003E);
			*(long*)(&cComPtr_003CIMSSDataReader_003E) = 0L;
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IMSSDataReader**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 24)))((nint)pIMultiDataReader, (IMSSDataReader**)(&cComPtr_003CIMSSDataReader_003E)) == 0)
				{
					do
					{
						uint iResultsReturned = 0u;
						Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint*, int>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIMSSDataReader_003E)) + 32)))((nint)(*(long*)(&cComPtr_003CIMSSDataReader_003E)), &iResultsReturned));
						byte fTotalExact = ((num3 < m_QueryProperties.TotalRowsExactMinimum) ? ((byte)1) : ((byte)0));
						ResultTable val = new ResultTable(new ResultTableInternal((IMSSDataReader*)(*(ulong*)(&cComPtr_003CIMSSDataReader_003E)), (int)iResultsReturned, num3, fTotalExact != 0, this), m_QueryProperties.TimeZoneID);
						result.Add(val);
						global::_003CModule_003E.ATL_002ECComPtr_003CIMSSDataReader_003E_002E_003D(&cComPtr_003CIMSSDataReader_003E, null);
					}
					while (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IMSSDataReader**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 24)))((nint)pIMultiDataReader, (IMSSDataReader**)(&cComPtr_003CIMSSDataReader_003E)) == 0);
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIMSSDataReader_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIMSSDataReader_003E_002E_007Bdtor_007D), &cComPtr_003CIMSSDataReader_003E);
				throw;
			}
			if (*(long*)(&cComPtr_003CIMSSDataReader_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIMSSDataReader_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIMSSDataReader_003E)));
			}
			goto end_IL_0014;
			IL_0344:
			byte condition5;
			ULS.AssertTag(1651650933u, ULSCat.msoulscat_SEARCH_Query, condition5 != 0);
			if (ptr != null)
			{
				uint num20 = 0u;
				if (0u < (uint)(*(int*)((ulong)(nint)ptr + 8uL)))
				{
					do
					{
						array2[num20].TermLength = *(int*)((long)num20 * 4L + *(long*)((ulong)(nint)ptr + 16uL));
						byte condition6 = (byte)((array2[num20].TermLength + array2[num20].TermOffset <= array2[num20].Sentence.Length) ? 1 : 0);
						ULS.AssertTag(1651650934u, ULSCat.msoulscat_SEARCH_Query, condition6 != 0);
						num20++;
					}
					while (num20 < (uint)(*(int*)((ulong)(nint)ptr + 8uL)));
				}
			}
			int num21 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagMSS_PROPERTY, tagPROPVARIANT**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 32)))((nint)pIMultiDataReader, (tagMSS_PROPERTY)10, &ptr);
			if (num21 < 0)
			{
				string errDescription10 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2947), errDescription10);
				Marshal.ThrowExceptionForHR(num21);
			}
			if (ptr == null)
			{
				if (num10 == 0)
				{
					goto IL_0411;
				}
			}
			else if (num10 == (uint)(*(int*)((ulong)(nint)ptr + 8uL)))
			{
				goto IL_0411;
			}
			condition3 = 0;
			goto IL_0419;
			IL_02a4:
			condition = 1;
			goto IL_02ac;
			IL_033c:
			condition5 = 1;
			goto IL_0344;
			IL_02ac:
			ULS.AssertTag(1651650932u, ULSCat.msoulscat_SEARCH_Query, condition != 0);
			if (ptr != null)
			{
				uint num22 = 0u;
				if (0u < (uint)(*(int*)((ulong)(nint)ptr + 8uL)))
				{
					do
					{
						array2[num22].TermOffset = *(int*)((long)num22 * 4L + *(long*)((ulong)(nint)ptr + 16uL));
						num22++;
					}
					while (num22 < (uint)(*(int*)((ulong)(nint)ptr + 8uL)));
				}
			}
			int num23 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagMSS_PROPERTY, tagPROPVARIANT**, int>)(*(ulong*)(*(long*)pIMultiDataReader + 32)))((nint)pIMultiDataReader, (tagMSS_PROPERTY)9, &ptr);
			if (num23 < 0)
			{
				string errDescription11 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002EGetInternalErrorDescription();
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2947), errDescription11);
				Marshal.ThrowExceptionForHR(num23);
			}
			if (ptr == null)
			{
				if (num10 == 0)
				{
					goto IL_033c;
				}
			}
			else if (num10 == (uint)(*(int*)((ulong)(nint)ptr + 8uL)))
			{
				goto IL_033c;
			}
			condition5 = 0;
			goto IL_0344;
			end_IL_0014:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIMSSMultipleDataReader_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIMSSMultipleDataReader_003E_002E_007Bdtor_007D), &cComPtr_003CIMSSMultipleDataReader_003E);
			throw;
		}
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pIMultiDataReader + 16)))((nint)pIMultiDataReader);
	}

	public void ThrowIfUnSupportedTopologyForMSSExpress()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!SearchApplication.IsSupportedTopology)
		{
			global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002E_003FA0x1501880b_002ELogExecuteErr(StringResourceManager.GetString((LocStringId)2253), "Express: Unsupported topology");
			throw new UnSupportedTopologyException();
		}
	}

	public void ThrowIfProductExpired()
	{
		if (!SearchAdminUtils.IsMSSExpressSKU() && Licensing.HasExpired)
		{
			throw new ProductExpiredException(StringResourceManager.GetString((LocStringId)1430));
		}
	}

	public unsafe WordBreaker CreateWordBreaker([MarshalAs(UnmanagedType.U1)] bool fQuerySuggestions)
	{
		//IL_003b: Expected I, but got I8
		//IL_003b: Expected I, but got I8
		//IL_003b: Expected I, but got I8
		//IL_003b: Expected I, but got I8
		//IL_005a: Expected I, but got I8
		//IL_0081: Expected I, but got I8
		//IL_0081: Expected I, but got I8
		uint num = (uint)m_QueryProperties.Culture.LCID;
		if (fQuerySuggestions)
		{
			num = (IsLanguageCJK(num) ? 1033u : num);
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIGatherLanguageResourcePool2_003E cComPtr_003CIGatherLanguageResourcePool2_003E);
		*(long*)(&cComPtr_003CIGatherLanguageResourcePool2_003E) = 0L;
		WordBreaker result;
		try
		{
			_GetInterfaces(null, null, null, null, (IGatherLanguageResourcePool2**)(&cComPtr_003CIGatherLanguageResourcePool2_003E));
			byte fNoStemming = ((!m_QueryProperties.EnableStemming) ? ((byte)1) : ((byte)0));
			result = new WordBreaker((IGatherLanguageResourcePool2*)(*(ulong*)(&cComPtr_003CIGatherLanguageResourcePool2_003E)), m_strAppName, num, fNoStemming != 0);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIGatherLanguageResourcePool2_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIGatherLanguageResourcePool2_003E_002E_007Bdtor_007D), &cComPtr_003CIGatherLanguageResourcePool2_003E);
			throw;
		}
		if (*(long*)(&cComPtr_003CIGatherLanguageResourcePool2_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIGatherLanguageResourcePool2_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIGatherLanguageResourcePool2_003E)));
		}
		return result;
	}

	internal static void XMLEncode(string str, int iStart, int iLen, StringBuilder sbEncodedText)
	{
		int num = iStart + iLen;
		int num2 = iStart;
		if (iStart >= num)
		{
			return;
		}
		do
		{
			switch (str[num2])
			{
			default:
				sbEncodedText.Append(str[num2]);
				break;
			case 62:
				sbEncodedText.Append("&gt;");
				break;
			case 60:
				sbEncodedText.Append("&lt;");
				break;
			case 38:
				sbEncodedText.Append("&amp;");
				break;
			case 34:
				sbEncodedText.Append("&quot;");
				break;
			}
			num2++;
		}
		while (num2 < num);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool IsLanguageCJK(uint locale)
	{
		int num = (int)(locale & 0x3FF);
		if (num != 4 && num != 17 && num != 18)
		{
			return false;
		}
		return true;
	}

	internal unsafe HighlightedString HighlightStringValueSummarizer(string strValue, uint pid, ArrayList valueTokens, IMSSSummarizer* pSummarizer)
	{
		//Discarded unreachable code: IL_0362
		//IL_0233: Expected I8, but got I
		//IL_0238: Expected I, but got I8
		//IL_0254: Expected I, but got I8
		//IL_0254: Expected I, but got I8
		//IL_0267: Expected I, but got I8
		//IL_0275: Expected I8, but got I
		//IL_0281: Expected I, but got I8
		//IL_029d: Expected I, but got I8
		//IL_029d: Expected I, but got I8
		//IL_02b3: Expected I, but got I8
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Expected O, but got Unknown
		//IL_016c: Expected I, but got I8
		//IL_016c: Expected I, but got I8
		//IL_0348: Expected I, but got I8
		//IL_01ed: Expected I, but got I8
		//The blocks IL_00e2, IL_00fb, IL_0134, IL_0140, IL_014b, IL_018a, IL_01a2, IL_01af, IL_01f1, IL_01fa, IL_0207, IL_0213, IL_0340 are reachable both inside and outside the pinned region starting at IL_01bc. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		int num = 0;
		int num2 = 0;
		ref byte reference = ref *(byte*)strValue;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			IEnumerator enumerator = valueTokens.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					ArrayList arrayList = (ArrayList)enumerator.Current;
					if (arrayList.Count == 0)
					{
						continue;
					}
					Token token = (Token)arrayList[0];
					if (token.GetToken() != strValue.ToUpperInvariant().Substring((int)token.SrcPos, (int)token.SrcLen))
					{
						continue;
					}
					num2++;
					IEnumerator enumerator2 = arrayList.GetEnumerator();
					enumerator2.MoveNext();
					if (!enumerator2.MoveNext())
					{
						continue;
					}
					do
					{
						if (((Token)enumerator2.Current).Type != (TokenTypes)1)
						{
							num2++;
						}
					}
					while (enumerator2.MoveNext());
				}
				while (enumerator.MoveNext());
			}
			enumerator.Reset();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E);
			global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E_002E_007Bctor_007D(&tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, (uint)num2);
			HighlightedString val;
			try
			{
				int num3 = 0;
				if (!enumerator.MoveNext())
				{
					goto IL_0213;
				}
				uint num5;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003Cwchar_t_003E xPtr_003Cwchar_t_003E);
				uint num4;
				while (true)
				{
					ArrayList arrayList2 = (ArrayList)enumerator.Current;
					if (arrayList2.Count != 0)
					{
						Token token2 = (Token)arrayList2[0];
						if (!(token2.GetToken() != strValue.ToUpperInvariant().Substring((int)token2.SrcPos, (int)token2.SrcLen)) && token2.IsOriginalBuffer)
						{
							if ((uint)num3 >= (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, 8)))
							{
								throw new IndexOutOfRangeException();
							}
							global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)(uint)num3 * 24L + *(long*)(&tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E)), (int)token2.SrcPos, (int)token2.SrcLen, false, true, null);
							num3++;
							IEnumerator enumerator3 = arrayList2.GetEnumerator();
							enumerator3.MoveNext();
							if (enumerator3.MoveNext())
							{
								while (true)
								{
									Token token3 = (Token)enumerator3.Current;
									if (token3.Type != (TokenTypes)1)
									{
										ref byte reference2 = ref *(byte*)token3.GetToken();
										if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
										{
											reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
										}
										while (true)
										{
											fixed (char* pwszAltBuffer = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference2))
											{
												if ((uint)num3 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, 8)))
												{
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)(uint)num3 * 24L + *(long*)(&tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E)), (int)token3.SrcPos, (int)token3.SrcLen, true, token3.IsOriginalBuffer, pwszAltBuffer);
													num3++;
													while (true)
													{
														if (!enumerator3.MoveNext())
														{
															while (true)
															{
																if (enumerator.MoveNext())
																{
																	arrayList2 = (ArrayList)enumerator.Current;
																	if (arrayList2.Count == 0)
																	{
																		continue;
																	}
																	token2 = (Token)arrayList2[0];
																	if (token2.GetToken() != strValue.ToUpperInvariant().Substring((int)token2.SrcPos, (int)token2.SrcLen) || !token2.IsOriginalBuffer)
																	{
																		continue;
																	}
																	if ((uint)num3 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, 8)))
																	{
																		global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)(uint)num3 * 24L + *(long*)(&tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E)), (int)token2.SrcPos, (int)token2.SrcLen, false, true, null);
																		num3++;
																		enumerator3 = arrayList2.GetEnumerator();
																		enumerator3.MoveNext();
																		if (!enumerator3.MoveNext())
																		{
																			continue;
																		}
																		goto IL_018a_2;
																	}
																	throw new IndexOutOfRangeException();
																}
																num4 = (uint)(strValue.Length * 4);
																num5 = 0u;
																*(long*)(&xPtr_003Cwchar_t_003E) = 0L;
																try
																{
																	*(long*)(&xPtr_003Cwchar_t_003E) = (nint)global::_003CModule_003E.new_005B_005D((ulong)num4 * 2uL);
																	CWordInfo* ptr2 = (CWordInfo*)(*(ulong*)(&tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E));
																	int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, uint, __MIDL_IMSSSummarizer_0001*, uint, char*, uint, uint*, int>)(*(ulong*)(*(long*)pSummarizer + 24)))((nint)pSummarizer, ptr, pid, (__MIDL_IMSSSummarizer_0001*)ptr2, (uint)num2, (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), num4, &num5);
																	if (num6 == -2147024774)
																	{
																		global::_003CModule_003E.delete((void*)(*(ulong*)(&xPtr_003Cwchar_t_003E)));
																		*(long*)(&xPtr_003Cwchar_t_003E) = (nint)global::_003CModule_003E.new_005B_005D((ulong)num5 * 2uL);
																		num4 = num5;
																		num5 = 0u;
																		CWordInfo* ptr3 = (CWordInfo*)(*(ulong*)(&tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E));
																		num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, uint, __MIDL_IMSSSummarizer_0001*, uint, char*, uint, uint*, int>)(*(ulong*)(*(long*)pSummarizer + 24)))((nint)pSummarizer, ptr, pid, (__MIDL_IMSSSummarizer_0001*)ptr3, (uint)num2, (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), num4, &num5);
																	}
																	if (num6 < 0)
																	{
																		Marshal.ThrowExceptionForHR(num6);
																	}
																	string text = new string((char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)));
																	int num7 = text.IndexOf("<c0>", 0, text.Length, StringComparison.OrdinalIgnoreCase);
																	if (num7 != -1)
																	{
																		do
																		{
																			num++;
																			int num8 = num7 + 4;
																			num7 = text.IndexOf("<c0>", num8, text.Length - num8, StringComparison.OrdinalIgnoreCase);
																		}
																		while (num7 != -1);
																	}
																	text = text.Replace("<c0>", "<B>").Replace("</c0>", "</B>");
																	val = new HighlightedString();
																	val.Value = text;
																	val.HighlightCount = num;
																}
																catch
																{
																	//try-fault
																	global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003Cwchar_t_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D), &xPtr_003Cwchar_t_003E);
																	throw;
																}
																global::_003CModule_003E.delete((void*)(*(ulong*)(&xPtr_003Cwchar_t_003E)));
																break;
															}
															break;
														}
														goto IL_018a_2;
														IL_018a_2:
														token3 = (Token)enumerator3.Current;
														if (token3.Type == (TokenTypes)1)
														{
															continue;
														}
														reference2 = ref *(byte*)token3.GetToken();
														if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
														{
															reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
														}
														goto end_IL_01c4;
													}
													break;
												}
												throw new IndexOutOfRangeException();
												end_IL_01c4:;
											}
										}
										break;
									}
									if (enumerator3.MoveNext())
									{
										continue;
									}
									goto IL_01fa_2;
								}
								break;
							}
						}
					}
					goto IL_01fa_2;
					IL_01fa_2:
					if (enumerator.MoveNext())
					{
						continue;
					}
					goto IL_0213;
				}
				goto end_IL_00d5;
				IL_0213:
				num4 = (uint)(strValue.Length * 4);
				num5 = 0u;
				*(long*)(&xPtr_003Cwchar_t_003E) = 0L;
				try
				{
					*(long*)(&xPtr_003Cwchar_t_003E) = (nint)global::_003CModule_003E.new_005B_005D((ulong)num4 * 2uL);
					CWordInfo* ptr2 = (CWordInfo*)(*(ulong*)(&tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E));
					int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, uint, __MIDL_IMSSSummarizer_0001*, uint, char*, uint, uint*, int>)(*(ulong*)(*(long*)pSummarizer + 24)))((nint)pSummarizer, ptr, pid, (__MIDL_IMSSSummarizer_0001*)ptr2, (uint)num2, (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), num4, &num5);
					if (num6 == -2147024774)
					{
						global::_003CModule_003E.delete((void*)(*(ulong*)(&xPtr_003Cwchar_t_003E)));
						*(long*)(&xPtr_003Cwchar_t_003E) = (nint)global::_003CModule_003E.new_005B_005D((ulong)num5 * 2uL);
						num4 = num5;
						num5 = 0u;
						CWordInfo* ptr3 = (CWordInfo*)(*(ulong*)(&tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E));
						num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, uint, __MIDL_IMSSSummarizer_0001*, uint, char*, uint, uint*, int>)(*(ulong*)(*(long*)pSummarizer + 24)))((nint)pSummarizer, ptr, pid, (__MIDL_IMSSSummarizer_0001*)ptr3, (uint)num2, (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), num4, &num5);
					}
					if (num6 < 0)
					{
						Marshal.ThrowExceptionForHR(num6);
					}
					string text = new string((char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)));
					int num7 = text.IndexOf("<c0>", 0, text.Length, StringComparison.OrdinalIgnoreCase);
					if (num7 != -1)
					{
						do
						{
							num++;
							int num8 = num7 + 4;
							num7 = text.IndexOf("<c0>", num8, text.Length - num8, StringComparison.OrdinalIgnoreCase);
						}
						while (num7 != -1);
					}
					text = text.Replace("<c0>", "<B>").Replace("</c0>", "</B>");
					val = new HighlightedString();
					val.Value = text;
					val.HighlightCount = num;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003Cwchar_t_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D), &xPtr_003Cwchar_t_003E);
					throw;
				}
				global::_003CModule_003E.delete((void*)(*(ulong*)(&xPtr_003Cwchar_t_003E)));
				end_IL_00d5:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E_002E_007Bdtor_007D), &tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E);
				throw;
			}
			global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E_002EClear(&tCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E);
			return val;
		}
	}

	internal HighlightedString HighlightStringValueTokens(string strValue, ArrayList valueTokens, WordBreaker wb, [MarshalAs(UnmanagedType.U1)] bool bLastTermByPrefix, [MarshalAs(UnmanagedType.U1)] bool fAllTermsByPrefix)
	{
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Expected O, but got Unknown
		int num = 0;
		if (m_QueryTokens == null)
		{
			wb.BreakText(m_QueryProperties.QueryText);
			ArrayList arrayList = (m_wbQueryTokens = wb.GetTokens());
			if (bLastTermByPrefix && !fAllTermsByPrefix && arrayList.Count > 0)
			{
				ArrayList arrayList2 = (ArrayList)m_wbQueryTokens[m_wbQueryTokens.Count - 1];
				m_wbQueryTokens.RemoveAt(m_wbQueryTokens.Count - 1);
				m_pLastQueryToken = ((Token)arrayList2[0]).GetToken();
			}
			m_QueryTokens = new Dictionary<string, string>();
			IEnumerator enumerator = m_wbQueryTokens.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					IEnumerator enumerator2 = ((ArrayList)enumerator.Current).GetEnumerator();
					if (!enumerator2.MoveNext())
					{
						continue;
					}
					do
					{
						Token token = (Token)enumerator2.Current;
						if (!m_QueryTokens.ContainsKey(token.GetToken()))
						{
							m_QueryTokens.Add(token.GetToken(), token.GetToken());
						}
					}
					while (enumerator2.MoveNext());
				}
				while (enumerator.MoveNext());
			}
		}
		int num2 = 0;
		StringBuilder stringBuilder = new StringBuilder(strValue.Length * 2);
		IEnumerator enumerator3 = valueTokens.GetEnumerator();
		if (enumerator3.MoveNext())
		{
			do
			{
				IEnumerator enumerator4 = ((ArrayList)enumerator3.Current).GetEnumerator();
				int num3 = 0;
				int num4 = 0;
				bool flag = true;
				if (!enumerator4.MoveNext())
				{
					continue;
				}
				do
				{
					Token token2 = (Token)enumerator4.Current;
					if (num3 == 0 && num4 == 0)
					{
						num3 = (int)token2.SrcPos;
						num4 = (int)token2.SrcLen;
					}
					bool flag2 = m_QueryTokens.ContainsKey(token2.GetToken());
					if (flag)
					{
						if (!flag2)
						{
							if (fAllTermsByPrefix)
							{
								IEnumerator enumerator5 = m_wbQueryTokens.GetEnumerator();
								bool flag3 = false;
								int num5 = 0;
								if (enumerator5.MoveNext())
								{
									do
									{
										string token3 = ((Token)((ArrayList)enumerator5.Current)[0]).GetToken();
										if (token2.GetToken().StartsWith(token3, StringComparison.OrdinalIgnoreCase))
										{
											flag3 = true;
											if (num5 < token3.Length)
											{
												num5 = token3.Length;
											}
										}
									}
									while (enumerator5.MoveNext());
									if (flag3)
									{
										num++;
										XMLEncode(strValue, num2, num3 - num2, stringBuilder);
										stringBuilder.Append("<B>");
										XMLEncode(strValue, num3, num5, stringBuilder);
										stringBuilder.Append("</B>");
										num2 = num5 + num3;
										break;
									}
								}
							}
							else if (bLastTermByPrefix && m_pLastQueryToken != null && token2.GetToken().StartsWith(m_pLastQueryToken, StringComparison.OrdinalIgnoreCase))
							{
								int length = m_pLastQueryToken.Length;
								num++;
								XMLEncode(strValue, num2, num3 - num2, stringBuilder);
								stringBuilder.Append("<B>");
								XMLEncode(strValue, num3, length, stringBuilder);
								stringBuilder.Append("</B>");
								num2 = length + num3;
								break;
							}
							goto IL_0254;
						}
					}
					else if (!flag2)
					{
						goto IL_0254;
					}
					num++;
					XMLEncode(strValue, num2, num3 - num2, stringBuilder);
					stringBuilder.Append("<B>");
					XMLEncode(strValue, num3, num4, stringBuilder);
					stringBuilder.Append("</B>");
					num2 = num4 + num3;
					break;
					IL_0254:
					flag = false;
				}
				while (enumerator4.MoveNext());
			}
			while (enumerator3.MoveNext());
		}
		XMLEncode(strValue, num2, strValue.Length - num2, stringBuilder);
		HighlightedString val = new HighlightedString();
		val.Value = stringBuilder.ToString();
		val.HighlightCount = num;
		return val;
	}

	protected unsafe void _GetInterfaces(IMSSSummarizer2** ppMSSSummarizer, Guid partitionId, [MarshalAs(UnmanagedType.U1)] bool mergeWithDefaultPartition)
	{
		//IL_0038: Expected I, but got I8
		//IL_0038: Expected I, but got I8
		//IL_0055: Expected I, but got I8
		//IL_0055: Expected I, but got I8
		//IL_005e: Expected I, but got I8
		//IL_0066: Expected I8, but got I
		//IL_008c: Expected I, but got I8
		//IL_008c: Expected I, but got I8
		//IL_00b3: Expected I, but got I8
		//IL_00b3: Expected I, but got I8
		//IL_00da: Expected I, but got I8
		//IL_00da: Expected I, but got I8
		if (ppMSSSummarizer == null)
		{
			return;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CICommand_003E cComPtr_003CICommand_003E);
		*(long*)(&cComPtr_003CICommand_003E) = 0L;
		try
		{
			CmdCreator.CreateCommand(m_strAppName, partitionId, mergeWithDefaultPartition, (ICommand**)(&cComPtr_003CICommand_003E));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIMSSApplicationCacheInterfaces_003E cComPtr_003CIMSSApplicationCacheInterfaces_003E);
			*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E) = 0L;
			try
			{
				Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, global::_GUID*, void**, int>)(*(ulong*)(*(ulong*)(*(ulong*)(&cComPtr_003CICommand_003E)))))((nint)(*(long*)(&cComPtr_003CICommand_003E)), (global::_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._GUID_18a4ec35_2142_4371_b002_5048ff3e61ea), (void**)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIMSSSummarizer2_003E cComPtr_003CIMSSSummarizer2_003E);
				*(long*)(&cComPtr_003CIMSSSummarizer2_003E) = 0L;
				try
				{
					Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IMSSSummarizer2**, int>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)) + 40)))((nint)(*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)), (IMSSSummarizer2**)(&cComPtr_003CIMSSSummarizer2_003E)));
					IMSSSummarizer2* ptr = (IMSSSummarizer2*)(*(ulong*)(&cComPtr_003CIMSSSummarizer2_003E));
					*(long*)(&cComPtr_003CIMSSSummarizer2_003E) = 0L;
					*(long*)ppMSSSummarizer = (nint)ptr;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIMSSSummarizer2_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIMSSSummarizer2_003E_002E_007Bdtor_007D), &cComPtr_003CIMSSSummarizer2_003E);
					throw;
				}
				if (*(long*)(&cComPtr_003CIMSSSummarizer2_003E) != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIMSSSummarizer2_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIMSSSummarizer2_003E)));
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIMSSApplicationCacheInterfaces_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIMSSApplicationCacheInterfaces_003E_002E_007Bdtor_007D), &cComPtr_003CIMSSApplicationCacheInterfaces_003E);
				throw;
			}
			if (*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)));
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CICommand_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CICommand_003E_002E_007Bdtor_007D), &cComPtr_003CICommand_003E);
			throw;
		}
		if (*(long*)(&cComPtr_003CICommand_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CICommand_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CICommand_003E)));
		}
	}

	protected unsafe void _GetInterfaces(ICommand** ppCommand, IMSSApplicationCacheInterfaces** ppAppCache, IColumnMapper** ppColMapper, IApplicationSchema** ppAppSchema, IGatherLanguageResourcePool2** ppLanguageResources)
	{
		//IL_004a: Expected I, but got I8
		//IL_004a: Expected I, but got I8
		//IL_008f: Expected I, but got I8
		//IL_008f: Expected I, but got I8
		//IL_00b2: Expected I, but got I8
		//IL_00b2: Expected I, but got I8
		//IL_00c1: Expected I, but got I8
		//IL_00ca: Expected I8, but got I
		//IL_00d2: Expected I, but got I8
		//IL_00db: Expected I8, but got I
		//IL_00e3: Expected I, but got I8
		//IL_00ec: Expected I8, but got I
		//IL_00f4: Expected I, but got I8
		//IL_00fd: Expected I8, but got I
		//IL_0105: Expected I, but got I8
		//IL_010e: Expected I8, but got I
		//IL_0134: Expected I, but got I8
		//IL_0134: Expected I, but got I8
		//IL_015b: Expected I, but got I8
		//IL_015b: Expected I, but got I8
		//IL_0182: Expected I, but got I8
		//IL_0182: Expected I, but got I8
		//IL_01a9: Expected I, but got I8
		//IL_01a9: Expected I, but got I8
		//IL_01d0: Expected I, but got I8
		//IL_01d0: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CICommand_003E cComPtr_003CICommand_003E);
		*(long*)(&cComPtr_003CICommand_003E) = 0L;
		try
		{
			Guid partitionId = m_QueryProperties.PartitionId;
			CmdCreator.CreateCommand(m_strAppName, partitionId, m_QueryProperties.MergeWithDefaultPartition, (ICommand**)(&cComPtr_003CICommand_003E));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIMSSApplicationCacheInterfaces_003E cComPtr_003CIMSSApplicationCacheInterfaces_003E);
			*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E) = 0L;
			try
			{
				int errorCode = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, global::_GUID*, void**, int>)(*(ulong*)(*(ulong*)(*(ulong*)(&cComPtr_003CICommand_003E)))))((nint)(*(long*)(&cComPtr_003CICommand_003E)), (global::_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._GUID_18a4ec35_2142_4371_b002_5048ff3e61ea), (void**)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E));
				Marshal.ThrowExceptionForHR(errorCode);
				ref byte reference = ref *(byte*)Application;
				if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
				{
					reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
				}
				fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIColumnMapper_003E cComPtr_003CIColumnMapper_003E);
					*(long*)(&cComPtr_003CIColumnMapper_003E) = 0L;
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIApplicationSchema_003E cComPtr_003CIApplicationSchema_003E);
						*(long*)(&cComPtr_003CIApplicationSchema_003E) = 0L;
						try
						{
							if (ppColMapper != null || ppAppSchema != null)
							{
								errorCode = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, IColumnMapper**, IApplicationSchema**, int>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)) + 24)))((nint)(*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)), ptr, (IColumnMapper**)(&cComPtr_003CIColumnMapper_003E), (IApplicationSchema**)(&cComPtr_003CIApplicationSchema_003E));
								Marshal.ThrowExceptionForHR(errorCode);
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIGatherLanguageResourcePool2_003E cComPtr_003CIGatherLanguageResourcePool2_003E);
							*(long*)(&cComPtr_003CIGatherLanguageResourcePool2_003E) = 0L;
							try
							{
								if (ppLanguageResources != null)
								{
									errorCode = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IGatherLanguageResourcePool2**, int>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)) + 32)))((nint)(*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)), (IGatherLanguageResourcePool2**)(&cComPtr_003CIGatherLanguageResourcePool2_003E));
									Marshal.ThrowExceptionForHR(errorCode);
								}
								if (ppCommand != null)
								{
									ICommand* ptr2 = (ICommand*)(*(ulong*)(&cComPtr_003CICommand_003E));
									*(long*)(&cComPtr_003CICommand_003E) = 0L;
									*(long*)ppCommand = (nint)ptr2;
								}
								if (ppAppCache != null)
								{
									IMSSApplicationCacheInterfaces* ptr3 = (IMSSApplicationCacheInterfaces*)(*(ulong*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E));
									*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E) = 0L;
									*(long*)ppAppCache = (nint)ptr3;
								}
								if (ppColMapper != null)
								{
									IColumnMapper* ptr4 = (IColumnMapper*)(*(ulong*)(&cComPtr_003CIColumnMapper_003E));
									*(long*)(&cComPtr_003CIColumnMapper_003E) = 0L;
									*(long*)ppColMapper = (nint)ptr4;
								}
								if (ppAppSchema != null)
								{
									IApplicationSchema* ptr5 = (IApplicationSchema*)(*(ulong*)(&cComPtr_003CIApplicationSchema_003E));
									*(long*)(&cComPtr_003CIApplicationSchema_003E) = 0L;
									*(long*)ppAppSchema = (nint)ptr5;
								}
								if (ppLanguageResources != null)
								{
									IGatherLanguageResourcePool2* ptr6 = (IGatherLanguageResourcePool2*)(*(ulong*)(&cComPtr_003CIGatherLanguageResourcePool2_003E));
									*(long*)(&cComPtr_003CIGatherLanguageResourcePool2_003E) = 0L;
									*(long*)ppLanguageResources = (nint)ptr6;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIGatherLanguageResourcePool2_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIGatherLanguageResourcePool2_003E_002E_007Bdtor_007D), &cComPtr_003CIGatherLanguageResourcePool2_003E);
								throw;
							}
							if (*(long*)(&cComPtr_003CIGatherLanguageResourcePool2_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIGatherLanguageResourcePool2_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIGatherLanguageResourcePool2_003E)));
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIApplicationSchema_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIApplicationSchema_003E_002E_007Bdtor_007D), &cComPtr_003CIApplicationSchema_003E);
							throw;
						}
						if (*(long*)(&cComPtr_003CIApplicationSchema_003E) != 0L)
						{
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIApplicationSchema_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIApplicationSchema_003E)));
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIColumnMapper_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIColumnMapper_003E_002E_007Bdtor_007D), &cComPtr_003CIColumnMapper_003E);
						throw;
					}
					if (*(long*)(&cComPtr_003CIColumnMapper_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIColumnMapper_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIColumnMapper_003E)));
					}
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIMSSApplicationCacheInterfaces_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIMSSApplicationCacheInterfaces_003E_002E_007Bdtor_007D), &cComPtr_003CIMSSApplicationCacheInterfaces_003E);
				throw;
			}
			if (*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIMSSApplicationCacheInterfaces_003E)));
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CICommand_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CICommand_003E_002E_007Bdtor_007D), &cComPtr_003CICommand_003E);
			throw;
		}
		if (*(long*)(&cComPtr_003CICommand_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CICommand_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CICommand_003E)));
		}
	}

	protected void SetCommandCreator()
	{
		if (s_cmdCreator == null)
		{
			s_cmdCreator = new CommandCreator();
		}
	}

	protected void FinishConstruction(string appName)
	{
		if (s_cmdCreator == null)
		{
			s_cmdCreator = new CommandCreator();
		}
		PagingCookieCache.Instance.PagingCookie = null;
		if ((SPPersistedObject)(object)m_pSearchApp == (SPPersistedObject)null && (SPPersistedObject)(object)(m_pSearchApp = SearchServiceApplication.GetApplicationByName(appName)) == (SPPersistedObject)null)
		{
			throw new InvalidProgramException(StringResourceManager.GetString((LocStringId)1350));
		}
		PluggableSecurityTrimmerManager.Instance.SetSearchApplicationToUse(m_pSearchApp);
		m_QueryProperties = CreateQueryProperties();
		m_strAppName = appName;
		m_QueryTokens = null;
		m_pLastQueryToken = null;
	}

	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007EQueryInternal();
		}
		else
		{
			base.Finalize();
		}
	}

	public sealed override void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}
}
