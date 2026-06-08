using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web.Services.Protocols;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class WebServiceSystemUtility : AbstractSystemUtility, IAuthenticatedWork
{
	private class HeaderFieldValuePair
	{
		private string field;

		private SecureString value;

		public string Field => field;

		public SecureString Value => value;

		public HeaderFieldValuePair(string field, SecureString value)
		{
			this.field = field;
			this.value = value;
		}
	}

	private static WebPermission webPermission = new WebPermission(PermissionState.Unrestricted);

	private WindowsAuthenticator windowsAuthenticator;

	private HttpAuthenticationMode authenticationMode = HttpAuthenticationMode.RevertToSelf;

	private IConnectionManager connectionManager;

	private bool initialized;

	public override void ExecuteStatic(MethodInstance methodInstance, LobSystemInstance lobSystemInstance, ref object[] args)
	{
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (!initialized)
		{
			Initialize(lobSystemInstance);
		}
		object obj = lobSystemInstance.CurrentConnection;
		bool flag = obj != null;
		if (!flag)
		{
			try
			{
				obj = connectionManager.GetConnection();
				if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925988216u, ULSCat.msoulscat_SPS_BusinessData, "Obtained connection from connection manager");
				}
			}
			catch (SecureStoreException)
			{
				throw;
			}
			catch (Exception inner)
			{
				throw new CannotConnectException(StringResourceManager.GetString((LocStringId)8834), inner);
			}
		}
		else if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925988217u, ULSCat.msoulscat_SPS_BusinessData, "Reusing open connection");
		}
		AddHeader(obj, methodInstance, lobSystemInstance);
		object obj2 = null;
		try
		{
			obj2 = ((!authenticationMode.Equals(HttpAuthenticationMode.RevertToSelf)) ? Execute(new object[3] { obj, methodInstance, args }) : windowsAuthenticator.ExecuteAfterRevertToSelf(new object[3] { obj, methodInstance, args }));
		}
		finally
		{
			if (obj is BdcSoapHttpClientProtocol bdcSoapHttpClientProtocol)
			{
				foreach (SecureString value in bdcSoapHttpClientProtocol.BdcHttpCustomHeaderCollection.Values)
				{
					value?.Dispose();
				}
				bdcSoapHttpClientProtocol.BdcHttpCustomHeaderCollection.Clear();
			}
			if (!flag)
			{
				connectionManager.CloseConnection(obj);
			}
		}
		checked
		{
			object[] array = new object[args.Length + 1];
			args.CopyTo(array, 0);
			array[array.Length - 1] = obj2;
			args = array;
		}
	}

	public object Execute(object[] args)
	{
		object obj = args[0];
		MethodInstance methodInstance = (MethodInstance)args[1];
		object[] array = (object[])args[2];
		string name = methodInstance.GetMethod().Name;
		MemberInfo[] member = obj.GetType().GetMember(name, BindingFlags.Instance | BindingFlags.Public);
		MethodInfo methodInfo = null;
		if (member.Length <= 1)
		{
			methodInfo = ((member.Length != 1) ? null : (member[0] as MethodInfo));
		}
		else
		{
			Method method = methodInstance.GetMethod();
			IList<Type> list = new List<Type>();
			foreach (Parameter parameter in method.GetParameters())
			{
				if (parameter.Direction != DirectionType.Return)
				{
					list.Add(parameter.TypeReflector.ResolveDotNetType(parameter.GetRootTypeDescriptor().TypeName));
				}
			}
			Type[] array2 = new Type[list.Count];
			list.CopyTo(array2, 0);
			try
			{
				methodInfo = obj.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.Public, null, array2, null);
			}
			catch (AmbiguousMatchException ex)
			{
				SendExecutionExceptionEvent(methodInfo.Name, (HttpWebClientProtocol)obj, ex);
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8835), new object[1] { name }), ex, methodInstance.GetMethod(), "Name");
			}
		}
		if (methodInfo == null)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8836), new object[1] { name }), methodInstance.GetMethod(), "Name");
		}
		try
		{
			PortalLog.LogStringTag(925988218u, ULSCat.msoulscat_SPS_BusinessData, "Executing MethodInstance '" + methodInstance.Id + "' representing Web Method '" + name + "'");
			try
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(926508087u, ULSCat.msoulscat_SPS_BusinessData, "Parameter Signature: " + DumpSignature(methodInstance.GetMethod()));
					PortalLog.LogStringTag(926508088u, ULSCat.msoulscat_SPS_BusinessData, "Parameter Values: ");
					string[] array3 = DumpParameters(methodInstance.GetMethod(), array).Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
					string[] array4 = array3;
					foreach (string format in array4)
					{
						PortalLog.LogStringTag(926508089u, ULSCat.msoulscat_SPS_BusinessData, format);
					}
				}
				webPermission.Assert();
				try
				{
					return methodInfo.Invoke(obj, array);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			catch (TargetInvocationException ex2)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925988400u, ULSCat.msoulscat_SPS_BusinessData, "Error while executing WebMethod: ");
					Exception ex3 = ex2;
					int num = 1;
					while (ex3 != null)
					{
						PortalLog.LogStringTag(925988401u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
						PortalLog.LogStringTag(925988402u, ULSCat.msoulscat_SPS_BusinessData, ex3.ToString());
						ex3 = ex3.InnerException;
						num = checked(num + 1);
					}
				}
				throw ex2.InnerException;
			}
		}
		catch (ArgumentException ex4)
		{
			SendExecutionExceptionEvent(methodInfo.Name, (HttpWebClientProtocol)obj, ex4);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Web Method parameter signature may not match the signature declared in metadata:");
			try
			{
				stringBuilder.Append("Web Method expects: ");
				ParameterInfo[] parameters = methodInfo.GetParameters();
				foreach (ParameterInfo parameterInfo in parameters)
				{
					stringBuilder.Append(parameterInfo.ParameterType.FullName);
					stringBuilder.Append(", ");
				}
				stringBuilder.AppendLine();
				stringBuilder.Append("Metadata supplies: ");
				stringBuilder.AppendLine(DumpSignature(methodInstance.GetMethod()));
				stringBuilder.AppendLine("");
				stringBuilder.AppendLine("");
			}
			catch (Exception ex5)
			{
				PortalLog.LogStringTag(925988403u, ULSCat.msoulscat_SPS_BusinessData, ex5.Message);
				PortalLog.LogStringTag(925988404u, ULSCat.msoulscat_SPS_BusinessData, ex5.StackTrace);
			}
			throw new RuntimeException(stringBuilder.ToString(), ex4);
		}
		catch (WebException ex6)
		{
			ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventSpsBdcWebServiceAdapterWebException, obj, 300, methodInfo.Name, ((HttpWebClientProtocol)obj).Url, AppDomain.CurrentDomain.FriendlyName, ex6.Message, (ex6.InnerException != null) ? ex6.InnerException.Message : "");
			throw;
		}
		catch (Exception ex7)
		{
			SendExecutionExceptionEvent(methodInfo.Name, (HttpWebClientProtocol)obj, ex7);
			PortalLog.LogStringTag(926508129u, ULSCat.msoulscat_SPS_BusinessData, "WebServiceSystemUtility::ExecuteStatic " + ex7.ToString());
			PortalLog.LogStringTag(926508130u, ULSCat.msoulscat_SPS_BusinessData, "Parameter Values used for execution: \n" + DumpParameters(methodInstance.GetMethod(), array));
			throw;
		}
	}

	protected virtual void Initialize(LobSystemInstance lobSystemInstance)
	{
		NamedPropertyDictionary properties = lobSystemInstance.GetProperties();
		windowsAuthenticator = new WindowsAuthenticator(this);
		connectionManager = ConnectionManagerFactory.Value.GetConnectionManager(lobSystemInstance);
		authenticationMode = WebServiceSystemPropertyParser.GetHttpAuthenticationMode(properties, "WebServiceAuthenticationMode");
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925988409u, ULSCat.msoulscat_SPS_BusinessData, "Initialized WebServiceSystemUtility for LobSystemInstance with Id '" + lobSystemInstance.Id + "'");
			PortalLog.LogStringTag(925988449u, ULSCat.msoulscat_SPS_BusinessData, "Web Service AuthN Mode: " + authenticationMode);
		}
	}

	private void SendExecutionExceptionEvent(string methodName, HttpWebClientProtocol webServiceProxy, Exception e)
	{
		ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventSpsBdcWebServiceAdapterExecutionException, webServiceProxy, 300, methodName, webServiceProxy.Url, AppDomain.CurrentDomain.FriendlyName, e.Message, (e.InnerException != null) ? e.InnerException.Message : "");
	}

	private void AddHeader(object webServiceProxy, MethodInstance methodInstance, LobSystemInstance lobSystemInstance)
	{
		string httpHeaderUserName = null;
		string httpHeaderPasswordName = null;
		string soapHeaderUserName = null;
		string soapHeaderUserNameFieldName = null;
		string soapHeaderPasswordName = null;
		string soapHeaderPasswordNameFieldName = null;
		bool flag = false;
		bool flag2 = false;
		NamedPropertyDictionary properties = methodInstance.GetMethod().GetProperties();
		if (properties != null)
		{
			if (properties.ContainsKey("HttpHeaderUserName"))
			{
				httpHeaderUserName = properties["HttpHeaderUserName"] as string;
				flag = true;
			}
			if (properties.ContainsKey("HttpHeaderPassword"))
			{
				httpHeaderPasswordName = properties["HttpHeaderPassword"] as string;
				flag = true;
			}
			if (properties.ContainsKey("SoapHeaderUserNameMemberName") && properties.ContainsKey("SoapHeaderUserNameMemberFieldName"))
			{
				soapHeaderUserName = properties["SoapHeaderUserNameMemberName"] as string;
				soapHeaderUserNameFieldName = properties["SoapHeaderUserNameMemberFieldName"] as string;
				flag2 = true;
			}
			if (properties.ContainsKey("SoapHeaderPasswordMemberName") && properties.ContainsKey("SoapHeaderPasswordMemberFieldName"))
			{
				soapHeaderPasswordName = properties["SoapHeaderPasswordMemberName"] as string;
				soapHeaderPasswordNameFieldName = properties["SoapHeaderPasswordMemberFieldName"] as string;
				flag2 = true;
			}
		}
		if (flag || flag2)
		{
			GetSecondarySsoApplicationCredentials(lobSystemInstance.GetProperties(), out var username, out var password);
			if (flag)
			{
				SetHttpHeaders(webServiceProxy, httpHeaderUserName, username, httpHeaderPasswordName, password);
			}
			if (flag2)
			{
				SetSoapHeaders(methodInstance, webServiceProxy, soapHeaderUserName, soapHeaderUserNameFieldName, username, soapHeaderPasswordName, soapHeaderPasswordNameFieldName, password);
			}
			if (!flag)
			{
				username?.Dispose();
				password?.Dispose();
			}
		}
	}

	private static void SetHttpHeaders(object webServiceProxy, string httpHeaderUserName, SecureString username, string httpHeaderPasswordName, SecureString password)
	{
		if (!(webServiceProxy is BdcSoapHttpClientProtocol bdcSoapHttpClientProtocol))
		{
			return;
		}
		if (!string.IsNullOrEmpty(httpHeaderUserName))
		{
			if (username == null)
			{
				throw new FormatException(StringResourceManager.GetString((LocStringId)8628));
			}
			bdcSoapHttpClientProtocol.BdcHttpCustomHeaderCollection.Add(httpHeaderUserName, username);
		}
		if (!string.IsNullOrEmpty(httpHeaderPasswordName))
		{
			if (password == null)
			{
				throw new FormatException(StringResourceManager.GetString((LocStringId)8628));
			}
			bdcSoapHttpClientProtocol.BdcHttpCustomHeaderCollection.Add(httpHeaderPasswordName, password);
		}
	}

	private void SetSoapHeaders(MethodInstance methodInstance, object proxy, string soapHeaderUserName, string soapHeaderUserNameFieldName, SecureString username, string soapHeaderPasswordName, string soapHeaderPasswordNameFieldName, SecureString password)
	{
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		if (proxy == null)
		{
			throw new ArgumentNullException("proxy");
		}
		if (!string.IsNullOrEmpty(soapHeaderUserName) && !string.IsNullOrEmpty(soapHeaderUserNameFieldName) && username == null)
		{
			throw new FormatException(StringResourceManager.GetString((LocStringId)8628));
		}
		if (!string.IsNullOrEmpty(soapHeaderPasswordName) && !string.IsNullOrEmpty(soapHeaderPasswordNameFieldName) && password == null)
		{
			throw new FormatException(StringResourceManager.GetString((LocStringId)8628));
		}
		string name = methodInstance.GetMethod().Name;
		MemberInfo[] member = proxy.GetType().GetMember(name, BindingFlags.Instance | BindingFlags.Public);
		MethodInfo methodInfo = null;
		if (member != null && member.Length > 1)
		{
			Method method = methodInstance.GetMethod();
			IList<Type> list = new List<Type>();
			foreach (Parameter parameter in method.GetParameters())
			{
				if (parameter.Direction != DirectionType.Return)
				{
					list.Add(parameter.TypeReflector.ResolveDotNetType(parameter.GetRootTypeDescriptor().TypeName));
				}
			}
			Type[] array = new Type[list.Count];
			list.CopyTo(array, 0);
			try
			{
				methodInfo = proxy.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.Public, null, array, null);
			}
			catch (AmbiguousMatchException ex)
			{
				SendExecutionExceptionEvent(name, (HttpWebClientProtocol)proxy, ex);
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8835), new object[1] { name }), ex, methodInstance.GetMethod(), "Name");
			}
		}
		else
		{
			if (member == null || member.Length != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8835), new object[1] { name }), methodInstance.GetMethod(), "Name");
			}
			methodInfo = member[0] as MethodInfo;
		}
		if (!(methodInfo.GetCustomAttributes(typeof(SoapHeaderAttribute), inherit: true) is SoapHeaderAttribute[] array2) || array2.Length == 0)
		{
			if (username != null)
			{
				throw new InvalidMetadataPropertyException("SoapHeaderUserNameMemberName", methodInfo.Name, methodInfo.GetType());
			}
			throw new InvalidMetadataPropertyException("SoapHeaderPasswordMemberName", methodInfo.Name, methodInfo.GetType());
		}
		bool flag = false;
		bool flag2 = false;
		List<HeaderFieldValuePair> list2 = new List<HeaderFieldValuePair>();
		SoapHeaderAttribute[] array3 = array2;
		foreach (SoapHeaderAttribute soapHeaderAttribute in array3)
		{
			if (soapHeaderAttribute.MemberName != null)
			{
				if (soapHeaderUserName != null && string.CompareOrdinal(soapHeaderAttribute.MemberName, soapHeaderUserName) == 0 && !string.IsNullOrEmpty(soapHeaderUserNameFieldName))
				{
					list2.Add(new HeaderFieldValuePair(soapHeaderUserNameFieldName, username));
					flag = true;
				}
				if (soapHeaderPasswordName != null && string.CompareOrdinal(soapHeaderAttribute.MemberName, soapHeaderPasswordName) == 0 && !string.IsNullOrEmpty(soapHeaderPasswordNameFieldName))
				{
					list2.Add(new HeaderFieldValuePair(soapHeaderPasswordNameFieldName, password));
					flag2 = true;
				}
				if (list2.Count > 0)
				{
					FieldInfo field = proxy.GetType().GetField(soapHeaderAttribute.MemberName);
					if (!(field != null))
					{
						throw new InvalidMetadataPropertyException(soapHeaderAttribute.MemberName, methodInfo.Name, methodInfo.GetType());
					}
					object obj = field.GetValue(proxy);
					if (obj == null)
					{
						Type fieldType = field.FieldType;
						obj = Activator.CreateInstance(fieldType);
					}
					foreach (HeaderFieldValuePair item in list2)
					{
						FieldInfo field2 = obj.GetType().GetField(item.Field);
						if (field2 != null && field2.FieldType == typeof(string))
						{
							string text = null;
							IntPtr ptr = IntPtr.Zero;
							try
							{
								ptr = Marshal.SecureStringToBSTR(item.Value);
								text = Marshal.PtrToStringBSTR(ptr);
							}
							finally
							{
								Marshal.FreeBSTR(ptr);
							}
							if (text != null)
							{
								field2.SetValue(obj, text);
								field.SetValue(proxy, obj);
								continue;
							}
							throw new FormatException(StringResourceManager.GetString((LocStringId)8628));
						}
						throw new InvalidMetadataPropertyException(item.Field, methodInfo.Name, methodInfo.GetType());
					}
				}
			}
			list2.Clear();
		}
		if (soapHeaderUserName != null && !flag)
		{
			throw new InvalidMetadataPropertyException("SoapHeaderUserNameMemberName", methodInfo.Name, methodInfo.GetType());
		}
		if (soapHeaderPasswordName != null && !flag2)
		{
			throw new InvalidMetadataPropertyException("SoapHeaderPasswordMemberName", methodInfo.Name, methodInfo.GetType());
		}
	}

	private static void GetSecondarySsoApplicationCredentials(NamedPropertyDictionary lobSystemInstanceProperties, out SecureString username, out SecureString password)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected I4, but got Unknown
		username = null;
		password = null;
		string ssoApplicationId = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SecondarySsoApplicationId");
		ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(lobSystemInstanceProperties, "SsoProviderImplementation");
		if (ssoApplicationId == null || ssoProvider == null)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8617)));
		}
		SecureStoreCredentialCollection restrictedCredentials = ssoProvider.GetRestrictedCredentials(ssoApplicationId);
		try
		{
			if (restrictedCredentials == null)
			{
				return;
			}
			foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)
			{
				if (item == null)
				{
					continue;
				}
				SecureStoreCredentialType credentialType = item.CredentialType;
				switch ((int)credentialType)
				{
				case 0:
				case 5:
					if (username == null)
					{
						username = item.Credential.Copy();
					}
					break;
				case 1:
				case 6:
					if (password == null)
					{
						password = item.Credential.Copy();
					}
					break;
				}
				if (password != null && username != null)
				{
					break;
				}
			}
		}
		finally
		{
			((IDisposable)restrictedCredentials)?.Dispose();
		}
	}
}
