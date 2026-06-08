using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F32 RID: 7986
	internal class SPUserCodeServiceMapServer
	{
		// Token: 0x17005F79 RID: 24441
		// (get) Token: 0x06013C92 RID: 81042 RVA: 0x007AD82E File Offset: 0x007ABA2E
		// (set) Token: 0x06013C93 RID: 81043 RVA: 0x007AD836 File Offset: 0x007ABA36
		public SPUserCodeServiceInstance Instance
		{
			get
			{
				return this.instance;
			}
			set
			{
				this.instance = value;
			}
		}

		// Token: 0x06013C94 RID: 81044 RVA: 0x007AD83F File Offset: 0x007ABA3F
		public SPUserCodeServiceMapServer(SPUserCodeServiceInstance instance)
		{
			this.instance = instance;
		}

		// Token: 0x06013C95 RID: 81045 RVA: 0x007AD850 File Offset: 0x007ABA50
		public ISPUserCodeExecutionHostProxy Open()
		{
			ISPUserCodeExecutionHostProxy ispuserCodeExecutionHostProxy = null;
			try
			{
				object @object = Activator.GetObject(typeof(ISPUserCodeExecutionHostProxy), this.instance.ServiceUrl);
				ispuserCodeExecutionHostProxy = @object as ISPUserCodeExecutionHostProxy;
			}
			catch (Exception ex)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717908587U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorActivatingRemoteWorkerProcessObjectException", new object[0]), ex), null, new object[0]);
			}
			return ispuserCodeExecutionHostProxy;
		}

		// Token: 0x06013C96 RID: 81046 RVA: 0x007AD8C4 File Offset: 0x007ABAC4
		public bool Ping()
		{
			bool flag = true;
			string text = null;
			if (null != this.instance)
			{
				text = this.instance.ServiceUrl;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "<unknown>";
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "SPUserCodeServiceMapServer call into user code host at service {0} to see if it is alive.", new object[] { text });
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(7177610U), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, text2))
			{
				try
				{
					ISPUserCodeExecutionHostProxy ispuserCodeExecutionHostProxy = this.Open();
					flag = ispuserCodeExecutionHostProxy.Ping();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7177611U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Failed to contact user code host at service {0}. Exception will be ignored. Exception: {1}", new object[]
					{
						text,
						ex.ToString()
					});
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0400CF3A RID: 53050
		private SPUserCodeServiceInstance instance;
	}
}
