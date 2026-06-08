using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ProfileProvisioner
{
	private const string TemplateFileName = "BusinessDataProfileTemplate.aspx";

	private const string TemplatePath = "template\\layouts";

	private const string BdcFolderName = "_bdc";

	private const string ProfileFileExtension = ".aspx";

	private const string DetailsWebPartZone = "TopZone";

	private const string AssociationWebPartZone = "BottomZone";

	private const string HideOnProfilePageKeyName = "HideOnProfilePage";

	private const int MaximumFileNameNumber = 999;

	private BdcServiceApplicationProxy bdcServiceApplicationProxy;

	private AdministrationMetadataCatalog administrationMetadataCatalog;

	public ProfileProvisioner(BdcServiceApplicationProxy bdcServiceApplicationProxy, AdministrationMetadataCatalog administrationMetadataCatalog)
	{
		if ((SPPersistedObject)(object)bdcServiceApplicationProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("bdcServiceApplicationProxy");
		}
		if (administrationMetadataCatalog == null)
		{
			throw new ArgumentNullException("administrationMetadataCatalog");
		}
		this.bdcServiceApplicationProxy = bdcServiceApplicationProxy;
		this.administrationMetadataCatalog = administrationMetadataCatalog;
	}

	public ProfileProvisioner(SPServiceContext serviceContext)
	{
		if (serviceContext == (SPServiceContext)null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		bdcServiceApplicationProxy = ProfilePagesBdcAccessor.GetDefaultBdcServiceApplicationProxy(serviceContext);
		administrationMetadataCatalog = ProfilePagesBdcAccessor.GetDefaultAdministrationMetadataCatalog(serviceContext);
		if ((SPPersistedObject)(object)bdcServiceApplicationProxy == (SPPersistedObject)null || administrationMetadataCatalog == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)6), "serviceContext");
		}
	}

	internal ProfileProvisioner(string appIdQueryString)
	{
		if (!string.IsNullOrEmpty(appIdQueryString))
		{
			bdcServiceApplicationProxy = ProfilePagesBdcAccessor.GetBdcServiceApplicationProxy(appIdQueryString);
			if ((SPPersistedObject)(object)bdcServiceApplicationProxy != (SPPersistedObject)null)
			{
				administrationMetadataCatalog = bdcServiceApplicationProxy.GetAdministrationMetadataCatalog();
			}
		}
	}

	public void CreateProfilePage(string entityNamespace, string entityName)
	{
		//IL_0037: Expected O, but got Unknown
		//IL_0152: Expected O, but got Unknown
		//IL_015d: Expected O, but got Unknown
		//IL_0168: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		if (string.IsNullOrEmpty(entityNamespace))
		{
			throw new ArgumentNullException("entityNamespace");
		}
		if (string.IsNullOrEmpty(entityName))
		{
			throw new ArgumentNullException("entityName");
		}
		ProfilePagesBdcAccessor profilePagesBdcAccessor;
		try
		{
			profilePagesBdcAccessor = new ProfilePagesBdcAccessor(entityNamespace, entityName, administrationMetadataCatalog);
		}
		catch (MetadataObjectNotFoundException ex)
		{
			MetadataObjectNotFoundException inner = ex;
			ULS.SendTraceTag(1668964915u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to provision profile page because the external content type specified could not be found.");
			string message = StringResourceManager.GetString((LocStringId)22);
			throw new ProfileProvisionException(message, (Exception)(object)inner);
		}
		string hostUrl = ProfilePagesBdcAccessor.GetHostUrl(administrationMetadataCatalog);
		if (string.IsNullOrEmpty(hostUrl))
		{
			ULS.SendTraceTag(1668964916u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to provision profile page because the profile host URL was not specified.");
			string message2 = StringResourceManager.GetString((LocStringId)24);
			throw new ProfileProvisionHostSiteException(message2);
		}
		ValidateHost(hostUrl);
		ULS.SendTraceTag(1668964917u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Started creating profile page for external content type '{0}' in namespace '{1}'.", entityName, entityNamespace);
		SPSite val = new SPSite(hostUrl);
		try
		{
			SPWeb val2 = val.OpenWeb();
			try
			{
				if (!((SPSecurableObject)val2).DoesUserHavePermissions((SPBasePermissions)327680))
				{
					throw new ProfileProvisionHostSiteException(StringResourceManager.GetString((LocStringId)16));
				}
				string text = ReplaceInvalidFileChars(entityNamespace, '_');
				text = SPEncode.UrlEncodeAsUrl(text, true);
				text = TruncateUrlEncodedString(text, 128);
				string profileFolder = SPUrlUtility.CombineUrl("_bdc", text);
				string fileName = GetFileName(profilePagesBdcAccessor.Entity, text, entityName, val2);
				SPFile val3 = CopyPageTemplate(profileFolder, fileName, val2);
				try
				{
					ModifyWebParts(profilePagesBdcAccessor, val3);
				}
				catch (MetadataException ex2)
				{
					MetadataException ex3 = ex2;
					HandleMetadataError((Exception)(object)ex3);
				}
				catch (MetadataException ex4)
				{
					MetadataException ex5 = ex4;
					HandleMetadataError((Exception)(object)ex5);
				}
				catch (BdcException ex6)
				{
					BdcException ex7 = ex6;
					HandleMetadataError((Exception)(object)ex7);
				}
				string uriString = SPUrlUtility.CombineUrl(val2.Url, val3.Url);
				profilePagesBdcAccessor.SetDefaultAction(new Uri(uriString), val2);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(1668964918u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Finished creating profile page for external content type '{0}' in namespace '{1}'.", entityName, entityNamespace);
	}

	public Uri GetHostSiteUri()
	{
		Uri result = null;
		string hostUrl = ProfilePagesBdcAccessor.GetHostUrl(administrationMetadataCatalog);
		if (!string.IsNullOrEmpty(hostUrl))
		{
			result = new Uri(hostUrl);
		}
		return result;
	}

	public void SetHostSiteUri(Uri hostSiteUri)
	{
		try
		{
			string hostUrl = ((!(hostSiteUri == null)) ? hostSiteUri.ToString() : string.Empty);
			ProfilePagesBdcAccessor.SetHostUrl(hostUrl, bdcServiceApplicationProxy, administrationMetadataCatalog);
		}
		catch (ProfileProvisionException ex)
		{
			throw new ArgumentException(ex.Message, "hostSiteUri", ex);
		}
	}

	internal bool ValidateHost(string hostUrl)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		bool flag = false;
		SPSite val = null;
		SPWeb val2 = null;
		try
		{
			hostUrl = SPUrlUtility.CombineUrl(hostUrl, "/");
			string message;
			string clientMessage;
			if (Uri.TryCreate(hostUrl, UriKind.Absolute, out var result))
			{
				try
				{
					val = new SPSite(hostUrl);
					Uri uri = new Uri(SPUrlUtility.CombineUrl(val.Url, "/"));
					UriBuilder uriBuilder = new UriBuilder(result);
					uriBuilder.Host = uri.Host;
					result = uriBuilder.Uri;
					Uri uri2 = uri.MakeRelativeUri(result);
					string text = SPEncode.UrlDecodeAsUrl(uri2.ToString());
					val2 = val.OpenWeb(text);
					if (!val2.Exists)
					{
						message = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString((LocStringId)29), new object[1] { hostUrl });
						clientMessage = StringResourceManager.GetString((LocStringId)30);
						throw new ProfileProvisionHostSiteException(message, clientMessage);
					}
					SPServiceContext context = SPServiceContext.GetContext(val);
					BdcServiceApplicationProxy val3 = (BdcServiceApplicationProxy)context.GetDefaultProxy(typeof(BdcServiceApplicationProxy));
					if (!((SPPersistedObject)(object)bdcServiceApplicationProxy != (SPPersistedObject)null) || !((SPPersistedObject)(object)val3 != (SPPersistedObject)null) || !(bdcServiceApplicationProxy.GetServiceApplicationId() == val3.GetServiceApplicationId()))
					{
						message = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString((LocStringId)18), new object[1] { hostUrl });
						clientMessage = StringResourceManager.GetString((LocStringId)19);
						throw new ProfileProvisionHostSiteException(message, clientMessage);
					}
					return true;
				}
				catch (FileNotFoundException)
				{
					message = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString((LocStringId)29), new object[1] { hostUrl });
					clientMessage = StringResourceManager.GetString((LocStringId)30);
					throw new ProfileProvisionHostSiteException(message, clientMessage);
				}
			}
			message = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString((LocStringId)25), new object[1] { hostUrl });
			clientMessage = StringResourceManager.GetString((LocStringId)26);
			throw new ProfileProvisionHostSiteException(message, clientMessage);
		}
		catch (UnauthorizedAccessException inner)
		{
			string message = StringResourceManager.GetString((LocStringId)16);
			throw new ProfileProvisionHostSiteException(message, inner);
		}
		finally
		{
			if (val2 != null)
			{
				val2.Dispose();
			}
			if (val != null)
			{
				val.Dispose();
			}
		}
	}

	private static BdcDataSource CreateBdcDataSource(Entity entity, string lobSystemInstanceName, BdcDataSourceMode mode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		BdcDataSource val = new BdcDataSource();
		val.EntityName = ((MetadataObject)entity).Name;
		val.EntityNamespace = entity.Namespace;
		val.EntityId = ((MetadataObject)entity).Id;
		val.LobSystemInstanceName = lobSystemInstanceName;
		val.Mode = mode;
		return val;
	}

	private static bool CheckFileExistance(string fileName, SPWeb web)
	{
		SPFile file = web.GetFile(fileName);
		return file.Exists;
	}

	private static SPFile CopyPageTemplate(string profileFolder, string pageFileName, SPWeb web)
	{
		SPFile val = null;
		SPFolder folder = web.GetFolder("_bdc");
		if (!folder.Exists)
		{
			folder = web.Folders.Add("_bdc");
		}
		SPFolder folder2 = web.GetFolder(profileFolder);
		if (!folder2.Exists)
		{
			folder2 = web.Folders.Add(profileFolder);
		}
		string path = Path.Combine(SPUtility.GetVersionedGenericSetupPath("template\\layouts", web.Site.CompatibilityLevel), "BusinessDataProfileTemplate.aspx");
		using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
		SPFile file = web.GetFile(pageFileName);
		if (file.Exists)
		{
			file.Delete();
		}
		return web.Files.Add(pageFileName, (Stream)fileStream, true);
	}

	private static void HandleMetadataError(Exception ex)
	{
		string message = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString((LocStringId)20), new object[1] { ex.Message });
		ULS.SendTraceTag(1668964919u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to provision profile page because of an error in the BDC Model. {0}", ex.Message);
		throw new ProfileProvisionException(message, ex);
	}

	private static string GetFileName(Entity entity, string encodedEntityNamespace, string entityName, SPWeb web)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		string text = null;
		Action val = null;
		try
		{
			if (entity.ContainsDefaultAction())
			{
				val = entity.DefaultAction;
			}
		}
		catch (MetadataObjectNotFoundException)
		{
		}
		if (val != null && string.Equals(val.Name, "View Profile", StringComparison.Ordinal) && Uri.TryCreate(val.Url, UriKind.Absolute, out var result))
		{
			string leftPart = result.GetLeftPart(UriPartial.Path);
			try
			{
				SPSite val2 = new SPSite(leftPart);
				try
				{
					SPWeb val3 = val2.OpenWeb();
					try
					{
						if (val3.ID == web.ID)
						{
							string[] segments = result.Segments;
							if (checked(segments.Length > 2 && string.Equals(segments[segments.Length - 3], "_bdc" + '/', StringComparison.OrdinalIgnoreCase) && string.Equals(segments[segments.Length - 2], encodedEntityNamespace + '/', StringComparison.OrdinalIgnoreCase)))
							{
								text = leftPart;
							}
						}
					}
					catch (SqlException)
					{
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch (FileNotFoundException)
			{
			}
		}
		if (text == null)
		{
			text = GetUniqueFileName(encodedEntityNamespace, entityName, web);
		}
		return text;
	}

	private static string GetUniqueFileName(string encodedEntityNamespace, string entityName, SPWeb web)
	{
		string result = null;
		string text = ReplaceInvalidFileChars(entityName, '_');
		text = SPEncode.UrlEncodeAsUrl(text, true);
		checked
		{
			int maxLength = 124 - ".aspx".Length;
			text = TruncateUrlEncodedString(text, maxLength);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("_bdc");
			stringBuilder.Append('/');
			stringBuilder.Append(encodedEntityNamespace);
			stringBuilder.Append('/');
			stringBuilder.Append(text);
			string value = stringBuilder.ToString();
			int i;
			for (i = 1; i <= 999; i++)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(value);
				stringBuilder2.Append('_');
				stringBuilder2.Append(i);
				stringBuilder2.Append(".aspx");
				string text2 = stringBuilder2.ToString();
				if (!CheckFileExistance(text2, web))
				{
					result = text2;
					break;
				}
			}
			if (i > 999)
			{
				ULS.SendTraceTag(1668964920u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to provision profile page because there are too many profile page versions.");
				string message = StringResourceManager.GetString((LocStringId)27);
				throw new ProfileProvisionException(message);
			}
			return result;
		}
	}

	private static void ModifyWebParts(ProfilePagesBdcAccessor accessor, SPFile profilePageFile)
	{
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Invalid comparison between Unknown and I4
		SPLimitedWebPartManager limitedWebPartManager = profilePageFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
		try
		{
			List<WebPart> list = new List<WebPart>();
			View defaultSpecificFinderView = accessor.Entity.GetDefaultSpecificFinderView();
			List<string> list2 = new List<string>();
			foreach (TypeDescriptor field in defaultSpecificFinderView.Fields)
			{
				list2.Add(((MetadataObject)field).Name);
			}
			MethodInstance val = null;
			MethodInstanceCollection methodInstances = accessor.Entity.GetMethodInstances((MethodInstanceType)2);
			using (IEnumerator<MethodInstance> enumerator2 = methodInstances.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					MethodInstance current2 = enumerator2.Current;
					val = current2;
				}
			}
			if (val == null)
			{
				ULS.SendTraceTag(1668964921u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to provision profile page because the external content type with name '{0}' in namespace '{1}' has no valid specific finder.", ((MetadataObject)accessor.Entity).Name, accessor.Entity.Namespace);
				string message = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString((LocStringId)23), new object[2]
				{
					((MetadataObject)accessor.Entity).Name,
					accessor.Entity.Namespace
				});
				throw new ProfileProvisionException(message);
			}
			List<string> list3 = new List<string>();
			list3.Add("View Profile");
			string systemInstanceName = accessor.SystemInstanceName;
			BusinessDataDetailsWebPart businessDataDetailsWebPart = new BusinessDataDetailsWebPart();
			businessDataDetailsWebPart.DeselectedActions = list3;
			businessDataDetailsWebPart.EntityNamespace = accessor.Entity.Namespace;
			businessDataDetailsWebPart.EntityName = ((MetadataObject)accessor.Entity).Name;
			businessDataDetailsWebPart.LobSystemInstanceName = systemInstanceName;
			((Part)(object)businessDataDetailsWebPart).Title = (((MetadataObject)accessor.Entity).ContainsLocalizedDisplayName() ? ((MetadataObject)accessor.Entity).LocalizedDisplayName : ((MetadataObject)accessor.Entity).DefaultDisplayName);
			businessDataDetailsWebPart.Fields = list2;
			((DataFormWebPart)businessDataDetailsWebPart).DataSources.Add((IDataSource)CreateBdcDataSource(accessor.Entity, systemInstanceName, (BdcDataSourceMode)1));
			limitedWebPartManager.AddWebPart((WebPart)(object)businessDataDetailsWebPart, "TopZone", 0);
			limitedWebPartManager.SaveChanges((WebPart)(object)businessDataDetailsWebPart);
			BusinessDataItemBuilder businessDataItemBuilder = new BusinessDataItemBuilder();
			limitedWebPartManager.AddWebPart((WebPart)(object)businessDataItemBuilder, "TopZone", 0);
			limitedWebPartManager.SaveChanges((WebPart)(object)businessDataItemBuilder);
			foreach (Association association in accessor.Associations)
			{
				bool flag = false;
				PropertyCollection properties = ((MetadataObject)((MethodInstance)association).Method).Properties;
				foreach (Property item in properties)
				{
					if (item.Name == "HideOnProfilePage")
					{
						bool? flag2 = item.Value as bool?;
						if (flag2.HasValue)
						{
							flag = flag2.Value;
						}
					}
				}
				if (!flag && (int)((MethodInstance)association).MethodInstanceType == 13)
				{
					Entity entity = association.DestinationEntityReference.GetEntity();
					string associatedLSIName = GetAssociatedLSIName(entity, systemInstanceName);
					BusinessDataAssociationWebPart businessDataAssociationWebPart = new BusinessDataAssociationWebPart();
					businessDataAssociationWebPart.AssociationName = ((MetadataObject)association).Name;
					businessDataAssociationWebPart.EntityNamespace = entity.Namespace;
					businessDataAssociationWebPart.EntityName = ((MetadataObject)entity).Name;
					businessDataAssociationWebPart.LobSystemInstanceName = associatedLSIName;
					((Part)(object)businessDataAssociationWebPart).Title = (((MetadataObject)association).ContainsLocalizedDisplayName() ? ((MetadataObject)association).LocalizedDisplayName : ((MetadataObject)association).DefaultDisplayName);
					((DataFormWebPart)businessDataAssociationWebPart).DataSources.Add((IDataSource)CreateBdcDataSource(entity, associatedLSIName, (BdcDataSourceMode)2));
					((DataFormWebPart)businessDataAssociationWebPart).ParameterBindings = "<ParameterBinding Name=\"dvt_fieldsort\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_sortfield\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_sortdir\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_sorttype\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_filterfield\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_filterval\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_filtertype\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_firstrow\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_nextpagedata\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_apos\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"filterParam\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_1_form_selectkey\" Location=\"Postback;Connection\"/>";
					list.Add((WebPart)(object)businessDataAssociationWebPart);
					limitedWebPartManager.AddWebPart((WebPart)(object)businessDataAssociationWebPart, "BottomZone", 0);
					limitedWebPartManager.SaveChanges((WebPart)(object)businessDataAssociationWebPart);
				}
			}
			ProviderConnectionPoint providerConnectionPoint = limitedWebPartManager.GetProviderConnectionPoints((WebPart)(object)businessDataItemBuilder)[0];
			ConsumerConnectionPoint consumerConnectionPoint = limitedWebPartManager.GetConsumerConnectionPoints((WebPart)(object)businessDataDetailsWebPart)[0];
			limitedWebPartManager.SPConnectWebParts((WebPart)(object)businessDataItemBuilder, providerConnectionPoint, (WebPart)(object)businessDataDetailsWebPart, consumerConnectionPoint);
			ProviderConnectionPoint providerConnectionPoint2 = limitedWebPartManager.GetProviderConnectionPoints((WebPart)(object)businessDataDetailsWebPart)[0];
			foreach (WebPart item2 in list)
			{
				ConsumerConnectionPoint consumerConnectionPoint2 = limitedWebPartManager.GetConsumerConnectionPoints(item2)[0];
				limitedWebPartManager.SPConnectWebParts((WebPart)(object)businessDataDetailsWebPart, providerConnectionPoint2, item2, consumerConnectionPoint2);
			}
		}
		finally
		{
			((IDisposable)limitedWebPartManager)?.Dispose();
		}
	}

	private static string GetAssociatedLSIName(Entity entForLookup, string lobSystemInstanceName)
	{
		string result = null;
		if (entForLookup != null && !string.IsNullOrEmpty(lobSystemInstanceName))
		{
			LobSystemInstanceCollection lobSystemInstances = entForLookup.LobSystem.LobSystemInstances;
			if (lobSystemInstances != null)
			{
				List<string> list = new List<string>();
				foreach (LobSystemInstance item in lobSystemInstances)
				{
					list.Add(((MetadataObject)item).Name);
				}
				if (list.Count == 1)
				{
					result = list[0];
				}
				else
				{
					if (list.Count == 0)
					{
						string text = StringResourceManager.GetString((LocStringId)8082);
						ULS.SendTraceTag(1718956917u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text);
						throw new ProfileProvisionException(text);
					}
					if (!list.Contains(lobSystemInstanceName))
					{
						string text2 = StringResourceManager.GetString((LocStringId)8082);
						ULS.SendTraceTag(1718956918u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text2);
						throw new ProfileProvisionException(text2);
					}
					result = lobSystemInstanceName;
				}
			}
		}
		return result;
	}

	private static string ReplaceInvalidFileChars(string fileName, char replacementChar)
	{
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		char[] array = new char[7] { '~', '#', '%', '&', '{', '}', '.' };
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in fileName)
		{
			char value = c;
			char[] array2 = invalidFileNameChars;
			foreach (char c2 in array2)
			{
				if (c == c2)
				{
					value = replacementChar;
					break;
				}
			}
			char[] array3 = array;
			foreach (char c3 in array3)
			{
				if (c == c3)
				{
					value = replacementChar;
					break;
				}
			}
			stringBuilder.Append(value);
		}
		return stringBuilder.ToString();
	}

	private static string TruncateUrlEncodedString(string str, int maxLength)
	{
		if (str.Length > maxLength)
		{
			str = checked((maxLength >= 2 && str[maxLength - 2] == '%') ? str.Substring(0, maxLength - 2) : ((maxLength < 1 || str[maxLength - 1] != '%') ? str.Substring(0, maxLength) : str.Substring(0, maxLength - 1)));
		}
		return str;
	}
}
