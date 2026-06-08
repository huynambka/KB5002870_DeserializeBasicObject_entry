using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SharePointWrapper : ISharePointWrapper
{
	private IPlatformContext _context;

	public SharePointWrapper(IPlatformContext ctx)
	{
		_context = ctx;
	}

	public bool CheckIfUrlIsInDefaultSiteCollection(string urlToTest, Guid serverUID, string siteCollectionName)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		_context.Error.SendTraceTag(22378589u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "CheckIfUrlIsInDefaultSiteCollection: params: urlToTest:{0}, serverUID:{1}, string siteCollectionName:{2}", PIIUtility.FormatForPIIScrub(urlToTest), serverUID, PIIUtility.FormatForPIIScrub(siteCollectionName));
		string text = SPUtility.ConcatUrls(GetWssServerRootUrlFromWssServerUid(serverUID), siteCollectionName);
		_context.Error.SendTraceTag(1943710u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "CheckIfUrlIsInDefaultSiteCollection: testing workspace url {0} against {1}", PIIUtility.FormatForPIIScrub(urlToTest), PIIUtility.FormatForPIIScrub(text));
		SPSite val = new SPSite(text);
		try
		{
			SPSite val2 = new SPSite(urlToTest);
			try
			{
				bool flag = val.ID == val2.ID;
				if (!flag)
				{
					_context.Error.SendTraceTag(1943711u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "CheckIfUrlIsInDefaultSiteCollection: Failed.  Workspace url {0} (siteId={1}) is not within site collection {2} (siteId={3})", PIIUtility.FormatForPIIScrub(urlToTest), val2.ID, PIIUtility.FormatForPIIScrub(text), val.ID);
				}
				return flag;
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
	}

	public bool EnsureWebTemplateLCID(string url, int templateLCID)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		bool retVal = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(url);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				try
				{
					if (rootWeb != null)
					{
						retVal = TemplateLCIDExists(rootWeb, templateLCID);
					}
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return retVal;
	}

	public IEnumerable<int> SupportedTemplateLCID(string url, string templateName)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		int[] ret = new int[0];
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected O, but got Unknown
			SPSite topSite = new SPSite(url);
			try
			{
				SPWeb rootWeb = topSite.RootWeb;
				try
				{
					if (rootWeb != null)
					{
						SPRegionalSettings val = new SPRegionalSettings(rootWeb);
						ret = (from t in ((IEnumerable)val.InstalledLanguages).OfType<SPLanguage>().SelectMany((SPLanguage l) => ((IEnumerable)topSite.GetWebTemplates((uint)l.LCID)).OfType<SPWebTemplate>())
							where t.Name.Equals(templateName, StringComparison.OrdinalIgnoreCase)
							select (int)t.Lcid).ToArray();
					}
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
			}
			finally
			{
				if (topSite != null)
				{
					((IDisposable)topSite).Dispose();
				}
			}
		});
		return ret;
	}

	public static bool TemplateLCIDExists(SPWeb web, int templateLCID)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPRegionalSettings val = new SPRegionalSettings(web);
		SPLanguageCollection installedLanguages = val.InstalledLanguages;
		foreach (SPLanguage item in (SPBaseCollection)installedLanguages)
		{
			SPLanguage val2 = item;
			if (templateLCID == val2.LCID)
			{
				return true;
			}
		}
		return false;
	}

	public int GetFirstAvailableLCIDForWeb(string url)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		int retLCID = 0;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			SPSite val = new SPSite(url);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				try
				{
					if (rootWeb != null)
					{
						SPRegionalSettings val2 = new SPRegionalSettings(rootWeb);
						retLCID = val2.InstalledLanguages[0].LCID;
					}
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return retLCID;
	}

	public string GetFirstAvailableTemplateForWeb(string url, int templateLCID)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		string templateName = "ProjectSite#0";
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			SPSite val = new SPSite(url);
			try
			{
				SPWebTemplateCollection webTemplates = val.GetWebTemplates((uint)templateLCID);
				if (!((IEnumerable)webTemplates).OfType<SPWebTemplate>().ToList().Exists((SPWebTemplate t) => t.ID == 6115))
				{
					foreach (SPWebTemplate item in (SPBaseCollection)webTemplates)
					{
						SPWebTemplate val2 = item;
						if (val2.ID >= 6000 && val2.ID <= 6220)
						{
							templateName = val2.Name;
							break;
						}
					}
					return;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return templateName;
	}

	public bool EnsureWebTemplate(string url, int templateLCID, string templateName)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		bool retVal = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected O, but got Unknown
			SPSite val = new SPSite(url);
			try
			{
				SPWebTemplateCollection webTemplates = val.GetWebTemplates((uint)templateLCID);
				foreach (SPWebTemplate item in (SPBaseCollection)webTemplates)
				{
					SPWebTemplate val2 = item;
					if (val2.ID >= 6000 && val2.ID <= 6220 && templateName.Equals(val2.Name, StringComparison.OrdinalIgnoreCase))
					{
						retVal = true;
						break;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return retVal;
	}

	public string GetWssServerRootUrlFromWssServerUid(Guid WssServerUid)
	{
		return GetWssServerRootUrlFromUriObject(GetWssVirtualServerUriObjectFromWssServerUid(WssServerUid));
	}

	public int CheckSPWebUrl(string inUrl, bool checkSPWebPresence, bool comingFromPwa, ref string refSPWebName, ref string refNormalizedUrl)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		Uri testUri = null;
		try
		{
			testUri = new Uri(inUrl);
		}
		catch (UriFormatException ex)
		{
			_context.Error.AddGeneralErrorTag(1681221487u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex.Message, PSErrorID.WSSURIInvalidFormat, null);
			return 1;
		}
		string spWebName = string.Empty;
		string spWebParentPath = string.Empty;
		string normalizedUrl = string.Empty;
		int errorCode = 0;
		SPSite topSite = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			try
			{
				try
				{
					topSite = new SPSite(testUri.ToString());
				}
				catch (FileNotFoundException)
				{
					if (comingFromPwa)
					{
						_context.Error.AddGeneralErrorTag(1681221488u, ULSCat.msoulscat_PS_Administration, "Site hierarchy does not exist.", PSErrorID.WSSWebHierarchyDoesNotExist, null);
					}
					errorCode = 2;
				}
				if (errorCode == 0)
				{
					string text = "/";
					inUrl = inUrl.TrimEnd(text.ToCharArray());
					if (!CheckWssUrlPartsLimitations(inUrl))
					{
						if (comingFromPwa)
						{
							_context.Error.AddGeneralErrorTag(1681221489u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "SPWeb url (or its parts) too long", PSErrorID.WSSWorkspaceUrlPathTooLong, inUrl);
						}
						errorCode = 7;
					}
					if (errorCode == 0)
					{
						if (checkSPWebPresence)
						{
							int num = inUrl.LastIndexOf('/');
							spWebName = inUrl.Substring(num + 1);
							spWebParentPath = inUrl.Substring(0, num);
							bool flag = false;
							string text2 = topSite.Url.TrimEnd(text.ToCharArray());
							if (text2.Length > spWebParentPath.Length)
							{
								if (text2 != inUrl)
								{
									errorCode = 4;
								}
								else
								{
									flag = true;
								}
							}
							if (errorCode == 0)
							{
								if (!EnsureWebHierarchy(topSite, flag ? inUrl : spWebParentPath))
								{
									if (comingFromPwa)
									{
										_context.Error.AddGeneralErrorTag(1681221490u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Site hierarchy does not exist.", PSErrorID.WSSWebHierarchyDoesNotExist, null);
									}
									errorCode = 2;
								}
								if (errorCode == 0)
								{
									string text3 = RemoveIllegalWssChars(spWebName);
									if (text3.Length != spWebName.Length)
									{
										_context.Error.SendTraceTag(1681221491u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "CheckSPWeb: Site name contains illegal characters. Url {0}, Site name is {1}", PIIUtility.FormatForPIIScrub(inUrl), PIIUtility.FormatForPIIScrub(spWebName));
										if (!comingFromPwa)
										{
											errorCode = 5;
										}
									}
									if (errorCode == 0)
									{
										spWebName = text3.Trim(' ');
										if (spWebName.Length == 0)
										{
											if (comingFromPwa)
											{
												_context.Error.AddGeneralErrorTag(1681221492u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Cannot create the site with blank name.", PSErrorID.WSSCannotCreateWebWithBlankName, null);
											}
											errorCode = 3;
										}
										if (errorCode == 0)
										{
											if (spWebName[0] == '.' || spWebName[spWebName.Length - 1] == '.')
											{
												if (comingFromPwa)
												{
													_context.Error.AddGeneralErrorTag(1681221493u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Site name cannot start or end with period", PSErrorID.WSSCannotCreateWebWithBlankName, null);
												}
												errorCode = 6;
											}
											if (errorCode == 0)
											{
												normalizedUrl = spWebParentPath + "/" + spWebName;
												if (WSSWebExists(normalizedUrl))
												{
													errorCode = 4;
												}
											}
										}
									}
								}
							}
						}
						else if (!EnsureWebHierarchy(topSite, inUrl))
						{
							_context.Error.AddGeneralErrorTag(1681221494u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Site hierarchy does not exist", PSErrorID.WSSWebHierarchyDoesNotExist, null);
							errorCode = 2;
						}
					}
				}
			}
			finally
			{
				if (topSite != null)
				{
					topSite.Close();
				}
			}
		});
		refSPWebName = spWebName;
		refNormalizedUrl = normalizedUrl;
		return errorCode;
	}

	public bool WSSWebExists(string wssWebFullUrl)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		string uriString = ((!string.IsNullOrEmpty(wssWebFullUrl)) ? Uri.EscapeUriString(wssWebFullUrl) : wssWebFullUrl);
		if (!Uri.IsWellFormedUriString(uriString, UriKind.Absolute))
		{
			_context.Error.SendTraceTag(1681221495u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "WSSWebExists: workspace URL was of invalid format - {0}.", wssWebFullUrl);
			return false;
		}
		bool wssWebExists = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_0176: Expected O, but got Unknown
			try
			{
				SPSite val = new SPSite(wssWebFullUrl);
				try
				{
					if (string.Compare(val.Url, wssWebFullUrl, StringComparison.OrdinalIgnoreCase) == 0)
					{
						_context.Error.SendTraceTag(1681221496u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "WSSWebExists: workspace exists for {0}", wssWebFullUrl);
						wssWebExists = true;
						return;
					}
					string text = wssWebFullUrl.Substring(val.Url.Length + 1);
					try
					{
						SPWeb val2 = val.OpenWeb(text);
						try
						{
							_ = val2.ID;
							if (Guid.Empty.Equals(val2.ID))
							{
								_context.Error.SendTraceTag(1681221497u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "WSSWebExists: workspace does not exist for {0}", wssWebFullUrl);
							}
							else
							{
								_context.Error.SendTraceTag(1681221498u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "WSSWebExists: workspace exists for {0}", wssWebFullUrl);
								wssWebExists = true;
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					catch (FileNotFoundException ex)
					{
						_context.Error.SendTraceTag(1681221680u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "WSSWebExists: workspace does not exist for {0}. WSS message: {1} ", wssWebFullUrl, ex);
					}
					catch (SPException ex2)
					{
						SPException ex3 = ex2;
						if (-2146232832 != ex3.ErrorCode)
						{
							throw;
						}
						_context.Error.SendTraceTag(1681221681u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "WSSWebExists: {0}", ex3);
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (FileNotFoundException ex4)
			{
				_context.Error.SendTraceTag(1681221682u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "WSSWebExists: cannot instantiate top site object for {0}. WSS message: {1} ", wssWebFullUrl, ex4);
			}
		});
		return wssWebExists;
	}

	public Uri GetWssVirtualServerUriObjectFromWssServerUid(Guid WssServerUid)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		if (WssServerUid == Guid.Empty)
		{
			return null;
		}
		Uri retUri = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			try
			{
				SPSite val = new SPSite(WssServerUid, _context.UrlZone);
				try
				{
					if (val != null)
					{
						retUri = new Uri(val.Url);
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (ArgumentException)
			{
			}
			catch (FileNotFoundException)
			{
			}
		});
		return retUri;
	}

	internal Guid GetSiteCollectionGuidFromUrl(string url)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		Guid siteId = Guid.Empty;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			try
			{
				SPSite val = new SPSite(url);
				try
				{
					if (val != null)
					{
						Guid guid = Guid.Empty;
						if (val.SiteSubscription != null)
						{
							guid = val.SiteSubscription.Id.Id;
						}
						Guid guid2 = Guid.Empty;
						if (_context.Site.SiteSubscription != null)
						{
							guid2 = _context.Site.SiteSubscription.Id.Id;
						}
						if (guid == guid2)
						{
							siteId = val.ID;
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (ArgumentException ex)
			{
				_context.Error.SendTraceTag(21837005u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "ArgumentException: {0}", ex);
			}
			catch (FileNotFoundException ex2)
			{
				_context.Error.SendTraceTag(21837006u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "FileNotFoundException: {0}", ex2);
			}
		});
		return siteId;
	}

	public bool FillServerPropertiesForServerUID(Guid serverUID, ref WssServersDataSet.WssServersRow row)
	{
		return FillServerPropertiesForServerUri(GetWssVirtualServerUriObjectFromWssServerUid(serverUID), ref row);
	}

	public bool FillServerPropertiesForServerUri(Uri virtualServerUri, ref WssServersDataSet.WssServersRow row)
	{
		if (virtualServerUri == null)
		{
			return false;
		}
		row.WSS_SERVER_URL = GetWssServerRootUrlFromUriObject(virtualServerUri);
		row.WSTS_SERVER_NAME = virtualServerUri.Host;
		row.WSTS_SERVER_WEB_PORT = virtualServerUri.Port;
		row.WSTS_WEB_PORT_IS_SSL = ((virtualServerUri.Scheme.ToUpperInvariant() == "HTTPS") ? ((byte)1) : ((byte)0));
		return true;
	}

	public string GetWssCurrentPWARootUrl(WssSettingsDataSet.WssAdminRow row)
	{
		string text = GetWssServerRootUrlFromWssServerUid(row.WADMIN_CURRENT_STS_SERVER_UID);
		if (text != string.Empty && !row.IsWADMIN_DEFAULT_SITE_COLLECTIONNull() && row.WADMIN_DEFAULT_SITE_COLLECTION.Length > 0)
		{
			text = text + "/" + row.WADMIN_DEFAULT_SITE_COLLECTION;
		}
		return text;
	}

	public string GetWssServerRootUrlFromUriObject(Uri webAppUri)
	{
		return GetWssServerRootUrlFromUri(webAppUri);
	}

	public static string GetWssServerRootUrlFromUri(Uri webAppUri)
	{
		string text = string.Empty;
		if (webAppUri != null)
		{
			text = webAppUri.Scheme + "://" + webAppUri.Host;
			if ((webAppUri.Scheme.ToUpperInvariant() == "HTTP" && webAppUri.Port != 0 && webAppUri.Port != 80) || (webAppUri.Scheme.ToUpperInvariant() == "HTTPS" && webAppUri.Port != 0 && webAppUri.Port != 443))
			{
				text = text + ":" + webAppUri.Port.ToString(CultureInfo.InvariantCulture);
			}
		}
		return text;
	}

	public bool CheckWssUrlPartsLimitations(string inUrl)
	{
		int num = inUrl.LastIndexOf('/');
		string text = inUrl.Substring(num + 1);
		string inUrl2 = inUrl.Substring(0, num);
		string serverRelativeUrl = GetServerRelativeUrl(inUrl2);
		string[] array = serverRelativeUrl.Split('/');
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text2.Length > 128)
			{
				return false;
			}
		}
		if (text.Length > 128 || serverRelativeUrl.Length > 256 || serverRelativeUrl.Length + text.Length + 1 > 260)
		{
			return false;
		}
		return true;
	}

	public string GetServerRelativeUrl(string inUrl)
	{
		string result = string.Empty;
		int num = inUrl.IndexOf("://", StringComparison.OrdinalIgnoreCase);
		if (num > -1)
		{
			string text = inUrl.Substring(num + 3);
			int num2 = text.IndexOf('/');
			if (num2 > -1)
			{
				result = text.Substring(num2 + 1);
			}
		}
		return result;
	}

	private string RemoveIllegalWssChars(string projectSpWebName)
	{
		string text = "/\\<>?*|\":~#%&}{+'";
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char value in projectSpWebName)
		{
			if (text.IndexOf(value) < 0)
			{
				stringBuilder.Append(value);
			}
		}
		return stringBuilder.ToString();
	}

	private bool EnsureWebHierarchy(SPSite topSite, string WssServerURL)
	{
		string text = WssServerURL.ToUpperInvariant();
		if (topSite.Url.ToUpperInvariant() == text)
		{
			return true;
		}
		foreach (SPWeb item in topSite.SafeEnumerateWebs())
		{
			if (item.Url.ToUpperInvariant() == text)
			{
				return true;
			}
		}
		return false;
	}

	internal static SPUser GetSPUserByIdNoThrow(SPUserCollection users, int userId)
	{
		try
		{
			return users.GetByID(userId);
		}
		catch (SPException)
		{
			return null;
		}
	}

	internal static SPGroup GetSPGroupByIdNoThrow(SPGroupCollection groups, int groupId)
	{
		try
		{
			return groups.GetByID(groupId);
		}
		catch (SPException)
		{
			return null;
		}
	}

	internal static SPGroup GetSPGroupByNameNoThrow(SPGroupCollection groups, string name)
	{
		try
		{
			return groups[name];
		}
		catch (SPException)
		{
			return null;
		}
	}
}
