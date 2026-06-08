using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class BdcClientUtil
{
	private const char separator = ' ';

	private static SPVolatileCache<Guid, FileBackedMetadataCatalog> s_appBdcMetadataCatalogCache = new SPVolatileCache<Guid, FileBackedMetadataCatalog>("App Bdc Metadata Catalog Cache");

	public static IMetadataCatalog MetadataCatalog
	{
		get
		{
			IMetadataCatalog val = null;
			BdcService value = SPFarm.Local.Services.GetValue<BdcService>(string.Empty);
			if (value == null)
			{
				ULS.SendTraceTag(1680880243u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "Failed to determine a BdcService object in the current set of services.");
			}
			else
			{
				val = (IMetadataCatalog)(object)value.GetDatabaseBackedMetadataCatalog(SPServiceContext.Current);
				if (val == null)
				{
					ULS.SendTraceTag(1680880244u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "Failed to determine a default metadata catalog using the current service context from the BdcService \"{0}\".", value.Name);
				}
			}
			return val;
		}
	}

	public static IMetadataCatalog GetMetadataCatalog(SPSite site)
	{
		IMetadataCatalog val = null;
		BdcService value = SPFarm.Local.Services.GetValue<BdcService>(string.Empty);
		if (value == null)
		{
			ULS.SendTraceTag(1680880245u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "Failed to determine a BdcService object in the current set of services.");
		}
		else
		{
			SPServiceContext context = SPServiceContext.GetContext(site);
			val = (IMetadataCatalog)(object)value.GetDatabaseBackedMetadataCatalog(context);
			if (val == null)
			{
				ULS.SendTraceTag(1680880246u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "Failed to determine a default metadata catalog from the BdcService \"{0}\" using the service context retrieved from the site collection at URL \"{1}\".", value.Name, site.Url);
			}
		}
		return val;
	}

	public static IMetadataCatalog GetFileBackedMetadataCatalog(SPWeb webContext, string metadataCatalogFileUrl = null)
	{
		if (metadataCatalogFileUrl == null)
		{
			metadataCatalogFileUrl = SPUrlUtility.CombineUrl("BusinessDataMetadataCatalog", "BDCMetadata.bdcm");
		}
		SPFile file = webContext.GetFile(metadataCatalogFileUrl);
		if (file == null || !file.Exists)
		{
			string strMessage = SPResource.GetString("MetadataCatalogFileNotAvailable", metadataCatalogFileUrl, (webContext != null) ? webContext.Url : string.Empty);
			throw new SPException(strMessage);
		}
		if (s_appBdcMetadataCatalogCache.ContainsKey(webContext.ID) && s_appBdcMetadataCatalogCache[webContext.ID].AppBdcModelVersion == file.DocVersion)
		{
			return (IMetadataCatalog)(object)s_appBdcMetadataCatalogCache[webContext.ID];
		}
		FileBackedMetadataCatalog fileBackedMetadataCatalog = new FileBackedMetadataCatalog(webContext);
		using (Stream input = file.OpenBinaryStream(SPOpenBinaryOptions.None))
		{
			using XmlReader reader = XmlReader.Create(input);
			ParseContext context = new ParseContext();
			fileBackedMetadataCatalog.ImportPackage(reader, context, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties);
		}
		if (webContext.IsAppWeb)
		{
			fileBackedMetadataCatalog.AppBdcModelVersion = file.DocVersion;
			s_appBdcMetadataCatalogCache[webContext.ID] = fileBackedMetadataCatalog;
		}
		return (IMetadataCatalog)(object)fileBackedMetadataCatalog;
	}

	public static bool IsAppScopedRequestContext(IMetadataCatalog metadataCatalog, out string appIdentifier)
	{
		bool result = false;
		appIdentifier = null;
		if (SPAppRequestContext.Current != null)
		{
			result = true;
			appIdentifier = SPAppRequestContext.Current.AppIdentifier;
		}
		else if (metadataCatalog is FileBackedMetadataCatalog { AppInstance: not null } fileBackedMetadataCatalog)
		{
			result = true;
			appIdentifier = fileBackedMetadataCatalog.AppInstance.AppPrincipalId;
		}
		return result;
	}

	public static void LogBcsErrorToUsageProvider(SPWeb web, string error)
	{
		if (web.IsAppWeb)
		{
			SPAppInstance appInstance = null;
			try
			{
				appInstance = SprocWrappers.GetAppInstanceById(web.Site.SqlSession, web.Site.ID, web.ParentWebId, web.AppInstanceId, Thread.CurrentThread.CurrentUICulture.LCID);
			}
			catch (InvalidOperationException)
			{
			}
			if (appInstance == null)
			{
				return;
			}
			string parentWebUrl = string.Empty;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite sPSite = new SPSite(appInstance.SiteId);
				using SPWeb sPWeb = sPSite.OpenWeb(appInstance.WebId);
				parentWebUrl = sPWeb.Url;
			});
			SPAppUsageUtility.LogEvent(appInstance.SiteId, appInstance.WebId, appInstance.App.ProductId, appInstance.Id, AppUsageEventId.RunTimeError, error, parentWebUrl);
		}
		else
		{
			SPTenantLogUtility.WriteLogEntry(1001, 1, error);
		}
	}

	public static void LogBcsErrorToUsageProvider(IMetadataCatalog catalog, string error)
	{
		string appIdentifier = string.Empty;
		bool flag = IsAppScopedRequestContext(catalog, out appIdentifier);
		FileBackedMetadataCatalog fileBackedMetadataCatalog = catalog as FileBackedMetadataCatalog;
		if (flag && fileBackedMetadataCatalog != null)
		{
			SPAppInstance appInstance = fileBackedMetadataCatalog.AppInstance;
			if (appInstance == null)
			{
				return;
			}
			string parentWebUrl = string.Empty;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite sPSite = new SPSite(appInstance.SiteId);
				using SPWeb sPWeb = sPSite.OpenWeb(appInstance.WebId);
				parentWebUrl = sPWeb.Url;
			});
			SPAppUsageUtility.LogEvent(appInstance.SiteId, appInstance.WebId, appInstance.App.ProductId, appInstance.Id, AppUsageEventId.RunTimeError, error, parentWebUrl);
		}
		else
		{
			SPTenantLogUtility.WriteLogEntry(1001, 1, error);
		}
	}

	public static IEntityInstance FindEntity(IEntity entity, string finderName, string key, ILobSystemInstance lobSystemInstance)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		object[] userValues = new object[1] { key };
		return FindEntity(entity, finderName, userValues, lobSystemInstance, new OperationMode((CacheUsage)0));
	}

	public static IEntityInstance FindEntity(IEntity entity, string finderName, object[] userValues, ILobSystemInstance lobSystemInstance)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return FindEntity(entity, finderName, userValues, lobSystemInstance, new OperationMode((CacheUsage)0));
	}

	public static IEntityInstance FindEntity(IEntity entity, string finderName, string key, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
	{
		object[] userValues = new object[1] { key };
		return FindEntity(entity, finderName, userValues, lobSystemInstance, operationMode);
	}

	public static IEntityInstance FindEntity(IEntity entity, string finderName, object[] userValues, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		IIdentifierCollection identifiers = entity.GetIdentifiers();
		Exception ex = null;
		try
		{
			Identity val = null;
			object[] array = new object[((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count];
			for (int i = 0; i < ((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count; i++)
			{
				Type identifierType = ((IReadOnlyCollection<IIdentifier>)(object)identifiers)[i].IdentifierType;
				if (userValues[i] is string text)
				{
					try
					{
						array[i] = ChangeType(text, identifierType, CultureInfo.CurrentCulture);
					}
					catch (FormatException)
					{
						val = Identity.Deserialize(text);
					}
				}
				else
				{
					array[i] = Convert.ChangeType(userValues[i], identifierType, CultureInfo.CurrentCulture);
				}
			}
			if (val == null)
			{
				val = new Identity(array);
			}
			return entity.FindSpecific(val, finderName, lobSystemInstance, operationMode);
		}
		catch (FormatException ex3)
		{
			ex = ex3;
		}
		catch (InvalidCastException ex4)
		{
			ex = ex4;
		}
		catch (OverflowException ex5)
		{
			ex = ex5;
		}
		catch (InvalidDataException ex6)
		{
			ex = ex6;
		}
		catch (ArgumentOutOfRangeException ex7)
		{
			ex = ex7;
		}
		if (ex != null)
		{
			ULS.SendTraceTag(2002937202u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "The query could not be executed because one or more identifier values could not be converted to the proper type. The exception was: " + ex.ToString());
			throw new ObjectNotFoundException("The query could not be executed because one or more identifier values could not be converted to the proper type.", ex);
		}
		return null;
	}

	public static object ChangeType(object value, Type destinationType, IFormatProvider culture)
	{
		bool flag = value == null || value.GetType() == typeof(string);
		string text = (flag ? (value as string) : null);
		if (destinationType.IsGenericType && !destinationType.ContainsGenericParameters)
		{
			Type genericTypeDefinition = destinationType.GetGenericTypeDefinition();
			if (genericTypeDefinition == typeof(Nullable<>))
			{
				if (flag && string.IsNullOrEmpty(text))
				{
					return null;
				}
				destinationType = destinationType.GetGenericArguments()[0];
			}
		}
		if (flag)
		{
			if (destinationType == typeof(Guid))
			{
				if (string.IsNullOrEmpty(text))
				{
					throw new InvalidCastException();
				}
				return new Guid(text);
			}
			if (destinationType.IsEnum)
			{
				if (string.IsNullOrEmpty(text))
				{
					throw new InvalidCastException();
				}
				try
				{
					return Enum.Parse(destinationType, text, ignoreCase: true);
				}
				catch (ArgumentException)
				{
					throw new InvalidCastException();
				}
			}
		}
		return Convert.ChangeType(value, destinationType, culture);
	}

	public static string GetLocalizedName(IMetadataObject mdo)
	{
		if (mdo.ContainsLocalizedDisplayName())
		{
			return mdo.GetLocalizedDisplayName();
		}
		return mdo.GetDefaultDisplayName();
	}

	public static string GetLocalizedName(IField field)
	{
		if (!field.ContainsLocalizedDisplayName)
		{
			return field.DefaultDisplayName;
		}
		return field.LocalizedDisplayName;
	}

	public static IEntity GetEntity(IMetadataCatalog catalog, string entityNamespace, string entityName)
	{
		return catalog.GetEntity(entityNamespace, entityName);
	}

	public static ILobSystemInstance GetLobSystemInstance(IMetadataCatalog catalog, string entityNamespace, string entityName, string lobSystemInstanceName)
	{
		IEntity entity = null;
		return GetLobSystemInstance(catalog, entityNamespace, entityName, lobSystemInstanceName, out entity);
	}

	public static ILobSystemInstance GetLobSystemInstance(IMetadataCatalog catalog, string entityNamespace, string entityName, string lobSystemInstanceName, out IEntity entity)
	{
		ILobSystemInstance result = null;
		entity = GetEntity(catalog, entityNamespace, entityName);
		if (entity != null)
		{
			result = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)entity).GetLobSystem().GetLobSystemInstances())[lobSystemInstanceName];
		}
		return result;
	}

	public static string ConstructErrorMessage(Exception ex)
	{
		return ConstructErrorMessage(ex, string.Empty, string.Empty, execution: true, null, sendWatsonIfNeeded: true);
	}

	public static string ConstructErrorMessage(Exception ex, ILobSystemInstance sysInst, IEntity entity, bool execution)
	{
		//IL_0023: Expected O, but got Unknown
		string systemName = string.Empty;
		string entityName = string.Empty;
		try
		{
			if (sysInst != null)
			{
				systemName = GetLocalizedName((IMetadataObject)(object)sysInst);
			}
			if (entity != null)
			{
				entityName = GetLocalizedName((IMetadataObject)(object)entity);
			}
		}
		catch (MetadataException ex2)
		{
			MetadataException ex3 = ex2;
			ULS.SendTraceTag(2002937203u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception in BdcClientUtil.ConstructErrorMessage " + ((object)ex3).ToString());
		}
		catch (Exception ex4)
		{
			ULS.SendExceptionTag(2002937204u, ULSCat.msoulscat_WSS_WebControls, ex4);
		}
		if (ex is MetadataException || ex is AccessDeniedException || ex is ObjectNotFoundException || ex is CannotConnectException)
		{
			return ConstructErrorMessage(ex, systemName, entityName, execution, null, sendWatsonIfNeeded: true);
		}
		string empty = string.Empty;
		return ConstructErrorMessage(ex, systemName, entityName, execution, empty, sendWatsonIfNeeded: true);
	}

	public static string ConstructErrorMessage(Exception ex, string systemName, string entityName, bool execution)
	{
		return ConstructErrorMessage(ex, systemName, entityName, execution, null, sendWatsonIfNeeded: true);
	}

	public static string ConstructErrorMessage(Exception ex, string systemName, string entityName, bool execution, string ssoCredentialUrl, bool sendWatsonIfNeeded)
	{
		Win32Exception ex2 = null;
		if (string.IsNullOrEmpty(systemName))
		{
			systemName = SPResource.GetString("BDCSystemText");
		}
		if (string.IsNullOrEmpty(entityName))
		{
			entityName = SPResource.GetString("BDCEntityText");
		}
		if (ex is AccessDeniedException)
		{
			return SPResource.GetString("BDCAccessDeniedError");
		}
		if (ex is ObjectNotFoundException)
		{
			return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCItemNotFoundError"), new object[1] { SPEncode.HtmlEncode(systemName) });
		}
		if (ex is MetadataObjectNotFoundException)
		{
			return SPResource.GetString("BDCMetaDataObjectNotFoundError");
		}
		if (ex is MetadataException)
		{
			return SPResource.GetString("BDCMetaDataError");
		}
		if (ex is CannotConnectException)
		{
			return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCCannotConnectError"), new object[1] { SPEncode.HtmlEncode(systemName) });
		}
		if (ex is AuthenticationException)
		{
			return GetAccessDeniedErrorString(ssoCredentialUrl, systemName);
		}
		if (ex is Win32Exception { NativeErrorCode: 1326 })
		{
			return GetAccessDeniedErrorString(ssoCredentialUrl, systemName);
		}
		if (sendWatsonIfNeeded)
		{
			ULS.SendExceptionTag(2002937208u, ULSCat.msoulscat_WSS_WebControls, ex);
		}
		else
		{
			ULS.SendTraceTag(1630889782u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, ex.ToString());
		}
		if (execution)
		{
			if (!string.IsNullOrEmpty(ssoCredentialUrl))
			{
				return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCExecutionWithSsoCredsError"), new object[2]
				{
					SPEncode.HtmlEncode(systemName),
					ssoCredentialUrl
				});
			}
			return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCGenericExecutionError"), new object[1] { SPEncode.HtmlEncode(systemName) });
		}
		return SPResource.GetString("BDCUnknownError");
	}

	private static string GetAccessDeniedErrorString(string ssoCredentialUrl, string systemName)
	{
		if (!string.IsNullOrEmpty(ssoCredentialUrl))
		{
			return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCSsoExpiredCredsError"), new object[2]
			{
				SPEncode.HtmlEncode(systemName),
				ssoCredentialUrl
			});
		}
		return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCSsoAccessDeniedError"), new object[1] { systemName });
	}

	public static bool CheckPropertyValue(IMetadataObject mdo, string propertyName, Type type, object value)
	{
		INamedPropertyDictionary properties = mdo.GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey(propertyName))
		{
			object obj = ((IReadOnlyDictionary<string, object>)(object)properties)[propertyName];
			if (obj != null && obj.GetType() == type)
			{
				return obj.Equals(value);
			}
		}
		return false;
	}

	public static bool FilterIsComparisonEqualsFilter(FilterBase filter)
	{
		if (!(filter is ComparisonFilter comparisonFilter))
		{
			return false;
		}
		return comparisonFilter.Operator == ComparisonFilter.Comparator.Equals;
	}

	public static bool HasRenderer(IField field)
	{
		INamedPropertyDictionary properties = ((IMetadataObject)field.TypeDescriptor).GetProperties();
		if (!((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("ComplexFormatting"))
		{
			return ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("RendererDefinition");
		}
		return true;
	}

	public static string CombineStrings(string[] strings)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (string text in strings)
		{
			string text2 = ((text != null) ? (text.Length + 1).ToString(CultureInfo.InvariantCulture) : string.Empty) + ' ';
			stringBuilder.Insert(num, text2);
			num += text2.Length;
			stringBuilder.Append(text + ' ');
		}
		stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
		return SPHttpUtility.UrlKeyValueEncode(stringBuilder.ToString());
	}

	public static string[] SplitStrings(string combinedEncoded)
	{
		string[] array = null;
		ArrayList arrayList = new ArrayList();
		if ("0" == combinedEncoded)
		{
			array = new string[0];
		}
		else
		{
			try
			{
				string text = SPHttpUtility.UrlKeyValueDecode(combinedEncoded);
				string[] array2 = text.Split(new char[1] { ' ' }, StringSplitOptions.None);
				int result = 0;
				if (array2 == null || !int.TryParse(array2[array2.Length - 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
				{
					throw new ArgumentException(string.Empty, "combinedEncoded");
				}
				int num = text.LastIndexOf(' ');
				string text2 = text.Substring(result, num - result);
				int length = text2.Length;
				int num2 = 0;
				int num3 = 0;
				while (num3 < length)
				{
					string text3 = array2[num2];
					int result2 = 1;
					if (text3 != null && text3.Length == 0)
					{
						arrayList.Add(null);
					}
					else
					{
						if (!int.TryParse(text3, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
						{
							throw new ArgumentException(string.Empty, "combinedEncoded");
						}
						arrayList.Add(text2.Substring(num3, result2 - 1));
					}
					num3 += result2;
					num2++;
				}
				array = new string[arrayList.Count];
				arrayList.CopyTo(array);
			}
			catch (Exception innerException)
			{
				throw new ArgumentException(string.Empty, "combinedEncoded", innerException);
			}
		}
		return array;
	}

	public static IView GetDefaultView(IEntity entity)
	{
		IView result = null;
		INamedMethodInstanceDictionary methodInstances = ((IDataClass)entity).GetMethodInstances((MethodInstanceType)1);
		foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances).Values)
		{
			if (value.IsDefault)
			{
				result = entity.GetFinderView(((IMetadataStruct)value).Name);
				break;
			}
		}
		return result;
	}

	public static IMethodInstance GetDefaultMethod(IEntity entity, MethodInstanceType methodInstanceType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		IMethodInstance val = null;
		if ((int)methodInstanceType == 13)
		{
			val = (IMethodInstance)(object)GetDefaultAssociation(entity);
		}
		else
		{
			foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)entity).GetMethodInstances(methodInstanceType)).Values)
			{
				if (value.IsDefault)
				{
					val = value;
					break;
				}
				if (val == null)
				{
					val = value;
				}
			}
		}
		return val;
	}

	public static IAssociation GetDefaultAssociation(IEntity entity)
	{
		IAssociation val = null;
		foreach (IAssociation value in ((IReadOnlyDictionary<string, IAssociation>)(object)entity.GetDestinationAssociations()).Values)
		{
			if (((IMethodInstance)value).IsDefault)
			{
				val = value;
				break;
			}
			if (val == null)
			{
				val = value;
			}
		}
		return val;
	}

	public static BdcService GetBdcService()
	{
		SPFarm local = SPFarm.Local;
		return local.Services.GetValue<BdcService>();
	}

	public static BdcServiceApplication GetBdcServiceApplication(string serviceAppName)
	{
		if (string.IsNullOrEmpty(serviceAppName))
		{
			throw new ArgumentNullException("serviceAppName");
		}
		BdcService bdcService = GetBdcService();
		return bdcService.Applications.GetValue<BdcServiceApplication>(serviceAppName);
	}

	public static BdcServiceProxy GetBdcServiceProxy()
	{
		SPFarm local = SPFarm.Local;
		return local.ServiceProxies.GetValue<BdcServiceProxy>();
	}

	public static BdcServiceApplicationProxy GetBdcServiceApplicationProxy(string serviceAppName)
	{
		if (string.IsNullOrEmpty(serviceAppName))
		{
			throw new ArgumentNullException("serviceAppName");
		}
		BdcServiceProxy bdcServiceProxy = GetBdcServiceProxy();
		return bdcServiceProxy.ApplicationProxies.GetValue<BdcServiceApplicationProxy>(serviceAppName);
	}

	public static object ChangeValueType(string value, Type destinationType, IFormatProvider culture)
	{
		if (destinationType.IsGenericType && !destinationType.ContainsGenericParameters)
		{
			Type genericTypeDefinition = destinationType.GetGenericTypeDefinition();
			if (genericTypeDefinition == typeof(Nullable<>))
			{
				if (string.IsNullOrEmpty(value))
				{
					return null;
				}
				destinationType = destinationType.GetGenericArguments()[0];
			}
		}
		if (destinationType == typeof(Guid))
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new InvalidCastException();
			}
			return new Guid(value);
		}
		if (destinationType.IsEnum)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new InvalidCastException();
			}
			try
			{
				return Enum.Parse(destinationType, value, ignoreCase: true);
			}
			catch (ArgumentException)
			{
				throw new InvalidCastException();
			}
		}
		return Convert.ChangeType(value, destinationType, culture);
	}

	public static string GetMappedUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return url;
		}
		int num = url.IndexOf('?');
		string text;
		if (num == -1)
		{
			text = null;
		}
		else
		{
			text = url.Substring(num);
			url = url.Substring(0, num);
		}
		SPFarm local = SPFarm.Local;
		SPSite site = SPContext.Current.Site;
		url = local.AlternateUrlCollections.SerializeUrlForStorage(url);
		url = local.AlternateUrlCollections.DeserializeUrlFromStorage(url, site.Zone);
		url = SPHttpUtility.UrlPathDecode(url, allowHashParameter: true);
		if (text != null)
		{
			return url + text;
		}
		return url;
	}

	internal static void FillValues(IView view, IFieldValueDictionary fields, IDictionary values)
	{
		foreach (DictionaryEntry value2 in values)
		{
			string text = value2.Key as string;
			object value = value2.Value;
			object obj = null;
			ITypeDescriptor typeDescriptorByDotNotation = FieldValueHelpers.GetTypeDescriptorByDotNotation(view, text);
			if (!typeDescriptorByDotNotation.ContainsReadOnly)
			{
				Type dotNetType = typeDescriptorByDotNotation.GetParameter().TypeReflector.GetDotNetType(typeDescriptorByDotNotation);
				if (dotNetType != null)
				{
					obj = ChangeType(value, dotNetType, CultureInfo.CurrentCulture);
				}
				fields[text] = obj;
			}
		}
	}

	public static string GetAccessDeniedErrorString(AuthenticationException bdcAuthenticationException, bool displayCredentialsLink, bool redirect, bool openInNewWindow)
	{
		string result = null;
		if (bdcAuthenticationException != null)
		{
			string text = null;
			if (displayCredentialsLink && bdcAuthenticationException.CredentialEntryUrl != null)
			{
				string text2 = GetFullCredentialsUrl(bdcAuthenticationException);
				if (!string.IsNullOrEmpty(text2))
				{
					if (!redirect)
					{
						text2 += "&Redirect=false";
					}
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<a href=\"");
					stringBuilder.Append(text2);
					if (openInNewWindow)
					{
						stringBuilder.Append("\" target=\"_blank");
					}
					stringBuilder.Append("\">");
					stringBuilder.Append(SPEncode.HtmlEncode(SPResource.GetString("BusinessData_InvalidCredentials_Url")));
					stringBuilder.Append("</a>");
					text = stringBuilder.ToString();
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = SPEncode.HtmlEncode(SPResource.GetString("BusinessData_InvalidCredentials_NoUrl"));
			}
			result = string.Format(CultureInfo.CurrentUICulture, SPEncode.HtmlEncode(SPResource.GetString("BusinessData_InvalidCredentials_15")), new object[1] { text });
		}
		return result;
	}

	public static string GetAccessDeniedErrorString(AuthenticationException bdcAuthenticationException, bool displayCredentialsLink)
	{
		return GetAccessDeniedErrorString(bdcAuthenticationException, displayCredentialsLink, redirect: true, openInNewWindow: false);
	}

	public static string GetFullCredentialsUrl(AuthenticationException bdcAuthenticationException)
	{
		string text = null;
		if (bdcAuthenticationException != null && bdcAuthenticationException.CredentialEntryUrl != null)
		{
			if (bdcAuthenticationException.CredentialEntryUrl.IsAbsoluteUri)
			{
				text = bdcAuthenticationException.CredentialEntryUrl.AbsoluteUri;
			}
			else if (!string.IsNullOrEmpty(bdcAuthenticationException.CredentialEntryUrl.ToString()))
			{
				string text2 = bdcAuthenticationException.CredentialEntryUrl.ToString();
				if (text2.StartsWith(SPUtility.WebRelativeUrlPrefix, StringComparison.OrdinalIgnoreCase))
				{
					text2 = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text2);
					text = SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, text2);
				}
				else
				{
					text2 = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text2);
					text = SPUrlUtility.CombineUrl(SPContext.Current.Site.Url, text2);
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			text = GetMappedUrl(text);
		}
		return text;
	}

	private static string BuildActionRedirectorUrl(string parentEntityNamespace, string parentEntityName, string parentLobSystemInstanceName, string parentSpecificFinderName, string parentAssociationName, string entityNamespace, string entityName, string lobSystemInstanceName, string actionName, string itemId, bool prepareForItemId)
	{
		string text = null;
		text = "/" + SPUtility.ContextLayoutsFolder + "/ActionRedirect.aspx?";
		if (!string.IsNullOrEmpty(parentEntityNamespace) && !string.IsNullOrEmpty(parentEntityName) && !string.IsNullOrEmpty(parentLobSystemInstanceName) && !string.IsNullOrEmpty(parentSpecificFinderName) && !string.IsNullOrEmpty(parentAssociationName))
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}ParentEntityNamespace={1}&ParentEntityName={2}&ParentLobSystemInstanceName={3}&ParentSpecificFinderName={4}&ParentAssociationName={5}&", text, SPEncode.UrlEncode(parentEntityNamespace), SPEncode.UrlEncode(parentEntityName), SPEncode.UrlEncode(parentLobSystemInstanceName), SPEncode.UrlEncode(parentSpecificFinderName), SPEncode.UrlEncode(parentAssociationName));
		}
		text = string.Format(CultureInfo.InvariantCulture, "{0}EntityNamespace={1}&EntityName={2}&LOBSystemInstanceName={3}", text, SPEncode.UrlEncode(entityNamespace), SPEncode.UrlEncode(entityName), SPEncode.UrlEncode(lobSystemInstanceName));
		if (!string.IsNullOrEmpty(actionName))
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}&ActionName={1}", new object[2]
			{
				text,
				SPEncode.UrlEncode(actionName)
			});
		}
		if (!string.IsNullOrEmpty(itemId))
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}&ItemID={1}", new object[2]
			{
				text,
				SPEncode.UrlEncode(itemId)
			});
		}
		else if (prepareForItemId)
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}&ItemID=", new object[1] { text });
		}
		return text;
	}

	internal static string BuildActionRedirectorUrl(string entityNamespace, string entityName, string lobSystemInstanceName, string actionName, string itemId, bool prepareForItemId)
	{
		return BuildActionRedirectorUrl(null, null, null, null, null, entityNamespace, entityName, lobSystemInstanceName, actionName, itemId, prepareForItemId);
	}

	internal static string BuildActionRedirectorUrlForAssociatedEntityInstance(string parentEntityNamespace, string parentEntityName, string parentLobSystemInstanceName, string parentSpecificFinderName, string parentAssociationName, string entityNamespace, string entityName, string lobSystemInstanceName, string actionName, string itemId, bool prepareForItemId)
	{
		return BuildActionRedirectorUrl(parentEntityNamespace, parentEntityName, parentLobSystemInstanceName, parentSpecificFinderName, parentAssociationName, entityNamespace, entityName, lobSystemInstanceName, actionName, itemId, prepareForItemId);
	}

	internal static bool CheckSupportedAuthConfiguration(ILobSystemInstance lobSystemInstance)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected I4, but got Unknown
		bool result = false;
		if (lobSystemInstance != null)
		{
			ILobSystem lobSystem = lobSystemInstance.GetLobSystem();
			if (lobSystem != null)
			{
				SystemType systemType = ((ILobSystemStruct)lobSystem).SystemType;
				SystemType val = systemType;
				switch (val - 1)
				{
				case 5:
					result = true;
					break;
				case 8:
					result = true;
					break;
				case 9:
					result = CheckSupportedAuthConfiguration(lobSystemInstance, "ODataServiceAuthenticationMode", new string[4]
					{
						ODataAuthenticationMode.RevertToSelf.ToString(),
						ODataAuthenticationMode.Credentials.ToString(),
						ODataAuthenticationMode.WindowsCredentials.ToString(),
						ODataAuthenticationMode.DigestCredentials.ToString()
					}, checkConnectionSettingsProperty: true);
					break;
				case 0:
					result = CheckSupportedAuthConfiguration(lobSystemInstance, "AuthenticationMode", new string[3]
					{
						DbAuthenticationMode.RevertToSelf.ToString(),
						DbAuthenticationMode.RdbCredentials.ToString(),
						DbAuthenticationMode.WindowsCredentials.ToString()
					});
					break;
				case 7:
					result = CheckSupportedAuthConfiguration(lobSystemInstance, "WcfAuthenticationMode", new string[4]
					{
						WcfAuthenticationMode.RevertToSelf.ToString(),
						WcfAuthenticationMode.Credentials.ToString(),
						WcfAuthenticationMode.WindowsCredentials.ToString(),
						WcfAuthenticationMode.DigestCredentials.ToString()
					});
					break;
				case 1:
					result = CheckSupportedAuthConfiguration(lobSystemInstance, "WebServiceAuthenticationMode", new string[3]
					{
						HttpAuthenticationMode.RevertToSelf.ToString(),
						HttpAuthenticationMode.Credentials.ToString(),
						HttpAuthenticationMode.WindowsCredentials.ToString()
					});
					break;
				}
			}
		}
		return result;
	}

	private static bool CheckSupportedAuthConfiguration(ILobSystemInstance lobSystemInstance, string propertyName, string[] acceptablePropertyValues)
	{
		return CheckSupportedAuthConfiguration(lobSystemInstance, propertyName, acceptablePropertyValues, checkConnectionSettingsProperty: false);
	}

	private static bool CheckSupportedAuthConfiguration(ILobSystemInstance lobSystemInstance, string propertyName, string[] acceptablePropertyValues, bool checkConnectionSettingsProperty)
	{
		bool result = false;
		INamedPropertyDictionary properties = ((IMetadataObject)lobSystemInstance).GetProperties();
		if (properties != null)
		{
			string text = null;
			if (checkConnectionSettingsProperty && ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("ODataConnectionSettingsId"))
			{
				string text2 = ((IReadOnlyDictionary<string, object>)(object)properties)["ODataConnectionSettingsId"] as string;
				if (!string.IsNullOrEmpty(text2))
				{
					text = ODataConnectionSettingsUtil.GetODataConnectionSettings(text2).AuthenticationMode.ToString();
				}
			}
			else if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey(propertyName))
			{
				text = ((IReadOnlyDictionary<string, object>)(object)properties)[propertyName] as string;
			}
			if (text != null)
			{
				foreach (string value in acceptablePropertyValues)
				{
					if (text.Equals(value, StringComparison.OrdinalIgnoreCase))
					{
						result = true;
						break;
					}
				}
			}
		}
		return result;
	}

	internal static object IfDateTimeConvertToString(object val)
	{
		object result = val;
		if (val is DateTime dateTime)
		{
			result = dateTime.ToString("u", CultureInfo.InvariantCulture);
		}
		return result;
	}
}
