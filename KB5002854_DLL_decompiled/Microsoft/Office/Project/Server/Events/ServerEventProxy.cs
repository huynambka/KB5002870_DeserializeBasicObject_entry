using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class ServerEventProxy : MarshalByRefObject
{
	internal class HandlerErrorInfo
	{
		internal bool hasErrors;

		internal string receiverKey;

		internal HandlerErrorInfo(bool hasErrors, string receiverKey)
		{
			this.hasErrors = hasErrors;
			this.receiverKey = receiverKey;
		}
	}

	internal class DelegateInfo
	{
		internal Guid handlerId;

		internal Delegate evtDelegate;

		internal string assemblyLocation;

		internal string receiverClassName;

		internal string delegateName;

		internal string handlerName;

		internal string methodName;

		internal string sourceName;

		internal string endpointUrl;

		internal string appId;

		internal DelegateInfo(string assemblyLocation, string receiverClassName, string delegateName, string handlerName, string methodName, Delegate evtDelegate, string sourceName, string endpointUrl, Guid handlerId, string appId)
		{
			this.assemblyLocation = assemblyLocation;
			this.receiverClassName = receiverClassName;
			this.delegateName = delegateName;
			this.handlerName = handlerName;
			this.methodName = methodName;
			this.evtDelegate = evtDelegate;
			this.sourceName = sourceName;
			this.endpointUrl = endpointUrl;
			this.handlerId = handlerId;
			this.appId = appId;
		}
	}

	internal class RemoteHandlerInfo
	{
		internal string endpointUrl;

		internal string sourceName;

		internal Type type;

		internal object handler;

		internal RemoteHandlerInfo(string endpointUrl, string sourceName)
		{
			this.endpointUrl = endpointUrl;
			this.sourceName = sourceName;
		}
	}

	private Dictionary<string, List<DelegateInfo>> _delegates;

	private Dictionary<string, object> _handlers;

	private Dictionary<string, HandlerErrorInfo> _errors;

	private Assembly _assembly;

	private Assembly _csomOmAssembly;

	private MethodInfo _appPermissionCheckMethod;

	private ConcurrentDictionary<string, Lazy<RemoteHandlerInfo>> _remoteHandlers;

	internal Dictionary<string, List<DelegateInfo>> DelegatesAddedTest => _delegates;

	internal Dictionary<string, HandlerErrorInfo> ErrorsAddedTest => _errors;

	public ServerEventProxy()
	{
		_delegates = new Dictionary<string, List<DelegateInfo>>();
		_handlers = new Dictionary<string, object>();
		_errors = new Dictionary<string, HandlerErrorInfo>();
		_assembly = typeof(ProjectEventReceiver).Assembly;
		_remoteHandlers = new ConcurrentDictionary<string, Lazy<RemoteHandlerInfo>>();
		_csomOmAssembly = GetCsomOmAssembly();
		if (!(_csomOmAssembly != null))
		{
			return;
		}
		try
		{
			Type type = _csomOmAssembly.GetType("Microsoft.ProjectServer.AppPermission");
			_appPermissionCheckMethod = (from mi in type.GetMethods().ToList()
				where mi.Name == "Check"
				where mi.GetParameters()[0].ParameterType == typeof(string)
				select mi).FirstOrDefault();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3027288u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.High, "SEP: Unable to get the App Permission Check method from csom om. Event Handlers installed by Apps will not be called. Exception {0}", ex);
		}
	}

	public void AddDelegate(string assemblyLocation, string receiverClassName, string delegateName, string handlerName, string methodName, string sourceName, string endpointUrl, Guid handlerId, string appId)
	{
		ULS.SendTraceTag(645026u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "SEP: Calling AddDelegate");
		if (_errors.ContainsKey(delegateName) && _errors[delegateName].hasErrors)
		{
			ULS.SendTraceTag(645027u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "SEP: Not adding delegate because this handler has already errored.");
			return;
		}
		Delegate evtDelegate = null;
		object receiverAssembly = GetReceiverAssembly(assemblyLocation, receiverClassName, delegateName);
		if (receiverAssembly == null)
		{
			if (string.IsNullOrEmpty(endpointUrl))
			{
				ULS.SendTraceTag(645056u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "SEP: Unable to add delegate as invalid assembly and endpointUrl specified");
				return;
			}
		}
		else
		{
			evtDelegate = Delegate.CreateDelegate(_assembly.GetType(handlerName, throwOnError: true, ignoreCase: false), receiverAssembly, methodName);
		}
		AddDelegate(delegateName, new DelegateInfo(assemblyLocation, receiverClassName, delegateName, handlerName, methodName, evtDelegate, sourceName, endpointUrl, handlerId, appId));
		ULS.SendTraceTag(645057u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "SEP: Done adding delegate " + handlerName + ", " + methodName);
	}

	private object GetReceiverAssembly(string assemblyLocation, string receiverClassName, string delegateName)
	{
		object result = null;
		if (string.IsNullOrEmpty(assemblyLocation) || string.IsNullOrEmpty(receiverClassName))
		{
			return result;
		}
		string text = assemblyLocation + ", " + receiverClassName;
		if (_handlers.ContainsKey(text))
		{
			ULS.SendTraceTag(645058u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "SEP: Contains " + text);
			result = _handlers[text];
		}
		else
		{
			ULS.SendTraceTag(645059u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "SEP: Creating " + text);
			try
			{
				result = AppDomain.CurrentDomain.CreateInstanceAndUnwrap(assemblyLocation, receiverClassName);
				if (result == null)
				{
					throw new ArgumentException("Cannot create instance of " + receiverClassName);
				}
				ULS.SendTraceTag(645060u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "SEP: Done creating " + text);
			}
			catch (Exception ex)
			{
				ULSEvent.eventULS6658.Send(text, ex.Message);
				_errors[delegateName] = new HandlerErrorInfo(hasErrors: true, text);
				result = null;
			}
			_handlers[text] = result;
		}
		return result;
	}

	private void AddDelegate(string name, DelegateInfo del)
	{
		if (!_delegates.ContainsKey(name))
		{
			_delegates[name] = new List<DelegateInfo>();
		}
		_delegates[name].Add(del);
	}

	public IPreEventArgs FirePreDelegate(PSContextInfo contextInfo, string name, IPreEventArgs args)
	{
		if (_errors.ContainsKey(name) && _errors[name].hasErrors)
		{
			ULSEvent.eventULS6659.Send(_errors[name].receiverKey);
			args.Cancel = true;
			return args;
		}
		if (_delegates.ContainsKey(name))
		{
			foreach (DelegateInfo item in _delegates[name])
			{
				if (!string.IsNullOrEmpty(item.appId) && !AppHasPermissions(item.appId, contextInfo.SiteGuid))
				{
					ULS.SendTraceTag(3027289u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "SEP: Not calling delegate as the installing app does not have permission. Delegate Name {0} Event Handler UID {1}", item.delegateName, item.handlerId);
					continue;
				}
				if ((object)item.evtDelegate == null)
				{
					try
					{
						args = CallRemoteEventReceiver(item, contextInfo, name, args) ?? args;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(645061u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "SEP: Calling endpointUrl {0} failed. Error '{1}' StackTrace '{2}'", item.endpointUrl, ex.Message, ex.StackTrace);
						args.Cancel = true;
					}
				}
				else
				{
					try
					{
						item.evtDelegate.DynamicInvoke(contextInfo, args);
					}
					catch (TargetInvocationException ex2)
					{
						Exception ex3 = ex2.InnerException ?? ex2;
						ULSEvent.eventULS6660.Send(name, item.evtDelegate.Target.GetType().ToString(), ex3.Message, ex3.StackTrace);
						args.Cancel = true;
					}
					catch (Exception ex4)
					{
						ULSEvent.eventULS6661.Send(item.evtDelegate.Target.GetType().ToString(), name, ex4.Message);
						args.Cancel = true;
					}
					if (args.Cancel)
					{
						ULSEvent.eventULS7941.Send(item.assemblyLocation, item.receiverClassName, item.delegateName, item.handlerName, item.methodName);
					}
				}
				if (args.Cancel)
				{
					break;
				}
			}
		}
		return args;
	}

	public void FirePostDelegate(PSContextInfo contextInfo, string name, IPostEventArgs args)
	{
		if (_errors.ContainsKey(name) && _errors[name].hasErrors)
		{
			ULSEvent.eventULS6659.Send(_errors[name].receiverKey);
		}
		else
		{
			if (!_delegates.ContainsKey(name))
			{
				return;
			}
			foreach (DelegateInfo item in _delegates[name])
			{
				if (!string.IsNullOrEmpty(item.appId) && !AppHasPermissions(item.appId, contextInfo.SiteGuid))
				{
					ULS.SendTraceTag(3027290u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "SEP: Not calling delegate as the installing app does not have permission. Delegate Name {0} Event Handler UID {1}", item.delegateName, item.handlerId);
					continue;
				}
				if ((object)item.evtDelegate == null)
				{
					try
					{
						CallRemoteEventReceiver(item, contextInfo, name, args);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(645062u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "SEP: Calling endpointUrl {0} failed. Error '{1}' StackTrace '{2}'", item.endpointUrl, ex.Message, ex.StackTrace);
					}
					continue;
				}
				try
				{
					item.evtDelegate.DynamicInvoke(contextInfo, args);
				}
				catch (TargetInvocationException ex2)
				{
					Exception ex3 = ex2.InnerException ?? ex2;
					ULSEvent.eventULS6663.Send(item.evtDelegate.Target.GetType().ToString(), ex3.Message, ex3.StackTrace);
				}
				catch (Exception ex4)
				{
					ULSEvent.eventULS6664.Send(item.evtDelegate.Target.GetType().ToString(), ex4.Message);
				}
			}
		}
	}

	internal virtual IPreEventArgs CallRemoteEventReceiver(DelegateInfo del, PSContextInfo contextInfo, string name, IPreEventArgs args)
	{
		RemoteHandlerInfo remoteProxyObject = GetRemoteProxyObject(del);
		using (new OperationContextScope((IContextChannel)GetPropertyValue(remoteProxyObject.handler, "InnerChannel")))
		{
			Delegate obj = Delegate.CreateDelegate(remoteProxyObject.type.Assembly.GetType(del.handlerName + "Remote", throwOnError: true, ignoreCase: false), remoteProxyObject.handler, del.methodName + "Remote");
			return obj.DynamicInvoke(contextInfo, del.handlerId, args) as IPreEventArgs;
		}
	}

	internal virtual void CallRemoteEventReceiver(DelegateInfo del, PSContextInfo contextInfo, string name, IPostEventArgs args)
	{
		RemoteHandlerInfo remoteProxyObject = GetRemoteProxyObject(del);
		using (new OperationContextScope((IContextChannel)GetPropertyValue(remoteProxyObject.handler, "InnerChannel")))
		{
			Delegate obj = Delegate.CreateDelegate(remoteProxyObject.type.Assembly.GetType(del.handlerName + "Remote", throwOnError: true, ignoreCase: false), remoteProxyObject.handler, del.methodName + "Remote");
			obj.DynamicInvoke(contextInfo, del.handlerId, args);
		}
	}

	private RemoteHandlerInfo GetRemoteProxyObject(DelegateInfo del)
	{
		string key = string.Format(CultureInfo.InvariantCulture, "<{0}> {1}", new object[2] { del.endpointUrl, del.sourceName });
		return _remoteHandlers.GetOrAdd(key, (string _) => new Lazy<RemoteHandlerInfo>(() => BuildRemoteProxyObject(del))).Value;
	}

	private RemoteHandlerInfo BuildRemoteProxyObject(DelegateInfo del)
	{
		RemoteHandlerInfo remoteHandlerInfo = new RemoteHandlerInfo(del.endpointUrl, del.sourceName);
		string name = string.Format(CultureInfo.InvariantCulture, "Microsoft.Office.Project.Server.Events.{0}EventReceiverServiceProxyClient", new object[1] { del.sourceName });
		remoteHandlerInfo.type = _assembly.GetType(name, throwOnError: false, ignoreCase: true);
		EndpointAddress endpointAddress = new EndpointAddress(del.endpointUrl);
		BasicHttpBinding basicHttpBinding;
		try
		{
			basicHttpBinding = new BasicHttpBinding("RemoteEventService");
		}
		catch (KeyNotFoundException)
		{
			basicHttpBinding = new BasicHttpBinding();
		}
		basicHttpBinding.Name = "BasicHttpBinding_IRemoteApp";
		basicHttpBinding.HostNameComparisonMode = HostNameComparisonMode.StrongWildcard;
		Uri uri = new Uri(del.endpointUrl);
		basicHttpBinding.Security.Mode = ((uri.Scheme == "https") ? BasicHttpSecurityMode.Transport : BasicHttpSecurityMode.None);
		basicHttpBinding.SendTimeout = new TimeSpan(0, 2, 0);
		basicHttpBinding.ReceiveTimeout = new TimeSpan(0, 2, 0);
		remoteHandlerInfo.handler = AppDomain.CurrentDomain.CreateInstanceAndUnwrap(remoteHandlerInfo.type.Assembly.FullName, remoteHandlerInfo.type.FullName, ignoreCase: false, BindingFlags.Default, null, new object[2] { basicHttpBinding, endpointAddress }, null, null);
		return remoteHandlerInfo;
	}

	private object GetPropertyValue(object obj, string propertyName)
	{
		Type type = obj.GetType();
		PropertyInfo property = type.GetProperty(propertyName);
		return property.GetValue(obj, null);
	}

	internal virtual bool AppHasPermissions(string appId, Guid siteGuid)
	{
		ULS.SendTraceTag(3027291u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Calling AppHasPermissions appId:{0} siteGuid:{1}.", appId, siteGuid);
		try
		{
			if (_appPermissionCheckMethod == null)
			{
				return false;
			}
			object value = _appPermissionCheckMethod.Invoke(null, new object[5]
			{
				appId,
				AppPermissions.Scope.Administrative,
				AppPermissions.Right.Manage,
				siteGuid,
				Guid.Empty
			});
			return Convert.ToBoolean(value);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(3027292u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ex, "Checking for AppPermission Failed.");
			return false;
		}
	}

	private static Assembly GetCsomOmAssembly()
	{
		AssemblyName name = Assembly.GetExecutingAssembly().GetName();
		AssemblyName assemblyName = new AssemblyName();
		assemblyName.Name = "Microsoft.ProjectServer";
		assemblyName.Version = name.Version;
		assemblyName.SetPublicKey(name.GetPublicKey());
		assemblyName.CultureInfo = CultureInfo.InvariantCulture;
		try
		{
			return Assembly.Load(assemblyName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3027293u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.High, "Getting CSOM Om Assembly failed with exception {0}. Event receivers installed by Apps will not be called.", ex);
			return null;
		}
	}

	public override object InitializeLifetimeService()
	{
		return null;
	}
}
