using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Attributes;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Application.Logging;

[PerRequestLifetime]
[TelemetryComponent("Vroom")]
internal class Tracer : ITracer
{
	private enum SPScenarioId
	{
		Unknown
	}

	private enum SPPropertyId
	{
		Unknown,
		SharePoint
	}

	private const int DisableReliabilityMonitorCilBehaviour = 52012;

	private readonly IFeatureHelper featureHelper;

	private readonly ISelma selma;

	private readonly IVroomULS vroomULS;

	private readonly Stopwatch stopwatch = new Stopwatch();

	private readonly Dictionary<string, string> properties = new Dictionary<string, string>();

	public Tracer(ISelma selma, IVroomULS vroomULS, IFeatureHelper featureHelper)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		ObjectExtensions.ThrowIfArgumentNull((object)vroomULS, "vroomULS");
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		this.featureHelper = featureHelper;
		this.selma = selma;
		this.vroomULS = vroomULS;
		stopwatch.Start();
	}

	public ITrace CreateTrace(string traceName)
	{
		return (ITrace)(object)new Trace(traceName, vroomULS);
	}

	public void LogProperty(RequestProperty property, string value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		LogCustomProperty(EnumExtensions.ToStringFast(property), value);
	}

	public void LogCustomProperty(string property, string value)
	{
		properties[property ?? EnumExtensions.ToStringFast((RequestProperty)20)] = value;
		Report($"[Logging] {property} = {value}").ID(TaggingUtilities.ReserveTag(23077782u));
	}

	public string PeekProperty(RequestProperty property)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return PeekCustomProperty(EnumExtensions.ToStringFast(property));
	}

	public string PeekCustomProperty(string property)
	{
		properties.TryGetValue(property ?? EnumExtensions.ToStringFast((RequestProperty)20), out var value);
		return value;
	}

	public void FinalizeLogs()
	{
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected O, but got Unknown
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		stopwatch.Stop();
		if (SPFarm.Local.ServerDebugFlags.Contains(52012))
		{
			Report("Suppressing log as CIL is disabled", (ULSTraceLevel)200, ULSCat.msoulscat_WSS_AppMonitoring).ID(TaggingUtilities.ReserveTag(23077783u));
			return;
		}
		try
		{
			Report("Creating Vroom's reliabilityEvent", (ULSTraceLevel)200, ULSCat.msoulscat_WSS_AppMonitoring).ID(TaggingUtilities.ReserveTag(23077784u));
			string userKey = SPUserEngagement.GetUserKey();
			LogProperty((RequestProperty)7, userKey);
			SPSiteSubscriptionIdentifier id;
			if (featureHelper.IsEnabled(ExpFeatureId.FileServiceV2DeprecateVroomSPContext))
			{
				ISPSite iSPSite = selma.Silent.Get<ISPSite>("ResourceHandle");
				if (iSPSite != null && iSPSite.SiteSubscription != null)
				{
					id = iSPSite.SiteSubscription.Id;
				}
				else
				{
					SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
					if (siteSubscription == null)
					{
						return;
					}
					id = siteSubscription.Id;
				}
			}
			else
			{
				VroomSPContext vroomSPContext = selma.Get<VroomSPContext>();
				SPSiteSubscription siteSubscription2 = vroomSPContext.SPSite.SiteSubscription;
				if (siteSubscription2 == null)
				{
					return;
				}
				id = siteSubscription2.Id;
			}
			ErrorType result;
			QosErrorType val = ((!Enum.TryParse<ErrorType>(PeekProperty((RequestProperty)16), out result)) ? ((QosErrorType)0) : ((QosErrorType)(((int)result == 0) ? 1 : 2)));
			Tuple<Enum, Enum, Enum> loggingEnums = TracerUtilities.GetLoggingEnums(PeekProperty((RequestProperty)3));
			IncomingRequestQosEvent val2 = new IncomingRequestQosEvent(NullableEnum.op_Implicit(loggingEnums.Item3), NullableEnum.op_Implicit((Enum)SPScenarioId.Unknown), NullableEnum.op_Implicit(loggingEnums.Item1), NullableEnum.op_Implicit(loggingEnums.Item2), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), NullableEnum.op_Implicit((Enum)null), false, userKey, SPSiteSubscriptionIdentifier.op_Implicit(id), ULS.CorrelationGetVisibleID());
			((QosEventBase)val2).LatencyMs = (int)stopwatch.ElapsedMilliseconds;
			IncomingRequestQosEvent val3 = val2;
			string text = string.Empty;
			if (properties != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (KeyValuePair<string, string> property in properties)
				{
					stringBuilder.Append($"{property.Key},{property.Value};");
				}
				text = stringBuilder.ToString();
			}
			((QosEventBase)val3).SetResult(val, PeekProperty((RequestProperty)15), 0, text);
			Report("Logging Vroom to SPLogger", (ULSTraceLevel)200, ULSCat.msoulscat_WSS_AppMonitoring).ID(TaggingUtilities.ReserveTag(23077785u));
			SPLogger.LogEvent((object)val3, (SPLogLevel)4, "FinalizeLogs", "d:\\dbs\\el\\zlt\\dev\\sts\\Vroom\\src\\Application\\Logging\\Tracer.cs", 214);
		}
		catch (Exception ex)
		{
			Report(string.Format(CultureInfo.InvariantCulture, "Failed to write QoS event to CIL with exception {0}", new object[1] { ex }), (ULSTraceLevel)10, ULSCat.msoulscat_WSS_AppMonitoring).ID(TaggingUtilities.ReserveTag(23077786u));
		}
	}

	public TriggerOnIdAction Report(string value)
	{
		return Report(value, null);
	}

	internal TriggerOnIdAction Report(string value, ULSTraceLevel? traceLevelOverride, ULSCat traceCategoryOverride = null)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		return new TriggerOnIdAction((Action<string>)delegate(string tagId)
		{
			vroomULS.SendTraceTag(tagId, value, traceLevelOverride, traceCategoryOverride);
		}, value);
	}

	public TriggerOnIdAction Error(string value)
	{
		return Report(value, (ULSTraceLevel)10);
	}
}
