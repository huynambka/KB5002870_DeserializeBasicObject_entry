using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C30 RID: 3120
	[Guid("85cd3815-b2c6-4a64-9bca-63a17eb06930")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUsageReceiverDefinition : SPPersistedObject
	{
		// Token: 0x060085F5 RID: 34293 RVA: 0x003BA5C0 File Offset: 0x003B87C0
		public SPUsageReceiverDefinition()
		{
		}

		// Token: 0x060085F6 RID: 34294 RVA: 0x003BA5C8 File Offset: 0x003B87C8
		internal SPUsageReceiverDefinition(SPUsageDefinition usageDefinition, string receiverAssembly, string receiverClass)
			: base(SPConstants.DefaultLocalObjectName, usageDefinition)
		{
			if (usageDefinition == null)
			{
				throw new ArgumentNullException("usageDefinition");
			}
			if (string.IsNullOrEmpty(receiverAssembly))
			{
				throw new ArgumentNullException("receiverAssembly");
			}
			if (string.IsNullOrEmpty(receiverClass))
			{
				throw new ArgumentNullException("receiverClass");
			}
			this.m_ReceiverAssembly = receiverAssembly.Trim();
			this.m_ReceiverClass = receiverClass.Trim();
			this.m_ReceiverId = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[] { this.m_ReceiverClass, this.m_ReceiverAssembly }).ToLower(CultureInfo.InvariantCulture);
		}

		// Token: 0x170027D3 RID: 10195
		// (get) Token: 0x060085F7 RID: 34295 RVA: 0x003BA66C File Offset: 0x003B886C
		public new string Name
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x170027D4 RID: 10196
		// (get) Token: 0x060085F8 RID: 34296 RVA: 0x003BA674 File Offset: 0x003B8874
		// (set) Token: 0x060085F9 RID: 34297 RVA: 0x003BA67C File Offset: 0x003B887C
		public string ReceiverAssembly
		{
			get
			{
				return this.m_ReceiverAssembly;
			}
			set
			{
				this.m_ReceiverAssembly = value;
			}
		}

		// Token: 0x170027D5 RID: 10197
		// (get) Token: 0x060085FA RID: 34298 RVA: 0x003BA685 File Offset: 0x003B8885
		// (set) Token: 0x060085FB RID: 34299 RVA: 0x003BA68D File Offset: 0x003B888D
		public string ReceiverClass
		{
			get
			{
				return this.m_ReceiverClass;
			}
			set
			{
				this.m_ReceiverClass = value;
			}
		}

		// Token: 0x170027D6 RID: 10198
		// (get) Token: 0x060085FC RID: 34300 RVA: 0x003BA696 File Offset: 0x003B8896
		internal SPUsageReceiver ReceiverObject
		{
			get
			{
				return this.ReceiverObjectCore(this.ReceiverAssembly, this.ReceiverClass);
			}
		}

		// Token: 0x170027D7 RID: 10199
		// (get) Token: 0x060085FD RID: 34301 RVA: 0x003BA6AA File Offset: 0x003B88AA
		internal string ReveiverId
		{
			get
			{
				return this.m_ReceiverId;
			}
		}

		// Token: 0x060085FE RID: 34302 RVA: 0x003BA6B4 File Offset: 0x003B88B4
		internal SPUsageReceiver ReceiverObjectCore(string receiverAssembly, string receiverClass)
		{
			if (this.m_UsageReceiver == null)
			{
				Assembly assembly = null;
				try
				{
					assembly = Assembly.Load(receiverAssembly);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943207536U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to load assembly '{0}' for SPUsageReceiver '{1}'. Error message: {2}", new object[] { receiverAssembly, this.TypeName, ex.Message });
					throw;
				}
				try
				{
					Type type = assembly.GetType(receiverClass);
					object obj = Activator.CreateInstance(type);
					this.m_UsageReceiver = (SPUsageReceiver)obj;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(943207537U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to create type '{0}' of assembly '{1}' for SPUsageReceiver '{2}'. Error message: {3}", new object[] { receiverClass, receiverAssembly, this.TypeName, ex2.Message });
					throw;
				}
			}
			return this.m_UsageReceiver;
		}

		// Token: 0x060085FF RID: 34303 RVA: 0x003BA798 File Offset: 0x003B8998
		internal static string GetReceiverId(Type receiverType)
		{
			if (receiverType == null)
			{
				return string.Empty;
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[]
			{
				receiverType.FullName,
				receiverType.Assembly.FullName
			}).ToLower(CultureInfo.InvariantCulture);
		}

		// Token: 0x04004B66 RID: 19302
		[Persisted]
		private string m_ReceiverAssembly;

		// Token: 0x04004B67 RID: 19303
		[Persisted]
		private string m_ReceiverClass;

		// Token: 0x04004B68 RID: 19304
		[Persisted]
		private string m_ReceiverId;

		// Token: 0x04004B69 RID: 19305
		private SPUsageReceiver m_UsageReceiver;
	}
}
