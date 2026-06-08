using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ActionCollection : IEnumerable<Action>, IEnumerable
{
	private AdministrationMetadataCatalog metadataCatalog;

	private Entity entity;

	private IList<Action> actions = new List<Action>(5);

	internal ActionCollection(Entity entity, AdministrationMetadataCatalog metadataCatalog)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		this.entity = entity;
		this.metadataCatalog = metadataCatalog;
	}

	public IEnumerator<Action> GetEnumerator()
	{
		EnsureActions();
		return actions.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Action>)this).GetEnumerator();
	}

	public Action Create(string name, bool isCached, byte position, bool isOpenedInNewWindow, string url, string imageUrl)
	{
		return Action.Create(name, isCached, position, isOpenedInNewWindow, url, imageUrl, entity, metadataCatalog);
	}

	private void EnsureActions()
	{
		actions.Clear();
		ActionStruct[] actionsForEntity = metadataCatalog.ServiceApplicationProxy.GetActionsForEntity(entity.Id, entity.MetadataCatalog.PartitionId);
		ActionStruct[] array = actionsForEntity;
		foreach (ActionStruct actionStruct in array)
		{
			actions.Add(new Action(actionStruct.Name, actionStruct.IsCached, actionStruct.ObjectVersion, actionStruct.Position, actionStruct.IsOpenedInNewWindow, actionStruct.Url, actionStruct.ImageUrl, actionStruct.EntityId, actionStruct.Id, metadataCatalog));
		}
	}
}
