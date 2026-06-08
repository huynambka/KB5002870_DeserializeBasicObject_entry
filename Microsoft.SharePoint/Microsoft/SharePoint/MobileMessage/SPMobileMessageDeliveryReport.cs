using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200159A RID: 5530
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileMessageDeliveryReport : SPMobileMessageServiceResponse
	{
		// Token: 0x170044F0 RID: 17648
		// (get) Token: 0x0600E1CD RID: 57805 RVA: 0x0058EE49 File Offset: 0x0058D049
		public ReadOnlyCollection<SPMobileMessageDeliveryReportItem> Items
		{
			get
			{
				return new ReadOnlyCollection<SPMobileMessageDeliveryReportItem>(this.m_Items);
			}
		}

		// Token: 0x170044F1 RID: 17649
		// (get) Token: 0x0600E1CE RID: 57806 RVA: 0x0058EE56 File Offset: 0x0058D056
		public DateTime ServiceUpdateTime
		{
			get
			{
				return this.m_ServiceUpdateTime;
			}
		}

		// Token: 0x170044F2 RID: 17650
		// (get) Token: 0x0600E1CF RID: 57807 RVA: 0x0058EE5E File Offset: 0x0058D05E
		// (set) Token: 0x0600E1D0 RID: 57808 RVA: 0x0058EE66 File Offset: 0x0058D066
		public int MessageId
		{
			get
			{
				return this.m_MessageId;
			}
			private set
			{
				this.m_MessageId = value;
			}
		}

		// Token: 0x0600E1D1 RID: 57809 RVA: 0x0058EE6F File Offset: 0x0058D06F
		public SPMobileMessageDeliveryReport(string responseXml)
			: base(responseXml)
		{
		}

		// Token: 0x0600E1D2 RID: 57810 RVA: 0x0058EE8E File Offset: 0x0058D08E
		public SPMobileMessageDeliveryReport(Exception e)
			: base(e)
		{
			if (e is SoapException)
			{
				this.m_ServiceUpdateTime = DateTime.Now;
			}
		}

		// Token: 0x0600E1D3 RID: 57811 RVA: 0x0058EEC0 File Offset: 0x0058D0C0
		public SPMobileMessageDeliveryCode GetDeliveryCode()
		{
			if (base.ErrorCode != SPMobileMessageServiceErrorCode.Success)
			{
				throw new SPException("GetDeliveryCode can only be called if ErrorCode is 'Success'.");
			}
			foreach (SPMobileMessageDeliveryReportItem spmobileMessageDeliveryReportItem in this.m_Items)
			{
				if (spmobileMessageDeliveryReportItem.DeliveryCode != SPMobileMessageDeliveryCode.Succeeded)
				{
					return spmobileMessageDeliveryReportItem.DeliveryCode;
				}
			}
			if (this.m_Items.Count == 0)
			{
				return SPMobileMessageDeliveryCode.UnknownError;
			}
			return this.m_Items[0].DeliveryCode;
		}

		// Token: 0x0600E1D4 RID: 57812 RVA: 0x0058EF54 File Offset: 0x0058D154
		protected internal override void ParseWorker(string responseXml)
		{
			XmlReader xmlReader = XmlReader.Create(new StringReader(responseXml));
			Stack<string> stack = new Stack<string>();
			while (!xmlReader.EOF)
			{
				if (stack.Count == 0)
				{
					if (xmlReader.IsStartElement("xmsResponse"))
					{
						this.m_Namespace = xmlReader.NamespaceURI;
						stack.Push(xmlReader.LocalName);
						string attribute = xmlReader.GetAttribute("Id");
						if (!string.IsNullOrEmpty(attribute))
						{
							this.MessageId = SPOmsUtil.StringToInt32(attribute, 0, 0, int.MaxValue);
						}
					}
				}
				else if (xmlReader.IsStartElement("error") && stack.Peek() == "xmsResponse")
				{
					SPMobileMessageDeliveryReportItem spmobileMessageDeliveryReportItem = new SPMobileMessageDeliveryReportItem();
					if (spmobileMessageDeliveryReportItem.Parse(xmlReader.ReadSubtree()))
					{
						if (spmobileMessageDeliveryReportItem.DeliveryCode == SPMobileMessageDeliveryCode.ServiceUpdated)
						{
							this.m_ServiceUpdateTime = XmlConvert.ToDateTime(spmobileMessageDeliveryReportItem.Content, XmlDateTimeSerializationMode.Utc);
						}
						else
						{
							this.m_Items.Add(spmobileMessageDeliveryReportItem);
						}
					}
				}
				xmlReader.Read();
			}
			if (this.m_Items.Count == 0)
			{
				this.m_Items.Add(new SPMobileMessageDeliveryReportItem());
			}
		}

		// Token: 0x0600E1D5 RID: 57813 RVA: 0x0058F05C File Offset: 0x0058D25C
		protected internal override bool Validate()
		{
			return string.IsNullOrEmpty(this.m_Namespace) || !(this.m_Namespace != "http://schemas.microsoft.com/office/Outlook/2006/OMS");
		}

		// Token: 0x04008DFB RID: 36347
		private List<SPMobileMessageDeliveryReportItem> m_Items = new List<SPMobileMessageDeliveryReportItem>();

		// Token: 0x04008DFC RID: 36348
		private DateTime m_ServiceUpdateTime = OmsWebServiceSpec.InitialServiceUpdateTime;

		// Token: 0x04008DFD RID: 36349
		private int m_MessageId;
	}
}
