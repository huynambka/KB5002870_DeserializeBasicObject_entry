using System;
using System.Globalization;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D73 RID: 7539
	internal class AppResourceEntry
	{
		// Token: 0x06012A46 RID: 76358 RVA: 0x00724904 File Offset: 0x00722B04
		internal AppResourceEntry(int languageCultureId, string name, string value)
		{
			if (languageCultureId < 0)
			{
				throw new ArgumentOutOfRangeException("languageCultureId");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "name" }));
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "value" }));
			}
			this.LanguageCultureId = languageCultureId;
			this.Name = name;
			this.Value = value;
		}

		// Token: 0x17005A68 RID: 23144
		// (get) Token: 0x06012A47 RID: 76359 RVA: 0x00724995 File Offset: 0x00722B95
		// (set) Token: 0x06012A48 RID: 76360 RVA: 0x0072499D File Offset: 0x00722B9D
		internal int LanguageCultureId { get; private set; }

		// Token: 0x17005A69 RID: 23145
		// (get) Token: 0x06012A49 RID: 76361 RVA: 0x007249A6 File Offset: 0x00722BA6
		// (set) Token: 0x06012A4A RID: 76362 RVA: 0x007249AE File Offset: 0x00722BAE
		internal string Name { get; private set; }

		// Token: 0x17005A6A RID: 23146
		// (get) Token: 0x06012A4B RID: 76363 RVA: 0x007249B7 File Offset: 0x00722BB7
		// (set) Token: 0x06012A4C RID: 76364 RVA: 0x007249BF File Offset: 0x00722BBF
		internal string Value { get; private set; }
	}
}
