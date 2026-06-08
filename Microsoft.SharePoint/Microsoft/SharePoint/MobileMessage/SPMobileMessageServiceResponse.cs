using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001593 RID: 5523
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPMobileMessageServiceResponse
	{
		// Token: 0x170044D2 RID: 17618
		// (get) Token: 0x0600E195 RID: 57749 RVA: 0x0058E243 File Offset: 0x0058C443
		public string Xml
		{
			get
			{
				return this.m_Xml;
			}
		}

		// Token: 0x170044D3 RID: 17619
		// (get) Token: 0x0600E196 RID: 57750 RVA: 0x0058E24B File Offset: 0x0058C44B
		// (set) Token: 0x0600E197 RID: 57751 RVA: 0x0058E253 File Offset: 0x0058C453
		public SPMobileMessageServiceErrorCode ErrorCode
		{
			get
			{
				return this.m_ErrorCode;
			}
			internal set
			{
				this.m_ErrorCode = value;
			}
		}

		// Token: 0x170044D4 RID: 17620
		// (get) Token: 0x0600E198 RID: 57752 RVA: 0x0058E25C File Offset: 0x0058C45C
		// (set) Token: 0x0600E199 RID: 57753 RVA: 0x0058E264 File Offset: 0x0058C464
		public string ErrorText
		{
			get
			{
				return this.m_ErrorText;
			}
			internal set
			{
				this.m_ErrorText = value;
			}
		}

		// Token: 0x170044D5 RID: 17621
		// (get) Token: 0x0600E19A RID: 57754 RVA: 0x0058E26D File Offset: 0x0058C46D
		public bool IsValid
		{
			get
			{
				return this.ErrorCode == SPMobileMessageServiceErrorCode.Success;
			}
		}

		// Token: 0x0600E19B RID: 57755 RVA: 0x0058E278 File Offset: 0x0058C478
		public SPMobileMessageServiceResponse(string responseXml)
		{
			this.m_Xml = responseXml;
			this.Parse();
		}

		// Token: 0x0600E19C RID: 57756 RVA: 0x0058E2A0 File Offset: 0x0058C4A0
		public SPMobileMessageServiceResponse(Exception e)
		{
			if (e != null)
			{
				this.m_ErrorCode = SPErrorCodeHelper.FromException(e);
				this.m_ErrorText = e.Message;
				return;
			}
			throw new ArgumentNullException("e");
		}

		// Token: 0x0600E19D RID: 57757 RVA: 0x0058E2EC File Offset: 0x0058C4EC
		private void Parse()
		{
			this.ErrorCode = SPMobileMessageServiceErrorCode.InvalidResponse;
			if (!string.IsNullOrEmpty(this.Xml))
			{
				try
				{
					this.ParseWorker(this.Xml);
					if (this.Validate())
					{
						this.ErrorCode = SPMobileMessageServiceErrorCode.Success;
					}
				}
				catch (XmlException)
				{
				}
				catch (FormatException)
				{
				}
				catch (OverflowException)
				{
				}
				catch (ArgumentNullException)
				{
				}
			}
		}

		// Token: 0x0600E19E RID: 57758
		protected internal abstract void ParseWorker(string responseXml);

		// Token: 0x0600E19F RID: 57759
		protected internal abstract bool Validate();

		// Token: 0x04008DC8 RID: 36296
		protected internal string m_Namespace;

		// Token: 0x04008DC9 RID: 36297
		private SPMobileMessageServiceErrorCode m_ErrorCode = SPMobileMessageServiceErrorCode.InvalidResponse;

		// Token: 0x04008DCA RID: 36298
		private string m_ErrorText = string.Empty;

		// Token: 0x04008DCB RID: 36299
		private string m_Xml;
	}
}
