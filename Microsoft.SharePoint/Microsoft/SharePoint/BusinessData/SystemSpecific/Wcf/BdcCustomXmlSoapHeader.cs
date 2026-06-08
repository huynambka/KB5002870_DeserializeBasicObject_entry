using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.ServiceModel.Channels;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037A5 RID: 14245
	internal class BdcCustomXmlSoapHeader : MessageHeader, IUsernamePassword
	{
		// Token: 0x06020FCC RID: 135116 RVA: 0x00B6ED98 File Offset: 0x00B6CF98
		static BdcCustomXmlSoapHeader()
		{
			BdcCustomXmlSoapHeader.xmlReaderSettings.IgnoreComments = true;
			BdcCustomXmlSoapHeader.xmlReaderSettings.IgnoreWhitespace = true;
		}

		// Token: 0x06020FCD RID: 135117 RVA: 0x00B6EDBC File Offset: 0x00B6CFBC
		public BdcCustomXmlSoapHeader(string xmlBlob, string usernameKeyword, string passwordKeyword)
		{
			if (string.IsNullOrEmpty(xmlBlob))
			{
				throw new ArgumentNullException("xmlBlob");
			}
			if (string.IsNullOrEmpty(usernameKeyword))
			{
				throw new ArgumentNullException("usernameKeyword");
			}
			if (string.IsNullOrEmpty(passwordKeyword))
			{
				throw new ArgumentNullException("passwordKeyword");
			}
			this.xmlBlob = xmlBlob;
			this.usernameKeyword = usernameKeyword;
			this.passwordKeyword = passwordKeyword;
		}

		// Token: 0x1700A79A RID: 42906
		// (get) Token: 0x06020FCE RID: 135118 RVA: 0x00B6EE1D File Offset: 0x00B6D01D
		// (set) Token: 0x06020FCF RID: 135119 RVA: 0x00B6EE25 File Offset: 0x00B6D025
		public SecureString UserName
		{
			get
			{
				return this.secureUsername;
			}
			set
			{
				this.secureUsername = value;
			}
		}

		// Token: 0x1700A79B RID: 42907
		// (get) Token: 0x06020FD0 RID: 135120 RVA: 0x00B6EE2E File Offset: 0x00B6D02E
		// (set) Token: 0x06020FD1 RID: 135121 RVA: 0x00B6EE36 File Offset: 0x00B6D036
		public SecureString Password
		{
			get
			{
				return this.securePassword;
			}
			set
			{
				this.securePassword = value;
			}
		}

		// Token: 0x1700A79C RID: 42908
		// (get) Token: 0x06020FD2 RID: 135122 RVA: 0x00B6EE3F File Offset: 0x00B6D03F
		public override string Name
		{
			get
			{
				return "CustomHeaderName";
			}
		}

		// Token: 0x1700A79D RID: 42909
		// (get) Token: 0x06020FD3 RID: 135123 RVA: 0x00B6EE46 File Offset: 0x00B6D046
		public override string Namespace
		{
			get
			{
				return "CustomHeaderNamespace";
			}
		}

		// Token: 0x06020FD4 RID: 135124 RVA: 0x00B6EE50 File Offset: 0x00B6D050
		protected override void OnWriteStartHeader(XmlDictionaryWriter writer, MessageVersion messageVersion)
		{
			this.Initialize();
			if (this.soapHeaderXmlReader.IsStartElement())
			{
				string prefix = this.soapHeaderXmlReader.Prefix;
				string localName = this.soapHeaderXmlReader.LocalName;
				this.ns = this.soapHeaderXmlReader.NamespaceURI;
				writer.WriteStartElement(prefix, localName, this.ns);
				if (this.soapHeaderXmlReader.HasAttributes)
				{
					writer.WriteAttributes(this.soapHeaderXmlReader, false);
				}
				this.soapHeaderXmlReader.ReadStartElement();
				return;
			}
			ULS.SendTraceTag(1630892849U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Xml format of custom soap xml header was wrong");
			throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_CustomSoapHeader_InvalidSoapXmlStart"));
		}

		// Token: 0x06020FD5 RID: 135125 RVA: 0x00B6EEF7 File Offset: 0x00B6D0F7
		protected override void OnWriteHeaderContents(XmlDictionaryWriter writer, MessageVersion messageVersion)
		{
			writer.WriteNode(this.soapHeaderXmlReader.ReadSubtree(), false);
			this.soapHeaderXmlReader.Close();
		}

		// Token: 0x06020FD6 RID: 135126 RVA: 0x00B6EF18 File Offset: 0x00B6D118
		private void Initialize()
		{
			ULS.SendTraceTag(1630892850U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Initializing custom xml soap header");
			string text = this.xmlBlob;
			IntPtr intPtr = (IntPtr)0;
			string text2;
			try
			{
				intPtr = Marshal.SecureStringToBSTR(this.secureUsername);
				text2 = Marshal.PtrToStringBSTR(intPtr);
			}
			finally
			{
				Marshal.FreeBSTR(intPtr);
				this.secureUsername.Dispose();
				this.secureUsername = null;
			}
			string text3;
			try
			{
				intPtr = Marshal.SecureStringToBSTR(this.securePassword);
				text3 = Marshal.PtrToStringBSTR(intPtr);
			}
			finally
			{
				Marshal.FreeBSTR(intPtr);
				this.securePassword.Dispose();
				this.securePassword = null;
			}
			ULS.SendTraceTag(1630892851U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting username and password for custom xml soap header");
			text = this.xmlBlob.Replace(this.usernameKeyword, SecurityElement.Escape(text2));
			text = text.Replace(this.passwordKeyword, SecurityElement.Escape(text3));
			using (StringReader stringReader = new StringReader(text))
			{
				this.soapHeaderXmlReader = XmlReader.Create(stringReader, BdcCustomXmlSoapHeader.xmlReaderSettings);
			}
			ULS.SendTraceTag(1630892852U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Username and password set for custom xml soap header");
		}

		// Token: 0x0401ABEA RID: 109546
		private readonly string xmlBlob;

		// Token: 0x0401ABEB RID: 109547
		private readonly string usernameKeyword;

		// Token: 0x0401ABEC RID: 109548
		private readonly string passwordKeyword;

		// Token: 0x0401ABED RID: 109549
		private XmlReader soapHeaderXmlReader;

		// Token: 0x0401ABEE RID: 109550
		private string ns;

		// Token: 0x0401ABEF RID: 109551
		private SecureString secureUsername;

		// Token: 0x0401ABF0 RID: 109552
		private SecureString securePassword;

		// Token: 0x0401ABF1 RID: 109553
		private static XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
	}
}
