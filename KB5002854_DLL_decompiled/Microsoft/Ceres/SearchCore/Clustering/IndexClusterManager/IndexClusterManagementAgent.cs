using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Management;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Clustering;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

[ServiceBehavior(InstanceContextMode = InstanceContextMode.Single, IncludeExceptionDetailInFaults = true)]
internal sealed class IndexClusterManagementAgent : AbstractManagementAgent<IIndexClusterManagementAgent>, IIndexClusterManagementAgent
{
	private readonly IndexClusterManagerService service;

	private static readonly ReadOnlyCollection<Type> handledTypes = new ReadOnlyCollection<Type>(new List<Type>
	{
		typeof(ArgumentException),
		typeof(ArgumentNullException)
	});

	public IEnumerable<string> Clusters => WrapCall(() => service.Clusters.Select((Cluster c) => c.ClusterName).ToList());

	public IndexClusterManagementAgent(IndexClusterManagerService service)
		: base("IndexClusterManager")
	{
		this.service = service;
	}

	public bool IndexSystemIsSynced(string indexSystem)
	{
		return WrapCall(() => service.ClusterIsSynced(indexSystem));
	}

	public bool ClusterIsReadyForFeed(string cluster)
	{
		return WrapCall(() => service.ClusterIsReadyForFeed(cluster));
	}

	public IEnumerable<IndexClusterMemberInfo> MembersInIndexSystem(string indexSystemName)
	{
		return WrapCall(() => service.GetMembersInIndexSystem(indexSystemName));
	}

	public IEnumerable<IndexClusterMemberInfo> Members(string cluster)
	{
		return WrapCall(() => service.GetMembers(cluster));
	}

	public string Primary(string cluster)
	{
		return WrapCall(() => service.GetPrimary(cluster));
	}

	public void SetClusterMembersNotPreferredAsPrimary(IEnumerable<string> hostNames, TimeSpan period)
	{
		WrapCall(delegate
		{
			service.SetClusterMembersNotPreferredAsPrimary(hostNames, period);
		});
	}

	private static T WrapCall<T>(Func<T> original)
	{
		try
		{
			return original();
		}
		catch (ThreadAbortException)
		{
			return default(T);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			HandleException(ex3);
			throw Extensions.PreserveStackTrace(ex3);
		}
	}

	private static void WrapCall(Action original)
	{
		WrapCall(delegate
		{
			original();
			return 0;
		});
	}

	private static void HandleException(Exception e)
	{
		if (handledTypes.Contains(e.GetType()))
		{
			throw new FaultException($"Management called failed with {e.GetType().FullName}: '{e.Message}' at {e.StackTrace}");
		}
	}
}
