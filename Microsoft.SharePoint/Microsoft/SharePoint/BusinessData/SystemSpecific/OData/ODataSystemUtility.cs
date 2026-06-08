using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Data.Edm;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200379D RID: 14237
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal class ODataSystemUtility : AbstractSystemUtility, IAuthenticatedWork, ISystemProxyGenerator, ISystemPropertyValidator, IAdministrableSystem
	{
		// Token: 0x06020F8E RID: 135054 RVA: 0x00B6C02C File Offset: 0x00B6A22C
		public override void ExecuteStatic(IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance, object[] args, IExecutionContext context)
		{
			ULS.SendTraceTag(84184U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataSystemUtility::ExecuteStatic called");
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
			this.Initialize(lobSystemInstance);
			if (this.authenticationMode.Equals(ODataAuthenticationMode.RevertToSelf))
			{
				this.windowsAuthenticator.ExecuteAfterRevertToSelf(new object[] { methodInstance, args });
				return;
			}
			this.Execute(new object[] { methodInstance, args });
		}

		// Token: 0x06020F8F RID: 135055 RVA: 0x00B6C0CC File Offset: 0x00B6A2CC
		public object Execute(object[] args)
		{
			ULS.SendTraceTag(84185U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataSystemUtility::Execute called");
			IMethodInstance methodInstance = args[0] as IMethodInstance;
			object[] array = args[1] as object[];
			this.ExecuteInternal(methodInstance, ref array);
			return null;
		}

		// Token: 0x06020F90 RID: 135056 RVA: 0x00B6C10C File Offset: 0x00B6A30C
		private void ExecuteInternal(IMethodInstance methodInstance, ref object[] methodSignatureArgs)
		{
			if (methodInstance == null)
			{
				throw new ArgumentNullException("methodInstance");
			}
			if (methodSignatureArgs == null)
			{
				throw new ArgumentNullException("methodSignatureArgs");
			}
			SPCertificateValidator.SetServicePointManagerCertificateValidationPolicy();
			ODataSystemUtility.webPermission.Assert();
			IParameter parameter = null;
			object[] array = null;
			try
			{
				List<object> list = new List<object>(methodSignatureArgs.Length);
				ParameterCollection parameterCollection = new ParameterCollection(methodSignatureArgs.Length);
				IParameterCollection parameters = methodInstance.GetMethod().GetParameters();
				int num = 0;
				foreach (IParameter parameter2 in parameters)
				{
					if (parameter2.Direction != DirectionType.Return)
					{
						list.Add(methodSignatureArgs[num]);
						parameterCollection.Add(parameter2);
					}
					else
					{
						parameter = parameter2;
					}
					num++;
				}
				array = list.ToArray();
				IMethod method = methodInstance.GetMethod();
				INamedPropertyDictionary properties = method.GetProperties();
				bool boolean = ODataSystemPropertyParser.GetBoolean(properties, "LogParameterValues", false);
				string text = method.LobName ?? method.Name;
				ULS.SendTraceTag(1679510U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(new object[] { "Executing MethodInstance '", methodInstance.Id, "' representing Web Method '", text, "'" }));
				ULS.SendTraceTag(1679511U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Parameter Signature: " + this.DumpSignature(methodInstance.GetMethod()));
				ULS.SendTraceTag(1679512U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Parameter Values: ");
				if (boolean)
				{
					string[] array2 = this.DumpParameters(methodInstance.GetMethod(), array).Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
					foreach (string text2 in array2)
					{
						ULS.SendTraceTag(84189U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, text2);
					}
				}
				object[] array4 = ((array != null && array.GetLength(0) == 0) ? null : array);
				object obj = this.serviceProxy.Execute(methodInstance, parameterCollection, array4, parameter);
				if (parameter != null)
				{
					methodSignatureArgs[(int)parameter.OrdinalNumber] = obj;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(84190U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ODataSystemUtility::ExecuteInternal " + ex.ToString());
				ULS.SendTraceTag(84191U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Parameter Values used for execution: \n" + this.DumpParameters(methodInstance.GetMethod(), array));
				if (ex is BdcException)
				{
					throw;
				}
				throw new BdcException(ex.Message, ex);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x1700A796 RID: 42902
		// (get) Token: 0x06020F91 RID: 135057 RVA: 0x00B6C3D0 File Offset: 0x00B6A5D0
		public override ITypeReflector DefaultTypeReflector
		{
			get
			{
				return ODataTypeReflector.Instance;
			}
		}

		// Token: 0x06020F92 RID: 135058 RVA: 0x00B6C3D7 File Offset: 0x00B6A5D7
		public void ValidateLobSystemProperty(string name, ref object rawValue, string metadataObjectName, Type metadataObjectType)
		{
			this.ValidateAuthenticationModeProperty("ODataServiceMetadataAuthenticationMode", name, ref rawValue, metadataObjectName, metadataObjectType);
		}

		// Token: 0x06020F93 RID: 135059 RVA: 0x00B6C3E9 File Offset: 0x00B6A5E9
		public void ValidateLobSystemInstanceProperty(string name, ref object rawValue, string metadataObjectName, Type metadataObjectType)
		{
			this.ValidateAuthenticationModeProperty("ODataServiceAuthenticationMode", name, ref rawValue, metadataObjectName, metadataObjectType);
		}

		// Token: 0x06020F94 RID: 135060 RVA: 0x00B6C3FC File Offset: 0x00B6A5FC
		private void ValidateAuthenticationModeProperty(string propertyName, string name, ref object rawValue, string metadataObjectName, Type metadataObjectType)
		{
			if (name.Equals(propertyName))
			{
				if (rawValue is ODataAuthenticationMode)
				{
					rawValue = rawValue.ToString();
				}
				string text = rawValue as string;
				if (text == null || !Enum.IsDefined(typeof(ODataAuthenticationMode), text.Trim()))
				{
					throw new InvalidMetadataPropertyException(name, metadataObjectName, metadataObjectType, ExceptionHelper.Instance);
				}
			}
		}

		// Token: 0x1700A797 RID: 42903
		// (get) Token: 0x06020F95 RID: 135061 RVA: 0x00B6C458 File Offset: 0x00B6A658
		IList<AdministrableProperty> IAdministrableSystem.AdministrableLobSystemProperties
		{
			get
			{
				return new List<AdministrableProperty>
				{
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_ConnectionName"), "", typeof(string), "ODataConnectionSettingsId", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_ServiceMetadataUrl"), "", typeof(Uri), "ODataServiceMetadataUrl", typeof(string), true),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_MetadataAuthenticationMode"), "", typeof(ODataAuthenticationMode), "ODataServiceMetadataAuthenticationMode", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_SsoApplicationId"), "", typeof(string), "SsoApplicationId", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_SecondarySsoApplicationId"), "", typeof(string), "SecondarySsoApplicationId", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_SsoImplementation"), "", typeof(string), "SsoProviderImplementation", typeof(string), false)
				};
			}
		}

		// Token: 0x1700A798 RID: 42904
		// (get) Token: 0x06020F96 RID: 135062 RVA: 0x00B6C5C4 File Offset: 0x00B6A7C4
		IList<AdministrableProperty> IAdministrableSystem.AdministrableLobSystemInstanceProperties
		{
			get
			{
				return new List<AdministrableProperty>
				{
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_ConnectionName"), "", typeof(string), "ODataConnectionSettingsId", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_ServiceUrl"), "", typeof(Uri), "ODataServiceUrl", typeof(string), true),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_ServiceAuthenticationMode"), "", typeof(ODataAuthenticationMode), "ODataServiceAuthenticationMode", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_SsoApplicationId"), "", typeof(string), "SsoApplicationId", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_SecondarySsoApplicationId"), "", typeof(string), "SecondarySsoApplicationId", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_SsoImplementation"), "", typeof(string), "SsoProviderImplementation", typeof(string), false)
				};
			}
		}

		// Token: 0x06020F97 RID: 135063 RVA: 0x00B6C790 File Offset: 0x00B6A990
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		public virtual ProxyGenerationResult GenerateProxyAssembly(ILobSystemStruct lobSystemStruct, INamedPropertyDictionary lobSystemProperties)
		{
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			ULS.SendTraceTag(841695U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Generating WCF Proxy Assembly in a parallel App Domain");
			SPCertificateValidator.SetServicePointManagerCertificateValidationPolicy();
			AppDomainSetup setupInformation = AppDomain.CurrentDomain.SetupInformation;
			PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
			Evidence evidence = new Evidence(new object[]
			{
				new Zone(SecurityZone.MyComputer)
			}, new object[0]);
			AppDomain appDomain = AppDomain.CreateDomain(lobSystemStruct.Name, evidence, setupInformation, permissionSet, new StrongName[0]);
			object odataProxyGenerator = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				odataProxyGenerator = appDomain.CreateInstanceAndUnwrap(this.GetType().Assembly.FullName, "Microsoft.SharePoint.BusinessData.SystemSpecific.OData.ODataProxyGenerator", false, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, null, null, null, null);
			});
			object[] array = null;
			try
			{
				Type type = odataProxyGenerator.GetType();
				MethodInfo method = type.GetMethod("GenerateProxyAssemblyInfo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				IEdmModel edmModel = null;
				string metadataXml = ODataSystemUtility.GetMetadataXml(lobSystemStruct, lobSystemProperties, out edmModel);
				object[] array2 = new object[] { metadataXml };
				array = (object[])method.Invoke(odataProxyGenerator, array2);
			}
			catch (TargetInvocationException ex)
			{
				ULS.SendTraceTag(841696U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Error while generating proxy assembly in parallel AppDomain: ");
				Exception ex2 = ex;
				int num = 1;
				while (ex2 != null)
				{
					ULS.SendTraceTag(841697U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Inner exception " + num + ": ");
					ULS.SendTraceTag(841698U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, ex2.ToString());
					ex2 = ex2.InnerException;
					num++;
				}
				throw ex.InnerException;
			}
			finally
			{
				AppDomain.Unload(appDomain);
			}
			ProxyGenerationResult proxyGenerationResult = null;
			if (array != null)
			{
				byte[] array3 = (byte[])array[0];
				string proxyAssemblyLocation = (string)array[1];
				if (!string.IsNullOrEmpty(proxyAssemblyLocation))
				{
					try
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							File.Delete(proxyAssemblyLocation);
						});
					}
					catch (IOException ex3)
					{
						ULS.SendTraceTag(1976077U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to delete the generated proxy assembly on filesystem. Ignoring error and proceeding. Exception: " + ex3.ToString());
					}
				}
				ULS.SendTraceTag(841699U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Unloaded App Domain and deleted generated proxy assembly on filesystem");
				proxyGenerationResult = new ProxyGenerationResult();
				proxyGenerationResult.CompiledBytes = array3;
				proxyGenerationResult.SourceCode = (string)array[2];
			}
			return proxyGenerationResult;
		}

		// Token: 0x06020F98 RID: 135064 RVA: 0x00B6CA04 File Offset: 0x00B6AC04
		internal static string GetMetadataXml(ILobSystemStruct lobSystemStruct, INamedPropertyDictionary lobSystemProperties, out IEdmModel metadata)
		{
			metadata = null;
			ULS.SendTraceTag(1337097U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "GetMetadataXml - Generating OData Metadata XML Started");
			ILoadController loadController = new LoadController(PersistedLoadControllerThrottleData.Instance);
			ILobSystem lobSystem = lobSystemStruct as ILobSystem;
			string text = null;
			if (lobSystem != null && BdcClientUtil.IsAppScopedRequestContext(lobSystem.Catalog, out text))
			{
				ODataSystemUtility.ValidateAppPermissionsToConnection(text, lobSystemStruct.Name, lobSystemProperties);
			}
			ODataConnection odataConnection = ODataConnectionFactory.CreateODataMetadataConnection(loadController, lobSystemStruct, lobSystemProperties);
			string text2 = string.Empty;
			using (IBCSODataResponse ibcsodataResponse = odataConnection.ExecuteODataMetadataRequest())
			{
				using (StreamReader streamReader = new StreamReader(ibcsodataResponse.GetStream()))
				{
					text2 = streamReader.ReadToEnd();
				}
			}
			try
			{
				metadata = ODataLibHelper.GetMetadataEdmModel(text2);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1442371U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Failed in validating the OData Metadata Xml. Unable to generate IEdmModel from the input Metadata xml. Exception Details : {0}", new object[] { ex.ToString() });
				throw new RuntimeException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataInvalidMetadata"), ex);
			}
			if (metadata == null)
			{
				ULS.SendTraceTag(2363457U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Failed in validating the OData Metadata Xml. Unable to generate IEdmModel from the input Metadata xml.");
				throw new RuntimeException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataInvalidMetadata"));
			}
			ULS.SendTraceTag(1337098U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "GetMetadataXml - Generating OData Metadata XML Completed");
			return text2;
		}

		// Token: 0x06020F99 RID: 135065 RVA: 0x00B6CB68 File Offset: 0x00B6AD68
		private static void ValidateAppPermissionsToConnection(string appIdentifier, string lobSystemName, INamedPropertyDictionary lobSystemProperties)
		{
			if (!lobSystemProperties.ContainsKey("ODataConnectionSettingsId"))
			{
				ODataAuthenticationMode odataAuthenticationMode = ODataSystemPropertyParser.GetAuthenticationMode(lobSystemProperties, "ODataServiceMetadataAuthenticationMode");
				if (odataAuthenticationMode != ODataAuthenticationMode.PassThrough && odataAuthenticationMode != ODataAuthenticationMode.Anonymous)
				{
					throw new UnauthorizedAccessException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_CredentialsAccessDenied"), new object[]
					{
						appIdentifier,
						"ODataServiceMetadataAuthenticationMode",
						ODataAuthenticationMode.PassThrough + ", " + ODataAuthenticationMode.Anonymous
					}));
				}
				if (lobSystemProperties.ContainsKey("ODataExtensionProvider"))
				{
					throw new UnauthorizedAccessException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ExtensionProviderAccessDenied"), new object[] { appIdentifier, lobSystemName }));
				}
			}
			else
			{
				string text = (string)lobSystemProperties["ODataConnectionSettingsId"];
				SPBdcConnectionAppPermissionProvider.CheckIfAppIsAuthorizedToUseConnection(appIdentifier, text, ConnectionSettingsType.ODataMetadata);
			}
		}

		// Token: 0x06020F9A RID: 135066 RVA: 0x00B6CC3C File Offset: 0x00B6AE3C
		private void Initialize(ILobSystemInstance lobSystemInstance)
		{
			this.windowsAuthenticator = new WindowsAuthenticator(this);
			this.serviceProxy = new ODataServiceProxy(lobSystemInstance);
			this.authenticationMode = ODataSystemPropertyParser.GetAuthenticationMode(lobSystemInstance.GetProperties(), "ODataServiceAuthenticationMode");
			ULS.SendTraceTag(1679513U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Initialized ODataSystemUtility for LobSystemInstance with Id '" + lobSystemInstance.Id + "'");
		}

		// Token: 0x06020F9B RID: 135067 RVA: 0x00B6CCA4 File Offset: 0x00B6AEA4
		internal override string GetLobServerName(ILobSystemInstance lobSystemInstance)
		{
			string text = null;
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			try
			{
				Uri odataUriForIntranetCheck = ODataConnectionFactory.GetODataUriForIntranetCheck(lobSystemInstance);
				text = odataUriForIntranetCheck.Host;
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(843906U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Invalid LobsystemInstance name. The exception message is {0}", new object[] { ex.Message });
				throw;
			}
			return text;
		}

		// Token: 0x0401ABD8 RID: 109528
		private static WebPermission webPermission = new WebPermission(PermissionState.Unrestricted);

		// Token: 0x0401ABD9 RID: 109529
		private WindowsAuthenticator windowsAuthenticator;

		// Token: 0x0401ABDA RID: 109530
		private ODataServiceProxy serviceProxy;

		// Token: 0x0401ABDB RID: 109531
		private ODataAuthenticationMode authenticationMode;
	}
}
