using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x0200029F RID: 671
	public class SPAuditEventData
	{
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x001DA4EC File Offset: 0x001D86EC
		private IDictionary<string, string> Properties
		{
			get
			{
				if (this.m_Properties == null)
				{
					this.m_Properties = new Dictionary<string, string>();
				}
				return this.m_Properties;
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06002158 RID: 8536 RVA: 0x001DA508 File Offset: 0x001D8708
		private string Xml
		{
			get
			{
				string empty = string.Empty;
				if (this.m_Properties == null || !this.m_Properties.Any<KeyValuePair<string, string>>())
				{
					return empty;
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in this.m_Properties.Keys)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<{0}>{1}</{0}>", new object[]
					{
						HttpUtility.HtmlEncode(text),
						HttpUtility.HtmlEncode(this.m_Properties[text])
					});
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06002159 RID: 8537 RVA: 0x001DA5B8 File Offset: 0x001D87B8
		internal string Result
		{
			get
			{
				string text = string.Empty;
				switch (this.m_Mode)
				{
				case SPAuditEventData.Mode.XmlMultiValue:
					text = this.Xml;
					break;
				case SPAuditEventData.Mode.SingleValue:
					text = this.m_SingleValue ?? string.Empty;
					break;
				default:
					throw new InvalidOperationException("Mode not supported");
				}
				return text;
			}
		}

		// Token: 0x0600215A RID: 8538 RVA: 0x001DA60B File Offset: 0x001D880B
		public SPAuditEventData()
		{
			this.m_Mode = SPAuditEventData.Mode.XmlMultiValue;
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x001DA61A File Offset: 0x001D881A
		private SPAuditEventData(string singleValue)
		{
			this.m_Mode = SPAuditEventData.Mode.SingleValue;
			this.m_SingleValue = singleValue;
		}

		// Token: 0x0600215C RID: 8540 RVA: 0x001DA630 File Offset: 0x001D8830
		public void Add(string propertyName, string valueName)
		{
			if (this.m_Mode == SPAuditEventData.Mode.XmlMultiValue && !this.Properties.ContainsKey(propertyName))
			{
				this.Properties.Add(propertyName, valueName);
			}
		}

		// Token: 0x040016B2 RID: 5810
		private SPAuditEventData.Mode m_Mode;

		// Token: 0x040016B3 RID: 5811
		private string m_SingleValue;

		// Token: 0x040016B4 RID: 5812
		private IDictionary<string, string> m_Properties;

		// Token: 0x020002A0 RID: 672
		private enum Mode
		{
			// Token: 0x040016B6 RID: 5814
			XmlMultiValue = 1,
			// Token: 0x040016B7 RID: 5815
			SingleValue
		}
	}
}
