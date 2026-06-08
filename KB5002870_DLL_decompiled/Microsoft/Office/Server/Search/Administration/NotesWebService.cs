using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("e2fb2963-9264-41d9-a97e-c923d8e431a5")]
[ServiceBehavior(IncludeExceptionDetailInFaults = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class NotesWebService : SPIisWebService, IServiceAdministration
{
	public override string TypeName => StringResourceManager.GetString(LocStringId.LotusNotesConnectorWebServiceTypeName);

	public override string Description => StringResourceManager.GetString(LocStringId.LotusNotesConnectorWebServiceDescription);

	public NotesWebService()
	{
	}

	internal NotesWebService(string name, SPFarm farm)
		: base(farm)
	{
	}

	public Type[] GetApplicationTypes()
	{
		return new Type[1] { typeof(NotesWebServiceApplication) };
	}

	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (serviceApplicationType != typeof(NotesWebServiceApplication))
		{
			throw new NotSupportedException();
		}
		return new SPPersistedTypeDescription(StringResourceManager.GetString(LocStringId.LotusNotesConnectorWebServiceName), StringResourceManager.GetString(LocStringId.LotusNotesConnectorWebServiceDescription));
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationType != typeof(NotesWebServiceApplication))
		{
			throw new NotSupportedException();
		}
		NotesWebServiceApplication notesWebServiceApplication = ((SPPersistedObject)this).Farm.GetObject(name, ((SPPersistedObject)this).Id, serviceApplicationType) as NotesWebServiceApplication;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)notesWebServiceApplication)
		{
			notesWebServiceApplication = NotesWebServiceApplication.Create(name, this, provisioningContext.IisWebServiceApplicationPool);
		}
		return (SPServiceApplication)(object)notesWebServiceApplication;
	}

	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)serviceApplication)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		if (((object)serviceApplication).GetType() != typeof(NotesWebServiceApplication))
		{
			throw new NotSupportedException();
		}
		NotesWebServiceProxy notesWebServiceProxy = (NotesWebServiceProxy)(object)((SPPersistedObject)this).Farm.GetObject(string.Empty, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id, typeof(NotesWebServiceProxy));
		if ((SPPersistedObject)null == (SPPersistedObject)(object)notesWebServiceProxy)
		{
			throw new InvalidOperationException("NotesWebServiceProxy doesn't exist in the farm");
		}
		NotesWebApplicationProxy notesWebApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)notesWebServiceProxy).ApplicationProxies).GetValue<NotesWebApplicationProxy>(name);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)notesWebApplicationProxy)
		{
			notesWebApplicationProxy = new NotesWebApplicationProxy(name, notesWebServiceProxy, ((SPIisWebServiceApplication)(NotesWebServiceApplication)(object)serviceApplication).Uri);
		}
		return (SPServiceApplicationProxy)(object)notesWebApplicationProxy;
	}

	public override SPCreateApplicationOptions GetCreateApplicationOptions(Type serviceApplicationType)
	{
		return (SPCreateApplicationOptions)2;
	}
}
