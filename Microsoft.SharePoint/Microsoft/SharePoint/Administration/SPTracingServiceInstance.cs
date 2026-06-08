using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A38 RID: 2616
	[Guid("B3CEA58C-2167-49dd-8526-3833F6ADF7B4")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTracingServiceInstance : SPWindowsServiceInstance
	{
		// Token: 0x06006D2E RID: 27950 RVA: 0x00333BB2 File Offset: 0x00331DB2
		public SPTracingServiceInstance()
		{
		}

		// Token: 0x06006D2F RID: 27951 RVA: 0x00333BBA File Offset: 0x00331DBA
		internal SPTracingServiceInstance(string name, SPServer server, SPTracingService service)
			: base(name, server, service)
		{
			this.Status = SPObjectStatus.Online;
		}

		// Token: 0x17001EEC RID: 7916
		// (get) Token: 0x06006D30 RID: 27952 RVA: 0x00333BCC File Offset: 0x00331DCC
		internal static SPTracingServiceInstance Local
		{
			get
			{
				return SPServer.Local.ServiceInstances.GetValue<SPTracingServiceInstance>();
			}
		}

		// Token: 0x06006D31 RID: 27953 RVA: 0x00333BE0 File Offset: 0x00331DE0
		internal static void StaticStart()
		{
			try
			{
				string text = SPUtilityInternal.GetLocalMachineRegistryValue("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", "LogDir");
				text = Environment.ExpandEnvironmentVariables(text);
				Directory.CreateDirectory(text);
				SPServer.GivePermissions(new DirectoryInfo(text), WellKnownSidType.LocalServiceSid, FileSystemRights.ReadData | FileSystemRights.WriteData | FileSystemRights.AppendData | FileSystemRights.ReadExtendedAttributes | FileSystemRights.WriteExtendedAttributes | FileSystemRights.ReadAttributes | FileSystemRights.WriteAttributes | FileSystemRights.Delete | FileSystemRights.ReadPermissions);
				SPWindowsServiceInstance.Enable(SPConstants.TraceServiceName, true);
				SPAdvApi32.StartService(SPConstants.TraceServiceName);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06006D32 RID: 27954 RVA: 0x00333C48 File Offset: 0x00331E48
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.SingleServerFarm == serverRole || SPServerRole.Application == serverRole || SPServerRole.WebFrontEnd == serverRole || SPServerRole.DistributedCache == serverRole || SPServerRole.Search == serverRole || SPServerRole.Custom == serverRole;
		}
	}
}
