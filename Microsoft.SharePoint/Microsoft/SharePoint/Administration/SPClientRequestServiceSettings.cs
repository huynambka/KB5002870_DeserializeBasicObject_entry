using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200079E RID: 1950
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPClientRequestServiceSettings : SPAutoSerializingObject
	{
		// Token: 0x170014D2 RID: 5330
		// (get) Token: 0x06004BCB RID: 19403 RVA: 0x0024D48A File Offset: 0x0024B68A
		// (set) Token: 0x06004BCC RID: 19404 RVA: 0x0024D492 File Offset: 0x0024B692
		public int MaxReceivedMessageSize
		{
			get
			{
				return this.m_MaxReceivedMessageSize;
			}
			set
			{
				this.m_MaxReceivedMessageSize = value;
			}
		}

		// Token: 0x170014D3 RID: 5331
		// (get) Token: 0x06004BCD RID: 19405 RVA: 0x0024D49B File Offset: 0x0024B69B
		// (set) Token: 0x06004BCE RID: 19406 RVA: 0x0024D4A3 File Offset: 0x0024B6A3
		public int MaxParseMessageSize
		{
			get
			{
				return this.m_MaxParseMessageSize;
			}
			set
			{
				this.m_MaxParseMessageSize = value;
			}
		}

		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x06004BCF RID: 19407 RVA: 0x0024D4AC File Offset: 0x0024B6AC
		// (set) Token: 0x06004BD0 RID: 19408 RVA: 0x0024D4B4 File Offset: 0x0024B6B4
		public int ExecutionTimeVerboseLoggingThreshold
		{
			get
			{
				return this.m_ExecutionTimeVerboseLoggingThreshold;
			}
			set
			{
				this.m_ExecutionTimeVerboseLoggingThreshold = value;
			}
		}

		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x06004BD1 RID: 19409 RVA: 0x0024D4BD File Offset: 0x0024B6BD
		// (set) Token: 0x06004BD2 RID: 19410 RVA: 0x0024D4C5 File Offset: 0x0024B6C5
		public int SqlQueryVerboseLoggingThreshold
		{
			get
			{
				return this.m_SqlQueryVerboseLoggingThreshold;
			}
			set
			{
				this.m_SqlQueryVerboseLoggingThreshold = value;
			}
		}

		// Token: 0x04002EDA RID: 11994
		[Persisted]
		private int m_MaxReceivedMessageSize;

		// Token: 0x04002EDB RID: 11995
		[Persisted]
		private int m_MaxParseMessageSize;

		// Token: 0x04002EDC RID: 11996
		[Persisted]
		private int m_ExecutionTimeVerboseLoggingThreshold;

		// Token: 0x04002EDD RID: 11997
		[Persisted]
		private int m_SqlQueryVerboseLoggingThreshold;
	}
}
