using System;
using System.IO;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class BaseApplication
{
	internal void Application_PreRequestHandlerExecute(object sender, EventArgs e)
	{
		HttpApplication httpApplication = sender as HttpApplication;
		if (httpApplication.Context.Handler == null)
		{
			return;
		}
		IRequestResources requestResources = httpApplication.Context.Handler as IRequestResources;
		if ((!(httpApplication.Context.Handler is TemplateControl) && requestResources == null) || httpApplication.Context.Handler is IRequiresCultureInfo { RequiresCultureInfo: false })
		{
			return;
		}
		SPWeb sPWeb = null;
		try
		{
			sPWeb = SPControl.GetContextWeb(httpApplication.Context);
		}
		catch (FileNotFoundException)
		{
			SPUtilityInternal.Send404(httpApplication.Context);
		}
		if (sPWeb == null)
		{
			return;
		}
		bool flag = true;
		if (requestResources != null)
		{
			RequestResources requestResources2 = requestResources.RequestResources;
			int num = 0;
			if ((requestResources2 & RequestResources.UserInfoList) != RequestResources.None)
			{
				num |= 0x40;
				num |= 0x80;
			}
			if ((requestResources2 & RequestResources.WebProperties) != RequestResources.None)
			{
				num |= 0x110;
			}
			if ((requestResources2 & RequestResources.Features) != RequestResources.None)
			{
				num |= 0x210;
			}
			if ((requestResources2 & RequestResources.NavigationStructure) != RequestResources.None)
			{
				num |= 0x410;
			}
			if ((requestResources2 & RequestResources.RelatedFields) != RequestResources.None)
			{
				num |= 0x8000;
			}
			if ((requestResources2 & RequestResources.List) == 0)
			{
				flag = false;
			}
			if (num != 0)
			{
				sPWeb.SetMondoProcHint(num);
			}
		}
		if (httpApplication.Context.Handler is IContextInitialize contextInitialize)
		{
			contextInitialize.OnPreContextInitialized(sPWeb);
		}
		if (flag)
		{
			Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(httpApplication.Request, "List", SPRequestParameterSource.QueryStringValues);
			if (!guid.HasValue)
			{
				guid = SPRequestParameterUtility.TryGetValue<Guid?>(httpApplication.Request, "ListId", SPRequestParameterSource.QueryStringValues);
			}
			if (guid.HasValue)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						if (requestResources != null && requestResources.RequestViewGuid != Guid.Empty)
						{
							sPWeb.Request.SetRequesdtViewGuid(requestResources.RequestViewGuid);
						}
						sPWeb.Lists.GetList(guid.Value, fetchMetadata: true);
					}
					catch
					{
					}
				}
			}
		}
		SPUtility.SetThreadCulture(sPWeb);
	}
}
