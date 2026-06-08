using System;
using System.IO;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FD8 RID: 4056
	internal class BaseApplication
	{
		// Token: 0x0600A4C5 RID: 42181 RVA: 0x0043132C File Offset: 0x0042F52C
		internal void Application_PreRequestHandlerExecute(object sender, EventArgs e)
		{
			HttpApplication httpApplication = sender as HttpApplication;
			if (httpApplication.Context.Handler == null)
			{
				return;
			}
			IRequestResources requestResources = httpApplication.Context.Handler as IRequestResources;
			if (!(httpApplication.Context.Handler is TemplateControl) && requestResources == null)
			{
				return;
			}
			IRequiresCultureInfo requiresCultureInfo = httpApplication.Context.Handler as IRequiresCultureInfo;
			if (requiresCultureInfo == null || requiresCultureInfo.RequiresCultureInfo)
			{
				SPWeb spweb = null;
				try
				{
					spweb = SPControl.GetContextWeb(httpApplication.Context);
				}
				catch (FileNotFoundException)
				{
					SPUtilityInternal.Send404(httpApplication.Context);
				}
				if (spweb != null)
				{
					bool flag = true;
					if (requestResources != null)
					{
						RequestResources requestResources2 = requestResources.RequestResources;
						int num = 0;
						if ((requestResources2 & RequestResources.UserInfoList) != RequestResources.None)
						{
							num |= 64;
							num |= 128;
						}
						if ((requestResources2 & RequestResources.WebProperties) != RequestResources.None)
						{
							num |= 272;
						}
						if ((requestResources2 & RequestResources.Features) != RequestResources.None)
						{
							num |= 528;
						}
						if ((requestResources2 & RequestResources.NavigationStructure) != RequestResources.None)
						{
							num |= 1040;
						}
						if ((requestResources2 & RequestResources.RelatedFields) != RequestResources.None)
						{
							num |= 32768;
						}
						if ((requestResources2 & RequestResources.List) == RequestResources.None)
						{
							flag = false;
						}
						if (num != 0)
						{
							spweb.SetMondoProcHint(num);
						}
					}
					IContextInitialize contextInitialize = httpApplication.Context.Handler as IContextInitialize;
					if (contextInitialize != null)
					{
						contextInitialize.OnPreContextInitialized(spweb);
					}
					if (flag)
					{
						Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(httpApplication.Request, "List", SPRequestParameterSource.QueryStringValues);
						if (guid == null)
						{
							guid = SPRequestParameterUtility.TryGetValue<Guid?>(httpApplication.Request, "ListId", SPRequestParameterSource.QueryStringValues);
						}
						if (guid != null)
						{
							using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
							{
								try
								{
									if (requestResources != null && requestResources.RequestViewGuid != Guid.Empty)
									{
										spweb.Request.SetRequesdtViewGuid(requestResources.RequestViewGuid);
									}
									spweb.Lists.GetList(guid.Value, true);
								}
								catch
								{
								}
							}
						}
					}
					SPUtility.SetThreadCulture(spweb);
				}
			}
		}
	}
}
