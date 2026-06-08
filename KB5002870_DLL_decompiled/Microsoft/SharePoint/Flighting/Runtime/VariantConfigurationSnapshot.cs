using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Flighting.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class VariantConfigurationSnapshot
{
	internal IDictionary<string, SPAssignedFlight> AssignedFlights;

	protected string _snippetForJavaScript;

	protected string _clientSnippet;

	protected int[] _vector;

	private static readonly Guid s_clientFeaturesKillSwitch = new Guid("5DB619C6-4699-4E5D-BED8-123EFA5A2D2F");

	internal abstract string SnippetForJavaScript { get; }

	internal abstract string ClientSnippet { get; }

	internal abstract int[] ClientVector { get; }

	public abstract T GetExpFeature<T>(ExpFeatureId id, params KeyValuePair<string, string>[] extraContext) where T : class, IExpFeature;

	public abstract void AssignAllFlights();

	protected void GenerateClientSnippet()
	{
		TraceSeverity traceLevel = ((!SPKillSwitch.IsActivated(s_clientFeaturesKillSwitch, "7/20/2017", "bump monitored scope severity")) ? TraceSeverity.High : TraceSeverity.Verbose);
		using (new SPMonitoredScope("Flighting: Processing client features", traceLevel))
		{
			int num = ExpFeaturesLoader.MaxClientFeatureId + 1;
			BitArray bitArray = new BitArray(num);
			bool flag = false;
			for (int i = 0; i < ExpFeaturesLoader.ExpFeatureClientNames.Count; i++)
			{
				int value = ExpFeaturesLoader.ExpFeatureClientNames[i].Value;
				IExpFeatureClient expFeature = GetExpFeature<IExpFeatureClient>((ExpFeatureId)value, new KeyValuePair<string, string>[0]);
				if (expFeature != null && expFeature.Enabled)
				{
					flag = true;
					bitArray[value] = true;
				}
			}
			if (flag)
			{
				_vector = new int[(num + 31) / 32];
				bitArray.CopyTo(_vector, 0);
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				_clientSnippet = javaScriptSerializer.Serialize(_vector);
				if (!string.IsNullOrEmpty(_clientSnippet))
				{
					_snippetForJavaScript = string.Format(CultureInfo.InvariantCulture, "Flighting.ExpFeatures = {0};", new object[1] { _clientSnippet });
				}
			}
			ULS.SendTraceTag(6403284u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Client Snippet is: {0}", _clientSnippet);
		}
	}
}
