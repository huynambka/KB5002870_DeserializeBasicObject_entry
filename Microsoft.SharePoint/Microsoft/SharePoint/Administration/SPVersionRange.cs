using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A5C RID: 2652
	internal sealed class SPVersionRange
	{
		// Token: 0x06006E6C RID: 28268 RVA: 0x00339D68 File Offset: 0x00337F68
		internal SPVersionRange(XmlNode xnVersionRange)
		{
			string text = SPUtility.XmlGetAttrVal(xnVersionRange, "BeginVersion");
			if (!string.IsNullOrEmpty(text))
			{
				this.m_beginVersion = SPUtility.CanonicalizeVersion(text);
			}
			text = SPUtility.XmlGetAttrVal(xnVersionRange, "EndVersion");
			if (!string.IsNullOrEmpty(text))
			{
				this.m_endVersion = SPUtility.CanonicalizeVersion(text);
			}
			if (null != this.m_beginVersion && null != this.m_endVersion && this.m_beginVersion >= this.m_endVersion)
			{
				throw new ArgumentException(SPResource.GetString("InvalidVersionRange", new object[]
				{
					this.m_beginVersion.ToString(4),
					this.m_endVersion.ToString(4)
				}));
			}
		}

		// Token: 0x17001F48 RID: 8008
		// (get) Token: 0x06006E6D RID: 28269 RVA: 0x00339E20 File Offset: 0x00338020
		internal Version BeginVersion
		{
			get
			{
				return this.m_beginVersion;
			}
		}

		// Token: 0x17001F49 RID: 8009
		// (get) Token: 0x06006E6E RID: 28270 RVA: 0x00339E28 File Offset: 0x00338028
		internal Version EndVersion
		{
			get
			{
				return this.m_endVersion;
			}
		}

		// Token: 0x06006E6F RID: 28271 RVA: 0x00339E30 File Offset: 0x00338030
		internal static bool InRange(SPVersionRange range, Version version)
		{
			return range == null || !(null != version) || ((null == range.BeginVersion || range.BeginVersion <= version) && (null == range.EndVersion || range.EndVersion > version));
		}

		// Token: 0x0400407C RID: 16508
		internal const string m_attrBeginVersion = "BeginVersion";

		// Token: 0x0400407D RID: 16509
		internal const string m_attrEndVersion = "EndVersion";

		// Token: 0x0400407E RID: 16510
		private Version m_beginVersion;

		// Token: 0x0400407F RID: 16511
		private Version m_endVersion;
	}
}
