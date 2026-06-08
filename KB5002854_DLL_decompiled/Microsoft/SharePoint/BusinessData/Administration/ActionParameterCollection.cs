using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ActionParameterCollection : IEnumerable<ActionParameter>, IEnumerable
{
	private AdministrationMetadataCatalog metadataCatalog;

	private Action action;

	private IList<ActionParameter> actionParameters = new List<ActionParameter>(5);

	internal ActionParameterCollection(Action a, AdministrationMetadataCatalog metadataCatalog)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		action = a;
		this.metadataCatalog = metadataCatalog;
	}

	public IEnumerator<ActionParameter> GetEnumerator()
	{
		EnsureActionParameters();
		return actionParameters.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<ActionParameter>)this).GetEnumerator();
	}

	public ActionParameter Create(string name, bool isCached, byte index)
	{
		return Create(name, isCached, index, resolveName: true);
	}

	public ActionParameter Create(byte idOrdinal, bool isCached, byte index)
	{
		return ActionParameter.Create(idOrdinal, isCached, index, action, metadataCatalog);
	}

	internal ActionParameter Create(string name, bool isCached, byte index, bool resolveName)
	{
		return ActionParameter.Create(name, isCached, index, action, resolveName, metadataCatalog);
	}

	internal void EnsureActionParameters()
	{
		actionParameters.Clear();
		ActionParameterStruct[] actionParametersForAction = action.MetadataCatalog.ServiceApplicationProxy.GetActionParametersForAction(action.Id, action.MetadataCatalog.PartitionId);
		ActionParameterStruct[] array = actionParametersForAction;
		foreach (ActionParameterStruct actionParameterStruct in array)
		{
			actionParameters.Add(new ActionParameter(actionParameterStruct.Name, actionParameterStruct.IsCached, actionParameterStruct.ObjectVersion, actionParameterStruct.Index, actionParameterStruct.ActionId, actionParameterStruct.Id, metadataCatalog));
		}
	}
}
