using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Server.MossHost;

[Guid("0EFACD9A-8529-46fa-9DDA-A7BB93B74656")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class AccessServerWebServiceInstance : SPIisWebServiceInstance
{
	public override string TypeName => BrandStrings.AccessDataServer;

	public override string DisplayName => BrandStrings.AccessServices;

	internal static AccessServerWebServiceInstance Local
	{
		get
		{
			try
			{
				SPServer local = SPServer.Local;
				if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(1684287594u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebServiceInstance.Local: There is no SPServer.Local.");
					ULSEvent.eventAccSrv14AdsUnableToObtainSPServiceOrInstances.Send();
					throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_UnableToObtainSPServiceOrInstances, false, StringManager.EncodingType.NoEncoding));
				}
				if (local.ServiceInstances == null)
				{
					ULS.SendTraceTag(1684287596u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebServiceInstance.Local: There are not ServiceInstances.");
					ULSEvent.eventAccSrv14AdsUnableToObtainSPServiceOrInstances.Send();
					throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_UnableToObtainSPServiceOrInstances, false, StringManager.EncodingType.NoEncoding));
				}
				AccessServerWebServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)local.ServiceInstances).GetValue<AccessServerWebServiceInstance>();
				if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(1684287598u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebServiceInstance.Local: There is no AccessServerWebServiceInstance.");
					ULSEvent.eventAccSrv14AdsUnableToObtainAccessWebServiceInstance.Send();
					throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_UnableToObtainAccessWebServiceInstance, false, StringManager.EncodingType.NoEncoding));
				}
				return value;
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(1685008432u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebServiceInstance.Local: Failed to retrieve instance. invalid operatiotion ex: {0}.", ex.Message);
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1685008433u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebServiceInstance.Local: Failed to retrieve instance. ex: {0}.", ex2.Message);
				ULSEvent.eventAccSrv14ConfigDbAccessFailed_sss.Send(BrandStrings.AccessServices, BrandStrings.OfficeServerSharedServicesDatabase, ex2.Message);
				throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_FailedToRetrieveAccessServiceApplication, false, StringManager.EncodingType.NoEncoding));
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
					AccessServerWebServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)local.ServiceInstances).GetValue<AccessServerWebServiceInstance>();
					if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
					{
						result = (int)((SPPersistedObject)value).Status == 0;
					}
				}
				return result;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(942897720u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Unexpected, "AccessServerWebServiceInstance.IsLocalInstanceOnline: caught an unexpected exception. Exception: {0}", ex);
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

	public AccessServerWebServiceInstance()
	{
	}

	internal AccessServerWebServiceInstance(SPServer server, AccessServerWebService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	internal AccessServerWebServiceInstance(string name, SPServer server, AccessServerWebService service)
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
