using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200200B RID: 8203
	internal class SPBatchXmlWriter : IDisposable
	{
		// Token: 0x060143AF RID: 82863 RVA: 0x007D2AEC File Offset: 0x007D0CEC
		public SPBatchXmlWriter()
		{
			this.m_buf = new SPChunkedStringBuffer();
			this.m_xtw = new SPXmlTextWriter(this.m_buf);
		}

		// Token: 0x060143B0 RID: 82864 RVA: 0x007D2B10 File Offset: 0x007D0D10
		public void Dispose()
		{
			if (this.m_xtw != null)
			{
				this.m_xtw.Close();
			}
			if (this.m_buf != null)
			{
				this.m_buf.Dispose();
			}
		}

		// Token: 0x060143B1 RID: 82865 RVA: 0x007D2B38 File Offset: 0x007D0D38
		public void StartBatch()
		{
			this.m_xtw.WriteStartElement("ows", "Batch", "http://tempuri.org");
			this.m_xtw.WriteAttributeString("OnError", "Return");
		}

		// Token: 0x060143B2 RID: 82866 RVA: 0x007D2B69 File Offset: 0x007D0D69
		public void EndBatch()
		{
			this.m_xtw.WriteEndElement();
		}

		// Token: 0x060143B3 RID: 82867 RVA: 0x007D2B76 File Offset: 0x007D0D76
		public void StartMethod(string strID)
		{
			this.m_xtw.WriteStartElement("Method");
			this.m_xtw.WriteAttributeString("ID", strID);
		}

		// Token: 0x060143B4 RID: 82868 RVA: 0x007D2B99 File Offset: 0x007D0D99
		public void EndMethod()
		{
			this.m_xtw.WriteEndElement();
		}

		// Token: 0x060143B5 RID: 82869 RVA: 0x007D2BA6 File Offset: 0x007D0DA6
		public void SetList(Guid guid)
		{
			this.m_xtw.WriteStartElement("SetList");
			this.m_xtw.WriteString(guid.ToString());
			this.m_xtw.WriteEndElement();
		}

		// Token: 0x060143B6 RID: 82870 RVA: 0x007D2BDB File Offset: 0x007D0DDB
		public void SetVar(string strName, string strValue)
		{
			this.m_xtw.WriteStartElement("SetVar");
			this.m_xtw.WriteAttributeString("Name", strName);
			this.m_xtw.WriteString(strValue);
			this.m_xtw.WriteEndElement();
		}

		// Token: 0x060143B7 RID: 82871 RVA: 0x007D2C15 File Offset: 0x007D0E15
		public void SetStrObjVar(string strName, object objValue)
		{
			if (objValue != null)
			{
				this.SetVar(strName, Convert.ToString(objValue, CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x060143B8 RID: 82872 RVA: 0x007D2C2C File Offset: 0x007D0E2C
		public void SetDateTimeVar(string strName, DateTime dtValue)
		{
			this.SetVar(strName, SPUtility.CreateISO8601DateTimeFromSystemDateTime(dtValue));
		}

		// Token: 0x060143B9 RID: 82873 RVA: 0x007D2C3B File Offset: 0x007D0E3B
		public void SetDateTimeObjVar(string strName, object objValue)
		{
			if (objValue != null)
			{
				this.SetDateTimeVar(strName, (DateTime)objValue);
			}
		}

		// Token: 0x060143BA RID: 82874 RVA: 0x007D2C4D File Offset: 0x007D0E4D
		public void SetBoolVar(string strName, bool boolValue)
		{
			this.SetVar(strName, boolValue ? "TRUE" : "FALSE");
		}

		// Token: 0x060143BB RID: 82875 RVA: 0x007D2C65 File Offset: 0x007D0E65
		public void SetBoolObjVar(string strName, object objValue)
		{
			if (objValue != null)
			{
				this.SetBoolVar(strName, (bool)objValue);
			}
		}

		// Token: 0x060143BC RID: 82876 RVA: 0x007D2C77 File Offset: 0x007D0E77
		public void SetIntVar(string strName, int intValue)
		{
			this.SetVar(strName, Convert.ToString(intValue, CultureInfo.InvariantCulture));
		}

		// Token: 0x060143BD RID: 82877 RVA: 0x007D2C8B File Offset: 0x007D0E8B
		public void SetIntObjVar(string strName, object objValue)
		{
			if (objValue != null)
			{
				this.SetIntVar(strName, (int)objValue);
			}
		}

		// Token: 0x060143BE RID: 82878 RVA: 0x007D2C9D File Offset: 0x007D0E9D
		public void SetGuidVar(string strName, Guid guidValue)
		{
			this.SetVar(strName, Convert.ToString(guidValue, CultureInfo.InvariantCulture));
		}

		// Token: 0x060143BF RID: 82879 RVA: 0x007D2CB6 File Offset: 0x007D0EB6
		public void SetGuidObjVar(string strName, object objValue)
		{
			if (objValue != null)
			{
				this.SetGuidVar(strName, (Guid)objValue);
			}
		}

		// Token: 0x060143C0 RID: 82880 RVA: 0x007D2CC8 File Offset: 0x007D0EC8
		public override string ToString()
		{
			this.m_xtw.Flush();
			return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + this.m_buf.ToString();
		}

		// Token: 0x0400D3F4 RID: 54260
		private SPChunkedStringBuffer m_buf;

		// Token: 0x0400D3F5 RID: 54261
		private SPXmlTextWriter m_xtw;
	}
}
