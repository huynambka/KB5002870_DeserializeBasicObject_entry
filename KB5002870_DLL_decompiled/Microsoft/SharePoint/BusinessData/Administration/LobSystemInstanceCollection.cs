using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class LobSystemInstanceCollection : IEnumerable<LobSystemInstance>, IEnumerable
{
	private LobSystem lobSystem;

	private IList<LobSystemInstance> lobSystemInstances = new List<LobSystemInstance>(5);

	private AdministrationMetadataCatalog metadataCatalog;

	internal LobSystemInstanceCollection(LobSystem lobSystem, AdministrationMetadataCatalog metadataCatalog)
	{
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		this.lobSystem = lobSystem;
		this.metadataCatalog = metadataCatalog;
	}

	public IEnumerator<LobSystemInstance> GetEnumerator()
	{
		EnsureLobSystemInstances(lobSystem);
		return lobSystemInstances.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<LobSystemInstance>)this).GetEnumerator();
	}

	public LobSystemInstance Create(string name, bool isCached)
	{
		if (lobSystem != null)
		{
			return LobSystemInstance.Create(name, isCached, lobSystem, metadataCatalog);
		}
		throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstanceCollectionAdmin_MissingLobSystem"));
	}

	public LobSystemInstance Create(string name, bool isCached, LobSystem parentLobSystem)
	{
		if (lobSystem != null)
		{
			return LobSystemInstance.Create(name, isCached, parentLobSystem, metadataCatalog);
		}
		throw new ArgumentNullException("parentLobSystem");
	}

	private void EnsureLobSystemInstances(LobSystem lobSystemParameter)
	{
		lobSystemInstances.Clear();
		LobSystemInstanceStruct[] array = null;
		array = metadataCatalog.ServiceApplicationProxy.GetLobSystemInstancesForLobSystem(lobSystemParameter.Id, lobSystemParameter.MetadataCatalog.PartitionId);
		LobSystemInstanceStruct[] array2 = array;
		foreach (LobSystemInstanceStruct lobSystemInstanceStruct in array2)
		{
			lobSystemInstances.Add(new LobSystemInstance(lobSystemInstanceStruct.Id, lobSystemInstanceStruct.Name, lobSystemInstanceStruct.IsCached, lobSystemInstanceStruct.ObjectVersion, lobSystemInstanceStruct.LobSystemId, metadataCatalog));
		}
	}
}
