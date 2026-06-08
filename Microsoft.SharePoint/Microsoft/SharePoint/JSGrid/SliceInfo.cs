using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C29 RID: 7209
	internal class SliceInfo
	{
		// Token: 0x17005715 RID: 22293
		// (get) Token: 0x06011DB3 RID: 73139 RVA: 0x006E52E2 File Offset: 0x006E34E2
		// (set) Token: 0x06011DB4 RID: 73140 RVA: 0x006E52EA File Offset: 0x006E34EA
		public SerializeMode SerializeMode { get; private set; }

		// Token: 0x17005716 RID: 22294
		// (get) Token: 0x06011DB5 RID: 73141 RVA: 0x006E52F3 File Offset: 0x006E34F3
		// (set) Token: 0x06011DB6 RID: 73142 RVA: 0x006E52FB File Offset: 0x006E34FB
		public PagingFilter PagingFilter { get; private set; }

		// Token: 0x06011DB7 RID: 73143 RVA: 0x006E5304 File Offset: 0x006E3504
		private static IEnumerable<Range> GetRanges(IEnumerable<string> serializedRanges)
		{
			List<Range> list = new List<Range>();
			if (serializedRanges != null)
			{
				foreach (string text in serializedRanges)
				{
					string[] array = text.Split(new char[] { ',' });
					list.Add(new Range(int.Parse(array[0], CultureInfo.InvariantCulture), int.Parse(array[1], CultureInfo.InvariantCulture)));
				}
			}
			return list;
		}

		// Token: 0x06011DB8 RID: 73144 RVA: 0x006E538C File Offset: 0x006E358C
		public SliceInfo(int requestType, IEnumerable<string> rangeSpecification)
		{
			this.SerializeMode = (SerializeMode)Enum.ToObject(typeof(SerializeMode), requestType);
			if (rangeSpecification != null)
			{
				if (rangeSpecification.First<string>().StartsWith("FirstVisible:", StringComparison.CurrentCultureIgnoreCase))
				{
					this.PagingFilter = new PagingFilter(int.Parse(rangeSpecification.First<string>().Split(new char[] { ':' }).Skip<string>(1)
						.First<string>(), CultureInfo.InvariantCulture));
					return;
				}
				this.PagingFilter = new PagingFilter(SliceInfo.GetRanges(rangeSpecification));
			}
		}
	}
}
