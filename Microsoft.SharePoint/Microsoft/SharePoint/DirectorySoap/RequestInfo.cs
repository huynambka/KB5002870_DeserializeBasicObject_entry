using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DirectorySoap
{
	// Token: 0x0200133F RID: 4927
	[XmlType(Namespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/")]
	[GeneratedCode("wsdl", "2.0.50727.42")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class RequestInfo
	{
		// Token: 0x17003B69 RID: 15209
		// (get) Token: 0x0600C531 RID: 50481 RVA: 0x004F88DF File Offset: 0x004F6ADF
		// (set) Token: 0x0600C532 RID: 50482 RVA: 0x004F88E7 File Offset: 0x004F6AE7
		public string RequestorEmail
		{
			get
			{
				return this.requestorEmailField;
			}
			set
			{
				this.requestorEmailField = value;
			}
		}

		// Token: 0x17003B6A RID: 15210
		// (get) Token: 0x0600C533 RID: 50483 RVA: 0x004F88F0 File Offset: 0x004F6AF0
		// (set) Token: 0x0600C534 RID: 50484 RVA: 0x004F88F8 File Offset: 0x004F6AF8
		public string Justification
		{
			get
			{
				return this.justificationField;
			}
			set
			{
				this.justificationField = value;
			}
		}

		// Token: 0x17003B6B RID: 15211
		// (get) Token: 0x0600C535 RID: 50485 RVA: 0x004F8901 File Offset: 0x004F6B01
		// (set) Token: 0x0600C536 RID: 50486 RVA: 0x004F8909 File Offset: 0x004F6B09
		public Guid RequestId
		{
			get
			{
				return this.requestIdField;
			}
			set
			{
				this.requestIdField = value;
			}
		}

		// Token: 0x0400741D RID: 29725
		private string requestorEmailField;

		// Token: 0x0400741E RID: 29726
		private string justificationField;

		// Token: 0x0400741F RID: 29727
		private Guid requestIdField;
	}
}
