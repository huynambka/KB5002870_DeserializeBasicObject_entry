using System;
using System.Collections;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Ipc;
using System.Runtime.Remoting.Messaging;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPAdministrationOperationClient
{
	private static bool s_bIsInitialized;

	private static bool s_bIsChannelRegistered;

	private static bool s_bIsClientRegistered;

	private static object s_clientLock = new object();

	public static SPAdministrationOperation AdministrationOperation
	{
		get
		{
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Expected O, but got Unknown
			if (!s_bIsInitialized)
			{
				lock (s_clientLock)
				{
					if (!s_bIsInitialized)
					{
						IpcClientChannel ipcClientChannel = ChannelServices.GetChannel(null) as IpcClientChannel;
						if (ipcClientChannel == null)
						{
							if (s_bIsChannelRegistered)
							{
								ULS.SendTraceTag(842032181u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "{0}", "Could not find the registered channel for the admin operation.");
								s_bIsChannelRegistered = false;
							}
						}
						else
						{
							ULS.SendTraceTag(913662313u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "{0}", "A registered channel for the admin operation was found.");
							s_bIsChannelRegistered = true;
						}
						if (!s_bIsChannelRegistered)
						{
							try
							{
								IDictionary dictionary = new Hashtable();
								dictionary["name"] = null;
								dictionary["secure"] = "true";
								ipcClientChannel = new IpcClientChannel(dictionary, null);
								ChannelServices.RegisterChannel(ipcClientChannel, ensureSecurity: false);
								s_bIsChannelRegistered = true;
								ULS.SendTraceTag(913662314u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "{0}", "A channel was registered for the admin operation.");
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(842032182u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "An exception occured while registering the ipc client channel for the admin operation: {0}", ex.ToString());
								throw;
							}
						}
						if (!s_bIsClientRegistered)
						{
							try
							{
								WellKnownClientTypeEntry entry = new WellKnownClientTypeEntry(typeof(SPAdministrationOperation), "ipc://localhost:1014/SPAdministrationOperation.rem");
								RemotingConfiguration.RegisterWellKnownClientType(entry);
								s_bIsClientRegistered = true;
								ULS.SendTraceTag(913662315u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "{0}", "A remoting client was registered for the admin operation.");
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(842032183u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "An exception occured while registering the remoting client for the admin operation: {0}", ex2.ToString());
								throw;
							}
						}
						string objectURI;
						IMessageSink messageSink = ipcClientChannel.CreateMessageSink("ipc://localhost:1014/SPAdministrationOperation.rem", null, out objectURI);
						if (messageSink != null)
						{
							s_bIsInitialized = true;
							ULS.SendTraceTag(913662316u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "{0}", "A message sink was created for the admin operation.");
						}
						else
						{
							ULS.SendTraceTag(842032184u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "{0}", "The message sink necessary for remoting the admin operation could not be created.");
						}
					}
				}
			}
			if (!s_bIsInitialized)
			{
				return null;
			}
			return new SPAdministrationOperation();
		}
	}
}
