using System;
using System.Collections;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Ipc;
using System.Runtime.Remoting.Messaging;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000719 RID: 1817
	internal class SPAdministrationOperationClient
	{
		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x060046AD RID: 18093 RVA: 0x0022E8B4 File Offset: 0x0022CAB4
		public static SPAdministrationOperation AdministrationOperation
		{
			get
			{
				if (!SPAdministrationOperationClient.s_bIsInitialized)
				{
					lock (SPAdministrationOperationClient.s_clientLock)
					{
						if (!SPAdministrationOperationClient.s_bIsInitialized)
						{
							IpcClientChannel ipcClientChannel = ChannelServices.GetChannel(null) as IpcClientChannel;
							if (ipcClientChannel == null)
							{
								if (SPAdministrationOperationClient.s_bIsChannelRegistered)
								{
									ULS.SendTraceTag(842032181U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "{0}", new object[] { "Could not find the registered channel for the admin operation." });
									SPAdministrationOperationClient.s_bIsChannelRegistered = false;
								}
							}
							else
							{
								ULS.SendTraceTag(913662313U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "{0}", new object[] { "A registered channel for the admin operation was found." });
								SPAdministrationOperationClient.s_bIsChannelRegistered = true;
							}
							if (!SPAdministrationOperationClient.s_bIsChannelRegistered)
							{
								try
								{
									IDictionary dictionary = new Hashtable();
									dictionary["name"] = null;
									dictionary["secure"] = "true";
									ipcClientChannel = new IpcClientChannel(dictionary, null);
									ChannelServices.RegisterChannel(ipcClientChannel, false);
									SPAdministrationOperationClient.s_bIsChannelRegistered = true;
									ULS.SendTraceTag(913662314U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "{0}", new object[] { "A channel was registered for the admin operation." });
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(842032182U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "An exception occured while registering the ipc client channel for the admin operation: {0}", new object[] { ex.ToString() });
									throw;
								}
							}
							if (!SPAdministrationOperationClient.s_bIsClientRegistered)
							{
								try
								{
									WellKnownClientTypeEntry wellKnownClientTypeEntry = new WellKnownClientTypeEntry(typeof(SPAdministrationOperation), "ipc://localhost:1014/SPAdministrationOperation.rem");
									RemotingConfiguration.RegisterWellKnownClientType(wellKnownClientTypeEntry);
									SPAdministrationOperationClient.s_bIsClientRegistered = true;
									ULS.SendTraceTag(913662315U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "{0}", new object[] { "A remoting client was registered for the admin operation." });
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(842032183U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "An exception occured while registering the remoting client for the admin operation: {0}", new object[] { ex2.ToString() });
									throw;
								}
							}
							string text;
							IMessageSink messageSink = ipcClientChannel.CreateMessageSink("ipc://localhost:1014/SPAdministrationOperation.rem", null, out text);
							if (messageSink != null)
							{
								SPAdministrationOperationClient.s_bIsInitialized = true;
								ULS.SendTraceTag(913662316U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "{0}", new object[] { "A message sink was created for the admin operation." });
							}
							else
							{
								ULS.SendTraceTag(842032184U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "{0}", new object[] { "The message sink necessary for remoting the admin operation could not be created." });
							}
						}
					}
				}
				if (!SPAdministrationOperationClient.s_bIsInitialized)
				{
					return null;
				}
				return new SPAdministrationOperation();
			}
		}

		// Token: 0x04002CAC RID: 11436
		private static bool s_bIsInitialized;

		// Token: 0x04002CAD RID: 11437
		private static bool s_bIsChannelRegistered;

		// Token: 0x04002CAE RID: 11438
		private static bool s_bIsClientRegistered;

		// Token: 0x04002CAF RID: 11439
		private static object s_clientLock = new object();
	}
}
