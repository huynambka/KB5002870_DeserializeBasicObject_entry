using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using AngleSharp.Dom;
using AngleSharp.Dom.Html;
using AngleSharp.Parser.Html;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.ClientSideComponent;

public class ClientSidePageGenerator : IClientSidePageGenerator
{
	private static readonly string ClientAppIdFieldName = "ClientSideApplicationId";

	private static readonly string LayoutContentFieldName = "LayoutWebpartsContent";

	private static readonly string CanvasContentFieldName = "CanvasContent1";

	private static readonly string ComponentDependencyAttributeName = "data-sp-component-dependency";

	private static readonly string ControlDataAttribute = "data-sp-controldata";

	private static readonly string AuthoringCanvasContentFieldType = "HTML";

	private static readonly Regex ComponentIdDivRegex = new Regex("<div\\s+data-sp-componentid[^>]*>\\s*([^<]*)\\s*<\\/div>", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private HttpResponse response;

	private IClientSideDevCookie devCookie;

	private SPClientSideComponentManifestReader componentManifestReader;

	private SPList currentList;

	private SPListItem currentListItem;

	private SPClientSideHtmlGenerator htmlGenerator;

	private Guid appComponentId = Guid.Empty;

	private HashSet<Guid> componentIds;

	private IDictionary<string, SPClientSideComponentManifest> webPartManifests;

	internal static bool AllowFraming
	{
		get
		{
			if (HttpContext.Current != null)
			{
				HttpRequest request = HttpContext.Current.Request;
				if (((request.UrlReferrer != null && (request.UrlReferrer.Host.ToLower(CultureInfo.InvariantCulture).EndsWith("teams.microsoft.com") || request.UrlReferrer.Host.ToLower(CultureInfo.InvariantCulture).EndsWith(".skype.com") || request.UrlReferrer.Host.Equals(request.Url.Host, StringComparison.OrdinalIgnoreCase))) || SharePointDesktopUtilities.IsSharePointDesktop(request)) && request.HttpMethod.ToLower() == "get" && request.Url.Scheme.ToLower() == "https")
				{
					return true;
				}
			}
			return false;
		}
	}

	public ClientSidePageGenerator()
	{
		if (SPContext.Current == null)
		{
			throw new ClientSideComponentException(ClientSideComponentException.ErrorType.InvalidContext);
		}
	}

	public void Initialize(Guid appComponentId = default(Guid), IEnumerable<Guid> componentIds = null, HttpResponse response = null, IClientSideDevCookie devCookie = null)
	{
		this.response = response;
		this.appComponentId = appComponentId;
		initializeContext();
		this.componentIds = new HashSet<Guid>();
		this.componentIds.Add(this.appComponentId);
		if (componentIds != null)
		{
			this.componentIds.UnionWith(componentIds);
		}
		this.devCookie = devCookie ?? new SPClientSideDevCookie();
		componentManifestReader = new SPClientSideComponentManifestReader();
		htmlGenerator = new SPClientSideHtmlGenerator(currentList, currentListItem, this.response, this.devCookie);
		ConfigureAllowFraming();
	}

	[Obsolete("Use Render(HtmlTextWriter)")]
	public string GetHtmlDocument()
	{
		string text = "";
		bool flag = false;
		if (devCookie.IsEmpty)
		{
			text = GetHtmlDocumentWithoutDevCookie();
		}
		else
		{
			text = GetHtmlDocumentUsingDevCookie();
			flag = true;
		}
		SPUserEngagement.WriteLog("SPFxGeneratedAppHtml", new Dictionary<string, object>
		{
			{ "AppId", appComponentId },
			{ "DevCookie", flag }
		});
		return text;
	}

	public void GetPrefetchedData(HttpResponse response)
	{
		IDictionary<string, SPClientSideComponentManifest> dictionary = webPartManifests ?? new Dictionary<string, SPClientSideComponentManifest>();
		IList<SPClientSidePrefetchDataGenerator> prefetchDataGenerators = SPClientSidePrefetchDataGeneratorFactory.GetPrefetchDataGenerators(currentListItem, dictionary);
		foreach (SPClientSidePrefetchDataGenerator item in prefetchDataGenerators)
		{
			item.GetPrefetchedData(response);
		}
	}

	private void LoadApplicationManifest(out SPClientSideApplicationManifest applicationManifest, out SPClientSideComponentQueryResultCollection manifests)
	{
		manifests = GetManifests(componentIds, SPContext.Current.Web);
		if (!manifests.TryGetValue(appComponentId, out var result) || result == null || result.Status != SPClientSideQueryStatus.Success)
		{
			ULS.SendTraceTag(22086030u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, $"[RacerClientSidePageGenerator.Render] Can't find application manifest with id '{appComponentId}'.");
			throw new ClientSideComponentException(ClientSideComponentException.ErrorType.ComponentIdNotFound, appComponentId.ToString());
		}
		applicationManifest = result.ManifestObject as SPClientSideApplicationManifest;
	}

	public void Render(HtmlTextWriter writer)
	{
		bool flag = false;
		LoadApplicationManifest(out var applicationManifest, out var manifests);
		if (!devCookie.IsEmpty)
		{
			htmlGenerator.Render(applicationManifest, manifests, writer, devCookie.NoRedirectOnJSError, devCookie.UseDebugScripts, devCookie.CurrentCulture, devCookie.ModuleLoaderPath, devCookie.ListItemSerializationOption);
			flag = true;
		}
		else
		{
			htmlGenerator.Render(applicationManifest, manifests, writer);
		}
		SPUserEngagement.WriteLog("SPFxGeneratedAppHtml", new Dictionary<string, object>
		{
			{ "AppId", appComponentId },
			{ "DevCookie", flag }
		});
	}

	[Obsolete("Use ClientSidePageGenerator.Render(HtmlTextWriter)")]
	public void Render(HttpResponse response)
	{
		using HtmlTextWriter writer = new HtmlTextWriter(new StreamWriter(response.OutputStream));
		Render(writer);
	}

	public void RenderScript(HtmlTextWriter writer, bool redirectOnError = false)
	{
		bool flag = false;
		SPClientSideComponentQueryResultCollection manifests = GetManifests(componentIds, SPContext.Current.Web);
		if (!manifests.TryGetValue(appComponentId, out var result) || result == null || result.Status != SPClientSideQueryStatus.Success)
		{
			ULS.SendTraceTag(22290655u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, $"[RacerClientSidePageGenerator.Render] Can't find application manifest with id '{appComponentId}'.");
			throw new ClientSideComponentException(ClientSideComponentException.ErrorType.ComponentIdNotFound, appComponentId.ToString());
		}
		if (!devCookie.IsEmpty)
		{
			bool flag2 = redirectOnError || !devCookie.NoRedirectOnJSError;
			htmlGenerator.RenderSpfxScripts(result.ManifestObject as SPClientSideApplicationManifest, manifests, writer, !flag2, devCookie.UseDebugScripts, devCookie.CurrentCulture, devCookie.ModuleLoaderPath, devCookie.ListItemSerializationOption);
			flag = true;
		}
		else
		{
			htmlGenerator.RenderSpfxScripts(result.ManifestObject as SPClientSideApplicationManifest, manifests, writer, !redirectOnError);
		}
		SPUserEngagement.WriteLog("SPFxGeneratedAppScript", new Dictionary<string, object>
		{
			{ "AppId", appComponentId },
			{ "DevCookie", flag }
		});
	}

	public void RenderJson()
	{
		if (response == null)
		{
			throw new InvalidOperationException();
		}
		LoadApplicationManifest(out var applicationManifest, out var manifests);
		SPClientSideJavaScriptGenerator sPClientSideJavaScriptGenerator = new SPClientSideJavaScriptGenerator(currentList, currentListItem);
		bool flag = !devCookie.IsEmpty;
		string s = (flag ? sPClientSideJavaScriptGenerator.GeneratePageContextJson(applicationManifest, manifests, devCookie.NoRedirectOnJSError, devCookie.CurrentCulture, devCookie.ListItemSerializationOption, devCookie.UseDebugScripts) : sPClientSideJavaScriptGenerator.GeneratePageContextJson(applicationManifest, manifests));
		response.Clear();
		response.ContentType = "application/json";
		response.Write(s);
		SPUserEngagement.WriteLog("SPFxGeneratedAppJson", new Dictionary<string, object>
		{
			{ "AppId", appComponentId },
			{ "DevCookie", flag }
		});
	}

	private void ConfigureAllowFraming()
	{
		if (AllowFraming)
		{
			HttpContext.Current.Items[SPRequestModule.AllowFramingFlag] = true;
		}
	}

	[Obsolete("Replaced with RenderWithoutDevCookie()")]
	private string GetHtmlDocumentWithoutDevCookie()
	{
		SPClientSideComponentQueryResult clientSideComponentQueryResult = componentManifestReader.GetClientSideComponentQueryResult(appComponentId);
		if (!(clientSideComponentQueryResult.ManifestObject is SPClientSideApplicationManifest manifest))
		{
			throw new ClientSideComponentException(ClientSideComponentException.ErrorType.ComponentIdNotFound, appComponentId.ToString());
		}
		return htmlGenerator.GenerateHtmlMarkup(manifest);
	}

	[Obsolete("Replaced with RenderWithDevCookie()")]
	private string GetHtmlDocumentUsingDevCookie()
	{
		SPClientSideApplicationManifest sPClientSideApplicationManifest = null;
		_ = devCookie.BuildId;
		_ = devCookie.ComponentIds;
		string moduleLoaderPath = devCookie.ModuleLoaderPath;
		string listItemSerializationOption = devCookie.ListItemSerializationOption;
		bool noRedirectOnJSError = devCookie.NoRedirectOnJSError;
		bool useDebugScripts = devCookie.UseDebugScripts;
		CultureInfo currentCulture = devCookie.CurrentCulture;
		SPClientSideComponentQueryResult clientSideComponentQueryResult = componentManifestReader.GetClientSideComponentQueryResult(appComponentId);
		sPClientSideApplicationManifest = LocalizedManifestHelper.GetLocalizedApplicationManifest(clientSideComponentQueryResult.ManifestObject as SPClientSideApplicationManifest, currentCulture, useDebugScripts);
		if (sPClientSideApplicationManifest == null)
		{
			throw new ClientSideComponentException(ClientSideComponentException.ErrorType.ComponentIdNotFound, appComponentId.ToString());
		}
		return htmlGenerator.GenerateHtmlMarkup(sPClientSideApplicationManifest, noRedirectOnJSError, useDebugScripts, currentCulture, moduleLoaderPath, listItemSerializationOption);
	}

	private void RenderWithoutDevCookie(HtmlTextWriter writer)
	{
		SPClientSideComponentQueryResult clientSideComponentQueryResult = componentManifestReader.GetClientSideComponentQueryResult(appComponentId, devCookie);
		if (!(clientSideComponentQueryResult.ManifestObject is SPClientSideApplicationManifest applicationManifest))
		{
			throw new ClientSideComponentException(ClientSideComponentException.ErrorType.ComponentIdNotFound, appComponentId.ToString());
		}
		htmlGenerator.Render(applicationManifest, null, writer);
		SPUserEngagement.WriteLog("SPFxRenderedAppHtml", new Dictionary<string, object>(1) { { "AppId", appComponentId } });
	}

	private SPClientSideComponentQueryResultCollection GetManifests(IEnumerable<Guid> manifestIds, SPWeb web)
	{
		if (manifestIds == null)
		{
			ULS.SendTraceTag(22086031u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[RacerClientSidePageGenerator.GetManifests] Manifest ids list is null.");
			throw new ArgumentNullException("manifestIds");
		}
		if (web == null)
		{
			ULS.SendTraceTag(22086032u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[RacerClientSidePageGenerator.GetManifests] Web is null.");
			throw new ArgumentNullException("web");
		}
		HashSet<Guid> hashSet = new HashSet<Guid>(manifestIds);
		HashSet<Guid> canvasContentIds = GetComponentIdsFromCanvasContent(currentListItem);
		hashSet.UnionWith(canvasContentIds);
		if (SPClientSideFrameworkFlights.IsCustomActionsInModernPageEnabled())
		{
			GetPageCustomActionIds(hashSet);
		}
		SPClientSideComponentQueryResultCollection clientSideComponentQueryResultCollection = componentManifestReader.GetClientSideComponentQueryResultCollection(hashSet.ToArray(), web, devCookie);
		webPartManifests = (from qr in clientSideComponentQueryResultCollection.Items.Where((SPClientSideComponentQueryResult qr) => canvasContentIds.Contains(qr.IdGuid)).Where(delegate(SPClientSideComponentQueryResult qr)
			{
				if (qr.Status == SPClientSideQueryStatus.Success)
				{
					return true;
				}
				ULS.SendTraceTag(22304648u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Manifest with ID {0} not returned due to status {1}", qr.Id, qr.Status);
				return false;
			})
			select qr.ManifestObject).ToDictionary((SPClientSideComponentManifest manifest) => manifest.Alias);
		return clientSideComponentQueryResultCollection;
	}

	internal static HashSet<Guid> GetComponentIdsFromLayoutContent(SPListItem listItem, int? top = null)
	{
		if (listItem == null)
		{
			ULS.SendTraceTag(23402114u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[RacerClientSidePageGenerator.GetComponentIdsFromLayoutContent] List item is null.");
			return new HashSet<Guid>();
		}
		if (!listItem.Fields.ContainsField(LayoutContentFieldName))
		{
			ULS.SendTraceTag(23402115u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[RacerClientSidePageGenerator.GetComponentIdsFromLayoutContent] Page does not contains LayoutWebpartsContent field.");
			return new HashSet<Guid>();
		}
		string text = listItem[LayoutContentFieldName] as string;
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(23402116u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[RacerClientSidePageGenerator.GetComponentIdsFromLayoutContent] Page contains empty LayoutWebpartsContent field.");
			return new HashSet<Guid>();
		}
		try
		{
			return GetComponentIdsFromLayoutContentImpl(text, top);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(23402117u, ULSCat.msoulscat_WSS_General, ex, "RacerClientSidePageGenerator.GetComponentIdsFromLayoutContent: Unexpected exception occured");
		}
		return new HashSet<Guid>();
	}

	internal static HashSet<Guid> GetComponentIdsFromCanvasContent(SPListItem listItem, int? top = null)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		if (listItem == null)
		{
			ULS.SendTraceTag(22086033u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[RacerClientSidePageGenerator.GetComponentIdsFromCanvasContent] List item is null.");
			return hashSet;
		}
		foreach (SPField field in listItem.Fields)
		{
			if (!(field.TypeAsString == AuthoringCanvasContentFieldType))
			{
				continue;
			}
			using (new SPMonitoredScope("LoadCanvasContentComponents"))
			{
				string text = listItem[field.Id] as string;
				int num = 0;
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				foreach (Match item in ComponentIdDivRegex.Matches(text))
				{
					if (!top.HasValue || ++num <= top.Value)
					{
						if (Guid.TryParse(item.Groups[1].Value, out var result))
						{
							hashSet.Add(result);
							continue;
						}
						ULS.SendTraceTag(22086034u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "[ClientSidePageGenerator.GetComponentIdsFromCanvasContent] Cannot parse {0} as Guid.", new object[1] { item.Groups[1].Value }));
						continue;
					}
					break;
				}
			}
		}
		return hashSet;
	}

	internal static HashSet<Guid> GetDynamicDependeciesFromCanvasContent(SPListItem listItem)
	{
		try
		{
			return GetDynamicDependeciesFromCanvasContentImpl(listItem);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(36570071u, ULSCat.msoulscat_WSS_General, ex, "RacerClientSidePageGenerator.GetDynamicDependeciesFromCanvasContent: Unexpected exception occured");
		}
		return new HashSet<Guid>();
	}

	internal static HashSet<Guid> GetComponentIdsFromLayoutContentImpl(string layoutContent, int? top = null)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		HashSet<Guid> hashSet = new HashSet<Guid>();
		if (string.IsNullOrWhiteSpace(layoutContent))
		{
			return hashSet;
		}
		HtmlParser val = new HtmlParser();
		IHtmlDocument val2 = val.Parse(layoutContent);
		IEnumerable<IElement> enumerable = ((IEnumerable<IElement>)((IParentNode)val2).QuerySelectorAll("div")).Where((IElement m) => m.HasAttribute(ControlDataAttribute));
		foreach (IElement item in enumerable)
		{
			string attribute = item.GetAttribute(ControlDataAttribute);
			if (string.IsNullOrWhiteSpace(attribute))
			{
				continue;
			}
			JToken val3 = null;
			try
			{
				val3 = JToken.Parse(HttpUtility.UrlDecode(attribute));
			}
			catch (Exception)
			{
			}
			if (val3 == null)
			{
				continue;
			}
			JToken val4 = val3.SelectToken("id");
			if (val4 == null)
			{
				continue;
			}
			string text = Extensions.Value<string>((IEnumerable<JToken>)val4);
			if (Guid.TryParse(text, out var result))
			{
				hashSet.Add(result);
				if (top.HasValue && hashSet.Count() == top.Value)
				{
					break;
				}
			}
			else
			{
				ULS.SendTraceTag(23402118u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[RacerClientSidePageGenerator.GetComponentIdsFromLayoutContentImpl] LayoutWebpartsContent component Id {0} could not be parsed as valid Guid.", text);
			}
		}
		return hashSet;
	}

	private static HashSet<Guid> GetDynamicDependeciesFromCanvasContentImpl(SPListItem listItem)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		HashSet<Guid> hashSet = new HashSet<Guid>();
		if (listItem == null)
		{
			ULS.SendTraceTag(36570072u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[RacerClientSidePageGenerator.GetDynamicDependeciesFromCanvasContentImpl] List item is null.");
			return hashSet;
		}
		using (new SPMonitoredScope("GetDynamicDependeciesFromCanvasContentImpl:GetDynamicDependencyComponents", TraceSeverity.Verbose, new SPExecutionTimeCounter()))
		{
			if (!listItem.Fields.ContainsField(CanvasContentFieldName))
			{
				return hashSet;
			}
			string text = listItem[CanvasContentFieldName] as string;
			if (!string.IsNullOrEmpty(text))
			{
				HtmlParser val = new HtmlParser();
				IHtmlDocument val2 = null;
				try
				{
					val2 = val.Parse(text);
				}
				catch (Exception)
				{
					val2 = val.Parse(HttpUtility.UrlDecode(text));
				}
				IEnumerable<IElement> enumerable = ((IEnumerable<IElement>)((IParentNode)val2).QuerySelectorAll("div")).Where((IElement m) => m.HasAttribute(ComponentDependencyAttributeName));
				foreach (IElement item in enumerable)
				{
					string attribute = item.GetAttribute(ComponentDependencyAttributeName);
					if (!string.IsNullOrWhiteSpace(attribute))
					{
						if (Guid.TryParse(attribute, out var result))
						{
							hashSet.Add(result);
							continue;
						}
						ULS.SendTraceTag(36570073u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "[ClientSidePageGenerator.GetDynamicDependeciesFromCanvasContentImpl] Cannot parse {0} as Guid.", new object[1] { attribute }));
					}
				}
			}
		}
		return hashSet;
	}

	private void RenderWithDevCookie(HtmlTextWriter writer)
	{
		SPClientSideApplicationManifest sPClientSideApplicationManifest = null;
		_ = devCookie.BuildId;
		_ = devCookie.ComponentIds;
		string moduleLoaderPath = devCookie.ModuleLoaderPath;
		string listItemSerializationOption = devCookie.ListItemSerializationOption;
		bool noRedirectOnJSError = devCookie.NoRedirectOnJSError;
		bool useDebugScripts = devCookie.UseDebugScripts;
		CultureInfo currentCulture = devCookie.CurrentCulture;
		SPClientSideComponentQueryResult clientSideComponentQueryResult = componentManifestReader.GetClientSideComponentQueryResult(appComponentId, devCookie);
		sPClientSideApplicationManifest = LocalizedManifestHelper.GetLocalizedApplicationManifest(clientSideComponentQueryResult.ManifestObject as SPClientSideApplicationManifest, currentCulture, useDebugScripts);
		if (sPClientSideApplicationManifest == null)
		{
			throw new ClientSideComponentException(ClientSideComponentException.ErrorType.ComponentIdNotFound, appComponentId.ToString());
		}
		htmlGenerator.Render(sPClientSideApplicationManifest, null, writer, noRedirectOnJSError, useDebugScripts, currentCulture, moduleLoaderPath, listItemSerializationOption, preload: false);
	}

	private void populateCurrentListItem()
	{
		if (currentListItem == null && SPContext.Current.ListItem != null && currentList != null)
		{
			if (!SPContext.CurrentItemRenderedFromCurrentMetainfo)
			{
				currentListItem = SPContext.Current.ListItem;
			}
			if (currentListItem == null)
			{
				currentListItem = currentList.GetItemById(SPContext.Current.ItemId);
			}
		}
	}

	private void initializeContext()
	{
		if (SPContext.Current.List != null)
		{
			currentList = SPContext.Current.List;
		}
		if (SPContext.Current.ListItem != null)
		{
			populateCurrentListItem();
			if (appComponentId == Guid.Empty)
			{
				if (currentList.Fields.ContainsFieldWithStaticName(ClientAppIdFieldName))
				{
					object obj = currentListItem[ClientAppIdFieldName];
					if (obj != null)
					{
						if (!Guid.TryParse(obj.ToString(), out appComponentId))
						{
							if (string.IsNullOrEmpty(obj.ToString()))
							{
								ULS.SendTraceTag(24912709u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Loading a modern page, AppId field exists, but value is empty.");
							}
							else
							{
								ULS.SendTraceTag(24912710u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Loading a modern page, AppId field exists, but value{0} is invalid.", obj.ToString());
							}
						}
					}
					else
					{
						ULS.SendTraceTag(24912711u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Loading a modern page, AppId field exists, but value is null.");
					}
				}
				else
				{
					ULS.SendTraceTag(24912712u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Loading a modern page, but the list {0} item {1} doesn't contain the AppId field.", currentList.ID, currentListItem.ID);
				}
			}
		}
		if (appComponentId == Guid.Empty && currentList != null)
		{
			SPFolder rootFolder = currentList.RootFolder;
			string text = (string)rootFolder.Properties[ClientAppIdFieldName];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out appComponentId);
			}
		}
		if (appComponentId == Guid.Empty)
		{
			ULS.SendTraceTag(24912713u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Loading a modern page, but there is no App Component ID present.");
			throw new ClientSideComponentException(ClientSideComponentException.ErrorType.NoComponentId);
		}
	}

	private void GetPageCustomActionIds(HashSet<Guid> ids)
	{
		List<SPClientSideCustomActionElement> pageCustomActions = SPClientSideCustomActions.GetPageCustomActions();
		if (pageCustomActions == null)
		{
			return;
		}
		foreach (SPClientSideCustomActionElement item in pageCustomActions)
		{
			if (!ids.Contains(item.ClientSideComponentId))
			{
				ids.Add(item.ClientSideComponentId);
			}
		}
	}
}
