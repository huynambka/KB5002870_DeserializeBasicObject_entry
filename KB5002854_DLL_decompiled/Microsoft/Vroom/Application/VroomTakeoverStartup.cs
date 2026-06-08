using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Reflection;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Routing;
using System.Web.OData.Routing;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.Owin;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Application.Middleware;
using Microsoft.Vroom.Application.Routing;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using Owin;

namespace Microsoft.Vroom.Application;

internal class VroomTakeoverStartup : VroomStartupBase
{
	private static readonly Guid VroomTakeoverKillswitch = new Guid("21B0D5DE-F3A2-4BDE-AC67-B53AA2D685F0");

	private static readonly ConcurrentDictionary<Type, TakeoverReadyAttribute> ControllerTakeovers = new ConcurrentDictionary<Type, TakeoverReadyAttribute>();

	private static readonly ConcurrentDictionary<MethodInfo, TakeoverReadyAttribute> ActionTakeovers = new ConcurrentDictionary<MethodInfo, TakeoverReadyAttribute>();

	private readonly ISelma selma;

	private readonly IVroomULS vroomULS;

	public override string RoutePrefix => "_api/v2.0";

	public override string PathMatch => "/_vti_bin/client.svc/v2.0";

	public VroomTakeoverStartup(ISelma selma, IVroomULS vroomULS)
		: base(selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)vroomULS, "vroomULS");
		this.selma = selma;
		this.vroomULS = vroomULS;
	}

	public override bool ShouldHandleRequest(IOwinContext owinContext)
	{
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected O, but got Unknown
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected O, but got Unknown
		try
		{
			ISelmaScope val = selma.Get<ISelmaScope>();
			try
			{
				selma.Set<IOwinRequest>(owinContext.Request);
				IFeatureHelper featureHelper = selma.Get<IFeatureHelper>();
				if (featureHelper.IsKilled(VroomTakeoverKillswitch, "03/06/2018", "VroomTakeoverKillswitch"))
				{
					return false;
				}
				switch (owinContext.Request.Query["VroomTakeover"])
				{
				case "0":
					return false;
				case "1":
					return true;
				default:
				{
					Uri uri = owinContext.Request.Uri;
					if (uri.PathAndQuery.StartsWith(((VroomStartupBase)this).PathMatch))
					{
						uri = new Uri(uri, "/" + ((VroomStartupBase)this).RoutePrefix + uri.PathAndQuery.Substring(((VroomStartupBase)this).PathMatch.Length));
					}
					HttpRequestMessage httpRequestMessage = new HttpRequestMessage(new HttpMethod(owinContext.Request.Method), uri);
					HttpRequestMessageExtensions.SetConfiguration(httpRequestMessage, ((VroomStartupBase)this).HttpConfiguration);
					IHttpRouteData routeData = ((VroomStartupBase)this).HttpConfiguration.Routes.GetRouteData(httpRequestMessage);
					if (routeData == null)
					{
						return false;
					}
					HttpRequestMessageExtensions.SetRouteData(httpRequestMessage, routeData);
					IHttpControllerSelector httpControllerSelector = ServicesExtensions.GetHttpControllerSelector(((VroomStartupBase)this).HttpConfiguration.Services);
					HttpControllerDescriptor val2 = httpControllerSelector.SelectController(httpRequestMessage);
					if (val2 == null)
					{
						return false;
					}
					TakeoverReadyAttribute orAdd = ControllerTakeovers.GetOrAdd(val2.ControllerType, (Func<Type, TakeoverReadyAttribute>)((Type type) => ((MemberInfo)type).GetCustomAttribute<TakeoverReadyAttribute>()));
					if (orAdd != null)
					{
						bool flag = orAdd.KillSwitch == null || !featureHelper.IsKilled(Guid.Parse(orAdd.KillSwitch), "03/06/2018", "VroomTakeover_" + val2.ControllerName);
						vroomULS.SendTraceTag("[Vroom] Takeover detected for controller '" + val2.ControllerName + "' with killswitch '" + (orAdd.KillSwitch ?? string.Empty) + "'. Result: " + flag).ID(TaggingUtilities.ReserveTag(36726464u));
						return flag;
					}
					HttpControllerContext val3 = new HttpControllerContext(((VroomStartupBase)this).HttpConfiguration, routeData, httpRequestMessage);
					val3.ControllerDescriptor = val2;
					HttpControllerContext val4 = val3;
					ODataActionSelector val5 = new ODataActionSelector(ServicesExtensions.GetActionSelector(((VroomStartupBase)this).HttpConfiguration.Services));
					ReflectedHttpActionDescriptor val6;
					try
					{
						HttpActionDescriptor obj = val5.SelectAction(val4);
						val6 = (ReflectedHttpActionDescriptor)(object)((obj is ReflectedHttpActionDescriptor) ? obj : null);
					}
					catch (HttpResponseException)
					{
						return false;
					}
					if (val6 == null)
					{
						return false;
					}
					orAdd = ActionTakeovers.GetOrAdd(val6.MethodInfo, (Func<MethodInfo, TakeoverReadyAttribute>)((MethodInfo methodInfo) => ((MemberInfo)methodInfo).GetCustomAttribute<TakeoverReadyAttribute>()));
					if (orAdd != null)
					{
						bool flag2 = orAdd.KillSwitch == null || !featureHelper.IsKilled(Guid.Parse(orAdd.KillSwitch), "03/06/2018", string.Concat("VroomTakeover_", val2.ControllerType, ".", ((HttpActionDescriptor)val6).ActionName));
						vroomULS.SendTraceTag("[Vroom] Takeover detected for action '" + val2.ControllerName + "." + ((HttpActionDescriptor)val6).ActionName + "' with killswitch '" + (orAdd.KillSwitch ?? string.Empty) + "'. Result: " + flag2).ID(TaggingUtilities.ReserveTag(36726465u));
						return flag2;
					}
					return false;
				}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex2)
		{
			try
			{
				vroomULS.SendTraceTag("[Vroom] Unexpected failure during takeover evaluation: " + ex2, (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36726466u));
			}
			catch
			{
			}
			return false;
		}
	}

	protected override void AppConfiguration(IAppBuilder appBuilder)
	{
		AppBuilderUseExtensions.Use<InitializeSharePointMiddleware>(appBuilder, new object[1] { selma });
		AppBuilderUseExtensions.Use<InitializeVroomSPContextMiddleware>(appBuilder, new object[1] { selma });
		AppBuilderUseExtensions.Use<CacheControlMiddleware>(appBuilder, new object[1] { selma });
		AppBuilderUseExtensions.Use<VroomVersionHeaderMiddleware>(appBuilder, new object[1] { "2.0" });
	}
}
