using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web.UI.WebControls.WebParts;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.SharePoint.ClientExtensions.Publishing;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.SharePoint.ClientExtensions;

internal class AutoGenFormEventHandler
{
	private Type bfwpType;

	private WebPart bfwpObject;

	private Type formsServiceType;

	public void UpsizeVirtualList(SPWeb currentWeb, BusinessEntityMetadata businessEntity)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		if (currentWeb == null)
		{
			throw new ArgumentNullException("currentWeb");
		}
		if (string.IsNullOrEmpty(businessEntity.entityName))
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("EventHandlerEntityNameNullOrEmpty"));
		}
		SPMonitoredScope val = new SPMonitoredScope("Microsoft.Office.SharePoint.ClientExtensions.UpsizeVirtualList");
		try
		{
			string text = "newifs.aspx";
			string text2 = "editifs.aspx";
			string text3 = "displayifs.aspx";
			string fileName = text3;
			string xsnLocation = businessEntity.xsnLocation;
			int length = xsnLocation.IndexOf("/Item", StringComparison.OrdinalIgnoreCase);
			string text4 = xsnLocation.Substring(0, length);
			string fileName2 = Path.GetFileName(xsnLocation);
			SPList list = currentWeb.GetList(currentWeb.ServerRelativeUrl.TrimEnd('/') + '/' + text4);
			if (!list.DoesUserHavePermissions((SPBasePermissions)2048, true))
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("VirtualListUpSizingErrAccessToVLDenied"));
			}
			SPFile file = currentWeb.GetFile(businessEntity.xsnLocation);
			BrowserEnableFormTemplate(currentWeb, file);
			SPFolder parentFolder = file.ParentFolder;
			SPSite site = currentWeb.Site;
			SPFile val2 = CreatePageBasedOnTemplate(parentFolder, fileName, site.CompatibilityLevel);
			if (!val2.Exists)
			{
				throw new FileNotFoundException(Resources.ResourceManager.GetString("EventHandlerNewLayoutPageNotFound"));
			}
			businessEntity = ConfigureMainWebPart(currentWeb, businessEntity, file, val2, list.ID, (PAGETYPE)4);
			foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
			{
				SPContentType val3 = item;
				if (val3.Name == "Item")
				{
					val3.ResourceFolder.Properties["_ipfs_infopathenabled"] = "true";
					val3.ResourceFolder.Properties["_ipfs_solutionName"] = fileName2;
					val3.ResourceFolder.Update();
					break;
				}
			}
			SPServiceContext context = SPServiceContext.GetContext(site);
			AdministrationMetadataCatalog administrationMetadataCatalog = BdcServiceApplicationHelper.GetAdministrationMetadataCatalog(context);
			Entity entity = administrationMetadataCatalog.GetEntity(list.DataSource.GetProperty(EntityTransmogrifier.PropertyNameEntityNamespace), list.DataSource.GetProperty(EntityTransmogrifier.PropertyNameEntityName));
			SPFile val4 = val2;
			SPFile val5 = val2;
			if (EntityHasMethodInstances(entity, (MethodInstanceType)8))
			{
				val4 = CreatePageBasedOnTemplate(parentFolder, text, site.CompatibilityLevel);
				if (!val4.Exists)
				{
					throw new FileNotFoundException(Resources.ResourceManager.GetString("EventHandlerNewLayoutPageNotFound"));
				}
				businessEntity = ConfigureMainWebPart(currentWeb, businessEntity, file, val4, list.ID, (PAGETYPE)8);
				list.RootFolder.Update();
			}
			if (EntityHasMethodInstances(entity, (MethodInstanceType)9))
			{
				val5 = CreatePageBasedOnTemplate(parentFolder, text2, site.CompatibilityLevel);
				if (!val5.Exists)
				{
					throw new FileNotFoundException(Resources.ResourceManager.GetString("EventHandlerNewLayoutPageNotFound"));
				}
				businessEntity = ConfigureMainWebPart(currentWeb, businessEntity, file, val5, list.ID, (PAGETYPE)6);
				list.RootFolder.Update();
			}
			list.RootFolder.Update();
			if (EntityHasMethodInstances(entity, (MethodInstanceType)8))
			{
				list.DefaultNewFormUrl = SPUrlUtility.CombineUrl(parentFolder.Url, text);
			}
			if (EntityHasMethodInstances(entity, (MethodInstanceType)9))
			{
				list.DefaultEditFormUrl = SPUrlUtility.CombineUrl(parentFolder.Url, text2);
			}
			list.DefaultDisplayFormUrl = SPUrlUtility.CombineUrl(parentFolder.Url, text3);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void BrowserEnableFormTemplate(SPWeb currentWeb, SPFile formTemplate)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Microsoft.Office.SharePoint.ClientExtensions.Upsizing.BrowserEnableFormTemplate");
		try
		{
			if (formsServiceType == null)
			{
				LoadBFWP();
			}
			if (bfwpObject == null || bfwpType == null || formsServiceType == null)
			{
				throw new InvalidOperationException(Resources.GetVersionedString15(currentWeb.Site, "VirtualListUpSizingErrIPFSNotPresent"));
			}
			if (formTemplate.Exists)
			{
				try
				{
					MethodInfo method = typeof(SPServiceCollection).GetMethod("GetValue", new Type[0]);
					if (method == null)
					{
						throw new InvalidOperationException("GetValue");
					}
					MethodInfo methodInfo = method.MakeGenericMethod(formsServiceType);
					if (methodInfo == null)
					{
						throw new InvalidOperationException("MakeGenericMethod");
					}
					object obj = methodInfo.Invoke(SPFarm.Local.Services, null);
					MethodInfo method2 = formsServiceType.GetMethod("BrowserEnableUserFormTemplate");
					if (method2 == null)
					{
						throw new InvalidOperationException("BrowserEnableUserFormTemplate");
					}
					if (obj != null)
					{
						try
						{
							method2.Invoke(obj, new object[1] { formTemplate });
							return;
						}
						catch (TargetInvocationException ex)
						{
							if (ex.InnerException is UnsupportedFeatureException)
							{
								throw new InvalidOperationException(Resources.GetVersionedString15(currentWeb.Site, "VirtualListUpSizingErrIPFSNotPresent"));
							}
							return;
						}
					}
					return;
				}
				catch (TargetInvocationException ex2)
				{
					ULS.SendExceptionTag(842429289u, ULSCat.msoulscat_SPS_BusinessData, ex2, "OBA event hanlder failed to invoke method BrowserEnableUserFormTemplate.");
					throw;
				}
			}
			throw new FileNotFoundException(Resources.ResourceManager.GetString("EventHandlerFormTemplateNotFound"));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private BusinessEntityMetadata ConfigureMainWebPart(SPWeb currentWeb, BusinessEntityMetadata businessEntity, SPFile formTemplate, SPFile pageFile, Guid listId, PAGETYPE pageType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Invalid comparison between Unknown and I4
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected O, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		SPMonitoredScope val = new SPMonitoredScope("Microsoft.Office.SharePoint.ClientExtensions.Upsizing.ConfigureMainWebPart");
		try
		{
			SPLimitedWebPartManager limitedWebPartManager = pageFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
			try
			{
				if (limitedWebPartManager == null)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("EventHandlerWebPartManagerNotFound"));
				}
				if (businessEntity.isMain)
				{
					if (bfwpObject == null || bfwpType == null)
					{
						LoadBFWP();
					}
					if (bfwpObject == null || bfwpType == null || formsServiceType == null)
					{
						throw new InvalidOperationException(Resources.ResourceManager.GetString("EventHandlerAssemblyOrTypeNotLoaded"));
					}
					PropertyInfo property = bfwpType.GetProperty("FormLocation");
					if (property == null)
					{
						throw new InvalidOperationException("FormLocation");
					}
					string text = currentWeb.Url + "/" + formTemplate.Url;
					property.SetValue(bfwpObject, text, null);
					PropertyInfo property2 = bfwpType.GetProperty("Title");
					if (property2 == null)
					{
						throw new InvalidOperationException("Title");
					}
					property2.SetValue(bfwpObject, businessEntity.entityName, null);
					PropertyInfo property3 = bfwpType.GetProperty("SubmitBehavior");
					if (property3 == null)
					{
						throw new InvalidOperationException("SubmitBehavior");
					}
					object value = Enum.Parse(property3.PropertyType, "Close");
					property3.SetValue(bfwpObject, value, null);
					PropertyInfo property4 = bfwpType.GetProperty("ListFormMode");
					if (property4 == null)
					{
						throw new InvalidOperationException("ListFormMode");
					}
					object value2 = Enum.Parse(property4.PropertyType, ((int)pageType == 4) ? "ReadOnly" : "Editable");
					property4.SetValue(bfwpObject, value2, null);
					((Part)(object)bfwpObject).ChromeType = PartChromeType.None;
					IListWebPart val2 = (IListWebPart)bfwpObject;
					val2.ListId = listId;
					val2.PageType = pageType;
					RemoveWebPart(currentWeb, limitedWebPartManager, property, text);
					limitedWebPartManager.AddWebPart((WebPart)(object)bfwpObject, "FullPage", 0);
				}
				else
				{
					limitedWebPartManager.AddWebPart((WebPart)(object)BuildListViewWebPart(businessEntity, currentWeb), "FullPage", 0);
				}
			}
			finally
			{
				((IDisposable)limitedWebPartManager)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return businessEntity;
	}

	private static void RemoveWebPart(SPWeb currentWeb, SPLimitedWebPartManager wpManager, PropertyInfo propXsnLocation, string vlLocation)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		bool flag;
		do
		{
			flag = true;
			foreach (WebPart item in (ReadOnlyCollectionBase)(object)wpManager.WebParts)
			{
				WebPart val = item;
				if (!((object)val).GetType().FullName.Equals("Microsoft.Office.InfoPath.Server.Controls.WebUI.BrowserFormWebPart", StringComparison.Ordinal) || !(propXsnLocation.GetValue(val, null) is string text))
				{
					continue;
				}
				string serverRelativeUrlFromPrefixedUrl = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text);
				string text2 = ((!text.StartsWith(SPUtility.WebRelativeUrlPrefix, StringComparison.OrdinalIgnoreCase)) ? currentWeb.Site.MakeFullUrl(serverRelativeUrlFromPrefixedUrl) : SPUrlUtility.CombineUrl(currentWeb.Url, serverRelativeUrlFromPrefixedUrl));
				if (Uri.IsWellFormedUriString(text2, UriKind.Absolute) && Uri.IsWellFormedUriString(vlLocation, UriKind.Absolute))
				{
					Uri uri = new Uri(text2);
					Uri uri2 = new Uri(vlLocation);
					if (Uri.Compare(uri, uri2, UriComponents.Path, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0)
					{
						wpManager.DeleteWebPart((WebPart)(object)val);
						flag = false;
						break;
					}
				}
				else if (Uri.IsWellFormedUriString(Uri.EscapeUriString(text2), UriKind.Absolute) && Uri.IsWellFormedUriString(Uri.EscapeUriString(vlLocation), UriKind.Absolute))
				{
					Uri uri3 = new Uri(Uri.EscapeUriString(text2));
					Uri uri4 = new Uri(Uri.EscapeUriString(vlLocation));
					if (Uri.Compare(uri3, uri4, UriComponents.Path, UriFormat.UriEscaped, StringComparison.OrdinalIgnoreCase) == 0)
					{
						wpManager.DeleteWebPart((WebPart)(object)val);
						flag = false;
						break;
					}
				}
			}
		}
		while (!flag);
	}

	private static bool EntityHasMethodInstances(Entity ent, MethodInstanceType methodInstanceType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		foreach (MethodInstance methodInstance in ent.MethodInstances)
		{
			if (methodInstance.MethodInstanceType == methodInstanceType)
			{
				return true;
			}
		}
		return false;
	}

	private static SPFile CreatePageBasedOnTemplate(SPFolder layoutGallery, string fileName, int compatibilityLevel)
	{
		string path = SPUtility.GetVersionedGenericSetupPath("Template", compatibilityLevel) + "\\Features\\ObaContentTypes\\spstd1.aspx";
		byte[] array = null;
		using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
		{
			using BinaryReader binaryReader = new BinaryReader(fileStream);
			array = binaryReader.ReadBytes((int)fileStream.Length);
		}
		return layoutGallery.Files.Add(fileName, array, true);
	}

	private XsltListViewWebPart BuildListViewWebPart(BusinessEntityMetadata businessEntity, SPWeb currentWeb)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		XsltListViewWebPart val = new XsltListViewWebPart();
		((Part)(object)val).Title = businessEntity.entityName;
		((DataFormWebPart)val).ListDisplayName = businessEntity.listDisplayName;
		StringBuilder stringBuilder = new StringBuilder(250);
		stringBuilder.Length = 0;
		stringBuilder.Append(currentWeb.Url);
		if (!businessEntity.listUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase) && !currentWeb.Url.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			stringBuilder.Append("/");
		}
		stringBuilder.Append(businessEntity.listUrl);
		((DataFormWebPart)val).ListUrl = stringBuilder.ToString();
		((DataFormWebPart)val).ListName = businessEntity.listName;
		((BaseXsltListWebPart)val).WebId = currentWeb.ID;
		return val;
	}

	private void LoadBFWP()
	{
		Assembly assembly = Assembly.Load("Microsoft.Office.InfoPath.Server, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
		if (!(assembly == null))
		{
			bfwpType = assembly.GetType("Microsoft.Office.InfoPath.Server.Controls.WebUI.BrowserFormWebPart");
			if (!(bfwpType == null))
			{
				ref WebPart reference = ref bfwpObject;
				object obj = Activator.CreateInstance(bfwpType);
				reference = (WebPart)((obj is WebPart) ? obj : null);
				formsServiceType = assembly.GetType("Microsoft.Office.InfoPath.Server.Administration.FormsService");
			}
		}
	}
}
