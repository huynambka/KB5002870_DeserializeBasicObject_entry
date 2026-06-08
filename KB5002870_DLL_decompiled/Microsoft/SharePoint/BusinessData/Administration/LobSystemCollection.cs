using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class LobSystemCollection : IEnumerable<LobSystem>, IEnumerable
{
	private AdministrationMetadataCatalog metadataCatalog;

	private IList<LobSystem> lobSystems = new List<LobSystem>();

	private string searchName;

	private bool wildcardedSearch;

	private Model model;

	private LobSystemConstants.LobSystemsInModelQuery query;

	internal LobSystemCollection(string searchName, bool wildcardedSearch, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if (searchName == null)
		{
			throw new ArgumentNullException("searchName");
		}
		if (searchName != null && searchName.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
		}
		this.metadataCatalog = metadataCatalog;
		lobSystems = new List<LobSystem>();
		this.searchName = searchName;
		this.wildcardedSearch = wildcardedSearch;
	}

	internal LobSystemCollection(Model model, LobSystemConstants.LobSystemsInModelQuery q, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if (model == null)
		{
			throw new ArgumentNullException("model");
		}
		query = q;
		this.metadataCatalog = metadataCatalog;
		this.model = model;
	}

	public IEnumerator<LobSystem> GetEnumerator()
	{
		EnsureLobSystems();
		return lobSystems.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<LobSystem>)this).GetEnumerator();
	}

	public LobSystem Create(string name, bool isCached, SystemType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return LobSystem.Create(name, isCached, type, metadataCatalog);
	}

	internal void EnsureLobSystems()
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		lobSystems.Clear();
		LobSystemStruct[] array = null;
		array = ((model != null) ? metadataCatalog.ServiceApplicationProxy.GetLobSystemsReferencedByEntitiesAssociatedWithModel(model.Id, query, model.MetadataCatalog.PartitionId) : (wildcardedSearch ? metadataCatalog.ServiceApplicationProxy.GetLobSystemsLikeName(searchName, CultureInfo.CurrentUICulture.LCID, metadataCatalog.PartitionId) : new LobSystemStruct[1] { metadataCatalog.ServiceApplicationProxy.GetLobSystemByName(searchName, metadataCatalog.PartitionId) }));
		LobSystemStruct[] array2 = array;
		foreach (LobSystemStruct lobSystemStruct in array2)
		{
			lobSystems.Add(new LobSystem(lobSystemStruct.Id, lobSystemStruct.Name, lobSystemStruct.IsCached, lobSystemStruct.ObjectVersion, lobSystemStruct.SystemType, metadataCatalog));
		}
	}
}
