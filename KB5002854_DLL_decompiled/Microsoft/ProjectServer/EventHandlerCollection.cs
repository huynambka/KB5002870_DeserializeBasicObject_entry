using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "75B6A163-CB27-4513-9BEC-47D8E4804A06", CollectionChildItemType = typeof(EventHandler), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/EventHandlers")]
public class EventHandlerCollection : PJClientCallable, IEnumerable<EventHandler>, IEnumerable
{
	internal const string UrlSegment = "EventHandlers";

	internal const string UrlPath = "ProjectServer/EventHandlers";

	internal const string SampleUrl = "{apiroot}/ProjectServer/EventHandlers";

	private Lazy<EventHandlersDataSet> _handlerData;

	private Lazy<Dictionary<Guid, EventHandler>> _handlers;

	internal static EventHandlerCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new EventHandlerCollection()).Value;

	private EventHandlerCollection()
	{
		string caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		_handlerData = new Lazy<EventHandlersDataSet>(() => CallPSITag(1667230u, caller, (PSI psi) => psi.CSOMWebService.ReadEventHandlerAssociations()));
		Func<Dictionary<Guid, EventHandler>> valueFactory = () => _handlerData.Value.EventHandlers.OfType<EventHandlersDataSet.EventHandlersRow>().ToDictionary((EventHandlersDataSet.EventHandlersRow r) => r.EventHandlerUid, (EventHandlersDataSet.EventHandlersRow r) => CreateEventHandler(r));
		_handlers = new Lazy<Dictionary<Guid, EventHandler>>(valueFactory);
	}

	private EventHandler CreateEventHandler(EventHandlersDataSet.EventHandlersRow row)
	{
		EventHandler eventHandler = new EventHandler();
		eventHandler.ClientId = row.EventHandlerUid;
		eventHandler.EventHandlerData = _handlerData.Value;
		eventHandler.EventHandlerRow = row;
		return eventHandler;
	}

	internal static void CheckEventHandlerAppPermission()
	{
		if (!AppPermission.Check(AppPermissions.Scope.Administrative, AppPermissions.Right.Manage))
		{
			throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public EventHandler GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public EventHandler GetByGuid(Guid uid)
	{
		EventHandler value = null;
		_handlers.Value.TryGetValue(uid, out value);
		return value;
	}

	public IEnumerator<EventHandler> GetEnumerator()
	{
		return (from h in _handlers.Value.Values
			orderby h.EventId, h.Order
			select h).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The specified EventHandler already exists.", ErrorType = typeof(PJClientCallableException), ErrorCode = 22010)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify event handlers.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public EventHandler Add(EventHandlerCreationInformation parameters)
	{
		CheckEventHandlerAppPermission();
		bool flag = parameters.Id == default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		EventHandlersDataSet.EventHandlersRow eventHandlersRow = (flag ? null : _handlerData.Value.EventHandlers.FindByEventHandlerUid(parameters.Id));
		if (eventHandlersRow != null)
		{
			throw new PJClientCallableException(PSErrorID.ServerEventHandlerDuplicateEntry);
		}
		EventHandler eventHandler = null;
		eventHandlersRow = _handlerData.Value.EventHandlers.NewEventHandlersRow();
		eventHandlersRow.EventHandlerUid = parameters.Id;
		eventHandlersRow.EventId = parameters.EventId;
		eventHandlersRow.Name = parameters.Name;
		eventHandlersRow["Order"] = parameters.Order;
		try
		{
			if (SPAppRequestContext.Current != null)
			{
				SPAppPrincipal appPrincipal = SPAppRequestContext.Current.GetAppPrincipal(SPServiceContext.Current);
				eventHandlersRow.AppId = appPrincipal.NameIdentifier;
			}
			else
			{
				eventHandlersRow.AppId = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3027282u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "Exception getting AppPrincipalId while adding event handler. This might not be in the context of an app. Exception is {0}", ex);
			eventHandlersRow.AppId = null;
		}
		if (!string.IsNullOrWhiteSpace(parameters.Description))
		{
			eventHandlersRow.Description = parameters.Description;
		}
		if (parameters.EndpointUrl != null)
		{
			eventHandlersRow.EndpointUrl = parameters.EndpointUrl.ToString();
		}
		else
		{
			eventHandlersRow.SetEndpointUrlNull();
		}
		if (!string.IsNullOrWhiteSpace(parameters.AssemblyName))
		{
			eventHandlersRow.AssemblyName = parameters.AssemblyName;
		}
		else
		{
			eventHandlersRow.SetAssemblyNameNull();
		}
		if (!string.IsNullOrWhiteSpace(parameters.ClassName))
		{
			eventHandlersRow.ClassName = parameters.ClassName;
		}
		else
		{
			eventHandlersRow.SetClassNameNull();
		}
		_handlerData.Value.EventHandlers.AddEventHandlersRow(eventHandlersRow);
		eventHandler = CreateEventHandler(eventHandlersRow);
		if (RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(eventHandler);
		}
		if (RESTfulOperationContext.Current != null)
		{
			Update();
		}
		if (_handlers.IsValueCreated)
		{
			_handlers.Value.Add(parameters.Id, eventHandler);
		}
		return eventHandler;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify event handlers.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(EventHandler handler)
	{
		CheckEventHandlerAppPermission();
		bool flag = false;
		Guid clientId = handler.ClientId;
		flag = _handlers.Value.Remove(clientId);
		if (flag)
		{
			_handlerData.Value.EventHandlers.FindByEventHandlerUid(clientId)?.Delete();
		}
		return flag;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify event handlers.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void Update()
	{
		CheckEventHandlerAppPermission();
		if (!_handlerData.IsValueCreated || !_handlerData.Value.HasChanges())
		{
			return;
		}
		EventHandlersDataSet created = _handlerData.Value.GetChanges(DataRowState.Added) as EventHandlersDataSet;
		EventHandlersDataSet updated = _handlerData.Value.GetChanges(DataRowState.Modified) as EventHandlersDataSet;
		EventHandlersDataSet deleted = _handlerData.Value.GetChanges(DataRowState.Deleted) as EventHandlersDataSet;
		CallPSITag(1667231u, delegate(PSI psi)
		{
			if (created != null)
			{
				psi.CSOMWebService.CreateEventHandlerAssociations(created);
			}
			if (updated != null)
			{
				psi.CSOMWebService.UpdateEventHandlerAssociations(updated);
			}
			if (deleted != null)
			{
				Guid[] eventHandlerUids = (from r in deleted.EventHandlers.OfType<EventHandlersDataSet.EventHandlersRow>()
					select (Guid)r[deleted.EventHandlers.EventHandlerUidColumn, DataRowVersion.Original]).ToArray();
				psi.CSOMWebService.DeleteEventHandlerAssociations(eventHandlerUids);
			}
		});
		_handlerData.Value.AcceptChanges();
	}
}
