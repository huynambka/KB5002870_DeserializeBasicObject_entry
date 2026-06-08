using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using Microsoft.Ceres.CoreServices.Services.Management;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.GraphQueryModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;
using Microsoft.Ceres.SearchCore.Services.Query;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent;

[ServiceBehavior(InstanceContextMode = InstanceContextMode.Single)]
public class MarsLookupAgent : AbstractManagementAgent<IMarsLookupAgent>, IMarsLookupAgent
{
	private const string SearchAllContentQuery = "*";

	private const string GraphIndexSystemName = "graphsearchmodel";

	private readonly IList<FieldSpec> EmptyFields = new List<FieldSpec>();

	private readonly IList<string> EmptyRefiners = new List<string>();

	private readonly TimeSpan Timeout = TimeSpan.FromSeconds(15.0);

	private MarsLookupService lookupService;

	internal MarsLookupAgent(string name, MarsLookupService lookupService)
		: base(name)
	{
		this.lookupService = lookupService;
	}

	public bool IsIndexComponentActive(string indexComponent)
	{
		ULS.SendTraceTag(22131795u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Checking if index component [{0}] is active", new object[1] { indexComponent });
		Guid correlationId = ULS.CorrelationGet();
		try
		{
			IList<IndexSystem> indexSystemsForComponent = GetIndexSystemsForComponent(indexComponent);
			if (indexSystemsForComponent == null || indexSystemsForComponent.Count == 0)
			{
				ULS.SendTraceTag(22131796u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, "No index systems found that contain index component [{0}]", new object[1] { indexComponent });
				return false;
			}
			Guid empty = Guid.Empty;
			Dictionary<string, object> extendedProperties = new Dictionary<string, object>();
			bool flag = true;
			foreach (IndexSystem item in indexSystemsForComponent)
			{
				flag = ((!string.Equals(item.Name, "graphsearchmodel", StringComparison.OrdinalIgnoreCase)) ? (flag && IsIndexComponentActiveInFulltextSystem(correlationId, empty, indexComponent, item, extendedProperties)) : (flag && IsIndexComponentActiveInGraphSystem(correlationId, empty, indexComponent, item, extendedProperties)));
			}
			return flag;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22131797u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, "Error while checking if index component {0} is active: {1}", new object[2] { indexComponent, ex });
			return false;
		}
	}

	private bool IsIndexComponentActiveInGraphSystem(Guid correlationId, Guid tenantId, string indexComponent, IndexSystem indexSystem, IDictionary<string, object> extendedProperties)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		ULS.SendTraceTag(22131798u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Checking if index component [{0}] is active in [{1}]", new object[2] { indexComponent, indexSystem.Name });
		try
		{
			IQuery val = GraphLookupUtils.CreateCheetahQuery((TreeNode)new StringNode("*"), correlationId, tenantId, 0L);
			GraphQueryResult val2 = lookupService.ExecuteGraphQueryOnIndexComponent(Packer.Pack((ICheetahMessage)(object)val), null, tenantId, Guid.Empty, correlationId, indexSystem.Name, 0L, string.Empty, Timeout, new List<long> { 0L }, extendedProperties, indexComponent);
			return !((AbstractQueryResult)val2).IsPartial;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22131799u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, "Error while checking if index component {0} is active in system {1}: {2}", new object[3] { indexComponent, indexSystem.Name, ex });
			return false;
		}
	}

	private bool IsIndexComponentActiveInFulltextSystem(Guid correlationId, Guid tenantId, string indexComponent, IndexSystem indexSystem, IDictionary<string, object> extendedProperties)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		ULS.SendTraceTag(22131800u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Checking if index component [{0}] is active in [{1}]", new object[2] { indexComponent, indexSystem.Name });
		try
		{
			IQuery val = MarsLookupProducer.CreateCheetahQuery((TreeNode)new StringNode("*"), null, correlationId, tenantId);
			QueryResult val2 = lookupService.ExecuteQueryOnIndexComponent(Packer.Pack((ICheetahMessage)(object)val), null, tenantId, Guid.Empty, correlationId, string.Empty, 1, 0, string.Empty, EmptyFields, null, EmptyRefiners, indexSystem.Name, string.Empty, 0, Timeout, MarsLookupUtils.DefaultIndexScope, (QueryHints)0, extendedProperties, allowPartialResults: false, indexComponent);
			return !val2.IsPartial;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22131801u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, "Error while checking if index component {0} is active in system {1}: {2}", new object[3] { indexComponent, indexSystem.Name, ex });
			return false;
		}
	}

	private IList<IndexSystem> GetIndexSystemsForComponent(string indexComponent)
	{
		QuerySystemState querySystemState = lookupService.GetQuerySystemState();
		IList<IndexSystem> indexSystems = querySystemState.GetIndexSystems();
		return (from indexSystem in indexSystems
			from currentCell in indexSystem.Cells
			where string.Equals(indexComponent, currentCell.Value.NodeName, StringComparison.OrdinalIgnoreCase)
			select indexSystem).ToList();
	}
}
