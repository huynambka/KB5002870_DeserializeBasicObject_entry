using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class ExecutionContext : MarshalByRefObject, IExecutionContext, IDisposable, IExecutionContextInternal
{
	[ThreadStatic]
	internal static ExecutionContext Current;

	private IDictionary<string, object> properties;

	private IList<string> manageList;

	private ReadOnlyCollection<IExecutionInfo> executionList;

	private bool preventExecution;

	private IMethodInstance nextMehtodInstance;

	private ExecutionEventHandler m_MethodExecuted;

	private ExecutionEventHandler m_MethodExecuting;

	public object this[string propertyName]
	{
		get
		{
			return properties[propertyName];
		}
		set
		{
			properties[propertyName] = value;
		}
	}

	public IReadOnlyCollection<IExecutionInfo> ExecutedMethods => executionList;

	bool IExecutionContextInternal.PreventNextExecution
	{
		get
		{
			return preventExecution;
		}
		set
		{
			preventExecution = value;
		}
	}

	IMethodInstance IExecutionContextInternal.FollowingMethodInstance
	{
		get
		{
			return nextMehtodInstance;
		}
		set
		{
			nextMehtodInstance = value;
		}
	}

	public event ExecutionEventHandler MethodExecuted
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			ExecutionEventHandler val = this.m_MethodExecuted;
			ExecutionEventHandler val2;
			do
			{
				val2 = val;
				ExecutionEventHandler value2 = (ExecutionEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_MethodExecuted, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			ExecutionEventHandler val = this.m_MethodExecuted;
			ExecutionEventHandler val2;
			do
			{
				val2 = val;
				ExecutionEventHandler value2 = (ExecutionEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_MethodExecuted, value2, val2);
			}
			while (val != val2);
		}
	}

	public event ExecutionEventHandler MethodExecuting
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			ExecutionEventHandler val = this.m_MethodExecuting;
			ExecutionEventHandler val2;
			do
			{
				val2 = val;
				ExecutionEventHandler value2 = (ExecutionEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_MethodExecuting, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			ExecutionEventHandler val = this.m_MethodExecuting;
			ExecutionEventHandler val2;
			do
			{
				val2 = val;
				ExecutionEventHandler value2 = (ExecutionEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_MethodExecuting, value2, val2);
			}
			while (val != val2);
		}
	}

	internal ExecutionContext()
	{
		if (Current != null)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_ExecutionContext_ThereCanBeOnlyOne"));
		}
		Current = this;
		properties = new Dictionary<string, object>();
		manageList = new List<string>();
		executionList = new ReadOnlyCollection<IExecutionInfo>();
		preventExecution = false;
	}

	~ExecutionContext()
	{
		Dispose(disposing: false);
	}

	public bool IsPropertyDefined(string propertyName)
	{
		return properties.ContainsKey(propertyName);
	}

	public bool UndefineProperty(string propertyName)
	{
		return properties.Remove(propertyName);
	}

	public bool IsManagedProperty(string propertyName)
	{
		if (!properties.ContainsKey(propertyName))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ExecutionContext_PropertyNotDefined"), new object[1] { propertyName }));
		}
		return manageList.Contains(propertyName);
	}

	public void ManageProperty(string propertyName)
	{
		if (!properties.ContainsKey(propertyName))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ExecutionContext_PropertyNotDefined"), new object[1] { propertyName }));
		}
		if (!IsManagedProperty(propertyName))
		{
			manageList.Add(propertyName);
		}
	}

	public void UnManageProperty(string propertyName)
	{
		if (!properties.ContainsKey(propertyName))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ExecutionContext_PropertyNotDefined"), new object[1] { propertyName }));
		}
		if (IsManagedProperty(propertyName))
		{
			manageList.Remove(propertyName);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		Current = null;
		foreach (string manage in manageList)
		{
			object obj = this[manage];
			if (obj is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		foreach (IExecutionInfo execution in executionList)
		{
			((IDisposable)execution).Dispose();
		}
		properties.Clear();
	}

	internal void AddExecutedMethod(IExecutionInfo info)
	{
		executionList.Add(info);
	}

	internal bool RaiseMethodExecuting(IExecutionInfo info)
	{
		if (this.MethodExecuting != null)
		{
			this.MethodExecuting.Invoke((IExecutionContext)(object)this, info);
			return true;
		}
		return false;
	}

	internal bool RaiseMethodExecuted(IExecutionInfo info)
	{
		if (this.MethodExecuted != null)
		{
			this.MethodExecuted.Invoke((IExecutionContext)(object)this, info);
			return true;
		}
		return false;
	}
}
