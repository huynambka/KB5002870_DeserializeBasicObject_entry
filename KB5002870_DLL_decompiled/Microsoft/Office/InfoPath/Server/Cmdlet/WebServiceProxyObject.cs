using System;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

public sealed class WebServiceProxyObject
{
	private Guid _webAppId;

	public bool AllowWebServiceProxy
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected O, but got Unknown
			if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
			}
			SPWebApplication webApp = (SPWebApplication)SPFarm.Local.GetObject(_webAppId);
			return FormsService.IsFormsServiceProxyEnabled(webApp);
		}
		set
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected O, but got Unknown
			if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
			}
			SPWebApplication webApp = (SPWebApplication)SPFarm.Local.GetObject(_webAppId);
			FormsService.AllowWebServiceProxy(webApp, value);
		}
	}

	public bool AllowForUserForms
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected O, but got Unknown
			if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
			}
			SPWebApplication webApp = (SPWebApplication)SPFarm.Local.GetObject(_webAppId);
			return FormsService.IsFormsServiceProxyForIWEnabled(webApp);
		}
		set
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected O, but got Unknown
			if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
			}
			SPWebApplication webApp = (SPWebApplication)SPFarm.Local.GetObject(_webAppId);
			FormsService.AllowUserFormWebServiceProxy(webApp, value);
		}
	}

	public Guid Id
	{
		get
		{
			return _webAppId;
		}
		set
		{
			_webAppId = value;
		}
	}

	public WebServiceProxyObject(SPWebApplication webApp)
	{
		if ((SPPersistedObject)(object)webApp != (SPPersistedObject)null)
		{
			_webAppId = ((SPPersistedObject)webApp).Id;
		}
	}
}
