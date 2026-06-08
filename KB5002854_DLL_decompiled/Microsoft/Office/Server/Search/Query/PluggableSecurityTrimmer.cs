using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Security;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class PluggableSecurityTrimmer
{
	private const int PidPluggableSecurityTrimmerId = 2147418089;

	private const int PidCrawlUrl = 2147418090;

	private static PluggableSecurityTrimmer pluggableSecurityTrimmer = new PluggableSecurityTrimmer();

	public static PluggableSecurityTrimmer Instance => pluggableSecurityTrimmer;

	private PluggableSecurityTrimmer()
	{
	}

	public TrimResults Trim(uint[] docIds, bool[] displayDoc, uint oldScannedCount, uint logicalStartPosition, uint desiredResultCount)
	{
		uint num = Convert.ToUInt32((double)(float)desiredResultCount * 1.5);
		PagingCookie pagingCookie = GetPagingCookie();
		uint[] effectiveStartRowAndOverlap = pagingCookie.GetEffectiveStartRowAndOverlap(logicalStartPosition);
		uint num2 = effectiveStartRowAndOverlap[0];
		uint num3 = effectiveStartRowAndOverlap[1];
		ULS.SendTraceTag(1684877877u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Paging cookie returned physical start position = '{0}', overfetch = '{1}'.", new object[2]
		{
			effectiveStartRowAndOverlap[0],
			effectiveStartRowAndOverlap[1]
		}));
		ULS.SendTraceTag(1684877878u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Logical Start Position = '{0}', old doc scanned count is = '{1}'. ", new object[2] { logicalStartPosition, oldScannedCount }));
		TrimResults result = default(TrimResults);
		if (num2 > docIds.Length)
		{
			result.MinQPResultsNeeded = num2;
			return result;
		}
		uint num4 = num2;
		int[] array = new int[docIds.Length];
		IDictionary<uint, object[]> dictionary = new Dictionary<uint, object[]>();
		FillCrawlUrlsAndTrimmerIds(docIds, dictionary, num4);
		uint num5 = 0u;
		uint num6 = 0u;
		for (; num4 < oldScannedCount; num4++)
		{
			if (displayDoc[num4])
			{
				num5++;
			}
			num6++;
		}
		for (; num4 < docIds.Length; num4 += num)
		{
			IDictionary<uint, IList<string>> dictionary2 = new Dictionary<uint, IList<string>>();
			IDictionary<uint, BitArray> dictionary3 = new Dictionary<uint, BitArray>();
			for (uint num7 = num4; num7 < docIds.Length && num7 < num4 + num; num7++)
			{
				object[] value = null;
				dictionary.TryGetValue(docIds[num7], out value);
				if (value != null)
				{
					uint num8 = (uint)value[0];
					string item = (string)value[1];
					IList<string> value2 = null;
					dictionary2.TryGetValue(num8, out value2);
					if (value2 == null)
					{
						value2 = (dictionary2[num8] = new List<string>());
					}
					array[num7] = value2.Count;
					value2.Add(item);
					ULS.SendTraceTag(1684877879u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "For docId '{0}', trimmerId = '{1}', index into candidate queue = '{2}'", new object[3]
					{
						docIds[num7],
						num8,
						array[num7]
					}));
				}
				else
				{
					array[num7] = -1;
					displayDoc[num7] = true;
					num5++;
					ULS.SendTraceTag(1684877880u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "For docId '{0}', no custom security trimming.", new object[1] { docIds[num7] }));
				}
			}
			HashSet<uint> hashSet = new HashSet<uint>();
			foreach (uint key in dictionary2.Keys)
			{
				try
				{
					object obj = PluggableSecurityTrimmerManager.Instance.GetPluggableSecurityTrimmer(Convert.ToInt32(key));
					if (obj is ISecurityTrimmer2 securityTrimmer)
					{
						IIdentity identity = Thread.CurrentPrincipal.Identity;
						dictionary3[key] = securityTrimmer.CheckAccess(dictionary2[key], pagingCookie.SessionProperties, identity);
						ULS.SendTraceTag(1684877881u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "TrimmerId = '{0}', implements interface ISecurityTrimmer2 and CheckAcess() is called.", new object[1] { key }));
					}
					else
					{
						ULS.SendTraceTag(1684877922u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "TrimmerId = '{0}', does not implement interface ISecurityTrimmer2", new object[1] { key }));
						hashSet.Add(key);
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(1684877923u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ex, "Error occurred when executing pluggable security trimmer with Id {0}", key);
					hashSet.Add(key);
				}
			}
			for (uint num9 = num4; num9 < docIds.Length && num9 < num4 + num; num9++)
			{
				if (array[num9] != -1)
				{
					object[] value3 = null;
					dictionary.TryGetValue(docIds[num9], out value3);
					if (value3 != null)
					{
						uint num10 = (uint)value3[0];
						if (hashSet.Contains(num10))
						{
							displayDoc[num9] = false;
						}
						else
						{
							displayDoc[num9] = dictionary3[num10][array[num9]];
						}
						if (displayDoc[num9])
						{
							num5++;
						}
					}
				}
				num6++;
			}
			ULS.SendTraceTag(1684877924u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Results found = '{0}', results scanned = '{1}'.", new object[2] { num5, num6 }));
			pagingCookie.AddTrimmedDocCountPerScannedDocCountEntry(num5 + logicalStartPosition - num3, num6 + num2);
			if (num5 >= desiredResultCount + num3)
			{
				break;
			}
		}
		uint num11 = num2;
		uint num12 = 0u;
		for (; num11 < docIds.Length; num11++)
		{
			if (num12 == num3)
			{
				break;
			}
			if (displayDoc[num11])
			{
				num12++;
			}
		}
		result.FirstResultPosition = num11;
		result.ActualResultCount = ((num5 >= num3) ? (num5 - num3) : 0u);
		result.TotalDocsFound = num5 + logicalStartPosition - num3;
		result.TotalDocsScanned = num6 + num2;
		ULS.SendTraceTag(1684877925u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Trim results: First result position = '{0}', actual result count = '{1}', total docs found = '{2}', total docs scanned = '{3}'.", result.FirstResultPosition, result.ActualResultCount, result.TotalDocsFound, result.TotalDocsScanned));
		return result;
	}

	private static void FillCrawlUrlsAndTrimmerIds(uint[] docIds, IDictionary<uint, object[]> propsByDocId, uint startPos)
	{
		StringBuilder stringBuilder = new StringBuilder("SELECT DocId, Pid, llVal, ISNULL(strVal, '') + ISNULL(strVal2, '') FROM MSSDocProps WITH(NOLOCK) WHERE DocId IN (");
		for (uint num = startPos; num < docIds.Length; num++)
		{
			stringBuilder.Append(docIds[num].ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(",");
		}
		stringBuilder.Append("-1 ) AND Pid IN (");
		stringBuilder.Append(2147418090);
		stringBuilder.Append(",");
		stringBuilder.Append(2147418089);
		stringBuilder.Append(") ORDER BY DocId ASC, Pid ASC");
		stringBuilder.ToString();
		ULS.SendTraceTag(1684877926u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Verbose, "Executing Trimmer ID fetch query");
		SearchServiceApplication searchApplicationToUse = PluggableSecurityTrimmerManager.Instance.GetSearchApplicationToUse();
		if ((SPPersistedObject)(object)searchApplicationToUse == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchApplication));
		}
		List<IAsyncResult> list = new List<IAsyncResult>();
		try
		{
			foreach (IAsyncResult item in list)
			{
				if (!(item is AsyncReaderRequest ar))
				{
					continue;
				}
				using SqlDataReader sqlDataReader = AsyncSqlSession.EndExecuteReader(ar);
				while (sqlDataReader.Read())
				{
					uint key = Convert.ToUInt32((int)sqlDataReader[0]);
					uint num2 = Convert.ToUInt32((long)sqlDataReader[2]);
					sqlDataReader.Read();
					string text = (string)sqlDataReader[3];
					propsByDocId[key] = new object[2] { num2, text };
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1701720181u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ex, "PluggableSecurityTrimmer.FillCrawlUrlsAndTrimmerIds:Error occurred when reading docid, trimmerid and crawlurl from sql.");
			throw;
		}
	}

	private PagingCookie GetPagingCookie()
	{
		return PagingCookieCache.Instance.PagingCookie;
	}
}
