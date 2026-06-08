using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Admin;
using Microsoft.Ceres.CoreServices.Services.HealthCheck;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Http;

internal class GetTopologyStatusMethod : AbstractQueryEndpointMethod
{
	private string constellationName;

	public GetTopologyStatusMethod(IImsService service, Guid ssaId, IQuerySerializer serializer, HttpListenerContextBase context, string constellationName)
		: base(service, ssaId, serializer, context)
	{
		this.constellationName = constellationName;
	}

	public override object ExecuteEndpointMethodWithParameter(QueryTimer timer, SearchScope searchScope, object parameters)
	{
		timer?.Sample();
		List<SearchComponentStatus> list = new List<SearchComponentStatus>();
		SearchServiceApplication searchServiceApplication = SPFarm.Local.GetObject(base.SsaId) as SearchServiceApplication;
		if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
		{
			ISearchTopology topology = searchServiceApplication.GetActiveTopology(constellationName);
			if (topology != null)
			{
				SystemClient systemClient = topology.GetSystemClient();
				try
				{
					IAdminServiceManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAdminServiceManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "AdminService");
					using (managementAgentClient as IDisposable)
					{
						list.AddRange(managementAgentClient.SystemInfo().Select(delegate(HealthCheckInfo info)
						{
							//IL_0071: Unknown result type (might be due to invalid IL or missing references)
							string value = string.Empty;
							info.Details.TryGetValue("Host", out value);
							return new SearchComponentStatus
							{
								Name = info.Name,
								ServerName = value,
								ConstellationName = topology.ConstellationName,
								ConstellationType = topology.ConstellationType.ToString(),
								TopologyId = topology.TopologyId,
								State = ((object)info.State).ToString(),
								Message = info.Description
							};
						}));
					}
				}
				finally
				{
					((IDisposable)systemClient)?.Dispose();
				}
			}
			else
			{
				ULS.SendTraceTag(25261922u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "GetTopologyStatusMethod : Could not resolve SearchTopology for constellation [{0}]", constellationName);
			}
		}
		else
		{
			ULS.SendTraceTag(25261923u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "GetTopologyStatusMethod : Could not resolve SearchServiceApplication with Id=[{0}]", base.SsaId);
		}
		timer?.Sample();
		return list;
	}

	public override byte[] PackResult(object payload)
	{
		return base.Serializer.Serialize(payload as List<SearchComponentStatus>);
	}

	public override object UnpackParameters(byte[] payload)
	{
		return string.Empty;
	}
}
