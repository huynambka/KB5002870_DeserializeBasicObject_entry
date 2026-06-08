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
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService
{
	// Token: 0x020037C5 RID: 14277
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal class WebServiceSystemUtility : AbstractSystemUtility, IAuthenticatedWork, ISystemProxyGenerator, ISystemPropertyValidator, IAdministrableSystem
	{
		// Token: 0x060210CC RID: 135372 RVA: 0x00B79C50 File Offset: 0x00B77E50
		static WebServiceSystemUtility()
		{
			WebServiceSystemUtility.exceptionReadingPerms.AddPermission(WebServiceSystemUtility.filePermission);
			WebServiceSystemUtility.exceptionReadingPerms.AddPermission(WebServiceSystemUtility.securityPermission);
		}

		// Token: 0x060210CD RID: 135373 RVA: 0x00B79CB0 File Offset: 0x00B77EB0
		public override void ExecuteStatic(IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance, object[] args, IExecutionContext context)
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
			if (!this.initialized)
			{
				this.Initialize(lobSystemInstance);
			}
			object obj = lobSystemInstance.CurrentConnection;
			bool flag = obj != null;
			if (!flag)
			{
				try
				{
					obj = this.connectionManager.GetConnection();
					ULS.SendTraceTag(1667315767U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Obtained connection from connection manager");
					goto IL_0101;
				}
				catch (Exception ex)
				{
					throw new CannotConnectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs0"), ex);
				}
			}
			if (!obj.GetType().IsSubclassOf(typeof(HttpWebClientProtocol)))
			{
				throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs3"), new object[]
				{
					obj.GetType().Name,
					typeof(HttpWebClientProtocol).Name
				}));
			}
			ULS.SendTraceTag(1667315768U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Reusing open connection");
			IL_0101:
			this.AddHeader(obj, methodInstance, lobSystemInstance);
			try
			{
				if (this.authenticationMode.Equals(HttpAuthenticationMode.RevertToSelf))
				{
					this.windowsAuthenticator.ExecuteAfterRevertToSelf(new object[] { obj, methodInstance, args });
				}
				else
				{
					this.Execute(new object[] { obj, methodInstance, args });
				}
			}
			finally
			{
				BdcSoapHttpClientProtocol bdcSoapHttpClientProtocol = obj as BdcSoapHttpClientProtocol;
				if (bdcSoapHttpClientProtocol != null)
				{
					foreach (SecureString secureString in bdcSoapHttpClientProtocol.BdcHttpCustomHeaderCollection.Values)
					{
						if (secureString != null)
						{
							secureString.Dispose();
						}
					}
					bdcSoapHttpClientProtocol.BdcHttpCustomHeaderCollection.Clear();
				}
				if (!flag)
				{
					this.connectionManager.CloseConnection(obj);
				}
			}
		}

		// Token: 0x1700A7B8 RID: 42936
		// (get) Token: 0x060210CE RID: 135374 RVA: 0x00B79EB4 File Offset: 0x00B780B4
		public override ITypeReflector DefaultTypeReflector
		{
			get
			{
				return WebServiceTypeReflector.Instance;
			}
		}

		// Token: 0x060210CF RID: 135375 RVA: 0x00B79EBC File Offset: 0x00B780BC
		public object Execute(object[] args)
		{
			HttpWebClientProtocol httpWebClientProtocol = args[0] as HttpWebClientProtocol;
			IMethodInstance methodInstance = args[1] as IMethodInstance;
			object[] array = args[2] as object[];
			IMethod method = methodInstance.GetMethod();
			string text = ((method.LobName != null) ? method.LobName : method.Name);
			MemberInfo[] member = httpWebClientProtocol.GetType().GetMember(text, BindingFlags.Instance | BindingFlags.Public);
			MethodInfo methodInfo = null;
			IList<Type> list = new List<Type>();
			object[] array2 = null;
			IList<object> list2 = new List<object>(array.Length);
			IParameterCollection parameters = methodInstance.GetMethod().GetParameters();
			int num = 0;
			foreach (IParameter parameter in parameters)
			{
				if (parameter.Direction != DirectionType.Return)
				{
					list2.Add(array[num]);
					if (member.Length > 1)
					{
						Type type = parameter.TypeReflector.ResolveDotNetType(parameter.GetRootTypeDescriptor().TypeName, parameter.GetMethod().GetDataClass().GetLobSystem());
						if (parameter.Direction == DirectionType.Out || parameter.Direction == DirectionType.InOut)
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
			if (member.Length > 1)
			{
				Type[] array3 = new Type[list.Count];
				list.CopyTo(array3, 0);
				try
				{
					methodInfo = httpWebClientProtocol.GetType().GetMethod(text, BindingFlags.Instance | BindingFlags.Public, null, array3, null);
					goto IL_01D8;
				}
				catch (AmbiguousMatchException ex)
				{
					this.SendExecutionExceptionEvent(methodInfo.Name, httpWebClientProtocol, ex);
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs1"), new object[] { text }), ex, methodInstance.GetMethod(), "Name", ExceptionHelper.Instance);
				}
			}
			if (member.Length == 1)
			{
				methodInfo = member[0] as MethodInfo;
			}
			else
			{
				methodInfo = null;
			}
			IL_01D8:
			if (methodInfo == null)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs2"), new object[] { text }), methodInstance.GetMethod(), "Name", ExceptionHelper.Instance);
			}
			bool flag = false;
			object obj2;
			try
			{
				ULS.SendTraceTag(1667315769U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Concat(new object[] { "Executing MethodInstance '", methodInstance.Id, "' representing Web Method '", text, "'" }));
				try
				{
					ULS.SendTraceTag(1667315809U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Signature: " + this.DumpSignature(methodInstance.GetMethod()));
					ULS.SendTraceTag(1667315810U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Values: ");
					string[] array4 = this.DumpParameters(methodInstance.GetMethod(), array2).Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
					foreach (string text2 in array4)
					{
						ULS.SendTraceTag(1667315811U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, text2);
					}
					WebServiceSystemUtility.webPermission.Assert();
					try
					{
						object obj = methodInfo.Invoke(httpWebClientProtocol, array2);
						int num2 = 0;
						foreach (IParameter parameter2 in parameters)
						{
							switch (parameter2.Direction)
							{
							case DirectionType.In:
							case DirectionType.Out:
							case DirectionType.InOut:
								array[(int)parameter2.OrdinalNumber] = array2[num2++];
								break;
							case DirectionType.Return:
								array[(int)parameter2.OrdinalNumber] = obj;
								break;
							}
						}
						obj2 = null;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				catch (TargetInvocationException ex2)
				{
					ULS.SendTraceTag(1667315812U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while executing WebMethod: ");
					Exception ex3 = ex2;
					int num3 = 1;
					while (ex3 != null)
					{
						ULS.SendTraceTag(1667315813U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num3 + ": ");
						WebServiceSystemUtility.exceptionReadingPerms.Assert();
						try
						{
							ULS.SendTraceTag(1667315814U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex3.ToString());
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
			catch (ArgumentException ex4)
			{
				if (flag)
				{
					throw;
				}
				this.SendExecutionExceptionEvent(methodInfo.Name, httpWebClientProtocol, ex4);
				StringBuilder stringBuilder = new StringBuilder(100);
				stringBuilder.AppendLine(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs4_Part1"));
				try
				{
					stringBuilder.Append(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs4_Part2"));
					foreach (ParameterInfo parameterInfo in methodInfo.GetParameters())
					{
						stringBuilder.Append(parameterInfo.ParameterType.FullName);
						stringBuilder.Append(", ");
					}
					stringBuilder.AppendLine();
					stringBuilder.Append(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs4_Part2"));
					stringBuilder.AppendLine(this.DumpSignature(methodInstance.GetMethod()));
					stringBuilder.AppendLine("");
					stringBuilder.AppendLine("");
					ULS.SendTraceTag(1668311865U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, stringBuilder.ToString());
				}
				catch (Exception ex5)
				{
					WebServiceSystemUtility.exceptionReadingPerms.Assert();
					try
					{
						ULS.SendTraceTag(1667315815U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex5.Message);
						ULS.SendTraceTag(1667315816U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex5.StackTrace);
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
				this.SendExecutionExceptionEvent(methodInfo.Name, httpWebClientProtocol, ex6);
				try
				{
					ULS.SendTraceTag(1667315817U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "WebServiceSystemUtility::ExecuteStatic " + ex6.ToString());
					ULS.SendTraceTag(1667315818U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Parameter Values used for execution: \n" + this.DumpParameters(methodInstance.GetMethod(), array2));
				}
				catch (Exception ex7)
				{
					ULS.SendTraceTag(1668312112U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex7.Message);
					ULS.SendTraceTag(1668312113U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex7.StackTrace);
				}
				throw;
			}
			return obj2;
		}

		// Token: 0x060210D0 RID: 135376 RVA: 0x00B7A610 File Offset: 0x00B78810
		protected virtual void Initialize(ILobSystemInstance lobSystemInstance)
		{
			INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
			this.windowsAuthenticator = new WindowsAuthenticator(this);
			this.connectionManager = ConnectionManagerFactory.Value.GetConnectionManager(lobSystemInstance);
			this.authenticationMode = WebServiceSystemPropertyParser.GetHttpAuthenticationMode(properties, "WebServiceAuthenticationMode");
			ULS.SendTraceTag(1667315819U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Initialized WebServiceSystemUtility for LobSystemInstance with Id '" + lobSystemInstance.Id + "'");
			ULS.SendTraceTag(1667315820U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web Service AuthN Mode: " + this.authenticationMode);
		}

		// Token: 0x060210D1 RID: 135377 RVA: 0x00B7A6A3 File Offset: 0x00B788A3
		private void SendExecutionExceptionEvent(string methodName, HttpWebClientProtocol webServiceProxy, Exception e)
		{
		}

		// Token: 0x060210D2 RID: 135378 RVA: 0x00B7A6A8 File Offset: 0x00B788A8
		private void AddHeader(object webServiceProxy, IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			string text6 = null;
			bool flag = false;
			bool flag2 = false;
			INamedPropertyDictionary properties = methodInstance.GetMethod().GetProperties();
			if (properties != null)
			{
				if (properties.ContainsKey("HttpHeaderUserName"))
				{
					text = properties["HttpHeaderUserName"] as string;
					flag = true;
				}
				if (properties.ContainsKey("HttpHeaderPassword"))
				{
					text2 = properties["HttpHeaderPassword"] as string;
					flag = true;
				}
				if (properties.ContainsKey("SoapHeaderUserNameMemberName") && properties.ContainsKey("SoapHeaderUserNameMemberFieldName"))
				{
					text3 = properties["SoapHeaderUserNameMemberName"] as string;
					text4 = properties["SoapHeaderUserNameMemberFieldName"] as string;
					flag2 = true;
				}
				if (properties.ContainsKey("SoapHeaderPasswordMemberName") && properties.ContainsKey("SoapHeaderPasswordMemberFieldName"))
				{
					text5 = properties["SoapHeaderPasswordMemberName"] as string;
					text6 = properties["SoapHeaderPasswordMemberFieldName"] as string;
					flag2 = true;
				}
			}
			if (flag || flag2)
			{
				SecureString secureString;
				SecureString secureString2;
				BdcSoapClientProtocolExtension.GetSecondarySsoApplicationCredentials(lobSystemInstance.GetProperties(), out secureString, out secureString2);
				if (flag)
				{
					WebServiceSystemUtility.SetHttpHeaders(webServiceProxy, text, secureString, text2, secureString2);
				}
				if (flag2)
				{
					this.SetSoapHeaders(methodInstance, webServiceProxy, text3, text4, secureString, text5, text6, secureString2);
				}
				if (!flag)
				{
					if (secureString != null)
					{
						secureString.Dispose();
					}
					if (secureString2 != null)
					{
						secureString2.Dispose();
					}
				}
			}
		}

		// Token: 0x060210D3 RID: 135379 RVA: 0x00B7A804 File Offset: 0x00B78A04
		private static void SetHttpHeaders(object webServiceProxy, string httpHeaderUserName, SecureString username, string httpHeaderPasswordName, SecureString password)
		{
			BdcSoapHttpClientProtocol bdcSoapHttpClientProtocol = webServiceProxy as BdcSoapHttpClientProtocol;
			if (bdcSoapHttpClientProtocol == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(httpHeaderUserName))
			{
				if (username == null)
				{
					throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoUsernameOrPwdNull"));
				}
				bdcSoapHttpClientProtocol.BdcHttpCustomHeaderCollection.Add(httpHeaderUserName, username);
			}
			if (!string.IsNullOrEmpty(httpHeaderPasswordName))
			{
				if (password == null)
				{
					throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoUsernameOrPwdNull"));
				}
				bdcSoapHttpClientProtocol.BdcHttpCustomHeaderCollection.Add(httpHeaderPasswordName, password);
			}
		}

		// Token: 0x060210D4 RID: 135380 RVA: 0x00B7A878 File Offset: 0x00B78A78
		private void SetSoapHeaders(IMethodInstance methodInstance, object proxy, string soapHeaderUserName, string soapHeaderUserNameFieldName, SecureString username, string soapHeaderPasswordName, string soapHeaderPasswordNameFieldName, SecureString password)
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
				throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoUsernameOrPwdNull"));
			}
			if (!string.IsNullOrEmpty(soapHeaderPasswordName) && !string.IsNullOrEmpty(soapHeaderPasswordNameFieldName) && password == null)
			{
				throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoUsernameOrPwdNull"));
			}
			MethodInfo methodInfo = this.GetMethodInfo(methodInstance, proxy);
			SoapHeaderAttribute[] array = methodInfo.GetCustomAttributes(typeof(SoapHeaderAttribute), true) as SoapHeaderAttribute[];
			if (array == null || array.Length == 0)
			{
				if (username != null)
				{
					throw new InvalidMetadataPropertyException("SoapHeaderUserNameMemberName", methodInfo.Name, methodInfo.GetType(), ExceptionHelper.Instance);
				}
				throw new InvalidMetadataPropertyException("SoapHeaderPasswordMemberName", methodInfo.Name, methodInfo.GetType(), ExceptionHelper.Instance);
			}
			else
			{
				bool flag = false;
				bool flag2 = false;
				List<WebServiceSystemUtility.HeaderFieldValuePair> list = new List<WebServiceSystemUtility.HeaderFieldValuePair>();
				foreach (SoapHeaderAttribute soapHeaderAttribute in array)
				{
					if (soapHeaderAttribute.MemberName != null)
					{
						if (soapHeaderUserName != null && string.CompareOrdinal(soapHeaderAttribute.MemberName, soapHeaderUserName) == 0 && !string.IsNullOrEmpty(soapHeaderUserNameFieldName))
						{
							list.Add(new WebServiceSystemUtility.HeaderFieldValuePair(soapHeaderUserNameFieldName, username));
							flag = true;
						}
						if (soapHeaderPasswordName != null && string.CompareOrdinal(soapHeaderAttribute.MemberName, soapHeaderPasswordName) == 0 && !string.IsNullOrEmpty(soapHeaderPasswordNameFieldName))
						{
							list.Add(new WebServiceSystemUtility.HeaderFieldValuePair(soapHeaderPasswordNameFieldName, password));
							flag2 = true;
						}
						if (list.Count > 0)
						{
							FieldInfo field = proxy.GetType().GetField(soapHeaderAttribute.MemberName);
							if (field != null)
							{
								object obj = field.GetValue(proxy);
								if (obj == null)
								{
									Type fieldType = field.FieldType;
									obj = Activator.CreateInstance(fieldType);
								}
								using (List<WebServiceSystemUtility.HeaderFieldValuePair>.Enumerator enumerator = list.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										WebServiceSystemUtility.HeaderFieldValuePair headerFieldValuePair = enumerator.Current;
										FieldInfo field2 = obj.GetType().GetField(headerFieldValuePair.Field);
										if (!(field2 != null) || !(field2.FieldType == typeof(string)))
										{
											throw new InvalidMetadataPropertyException(headerFieldValuePair.Field, methodInfo.Name, methodInfo.GetType(), ExceptionHelper.Instance);
										}
										string text = null;
										IntPtr intPtr = IntPtr.Zero;
										try
										{
											intPtr = Marshal.SecureStringToBSTR(headerFieldValuePair.Value);
											text = Marshal.PtrToStringBSTR(intPtr);
										}
										finally
										{
											Marshal.FreeBSTR(intPtr);
										}
										if (text == null)
										{
											throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoUsernameOrPwdNull"));
										}
										field2.SetValue(obj, text);
										field.SetValue(proxy, obj);
									}
									goto IL_02A9;
								}
							}
							throw new InvalidMetadataPropertyException(soapHeaderAttribute.MemberName, methodInfo.Name, methodInfo.GetType(), ExceptionHelper.Instance);
						}
					}
					IL_02A9:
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
				return;
			}
		}

		// Token: 0x060210D5 RID: 135381 RVA: 0x00B7ABA8 File Offset: 0x00B78DA8
		private MethodInfo GetMethodInfo(IMethodInstance methodInstance, object proxy)
		{
			MethodInfo methodInfo = null;
			string lobName = methodInstance.GetMethod().LobName;
			MemberInfo[] member = proxy.GetType().GetMember(lobName, BindingFlags.Instance | BindingFlags.Public);
			if (member != null && member.Length > 1)
			{
				IMethod method = methodInstance.GetMethod();
				IList<Type> list = new List<Type>();
				foreach (IParameter parameter in method.GetParameters())
				{
					if (parameter.Direction != DirectionType.Return)
					{
						list.Add(parameter.TypeReflector.ResolveDotNetType(parameter.GetRootTypeDescriptor().TypeName, method.GetDataClass().GetLobSystem()));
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
					this.SendExecutionExceptionEvent(lobName, (HttpWebClientProtocol)proxy, ex);
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs1"), new object[] { lobName }), ex, methodInstance.GetMethod(), "Name", ExceptionHelper.Instance);
				}
			}
			if (member == null || member.Length != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs1"), new object[] { lobName }), methodInstance.GetMethod(), "Name", ExceptionHelper.Instance);
			}
			methodInfo = member[0] as MethodInfo;
			return methodInfo;
		}

		// Token: 0x060210D6 RID: 135382 RVA: 0x00B7AD9C File Offset: 0x00B78F9C
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		public virtual ProxyGenerationResult GenerateProxyAssembly(ILobSystemStruct lobSystemStruct, INamedPropertyDictionary lobSystemProperties)
		{
			Type webServiceProxyType = WebServiceSystemPropertyParser.GetWebServiceProxyType(lobSystemProperties);
			if (webServiceProxyType != null)
			{
				ULS.SendTraceTag(1667315821U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Discovering user supplied Proxy assembly");
				return new ProxyGenerationResult
				{
					Assembly = webServiceProxyType.Assembly
				};
			}
			ULS.SendTraceTag(1667315822U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Generating Web Service Proxy Assembly in a parallel App Domain");
			AppDomainSetup setupInformation = AppDomain.CurrentDomain.SetupInformation;
			PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
			AppDomain appDomain = AppDomain.CreateDomain(lobSystemStruct.Name, new Evidence(new object[]
			{
				new Zone(SecurityZone.MyComputer)
			}, new object[0]), setupInformation, permissionSet, new StrongName[0]);
			string text = null;
			string text2 = null;
			HttpAuthenticationMode httpAuthenticationMode = WebServiceSystemPropertyParser.GetHttpAuthenticationMode(lobSystemProperties, "WsdlFetchAuthenticationMode");
			if (httpAuthenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials) || httpAuthenticationMode.Equals(HttpAuthenticationMode.Credentials))
			{
				BdcSoapClientProtocolExtension.GetWsdlFetchSsoApplicationCredentials(lobSystemProperties, out text, out text2);
			}
			object dynamicProxyGenerator = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				dynamicProxyGenerator = appDomain.CreateInstanceAndUnwrap(this.GetType().Assembly.FullName, "Microsoft.SharePoint.BusinessData.SystemSpecific.WebService.DynamicProxyGenerator", false, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, null, null, null, null);
			});
			Uri uri = WebServiceSystemPropertyParser.GetUri(lobSystemProperties, "WsdlFetchUrl");
			string webServiceProxyNamespace = WebServiceSystemPropertyParser.GetWebServiceProxyNamespace(lobSystemProperties);
			string webServiceProxyProtocol = WebServiceSystemPropertyParser.GetWebServiceProxyProtocol(lobSystemProperties);
			WebProxy webProxy = WebServiceSystemPropertyParser.GetWebProxy(lobSystemProperties);
			object[] array = null;
			try
			{
				array = (object[])dynamicProxyGenerator.GetType().GetMethod("GenerateProxyAssemblyInfo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Invoke(dynamicProxyGenerator, new object[] { uri, webServiceProxyNamespace, webServiceProxyProtocol, webProxy, null, httpAuthenticationMode, text, text2 });
			}
			catch (TargetInvocationException ex)
			{
				ULS.SendTraceTag(1667315823U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while generating proxy assembly in parallel AppDomain: ");
				Exception ex2 = ex;
				int num = 1;
				while (ex2 != null)
				{
					ULS.SendTraceTag(1667315824U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num + ": ");
					ULS.SendTraceTag(1667315825U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex2.ToString());
					ex2 = ex2.InnerException;
					num++;
				}
				throw ex.InnerException;
			}
			ProxyGenerationResult proxyGenerationResult = new ProxyGenerationResult();
			proxyGenerationResult.CompiledBytes = (byte[])array[0];
			proxyGenerationResult.SourceCode = (string)array[2];
			string proxyAssemblyLocation = (string)array[1];
			AppDomain.Unload(appDomain);
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				File.Delete(proxyAssemblyLocation);
			});
			ULS.SendTraceTag(1667315826U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Unloaded App Domain and deleted generated proxy assembly on filesystem");
			return proxyGenerationResult;
		}

		// Token: 0x060210D7 RID: 135383 RVA: 0x00B7B038 File Offset: 0x00B79238
		public void ValidateLobSystemProperty(string name, ref object rawValue, string metadataObjectName, Type metadataObjectType)
		{
			if (name.Equals("WsdlFetchAuthenticationMode"))
			{
				if (rawValue is HttpAuthenticationMode)
				{
					rawValue = rawValue.ToString();
				}
				string text = rawValue as string;
				if (text == null || !Enum.IsDefined(typeof(HttpAuthenticationMode), text.Trim()))
				{
					throw new InvalidMetadataPropertyException(name, metadataObjectName, metadataObjectType, ExceptionHelper.Instance);
				}
			}
		}

		// Token: 0x060210D8 RID: 135384 RVA: 0x00B7B098 File Offset: 0x00B79298
		public void ValidateLobSystemInstanceProperty(string name, ref object rawValue, string metadataObjectName, Type metadataObjectType)
		{
			if (name.Equals("WebServiceAuthenticationMode"))
			{
				if (rawValue is HttpAuthenticationMode)
				{
					rawValue = rawValue.ToString();
				}
				string text = rawValue as string;
				if (text == null || !Enum.IsDefined(typeof(HttpAuthenticationMode), text.Trim()))
				{
					throw new InvalidMetadataPropertyException(name, metadataObjectName, metadataObjectType, ExceptionHelper.Instance);
				}
			}
		}

		// Token: 0x1700A7B9 RID: 42937
		// (get) Token: 0x060210D9 RID: 135385 RVA: 0x00B7B0F8 File Offset: 0x00B792F8
		public IList<AdministrableProperty> AdministrableLobSystemProperties
		{
			get
			{
				return new List<AdministrableProperty>
				{
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_WsdlUrl"), "", typeof(Uri), "WsdlFetchUrl", typeof(string), true),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_WsdlAuthenticationMode"), "", typeof(HttpAuthenticationMode), "WsdlFetchAuthenticationMode", typeof(string), true),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_WsdlSsoApplicationId"), "", typeof(string), "WsdlFetchSsoApplicationId", typeof(string), false)
				};
			}
		}

		// Token: 0x1700A7BA RID: 42938
		// (get) Token: 0x060210DA RID: 135386 RVA: 0x00B7B1B8 File Offset: 0x00B793B8
		public IList<AdministrableProperty> AdministrableLobSystemInstanceProperties
		{
			get
			{
				return new List<AdministrableProperty>
				{
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_AuthenticationMode"), "", typeof(HttpAuthenticationMode), "WebServiceAuthenticationMode", typeof(string), true),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_WebServiceUrl"), "", typeof(Uri), "WebServiceUrlOverride", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_ProxyTimeout"), "", typeof(int), "WebServiceProxyTimeout", typeof(int), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_SsoApplicationId"), "", typeof(string), "WebServiceSsoApplicationId", typeof(string), false)
				};
			}
		}

		// Token: 0x060210DB RID: 135387 RVA: 0x00B7B2B0 File Offset: 0x00B794B0
		internal override string GetLobServerName(ILobSystemInstance lobSystemInstance)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0401AC91 RID: 109713
		private static WebPermission webPermission = new WebPermission(PermissionState.Unrestricted);

		// Token: 0x0401AC92 RID: 109714
		private static SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.ControlPrincipal);

		// Token: 0x0401AC93 RID: 109715
		private static FileIOPermission filePermission = new FileIOPermission(PermissionState.Unrestricted);

		// Token: 0x0401AC94 RID: 109716
		private static PermissionSet exceptionReadingPerms = new PermissionSet(PermissionState.None);

		// Token: 0x0401AC95 RID: 109717
		private WindowsAuthenticator windowsAuthenticator;

		// Token: 0x0401AC96 RID: 109718
		private HttpAuthenticationMode authenticationMode;

		// Token: 0x0401AC97 RID: 109719
		private IConnectionManager connectionManager;

		// Token: 0x0401AC98 RID: 109720
		private bool initialized;

		// Token: 0x020037C6 RID: 14278
		private class HeaderFieldValuePair
		{
			// Token: 0x060210DC RID: 135388 RVA: 0x00B7B2B7 File Offset: 0x00B794B7
			public HeaderFieldValuePair(string field, SecureString value)
			{
				this.field = field;
				this.value = value;
			}

			// Token: 0x1700A7BB RID: 42939
			// (get) Token: 0x060210DD RID: 135389 RVA: 0x00B7B2CD File Offset: 0x00B794CD
			public string Field
			{
				get
				{
					return this.field;
				}
			}

			// Token: 0x1700A7BC RID: 42940
			// (get) Token: 0x060210DE RID: 135390 RVA: 0x00B7B2D5 File Offset: 0x00B794D5
			public SecureString Value
			{
				get
				{
					return this.value;
				}
			}

			// Token: 0x0401AC99 RID: 109721
			private string field;

			// Token: 0x0401AC9A RID: 109722
			private SecureString value;
		}
	}
}
