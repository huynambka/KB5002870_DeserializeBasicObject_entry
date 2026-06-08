using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x0200138F RID: 5007
	[DataContract(Name = "SPRemoteEventResult", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class SPRemoteEventResult
	{
		// Token: 0x17003CD2 RID: 15570
		// (get) Token: 0x0600C8DB RID: 51419 RVA: 0x005065F6 File Offset: 0x005047F6
		// (set) Token: 0x0600C8DC RID: 51420 RVA: 0x005065FE File Offset: 0x005047FE
		[DataMember]
		public Dictionary<string, object> ChangedItemProperties
		{
			get
			{
				return this.ChangedItemPropertiesField;
			}
			set
			{
				this.ChangedItemPropertiesField = value;
			}
		}

		// Token: 0x17003CD3 RID: 15571
		// (get) Token: 0x0600C8DD RID: 51421 RVA: 0x00506607 File Offset: 0x00504807
		// (set) Token: 0x0600C8DE RID: 51422 RVA: 0x0050660F File Offset: 0x0050480F
		[DataMember]
		public string ErrorMessage
		{
			get
			{
				return this.errorMessageField;
			}
			set
			{
				this.errorMessageField = value;
			}
		}

		// Token: 0x17003CD4 RID: 15572
		// (get) Token: 0x0600C8DF RID: 51423 RVA: 0x00506618 File Offset: 0x00504818
		// (set) Token: 0x0600C8E0 RID: 51424 RVA: 0x00506620 File Offset: 0x00504820
		[DataMember]
		[Obsolete("Default list forms are committed through asynchronous XmlHttpRequests, so redirect urls specified in this way aren't followed by default.  In order to force a list form to follow a cancelation redirect url, set the list form web part's CSRRenderMode property to CSRRenderMode.ServerRender")]
		public string RedirectUrl
		{
			get
			{
				return this.redirectUrlField;
			}
			set
			{
				this.redirectUrlField = value;
			}
		}

		// Token: 0x17003CD5 RID: 15573
		// (get) Token: 0x0600C8E1 RID: 51425 RVA: 0x00506629 File Offset: 0x00504829
		// (set) Token: 0x0600C8E2 RID: 51426 RVA: 0x00506631 File Offset: 0x00504831
		[DataMember]
		public SPRemoteEventServiceStatus Status
		{
			get
			{
				return this.statusField;
			}
			set
			{
				this.statusField = value;
			}
		}

		// Token: 0x040081D1 RID: 33233
		private Dictionary<string, object> ChangedItemPropertiesField;

		// Token: 0x040081D2 RID: 33234
		private string errorMessageField;

		// Token: 0x040081D3 RID: 33235
		private string redirectUrlField;

		// Token: 0x040081D4 RID: 33236
		private SPRemoteEventServiceStatus statusField;
	}
}
