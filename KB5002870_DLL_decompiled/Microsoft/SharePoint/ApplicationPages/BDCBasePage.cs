using System;
using System.Globalization;
using System.ServiceModel;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class BDCBasePage : GlobalAdminPageBase
{
	private const string SubmitScript = "\r\n            function RegisterEventTarget(controlName)\r\n            {\r\n                var eventTarget = document.forms[0].__EVENTTARGET;\r\n                if ((eventTarget.value == null)||(eventTarget.value == ''))\r\n                {\r\n                    document.forms[0].__EVENTTARGET.value=controlName;\r\n                }\r\n            }\r\n        ";

	private string alternatePageToRedirectOnCancel;

	private string defaultControlName = string.Empty;

	private bool preventMultiPost = true;

	protected Panel BCSRibbonHolder;

	protected string errorMessage;

	private AdministrationMetadataCatalog adminCatalog;

	private string serviceApplicationId;

	private string modelName;

	private string lobName;

	private string lobInstanceName;

	private string entityName;

	private string entityNamespace;

	private BdcServiceApplicationProxy serviceApplicationProxy;

	protected override bool AccessibleByDelegatedAdminGroup => true;

	protected AdministrationMetadataCatalog AdminCatalog
	{
		get
		{
			//IL_005e: Expected O, but got Unknown
			if (adminCatalog == null)
			{
				try
				{
					if ((SPPersistedObject)null == (SPPersistedObject)(object)ServiceApplicationProxy)
					{
						return null;
					}
					adminCatalog = ServiceApplicationProxy.GetAdministrationMetadataCatalog();
				}
				catch (CommunicationException ex)
				{
					ULS.SendTraceTag(1418517u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, ex.ToString());
					RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
				}
				catch (SPException ex2)
				{
					SPException ex3 = ex2;
					ULS.SendTraceTag(1718170932u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, "Error occured when getting AdministrationMetadataCatalog.");
					RedirectToErrorPage(((Exception)(object)ex3).Message);
				}
			}
			return adminCatalog;
		}
	}

	protected string ServiceApplicationId
	{
		get
		{
			if (string.IsNullOrEmpty(serviceApplicationId))
			{
				serviceApplicationId = SPRequestParameterUtility.GetValue<string>(Page.Request, "AppId");
				if (string.IsNullOrEmpty(serviceApplicationId))
				{
					return string.Empty;
				}
				serviceApplicationId = serviceApplicationId.Trim();
			}
			return serviceApplicationId;
		}
	}

	protected string ServiceAppIdUrlKeyValue
	{
		get
		{
			if (!string.IsNullOrEmpty(ServiceApplicationId))
			{
				return SPHttpUtility.UrlKeyValueEncode(ServiceApplicationId);
			}
			return string.Empty;
		}
	}

	protected string ServiceApplicationProxyName
	{
		get
		{
			if ((SPPersistedObject)null != (SPPersistedObject)(object)serviceApplicationProxy)
			{
				return SPHttpUtility.HtmlEncode(((SPPersistedObject)serviceApplicationProxy).Name);
			}
			return string.Empty;
		}
	}

	protected string ModelName
	{
		get
		{
			if (string.IsNullOrEmpty(modelName))
			{
				modelName = SPRequestParameterUtility.GetValue<string>(Page.Request, "ModelName");
				if (string.IsNullOrEmpty(modelName))
				{
					return string.Empty;
				}
				modelName = modelName.Trim();
			}
			return modelName;
		}
	}

	protected string ModelNameUrlKeyValue
	{
		get
		{
			if (!string.IsNullOrEmpty(ModelName))
			{
				return SPHttpUtility.UrlKeyValueEncode(ModelName);
			}
			return string.Empty;
		}
	}

	protected string LobName
	{
		get
		{
			if (string.IsNullOrEmpty(lobName))
			{
				lobName = SPRequestParameterUtility.GetValue<string>(Page.Request, "LobName");
				if (string.IsNullOrEmpty(lobName))
				{
					return string.Empty;
				}
				lobName = lobName.Trim();
			}
			return lobName;
		}
	}

	protected string LobNameUrlKeyValue
	{
		get
		{
			if (!string.IsNullOrEmpty(LobName))
			{
				return SPHttpUtility.UrlKeyValueEncode(LobName);
			}
			return string.Empty;
		}
	}

	protected string LobInstanceName
	{
		get
		{
			if (string.IsNullOrEmpty(lobInstanceName))
			{
				lobInstanceName = SPRequestParameterUtility.GetValue<string>(Page.Request, "InstanceName");
				if (string.IsNullOrEmpty(lobInstanceName))
				{
					return string.Empty;
				}
				lobInstanceName = lobInstanceName.Trim();
			}
			return lobInstanceName;
		}
	}

	protected string LobInstanceNameUrlKeyValue => SPHttpUtility.UrlKeyValueEncode(LobInstanceName);

	protected string EntityName
	{
		get
		{
			if (string.IsNullOrEmpty(entityName))
			{
				entityName = SPRequestParameterUtility.GetValue<string>(Page.Request, "Name");
				if (string.IsNullOrEmpty(entityName))
				{
					return string.Empty;
				}
				entityName = entityName.Trim();
			}
			return entityName;
		}
	}

	protected string EntityNameUrlKeyValue
	{
		get
		{
			if (!string.IsNullOrEmpty(EntityName))
			{
				return SPHttpUtility.UrlKeyValueEncode(EntityName);
			}
			return string.Empty;
		}
	}

	protected string EntityNamespace
	{
		get
		{
			if (string.IsNullOrEmpty(entityNamespace))
			{
				entityNamespace = SPRequestParameterUtility.GetValue<string>(Page.Request, "Namespace");
				if (string.IsNullOrEmpty(entityNamespace))
				{
					return string.Empty;
				}
				entityNamespace = entityNamespace.Trim();
			}
			return entityNamespace;
		}
	}

	protected string EntityNamespaceUrlKeyValue
	{
		get
		{
			if (!string.IsNullOrEmpty(EntityNamespace))
			{
				return SPHttpUtility.UrlKeyValueEncode(EntityNamespace);
			}
			return string.Empty;
		}
	}

	protected BdcServiceApplication ServiceApplication
	{
		get
		{
			if (string.IsNullOrEmpty(ServiceApplicationId))
			{
				errorMessage = SPResource.GetString("BDC_ServiceAppIdNotFound", new object[0]);
				return null;
			}
			return GetBdcServiceApplication(ServiceApplicationId);
		}
	}

	protected BdcServiceApplicationProxy ServiceApplicationProxy
	{
		get
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Invalid comparison between Unknown and I4
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			if (string.IsNullOrEmpty(ServiceApplicationId))
			{
				errorMessage = SPResource.GetString("BDC_ServiceAppIdNotFound", new object[0]);
				return null;
			}
			if ((SPPersistedObject)(object)serviceApplicationProxy == (SPPersistedObject)null)
			{
				serviceApplicationProxy = GetBdcServiceApplicationProxy(ServiceApplicationId);
			}
			if ((int)SPServiceApplicationProxyUtilities.GetPartitionOptions((SPServiceApplicationProxy)(object)serviceApplicationProxy) == 1)
			{
				ULS.SendTraceTag(1718171255u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, "{0} is a partitioned BDC Service Application. The current user attempted to access it in Central Administration.", new object[1] { ServiceApplicationId });
				throw new SPException(SPResource.GetString("BDC_ServiceApplicationIsPartitioned", new object[0]));
			}
			return serviceApplicationProxy;
		}
	}

	protected string DefaultControlName
	{
		get
		{
			return defaultControlName;
		}
		set
		{
			defaultControlName = value;
		}
	}

	protected string AlternatePageToRedirectOnCancel
	{
		get
		{
			return alternatePageToRedirectOnCancel;
		}
		set
		{
			alternatePageToRedirectOnCancel = value;
		}
	}

	public override string PageToRedirectOnCancel
	{
		get
		{
			if (AlternatePageToRedirectOnCancel != null)
			{
				return AlternatePageToRedirectOnCancel;
			}
			if (Referer != null)
			{
				return Referer;
			}
			return base.PageToRedirectOnCancel;
		}
	}

	protected string SiteUrl => CUtil.StrGetWebRelativePath((Page)this);

	protected string Referer
	{
		get
		{
			return ViewState["Referer"] as string;
		}
		set
		{
			ViewState.Add("Referer", value);
		}
	}

	protected BDCBasePage()
		: this(preventMultiPost: true)
	{
	}

	protected BDCBasePage(bool preventMultiPost)
	{
		this.preventMultiPost = preventMultiPost;
	}

	protected override void OnLoad(EventArgs e)
	{
		EnsureAdministrationMetadataCatalog();
		string text = "\r\n                AttachEvent('submit', Sharepoint_CheckForExistingPost, document.forms[0]);\r\n                var PostInProgress = false;\r\n                var ByPassCheckPostInProgressCheck = false;\r\n                function Sharepoint_CheckForExistingPost()\r\n                {\r\n                    if (!ByPassCheckPostInProgressCheck)\r\n                    {\r\n                        if (PostInProgress) \r\n                        {\r\n                            event.returnValue = false;\r\n                            window.status = '';\r\n                        }\r\n                        else \r\n                        {\r\n                            PostInProgress = true;\r\n                        }\r\n                    }\r\n                }";
		if (!SPPageContentManager.IsClientScriptBlockRegistered((Page)this, "SubmitScript"))
		{
			SPPageContentManager.RegisterClientScriptBlock((Page)this, GetType(), "SubmitScript", "\r\n            function RegisterEventTarget(controlName)\r\n            {\r\n                var eventTarget = document.forms[0].__EVENTTARGET;\r\n                if ((eventTarget.value == null)||(eventTarget.value == ''))\r\n                {\r\n                    document.forms[0].__EVENTTARGET.value=controlName;\r\n                }\r\n            }\r\n        ");
		}
		if (!string.IsNullOrEmpty(DefaultControlName) && !SPPageContentManager.IsOnSubmitStatementRegistered((Page)this, "SubmitScriptCall"))
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "RegisterEventTarget('{0}');", new object[1] { DefaultControlName });
			SPPageContentManager.RegisterOnSubmitStatement((Page)this, GetType(), "SubmitScriptCall", text2);
		}
		if (!SPPageContentManager.IsClientScriptBlockRegistered((Page)this, "PageBaseCheckPostCheck") && preventMultiPost)
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "PageBaseCheckPostCheck", text);
		}
		if (!base.IsPostBack)
		{
			Referer = GetReferer();
		}
		base.OnLoad(e);
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		base.OnInit(e);
		SPRibbon current = SPRibbon.GetCurrent((Page)this);
		if (current == null && BCSRibbonHolder != null)
		{
			SPRibbon child = new SPRibbon();
			BCSRibbonHolder.Controls.Add((Control)(object)child);
			SPPageManager child2 = new SPPageManager();
			BCSRibbonHolder.Controls.Add((Control)(object)child2);
			current = SPRibbon.GetCurrent((Page)this);
			if (current == null)
			{
				ULS.SendTraceTag(843927u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, "Ribbon couldn't be added to the current page.");
			}
		}
	}

	protected virtual void EnsureAdministrationMetadataCatalog()
	{
		if (AdminCatalog == null)
		{
			ULS.SendTraceTag(1647522935u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "BDC service application proxy Id " + ServiceApplicationId + " is invalid.");
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_ServiceAppNotFound", new object[0]), new object[1] { ServiceApplicationId }));
		}
	}

	protected static string GetEntityDefaultActionUrl(Entity entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		string result = string.Empty;
		try
		{
			if (entity.DefaultAction != null)
			{
				result = entity.DefaultAction.Url;
			}
		}
		catch (MetadataObjectNotFoundException)
		{
		}
		return result;
	}

	private static string GetReferer()
	{
		if (HttpContext.Current.Request.UrlReferrer != null)
		{
			return HttpContext.Current.Request.UrlReferrer.AbsoluteUri;
		}
		return null;
	}

	protected BdcService GetBdcService()
	{
		BdcService bdcService = BdcClientUtil.GetBdcService();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)bdcService)
		{
			ULS.SendTraceTag(962998386u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)15, "BDC shared service is not installed");
			if (string.IsNullOrEmpty(errorMessage))
			{
				errorMessage = SPResource.GetString("BDC_ServiceNotInstalled", new object[0]);
			}
		}
		return bdcService;
	}

	protected BdcServiceProxy GetBdcServiceProxy()
	{
		BdcServiceProxy bdcServiceProxy = BdcClientUtil.GetBdcServiceProxy();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)bdcServiceProxy)
		{
			ULS.SendTraceTag(962998388u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)15, "BDC shared service proxy is not available");
			if (string.IsNullOrEmpty(errorMessage))
			{
				errorMessage = SPResource.GetString("BDC_ServiceProxyNotInstalled", new object[0]);
			}
		}
		return bdcServiceProxy;
	}

	internal static BdcServiceApplication GetBdcServiceApplicationById(Guid serviceAppId)
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		SPPersistedObject obj = localOrThrow.GetObject(serviceAppId);
		return (BdcServiceApplication)(object)((obj is BdcServiceApplication) ? obj : null);
	}

	internal BdcServiceApplication GetBdcServiceApplication(string serviceAppName)
	{
		if (string.IsNullOrEmpty(serviceAppName))
		{
			return null;
		}
		BdcServiceApplication bdcServiceApplication = BdcClientUtil.GetBdcServiceApplication(serviceAppName);
		if ((SPPersistedObject)(object)bdcServiceApplication == (SPPersistedObject)null)
		{
			errorMessage = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_ServiceAppNotFound", new object[0]), new object[1] { serviceAppName });
			ULS.SendTraceTag(962998389u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)15, "Cannot get BdcServiceApplication " + serviceAppName);
			throw new InvalidOperationException(errorMessage);
		}
		return bdcServiceApplication;
	}

	internal BdcServiceApplicationProxy GetBdcServiceApplicationProxy(string serviceAppProxyId)
	{
		if (string.IsNullOrEmpty(serviceAppProxyId))
		{
			return null;
		}
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		try
		{
			SPPersistedObject obj = localOrThrow.GetObject(new Guid(serviceAppProxyId));
			return (BdcServiceApplicationProxy)(object)((obj is BdcServiceApplicationProxy) ? obj : null);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(964062575u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)15, "BDC service application proxy Id " + serviceAppProxyId + " is invalid.");
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_ServiceAppNotFound", new object[0]), new object[1] { serviceAppProxyId }));
		}
	}

	internal BdcServiceApplicationProxy GetBdcServiceApplicationProxyByName(string serviceAppName)
	{
		if (string.IsNullOrEmpty(serviceAppName))
		{
			throw new ArgumentNullException("serviceAppName");
		}
		BdcServiceProxy bdcServiceProxy = GetBdcServiceProxy();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)bdcServiceProxy)
		{
			ULS.SendTraceTag(964062576u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "Cannot get BdcServiceProxy ");
			throw new InvalidOperationException(errorMessage);
		}
		BdcServiceApplicationProxy value = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)bdcServiceProxy).ApplicationProxies).GetValue<BdcServiceApplicationProxy>(serviceAppName);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			errorMessage = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_ServiceAppNotFound", new object[0]), new object[1] { serviceAppName });
			ULS.SendTraceTag(962998390u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "Cannot get BdcServiceApplicationProxy " + serviceAppName);
			throw new InvalidOperationException(errorMessage);
		}
		return value;
	}

	protected void RedirectToErrorPage(string error, bool showRefreshLink)
	{
		BDCAdminHelper.RedirectToErrorPage(error, showRefreshLink, base.Request);
	}

	protected static void LogException(Exception e, string methodName)
	{
		BDCAdminHelper.LogException(e, methodName);
	}

	protected static bool ValidateFormDigest()
	{
		return BDCAdminHelper.ValidateFormDigest();
	}

	protected void RedirectToReferer()
	{
		if (!string.IsNullOrEmpty(Referer))
		{
			SPUtility.Redirect(Referer, (SPRedirectFlags)0, Context);
		}
	}

	internal static string GetDisplayName(MetadataObject metadataObject)
	{
		if (!metadataObject.ContainsLocalizedDisplayName())
		{
			return metadataObject.DefaultDisplayName;
		}
		return metadataObject.LocalizedDisplayName;
	}

	internal static string EncodeUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return url;
		}
		try
		{
			if (SPUrlUtility.IsProtocolAllowed(url, true))
			{
				return SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(url));
			}
			return SPHttpUtility.HtmlEncode(url);
		}
		catch (ArgumentException)
		{
			return string.Empty;
		}
	}
}
