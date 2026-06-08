using System;
using System.Collections.Generic;
using System.Data.Services.Providers;
using System.Linq;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class ServiceQueryProvider : IDataServiceQueryProvider
{
	private readonly IODataContext context;

	public bool IsNullPropagationRequired => false;

	public object CurrentDataSource { get; set; }

	protected ServiceQueryProvider(IODataContext context)
	{
		this.context = context;
	}

	public static IDataServiceQueryProvider GetInstance(IODataContext context)
	{
		return (IDataServiceQueryProvider)(object)new ServiceQueryProvider(context);
	}

	public object GetPropertyValue(object target, ResourceProperty resourceProperty)
	{
		return GetItemWithLogging(target, "GetPropertyValue")[resourceProperty.Name];
	}

	public ResourceType GetResourceType(object target)
	{
		return GetItemWithLogging(target, "GetResourceType").EntityType;
	}

	public IQueryable GetQueryRootForResourceSet(ResourceSet resourceSet)
	{
		return OdataLinqProvider.CreateOdataQuery(context, resourceSet.ResourceType);
	}

	public object GetOpenPropertyValue(object target, string propertyName)
	{
		throw new NotSupportedException("Open properties are not supported");
	}

	public IEnumerable<KeyValuePair<string, object>> GetOpenPropertyValues(object target)
	{
		throw new NotSupportedException("Open properties are not supported");
	}

	public object InvokeServiceOperation(ServiceOperation serviceOperation, object[] parameters)
	{
		throw new NotSupportedException("The service does not support any operations");
	}

	private OdataResultItem GetItemWithLogging(object source, string methodName)
	{
		OdataResultItem odataResultItem = source as OdataResultItem;
		if (odataResultItem == null && source != null)
		{
			context.Error.SendTraceTag(1832415285u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Failed to cast the target object (of type {0}) to the expected type ({1}) in method {2}().", source.GetType().FullName, typeof(OdataResultItem).FullName, methodName);
			throw new NotSupportedException("Unrecognized target object");
		}
		return odataResultItem;
	}
}
