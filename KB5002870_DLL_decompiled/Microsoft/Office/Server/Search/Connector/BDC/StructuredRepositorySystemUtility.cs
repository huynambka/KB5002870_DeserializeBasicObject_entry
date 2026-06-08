using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

public abstract class StructuredRepositorySystemUtility<T> : ISystemUtility where T : class
{
	private IConnectionContext currentConnectionContext;

	public virtual ITypeReflector DefaultTypeReflector => null;

	public virtual IConnectionManager DefaultConnectionManager => null;

	public virtual IConnectionContext ConnectionContext => currentConnectionContext;

	public virtual IEnumerator CreateEntityInstanceDataEnumerator(object rawStream, ISharedEntityState sharedEntityState)
	{
		if (rawStream == null)
		{
			return null;
		}
		if (rawStream is IEnumerator)
		{
			return (IEnumerator)rawStream;
		}
		if (rawStream is IEnumerable)
		{
			return ((IEnumerable)rawStream).GetEnumerator();
		}
		throw new ArgumentException("Unknown enumeration Type " + rawStream.GetType().AssemblyQualifiedName, "rawStream");
	}

	public virtual void ExecuteStatic(IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance, object[] args, IExecutionContext context)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Util.EnsureNotNull("methodInstance", methodInstance);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		Util.EnsureNotNull("args", args);
		Util.EnsureNotNull("context", context);
		IConnectionContext connectionContext = (IConnectionContext)context["ConnectionContext"];
		if (connectionContext == null)
		{
			throw new ArgumentNullException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_ExecutionContextNullError, CultureInfo.InvariantCulture));
		}
		currentConnectionContext = connectionContext;
		T val = null;
		try
		{
			val = CreateProxy();
			if (val == null)
			{
				throw new ArgumentException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_ProxyFromShimNullError, CultureInfo.InvariantCulture));
			}
			string originalString = connectionContext.Path.OriginalString;
			try
			{
				SetConnectionString(val, originalString);
				SetCrawlTarget(val, connectionContext.CrawlTarget, connectionContext.UseSslWithCT, connectionContext.UseCTForIntranet);
			}
			catch (Exception ex)
			{
				throw new CannotConnectException(originalString, ex);
			}
			AuthType? authType = connectionContext.AuthenticationType;
			if (!authType.HasValue)
			{
				authType = AuthType.Anonymous;
			}
			switch (authType.Value)
			{
			case AuthType.Basic:
			{
				string userName = connectionContext.UserName;
				string password = connectionContext.Password;
				try
				{
					SetCredentials(val, userName, password);
				}
				catch (Exception innerException3)
				{
					throw new InvalidCredentialsException(innerException3);
				}
				break;
			}
			case AuthType.Certificates:
			{
				X509CertificateCollection certificates = connectionContext.Certificates;
				if (certificates == null)
				{
					throw new InvalidCertificatesException();
				}
				try
				{
					SetCertificates(val, certificates);
				}
				catch (Exception innerException2)
				{
					throw new InvalidCertificatesException(innerException2);
				}
				break;
			}
			case AuthType.Cookies:
			{
				CookieContainer cookies = connectionContext.Cookies;
				if (cookies == null)
				{
					throw new InvalidCookiesException();
				}
				try
				{
					SetCookies(val, cookies);
				}
				catch (Exception innerException)
				{
					throw new InvalidCookiesException(innerException);
				}
				break;
			}
			}
			if (connectionContext.ProxyInfo != null && !string.IsNullOrEmpty(connectionContext.ProxyInfo.ProxyServer))
			{
				SetProxyServerInfo(val, connectionContext.ProxyInfo.ProxyServer, connectionContext.ProxyInfo.ProxyBypassList, connectionContext.ProxyInfo.BypassProxyForLocalAddress);
			}
			ExecuteMethodOnProxy(val, methodInstance, args);
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			if (val != null)
			{
				DisposeProxy(val);
			}
		}
	}

	private void ExecuteMethodOnProxy(T proxy, IMethodInstance proxyMethodInstance, object[] proxyMethodArgs)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Invalid comparison between Unknown and I4
		IMethod method = proxyMethodInstance.GetMethod();
		string name = ((method.LobName != null) ? method.LobName : ((IMetadataStruct)method).Name);
		List<Type> list = new List<Type>();
		List<object> list2 = new List<object>(proxyMethodArgs.Length);
		IParameterCollection parameters = method.GetParameters();
		foreach (IParameter item in (IEnumerable<IParameter>)parameters)
		{
			if ((int)item.Direction != 4)
			{
				Type type = item.TypeReflector.ResolveDotNetType(item.GetRootTypeDescriptor().TypeName, (ILobSystemStruct)(object)method.GetDataClass().GetLobSystem());
				if ((int)item.Direction != 1)
				{
					type = type.MakeByRefType();
				}
				list2.Add(proxyMethodArgs[item.OrdinalNumber]);
				list.Add(type);
			}
		}
		object[] array = list2.ToArray();
		MethodInfo method2 = typeof(T).GetMethod(name, BindingFlags.Instance | BindingFlags.Public, null, list.ToArray(), null);
		object obj = method2.Invoke(proxy, array);
		foreach (IParameter item2 in (IEnumerable<IParameter>)parameters)
		{
			DirectionType direction = item2.Direction;
			if ((int)direction == 4)
			{
				proxyMethodArgs[item2.OrdinalNumber] = obj;
			}
			else
			{
				proxyMethodArgs[item2.OrdinalNumber] = array[item2.OrdinalNumber];
			}
		}
	}

	protected abstract T CreateProxy();

	protected abstract void DisposeProxy(T proxy);

	protected abstract void SetConnectionString(T proxy, string connectionString);

	protected abstract void SetCredentials(T proxy, string userName, string passWord);

	protected abstract void SetCookies(T proxy, CookieContainer cookies);

	protected abstract void SetCertificates(T proxy, X509CertificateCollection certifcates);

	protected abstract void SetProxyServerInfo(T proxy, string proxyServerName, string bypassList, bool bypassProxyForLocalAddress);

	protected virtual void SetCrawlTarget(T proxy, string crawlTarget, bool useSslWithCT, bool useCTForIntranet)
	{
	}
}
