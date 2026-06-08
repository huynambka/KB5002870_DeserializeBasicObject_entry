using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Text;
using System.Web.Services.Protocols;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class WebServiceSystemUtility : AbstractSystemUtility, IAuthenticatedWork, ISystemProxyGenerator, ISystemPropertyValidator, IAdministrableSystem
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

	private static WebPermission webPermission;

	private static SecurityPermission securityPermission;

	private static FileIOPermission filePermission;

	private static PermissionSet exceptionReadingPerms;

	private WindowsAuthenticator windowsAuthenticator;

	private HttpAuthenticationMode authenticationMode;

	private IConnectionManager connectionManager;

	private bool initialized;

	public override ITypeReflector DefaultTypeReflector => WebServiceTypeReflector.Instance;

	public IList<AdministrableProperty> AdministrableLobSystemProperties
	{
		get
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Expected O, but got Unknown
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Expected O, but got Unknown
			List<AdministrableProperty> list = new List<AdministrableProperty>();
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_WsdlUrl"), "", typeof(Uri), "WsdlFetchUrl", typeof(string), true));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_WsdlAuthenticationMode"), "", typeof(HttpAuthenticationMode), "WsdlFetchAuthenticationMode", typeof(string), true));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_WsdlSsoApplicationId"), "", typeof(string), "WsdlFetchSsoApplicationId", typeof(string), false));
			return list;
		}
	}

	public IList<AdministrableProperty> AdministrableLobSystemInstanceProperties
	{
		get
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Expected O, but got Unknown
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Expected O, but got Unknown
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Expected O, but got Unknown
			List<AdministrableProperty> list = new List<AdministrableProperty>();
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_AuthenticationMode"), "", typeof(HttpAuthenticationMode), "WebServiceAuthenticationMode", typeof(string), true));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_WebServiceUrl"), "", typeof(Uri), "WebServiceUrlOverride", typeof(string), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_ProxyTimeout"), "", typeof(int), "WebServiceProxyTimeout", typeof(int), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_SsoApplicationId"), "", typeof(string), "WebServiceSsoApplicationId", typeof(string), false));
			return list;
		}
	}

	static WebServiceSystemUtility()
	{
		webPermission = new WebPermission(PermissionState.Unrestricted);
		securityPermission = new SecurityPermission(SecurityPermissionFlag.ControlPrincipal);
		filePermission = new FileIOPermission(PermissionState.Unrestricted);
		exceptionReadingPerms = new PermissionSet(PermissionState.None);
		exceptionReadingPerms.AddPermission(filePermission);
		exceptionReadingPerms.AddPermission(securityPermission);
	}

	public override void ExecuteStatic(IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance, object[] args, IExecutionContext context)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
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
				ULS.SendTraceTag(1667315767u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Obtained connection from connection manager");
			}
			catch (Exception ex)
			{
				throw new CannotConnectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs0"), ex);
			}
		}
		else
		{
			if (!obj.GetType().IsSubclassOf(typeof(HttpWebClientProtocol)))
			{
				throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs3"), new object[2]
				{
					obj.GetType().Name,
					typeof(HttpWebClientProtocol).Name
				}));
			}
			ULS.SendTraceTag(1667315768u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Reusing open connection");
		}
		AddHeader(obj, methodInstance, lobSystemInstance);
		try
		{
			if (authenticationMode.Equals(HttpAuthenticationMode.RevertToSelf))
			{
				windowsAuthenticator.ExecuteAfterRevertToSelf(new object[3] { obj, methodInstance, args });
			}
			else
			{
				Execute(new object[3] { obj, methodInstance, args });
			}
		}
		finally
		{
			BdcSoapHttpClientProtocol val = (BdcSoapHttpClientProtocol)((obj is BdcSoapHttpClientProtocol) ? obj : null);
			if (val != null)
			{
				foreach (SecureString value in val.BdcHttpCustomHeaderCollection.Values)
				{
					value?.Dispose();
				}
				val.BdcHttpCustomHeaderCollection.Clear();
			}
			if (!flag)
			{
				connectionManager.CloseConnection(obj);
			}
		}
	}

	public object Execute(object[] args)
	{
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Invalid comparison between Unknown and I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Invalid comparison between Unknown and I4
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Expected I4, but got Unknown
		HttpWebClientProtocol httpWebClientProtocol = args[0] as HttpWebClientProtocol;
		object obj = args[1];
		IMethodInstance val = (IMethodInstance)((obj is IMethodInstance) ? obj : null);
		object[] array = args[2] as object[];
		IMethod method = val.GetMethod();
		string text = ((method.LobName != null) ? method.LobName : ((IMetadataStruct)method).Name);
		MemberInfo[] member = httpWebClientProtocol.GetType().GetMember(text, BindingFlags.Instance | BindingFlags.Public);
		MethodInfo methodInfo = null;
		IList<Type> list = new List<Type>();
		object[] array2 = null;
		IList<object> list2 = new List<object>(array.Length);
		IParameterCollection parameters = val.GetMethod().GetParameters();
		int num = 0;
		foreach (IParameter item in (IEnumerable<IParameter>)parameters)
		{
			if ((int)item.Direction != 4)
			{
				list2.Add(array[num]);
				if (member.Length > 1)
				{
					Type type = item.TypeReflector.ResolveDotNetType(item.GetRootTypeDescriptor().TypeName, (ILobSystemStruct)(object)item.GetMethod().GetDataClass().GetLobSystem());
					if ((int)item.Direction == 2 || (int)item.Direction == 3)
					{
						list.Add(type.MakeByRefType());
					}
					else
					{
						list.Add(type);
					}
				}
			}
			num++;
		}
		array2 = new object[list2.Count];
		list2.CopyTo(array2, 0);
		if (member.Length <= 1)
		{
			methodInfo = ((member.Length != 1) ? null : (member[0] as MethodInfo));
		}
		else
		{
			Type[] array3 = new Type[list.Count];
			list.CopyTo(array3, 0);
			try
			{
				methodInfo = httpWebClientProtocol.GetType().GetMethod(text, BindingFlags.Instance | BindingFlags.Public, null, array3, null);
			}
			catch (AmbiguousMatchException ex)
			{
				SendExecutionExceptionEvent(methodInfo.Name, httpWebClientProtocol, ex);
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs1"), new object[1] { text }), (Exception)ex, (IMetadataObject)(object)val.GetMethod(), "Name", ExceptionHelper.Instance);
			}
		}
		if (methodInfo == null)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs2"), new object[1] { text }), (IMetadataObject)(object)val.GetMethod(), "Name", ExceptionHelper.Instance);
		}
		bool flag = false;
		try
		{
			ULS.SendTraceTag(1667315769u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Executing MethodInstance '" + ((IMetadataStruct)val).Id + "' representing Web Method '" + text + "'");
			try
			{
				ULS.SendTraceTag(1667315809u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Signature: " + DumpSignature(val.GetMethod()));
				ULS.SendTraceTag(1667315810u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Values: ");
				string[] array4 = DumpParameters(val.GetMethod(), array2).Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
				string[] array5 = array4;
				foreach (string output in array5)
				{
					ULS.SendTraceTag(1667315811u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, output);
				}
				webPermission.Assert();
				try
				{
					object obj2 = methodInfo.Invoke(httpWebClientProtocol, array2);
					int num2 = 0;
					foreach (IParameter item2 in (IEnumerable<IParameter>)parameters)
					{
						DirectionType direction = item2.Direction;
						switch (direction - 1)
						{
						case 0:
						case 1:
						case 2:
							array[item2.OrdinalNumber] = array2[num2++];
							break;
						case 3:
							array[item2.OrdinalNumber] = obj2;
							break;
						}
					}
					return null;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			catch (TargetInvocationException ex2)
			{
				ULS.SendTraceTag(1667315812u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while executing WebMethod: ");
				Exception ex3 = ex2;
				int num3 = 1;
				while (ex3 != null)
				{
					ULS.SendTraceTag(1667315813u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num3 + ": ");
					exceptionReadingPerms.Assert();
					try
					{
						ULS.SendTraceTag(1667315814u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex3.ToString());
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					ex3 = ex3.InnerException;
					num3++;
				}
				if (ex2.InnerException != null && ex2.InnerException is ArgumentException)
				{
					flag = true;
				}
				throw ex2.InnerException;
			}
		}
		catch (ArgumentException e)
		{
			if (flag)
			{
				throw;
			}
			SendExecutionExceptionEvent(methodInfo.Name, httpWebClientProtocol, e);
			StringBuilder stringBuilder = new StringBuilder(100);
			stringBuilder.AppendLine(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs4_Part1"));
			try
			{
				stringBuilder.Append(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs4_Part2"));
				ParameterInfo[] parameters2 = methodInfo.GetParameters();
				foreach (ParameterInfo parameterInfo in parameters2)
				{
					stringBuilder.Append(parameterInfo.ParameterType.FullName);
					stringBuilder.Append(", ");
				}
				stringBuilder.AppendLine();
				stringBuilder.Append(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs4_Part2"));
				stringBuilder.AppendLine(DumpSignature(val.GetMethod()));
				stringBuilder.AppendLine("");
				stringBuilder.AppendLine("");
				ULS.SendTraceTag(1668311865u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, stringBuilder.ToString());
			}
			catch (Exception ex4)
			{
				exceptionReadingPerms.Assert();
				try
				{
					ULS.SendTraceTag(1667315815u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex4.Message);
					ULS.SendTraceTag(1667315816u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex4.StackTrace);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			throw;
		}
		catch (WebException)
		{
			throw;
		}
		catch (Exception ex6)
		{
			SendExecutionExceptionEvent(methodInfo.Name, httpWebClientProtocol, ex6);
			try
			{
				ULS.SendTraceTag(1667315817u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "WebServiceSystemUtility::ExecuteStatic " + ex6.ToString());
				ULS.SendTraceTag(1667315818u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Parameter Values used for execution: \n" + DumpParameters(val.GetMethod(), array2));
			}
			catch (Exception ex7)
			{
				ULS.SendTraceTag(1668312112u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex7.Message);
				ULS.SendTraceTag(1668312113u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex7.StackTrace);
			}
			throw;
		}
	}

	protected virtual void Initialize(ILobSystemInstance lobSystemInstance)
	{
		INamedPropertyDictionary properties = ((IMetadataObject)lobSystemInstance).GetProperties();
		windowsAuthenticator = new WindowsAuthenticator(this);
		connectionManager = ConnectionManagerFactory.Value.GetConnectionManager(lobSystemInstance);
		authenticationMode = WebServiceSystemPropertyParser.GetHttpAuthenticationMode(properties, "WebServiceAuthenticationMode");
		ULS.SendTraceTag(1667315819u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Initialized WebServiceSystemUtility for LobSystemInstance with Id '" + ((IMetadataStruct)lobSystemInstance).Id + "'");
		ULS.SendTraceTag(1667315820u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web Service AuthN Mode: " + authenticationMode);
	}

	private void SendExecutionExceptionEvent(string methodName, HttpWebClientProtocol webServiceProxy, Exception e)
	{
	}

	private void AddHeader(object webServiceProxy, IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance)
	{
		string httpHeaderUserName = null;
		string httpHeaderPasswordName = null;
		string soapHeaderUserName = null;
		string soapHeaderUserNameFieldName = null;
		string soapHeaderPasswordName = null;
		string soapHeaderPasswordNameFieldName = null;
		bool flag = false;
		bool flag2 = false;
		INamedPropertyDictionary properties = ((IMetadataObject)methodInstance.GetMethod()).GetProperties();
		if (properties != null)
		{
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("HttpHeaderUserName"))
			{
				httpHeaderUserName = ((IReadOnlyDictionary<string, object>)(object)properties)["HttpHeaderUserName"] as string;
				flag = true;
			}
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("HttpHeaderPassword"))
			{
				httpHeaderPasswordName = ((IReadOnlyDictionary<string, object>)(object)properties)["HttpHeaderPassword"] as string;
				flag = true;
			}
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("SoapHeaderUserNameMemberName") && ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("SoapHeaderUserNameMemberFieldName"))
			{
				soapHeaderUserName = ((IReadOnlyDictionary<string, object>)(object)properties)["SoapHeaderUserNameMemberName"] as string;
				soapHeaderUserNameFieldName = ((IReadOnlyDictionary<string, object>)(object)properties)["SoapHeaderUserNameMemberFieldName"] as string;
				flag2 = true;
			}
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("SoapHeaderPasswordMemberName") && ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("SoapHeaderPasswordMemberFieldName"))
			{
				soapHeaderPasswordName = ((IReadOnlyDictionary<string, object>)(object)properties)["SoapHeaderPasswordMemberName"] as string;
				soapHeaderPasswordNameFieldName = ((IReadOnlyDictionary<string, object>)(object)properties)["SoapHeaderPasswordMemberFieldName"] as string;
				flag2 = true;
			}
		}
		if (flag || flag2)
		{
			BdcSoapClientProtocolExtension.GetSecondarySsoApplicationCredentials(((IMetadataObject)lobSystemInstance).GetProperties(), out var secureUserName, out var securePassword);
			if (flag)
			{
				SetHttpHeaders(webServiceProxy, httpHeaderUserName, secureUserName, httpHeaderPasswordName, securePassword);
			}
			if (flag2)
			{
				SetSoapHeaders(methodInstance, webServiceProxy, soapHeaderUserName, soapHeaderUserNameFieldName, secureUserName, soapHeaderPasswordName, soapHeaderPasswordNameFieldName, securePassword);
			}
			if (!flag)
			{
				secureUserName?.Dispose();
				securePassword?.Dispose();
			}
		}
	}

	private static void SetHttpHeaders(object webServiceProxy, string httpHeaderUserName, SecureString username, string httpHeaderPasswordName, SecureString password)
	{
		BdcSoapHttpClientProtocol val = (BdcSoapHttpClientProtocol)((webServiceProxy is BdcSoapHttpClientProtocol) ? webServiceProxy : null);
		if (val == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(httpHeaderUserName))
		{
			if (username == null)
			{
				throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoUsernameOrPwdNull"));
			}
			val.BdcHttpCustomHeaderCollection.Add(httpHeaderUserName, username);
		}
		if (!string.IsNullOrEmpty(httpHeaderPasswordName))
		{
			if (password == null)
			{
				throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoUsernameOrPwdNull"));
			}
			val.BdcHttpCustomHeaderCollection.Add(httpHeaderPasswordName, password);
		}
	}

	private void SetSoapHeaders(IMethodInstance methodInstance, object proxy, string soapHeaderUserName, string soapHeaderUserNameFieldName, SecureString username, string soapHeaderPasswordName, string soapHeaderPasswordNameFieldName, SecureString password)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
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
			throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoUsernameOrPwdNull"));
		}
		if (!string.IsNullOrEmpty(soapHeaderPasswordName) && !string.IsNullOrEmpty(soapHeaderPasswordNameFieldName) && password == null)
		{
			throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoUsernameOrPwdNull"));
		}
		MethodInfo methodInfo = GetMethodInfo(methodInstance, proxy);
		if (!(methodInfo.GetCustomAttributes(typeof(SoapHeaderAttribute), inherit: true) is SoapHeaderAttribute[] array) || array.Length == 0)
		{
			if (username != null)
			{
				throw new InvalidMetadataPropertyException("SoapHeaderUserNameMemberName", methodInfo.Name, methodInfo.GetType(), ExceptionHelper.Instance);
			}
			throw new InvalidMetadataPropertyException("SoapHeaderPasswordMemberName", methodInfo.Name, methodInfo.GetType(), ExceptionHelper.Instance);
		}
		bool flag = false;
		bool flag2 = false;
		List<HeaderFieldValuePair> list = new List<HeaderFieldValuePair>();
		SoapHeaderAttribute[] array2 = array;
		foreach (SoapHeaderAttribute soapHeaderAttribute in array2)
		{
			if (soapHeaderAttribute.MemberName != null)
			{
				if (soapHeaderUserName != null && string.CompareOrdinal(soapHeaderAttribute.MemberName, soapHeaderUserName) == 0 && !string.IsNullOrEmpty(soapHeaderUserNameFieldName))
				{
					list.Add(new HeaderFieldValuePair(soapHeaderUserNameFieldName, username));
					flag = true;
				}
				if (soapHeaderPasswordName != null && string.CompareOrdinal(soapHeaderAttribute.MemberName, soapHeaderPasswordName) == 0 && !string.IsNullOrEmpty(soapHeaderPasswordNameFieldName))
				{
					list.Add(new HeaderFieldValuePair(soapHeaderPasswordNameFieldName, password));
					flag2 = true;
				}
				if (list.Count > 0)
				{
					FieldInfo field = proxy.GetType().GetField(soapHeaderAttribute.MemberName);
					if (!(field != null))
					{
						throw new InvalidMetadataPropertyException(soapHeaderAttribute.MemberName, methodInfo.Name, methodInfo.GetType(), ExceptionHelper.Instance);
					}
					object obj = field.GetValue(proxy);
					if (obj == null)
					{
						Type fieldType = field.FieldType;
						obj = Activator.CreateInstance(fieldType);
					}
					foreach (HeaderFieldValuePair item in list)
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
							throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoUsernameOrPwdNull"));
						}
						throw new InvalidMetadataPropertyException(item.Field, methodInfo.Name, methodInfo.GetType(), ExceptionHelper.Instance);
					}
				}
			}
			list.Clear();
		}
		if (soapHeaderUserName != null && !flag)
		{
			throw new InvalidMetadataPropertyException("SoapHeaderUserNameMemberName", methodInfo.Name, methodInfo.GetType(), ExceptionHelper.Instance);
		}
		if (soapHeaderPasswordName != null && !flag2)
		{
			throw new InvalidMetadataPropertyException("SoapHeaderPasswordMemberName", methodInfo.Name, methodInfo.GetType(), ExceptionHelper.Instance);
		}
	}

	private MethodInfo GetMethodInfo(IMethodInstance methodInstance, object proxy)
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		MethodInfo methodInfo = null;
		string lobName = methodInstance.GetMethod().LobName;
		MemberInfo[] member = proxy.GetType().GetMember(lobName, BindingFlags.Instance | BindingFlags.Public);
		if (member != null && member.Length > 1)
		{
			IMethod method = methodInstance.GetMethod();
			IList<Type> list = new List<Type>();
			foreach (IParameter item in (IEnumerable<IParameter>)method.GetParameters())
			{
				if ((int)item.Direction != 4)
				{
					list.Add(item.TypeReflector.ResolveDotNetType(item.GetRootTypeDescriptor().TypeName, (ILobSystemStruct)(object)method.GetDataClass().GetLobSystem()));
				}
			}
			Type[] array = new Type[list.Count];
			list.CopyTo(array, 0);
			try
			{
				return proxy.GetType().GetMethod(lobName, BindingFlags.Instance | BindingFlags.Public, null, array, null);
			}
			catch (AmbiguousMatchException ex)
			{
				SendExecutionExceptionEvent(lobName, (HttpWebClientProtocol)proxy, ex);
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs1"), new object[1] { lobName }), (Exception)ex, (IMetadataObject)(object)methodInstance.GetMethod(), "Name", ExceptionHelper.Instance);
			}
		}
		if (member != null && member.Length == 1)
		{
			return member[0] as MethodInfo;
		}
		throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs1"), new object[1] { lobName }), (IMetadataObject)(object)methodInstance.GetMethod(), "Name", ExceptionHelper.Instance);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public virtual ProxyGenerationResult GenerateProxyAssembly(ILobSystemStruct lobSystemStruct, INamedPropertyDictionary lobSystemProperties)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected O, but got Unknown
		Type webServiceProxyType = WebServiceSystemPropertyParser.GetWebServiceProxyType(lobSystemProperties);
		if (webServiceProxyType != null)
		{
			ULS.SendTraceTag(1667315821u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Discovering user supplied Proxy assembly");
			ProxyGenerationResult val = new ProxyGenerationResult();
			val.Assembly = webServiceProxyType.Assembly;
			return val;
		}
		ULS.SendTraceTag(1667315822u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Generating Web Service Proxy Assembly in a parallel App Domain");
		AppDomainSetup setupInformation = AppDomain.CurrentDomain.SetupInformation;
		PermissionSet grantSet = new PermissionSet(PermissionState.Unrestricted);
		AppDomain appDomain = AppDomain.CreateDomain(((IMetadataStruct)lobSystemStruct).Name, new Evidence(new object[1]
		{
			new Zone(SecurityZone.MyComputer)
		}, new object[0]), setupInformation, grantSet);
		string username = null;
		string password = null;
		HttpAuthenticationMode httpAuthenticationMode = WebServiceSystemPropertyParser.GetHttpAuthenticationMode(lobSystemProperties, "WsdlFetchAuthenticationMode");
		if (httpAuthenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials) || httpAuthenticationMode.Equals(HttpAuthenticationMode.Credentials))
		{
			BdcSoapClientProtocolExtension.GetWsdlFetchSsoApplicationCredentials(lobSystemProperties, out username, out password);
		}
		object dynamicProxyGenerator = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			dynamicProxyGenerator = appDomain.CreateInstanceAndUnwrap(GetType().Assembly.FullName, "Microsoft.SharePoint.BusinessData.SystemSpecific.WebService.DynamicProxyGenerator", ignoreCase: false, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, null, null, null, null);
		});
		Uri uri = WebServiceSystemPropertyParser.GetUri(lobSystemProperties, "WsdlFetchUrl");
		string webServiceProxyNamespace = WebServiceSystemPropertyParser.GetWebServiceProxyNamespace(lobSystemProperties);
		string webServiceProxyProtocol = WebServiceSystemPropertyParser.GetWebServiceProxyProtocol(lobSystemProperties);
		WebProxy webProxy = WebServiceSystemPropertyParser.GetWebProxy(lobSystemProperties);
		object[] array = null;
		try
		{
			array = (object[])dynamicProxyGenerator.GetType().GetMethod("GenerateProxyAssemblyInfo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Invoke(dynamicProxyGenerator, new object[8] { uri, webServiceProxyNamespace, webServiceProxyProtocol, webProxy, null, httpAuthenticationMode, username, password });
		}
		catch (TargetInvocationException ex)
		{
			ULS.SendTraceTag(1667315823u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while generating proxy assembly in parallel AppDomain: ");
			Exception ex2 = ex;
			int num = 1;
			while (ex2 != null)
			{
				ULS.SendTraceTag(1667315824u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num + ": ");
				ULS.SendTraceTag(1667315825u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex2.ToString());
				ex2 = ex2.InnerException;
				num++;
			}
			throw ex.InnerException;
		}
		ProxyGenerationResult val2 = new ProxyGenerationResult();
		val2.CompiledBytes = (byte[])array[0];
		val2.SourceCode = (string)array[2];
		string proxyAssemblyLocation = (string)array[1];
		AppDomain.Unload(appDomain);
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			File.Delete(proxyAssemblyLocation);
		});
		ULS.SendTraceTag(1667315826u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Unloaded App Domain and deleted generated proxy assembly on filesystem");
		return val2;
	}

	public void ValidateLobSystemProperty(string name, ref object rawValue, string metadataObjectName, Type metadataObjectType)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (name.Equals("WsdlFetchAuthenticationMode"))
		{
			if (rawValue is HttpAuthenticationMode)
			{
				rawValue = rawValue.ToString();
			}
			if (!(rawValue is string text) || !Enum.IsDefined(typeof(HttpAuthenticationMode), text.Trim()))
			{
				throw new InvalidMetadataPropertyException(name, metadataObjectName, metadataObjectType, ExceptionHelper.Instance);
			}
		}
	}

	public void ValidateLobSystemInstanceProperty(string name, ref object rawValue, string metadataObjectName, Type metadataObjectType)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (name.Equals("WebServiceAuthenticationMode"))
		{
			if (rawValue is HttpAuthenticationMode)
			{
				rawValue = rawValue.ToString();
			}
			if (!(rawValue is string text) || !Enum.IsDefined(typeof(HttpAuthenticationMode), text.Trim()))
			{
				throw new InvalidMetadataPropertyException(name, metadataObjectName, metadataObjectType, ExceptionHelper.Instance);
			}
		}
	}

	internal override string GetLobServerName(ILobSystemInstance lobSystemInstance)
	{
		throw new NotImplementedException();
	}
}
