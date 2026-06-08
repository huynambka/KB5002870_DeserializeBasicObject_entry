using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FC4 RID: 8132
	internal class HttpStreamByteRangeSet : IEnumerable<HttpStreamByteRange>, IEnumerable
	{
		// Token: 0x060140EB RID: 82155 RVA: 0x007C4E07 File Offset: 0x007C3007
		public HttpStreamByteRangeSet()
		{
			this.m_ranges = new List<HttpStreamByteRange>();
		}

		// Token: 0x060140EC RID: 82156 RVA: 0x007C4E1C File Offset: 0x007C301C
		public bool ApplyStreamLength(long contentLength)
		{
			foreach (HttpStreamByteRange httpStreamByteRange in this.m_ranges)
			{
				if (!httpStreamByteRange.ApplyStreamLength(contentLength))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060140ED RID: 82157 RVA: 0x007C4E78 File Offset: 0x007C3078
		public bool Parse(string rangeStr)
		{
			string[] array = rangeStr.Split(new char[] { '=' });
			string.Compare("bytes", array[0].Trim(), true);
			rangeStr = array[1];
			string[] array2 = rangeStr.Split(new char[] { ',' });
			foreach (string text in array2)
			{
				string text2 = text.Trim();
				HttpStreamByteRange httpStreamByteRange = new HttpStreamByteRange();
				if (text2[0] == '-')
				{
					httpStreamByteRange.Min = long.MaxValue;
					long num;
					if (!long.TryParse(text2.Substring(1), out num))
					{
						ULS.SendTraceTag(18468954U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "HttpStreamByteRangeSet::Parse : invalid byte value [{0}] in range header [{1}]", new object[]
						{
							text2.Substring(1),
							rangeStr
						});
						return false;
					}
					httpStreamByteRange.Max = num;
				}
				else if (text2[text2.Length - 1] == '-')
				{
					long num2;
					if (!long.TryParse(text2.Substring(0, text2.Length - 1), out num2))
					{
						ULS.SendTraceTag(18468955U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "HttpStreamByteRangeSet::Parse : invalid byte value [{0}] in range header [{1}]", new object[]
						{
							text2.Substring(0, text2.Length - 1),
							rangeStr
						});
						return false;
					}
					httpStreamByteRange.Min = num2;
					httpStreamByteRange.Max = long.MaxValue;
				}
				else
				{
					int num3 = text2.IndexOf('-');
					if (num3 == -1)
					{
						ULS.SendTraceTag(18468956U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "HttpStreamByteRangeSet::Parse : '-' is needed to separate byte values in range[{0}] from header [{1}]", new object[] { text2, rangeStr });
						return false;
					}
					long num4;
					if (!long.TryParse(text2.Substring(0, num3), out num4))
					{
						ULS.SendTraceTag(18468957U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "HttpStreamByteRangeSet::Parse : invalid byte value [{0}] in range header [{1}]", new object[]
						{
							text2.Substring(0, num3),
							rangeStr
						});
						return false;
					}
					httpStreamByteRange.Min = num4;
					long num5;
					if (!long.TryParse(text2.Substring(num3 + 1), out num5))
					{
						ULS.SendTraceTag(18468958U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "HttpStreamByteRangeSet::Parse : invalid byte value [{0}] in range header [{1}]", new object[]
						{
							text2.Substring(num3 + 1),
							rangeStr
						});
						return false;
					}
					httpStreamByteRange.Max = num5;
				}
				this.m_ranges.Add(httpStreamByteRange);
			}
			return true;
		}

		// Token: 0x17006081 RID: 24705
		// (get) Token: 0x060140EE RID: 82158 RVA: 0x007C50ED File Offset: 0x007C32ED
		public int Count
		{
			get
			{
				return this.m_ranges.Count;
			}
		}

		// Token: 0x060140EF RID: 82159 RVA: 0x007C50FA File Offset: 0x007C32FA
		public HttpStreamByteRange GetFirst()
		{
			return this.m_ranges[0];
		}

		// Token: 0x060140F0 RID: 82160 RVA: 0x007C5108 File Offset: 0x007C3308
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060140F1 RID: 82161 RVA: 0x007C5110 File Offset: 0x007C3310
		public IEnumerator<HttpStreamByteRange> GetEnumerator()
		{
			return this.m_ranges.GetEnumerator();
		}

		// Token: 0x060140F2 RID: 82162 RVA: 0x007C5124 File Offset: 0x007C3324
		public long Length()
		{
			long num = 0L;
			foreach (HttpStreamByteRange httpStreamByteRange in this.m_ranges)
			{
				num += httpStreamByteRange.Length();
			}
			return num;
		}

		// Token: 0x0400D224 RID: 53796
		private List<HttpStreamByteRange> m_ranges;
	}
}
