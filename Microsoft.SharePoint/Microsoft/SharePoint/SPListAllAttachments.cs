using System;
using System.Collections;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x0200150F RID: 5391
	internal class SPListAllAttachments
	{
		// Token: 0x0600DBE7 RID: 56295 RVA: 0x00568A80 File Offset: 0x00566C80
		public SPListAllAttachments(string strUrlPrefix, uint uiRowCount, object[,] arrAttachments, bool includeVersion)
		{
			this.m_fullUrlPrefixWithNoItemid = this.ExtractUrlPrefixWithNoItemid(strUrlPrefix);
			this.m_arrAttachmentsData = new Hashtable();
			for (uint num = 0U; num < uiRowCount; num += 1U)
			{
				int num2 = (int)arrAttachments[(int)((UIntPtr)0), (int)((UIntPtr)num)];
				string text;
				if (includeVersion)
				{
					text = this.AppendAttachmentData(num2, (string)arrAttachments[(int)((UIntPtr)1), (int)((UIntPtr)num)], arrAttachments[(int)((UIntPtr)2), (int)((UIntPtr)num)], arrAttachments[(int)((UIntPtr)3), (int)((UIntPtr)num)]);
				}
				else
				{
					text = this.AppendAttachmentData(num2, (string)arrAttachments[(int)((UIntPtr)1), (int)((UIntPtr)num)], null, null);
				}
				this.m_arrAttachmentsData[num2] = text;
			}
		}

		// Token: 0x0600DBE8 RID: 56296 RVA: 0x00568B23 File Offset: 0x00566D23
		public string GetAttachmentsData(int iItemid)
		{
			if (iItemid >= 0)
			{
				return (string)this.m_arrAttachmentsData[iItemid];
			}
			return null;
		}

		// Token: 0x0600DBE9 RID: 56297 RVA: 0x00568B44 File Offset: 0x00566D44
		private string ExtractUrlPrefixWithNoItemid(string strUrlPrefix)
		{
			if (strUrlPrefix != null && strUrlPrefix.EndsWith("-1"))
			{
				int num = strUrlPrefix.LastIndexOf("-1");
				return strUrlPrefix.Remove(num, "-1".Length);
			}
			return null;
		}

		// Token: 0x0600DBEA RID: 56298 RVA: 0x00568B80 File Offset: 0x00566D80
		private string AppendAttachmentData(int iItemid, string strAttachment, object versionInfo1, object versionInfo2)
		{
			StringBuilder stringBuilder = null;
			if (iItemid >= 0)
			{
				stringBuilder = new StringBuilder();
				if (this.m_arrAttachmentsData[iItemid] == null)
				{
					stringBuilder.Append(";#");
				}
				else
				{
					stringBuilder.Append(this.m_arrAttachmentsData[iItemid]);
				}
				stringBuilder.Append(this.m_fullUrlPrefixWithNoItemid);
				stringBuilder.Append(Convert.ToString(iItemid, CultureInfo.InvariantCulture));
				stringBuilder.Append("/");
				stringBuilder.Append(strAttachment);
				if (versionInfo1 != null && versionInfo2 != null)
				{
					Guid guid = new Guid((byte[])versionInfo1);
					int num = (int)versionInfo2;
					stringBuilder.Append(";#");
					string text = SPFile.BuildETag(guid, num, ETagFlags.fetNone);
					stringBuilder.Append(text.Trim(new char[] { '"' }));
				}
				stringBuilder.Append(";#");
			}
			if (stringBuilder == null || stringBuilder.Length == 0)
			{
				return null;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04008AD7 RID: 35543
		internal const string FetchAllAttachmentsID = "-1";

		// Token: 0x04008AD8 RID: 35544
		internal const string AttDeliminator = ";#";

		// Token: 0x04008AD9 RID: 35545
		private Hashtable m_arrAttachmentsData;

		// Token: 0x04008ADA RID: 35546
		private string m_fullUrlPrefixWithNoItemid;
	}
}
