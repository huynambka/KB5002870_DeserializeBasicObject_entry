using System;
using System.Diagnostics;
using System.Reflection;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client;

internal class DeploymentBaseOptionsWrapper
{
	private object _deploymentBaseOption;

	private static Type _type;

	public static Type Type
	{
		get
		{
			if (_type == null)
			{
				_type = WebDeploymentWrapper.WebDeployAssembly.GetType(WebDeploymentWrapper.WebDeployAssemblyName + ".DeploymentBaseOptions");
			}
			return _type;
		}
	}

	public object DeploymentBaseOptions => _deploymentBaseOption;

	public bool IncludeAclsProperty
	{
		get
		{
			return (bool)Type.GetProperty("IncludeAcls").GetValue(_deploymentBaseOption, null);
		}
		set
		{
			Type.GetProperty("IncludeAcls").SetValue(_deploymentBaseOption, value, null);
		}
	}

	public TraceLevel TraceLevelProperty
	{
		get
		{
			return (TraceLevel)Type.GetProperty("TraceLevel").GetValue(_deploymentBaseOption, null);
		}
		set
		{
			Type.GetProperty("TraceLevel").SetValue(_deploymentBaseOption, value, null);
		}
	}

	public string ComputerNameProperty
	{
		get
		{
			return (string)Type.GetProperty("ComputerName").GetValue(_deploymentBaseOption, null);
		}
		set
		{
			Type.GetProperty("ComputerName").SetValue(_deploymentBaseOption, value, null);
		}
	}

	public string UserNameProperty
	{
		get
		{
			return (string)Type.GetProperty("UserName").GetValue(_deploymentBaseOption, null);
		}
		set
		{
			Type.GetProperty("UserName").SetValue(_deploymentBaseOption, value, null);
		}
	}

	public string PasswordProperty
	{
		get
		{
			return (string)Type.GetProperty("Password").GetValue(_deploymentBaseOption, null);
		}
		set
		{
			Type.GetProperty("Password").SetValue(_deploymentBaseOption, value, null);
		}
	}

	public string AuthenticationTypeProperty
	{
		get
		{
			return (string)Type.GetProperty("AuthenticationType").GetValue(_deploymentBaseOption, null);
		}
		set
		{
			Type.GetProperty("AuthenticationType").SetValue(_deploymentBaseOption, value, null);
		}
	}

	public int RetryAttemptsProperty
	{
		get
		{
			return (int)Type.GetProperty("RetryAttempts").GetValue(_deploymentBaseOption, null);
		}
		set
		{
			Type.GetProperty("RetryAttempts").SetValue(_deploymentBaseOption, value, null);
		}
	}

	public DeploymentBaseOptionsWrapper()
	{
		_deploymentBaseOption = Activator.CreateInstance(Type);
	}

	public void SetTraceHandler(string eventHandlerMethodName, object eventHandlerClassInstance)
	{
		EventInfo eventInfo = Type.GetEvent("Trace");
		MethodInfo method = eventHandlerClassInstance.GetType().GetMethod(eventHandlerMethodName);
		Delegate obj = Delegate.CreateDelegate(eventInfo.EventHandlerType, method);
		MethodInfo addMethod = eventInfo.GetAddMethod();
		addMethod.Invoke(_deploymentBaseOption, new object[1] { obj });
	}

	public static string GetTraceMessage(EventArgs e)
	{
		return (string)e.GetType().GetProperty("Message").GetValue(e, null);
	}
}
