using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class VariationsItemGroupIdGenerator : SPItemEventReceiver
{
	private const string VariationsItemGroupIdGeneratorName = "VariationsItemGroupIdGenerator";

	internal static void Register(SPList list)
	{
		ULS.SendTraceTag(1406742u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Registering variations group id generator event receiver on '{0}'", list.RootFolder.ServerRelativeUrl);
		SPEventReceiverDefinitionCollection eventReceivers = list.EventReceivers;
		Type typeFromHandle = typeof(VariationsItemGroupIdGenerator);
		string fullName = typeFromHandle.FullName;
		string assemblyName = typeFromHandle.Assembly.FullName.ToString();
		CommonUtilities.AddEventHandler(eventReceivers, "VariationsItemGroupIdGenerator", assemblyName, fullName, (SPEventReceiverType)1, 100, (SPEventReceiverSynchronization)1);
		ULS.SendTraceTag(1406743u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Successfully registered variations group id generator event receiver on '{0}'", list.RootFolder.ServerRelativeUrl);
	}

	public override void ItemAdding(SPItemEventProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		Guid guid = Guid.NewGuid();
		try
		{
			properties.AfterProperties["VariationsItemGroupID"] = guid.ToString();
		}
		catch (Exception ex)
		{
			if (CommonUtilities.IsFatalException(ex))
			{
				throw;
			}
		}
	}
}
