using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security;
using System.Security.Authentication;
using System.Security.Permissions;
using System.Security.Policy;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Security;
using System.Text;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037B9 RID: 14265
	internal class WcfSystemUtility : AbstractSystemUtility, IAuthenticatedWork, ISystemProxyGenerator, IAdministrableSystem
	{
		// Token: 0x1700A7A7 RID: 42919
		// (get) Token: 0x06021063 RID: 135267 RVA: 0x00B75ECC File Offset: 0x00B740CC
		public override ITypeReflector DefaultTypeReflector
		{
			get
			{
				return WebServiceTypeReflector.Instance;
			}
		}

		// Token: 0x06021064 RID: 135268 RVA: 0x00B75ED4 File Offset: 0x00B740D4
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
			AbstractConnectionManager abstractConnectionManager = null;
			WcfAuthenticationMode wcfAuthenticationMode;
			this.Initialize(lobSystemInstance, out abstractConnectionManager, out wcfAuthenticationMode);
			object obj = lobSystemInstance.CurrentConnection;
			bool flag = obj != null;
			if (!flag)
			{
				try
				{
					obj = abstractConnectionManager.GetConnection();
					goto IL_00E4;
				}
				catch (Microsoft.BusinessData.Runtime.AuthenticationException ex)
				{
					ULS.SendTraceTag(1714843760U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
					throw;
				}
				catch (SecureStoreTargetApplicationNotFoundException ex2)
				{
					ULS.SendTraceTag(2451587U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex2.ToString());
					throw new CannotConnectException(ex2.Message, ex2);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(1630893178U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex3.ToString());
					throw new CannotConnectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs0"), ex3);
				}
			}
			ULS.SendTraceTag(1630893360U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reusing open connection");
			IL_00E4:
			WindowsAuthenticator windowsAuthenticator = new WindowsAuthenticator(this);
			WcfConnectionManager wcfConnectionManager = abstractConnectionManager as WcfConnectionManager;
			bool shouldDisableIntranetConnections = wcfConnectionManager.ShouldDisableIntranetConnections;
			if (shouldDisableIntranetConnections)
			{
				wcfConnectionManager.DisallowEndpointRedirect();
			}
			try
			{
				if (wcfAuthenticationMode.Equals(WcfAuthenticationMode.RevertToSelf))
				{
					ULS.SendTraceTag(1630893361U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Executing under revert to self context");
					windowsAuthenticator.ExecuteAfterRevertToSelf(new object[] { obj, methodInstance, lobSystemInstance, args });
				}
				else
				{
					ULS.SendTraceTag(1630893362U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Executing under normal context");
					this.Execute(new object[] { obj, methodInstance, lobSystemInstance, args });
				}
			}
			catch (FormatException ex4)
			{
				ULS.SendTraceTag(1668952168U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", new object[] { ex4 });
				abstractConnectionManager.RaiseAuthenticationException(ex4);
			}
			catch (global::System.Security.Authentication.AuthenticationException ex5)
			{
				ULS.SendTraceTag(1668952169U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", new object[] { ex5 });
				abstractConnectionManager.RaiseAuthenticationException(ex5);
			}
			catch (MessageSecurityException ex6)
			{
				ULS.SendTraceTag(1668952170U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Authentication Exception from WCF Service : {0}", new object[] { ex6 });
				abstractConnectionManager.RaiseAuthenticationException(ex6);
			}
			catch (SecurityNegotiationException ex7)
			{
				ULS.SendTraceTag(1702113387U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SecurityNegotiationException Exception from WCF Service : {0}. This happens if the model is set to use WindowsCredentials and the user has wrong credentials in the secure store.", new object[] { ex7 });
				abstractConnectionManager.RaiseAuthenticationException(ex7);
			}
			finally
			{
				if (shouldDisableIntranetConnections)
				{
					wcfConnectionManager.AllowEndpointRedirect();
				}
				if (!flag)
				{
					abstractConnectionManager.CloseConnection(obj);
				}
			}
		}

		// Token: 0x06021065 RID: 135269 RVA: 0x00B76224 File Offset: 0x00B74424
		public object Execute(object[] args)
		{
			object obj = args[0];
			IMethodInstance methodInstance = (IMethodInstance)args[1];
			ILobSystemInstance lobSystemInstance = args[2] as ILobSystemInstance;
			object[] array = (object[])args[3];
			IMethod method = methodInstance.GetMethod();
			string text = method.LobName ?? method.Name;
			MemberInfo[] member = obj.GetType().GetMember(text, BindingFlags.Instance | BindingFlags.Public);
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
					Type type2 = obj.GetType();
					methodInfo = type2.GetMethod(text, BindingFlags.Instance | BindingFlags.Public, null, array3, null);
					goto IL_023A;
				}
				catch (AmbiguousMatchException ex)
				{
					ULS.SendTraceTag(1630893363U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex.ToString());
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs1"), new object[] { text }), ex, methodInstance.GetMethod(), "Name", ExceptionHelper.Instance);
				}
			}
			if (member.Length != 1)
			{
				ULS.SendTraceTag(1630893364U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Could not find matching method");
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceSystemUtility_cs2"), new object[] { text }), methodInstance.GetMethod(), "Name", ExceptionHelper.Instance);
			}
			methodInfo = member[0] as MethodInfo;
			IL_023A:
			ICommunicationObject communicationObject = obj as ICommunicationObject;
			bool flag = false;
			object obj3;
			try
			{
				ULS.SendTraceTag(1630893365U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Concat(new object[] { "Executing MethodInstance '", methodInstance.Id, "' representing Web Method '", text, "'" }));
				try
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium))
					{
						ULS.SendTraceTag(1630893366U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Signature: " + this.DumpSignature(methodInstance.GetMethod()));
						ULS.SendTraceTag(1630893367U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Values: ");
						string[] array4 = this.DumpParameters(methodInstance.GetMethod(), array2).Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
						foreach (string text2 in array4)
						{
							ULS.SendTraceTag(1630893368U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, text2);
						}
					}
					WcfSystemUtility.webPermission.Assert();
					try
					{
						object obj2 = null;
						IClientChannel clientChannel = WcfSystemUtility.RetreiveClientChannel(obj);
						using (new OperationContextScope(clientChannel))
						{
							using (HttpHeaderBehavior httpHeaderBehavior = new HttpHeaderBehavior(WcfSystemUtility.RetreiveServiceEndpointBinding(obj), methodInstance, lobSystemInstance))
							{
								HttpRequestMessageProperty httpRequestMessageProperty = new HttpRequestMessageProperty();
								httpHeaderBehavior.AddHeaders(httpRequestMessageProperty.Headers);
								OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = httpRequestMessageProperty;
								obj2 = methodInfo.Invoke(obj, array2);
							}
						}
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
								array[(int)parameter2.OrdinalNumber] = obj2;
								break;
							}
						}
						obj3 = null;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				catch (TargetInvocationException ex2)
				{
					ULS.SendTraceTag(1630893369U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Error while executing Wcf Method: ");
					Exception ex3 = ex2;
					int num3 = 1;
					while (ex3 != null)
					{
						ULS.SendTraceTag(1630893409U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Inner exception " + num3 + ": ");
						ULS.SendTraceTag(1630893410U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, ex3.ToString());
						ex3 = ex3.InnerException;
						num3++;
					}
					if (ex2.InnerException != null && ex2.InnerException is ArgumentException)
					{
						flag = true;
					}
					WcfSystemUtility.RaiseRetriableExceptionForQualifyingErrors(ex2.InnerException);
					throw ex2.InnerException;
				}
			}
			catch (ArgumentException ex4)
			{
				if (flag)
				{
					throw;
				}
				StringBuilder stringBuilder = new StringBuilder(100);
				stringBuilder.AppendLine(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemUtility_cs1_Part1"));
				try
				{
					stringBuilder.Append(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemUtility_cs1_Part2"));
					foreach (ParameterInfo parameterInfo in methodInfo.GetParameters())
					{
						stringBuilder.Append(parameterInfo.ParameterType.FullName);
						stringBuilder.Append(", ");
					}
					stringBuilder.AppendLine();
					stringBuilder.Append(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfSystemUtility_cs1_Part3"));
					stringBuilder.AppendLine(this.DumpSignature(methodInstance.GetMethod()));
					stringBuilder.AppendLine("");
					stringBuilder.AppendLine("");
				}
				catch (Exception ex5)
				{
					ULS.SendTraceTag(1630893411U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex5.Message);
					ULS.SendTraceTag(1630893412U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex5.StackTrace);
				}
				throw new RuntimeException(stringBuilder.ToString(), ex4);
			}
			catch (CommunicationObjectFaultedException ex6)
			{
				ULS.SendTraceTag(1630893414U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Fault exception executing : {0}", new object[] { ex6 });
				communicationObject.Abort();
				throw;
			}
			catch (ProtocolException ex7)
			{
				ULS.SendTraceTag(1731227959U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Fault exception executing : {0}", new object[] { ex7 });
				WcfSystemUtility.RaiseRetriableExceptionForQualifyingErrors(ex7.InnerException);
				throw;
			}
			catch (CommunicationException ex8)
			{
				ULS.SendTraceTag(1714843761U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "CommunicationException exception executing : {0}", new object[] { ex8 });
				communicationObject.Abort();
				QuotaExceededException ex9 = ex8.InnerException as QuotaExceededException;
				if (ex9 != null && this.loadController.IsThrottleRuleEnabled(ThrottleScope.Wcf, ThrottleType.Size))
				{
					string text3 = (SPGlobal.IsSPO ? Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingWcfResponseForSPO") : Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingWcfResponse"));
					throw new ExceededLimitException(string.Format(CultureInfo.InvariantCulture, text3, new object[] { this.loadController.GetThrottleRuleDefault(ThrottleScope.Wcf, ThrottleType.Size) }), ex9);
				}
				FaultException ex10 = ex8 as FaultException;
				if (ex10 != null)
				{
					throw new RuntimeException(ex10.Message, ex10);
				}
				throw;
			}
			catch (TimeoutException ex11)
			{
				ULS.SendTraceTag(1630893413U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Timeout exception executing : {0}", new object[] { ex11 });
				communicationObject.Abort();
				if (this.loadController.IsThrottleRuleEnabled(ThrottleScope.Wcf, ThrottleType.Timeout))
				{
					throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingTimeout"), new object[] { this.loadController.GetThrottleRuleDefault(ThrottleScope.Wcf, ThrottleType.Timeout) }), ex11);
				}
				throw;
			}
			catch (Exception ex12)
			{
				ULS.SendTraceTag(1630893415U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "WcfSystemUtility::ExecuteStatic {0}", new object[] { ex12.ToString() });
				ULS.SendTraceTag(1630893416U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Parameter Values used for execution: \n {0}", new object[] { this.DumpParameters(methodInstance.GetMethod(), array2) });
				throw;
			}
			return obj3;
		}

		// Token: 0x06021066 RID: 135270 RVA: 0x00B76B94 File Offset: 0x00B74D94
		protected virtual void Initialize(ILobSystemInstance lobSystemInstance, out AbstractConnectionManager connectionManager, out WcfAuthenticationMode authenticationMode)
		{
			INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
			connectionManager = ConnectionManagerFactory.Value.GetConnectionManager(lobSystemInstance) as AbstractConnectionManager;
			authenticationMode = WcfSystemPropertyParser.GetWcfAuthenticationMode(properties, "WcfAuthenticationMode");
			if (!this.initialized)
			{
				this.loadController = LoadController.GetLoadController(lobSystemInstance) as LoadController;
				this.initialized = true;
			}
			ULS.SendTraceTag(1630893423U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Initialized WcfSystemUtility for LobSystemInstance with Id '{0}'.", new object[] { lobSystemInstance.Id });
			ULS.SendTraceTag(1630893424U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Wcf Service AuthN Mode: {0} ", new object[] { authenticationMode });
		}

		// Token: 0x06021067 RID: 135271 RVA: 0x00B76E0C File Offset: 0x00B7500C
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		public virtual ProxyGenerationResult GenerateProxyAssembly(ILobSystemStruct lobSystemStruct, INamedPropertyDictionary lobSystemProperties)
		{
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			Type wcfClientBaseType = WcfSystemPropertyParser.GetWcfClientBaseType(lobSystemProperties);
			if (wcfClientBaseType != null)
			{
				ULS.SendTraceTag(1630893417U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Discovering user supplied Proxy assembly");
				return new ProxyGenerationResult
				{
					Assembly = wcfClientBaseType.Assembly
				};
			}
			ULS.SendTraceTag(1630893418U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Generating WCF Proxy Assembly in a parallel App Domain");
			int maxMetadataSize = WcfSystemUtility.GetMaxMetadataSize();
			ULS.SendTraceTag(2230466U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "MetadataSize is {0}", new object[] { maxMetadataSize });
			AppDomainSetup setupInformation = AppDomain.CurrentDomain.SetupInformation;
			PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
			Evidence evidence = new Evidence(new object[]
			{
				new Zone(SecurityZone.MyComputer)
			}, new object[0]);
			AppDomain appDomain = AppDomain.CreateDomain(lobSystemStruct.Name, evidence, setupInformation, permissionSet, new StrongName[0]);
			string text = null;
			string text2 = null;
			WcfAuthenticationMode wcfAuthenticationMode = WcfSystemPropertyParser.GetWcfAuthenticationMode(lobSystemProperties, "WsdlFetchAuthenticationMode");
			if (wcfAuthenticationMode.Equals(WcfAuthenticationMode.WindowsCredentials) || wcfAuthenticationMode.Equals(WcfAuthenticationMode.Credentials) || wcfAuthenticationMode.Equals(WcfAuthenticationMode.DigestCredentials))
			{
				ILobSystem lobSystem = lobSystemStruct as ILobSystem;
				string text3 = null;
				if (lobSystem != null && BdcClientUtil.IsAppScopedRequestContext(lobSystem.Catalog, out text3))
				{
					throw new UnauthorizedAccessException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_CredentialsAccessDenied"), new object[]
					{
						text3,
						"WsdlFetchAuthenticationMode",
						WcfAuthenticationMode.PassThrough
					}));
				}
				BdcSoapClientProtocolExtension.GetWsdlFetchSsoApplicationCredentials(lobSystemProperties, out text, out text2);
			}
			object wcfProxyGenerator = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				wcfProxyGenerator = appDomain.CreateInstanceAndUnwrap(this.GetType().Assembly.FullName, "Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf.WcfProxyGenerator", false, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, null, null, null, null);
			});
			Uri[] uris = WcfSystemPropertyParser.GetUris(lobSystemProperties, "WcfMexDocumentUrl");
			bool flag = false;
			string wcfProxyNamespace = WcfSystemPropertyParser.GetWcfProxyNamespace(lobSystemProperties);
			Uri webProxyUri = WcfSystemPropertyParser.GetWebProxyUri(lobSystemProperties, "WebProxyServerConfiguration", out flag);
			MetadataDiscoveryMode metadataDiscoveryMode = WcfSystemPropertyParser.GetMetadataDiscoveryMode(lobSystemProperties, "WcfMexDiscoMode");
			WcfSerializerMode wcfSerializerMode = WcfSystemPropertyParser.GetWcfSerializerMode(lobSystemProperties);
			bool flag2 = WcfSystemPropertyParser.IsIgnoreCertificateErrors(lobSystemProperties);
			bool boolean = WcfSystemPropertyParser.GetBoolean(lobSystemProperties, "ReferenceKnownTypes", false);
			object[] array = null;
			try
			{
				Type type = wcfProxyGenerator.GetType();
				MethodInfo method = type.GetMethod("GenerateProxyAssemblyInfo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				object[] array2 = new object[]
				{
					uris, metadataDiscoveryMode, wcfProxyNamespace, webProxyUri, wcfAuthenticationMode, wcfSerializerMode, boolean, flag2, text, text2,
					maxMetadataSize
				};
				array = (object[])method.Invoke(wcfProxyGenerator, array2);
			}
			catch (TargetInvocationException ex)
			{
				ULS.SendTraceTag(1630893419U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Error while generating proxy assembly in parallel AppDomain: ");
				Exception ex2 = ex;
				int num = 1;
				while (ex2 != null)
				{
					ULS.SendTraceTag(1630893420U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Inner exception " + num + ": ");
					ULS.SendTraceTag(1630893421U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, ex2.ToString());
					ex2 = ex2.InnerException;
					num++;
				}
				if (!(ex.InnerException is WebException) && !(ex.InnerException is MessageSecurityException))
				{
					throw ex.InnerException;
				}
				if (!wcfAuthenticationMode.Equals(WcfAuthenticationMode.WindowsCredentials) && !wcfAuthenticationMode.Equals(WcfAuthenticationMode.Credentials))
				{
					throw ex.InnerException;
				}
				ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(lobSystemProperties, "WsdlFetchSsoProviderImplementation");
				string ssoApplicationId = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemProperties, "WsdlFetchSsoApplicationId");
				AbstractConnectionManager.RaiseAuthenticationException(ex.InnerException, ssoProvider, ssoApplicationId);
			}
			byte[] array3 = (byte[])array[0];
			string text4 = (string)array[1];
			ThreadPool.QueueUserWorkItem(delegate(object o)
			{
				object[] array4 = o as object[];
				AppDomain appDomain2 = array4[0] as AppDomain;
				string assemblyLocation = array4[1] as string;
				for (int i = 0; i < 5; i++)
				{
					try
					{
						AppDomain.Unload(appDomain2);
						ULS.SendTraceTag(8765456U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Unloaded appDomain in loop {0}.", new object[] { i });
						break;
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(8765457U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot unload appDomain in loop {0}: {1}", new object[] { i, ex3 });
						Thread.Sleep(2000);
					}
				}
				for (int j = 0; j < 5; j++)
				{
					try
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							File.Delete(assemblyLocation);
						});
						break;
					}
					catch (IOException ex4)
					{
						ULS.SendTraceTag(1976078U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to delete the generated proxy assembly on filesystem. Ignoring error and proceeding. Exception: " + ex4.ToString());
					}
					catch (Exception ex5)
					{
						ULS.SendTraceTag(8765458U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot delete file {0}; Exception: ", new object[] { assemblyLocation, ex5 });
					}
					Thread.Sleep(2000);
				}
			}, new object[] { appDomain, text4 });
			ULS.SendTraceTag(1630893422U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Scheduled Unloading App Domain and deleting(trying) generated proxy assembly on filesystem in another thread");
			return new ProxyGenerationResult
			{
				CompiledBytes = array3,
				SourceCode = (string)array[2]
			};
		}

		// Token: 0x06021068 RID: 135272 RVA: 0x00B7726C File Offset: 0x00B7546C
		internal static int GetMaxMetadataSize()
		{
			int num = 0;
			if (SPServiceContext.Current != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
				if (!settings.TryGetAdminProperty("MaxMetadataSize", out num))
				{
					string text = (string)SPFarm.Local.Properties[ThrottleType.MetadataSize.ToString()];
					if (!string.IsNullOrEmpty(text) && !int.TryParse(text, out num))
					{
						num = int.MaxValue;
					}
				}
			}
			return num;
		}

		// Token: 0x06021069 RID: 135273 RVA: 0x00B772DC File Offset: 0x00B754DC
		private static IClientChannel RetreiveClientChannel(object clientBase)
		{
			Type type = clientBase.GetType();
			PropertyInfo property = type.GetProperty("InnerChannel");
			return property.GetValue(clientBase, null) as IClientChannel;
		}

		// Token: 0x0602106A RID: 135274 RVA: 0x00B7730C File Offset: 0x00B7550C
		private static Binding RetreiveServiceEndpointBinding(object clientBase)
		{
			Type type = clientBase.GetType();
			PropertyInfo property = type.GetProperty("Endpoint");
			ServiceEndpoint serviceEndpoint = property.GetValue(clientBase, null) as ServiceEndpoint;
			return serviceEndpoint.Binding;
		}

		// Token: 0x0602106B RID: 135275 RVA: 0x00B77340 File Offset: 0x00B75540
		internal static void RaiseRetriableExceptionForQualifyingErrors(Exception exception)
		{
			WebException ex = exception as WebException;
			if (ex != null)
			{
				HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
				if (httpWebResponse != null && (httpWebResponse.StatusCode == HttpStatusCode.RequestTimeout || httpWebResponse.StatusCode == HttpStatusCode.GatewayTimeout))
				{
					throw new RuntimeException(ex.Message, ex)
					{
						IsRetriable = true
					};
				}
			}
			FaultException ex2 = exception as FaultException;
			if (ex2 != null && ex2.Code != null && ex2.Code.SubCode != null && ex2.Code.SubCode.Name.Equals("RetriableFault", StringComparison.OrdinalIgnoreCase))
			{
				throw new RuntimeException(ex2.Message, ex2)
				{
					IsRetriable = true
				};
			}
		}

		// Token: 0x0602106C RID: 135276 RVA: 0x00B773EC File Offset: 0x00B755EC
		internal override string GetLobServerName(ILobSystemInstance lobSystemInstance)
		{
			string text = null;
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			try
			{
				Uri uri = new Uri((string)lobSystemInstance.GetProperties()["WcfEndpointAddress"]);
				text = uri.Host;
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(843907U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Invalid LobsystemInstance name. The exception message is {0}", new object[] { ex.Message });
				throw;
			}
			return text;
		}

		// Token: 0x1700A7A8 RID: 42920
		// (get) Token: 0x0602106D RID: 135277 RVA: 0x00B77468 File Offset: 0x00B75668
		public IList<AdministrableProperty> AdministrableLobSystemProperties
		{
			get
			{
				return new List<AdministrableProperty>
				{
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Wcf_MexUrl"), "", typeof(Uri), "WcfMexDocumentUrl", typeof(string), true),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Wcf_MexDiscoveryMode"), "", typeof(MetadataDiscoveryMode), "WcfMexDiscoMode", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_WsdlAuthenticationMode"), "", typeof(WcfAuthenticationMode), "WsdlFetchAuthenticationMode", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_WebService_WsdlSsoApplicationId"), "", typeof(string), "WsdlFetchSsoApplicationId", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Wcf_SsoImplementation"), "", typeof(string), "WsdlFetchSsoProviderImplementation", typeof(string), false)
				};
			}
		}

		// Token: 0x1700A7A9 RID: 42921
		// (get) Token: 0x0602106E RID: 135278 RVA: 0x00B7759C File Offset: 0x00B7579C
		public IList<AdministrableProperty> AdministrableLobSystemInstanceProperties
		{
			get
			{
				return new List<AdministrableProperty>
				{
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Wcf_AuthenticationMode"), "", typeof(WcfAuthenticationMode), "WcfAuthenticationMode", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Wcf_EndpointAddress"), "", typeof(Uri), "WcfEndpointAddress", typeof(string), true),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Wcf_ImpersonationLevel"), "", typeof(TokenImpersonationLevel), "WcfImpersonationLevel", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Wcf_SsoApplicationId"), "", typeof(string), "SsoApplicationId", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Wcf_SecondarySsoApplicationId"), "", typeof(string), "SecondarySsoApplicationId", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Wcf_SsoImplementation"), "", typeof(string), "SsoProviderImplementation", typeof(string), false)
				};
			}
		}

		// Token: 0x0401AC61 RID: 109665
		internal const string RetriableFaultSubcodeName = "RetriableFault";

		// Token: 0x0401AC62 RID: 109666
		private static WebPermission webPermission = new WebPermission(PermissionState.Unrestricted);

		// Token: 0x0401AC63 RID: 109667
		private ILoadController loadController;

		// Token: 0x0401AC64 RID: 109668
		private bool initialized;
	}
}
