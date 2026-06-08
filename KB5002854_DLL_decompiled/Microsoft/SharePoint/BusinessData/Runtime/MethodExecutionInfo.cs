using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class MethodExecutionInfo : MarshalByRefObject, IMethodExecutionInfo, IExecutionInfo, IDisposable
{
	private Exception exception;

	private ILobSystemInstance lobSystemInstance;

	private IMethodInstance mehtodInstance;

	private object[] parameters;

	private Type systemUtilityType;

	private IFilterCollection filters;

	public Exception Exception
	{
		get
		{
			return exception;
		}
		internal set
		{
			exception = value;
		}
	}

	public ILobSystemInstance LobSystemInstance => lobSystemInstance;

	public IMethodInstance MethodInstance => mehtodInstance;

	public object[] Parameters
	{
		get
		{
			return parameters;
		}
		internal set
		{
			parameters = value;
		}
	}

	public Type SystemUtilityType => systemUtilityType;

	public IFilterCollection Filters
	{
		get
		{
			return filters;
		}
		internal set
		{
			filters = value;
		}
	}

	internal MethodExecutionInfo(ILobSystemInstance lsi, IMethodInstance methodInstance, object[] parameters, IFilterCollection filters, Type systemUtility)
	{
		lobSystemInstance = lsi;
		this.parameters = parameters;
		systemUtilityType = systemUtility;
		mehtodInstance = methodInstance;
		this.filters = filters;
	}

	~MethodExecutionInfo()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
	}
}
