using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Routing;
using System.Web.OData;
using System.Web.OData.Extensions;
using System.Web.OData.Query;
using System.Web.OData.Query.Validators;
using System.Web.OData.Routing;
using System.Web.Script.Serialization;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Webhooks;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Edm;
using Microsoft.Vroom.Models.Facets;

namespace Microsoft.Vroom.Providers;

internal class SPVroomWebhookItemEventReceiver : SPWebhookItemEventReceiver
{
	private class WebhookFilterQueryValidator : FilterQueryValidator
	{
		private static HashSet<string> allowedProperties = new HashSet<string> { "name", "file", "folder", "size" };

		public WebhookFilterQueryValidator(DefaultQuerySettings defaultQuerySettings)
			: base(defaultQuerySettings)
		{
		}

		public override void ValidateSingleComplexNode(SingleComplexNode singleComplexNode, ODataValidationSettings settings)
		{
			if (!allowedProperties.Contains(((IEdmNamedElement)singleComplexNode.Property).Name))
			{
				((FilterQueryValidator)this).ValidateSingleComplexNode(singleComplexNode, settings);
			}
		}

		public override void ValidateSingleValuePropertyAccessNode(SingleValuePropertyAccessNode propertyAccessNode, ODataValidationSettings settings)
		{
			if (!allowedProperties.Contains(((IEdmNamedElement)propertyAccessNode.Property).Name))
			{
				((FilterQueryValidator)this).ValidateSingleValuePropertyAccessNode(propertyAccessNode, settings);
			}
		}
	}

	private static readonly Guid filterKillSwitch = new Guid("323D5686-7BB7-491F-8FF7-6C38ABF7D645");

	private static readonly HashSet<string> EventsSupportingFiltering = new HashSet<string> { "ItemAddedEventName", "ItemUpdated" };

	internal static void ValidateFilters(string resource)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		FilterQueryOption val = FilterQueryOptionSetup(resource);
		ODataValidationSettings val2 = new ODataValidationSettings();
		val2.AllowedArithmeticOperators = (AllowedArithmeticOperators)0;
		val2.AllowedFunctions = (AllowedFunctions)7011327;
		ODataValidationSettings val3 = val2;
		val.Validator = (FilterQueryValidator)(object)new WebhookFilterQueryValidator(new DefaultQuerySettings());
		val.Validate(val3);
	}

	protected override void EnqueueWorkItem(SPSite targetSite, string eventType, SPItemEventProperties properties, SPWebhookProperties webhookProperties, SPWebhookWorkItemProperties workItemProperties, SPReliabilityMonitor monitor)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (webhookProperties.ExpirationDateTime.ToUniversalTime() < DateTime.UtcNow)
		{
			flag = true;
		}
		else
		{
			int count = properties.AfterProperties.Properties.Count;
			bool flag2 = EventsSupportingFiltering.Contains(eventType);
			if (flag2 && webhookProperties.Resource != null && count == 0)
			{
				((SPReliabilityMonitorBase)monitor).Success((Dictionary<string, object>)null);
				return;
			}
			if (flag2 && webhookProperties.Resource != null && count != 0 && !SPKillSwitch.IsActivated(filterKillSwitch, "7/31/2017", "VroomFasterWebhooks") && !MatchFilter(webhookProperties, properties))
			{
				ULS.SendTraceTag(24127555u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "The event does not match filter and no notification is sent");
				((SPReliabilityMonitorBase)monitor).Success((Dictionary<string, object>)null);
				return;
			}
			SPWebhookNotificationSender val = new SPWebhookNotificationSender(new JavaScriptSerializer());
			SPWebhookNotificationStatus val2 = val.SendWebhookNotification((SPWorkItem)null, workItemProperties, properties.WebId);
			if ((int)val2 == 0)
			{
				((SPReliabilityMonitorBase)monitor).Success((Dictionary<string, object>)null);
			}
			else
			{
				flag = true;
				workItemProperties.NumberOfRetries += 1;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(25564751u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Enqueuing event for asynchronous sending due to {0}", new object[1] { (workItemProperties.NumberOfRetries > 0) ? "a failed synchronous attempt" : "the event receiver expiring" });
			((SPWebhookItemEventReceiver)this).EnqueueWorkItem(targetSite, eventType, properties, webhookProperties, workItemProperties, monitor);
		}
	}

	private static SPFileSystemObjectType FileObjectType(SPItemEventProperties properties)
	{
		object obj = properties.AfterProperties["vti_foldersubfolderitemcount"];
		object obj2 = properties.BeforeProperties["vti_foldersubfolderitemcount"];
		if (obj == null && obj2 == null)
		{
			return (SPFileSystemObjectType)0;
		}
		return (SPFileSystemObjectType)1;
	}

	private static FilterQueryOption FilterQueryOptionSetup(string resource)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		int startIndex = resource.IndexOf("?filter=") + 8;
		string text = resource.Substring(startIndex);
		IEdmModel val = Selma.Get<IEdmModelFactory>().CreateModel();
		ODataPathSegment[] array = (ODataPathSegment[])(object)new ODataPathSegment[0];
		ODataPath val2 = new ODataPath(array);
		ODataQueryContext val3 = new ODataQueryContext(val, typeof(Item), val2);
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, "http://fake/items?$filter={encodedFilter}");
		ODataPathRouteConstraint val4 = new ODataPathRouteConstraint("items");
		IHttpRoute val5 = (IHttpRoute)new ODataRoute("items", val4);
		HttpRouteCollection val6 = new HttpRouteCollection("/fake");
		val6.Add("/items", val5);
		HttpRoute val7 = new HttpRoute();
		val6.Add("/", (IHttpRoute)(object)val7);
		HttpConfiguration val8 = new HttpConfiguration(val6);
		HttpConfigurationExtensions.MapODataServiceRoute(val8, "items", "", val);
		HttpRequestMessageExtensions.SetConfiguration(httpRequestMessage, val8);
		HttpRequestMessageExtensions.CreateRequestContainer(httpRequestMessage, "items");
		new ODataQueryOptions<Item>(val3, httpRequestMessage);
		IEdmType val9 = (IEdmType)(object)val.FindDeclaredType("oneDrive.item");
		IEdmNavigationSource navigationSource = val2.NavigationSource;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("$filter", text);
		ODataQueryOptionParser val10 = new ODataQueryOptionParser(val, val9, navigationSource, (IDictionary<string, string>)dictionary);
		return new FilterQueryOption(text, val3, val10);
	}

	private static bool MatchFilter(SPWebhookProperties webhookProperties, SPItemEventProperties properties)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		bool result = false;
		ODataQuerySettings val = new ODataQuerySettings();
		FilterQueryOption val2 = FilterQueryOptionSetup(webhookProperties.Resource);
		Item val3 = new Item();
		SPFileSystemObjectType val4 = FileObjectType(properties);
		if ((int)val4 == 0)
		{
			val3.File = new FileFacet();
		}
		else if ((int)val4 == 1)
		{
			val3.Folder = new FolderFacet();
		}
		string afterUrl = properties.AfterUrl;
		string name = null;
		if (afterUrl != null)
		{
			int startIndex = afterUrl.LastIndexOf("/") + 1;
			name = afterUrl.Substring(startIndex);
		}
		val3.Name = name;
		object obj = properties.AfterProperties["vti_filesize"];
		if (obj != null)
		{
			val3.Size = long.Parse(obj.ToString());
		}
		List<Item> list = new List<Item>();
		list.Add(val3);
		IQueryable queryable = list.AsQueryable();
		if (val2 == null)
		{
			return false;
		}
		IQueryable queryable2;
		try
		{
			queryable2 = val2.ApplyTo(queryable, val);
		}
		catch (Exception)
		{
			return false;
		}
		IEnumerator enumerator = queryable2.GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				result = true;
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return result;
	}
}
