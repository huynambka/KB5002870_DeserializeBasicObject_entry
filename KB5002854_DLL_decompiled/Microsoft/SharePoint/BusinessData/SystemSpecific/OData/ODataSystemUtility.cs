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
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Data.Edm;
using Microsoft.Data.OData;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class ODataSystemUtility : AbstractSystemUtility, IAuthenticatedWork, ISystemProxyGenerator, ISystemPropertyValidator, IAdministrableSystem
{
	private static WebPermission webPermission = new WebPermission(PermissionState.Unrestricted);

	private WindowsAuthenticator windowsAuthenticator;

	private ODataServiceProxy serviceProxy;

	private ODataAuthenticationMode authenticationMode;

	public override ITypeReflector DefaultTypeReflector => ODataTypeReflector.Instance;

	IList<AdministrableProperty> IAdministrableSystem.AdministrableLobSystemProperties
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
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Expected O, but got Unknown
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Expected O, but got Unknown
			List<AdministrableProperty> list = new List<AdministrableProperty>();
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_ConnectionName"), "", typeof(string), "ODataConnectionSettingsId", typeof(string), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_ServiceMetadataUrl"), "", typeof(Uri), "ODataServiceMetadataUrl", typeof(string), true));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_MetadataAuthenticationMode"), "", typeof(ODataAuthenticationMode), "ODataServiceMetadataAuthenticationMode", typeof(string), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_SsoApplicationId"), "", typeof(string), "SsoApplicationId", typeof(string), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_SecondarySsoApplicationId"), "", typeof(string), "SecondarySsoApplicationId", typeof(string), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_SsoImplementation"), "", typeof(string), "SsoProviderImplementation", typeof(string), false));
			return list;
		}
	}

	IList<AdministrableProperty> IAdministrableSystem.AdministrableLobSystemInstanceProperties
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
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Expected O, but got Unknown
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Expected O, but got Unknown
			List<AdministrableProperty> list = new List<AdministrableProperty>();
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_ConnectionName"), "", typeof(string), "ODataConnectionSettingsId", typeof(string), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_ServiceUrl"), "", typeof(Uri), "ODataServiceUrl", typeof(string), true));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_ServiceAuthenticationMode"), "", typeof(ODataAuthenticationMode), "ODataServiceAuthenticationMode", typeof(string), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_SsoApplicationId"), "", typeof(string), "SsoApplicationId", typeof(string), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_SecondarySsoApplicationId"), "", typeof(string), "SecondarySsoApplicationId", typeof(string), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_OData_SsoImplementation"), "", typeof(string), "SsoProviderImplementation", typeof(string), false));
			return list;
		}
	}

	public override void ExecuteStatic(IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance, object[] args, IExecutionContext context)
	{
		ULS.SendTraceTag(84184u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataSystemUtility::ExecuteStatic called");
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
		Initialize(lobSystemInstance);
		if (authenticationMode.Equals(ODataAuthenticationMode.RevertToSelf))
		{
			windowsAuthenticator.ExecuteAfterRevertToSelf(new object[2] { methodInstance, args });
		}
		else
		{
			Execute(new object[2] { methodInstance, args });
		}
	}

	public object Execute(object[] args)
	{
		ULS.SendTraceTag(84185u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataSystemUtility::Execute called");
		object obj = args[0];
		IMethodInstance methodInstance = (IMethodInstance)((obj is IMethodInstance) ? obj : null);
		object[] methodSignatureArgs = args[1] as object[];
		ExecuteInternal(methodInstance, ref methodSignatureArgs);
		return null;
	}

	private void ExecuteInternal(IMethodInstance methodInstance, ref object[] methodSignatureArgs)
	{
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		if (methodSignatureArgs == null)
		{
			throw new ArgumentNullException("methodSignatureArgs");
		}
		SPCertificateValidator.SetServicePointManagerCertificateValidationPolicy();
		webPermission.Assert();
		IParameter val = null;
		object[] array = null;
		try
		{
			List<object> list = new List<object>(methodSignatureArgs.Length);
			ParameterCollection parameterCollection = new ParameterCollection(methodSignatureArgs.Length);
			IParameterCollection parameters = methodInstance.GetMethod().GetParameters();
			int num = 0;
			foreach (IParameter item in (IEnumerable<IParameter>)parameters)
			{
				if ((int)item.Direction != 4)
				{
					list.Add(methodSignatureArgs[num]);
					parameterCollection.Add(item);
				}
				else
				{
					val = item;
				}
				num++;
			}
			array = list.ToArray();
			IMethod method = methodInstance.GetMethod();
			INamedPropertyDictionary properties = ((IMetadataObject)method).GetProperties();
			bool boolean = ODataSystemPropertyParser.GetBoolean(properties, "LogParameterValues", defaultValue: false);
			string text = method.LobName ?? ((IMetadataStruct)method).Name;
			ULS.SendTraceTag(1679510u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Executing MethodInstance '" + ((IMetadataStruct)methodInstance).Id + "' representing Web Method '" + text + "'");
			ULS.SendTraceTag(1679511u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Parameter Signature: " + DumpSignature(methodInstance.GetMethod()));
			ULS.SendTraceTag(1679512u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Parameter Values: ");
			if (boolean)
			{
				string[] array2 = DumpParameters(methodInstance.GetMethod(), array).Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
				string[] array3 = array2;
				foreach (string output in array3)
				{
					ULS.SendTraceTag(84189u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, output);
				}
			}
			object[] methodInputArgs = ((array != null && array.GetLength(0) == 0) ? null : array);
			object obj = serviceProxy.Execute(methodInstance, (IParameterCollection)(object)parameterCollection, methodInputArgs, val);
			if (val != null)
			{
				methodSignatureArgs[val.OrdinalNumber] = obj;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(84190u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ODataSystemUtility::ExecuteInternal " + ex.ToString());
			ULS.SendTraceTag(84191u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Parameter Values used for execution: \n" + DumpParameters(methodInstance.GetMethod(), array));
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

	public void ValidateLobSystemProperty(string name, ref object rawValue, string metadataObjectName, Type metadataObjectType)
	{
		ValidateAuthenticationModeProperty("ODataServiceMetadataAuthenticationMode", name, ref rawValue, metadataObjectName, metadataObjectType);
	}

	public void ValidateLobSystemInstanceProperty(string name, ref object rawValue, string metadataObjectName, Type metadataObjectType)
	{
		ValidateAuthenticationModeProperty("ODataServiceAuthenticationMode", name, ref rawValue, metadataObjectName, metadataObjectType);
	}

	private void ValidateAuthenticationModeProperty(string propertyName, string name, ref object rawValue, string metadataObjectName, Type metadataObjectType)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (name.Equals(propertyName))
		{
			if (rawValue is ODataAuthenticationMode)
			{
				rawValue = rawValue.ToString();
			}
			if (!(rawValue is string text) || !Enum.IsDefined(typeof(ODataAuthenticationMode), text.Trim()))
			{
				throw new InvalidMetadataPropertyException(name, metadataObjectName, metadataObjectType, ExceptionHelper.Instance);
			}
		}
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public virtual ProxyGenerationResult GenerateProxyAssembly(ILobSystemStruct lobSystemStruct, INamedPropertyDictionary lobSystemProperties)
	{
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected O, but got Unknown
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		ULS.SendTraceTag(841695u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Generating WCF Proxy Assembly in a parallel App Domain");
		SPCertificateValidator.SetServicePointManagerCertificateValidationPolicy();
		AppDomainSetup setupInformation = AppDomain.CurrentDomain.SetupInformation;
		PermissionSet grantSet = new PermissionSet(PermissionState.Unrestricted);
		Evidence securityInfo = new Evidence(new object[1]
		{
			new Zone(SecurityZone.MyComputer)
		}, new object[0]);
		AppDomain appDomain = AppDomain.CreateDomain(((IMetadataStruct)lobSystemStruct).Name, securityInfo, setupInformation, grantSet);
		object odataProxyGenerator = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			odataProxyGenerator = appDomain.CreateInstanceAndUnwrap(GetType().Assembly.FullName, "Microsoft.SharePoint.BusinessData.SystemSpecific.OData.ODataProxyGenerator", ignoreCase: false, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, null, null, null, null);
		});
		object[] array = null;
		try
		{
			Type type = odataProxyGenerator.GetType();
			MethodInfo method = type.GetMethod("GenerateProxyAssemblyInfo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			IEdmModel metadata = null;
			string metadataXml = GetMetadataXml(lobSystemStruct, lobSystemProperties, out metadata);
			object[] parameters = new object[1] { metadataXml };
			array = (object[])method.Invoke(odataProxyGenerator, parameters);
		}
		catch (TargetInvocationException ex)
		{
			ULS.SendTraceTag(841696u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Error while generating proxy assembly in parallel AppDomain: ");
			Exception ex2 = ex;
			int num = 1;
			while (ex2 != null)
			{
				ULS.SendTraceTag(841697u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Inner exception " + num + ": ");
				ULS.SendTraceTag(841698u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, ex2.ToString());
				ex2 = ex2.InnerException;
				num++;
			}
			throw ex.InnerException;
		}
		finally
		{
			AppDomain.Unload(appDomain);
		}
		ProxyGenerationResult val = null;
		if (array != null)
		{
			byte[] compiledBytes = (byte[])array[0];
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
					ULS.SendTraceTag(1976077u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to delete the generated proxy assembly on filesystem. Ignoring error and proceeding. Exception: " + ex3.ToString());
				}
			}
			ULS.SendTraceTag(841699u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Unloaded App Domain and deleted generated proxy assembly on filesystem");
			val = new ProxyGenerationResult();
			val.CompiledBytes = compiledBytes;
			val.SourceCode = (string)array[2];
		}
		return val;
	}

	internal static string GetMetadataXml(ILobSystemStruct lobSystemStruct, INamedPropertyDictionary lobSystemProperties, out IEdmModel metadata)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		metadata = null;
		ULS.SendTraceTag(1337097u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "GetMetadataXml - Generating OData Metadata XML Started");
		ILoadController loadController = (ILoadController)(object)new LoadController(PersistedLoadControllerThrottleData.Instance);
		ILobSystem val = (ILobSystem)(object)((lobSystemStruct is ILobSystem) ? lobSystemStruct : null);
		string appIdentifier = null;
		if (val != null && BdcClientUtil.IsAppScopedRequestContext(val.Catalog, out appIdentifier))
		{
			ValidateAppPermissionsToConnection(appIdentifier, ((IMetadataStruct)lobSystemStruct).Name, lobSystemProperties);
		}
		ODataConnection oDataConnection = ODataConnectionFactory.CreateODataMetadataConnection(loadController, lobSystemStruct, lobSystemProperties);
		string text = string.Empty;
		using (IBCSODataResponse iBCSODataResponse = oDataConnection.ExecuteODataMetadataRequest())
		{
			using StreamReader streamReader = new StreamReader(((IODataResponseMessage)iBCSODataResponse).GetStream());
			text = streamReader.ReadToEnd();
		}
		try
		{
			metadata = ODataLibHelper.GetMetadataEdmModel(text);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1442371u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Failed in validating the OData Metadata Xml. Unable to generate IEdmModel from the input Metadata xml. Exception Details : {0}", ex.ToString());
			throw new RuntimeException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataInvalidMetadata"), ex);
		}
		if (metadata == null)
		{
			ULS.SendTraceTag(2363457u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Failed in validating the OData Metadata Xml. Unable to generate IEdmModel from the input Metadata xml.");
			throw new RuntimeException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataInvalidMetadata"));
		}
		ULS.SendTraceTag(1337098u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "GetMetadataXml - Generating OData Metadata XML Completed");
		return text;
	}

	private static void ValidateAppPermissionsToConnection(string appIdentifier, string lobSystemName, INamedPropertyDictionary lobSystemProperties)
	{
		if (!((IReadOnlyDictionary<string, object>)(object)lobSystemProperties).ContainsKey("ODataConnectionSettingsId"))
		{
			ODataAuthenticationMode oDataAuthenticationMode = ODataSystemPropertyParser.GetAuthenticationMode(lobSystemProperties, "ODataServiceMetadataAuthenticationMode");
			if (oDataAuthenticationMode != ODataAuthenticationMode.PassThrough && oDataAuthenticationMode != ODataAuthenticationMode.Anonymous)
			{
				throw new UnauthorizedAccessException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_CredentialsAccessDenied"), new object[3]
				{
					appIdentifier,
					"ODataServiceMetadataAuthenticationMode",
					string.Concat(ODataAuthenticationMode.PassThrough, ", ", ODataAuthenticationMode.Anonymous)
				}));
			}
			if (((IReadOnlyDictionary<string, object>)(object)lobSystemProperties).ContainsKey("ODataExtensionProvider"))
			{
				throw new UnauthorizedAccessException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ExtensionProviderAccessDenied"), new object[2] { appIdentifier, lobSystemName }));
			}
		}
		else
		{
			string connectionSettingsId = (string)((IReadOnlyDictionary<string, object>)(object)lobSystemProperties)["ODataConnectionSettingsId"];
			SPBdcConnectionAppPermissionProvider.CheckIfAppIsAuthorizedToUseConnection(appIdentifier, connectionSettingsId, (ConnectionSettingsType)2);
		}
	}

	private void Initialize(ILobSystemInstance lobSystemInstance)
	{
		windowsAuthenticator = new WindowsAuthenticator(this);
		serviceProxy = new ODataServiceProxy(lobSystemInstance);
		authenticationMode = ODataSystemPropertyParser.GetAuthenticationMode(((IMetadataObject)lobSystemInstance).GetProperties(), "ODataServiceAuthenticationMode");
		ULS.SendTraceTag(1679513u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Initialized ODataSystemUtility for LobSystemInstance with Id '" + ((IMetadataStruct)lobSystemInstance).Id + "'");
	}

	internal override string GetLobServerName(ILobSystemInstance lobSystemInstance)
	{
		string text = null;
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		try
		{
			Uri oDataUriForIntranetCheck = ODataConnectionFactory.GetODataUriForIntranetCheck(lobSystemInstance);
			return oDataUriForIntranetCheck.Host;
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceTag(843906u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Invalid LobsystemInstance name. The exception message is {0}", ex.Message);
			throw;
		}
	}
}
