using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.EvaluatorModeProvisioning;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class BdcUtility
{
	internal static class BdcAccessorMatchValidators
	{
		public static bool ValidateEntitySecurity(IMetadataObject metadataObject)
		{
			IEntity val = (IEntity)(object)((metadataObject is IEntity) ? metadataObject : null);
			if (val == null)
			{
				return true;
			}
			return ((IAccessControlledMetadataObject)val).GetAccessControlList().AccessCheck((BdcRights)16);
		}

		public static bool ValidateFindSpecificExistence(IMetadataObject metadataObject)
		{
			IEntity val = (IEntity)(object)((metadataObject is IEntity) ? metadataObject : null);
			if (val == null)
			{
				return true;
			}
			return ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)val).GetMethodInstances((MethodInstanceType)2)).Count > 0;
		}

		public static bool ValidateFinderExistence(IMetadataObject metadataObject)
		{
			IEntity val = (IEntity)(object)((metadataObject is IEntity) ? metadataObject : null);
			if (val == null)
			{
				return true;
			}
			return ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)val).GetMethodInstances((MethodInstanceType)1)).Count > 0;
		}

		public static bool ValidateDestinationAssociationExistence(IMetadataObject metadataObject)
		{
			IEntity val = (IEntity)(object)((metadataObject is IEntity) ? metadataObject : null);
			if (val == null)
			{
				return true;
			}
			if (((IReadOnlyCollection<KeyValuePair<string, IAssociation>>)(object)val.GetDestinationAssociations()).Count != 0)
			{
				return true;
			}
			return false;
		}

		public static bool ValidateFindSpecificOrFindFilteredExistence(IMetadataObject metadataObject)
		{
			IEntity val = (IEntity)(object)((metadataObject is IEntity) ? metadataObject : null);
			if (val == null)
			{
				return true;
			}
			if (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)val).GetMethodInstances((MethodInstanceType)2)).Count <= 0)
			{
				return ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)val).GetMethodInstances((MethodInstanceType)1)).Count > 0;
			}
			return true;
		}

		public static bool ValidateSingleIdentifierExistence(IMetadataObject metadataObject)
		{
			IEntity val = (IEntity)(object)((metadataObject is IEntity) ? metadataObject : null);
			if (val == null)
			{
				return true;
			}
			if (val.GetIdentifierCount() == 1)
			{
				return true;
			}
			return false;
		}
	}

	private const string O12LobSystemInstanceUpgradedPropertyName = "__Upgraded";

	private const char separator = ' ';

	private const string AllLobSystemsWildCard = "*";

	internal const string EntityNameParameterName = "EntityName";

	internal const string EntityNamespaceParameterName = "EntityNamespace";

	internal const string LobSystemInstanceNameParameterName = "LOBSystemInstanceName";

	internal const string ActionNameParameterName = "ActionName";

	internal const string ItemIdParameterName = "ItemID";

	public static IMetadataCatalog GetMetadataCatalog()
	{
		IMetadataCatalog val = null;
		BdcService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<BdcService>(string.Empty);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1714435128u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "Failed to determine a BdcService object in the current set of services.");
		}
		else
		{
			val = (IMetadataCatalog)(object)value.GetDatabaseBackedMetadataCatalog(SPServiceContext.Current);
			if (val == null)
			{
				ULS.SendTraceTag(1714435129u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "Failed to determine a default metadata catalog using the current service context from the BdcService \"{0}\".", ((SPPersistedObject)value).Name);
			}
		}
		return val;
	}

	public static IEntityInstance FindEntity(IEntity entity, string finderName, string key, ILobSystemInstance lobSystemInstance)
	{
		object[] userValues = new object[1] { key };
		return FindEntity(entity, finderName, userValues, lobSystemInstance);
	}

	public static IEntityInstance FindEntity(IEntity entity, string finderName, object[] userValues, ILobSystemInstance lobSystemInstance)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		IIdentifierCollection identifiers = entity.GetIdentifiers();
		Exception ex = null;
		try
		{
			Identity val = null;
			object[] array = new object[((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count];
			for (int i = 0; i < ((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count; i = checked(i + 1))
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
			return entity.FindSpecific(val, finderName, lobSystemInstance, false);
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
			string text2 = string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)6145), new object[1] { ex.ToString() });
			ULS.SendTraceTag(962884460u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, text2);
			throw new ObjectNotFoundException(text2, ex);
		}
		return null;
	}

	public static object ChangeType(string value, Type destinationType, IFormatProvider culture)
	{
		bool flag = value == null || value.GetType() == typeof(string);
		string text = (flag ? value : null);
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

	public static string GetLocalizedName(IFilter filter)
	{
		if (!((IMetadataObject)filter.FilterDescriptor).ContainsLocalizedDisplayName())
		{
			return ((IMetadataObject)filter.FilterDescriptor).GetDefaultDisplayName();
		}
		return ((IMetadataObject)filter.FilterDescriptor).GetLocalizedDisplayName();
	}

	public static IEntity GetEntity(IMetadataCatalog catalog, string entityNamespace, string entityName)
	{
		return catalog.GetEntity(entityNamespace, entityName);
	}

	public static IEntity GetEntity(IMetadataCatalog catalog, IEntityWebPart webPart)
	{
		//IL_003e: Expected O, but got Unknown
		IEntity val = null;
		if (webPart.EntityId > 0)
		{
			DatabaseBackedMetadataCatalog val2 = (DatabaseBackedMetadataCatalog)(object)((catalog is DatabaseBackedMetadataCatalog) ? catalog : null);
			if (val2 != null)
			{
				IEntity val3 = null;
				try
				{
					IMetadataObject byId = val2.GetById(checked((uint)webPart.EntityId), typeof(IEntity));
					val3 = (IEntity)(object)((byId is IEntity) ? byId : null);
				}
				catch (MetadataObjectNotFoundException ex)
				{
					MetadataObjectNotFoundException ex2 = ex;
					ULS.SendTraceTag(1717909872u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "IEntity could not  be retrieved using the MetadataObjectId. EntityId: " + webPart.EntityId.ToString(CultureInfo.InvariantCulture) + ". Error: " + ((object)ex2).ToString());
				}
				if (val3 != null && ((IDataClass)val3).Namespace == webPart.EntityNamespace && ((IMetadataStruct)val3).Name == webPart.EntityName)
				{
					val = val3;
				}
			}
		}
		if (val == null)
		{
			val = GetEntity(catalog, webPart.EntityNamespace, webPart.EntityName);
		}
		return val;
	}

	public static ILobSystemInstance GetLobSystemInstance(IMetadataCatalog catalog, string entityNamespace, string entityName, string lobSystemInstanceName)
	{
		ILobSystemInstance result = null;
		IEntity entity = GetEntity(catalog, entityNamespace, entityName);
		if (entity != null)
		{
			result = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)entity).GetLobSystem().GetLobSystemInstances())[lobSystemInstanceName];
		}
		return result;
	}

	public static string GetItemIdFromIdentity(string identityString)
	{
		string result = null;
		object[] identifierValuesFromIdentity = GetIdentifierValuesFromIdentity(identityString);
		if (identifierValuesFromIdentity != null && identifierValuesFromIdentity.Length > 0)
		{
			result = EntityInstanceIdEncoder.EncodeEntityInstanceId(identifierValuesFromIdentity);
		}
		return result;
	}

	public static object[] GetIdentifierValuesFromIdentity(string identityString)
	{
		object[] result = null;
		if (!string.IsNullOrEmpty(identityString))
		{
			Identity val = null;
			try
			{
				val = Identity.Deserialize(identityString);
				if (val != null)
				{
					result = val.GetIdentifierValues();
				}
			}
			catch (Exception)
			{
				result = null;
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

	public static ILobSystem GetLobSystemOfInstanceBeforeUpgrade(string lobSystemInstanceName)
	{
		ILobSystem val = null;
		foreach (ILobSystem value in ((IReadOnlyDictionary<string, ILobSystem>)(object)GetMetadataCatalog().GetLobSystems("*")).Values)
		{
			foreach (ILobSystemInstance value2 in ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)value.GetLobSystemInstances()).Values)
			{
				if (((IMetadataStruct)value2).Name == lobSystemInstanceName && CheckPropertyValue((IMetadataObject)(object)value2, "__Upgraded", typeof(bool), true))
				{
					val = value;
					break;
				}
			}
			if (val != null)
			{
				break;
			}
		}
		return val;
	}

	public static string GetActionRedirectUrl(IEntityWebPart webPart, string actionName, string itemId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (webPart != null)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, SPUtility.GetWebLayoutsFolder(SPContext.Current.Web) + "ActionRedirect.aspx?{0}={1}&{2}={3}&{4}={5}", "EntityNamespace", HttpUtility.UrlEncode(webPart.EntityNamespace), "EntityName", HttpUtility.UrlEncode(webPart.EntityName), "LOBSystemInstanceName", HttpUtility.UrlEncode(webPart.LobSystemInstanceName)));
			if (!string.IsNullOrEmpty(actionName))
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "&{0}={1}", new object[2]
				{
					"ActionName",
					HttpUtility.UrlEncode(actionName)
				}));
			}
			if (!string.IsNullOrEmpty(itemId))
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "&{0}={1}", new object[2]
				{
					"ItemID",
					HttpUtility.UrlEncode(itemId)
				}));
			}
		}
		return stringBuilder.ToString();
	}

	public static bool HasTimeBombDetonatedForBdcWebParts()
	{
		if (!OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.SearchServer))
		{
			return Licensing.HasExpired;
		}
		return false;
	}

	public static string ConstructErrorMessage(Exception ex, ILobSystemInstance sysInst, IEntity entity, bool execution, bool displayCredentialsLink)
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
			ULS.SendTraceTag(962884461u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in BdcUtility.ConstructErrorMessage " + ((object)ex3).ToString());
		}
		catch (Exception ex4)
		{
			ULS.SendExceptionTag(962884462u, ULSCat.msoulscat_SPS_BusinessData, ex4);
		}
		return ConstructErrorMessage(ex, systemName, entityName, execution, displayCredentialsLink);
	}

	public static string ConstructErrorMessage(Exception ex, string systemName, string entityName, bool execution, bool displayCredentialsLink)
	{
		string empty = string.Empty;
		AuthenticationException ex2 = null;
		if (string.IsNullOrEmpty(systemName))
		{
			systemName = SPResource.GetString("BDCSystemText", new object[0]);
		}
		if (string.IsNullOrEmpty(entityName))
		{
			entityName = SPResource.GetString("BDCEntityText", new object[0]);
		}
		if (ex is AccessDeniedException)
		{
			empty = SPResource.GetString("BDCAccessDeniedError", new object[0]);
		}
		else if (ex is ObjectNotFoundException)
		{
			empty = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCItemNotFoundError", new object[0]), new object[1] { SPEncode.HtmlEncode(systemName) });
		}
		else if (ex is MetadataObjectNotFoundException)
		{
			empty = SPResource.GetString("BDCMetaDataObjectNotFoundError", new object[0]);
		}
		else if (ex is MetadataException)
		{
			empty = SPResource.GetString("BDCMetaDataError", new object[0]);
		}
		else if ((ex2 = (AuthenticationException)(object)((ex is AuthenticationException) ? ex : null)) != null)
		{
			empty = GetAccessDeniedErrorString(ex2, displayCredentialsLink);
		}
		else if (ex is CannotConnectException)
		{
			empty = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCCannotConnectError", new object[0]), new object[1] { SPEncode.HtmlEncode(systemName) });
		}
		else
		{
			ULS.SendExceptionTag(962884463u, ULSCat.msoulscat_SPS_BusinessData, ex);
			empty = ((!execution) ? SPResource.GetString("BDCUnknownError", new object[0]) : string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCGenericExecutionError", new object[0]), new object[1] { SPEncode.HtmlEncode(systemName) }));
		}
		empty = AppendCorrelationIdLine(empty);
		if (ex is RuntimeException)
		{
			empty = empty + "<br/>" + SPEncode.HtmlEncode(ex.Message);
		}
		return empty.ToString();
	}

	public static string AppendCorrelationIdLine(string message)
	{
		string text = message + "<br/>";
		if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
		{
			return text + ULS.CorrelationGetVisibleID().ToString() + SPResource.GetString("ErrorPageRequestGuid", new object[0]);
		}
		return text + SPResource.GetString("ErrorPageRequestGuid", new object[0]) + ULS.CorrelationGetVisibleID().ToString();
	}

	public static string GetAccessDeniedErrorString(AuthenticationException bdcAuthenticationException, bool displayCredentialsLink)
	{
		string result = null;
		if (bdcAuthenticationException != null)
		{
			string text = null;
			if (displayCredentialsLink && bdcAuthenticationException.CredentialEntryUrl != null)
			{
				string text2 = null;
				if (bdcAuthenticationException.CredentialEntryUrl.IsAbsoluteUri)
				{
					text2 = bdcAuthenticationException.CredentialEntryUrl.AbsoluteUri;
				}
				else
				{
					string text3 = bdcAuthenticationException.CredentialEntryUrl.ToString();
					if (!string.IsNullOrEmpty(text3))
					{
						if (text3.StartsWith(SPUtility.WebRelativeUrlPrefix, StringComparison.OrdinalIgnoreCase))
						{
							text3 = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text3);
							text2 = SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, text3);
						}
						else
						{
							text3 = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text3);
							text2 = SPUrlUtility.CombineUrl(SPContext.Current.Site.Url, text3);
						}
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					text2 = GetMappedUrl(text2);
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<a href=\"");
					stringBuilder.Append(text2);
					stringBuilder.Append("\">");
					stringBuilder.Append(SPEncode.HtmlEncode(SPResource.GetString("BusinessData_InvalidCredentials_Url", new object[0])));
					stringBuilder.Append("</a>");
					text = stringBuilder.ToString();
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = SPEncode.HtmlEncode(SPResource.GetString("BusinessData_InvalidCredentials_NoUrl", new object[0]));
			}
			result = string.Format(CultureInfo.CurrentUICulture, SPEncode.HtmlEncode(SPResource.GetString("BusinessData_InvalidCredentials", new object[0])), new object[1] { text });
		}
		return result;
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
		url = ServerApplication.GetCanonicalUrl(url);
		url = ServerApplication.GetMappedUrl(url);
		url = SPHttpUtility.UrlPathDecode(url, true);
		if (text != null)
		{
			return url + text;
		}
		return url;
	}

	public static bool AreStringsEquivalent(string left, string right)
	{
		bool result = false;
		if (string.IsNullOrEmpty(left) && string.IsNullOrEmpty(right))
		{
			result = true;
		}
		else if (left == right)
		{
			result = true;
		}
		return result;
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

	public static string CombineStrings(string[] strings)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		checked
		{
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
	}

	public static string[] SplitStrings(string combinedEncoded)
	{
		string[] array = null;
		ArrayList arrayList = new ArrayList();
		checked
		{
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
					if (!int.TryParse(array2[array2.Length - 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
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
	}

	public static IView GetDefaultView(IEntity entity)
	{
		return GetDefaultView(entity, (MethodInstanceType)1);
	}

	public static IView GetDefaultView(IEntity entity, MethodInstanceType methodInstanceType)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		IView result = null;
		INamedMethodInstanceDictionary methodInstances = ((IDataClass)entity).GetMethodInstances(methodInstanceType);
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

	public static bool ShouldDisplayFieldByDefault(IField field, string hideByDefaultPropertyName)
	{
		return ShouldDisplayFieldByDefault(field, hideByDefaultPropertyName, null);
	}

	public static bool ShouldDisplayFieldByDefault(IField field, string hideByDefaultPropertyName, IView view)
	{
		bool result = false;
		if (field != null)
		{
			ITypeDescriptor typeDescriptor = field.TypeDescriptor;
			if (string.IsNullOrEmpty(hideByDefaultPropertyName) || !CheckPropertyValue((IMetadataObject)(object)typeDescriptor, hideByDefaultPropertyName, typeof(bool), true))
			{
				if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)typeDescriptor).GetProperties()).ContainsKey("ComplexFormatting"))
				{
					result = true;
				}
				else
				{
					Type type = null;
					type = ((view == null) ? typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor) : view.GetType(((IMetadataStruct)typeDescriptor).Name));
					if (type != null && type != typeof(byte[]) && type != typeof(char[]))
					{
						result = true;
					}
				}
			}
		}
		return result;
	}
}
