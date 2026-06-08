using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "Events")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Events/", Name = "Events", Description = "Contains the Events web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class EventsImpl : BusinessObjectWrapperBase, IEvents
{
	internal EventsImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "Events", errorConversionDelegate)
	{
	}

	internal EventsImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "Events", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public EventsDataSet ReadEventsList()
	{
		EventsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEventsList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerEvents);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadEventsList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateEventHandlerAssociations(EventHandlersDataSet eventHandlers)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateEventHandlerAssociations", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerEvents);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.CreateEventHandlerAssociations(eventHandlers);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateEventHandlerAssociations(EventHandlersDataSet eventHandlers)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateEventHandlerAssociations", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerEvents);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateEventHandlerAssociations(eventHandlers);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public EventHandlersDataSet ReadEventHandlerAssociationsForEvent(PSEventID eventId)
	{
		EventHandlersDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEventHandlerAssociationsForEvent", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerEvents);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadEventHandlerAssociationsForEvent(eventId);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public EventHandlersDataSet ReadEventHandlerAssociation(Guid eventHandlerUid)
	{
		EventHandlersDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEventHandlerAssociation", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerEvents);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadEventHandlerAssociation(eventHandlerUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public EventHandlersDataSet ReadEventHandlerAssociations()
	{
		EventHandlersDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEventHandlerAssociations", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerEvents);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadEventHandlerAssociations();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteEventHandlerAssociations(Guid[] eventHandlerUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteEventHandlerAssociations", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerEvents);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.DeleteEventHandlerAssociations(eventHandlerUids);
			}
		});
	}
}
