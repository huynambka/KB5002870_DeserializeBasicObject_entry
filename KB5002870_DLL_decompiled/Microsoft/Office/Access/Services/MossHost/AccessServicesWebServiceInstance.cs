using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.MossHost;

[Guid("987A83BB-137B-40a4-9A95-12C2137AF685")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class AccessServicesWebServiceInstance : SPIisWebServiceInstance
{
	public override string TypeName => BrandStrings.AccessServices;

	public override string DisplayName => BrandStrings.AccessServices;

	internal static AccessServicesWebServiceInstance Local
	{
		get
		{
			try
			{
				SPServer local = SPServer.Local;
				if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(566169u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceInstance.Local: There is no SPServer.Local.");
					ULSEvent.eventAccSrvAdsUnableToObtainSPServiceOrInstances.Send();
					throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_UnableToObtainSPServiceOrInstances));
				}
				if (local.ServiceInstances == null)
				{
					ULS.SendTraceTag(566170u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceInstance.Local: There are not ServiceInstances.");
					ULSEvent.eventAccSrvAdsUnableToObtainSPServiceOrInstances.Send();
					throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_UnableToObtainSPServiceOrInstances));
				}
				AccessServicesWebServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)local.ServiceInstances).GetValue<AccessServicesWebServiceInstance>();
				if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(566171u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceInstance.Local: There is no AccessServicesWebServiceInstance.");
					ULSEvent.eventAccSrvAdsUnableToObtainAccessWebServiceInstance.Send();
					throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_UnableToObtainAccessWebServiceInstance));
				}
				return value;
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(566172u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceInstance.Local: Failed to retrieve instance. invalid operatiotion ex: {0}.", ex.Message);
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(566173u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceInstance.Local: Failed to retrieve instance. ex: {0}.", ex2.Message);
				ULSEvent.eventAccSrvConfigDbAccessFailed_sss.Send(BrandStrings.AccessServices, BrandStrings.OfficeServerSharedServicesDatabase, ex2.Message);
				throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_FailedToRetrieveAccessServiceApplication));
			}
		}
	}

	internal static bool IsLocalInstanceOnline
	{
		get
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Invalid comparison between Unknown and I4
			try
			{
				bool result = false;
				SPServer local = SPServer.Local;
				if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
				{
					AccessServicesWebServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)local.ServiceInstances).GetValue<AccessServicesWebServiceInstance>();
					if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
					{
						result = (int)((SPPersistedObject)value).Status == 0;
					}
				}
				return result;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(566175u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "AccessServicesWebServiceInstance.IsLocalInstanceOnline: caught an unexpected exception. Exception: {0}", ex);
				throw;
			}
		}
	}

	internal bool IsOnline => (int)((SPPersistedObject)this).Status == 0;

	internal bool IsLocal
	{
		get
		{
			SPServer local = SPServer.Local;
			SPServer server = ((SPServiceInstance)this).Server;
			return (SPPersistedObject)(object)local != (SPPersistedObject)null && ((SPPersistedObject)local).Id == ((SPPersistedObject)server).Id;
		}
	}

	public AccessServicesWebServiceInstance()
	{
	}

	internal AccessServicesWebServiceInstance(SPServer server, AccessServicesWebService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	internal AccessServicesWebServiceInstance(string name, SPServer server, AccessServicesWebService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole)
		{
			return 1 == (int)serverRole;
		}
		return true;
	}
}
