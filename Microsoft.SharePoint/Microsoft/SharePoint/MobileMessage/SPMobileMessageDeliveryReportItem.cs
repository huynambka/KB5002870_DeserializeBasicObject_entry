using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001599 RID: 5529
	public class SPMobileMessageDeliveryReportItem
	{
		// Token: 0x170044EC RID: 17644
		// (get) Token: 0x0600E1C6 RID: 57798 RVA: 0x0058ED13 File Offset: 0x0058CF13
		public SPMobileMessageDeliveryCode DeliveryCode
		{
			get
			{
				return this.m_DeliveryCode;
			}
		}

		// Token: 0x170044ED RID: 17645
		// (get) Token: 0x0600E1C7 RID: 57799 RVA: 0x0058ED1B File Offset: 0x0058CF1B
		public SPMobileMessageSeverity Severity
		{
			get
			{
				return this.m_Severity;
			}
		}

		// Token: 0x170044EE RID: 17646
		// (get) Token: 0x0600E1C8 RID: 57800 RVA: 0x0058ED23 File Offset: 0x0058CF23
		public string Content
		{
			get
			{
				return this.m_Content;
			}
		}

		// Token: 0x170044EF RID: 17647
		// (get) Token: 0x0600E1C9 RID: 57801 RVA: 0x0058ED2B File Offset: 0x0058CF2B
		public IList<string> RecipientList
		{
			get
			{
				return this.m_RecipientList;
			}
		}

		// Token: 0x0600E1CA RID: 57802 RVA: 0x0058ED33 File Offset: 0x0058CF33
		internal SPMobileMessageDeliveryReportItem()
		{
		}

		// Token: 0x0600E1CB RID: 57803 RVA: 0x0058ED44 File Offset: 0x0058CF44
		internal bool Parse(XmlReader reader)
		{
			bool flag = false;
			if (reader.IsStartElement("error"))
			{
				while (reader.MoveToNextAttribute())
				{
					if (reader.LocalName == "code")
					{
						this.m_DeliveryCode = OmsWebServiceSpec.DecodeDeliveryCode(reader.Value);
						flag = true;
					}
					else if (reader.LocalName == "severity" && reader.Value.ToUpper(CultureInfo.InvariantCulture) == "FAILURE")
					{
						this.m_Severity = SPMobileMessageSeverity.Failure;
					}
				}
				while (reader.Read())
				{
					if (reader.IsStartElement("content"))
					{
						this.m_Content = reader.ReadString();
					}
					else if (reader.IsStartElement("recipientList"))
					{
						this.m_RecipientList = this.ParseRecipientList(reader.ReadString());
					}
				}
			}
			return flag;
		}

		// Token: 0x0600E1CC RID: 57804 RVA: 0x0058EE10 File Offset: 0x0058D010
		private List<string> ParseRecipientList(string strList)
		{
			List<string> list = null;
			if (!string.IsNullOrEmpty(strList))
			{
				string[] array = strList.Split(new char[] { ';' });
				if (array.Length > 0)
				{
					list = new List<string>(array);
				}
			}
			return list;
		}

		// Token: 0x04008DF7 RID: 36343
		private SPMobileMessageDeliveryCode m_DeliveryCode = SPMobileMessageDeliveryCode.UnknownError;

		// Token: 0x04008DF8 RID: 36344
		private SPMobileMessageSeverity m_Severity;

		// Token: 0x04008DF9 RID: 36345
		private string m_Content;

		// Token: 0x04008DFA RID: 36346
		private List<string> m_RecipientList;
	}
}
