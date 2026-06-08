using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001594 RID: 5524
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileMessageServiceProvider : SPMobileMessageServiceResponse
	{
		// Token: 0x170044D6 RID: 17622
		// (get) Token: 0x0600E1A0 RID: 57760 RVA: 0x0058E36C File Offset: 0x0058C56C
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x170044D7 RID: 17623
		// (get) Token: 0x0600E1A1 RID: 57761 RVA: 0x0058E374 File Offset: 0x0058C574
		public string ServiceUrl
		{
			get
			{
				return this.m_ServiceUrl;
			}
		}

		// Token: 0x170044D8 RID: 17624
		// (get) Token: 0x0600E1A2 RID: 57762 RVA: 0x0058E37C File Offset: 0x0058C57C
		public string SignUpPage
		{
			get
			{
				return this.m_SignUpPage;
			}
		}

		// Token: 0x170044D9 RID: 17625
		// (get) Token: 0x0600E1A3 RID: 57763 RVA: 0x0058E384 File Offset: 0x0058C584
		public int TargetLocale
		{
			get
			{
				return this.m_TargetLocale;
			}
		}

		// Token: 0x170044DA RID: 17626
		// (get) Token: 0x0600E1A4 RID: 57764 RVA: 0x0058E38C File Offset: 0x0058C58C
		public string LocalName
		{
			get
			{
				return this.m_LocalName;
			}
		}

		// Token: 0x170044DB RID: 17627
		// (get) Token: 0x0600E1A5 RID: 57765 RVA: 0x0058E394 File Offset: 0x0058C594
		public string EnglishName
		{
			get
			{
				return this.m_EnglishName;
			}
		}

		// Token: 0x170044DC RID: 17628
		// (get) Token: 0x0600E1A6 RID: 57766 RVA: 0x0058E39C File Offset: 0x0058C59C
		public SPMobileMessageServiceProvider.AuthenticationTypes AuthenticationType
		{
			get
			{
				return this.m_AuthenticationType;
			}
		}

		// Token: 0x170044DD RID: 17629
		// (get) Token: 0x0600E1A7 RID: 57767 RVA: 0x0058E3A4 File Offset: 0x0058C5A4
		public int BatchSize
		{
			get
			{
				return this.m_BatchSize;
			}
		}

		// Token: 0x170044DE RID: 17630
		// (get) Token: 0x0600E1A8 RID: 57768 RVA: 0x0058E3AC File Offset: 0x0058C5AC
		public SPMobileMessageServiceProvider.SmsSenderInfo SmsSender
		{
			get
			{
				return this.m_SmsSender;
			}
		}

		// Token: 0x170044DF RID: 17631
		// (get) Token: 0x0600E1A9 RID: 57769 RVA: 0x0058E3B4 File Offset: 0x0058C5B4
		public SPMobileMessageServiceProvider.MmsSenderInfo MmsSender
		{
			get
			{
				return this.m_MmsSender;
			}
		}

		// Token: 0x0600E1AA RID: 57770 RVA: 0x0058E3BC File Offset: 0x0058C5BC
		public SPMobileMessageServiceProvider(string responseXml)
			: base(responseXml)
		{
		}

		// Token: 0x0600E1AB RID: 57771 RVA: 0x0058E3C5 File Offset: 0x0058C5C5
		public SPMobileMessageServiceProvider(Exception e)
			: base(e)
		{
		}

		// Token: 0x0600E1AC RID: 57772 RVA: 0x0058E3D0 File Offset: 0x0058C5D0
		protected internal override void ParseWorker(string responseXml)
		{
			Stack<string> stack = new Stack<string>();
			XmlReader xmlReader = XmlReader.Create(new StringReader(responseXml));
			while (xmlReader.Read())
			{
				if (stack.Count == 0)
				{
					if (xmlReader.IsStartElement("serviceInfo"))
					{
						this.m_Namespace = xmlReader.NamespaceURI;
						stack.Push("serviceInfo");
					}
				}
				else if (xmlReader.IsStartElement() && stack.Peek() == "serviceInfo")
				{
					if (xmlReader.IsStartElement("serviceProvider"))
					{
						this.m_Name = xmlReader.ReadString();
					}
					else if (xmlReader.IsStartElement("serviceUri"))
					{
						this.m_ServiceUrl = string.Empty;
						string text = xmlReader.ReadString();
						if (SPOmsUtil.TryValidateServiceUrl(text))
						{
							this.m_ServiceUrl = text;
						}
					}
					else if (xmlReader.IsStartElement("signUpPage"))
					{
						this.m_SignUpPage = string.Empty;
						string text2 = xmlReader.ReadString();
						if (SPOmsUtil.TryValidateSignUpPageUrl(text2))
						{
							this.m_SignUpPage = text2;
						}
					}
					else if (xmlReader.IsStartElement("targetLocale"))
					{
						this.m_TargetLocale = SPOmsUtil.StringToInt32(xmlReader.ReadString(), 1033, 0, int.MaxValue);
					}
					else if (xmlReader.IsStartElement("localName"))
					{
						this.m_LocalName = xmlReader.ReadString();
					}
					else if (xmlReader.IsStartElement("englishName"))
					{
						this.m_EnglishName = xmlReader.ReadString();
					}
					else if (xmlReader.IsStartElement("authenticationType"))
					{
						this.m_AuthenticationType = this.DecodeAuthenticationType(xmlReader.ReadString());
					}
					else if (xmlReader.IsStartElement("batchSize"))
					{
						this.m_BatchSize = SPOmsUtil.StringToInt32(xmlReader.ReadString(), 0, 0, 32767);
					}
					else if (xmlReader.IsStartElement("supportedService", this.m_Namespace))
					{
						stack.Push("supportedService");
					}
				}
				else if (xmlReader.IsStartElement() && stack.Peek() == "supportedService")
				{
					if (xmlReader.IsStartElement("SMS_SENDER", this.m_Namespace))
					{
						this.m_SmsSender = new SPMobileMessageServiceProvider.SmsSenderInfo(xmlReader);
					}
					else if (xmlReader.IsStartElement("MMS_SENDER", this.m_Namespace))
					{
						this.m_MmsSender = new SPMobileMessageServiceProvider.MmsSenderInfo(xmlReader);
					}
				}
				else if (xmlReader.NodeType == XmlNodeType.EndElement && stack.Peek() == xmlReader.LocalName)
				{
					stack.Pop();
				}
			}
		}

		// Token: 0x0600E1AD RID: 57773 RVA: 0x0058E63C File Offset: 0x0058C83C
		protected internal override bool Validate()
		{
			return (string.IsNullOrEmpty(this.m_Namespace) || !(this.m_Namespace != "http://schemas.microsoft.com/office/Outlook/2006/OMS") || !(this.m_Namespace != "http://schemas.microsoft.com/office/Outlook/2006/OMS/serviceInfo")) && SPOmsUtil.TryValidateServiceUrl(this.m_ServiceUrl) && this.m_AuthenticationType != SPMobileMessageServiceProvider.AuthenticationTypes.Invalid && (this.m_SmsSender != null || this.m_MmsSender != null) && (this.m_SmsSender == null || this.m_SmsSender.Validate()) && (this.m_MmsSender == null || this.m_MmsSender.Validate());
		}

		// Token: 0x0600E1AE RID: 57774 RVA: 0x0058E6D4 File Offset: 0x0058C8D4
		private SPMobileMessageServiceProvider.AuthenticationTypes DecodeAuthenticationType(string auth)
		{
			string text;
			if ((text = auth.ToLower()) != null)
			{
				if (text == "normal")
				{
					return SPMobileMessageServiceProvider.AuthenticationTypes.Normal;
				}
				if (text == "passport")
				{
					return SPMobileMessageServiceProvider.AuthenticationTypes.Passport;
				}
				if (text == "fulltrust")
				{
					return SPMobileMessageServiceProvider.AuthenticationTypes.FullTrust;
				}
				if (text == "other")
				{
					return SPMobileMessageServiceProvider.AuthenticationTypes.Other;
				}
			}
			return SPMobileMessageServiceProvider.AuthenticationTypes.Invalid;
		}

		// Token: 0x04008DCC RID: 36300
		private string m_Name;

		// Token: 0x04008DCD RID: 36301
		private string m_ServiceUrl;

		// Token: 0x04008DCE RID: 36302
		private string m_SignUpPage;

		// Token: 0x04008DCF RID: 36303
		private int m_TargetLocale;

		// Token: 0x04008DD0 RID: 36304
		private string m_LocalName;

		// Token: 0x04008DD1 RID: 36305
		private string m_EnglishName;

		// Token: 0x04008DD2 RID: 36306
		private SPMobileMessageServiceProvider.AuthenticationTypes m_AuthenticationType;

		// Token: 0x04008DD3 RID: 36307
		private int m_BatchSize;

		// Token: 0x04008DD4 RID: 36308
		private SPMobileMessageServiceProvider.SmsSenderInfo m_SmsSender;

		// Token: 0x04008DD5 RID: 36309
		private SPMobileMessageServiceProvider.MmsSenderInfo m_MmsSender;

		// Token: 0x02001595 RID: 5525
		public enum AuthenticationTypes
		{
			// Token: 0x04008DD7 RID: 36311
			Invalid,
			// Token: 0x04008DD8 RID: 36312
			Normal,
			// Token: 0x04008DD9 RID: 36313
			Passport,
			// Token: 0x04008DDA RID: 36314
			FullTrust,
			// Token: 0x04008DDB RID: 36315
			Other
		}

		// Token: 0x02001596 RID: 5526
		public class SmsSenderInfo
		{
			// Token: 0x170044E0 RID: 17632
			// (get) Token: 0x0600E1AF RID: 57775 RVA: 0x0058E736 File Offset: 0x0058C936
			public bool IsLongSMS
			{
				get
				{
					return this.m_IsLongSMS;
				}
			}

			// Token: 0x170044E1 RID: 17633
			// (get) Token: 0x0600E1B0 RID: 57776 RVA: 0x0058E73E File Offset: 0x0058C93E
			public int MaxRecipientsPerMessage
			{
				get
				{
					return this.m_MaxRecipientsPerMessage;
				}
			}

			// Token: 0x170044E2 RID: 17634
			// (get) Token: 0x0600E1B1 RID: 57777 RVA: 0x0058E746 File Offset: 0x0058C946
			public int MaxMessagesPerSend
			{
				get
				{
					return this.m_MaxMessagesPerSend;
				}
			}

			// Token: 0x170044E3 RID: 17635
			// (get) Token: 0x0600E1B2 RID: 57778 RVA: 0x0058E74E File Offset: 0x0058C94E
			public int MaxSbcsPerMessage
			{
				get
				{
					return this.m_MaxSbcsPerMessage;
				}
			}

			// Token: 0x170044E4 RID: 17636
			// (get) Token: 0x0600E1B3 RID: 57779 RVA: 0x0058E756 File Offset: 0x0058C956
			public int MaxDbcsPerMessage
			{
				get
				{
					return this.m_MaxDbcsPerMessage;
				}
			}

			// Token: 0x0600E1B4 RID: 57780 RVA: 0x0058E760 File Offset: 0x0058C960
			internal SmsSenderInfo(XmlReader reader)
			{
				this.m_IsLongSMS = false;
				if (!this.ParseXml(reader))
				{
					return;
				}
				if (reader.ReadToDescendant("LONG_SMS_SENDER") && this.ParseXml(reader))
				{
					this.m_MaxSbcsPerMessage *= this.m_MaxMessagesPerSend;
					this.m_MaxDbcsPerMessage *= this.m_MaxMessagesPerSend;
					this.m_MaxMessagesPerSend = 1;
					this.m_IsLongSMS = true;
				}
			}

			// Token: 0x0600E1B5 RID: 57781 RVA: 0x0058E7D0 File Offset: 0x0058C9D0
			private bool ParseXml(XmlReader reader)
			{
				if (reader.MoveToContent() != XmlNodeType.Element || !reader.HasAttributes)
				{
					return false;
				}
				string namespaceURI = reader.NamespaceURI;
				while (reader.MoveToNextAttribute())
				{
					if (string.IsNullOrEmpty(reader.NamespaceURI) || !(reader.NamespaceURI != namespaceURI))
					{
						if (reader.LocalName == "maxRecipientsPerMessage")
						{
							this.m_MaxRecipientsPerMessage = SPOmsUtil.StringToInt32(reader.Value, 50, 1, 255);
						}
						else if (reader.LocalName == "maxMessagesPerSend")
						{
							this.m_MaxMessagesPerSend = SPOmsUtil.StringToInt32(reader.Value, 20, 1, 511);
						}
						else if (reader.LocalName == "maxSbcsPerMessage")
						{
							this.m_MaxSbcsPerMessage = SPOmsUtil.StringToInt32(reader.Value, 140, 32, 65535);
						}
						else if (reader.LocalName == "maxDbcsPerMessage")
						{
							this.m_MaxDbcsPerMessage = SPOmsUtil.StringToInt32(reader.Value, 70, 32, 65535);
						}
					}
				}
				reader.MoveToContent();
				return true;
			}

			// Token: 0x0600E1B6 RID: 57782 RVA: 0x0058E8E7 File Offset: 0x0058CAE7
			internal bool Validate()
			{
				return this.m_MaxRecipientsPerMessage > 0 && this.m_MaxMessagesPerSend > 0 && this.m_MaxSbcsPerMessage >= this.m_MaxDbcsPerMessage && this.m_MaxDbcsPerMessage > 0;
			}

			// Token: 0x04008DDC RID: 36316
			private const int s_MaxRecipientsPerMessage_Min = 1;

			// Token: 0x04008DDD RID: 36317
			private const int s_MaxRecipientsPerMessage_Max = 255;

			// Token: 0x04008DDE RID: 36318
			private const int s_MaxRecipientsPerMessage_Default = 50;

			// Token: 0x04008DDF RID: 36319
			private const int s_MaxMessagesPerSend_Min = 1;

			// Token: 0x04008DE0 RID: 36320
			private const int s_MaxMessagesPerSend_Max = 511;

			// Token: 0x04008DE1 RID: 36321
			private const int s_MaxMessagesPerSend_Default = 20;

			// Token: 0x04008DE2 RID: 36322
			private const int s_MaxSbcsPerMessage_Min = 32;

			// Token: 0x04008DE3 RID: 36323
			private const int s_MaxSbcsPerMessage_Max = 65535;

			// Token: 0x04008DE4 RID: 36324
			private const int s_MaxSbcsPerMessage_Default = 140;

			// Token: 0x04008DE5 RID: 36325
			private const int s_MaxDbcsPerMessage_Min = 32;

			// Token: 0x04008DE6 RID: 36326
			private const int s_MaxDbcsPerMessage_Max = 65535;

			// Token: 0x04008DE7 RID: 36327
			private const int s_MaxDbcsPerMessage_Default = 70;

			// Token: 0x04008DE8 RID: 36328
			public const string XmlTag = "SMS_SENDER";

			// Token: 0x04008DE9 RID: 36329
			private const string SmsSenderLTag = "LONG_SMS_SENDER";

			// Token: 0x04008DEA RID: 36330
			private bool m_IsLongSMS;

			// Token: 0x04008DEB RID: 36331
			private int m_MaxRecipientsPerMessage;

			// Token: 0x04008DEC RID: 36332
			private int m_MaxMessagesPerSend;

			// Token: 0x04008DED RID: 36333
			private int m_MaxSbcsPerMessage;

			// Token: 0x04008DEE RID: 36334
			private int m_MaxDbcsPerMessage;
		}

		// Token: 0x02001597 RID: 5527
		public class MmsSenderInfo
		{
			// Token: 0x170044E5 RID: 17637
			// (get) Token: 0x0600E1B7 RID: 57783 RVA: 0x0058E914 File Offset: 0x0058CB14
			public int MaxRecipientsPerMessage
			{
				get
				{
					return this.m_MaxRecipientsPerMessage;
				}
			}

			// Token: 0x170044E6 RID: 17638
			// (get) Token: 0x0600E1B8 RID: 57784 RVA: 0x0058E91C File Offset: 0x0058CB1C
			public int MaxSizePerMessage
			{
				get
				{
					return this.m_MaxSizePerMessage;
				}
			}

			// Token: 0x170044E7 RID: 17639
			// (get) Token: 0x0600E1B9 RID: 57785 RVA: 0x0058E924 File Offset: 0x0058CB24
			public int MaxSlidesPerMessage
			{
				get
				{
					return this.m_MaxSlidesPerMessage;
				}
			}

			// Token: 0x170044E8 RID: 17640
			// (get) Token: 0x0600E1BA RID: 57786 RVA: 0x0058E92C File Offset: 0x0058CB2C
			public bool SupportSlide
			{
				get
				{
					return this.m_SupportSlide;
				}
			}

			// Token: 0x0600E1BB RID: 57787 RVA: 0x0058E934 File Offset: 0x0058CB34
			internal MmsSenderInfo(XmlReader reader)
			{
				if (reader.MoveToContent() != XmlNodeType.Element || !reader.HasAttributes)
				{
					return;
				}
				string namespaceURI = reader.NamespaceURI;
				while (reader.MoveToNextAttribute())
				{
					if (string.IsNullOrEmpty(reader.NamespaceURI) || !(reader.NamespaceURI != namespaceURI))
					{
						if (reader.LocalName == "maxRecipientsPerMessage")
						{
							this.m_MaxRecipientsPerMessage = SPOmsUtil.StringToInt32(reader.Value, this.m_MaxRecipientsPerMessage, 1, 255);
						}
						else if (reader.LocalName == "maxSizePerMessage")
						{
							this.m_MaxSizePerMessage = SPOmsUtil.StringToInt32(reader.Value, this.m_MaxSizePerMessage, 1, 65535);
						}
						else if (reader.LocalName == "maxSlidesPerMessage")
						{
							this.m_MaxSlidesPerMessage = SPOmsUtil.StringToInt32(reader.Value, this.m_MaxSlidesPerMessage, 1, 255);
						}
						else if (reader.LocalName == "supportSlide")
						{
							this.m_SupportSlide = Convert.ToBoolean(reader.Value);
						}
					}
				}
			}

			// Token: 0x0600E1BC RID: 57788 RVA: 0x0058EA69 File Offset: 0x0058CC69
			internal bool Validate()
			{
				return this.m_MaxRecipientsPerMessage > 0 && this.m_MaxSizePerMessage > 0 && (!this.m_SupportSlide || this.m_MaxSlidesPerMessage > 0);
			}

			// Token: 0x04008DEF RID: 36335
			public const string XmlTag = "MMS_SENDER";

			// Token: 0x04008DF0 RID: 36336
			private int m_MaxRecipientsPerMessage = 50;

			// Token: 0x04008DF1 RID: 36337
			private int m_MaxSizePerMessage = 50000;

			// Token: 0x04008DF2 RID: 36338
			private int m_MaxSlidesPerMessage = 10;

			// Token: 0x04008DF3 RID: 36339
			private bool m_SupportSlide = true;
		}
	}
}
