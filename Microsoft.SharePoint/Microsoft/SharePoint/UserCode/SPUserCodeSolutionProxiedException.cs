using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F3D RID: 7997
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPUserCodeSolutionProxiedException : Exception
	{
		// Token: 0x06013CC9 RID: 81097 RVA: 0x007ADE7B File Offset: 0x007AC07B
		private SPUserCodeSolutionProxiedException()
		{
		}

		// Token: 0x06013CCA RID: 81098 RVA: 0x007ADE84 File Offset: 0x007AC084
		internal SPUserCodeSolutionProxiedException(Exception exception)
			: base(exception.Message, (exception.InnerException != null) ? new SPUserCodeSolutionProxiedException(exception.InnerException) : null)
		{
			this.m_stackTrace = exception.StackTrace;
			this.m_typeName = exception.GetType().Name;
		}

		// Token: 0x17005F87 RID: 24455
		// (get) Token: 0x06013CCB RID: 81099 RVA: 0x007ADED0 File Offset: 0x007AC0D0
		public override string StackTrace
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_stackTrace;
			}
		}

		// Token: 0x17005F88 RID: 24456
		// (get) Token: 0x06013CCC RID: 81100 RVA: 0x007ADED8 File Offset: 0x007AC0D8
		internal string TypeName
		{
			get
			{
				return this.m_typeName;
			}
		}

		// Token: 0x06013CCD RID: 81101 RVA: 0x007ADEE0 File Offset: 0x007AC0E0
		private SPUserCodeSolutionProxiedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.m_stackTrace = info.GetString("proxyStackTrace");
			this.m_typeName = info.GetString("proxyTypeName");
		}

		// Token: 0x06013CCE RID: 81102 RVA: 0x007ADF0C File Offset: 0x007AC10C
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("proxyStackTrace", this.m_stackTrace);
			info.AddValue("proxyTypeName", this.m_typeName);
		}

		// Token: 0x0400CF48 RID: 53064
		private string m_stackTrace;

		// Token: 0x0400CF49 RID: 53065
		private string m_typeName;
	}
}
