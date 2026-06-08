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

namespace Microsoft.SharePoint
{
	// Token: 0x020023FC RID: 9212
	internal class BdcClientUtil
	{
		// Token: 0x17006C64 RID: 27748
		// (get) Token: 0x060169D4 RID: 92628 RVA: 0x008A4C74 File Offset: 0x008A2E74
		public static IMetadataCatalog MetadataCatalog
		{
			get
			{
				IMetadataCatalog metadataCatalog = null;
				BdcService value = SPFarm.Local.Services.GetValue<BdcService>(string.Empty);
				if (value == null)
				{
					ULS.SendTraceTag(1680880243U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "Failed to determine a BdcService object in the current set of services.");
				}
				else
				{
					metadataCatalog = value.GetDatabaseBackedMetadataCatalog(SPServiceContext.Current);
					if (metadataCatalog == null)
					{
						ULS.SendTraceTag(1680880244U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "Failed to determine a default metadata catalog using the current service context from the BdcService \"{0}\".", new object[] { value.Name });
					}
				}
				return metadataCatalog;
			}
		}

		// Token: 0x060169D5 RID: 92629 RVA: 0x008A4CF0 File Offset: 0x008A2EF0
		public static IMetadataCatalog GetMetadataCatalog(SPSite site)
		{
			IMetadataCatalog metadataCatalog = null;
			BdcService value = SPFarm.Local.Services.GetValue<BdcService>(string.Empty);
			if (value == null)
			{
				ULS.SendTraceTag(1680880245U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "Failed to determine a BdcService object in the current set of services.");
			}
			else
			{
				SPServiceContext context = SPServiceContext.GetContext(site);
				metadataCatalog = value.GetDatabaseBackedMetadataCatalog(context);
				if (metadataCatalog == null)
				{
					ULS.SendTraceTag(1680880246U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "Failed to determine a default metadata catalog from the BdcService \"{0}\" using the service context retrieved from the site collection at URL \"{1}\".", new object[] { value.Name, site.Url });
				}
			}
			return metadataCatalog;
		}

		// Token: 0x060169D6 RID: 92630 RVA: 0x008A4D78 File Offset: 0x008A2F78
		public static IMetadataCatalog GetFileBackedMetadataCatalog(SPWeb webContext, string metadataCatalogFileUrl = null)
		{
			if (metadataCatalogFileUrl == null)
			{
				metadataCatalogFileUrl = SPUrlUtility.CombineUrl("BusinessDataMetadataCatalog", "BDCMetadata.bdcm");
			}
			SPFile file = webContext.GetFile(metadataCatalogFileUrl);
			if (file == null || !file.Exists)
			{
				string @string = SPResource.GetString("MetadataCatalogFileNotAvailable", new object[]
				{
					metadataCatalogFileUrl,
					(webContext != null) ? webContext.Url : string.Empty
				});
				throw new SPException(@string);
			}
			if (BdcClientUtil.s_appBdcMetadataCatalogCache.ContainsKey(webContext.ID) && BdcClientUtil.s_appBdcMetadataCatalogCache[webContext.ID].AppBdcModelVersion == file.DocVersion)
			{
				return BdcClientUtil.s_appBdcMetadataCatalogCache[webContext.ID];
			}
			FileBackedMetadataCatalog fileBackedMetadataCatalog = new FileBackedMetadataCatalog(webContext);
			using (Stream stream = file.OpenBinaryStream(SPOpenBinaryOptions.None))
			{
				using (XmlReader xmlReader = XmlReader.Create(stream))
				{
					ParseContext parseContext = new ParseContext();
					fileBackedMetadataCatalog.ImportPackage(xmlReader, parseContext, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties);
				}
			}
			if (webContext.IsAppWeb)
			{
				fileBackedMetadataCatalog.AppBdcModelVersion = file.DocVersion;
				BdcClientUtil.s_appBdcMetadataCatalogCache[webContext.ID] = fileBackedMetadataCatalog;
			}
			return fileBackedMetadataCatalog;
		}

		// Token: 0x060169D7 RID: 92631 RVA: 0x008A4EA8 File Offset: 0x008A30A8
		public static bool IsAppScopedRequestContext(IMetadataCatalog metadataCatalog, out string appIdentifier)
		{
			bool flag = false;
			appIdentifier = null;
			if (SPAppRequestContext.Current != null)
			{
				flag = true;
				appIdentifier = SPAppRequestContext.Current.AppIdentifier;
			}
			else
			{
				FileBackedMetadataCatalog fileBackedMetadataCatalog = metadataCatalog as FileBackedMetadataCatalog;
				if (fileBackedMetadataCatalog != null && fileBackedMetadataCatalog.AppInstance != null)
				{
					flag = true;
					appIdentifier = fileBackedMetadataCatalog.AppInstance.AppPrincipalId;
				}
			}
			return flag;
		}

		// Token: 0x060169D8 RID: 92632 RVA: 0x008A4F80 File Offset: 0x008A3180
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
				if (appInstance != null)
				{
					string parentWebUrl = string.Empty;
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using (SPSite spsite = new SPSite(appInstance.SiteId))
						{
							using (SPWeb spweb = spsite.OpenWeb(appInstance.WebId))
							{
								parentWebUrl = spweb.Url;
							}
						}
					});
					SPAppUsageUtility.LogEvent(appInstance.SiteId, appInstance.WebId, appInstance.App.ProductId, appInstance.Id, AppUsageEventId.RunTimeError, error, parentWebUrl);
					return;
				}
			}
			else
			{
				SPTenantLogUtility.WriteLogEntry(1001, 1, error);
			}
		}

		// Token: 0x060169D9 RID: 92633 RVA: 0x008A5100 File Offset: 0x008A3300
		public static void LogBcsErrorToUsageProvider(IMetadataCatalog catalog, string error)
		{
			string empty = string.Empty;
			bool flag = BdcClientUtil.IsAppScopedRequestContext(catalog, out empty);
			FileBackedMetadataCatalog fileBackedMetadataCatalog = catalog as FileBackedMetadataCatalog;
			if (flag && fileBackedMetadataCatalog != null)
			{
				SPAppInstance appInstance = fileBackedMetadataCatalog.AppInstance;
				if (appInstance != null)
				{
					string parentWebUrl = string.Empty;
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using (SPSite spsite = new SPSite(appInstance.SiteId))
						{
							using (SPWeb spweb = spsite.OpenWeb(appInstance.WebId))
							{
								parentWebUrl = spweb.Url;
							}
						}
					});
					SPAppUsageUtility.LogEvent(appInstance.SiteId, appInstance.WebId, appInstance.App.ProductId, appInstance.Id, AppUsageEventId.RunTimeError, error, parentWebUrl);
					return;
				}
			}
			else
			{
				SPTenantLogUtility.WriteLogEntry(1001, 1, error);
			}
		}

		// Token: 0x060169DA RID: 92634 RVA: 0x008A51C8 File Offset: 0x008A33C8
		public static IEntityInstance FindEntity(IEntity entity, string finderName, string key, ILobSystemInstance lobSystemInstance)
		{
			object[] array = new object[] { key };
			return BdcClientUtil.FindEntity(entity, finderName, array, lobSystemInstance, new OperationMode(CacheUsage.Default));
		}

		// Token: 0x060169DB RID: 92635 RVA: 0x008A51F1 File Offset: 0x008A33F1
		public static IEntityInstance FindEntity(IEntity entity, string finderName, object[] userValues, ILobSystemInstance lobSystemInstance)
		{
			return BdcClientUtil.FindEntity(entity, finderName, userValues, lobSystemInstance, new OperationMode(CacheUsage.Default));
		}

		// Token: 0x060169DC RID: 92636 RVA: 0x008A5204 File Offset: 0x008A3404
		public static IEntityInstance FindEntity(IEntity entity, string finderName, string key, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			object[] array = new object[] { key };
			return BdcClientUtil.FindEntity(entity, finderName, array, lobSystemInstance, operationMode);
		}

		// Token: 0x060169DD RID: 92637 RVA: 0x008A522C File Offset: 0x008A342C
		public static IEntityInstance FindEntity(IEntity entity, string finderName, object[] userValues, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			IIdentifierCollection identifiers = entity.GetIdentifiers();
			Exception ex = null;
			try
			{
				Identity identity = null;
				object[] array = new object[identifiers.Count];
				int i = 0;
				while (i < identifiers.Count)
				{
					Type identifierType = identifiers[i].IdentifierType;
					string text = userValues[i] as string;
					if (text != null)
					{
						try
						{
							array[i] = BdcClientUtil.ChangeType(text, identifierType, CultureInfo.CurrentCulture);
							goto IL_006D;
						}
						catch (FormatException)
						{
							identity = Identity.Deserialize(text);
							goto IL_006D;
						}
					}
					goto IL_0059;
					IL_006D:
					i++;
					continue;
					IL_0059:
					array[i] = Convert.ChangeType(userValues[i], identifierType, CultureInfo.CurrentCulture);
					goto IL_006D;
				}
				if (identity == null)
				{
					identity = new Identity(array);
				}
				return entity.FindSpecific(identity, finderName, lobSystemInstance, operationMode);
			}
			catch (FormatException ex2)
			{
				ex = ex2;
			}
			catch (InvalidCastException ex3)
			{
				ex = ex3;
			}
			catch (OverflowException ex4)
			{
				ex = ex4;
			}
			catch (InvalidDataException ex5)
			{
				ex = ex5;
			}
			catch (ArgumentOutOfRangeException ex6)
			{
				ex = ex6;
			}
			if (ex != null)
			{
				ULS.SendTraceTag(2002937202U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "The query could not be executed because one or more identifier values could not be converted to the proper type. The exception was: " + ex.ToString());
				throw new ObjectNotFoundException("The query could not be executed because one or more identifier values could not be converted to the proper type.", ex);
			}
			return null;
		}

		// Token: 0x060169DE RID: 92638 RVA: 0x008A5374 File Offset: 0x008A3574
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
				else if (destinationType.IsEnum)
				{
					if (string.IsNullOrEmpty(text))
					{
						throw new InvalidCastException();
					}
					try
					{
						return Enum.Parse(destinationType, text, true);
					}
					catch (ArgumentException)
					{
						throw new InvalidCastException();
					}
				}
			}
			return Convert.ChangeType(value, destinationType, culture);
		}

		// Token: 0x060169DF RID: 92639 RVA: 0x008A545C File Offset: 0x008A365C
		public static string GetLocalizedName(IMetadataObject mdo)
		{
			if (mdo.ContainsLocalizedDisplayName())
			{
				return mdo.GetLocalizedDisplayName();
			}
			return mdo.GetDefaultDisplayName();
		}

		// Token: 0x060169E0 RID: 92640 RVA: 0x008A5473 File Offset: 0x008A3673
		public static string GetLocalizedName(IField field)
		{
			if (!field.ContainsLocalizedDisplayName)
			{
				return field.DefaultDisplayName;
			}
			return field.LocalizedDisplayName;
		}

		// Token: 0x060169E1 RID: 92641 RVA: 0x008A548A File Offset: 0x008A368A
		public static IEntity GetEntity(IMetadataCatalog catalog, string entityNamespace, string entityName)
		{
			return catalog.GetEntity(entityNamespace, entityName);
		}

		// Token: 0x060169E2 RID: 92642 RVA: 0x008A5494 File Offset: 0x008A3694
		public static ILobSystemInstance GetLobSystemInstance(IMetadataCatalog catalog, string entityNamespace, string entityName, string lobSystemInstanceName)
		{
			IEntity entity = null;
			return BdcClientUtil.GetLobSystemInstance(catalog, entityNamespace, entityName, lobSystemInstanceName, out entity);
		}

		// Token: 0x060169E3 RID: 92643 RVA: 0x008A54B0 File Offset: 0x008A36B0
		public static ILobSystemInstance GetLobSystemInstance(IMetadataCatalog catalog, string entityNamespace, string entityName, string lobSystemInstanceName, out IEntity entity)
		{
			ILobSystemInstance lobSystemInstance = null;
			entity = BdcClientUtil.GetEntity(catalog, entityNamespace, entityName);
			if (entity != null)
			{
				lobSystemInstance = entity.GetLobSystem().GetLobSystemInstances()[lobSystemInstanceName];
			}
			return lobSystemInstance;
		}

		// Token: 0x060169E4 RID: 92644 RVA: 0x008A54E4 File Offset: 0x008A36E4
		public static string ConstructErrorMessage(Exception ex)
		{
			return BdcClientUtil.ConstructErrorMessage(ex, string.Empty, string.Empty, true, null, true);
		}

		// Token: 0x060169E5 RID: 92645 RVA: 0x008A54FC File Offset: 0x008A36FC
		public static string ConstructErrorMessage(Exception ex, ILobSystemInstance sysInst, IEntity entity, bool execution)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			try
			{
				if (sysInst != null)
				{
					text = BdcClientUtil.GetLocalizedName(sysInst);
				}
				if (entity != null)
				{
					text2 = BdcClientUtil.GetLocalizedName(entity);
				}
			}
			catch (MetadataException ex2)
			{
				ULS.SendTraceTag(2002937203U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception in BdcClientUtil.ConstructErrorMessage " + ex2.ToString());
			}
			catch (Exception ex3)
			{
				ULS.SendExceptionTag(2002937204U, ULSCat.msoulscat_WSS_WebControls, ex3);
			}
			if (ex is MetadataException || ex is AccessDeniedException || ex is ObjectNotFoundException || ex is CannotConnectException)
			{
				return BdcClientUtil.ConstructErrorMessage(ex, text, text2, execution, null, true);
			}
			string empty = string.Empty;
			return BdcClientUtil.ConstructErrorMessage(ex, text, text2, execution, empty, true);
		}

		// Token: 0x060169E6 RID: 92646 RVA: 0x008A55C0 File Offset: 0x008A37C0
		public static string ConstructErrorMessage(Exception ex, string systemName, string entityName, bool execution)
		{
			return BdcClientUtil.ConstructErrorMessage(ex, systemName, entityName, execution, null, true);
		}

		// Token: 0x060169E7 RID: 92647 RVA: 0x008A55D0 File Offset: 0x008A37D0
		public static string ConstructErrorMessage(Exception ex, string systemName, string entityName, bool execution, string ssoCredentialUrl, bool sendWatsonIfNeeded)
		{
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
				return SPResource.GetString("BDCAccessDeniedError", new object[0]);
			}
			if (ex is ObjectNotFoundException)
			{
				return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCItemNotFoundError", new object[0]), new object[] { SPEncode.HtmlEncode(systemName) });
			}
			if (ex is MetadataObjectNotFoundException)
			{
				return SPResource.GetString("BDCMetaDataObjectNotFoundError", new object[0]);
			}
			if (ex is MetadataException)
			{
				return SPResource.GetString("BDCMetaDataError", new object[0]);
			}
			if (ex is CannotConnectException)
			{
				return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCCannotConnectError", new object[0]), new object[] { SPEncode.HtmlEncode(systemName) });
			}
			if (ex is global::System.Security.Authentication.AuthenticationException)
			{
				return BdcClientUtil.GetAccessDeniedErrorString(ssoCredentialUrl, systemName);
			}
			Win32Exception ex2;
			if ((ex2 = ex as Win32Exception) != null && ex2.NativeErrorCode == 1326)
			{
				return BdcClientUtil.GetAccessDeniedErrorString(ssoCredentialUrl, systemName);
			}
			if (sendWatsonIfNeeded)
			{
				ULS.SendExceptionTag(2002937208U, ULSCat.msoulscat_WSS_WebControls, ex);
			}
			else
			{
				ULS.SendTraceTag(1630889782U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, ex.ToString());
			}
			if (!execution)
			{
				return SPResource.GetString("BDCUnknownError", new object[0]);
			}
			if (!string.IsNullOrEmpty(ssoCredentialUrl))
			{
				return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCExecutionWithSsoCredsError", new object[0]), new object[]
				{
					SPEncode.HtmlEncode(systemName),
					ssoCredentialUrl
				});
			}
			return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCGenericExecutionError", new object[0]), new object[] { SPEncode.HtmlEncode(systemName) });
		}

		// Token: 0x060169E8 RID: 92648 RVA: 0x008A57A0 File Offset: 0x008A39A0
		private static string GetAccessDeniedErrorString(string ssoCredentialUrl, string systemName)
		{
			if (!string.IsNullOrEmpty(ssoCredentialUrl))
			{
				return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCSsoExpiredCredsError", new object[0]), new object[]
				{
					SPEncode.HtmlEncode(systemName),
					ssoCredentialUrl
				});
			}
			return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCSsoAccessDeniedError", new object[0]), new object[] { systemName });
		}

		// Token: 0x060169E9 RID: 92649 RVA: 0x008A580C File Offset: 0x008A3A0C
		public static bool CheckPropertyValue(IMetadataObject mdo, string propertyName, Type type, object value)
		{
			INamedPropertyDictionary properties = mdo.GetProperties();
			if (properties.ContainsKey(propertyName))
			{
				object obj = properties[propertyName];
				if (obj != null && obj.GetType() == type)
				{
					return obj.Equals(value);
				}
			}
			return false;
		}

		// Token: 0x060169EA RID: 92650 RVA: 0x008A584C File Offset: 0x008A3A4C
		public static bool FilterIsComparisonEqualsFilter(FilterBase filter)
		{
			ComparisonFilter comparisonFilter = filter as ComparisonFilter;
			return comparisonFilter != null && comparisonFilter.Operator == ComparisonFilter.Comparator.Equals;
		}

		// Token: 0x060169EB RID: 92651 RVA: 0x008A5870 File Offset: 0x008A3A70
		public static bool HasRenderer(IField field)
		{
			INamedPropertyDictionary properties = field.TypeDescriptor.GetProperties();
			return properties.ContainsKey("ComplexFormatting") || properties.ContainsKey("RendererDefinition");
		}

		// Token: 0x060169EC RID: 92652 RVA: 0x008A58A4 File Offset: 0x008A3AA4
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

		// Token: 0x060169ED RID: 92653 RVA: 0x008A5940 File Offset: 0x008A3B40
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
					string[] array2 = text.Split(new char[] { ' ' }, StringSplitOptions.None);
					int num = 0;
					if (array2 == null || !int.TryParse(array2[array2.Length - 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
					{
						throw new ArgumentException(string.Empty, "combinedEncoded");
					}
					int num2 = text.LastIndexOf(' ');
					string text2 = text.Substring(num, num2 - num);
					int length = text2.Length;
					int num3 = 0;
					int i = 0;
					while (i < length)
					{
						string text3 = array2[num3];
						int num4 = 1;
						if (text3 != null && text3.Length == 0)
						{
							arrayList.Add(null);
						}
						else
						{
							if (!int.TryParse(text3, NumberStyles.Integer, CultureInfo.InvariantCulture, out num4))
							{
								throw new ArgumentException(string.Empty, "combinedEncoded");
							}
							arrayList.Add(text2.Substring(i, num4 - 1));
						}
						i += num4;
						num3++;
					}
					array = new string[arrayList.Count];
					arrayList.CopyTo(array);
				}
				catch (Exception ex)
				{
					throw new ArgumentException(string.Empty, "combinedEncoded", ex);
				}
			}
			return array;
		}

		// Token: 0x060169EE RID: 92654 RVA: 0x008A5A88 File Offset: 0x008A3C88
		public static IView GetDefaultView(IEntity entity)
		{
			IView view = null;
			INamedMethodInstanceDictionary methodInstances = entity.GetMethodInstances(MethodInstanceType.Finder);
			foreach (IMethodInstance methodInstance in methodInstances.Values)
			{
				if (methodInstance.IsDefault)
				{
					view = entity.GetFinderView(methodInstance.Name);
					break;
				}
			}
			return view;
		}

		// Token: 0x060169EF RID: 92655 RVA: 0x008A5AF0 File Offset: 0x008A3CF0
		public static IMethodInstance GetDefaultMethod(IEntity entity, MethodInstanceType methodInstanceType)
		{
			IMethodInstance methodInstance = null;
			if (methodInstanceType == MethodInstanceType.AssociationNavigator)
			{
				methodInstance = BdcClientUtil.GetDefaultAssociation(entity);
			}
			else
			{
				foreach (IMethodInstance methodInstance2 in entity.GetMethodInstances(methodInstanceType).Values)
				{
					if (methodInstance2.IsDefault)
					{
						methodInstance = methodInstance2;
						break;
					}
					if (methodInstance == null)
					{
						methodInstance = methodInstance2;
					}
				}
			}
			return methodInstance;
		}

		// Token: 0x060169F0 RID: 92656 RVA: 0x008A5B60 File Offset: 0x008A3D60
		public static IAssociation GetDefaultAssociation(IEntity entity)
		{
			IAssociation association = null;
			foreach (IAssociation association2 in entity.GetDestinationAssociations().Values)
			{
				if (association2.IsDefault)
				{
					association = association2;
					break;
				}
				if (association == null)
				{
					association = association2;
				}
			}
			return association;
		}

		// Token: 0x060169F1 RID: 92657 RVA: 0x008A5BC0 File Offset: 0x008A3DC0
		public static BdcService GetBdcService()
		{
			SPFarm local = SPFarm.Local;
			return local.Services.GetValue<BdcService>();
		}

		// Token: 0x060169F2 RID: 92658 RVA: 0x008A5BE0 File Offset: 0x008A3DE0
		public static BdcServiceApplication GetBdcServiceApplication(string serviceAppName)
		{
			if (string.IsNullOrEmpty(serviceAppName))
			{
				throw new ArgumentNullException("serviceAppName");
			}
			BdcService bdcService = BdcClientUtil.GetBdcService();
			return bdcService.Applications.GetValue<BdcServiceApplication>(serviceAppName);
		}

		// Token: 0x060169F3 RID: 92659 RVA: 0x008A5C14 File Offset: 0x008A3E14
		public static BdcServiceProxy GetBdcServiceProxy()
		{
			SPFarm local = SPFarm.Local;
			return local.ServiceProxies.GetValue<BdcServiceProxy>();
		}

		// Token: 0x060169F4 RID: 92660 RVA: 0x008A5C34 File Offset: 0x008A3E34
		public static BdcServiceApplicationProxy GetBdcServiceApplicationProxy(string serviceAppName)
		{
			if (string.IsNullOrEmpty(serviceAppName))
			{
				throw new ArgumentNullException("serviceAppName");
			}
			BdcServiceProxy bdcServiceProxy = BdcClientUtil.GetBdcServiceProxy();
			return bdcServiceProxy.ApplicationProxies.GetValue<BdcServiceApplicationProxy>(serviceAppName);
		}

		// Token: 0x060169F5 RID: 92661 RVA: 0x008A5C68 File Offset: 0x008A3E68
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
			if (!(destinationType == typeof(Guid)))
			{
				if (destinationType.IsEnum)
				{
					if (string.IsNullOrEmpty(value))
					{
						throw new InvalidCastException();
					}
					try
					{
						return Enum.Parse(destinationType, value, true);
					}
					catch (ArgumentException)
					{
						throw new InvalidCastException();
					}
				}
				return Convert.ChangeType(value, destinationType, culture);
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new InvalidCastException();
			}
			return new Guid(value);
		}

		// Token: 0x060169F6 RID: 92662 RVA: 0x008A5D20 File Offset: 0x008A3F20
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
			url = SPHttpUtility.UrlPathDecode(url, true);
			if (text != null)
			{
				return url + text;
			}
			return url;
		}

		// Token: 0x060169F7 RID: 92663 RVA: 0x008A5DA4 File Offset: 0x008A3FA4
		internal static void FillValues(IView view, IFieldValueDictionary fields, IDictionary values)
		{
			foreach (object obj in values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = dictionaryEntry.Key as string;
				object value = dictionaryEntry.Value;
				object obj2 = null;
				ITypeDescriptor typeDescriptorByDotNotation = FieldValueHelpers.GetTypeDescriptorByDotNotation(view, text);
				if (!typeDescriptorByDotNotation.ContainsReadOnly)
				{
					Type dotNetType = typeDescriptorByDotNotation.GetParameter().TypeReflector.GetDotNetType(typeDescriptorByDotNotation);
					if (dotNetType != null)
					{
						obj2 = BdcClientUtil.ChangeType(value, dotNetType, CultureInfo.CurrentCulture);
					}
					fields[text] = obj2;
				}
			}
		}

		// Token: 0x060169F8 RID: 92664 RVA: 0x008A5E58 File Offset: 0x008A4058
		public static string GetAccessDeniedErrorString(Microsoft.BusinessData.Runtime.AuthenticationException bdcAuthenticationException, bool displayCredentialsLink, bool redirect, bool openInNewWindow)
		{
			string text = null;
			if (bdcAuthenticationException != null)
			{
				string text2 = null;
				if (displayCredentialsLink && bdcAuthenticationException.CredentialEntryUrl != null)
				{
					string text3 = BdcClientUtil.GetFullCredentialsUrl(bdcAuthenticationException);
					if (!string.IsNullOrEmpty(text3))
					{
						if (!redirect)
						{
							text3 += "&Redirect=false";
						}
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("<a href=\"");
						stringBuilder.Append(text3);
						if (openInNewWindow)
						{
							stringBuilder.Append("\" target=\"_blank");
						}
						stringBuilder.Append("\">");
						stringBuilder.Append(SPEncode.HtmlEncode(SPResource.GetString("BusinessData_InvalidCredentials_Url", new object[0])));
						stringBuilder.Append("</a>");
						text2 = stringBuilder.ToString();
					}
				}
				if (string.IsNullOrEmpty(text2))
				{
					text2 = SPEncode.HtmlEncode(SPResource.GetString("BusinessData_InvalidCredentials_NoUrl", new object[0]));
				}
				text = string.Format(CultureInfo.CurrentUICulture, SPEncode.HtmlEncode(SPResource.GetString("BusinessData_InvalidCredentials_15", new object[0])), new object[] { text2 });
			}
			return text;
		}

		// Token: 0x060169F9 RID: 92665 RVA: 0x008A5F56 File Offset: 0x008A4156
		public static string GetAccessDeniedErrorString(Microsoft.BusinessData.Runtime.AuthenticationException bdcAuthenticationException, bool displayCredentialsLink)
		{
			return BdcClientUtil.GetAccessDeniedErrorString(bdcAuthenticationException, displayCredentialsLink, true, false);
		}

		// Token: 0x060169FA RID: 92666 RVA: 0x008A5F64 File Offset: 0x008A4164
		public static string GetFullCredentialsUrl(Microsoft.BusinessData.Runtime.AuthenticationException bdcAuthenticationException)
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
				text = BdcClientUtil.GetMappedUrl(text);
			}
			return text;
		}

		// Token: 0x060169FB RID: 92667 RVA: 0x008A6020 File Offset: 0x008A4220
		private static string BuildActionRedirectorUrl(string parentEntityNamespace, string parentEntityName, string parentLobSystemInstanceName, string parentSpecificFinderName, string parentAssociationName, string entityNamespace, string entityName, string lobSystemInstanceName, string actionName, string itemId, bool prepareForItemId)
		{
			string text = "/" + SPUtility.ContextLayoutsFolder + "/ActionRedirect.aspx?";
			if (!string.IsNullOrEmpty(parentEntityNamespace) && !string.IsNullOrEmpty(parentEntityName) && !string.IsNullOrEmpty(parentLobSystemInstanceName) && !string.IsNullOrEmpty(parentSpecificFinderName) && !string.IsNullOrEmpty(parentAssociationName))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}ParentEntityNamespace={1}&ParentEntityName={2}&ParentLobSystemInstanceName={3}&ParentSpecificFinderName={4}&ParentAssociationName={5}&", new object[]
				{
					text,
					SPEncode.UrlEncode(parentEntityNamespace),
					SPEncode.UrlEncode(parentEntityName),
					SPEncode.UrlEncode(parentLobSystemInstanceName),
					SPEncode.UrlEncode(parentSpecificFinderName),
					SPEncode.UrlEncode(parentAssociationName)
				});
			}
			text = string.Format(CultureInfo.InvariantCulture, "{0}EntityNamespace={1}&EntityName={2}&LOBSystemInstanceName={3}", new object[]
			{
				text,
				SPEncode.UrlEncode(entityNamespace),
				SPEncode.UrlEncode(entityName),
				SPEncode.UrlEncode(lobSystemInstanceName)
			});
			if (!string.IsNullOrEmpty(actionName))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}&ActionName={1}", new object[]
				{
					text,
					SPEncode.UrlEncode(actionName)
				});
			}
			if (!string.IsNullOrEmpty(itemId))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}&ItemID={1}", new object[]
				{
					text,
					SPEncode.UrlEncode(itemId)
				});
			}
			else if (prepareForItemId)
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}&ItemID=", new object[] { text });
			}
			return text;
		}

		// Token: 0x060169FC RID: 92668 RVA: 0x008A617C File Offset: 0x008A437C
		internal static string BuildActionRedirectorUrl(string entityNamespace, string entityName, string lobSystemInstanceName, string actionName, string itemId, bool prepareForItemId)
		{
			return BdcClientUtil.BuildActionRedirectorUrl(null, null, null, null, null, entityNamespace, entityName, lobSystemInstanceName, actionName, itemId, prepareForItemId);
		}

		// Token: 0x060169FD RID: 92669 RVA: 0x008A619C File Offset: 0x008A439C
		internal static string BuildActionRedirectorUrlForAssociatedEntityInstance(string parentEntityNamespace, string parentEntityName, string parentLobSystemInstanceName, string parentSpecificFinderName, string parentAssociationName, string entityNamespace, string entityName, string lobSystemInstanceName, string actionName, string itemId, bool prepareForItemId)
		{
			return BdcClientUtil.BuildActionRedirectorUrl(parentEntityNamespace, parentEntityName, parentLobSystemInstanceName, parentSpecificFinderName, parentAssociationName, entityNamespace, entityName, lobSystemInstanceName, actionName, itemId, prepareForItemId);
		}

		// Token: 0x060169FE RID: 92670 RVA: 0x008A61C0 File Offset: 0x008A43C0
		internal static bool CheckSupportedAuthConfiguration(ILobSystemInstance lobSystemInstance)
		{
			bool flag = false;
			if (lobSystemInstance != null)
			{
				ILobSystem lobSystem = lobSystemInstance.GetLobSystem();
				if (lobSystem != null)
				{
					switch (lobSystem.SystemType)
					{
					case SystemType.Database:
						flag = BdcClientUtil.CheckSupportedAuthConfiguration(lobSystemInstance, "AuthenticationMode", new string[]
						{
							DbAuthenticationMode.RevertToSelf.ToString(),
							DbAuthenticationMode.RdbCredentials.ToString(),
							DbAuthenticationMode.WindowsCredentials.ToString()
						});
						break;
					case SystemType.WebService:
						flag = BdcClientUtil.CheckSupportedAuthConfiguration(lobSystemInstance, "WebServiceAuthenticationMode", new string[]
						{
							HttpAuthenticationMode.RevertToSelf.ToString(),
							HttpAuthenticationMode.Credentials.ToString(),
							HttpAuthenticationMode.WindowsCredentials.ToString()
						});
						break;
					case SystemType.Custom:
						flag = true;
						break;
					case SystemType.Wcf:
						flag = BdcClientUtil.CheckSupportedAuthConfiguration(lobSystemInstance, "WcfAuthenticationMode", new string[]
						{
							WcfAuthenticationMode.RevertToSelf.ToString(),
							WcfAuthenticationMode.Credentials.ToString(),
							WcfAuthenticationMode.WindowsCredentials.ToString(),
							WcfAuthenticationMode.DigestCredentials.ToString()
						});
						break;
					case SystemType.DotNetAssembly:
						flag = true;
						break;
					case SystemType.OData:
						flag = BdcClientUtil.CheckSupportedAuthConfiguration(lobSystemInstance, "ODataServiceAuthenticationMode", new string[]
						{
							ODataAuthenticationMode.RevertToSelf.ToString(),
							ODataAuthenticationMode.Credentials.ToString(),
							ODataAuthenticationMode.WindowsCredentials.ToString(),
							ODataAuthenticationMode.DigestCredentials.ToString()
						}, true);
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x060169FF RID: 92671 RVA: 0x008A6366 File Offset: 0x008A4566
		private static bool CheckSupportedAuthConfiguration(ILobSystemInstance lobSystemInstance, string propertyName, string[] acceptablePropertyValues)
		{
			return BdcClientUtil.CheckSupportedAuthConfiguration(lobSystemInstance, propertyName, acceptablePropertyValues, false);
		}

		// Token: 0x06016A00 RID: 92672 RVA: 0x008A6374 File Offset: 0x008A4574
		private static bool CheckSupportedAuthConfiguration(ILobSystemInstance lobSystemInstance, string propertyName, string[] acceptablePropertyValues, bool checkConnectionSettingsProperty)
		{
			bool flag = false;
			INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
			if (properties != null)
			{
				string text = null;
				if (checkConnectionSettingsProperty && properties.ContainsKey("ODataConnectionSettingsId"))
				{
					string text2 = properties["ODataConnectionSettingsId"] as string;
					if (!string.IsNullOrEmpty(text2))
					{
						text = ODataConnectionSettingsUtil.GetODataConnectionSettings(text2).AuthenticationMode.ToString();
					}
				}
				else if (properties.ContainsKey(propertyName))
				{
					text = properties[propertyName] as string;
				}
				if (text != null)
				{
					foreach (string text3 in acceptablePropertyValues)
					{
						if (text.Equals(text3, StringComparison.OrdinalIgnoreCase))
						{
							flag = true;
							break;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06016A01 RID: 92673 RVA: 0x008A641C File Offset: 0x008A461C
		internal static object IfDateTimeConvertToString(object val)
		{
			object obj = val;
			if (val is DateTime)
			{
				obj = ((DateTime)val).ToString("u", CultureInfo.InvariantCulture);
			}
			return obj;
		}

		// Token: 0x0400E7CE RID: 59342
		private const char separator = ' ';

		// Token: 0x0400E7CF RID: 59343
		private static SPVolatileCache<Guid, FileBackedMetadataCatalog> s_appBdcMetadataCatalogCache = new SPVolatileCache<Guid, FileBackedMetadataCatalog>("App Bdc Metadata Catalog Cache");
	}
}
