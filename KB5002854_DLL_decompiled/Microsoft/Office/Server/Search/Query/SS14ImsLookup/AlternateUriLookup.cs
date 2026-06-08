using System;
using BihConsumerInterop;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.Query.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

[Serializable]
internal class AlternateUriLookup : IAlternateUriLookup
{
	private static string componentName = typeof(AlternateUriLookup).FullName;

	[NonSerialized]
	private static readonly BihConsumerRetail bihConsumerObject = new BihConsumerRetail(string.Empty, "AlternateUriLookup");

	private string nodeName;

	public string LookupAlternateUri(string uriPath, SPUrlZone zone)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		nodeName = ((EvaluatorBinderSource.GetNodeLocal() == null) ? "UnknownComponent" : EvaluatorBinderSource.GetNodeLocal().NodeProperties["Node.Name"].ToString());
		if (!Uri.TryCreate(uriPath, UriKind.Absolute, out var result))
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15))
			{
				ULS.SendTraceTag(2200274u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : " + $"The URL string: <name>{uriPath}</name> does not represent a valid absolute URL. Ignoring...");
			}
			return uriPath;
		}
		SPAlternateUrl val = null;
		try
		{
			bihConsumerObject.BehaveAndThrow("AlternateUriLookup::LookupAlternateUri", new Exception());
			val = SPAlternateUrl.Lookup(result);
		}
		catch (Exception)
		{
			SearchFoundationEvents.SendAlternateUrlMappingServiceNotAvailableEvent();
			throw;
		}
		SPAlternateUrl val2 = null;
		if (val != null && (SPPersistedObject)(object)val.Collection != (SPPersistedObject)null)
		{
			val2 = val.Collection.GetResponseUrl(zone, false);
		}
		string text = null;
		if (val2 != null)
		{
			text = AlternateUriUtils.BuildOutgoingUri(uriPath, val2.Uri);
		}
		string text2 = text ?? uriPath;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2200275u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + $"Alternate URI lookup done. Incoming URI: '<name>{uriPath}</name>', URL zone: '<name>{zone}</name>', Outgoing URI: '<name>{text2}</name>'");
		}
		return text2;
	}
}
