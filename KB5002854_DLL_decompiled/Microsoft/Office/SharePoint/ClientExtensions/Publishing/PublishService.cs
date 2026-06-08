using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[WebService(Namespace = "http://microsoft.com/webservices/SharePointPortalServer/ObaWS/", Description = "Office Business Application Client Extensions Publish Web Service")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public sealed class PublishService : WebService
{
	private const string ObaNamespace = "http://microsoft.com/webservices/SharePointPortalServer/ObaWS/";

	private const string CodeNameGenericAccessDenied = "BusinessDataApplication.GenericAccessDenied";

	private static XmlQualifiedName ErrorCodeGenericAccessDenied => new XmlQualifiedName("BusinessDataApplication.GenericAccessDenied", "http://microsoft.com/webservices/SharePointPortalServer/ObaWS/");

	[WebMethod]
	public PackageInfo[] GetPackages(string[] listIds, string clientVersion)
	{
		List<PackageInfo> list = new List<PackageInfo>();
		try
		{
			if (listIds == null)
			{
				throw new ArgumentNullException("listIds");
			}
			SPWeb val = EnsureUserIsAuthenticated();
			Version result = null;
			if (!string.IsNullOrEmpty(clientVersion))
			{
				if (!Version.TryParse(clientVersion, out result))
				{
					throw new PublishException(Resources.ResourceManager.GetString("PublishingInvalidClientVersion"));
				}
				try
				{
					LobiClientUtility.GetOfficeClientInfo(result);
				}
				catch
				{
					throw new PublishException(Resources.ResourceManager.GetString("PublishingInvalidClientVersion"));
				}
			}
			Publisher publisher = new Publisher(result);
			for (int i = 0; i < listIds.Length; i++)
			{
				list.Add(publisher.PublishSimpleSolution(val.Url, new Guid(listIds[i]), null));
			}
			return list.ToArray();
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void CreateProfilePage(string entityNamespace, string entityName, bool allowOverwrite)
	{
		//IL_0038: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if (entityName == null)
		{
			throw new ArgumentNullException("entityName");
		}
		if (entityNamespace == null)
		{
			throw new ArgumentNullException("entityNamespace");
		}
		EnsureUserIsAuthenticated();
		try
		{
			ProfileProvisioner val = new ProfileProvisioner(SPServiceContext.Current);
			val.CreateProfilePage(entityNamespace, entityName);
		}
		catch (ProfileProvisionHostSiteException ex)
		{
			ProfileProvisionHostSiteException ex2 = ex;
			throw new ProfileProvisionException(ex2.ClientMessage);
		}
	}

	[WebMethod]
	public void UpsizeVirtualList(string xsnLocation, string entityNamespace, string entityName)
	{
		if (string.IsNullOrEmpty(xsnLocation))
		{
			throw new ArgumentNullException("xsnLocation");
		}
		if (string.IsNullOrEmpty(entityNamespace))
		{
			throw new ArgumentNullException("entityNamespace");
		}
		if (string.IsNullOrEmpty(entityName))
		{
			throw new ArgumentNullException("entityName");
		}
		if (!LobiServerUtils.CheckMossInstallation())
		{
			throw new NotSupportedException(Resources.GetVersionedString15("VirtualListUpSizingSupportedOnlyOnMOSSEnterprise"));
		}
		EnsureUserIsAuthenticated();
		BusinessEntityMetadata businessEntity = new BusinessEntityMetadata
		{
			isMain = true,
			entityName = entityName,
			listName = string.Empty,
			listUrl = string.Empty,
			listDisplayName = string.Empty,
			xsnLocation = xsnLocation,
			AssociationMethodName = string.Empty
		};
		AutoGenFormEventHandler autoGenFormEventHandler = new AutoGenFormEventHandler();
		try
		{
			autoGenFormEventHandler.UpsizeVirtualList(SPContext.Current.Web, businessEntity);
		}
		catch (UnauthorizedAccessException)
		{
			throw new SoapException(Resources.ResourceManager.GetString("VirtualListUpSizingErrAccessDenied"), ErrorCodeGenericAccessDenied);
		}
	}

	private static SPWeb EnsureUserIsAuthenticated()
	{
		SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
		SPUtility.EnsureAuthentication(web);
		return web;
	}
}
