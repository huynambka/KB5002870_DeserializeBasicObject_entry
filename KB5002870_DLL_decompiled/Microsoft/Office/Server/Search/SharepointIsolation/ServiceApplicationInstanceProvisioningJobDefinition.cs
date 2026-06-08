using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.SharepointIsolation;

public sealed class ServiceApplicationInstanceProvisioningJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private Guid applicationId;

	[Persisted]
	private Guid serviceInstanceId;

	public override string Description => SPResource.GetString(CultureInfo.CurrentCulture, "ServiceApplicationInstanceProvisioningJobDescription", new object[0]);

	public override string DisplayName => SPResource.GetString(CultureInfo.CurrentCulture, "ServiceApplicationInstanceProvisioningJobTitle", new object[0]);

	public ServiceApplicationInstanceProvisioningJobDefinition()
	{
	}

	internal ServiceApplicationInstanceProvisioningJobDefinition(IServiceInstanceProvisioningApplication application, SPServer server, Guid serviceInstanceId)
		: base(GetJobName(application, server, serviceInstanceId), application.Service, server, (SPJobLockType)0)
	{
		applicationId = application.Id;
		this.serviceInstanceId = serviceInstanceId;
	}

	private static string GetJobName(IServiceInstanceProvisioningApplication application, SPServer server, Guid serviceInstanceId)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}", new object[3]
		{
			((SPPersistedObject)server).DisplayName,
			application.Name,
			serviceInstanceId
		});
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		SPPersistedObject obj = ((SPPersistedObject)this).Farm.GetObject(serviceInstanceId);
		SPServiceInstance val = (SPServiceInstance)(object)((obj is SPServiceInstance) ? obj : null);
		if (!(((SPPersistedObject)this).Farm.GetObject(applicationId) is IServiceInstanceProvisioningApplication serviceInstanceProvisioningApplication))
		{
			ULS.SendTraceTag(9303894u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "There is no ServiceApplication with Id: {0} in the Farm Id: {1}", applicationId, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id);
			return;
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(9303895u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "There is no ServiceInstance with Id: {0} in the Farm Id: {1}", serviceInstanceId, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id);
			return;
		}
		if ((int)((SPPersistedObject)val).Status != 0)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "JobId ({0}) is executed for ServiceInstanceId ({1}) with Status {2}. Job execution terminated.", new object[3]
			{
				((SPPersistedObject)this).Id,
				((SPPersistedObject)val).Id,
				((SPPersistedObject)val).Status
			});
			throw new SPException(text);
		}
		serviceInstanceProvisioningApplication.ProvisionLocal(val);
	}
}
