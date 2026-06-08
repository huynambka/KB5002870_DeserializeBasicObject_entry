using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public abstract class SPUserSettingsProviderFeatureReceiver : SPFeatureReceiver
{
	public abstract Guid UserSettingsProviderIdentifier { get; }

	public abstract string UserSettingsProviderAssemblyName { get; }

	public abstract string UserSettingsProviderTypeName { get; }

	public abstract string UserSettingsProviderDisplayName { get; }

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(820610u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.Verbose, "Registering User Settings Provider '{0}'", UserSettingsProviderDisplayName);
		SPUserSettingsProviderManager local = SPUserSettingsProviderManager.Local;
		if (null == local)
		{
			ULS.SendTraceTag(820611u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.Unexpected, "SPUserSettingsProviderManager has not been provisioned.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "UserSettingsProviderManagerNotAvailable"));
		}
		try
		{
			SPUserSettingsProviderDefinition uspDefinition = new SPUserSettingsProviderDefinition(UserSettingsProviderDisplayName, UserSettingsProviderAssemblyName, UserSettingsProviderTypeName);
			local.AddUserSettingsProvider(UserSettingsProviderIdentifier, uspDefinition);
			local.Update();
			SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(local.Farm);
			SPWebApplicationCollection sPWebApplicationCollection = null;
			List<SPWebApplication> list = new List<SPWebApplication>();
			foreach (SPWebService item in sPWebServiceCollection)
			{
				sPWebApplicationCollection = item.WebApplications;
				foreach (SPWebApplication item2 in sPWebApplicationCollection)
				{
					if (item2.IsAdministrationWebApplication)
					{
						list.Add(item2);
					}
				}
			}
			foreach (SPWebApplication item3 in list)
			{
				List<SPUserSettingsProvider> list2 = new List<SPUserSettingsProvider>();
				if (local.UserSettingsProviders != null)
				{
					list2.AddRange(local.UserSettingsProviders);
				}
				if (list2.Count == 1 && item3.UserSettingsProvider == null)
				{
					item3.UserSettingsProvider = list2[0];
					item3.Update();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(820612u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error registering User Settings Provider '{0}'", UserSettingsProviderDisplayName, ex);
			throw;
		}
		ULS.SendTraceTag(820613u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.Verbose, "Done registering User Settings Provider '{0}'", UserSettingsProviderDisplayName);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(820614u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.Verbose, "Unregistering User Settings Provider '{0}'", UserSettingsProviderDisplayName);
		SPUserSettingsProviderManager local = SPUserSettingsProviderManager.Local;
		if (null == local)
		{
			ULS.SendTraceTag(820615u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.Unexpected, "SPUserSettingsProviderManager has not been provisioned.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "UserSettingsProviderManagerNotAvailable"));
		}
		try
		{
			local.RemoveUserSettingsProvider(UserSettingsProviderIdentifier);
			local.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(820616u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error unregistering User Settings Provider '{0}'", UserSettingsProviderDisplayName, ex);
			throw;
		}
		ULS.SendTraceTag(820617u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.Verbose, "Done unregistering User Settings Provider '{0}'", UserSettingsProviderDisplayName);
	}
}
