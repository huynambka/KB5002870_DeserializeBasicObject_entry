using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Diagnostics;

internal sealed class OfficeServerSqm
{
	private static Guid SPWebServiceInstanceGuid = new Guid("0244D4D3-80D6-4b31-B576-9AD89C58E083");

	private static Guid SearchServiceInstanceGuid = new Guid("A138DA09-202B-4404-8019-713E316377FD");

	private static Guid ExcelServerSharedWebServiceInstanceGuid = new Guid("E3C44BC7-9DDF-4876-B1F1-2C94645668AF");

	private static Guid ProjectApplicationServiceInstanceGuid = new Guid("F423E69C-1DF3-4181-BABD-B5146760C84C");

	private static Guid ApplicationRegistryServiceInstanceGuid = new Guid("2278E865-0B56-4c8e-B57B-6DBD169477F6");

	private static Guid SsoServiceInstanceGuid = new Guid("5AA93BEE-4695-45FA-997C-2EE40CAEAF6D");

	private static Guid UserProfileServiceInstanceGuid = new Guid("D246FE04-DE1E-48f1-9C9E-A57EE2392D98");

	internal static void OfficeServerSqmSessionHandler(object sender, EventArgs e)
	{
		ULS.SendTraceTag(913338743u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Begin collecting Office Server SQM data");
		RecordMachineData();
		ULS.SendTraceTag(913338744u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Office Server SQM session Machine level data recorded");
		ULS.SendTraceTag(913338745u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Done collecting Office Server SQM data");
	}

	private static void RecordMachineData()
	{
		SQM.SetDpValue(SQMDP.DATAID_MACHINE_ROLE, GetMachineRole());
		ULS.SendTraceTag(913338746u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Office Server SQM session set DATAID_MACHINE_ROLE to {0}", GetMachineRole());
	}

	private static uint GetMachineRole()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		uint num = 0u;
		SPServiceInstanceCollection serviceInstances = SPServer.Local.ServiceInstances;
		foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)serviceInstances)
		{
			if ((int)((SPPersistedObject)item).Status != 2)
			{
				if (((object)item).GetType().GUID == SPWebServiceInstanceGuid)
				{
					num |= 1;
				}
				else if (((object)item).GetType().GUID == SearchServiceInstanceGuid)
				{
					num |= 2;
				}
				else if (((object)item).GetType().GUID == ExcelServerSharedWebServiceInstanceGuid)
				{
					num |= 8;
				}
				else if (((object)item).GetType().GUID == ProjectApplicationServiceInstanceGuid)
				{
					num |= 0x10;
				}
				else if (((object)item).GetType().GUID == ApplicationRegistryServiceInstanceGuid)
				{
					num |= 0x40;
				}
				else if (((object)item).GetType().GUID == SsoServiceInstanceGuid)
				{
					num |= 0x200;
				}
				else if (((object)item).GetType().GUID == UserProfileServiceInstanceGuid)
				{
					num |= 0x800;
				}
			}
		}
		return num;
	}
}
