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

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200109A RID: 4250
	public class ClientSidePageGenerator : IClientSidePageGenerator
	{
		// Token: 0x0600AB83 RID: 43907 RVA: 0x0044F0D0 File Offset: 0x0044D2D0
		public ClientSidePageGenerator()
		{
			if (SPContext.Current == null)
			{
				throw new ClientSideComponentException(ClientSideComponentException.ErrorType.InvalidContext);
			}
		}

		// Token: 0x0600AB84 RID: 43908 RVA: 0x0044F0F4 File Offset: 0x0044D2F4
		public void Initialize(Guid appComponentId = default(Guid), IEnumerable<Guid> componentIds = null, HttpResponse response = null, IClientSideDevCookie devCookie = null)
		{
			this.response = response;
			this.appComponentId = appComponentId;
			this.initializeContext();
			this.componentIds = new HashSet<Guid>();
			this.componentIds.Add(this.appComponentId);
			if (componentIds != null)
			{
				this.componentIds.UnionWith(componentIds);
			}
			this.devCookie = devCookie ?? new SPClientSideDevCookie();
			this.componentManifestReader = new SPClientSideComponentManifestReader();
			this.htmlGenerator = new SPClientSideHtmlGenerator(this.currentList, this.currentListItem, this.response, this.devCookie, null, null);
			this.ConfigureAllowFraming();
		}

		// Token: 0x0600AB85 RID: 43909 RVA: 0x0044F188 File Offset: 0x0044D388
		[Obsolete("Use Render(HtmlTextWriter)")]
		public string GetHtmlDocument()
		{
			bool flag = false;
			string text;
			if (this.devCookie.IsEmpty)
			{
				text = this.GetHtmlDocumentWithoutDevCookie();
			}
			else
			{
				text = this.GetHtmlDocumentUsingDevCookie();
				flag = true;
			}
			SPUserEngagement.WriteLog("SPFxGeneratedAppHtml", new Dictionary<string, object>
			{
				{ "AppId", this.appComponentId },
				{ "DevCookie", flag }
			});
			return text;
		}

		// Token: 0x0600AB86 RID: 43910 RVA: 0x0044F1F8 File Offset: 0x0044D3F8
		public void GetPrefetchedData(HttpResponse response)
		{
			IDictionary<string, SPClientSideComponentManifest> dictionary = this.webPartManifests ?? new Dictionary<string, SPClientSideComponentManifest>();
			IList<SPClientSidePrefetchDataGenerator> prefetchDataGenerators = SPClientSidePrefetchDataGeneratorFactory.GetPrefetchDataGenerators(this.currentListItem, dictionary);
			foreach (SPClientSidePrefetchDataGenerator spclientSidePrefetchDataGenerator in prefetchDataGenerators)
			{
				spclientSidePrefetchDataGenerator.GetPrefetchedData(response);
			}
		}

		// Token: 0x0600AB87 RID: 43911 RVA: 0x0044F260 File Offset: 0x0044D460
		private void LoadApplicationManifest(out SPClientSideApplicationManifest applicationManifest, out SPClientSideComponentQueryResultCollection manifests)
		{
			manifests = this.GetManifests(this.componentIds, SPContext.Current.Web);
			SPClientSideComponentQueryResult spclientSideComponentQueryResult;
			if (!manifests.TryGetValue(this.appComponentId, out spclientSideComponentQueryResult) || spclientSideComponentQueryResult == null || spclientSideComponentQueryResult.Status != SPClientSideQueryStatus.Success)
			{
				ULS.SendTraceTag(22086030U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format("[RacerClientSidePageGenerator.Render] Can't find application manifest with id '{0}'.", this.appComponentId));
				throw new ClientSideComponentException(ClientSideComponentException.ErrorType.ComponentIdNotFound, this.appComponentId.ToString());
			}
			applicationManifest = spclientSideComponentQueryResult.ManifestObject as SPClientSideApplicationManifest;
		}

		// Token: 0x0600AB88 RID: 43912 RVA: 0x0044F2EC File Offset: 0x0044D4EC
		public void Render(HtmlTextWriter writer)
		{
			bool flag = false;
			SPClientSideApplicationManifest spclientSideApplicationManifest;
			SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection;
			this.LoadApplicationManifest(out spclientSideApplicationManifest, out spclientSideComponentQueryResultCollection);
			if (!this.devCookie.IsEmpty)
			{
				this.htmlGenerator.Render(spclientSideApplicationManifest, spclientSideComponentQueryResultCollection, writer, this.devCookie.NoRedirectOnJSError, this.devCookie.UseDebugScripts, this.devCookie.CurrentCulture, this.devCookie.ModuleLoaderPath, this.devCookie.ListItemSerializationOption, true);
				flag = true;
			}
			else
			{
				this.htmlGenerator.Render(spclientSideApplicationManifest, spclientSideComponentQueryResultCollection, writer, false, false, null, null, null, true);
			}
			SPUserEngagement.WriteLog("SPFxGeneratedAppHtml", new Dictionary<string, object>
			{
				{ "AppId", this.appComponentId },
				{ "DevCookie", flag }
			});
		}

		// Token: 0x0600AB89 RID: 43913 RVA: 0x0044F3A8 File Offset: 0x0044D5A8
		[Obsolete("Use ClientSidePageGenerator.Render(HtmlTextWriter)")]
		public void Render(HttpResponse response)
		{
			using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StreamWriter(response.OutputStream)))
			{
				this.Render(htmlTextWriter);
			}
		}

		// Token: 0x0600AB8A RID: 43914 RVA: 0x0044F3EC File Offset: 0x0044D5EC
		public void RenderScript(HtmlTextWriter writer, bool redirectOnError = false)
		{
			bool flag = false;
			SPClientSideComponentQueryResultCollection manifests = this.GetManifests(this.componentIds, SPContext.Current.Web);
			SPClientSideComponentQueryResult spclientSideComponentQueryResult;
			if (!manifests.TryGetValue(this.appComponentId, out spclientSideComponentQueryResult) || spclientSideComponentQueryResult == null || spclientSideComponentQueryResult.Status != SPClientSideQueryStatus.Success)
			{
				ULS.SendTraceTag(22290655U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format("[RacerClientSidePageGenerator.Render] Can't find application manifest with id '{0}'.", this.appComponentId));
				throw new ClientSideComponentException(ClientSideComponentException.ErrorType.ComponentIdNotFound, this.appComponentId.ToString());
			}
			if (!this.devCookie.IsEmpty)
			{
				bool flag2 = redirectOnError || !this.devCookie.NoRedirectOnJSError;
				this.htmlGenerator.RenderSpfxScripts(spclientSideComponentQueryResult.ManifestObject as SPClientSideApplicationManifest, manifests, writer, !flag2, this.devCookie.UseDebugScripts, this.devCookie.CurrentCulture, this.devCookie.ModuleLoaderPath, this.devCookie.ListItemSerializationOption);
				flag = true;
			}
			else
			{
				this.htmlGenerator.RenderSpfxScripts(spclientSideComponentQueryResult.ManifestObject as SPClientSideApplicationManifest, manifests, writer, !redirectOnError, false, null, null, null);
			}
			SPUserEngagement.WriteLog("SPFxGeneratedAppScript", new Dictionary<string, object>
			{
				{ "AppId", this.appComponentId },
				{ "DevCookie", flag }
			});
		}

		// Token: 0x0600AB8B RID: 43915 RVA: 0x0044F538 File Offset: 0x0044D738
		public void RenderJson()
		{
			if (this.response == null)
			{
				throw new InvalidOperationException();
			}
			SPClientSideApplicationManifest spclientSideApplicationManifest;
			SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection;
			this.LoadApplicationManifest(out spclientSideApplicationManifest, out spclientSideComponentQueryResultCollection);
			SPClientSideJavaScriptGenerator spclientSideJavaScriptGenerator = new SPClientSideJavaScriptGenerator(this.currentList, this.currentListItem, null, null);
			bool flag = !this.devCookie.IsEmpty;
			string text = (flag ? spclientSideJavaScriptGenerator.GeneratePageContextJson(spclientSideApplicationManifest, spclientSideComponentQueryResultCollection, this.devCookie.NoRedirectOnJSError, this.devCookie.CurrentCulture, this.devCookie.ListItemSerializationOption, this.devCookie.UseDebugScripts, null) : spclientSideJavaScriptGenerator.GeneratePageContextJson(spclientSideApplicationManifest, spclientSideComponentQueryResultCollection, false, null, null, false, null));
			this.response.Clear();
			this.response.ContentType = "application/json";
			this.response.Write(text);
			SPUserEngagement.WriteLog("SPFxGeneratedAppJson", new Dictionary<string, object>
			{
				{ "AppId", this.appComponentId },
				{ "DevCookie", flag }
			});
		}

		// Token: 0x0600AB8C RID: 43916 RVA: 0x0044F62D File Offset: 0x0044D82D
		private void ConfigureAllowFraming()
		{
			if (ClientSidePageGenerator.AllowFraming)
			{
				HttpContext.Current.Items[SPRequestModule.AllowFramingFlag] = true;
			}
		}

		// Token: 0x170033FE RID: 13310
		// (get) Token: 0x0600AB8D RID: 43917 RVA: 0x0044F650 File Offset: 0x0044D850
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

		// Token: 0x0600AB8E RID: 43918 RVA: 0x0044F720 File Offset: 0x0044D920
		[Obsolete("Replaced with RenderWithoutDevCookie()")]
		private string GetHtmlDocumentWithoutDevCookie()
		{
			SPClientSideComponentQueryResult clientSideComponentQueryResult = this.componentManifestReader.GetClientSideComponentQueryResult(this.appComponentId, null);
			SPClientSideApplicationManifest spclientSideApplicationManifest = clientSideComponentQueryResult.ManifestObject as SPClientSideApplicationManifest;
			if (spclientSideApplicationManifest == null)
			{
				throw new ClientSideComponentException(ClientSideComponentException.ErrorType.ComponentIdNotFound, this.appComponentId.ToString());
			}
			return this.htmlGenerator.GenerateHtmlMarkup(spclientSideApplicationManifest, false, false, null, null, null);
		}

		// Token: 0x0600AB8F RID: 43919 RVA: 0x0044F778 File Offset: 0x0044D978
		[Obsolete("Replaced with RenderWithDevCookie()")]
		private string GetHtmlDocumentUsingDevCookie()
		{
			string buildId = this.devCookie.BuildId;
			IEnumerable<string> enumerable = this.devCookie.ComponentIds;
			string moduleLoaderPath = this.devCookie.ModuleLoaderPath;
			string listItemSerializationOption = this.devCookie.ListItemSerializationOption;
			bool noRedirectOnJSError = this.devCookie.NoRedirectOnJSError;
			bool useDebugScripts = this.devCookie.UseDebugScripts;
			CultureInfo currentCulture = this.devCookie.CurrentCulture;
			SPClientSideComponentQueryResult clientSideComponentQueryResult = this.componentManifestReader.GetClientSideComponentQueryResult(this.appComponentId, null);
			SPClientSideApplicationManifest localizedApplicationManifest = LocalizedManifestHelper.GetLocalizedApplicationManifest(clientSideComponentQueryResult.ManifestObject as SPClientSideApplicationManifest, currentCulture, useDebugScripts);
			if (localizedApplicationManifest == null)
			{
				throw new ClientSideComponentException(ClientSideComponentException.ErrorType.ComponentIdNotFound, this.appComponentId.ToString());
			}
			return this.htmlGenerator.GenerateHtmlMarkup(localizedApplicationManifest, noRedirectOnJSError, useDebugScripts, currentCulture, moduleLoaderPath, listItemSerializationOption);
		}

		// Token: 0x0600AB90 RID: 43920 RVA: 0x0044F838 File Offset: 0x0044DA38
		private void RenderWithoutDevCookie(HtmlTextWriter writer)
		{
			SPClientSideComponentQueryResult clientSideComponentQueryResult = this.componentManifestReader.GetClientSideComponentQueryResult(this.appComponentId, this.devCookie);
			SPClientSideApplicationManifest spclientSideApplicationManifest = clientSideComponentQueryResult.ManifestObject as SPClientSideApplicationManifest;
			if (spclientSideApplicationManifest == null)
			{
				throw new ClientSideComponentException(ClientSideComponentException.ErrorType.ComponentIdNotFound, this.appComponentId.ToString());
			}
			this.htmlGenerator.Render(spclientSideApplicationManifest, null, writer, false, false, null, null, null, true);
			SPUserEngagement.WriteLog("SPFxRenderedAppHtml", new Dictionary<string, object>(1) { { "AppId", this.appComponentId } });
		}

		// Token: 0x0600AB91 RID: 43921 RVA: 0x0044F93C File Offset: 0x0044DB3C
		private SPClientSideComponentQueryResultCollection GetManifests(IEnumerable<Guid> manifestIds, SPWeb web)
		{
			if (manifestIds == null)
			{
				ULS.SendTraceTag(22086031U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[RacerClientSidePageGenerator.GetManifests] Manifest ids list is null.");
				throw new ArgumentNullException("manifestIds");
			}
			if (web == null)
			{
				ULS.SendTraceTag(22086032U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[RacerClientSidePageGenerator.GetManifests] Web is null.");
				throw new ArgumentNullException("web");
			}
			HashSet<Guid> hashSet = new HashSet<Guid>(manifestIds);
			HashSet<Guid> canvasContentIds = ClientSidePageGenerator.GetComponentIdsFromCanvasContent(this.currentListItem, null);
			hashSet.UnionWith(canvasContentIds);
			if (SPClientSideFrameworkFlights.IsCustomActionsInModernPageEnabled())
			{
				this.GetPageCustomActionIds(hashSet);
			}
			SPClientSideComponentQueryResultCollection clientSideComponentQueryResultCollection = this.componentManifestReader.GetClientSideComponentQueryResultCollection(hashSet.ToArray<Guid>(), web, this.devCookie);
			this.webPartManifests = (from qr in clientSideComponentQueryResultCollection.Items.Where<SPClientSideComponentQueryResult>((SPClientSideComponentQueryResult qr) => canvasContentIds.Contains(qr.IdGuid)).Where<SPClientSideComponentQueryResult>(delegate(SPClientSideComponentQueryResult qr)
				{
					if (qr.Status == SPClientSideQueryStatus.Success)
					{
						return true;
					}
					ULS.SendTraceTag(22304648U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Manifest with ID {0} not returned due to status {1}", new object[] { qr.Id, qr.Status });
					return false;
				})
				select qr.ManifestObject).ToDictionary<SPClientSideComponentManifest, string>((SPClientSideComponentManifest manifest) => manifest.Alias);
			return clientSideComponentQueryResultCollection;
		}

		// Token: 0x0600AB92 RID: 43922 RVA: 0x0044FA70 File Offset: 0x0044DC70
		internal static HashSet<Guid> GetComponentIdsFromLayoutContent(SPListItem listItem, int? top = null)
		{
			if (listItem == null)
			{
				ULS.SendTraceTag(23402114U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[RacerClientSidePageGenerator.GetComponentIdsFromLayoutContent] List item is null.");
				return new HashSet<Guid>();
			}
			if (!listItem.Fields.ContainsField(ClientSidePageGenerator.LayoutContentFieldName))
			{
				ULS.SendTraceTag(23402115U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[RacerClientSidePageGenerator.GetComponentIdsFromLayoutContent] Page does not contains LayoutWebpartsContent field.");
				return new HashSet<Guid>();
			}
			string text = listItem[ClientSidePageGenerator.LayoutContentFieldName] as string;
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(23402116U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[RacerClientSidePageGenerator.GetComponentIdsFromLayoutContent] Page contains empty LayoutWebpartsContent field.");
				return new HashSet<Guid>();
			}
			try
			{
				return ClientSidePageGenerator.GetComponentIdsFromLayoutContentImpl(text, top);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(23402117U, ULSCat.msoulscat_WSS_General, ex, "RacerClientSidePageGenerator.GetComponentIdsFromLayoutContent: Unexpected exception occured", new object[0]);
			}
			return new HashSet<Guid>();
		}

		// Token: 0x0600AB93 RID: 43923 RVA: 0x0044FB40 File Offset: 0x0044DD40
		internal static HashSet<Guid> GetComponentIdsFromCanvasContent(SPListItem listItem, int? top = null)
		{
			HashSet<Guid> hashSet = new HashSet<Guid>();
			if (listItem == null)
			{
				ULS.SendTraceTag(22086033U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[RacerClientSidePageGenerator.GetComponentIdsFromCanvasContent] List item is null.");
				return hashSet;
			}
			foreach (object obj in listItem.Fields)
			{
				SPField spfield = (SPField)obj;
				if (spfield.TypeAsString == ClientSidePageGenerator.AuthoringCanvasContentFieldType)
				{
					using (new SPMonitoredScope("LoadCanvasContentComponents"))
					{
						string text = listItem[spfield.Id] as string;
						int num = 0;
						if (!string.IsNullOrEmpty(text))
						{
							foreach (object obj2 in ClientSidePageGenerator.ComponentIdDivRegex.Matches(text))
							{
								Match match = (Match)obj2;
								if (top != null && ++num > top.Value)
								{
									break;
								}
								Guid guid;
								if (Guid.TryParse(match.Groups[1].Value, out guid))
								{
									hashSet.Add(guid);
								}
								else
								{
									ULS.SendTraceTag(22086034U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "[ClientSidePageGenerator.GetComponentIdsFromCanvasContent] Cannot parse {0} as Guid.", new object[] { match.Groups[1].Value }));
								}
							}
						}
					}
				}
			}
			return hashSet;
		}

		// Token: 0x0600AB94 RID: 43924 RVA: 0x0044FD10 File Offset: 0x0044DF10
		internal static HashSet<Guid> GetDynamicDependeciesFromCanvasContent(SPListItem listItem)
		{
			try
			{
				return ClientSidePageGenerator.GetDynamicDependeciesFromCanvasContentImpl(listItem);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(36570071U, ULSCat.msoulscat_WSS_General, ex, "RacerClientSidePageGenerator.GetDynamicDependeciesFromCanvasContent: Unexpected exception occured", new object[0]);
			}
			return new HashSet<Guid>();
		}

		// Token: 0x0600AB95 RID: 43925 RVA: 0x0044FD6C File Offset: 0x0044DF6C
		internal static HashSet<Guid> GetComponentIdsFromLayoutContentImpl(string layoutContent, int? top = null)
		{
			HashSet<Guid> hashSet = new HashSet<Guid>();
			if (string.IsNullOrWhiteSpace(layoutContent))
			{
				return hashSet;
			}
			HtmlParser htmlParser = new HtmlParser();
			IHtmlDocument htmlDocument = htmlParser.Parse(layoutContent);
			IEnumerable<IElement> enumerable = from m in htmlDocument.QuerySelectorAll("div")
				where m.HasAttribute(ClientSidePageGenerator.ControlDataAttribute)
				select m;
			foreach (IElement element in enumerable)
			{
				string attribute = element.GetAttribute(ClientSidePageGenerator.ControlDataAttribute);
				if (!string.IsNullOrWhiteSpace(attribute))
				{
					JToken jtoken = null;
					try
					{
						jtoken = JToken.Parse(HttpUtility.UrlDecode(attribute));
					}
					catch (Exception)
					{
					}
					if (jtoken != null)
					{
						JToken jtoken2 = jtoken.SelectToken("id");
						if (jtoken2 != null)
						{
							string text = jtoken2.Value<string>();
							Guid guid;
							if (Guid.TryParse(text, out guid))
							{
								hashSet.Add(guid);
								if (top != null && hashSet.Count<Guid>() == top.Value)
								{
									break;
								}
							}
							else
							{
								ULS.SendTraceTag(23402118U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[RacerClientSidePageGenerator.GetComponentIdsFromLayoutContentImpl] LayoutWebpartsContent component Id {0} could not be parsed as valid Guid.", new object[] { text });
							}
						}
					}
				}
			}
			return hashSet;
		}

		// Token: 0x0600AB96 RID: 43926 RVA: 0x0044FEC8 File Offset: 0x0044E0C8
		private static HashSet<Guid> GetDynamicDependeciesFromCanvasContentImpl(SPListItem listItem)
		{
			HashSet<Guid> hashSet = new HashSet<Guid>();
			if (listItem == null)
			{
				ULS.SendTraceTag(36570072U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[RacerClientSidePageGenerator.GetDynamicDependeciesFromCanvasContentImpl] List item is null.");
				return hashSet;
			}
			using (new SPMonitoredScope("GetDynamicDependeciesFromCanvasContentImpl:GetDynamicDependencyComponents", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter()
			}))
			{
				if (!listItem.Fields.ContainsField(ClientSidePageGenerator.CanvasContentFieldName))
				{
					return hashSet;
				}
				string text = listItem[ClientSidePageGenerator.CanvasContentFieldName] as string;
				if (!string.IsNullOrEmpty(text))
				{
					HtmlParser htmlParser = new HtmlParser();
					IHtmlDocument htmlDocument = null;
					try
					{
						htmlDocument = htmlParser.Parse(text);
					}
					catch (Exception)
					{
						htmlDocument = htmlParser.Parse(HttpUtility.UrlDecode(text));
					}
					IEnumerable<IElement> enumerable = from m in htmlDocument.QuerySelectorAll("div")
						where m.HasAttribute(ClientSidePageGenerator.ComponentDependencyAttributeName)
						select m;
					foreach (IElement element in enumerable)
					{
						string attribute = element.GetAttribute(ClientSidePageGenerator.ComponentDependencyAttributeName);
						if (!string.IsNullOrWhiteSpace(attribute))
						{
							Guid guid;
							if (Guid.TryParse(attribute, out guid))
							{
								hashSet.Add(guid);
							}
							else
							{
								ULS.SendTraceTag(36570073U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "[ClientSidePageGenerator.GetDynamicDependeciesFromCanvasContentImpl] Cannot parse {0} as Guid.", new object[] { attribute }));
							}
						}
					}
				}
			}
			return hashSet;
		}

		// Token: 0x0600AB97 RID: 43927 RVA: 0x00450084 File Offset: 0x0044E284
		private void RenderWithDevCookie(HtmlTextWriter writer)
		{
			string buildId = this.devCookie.BuildId;
			IEnumerable<string> enumerable = this.devCookie.ComponentIds;
			string moduleLoaderPath = this.devCookie.ModuleLoaderPath;
			string listItemSerializationOption = this.devCookie.ListItemSerializationOption;
			bool noRedirectOnJSError = this.devCookie.NoRedirectOnJSError;
			bool useDebugScripts = this.devCookie.UseDebugScripts;
			CultureInfo currentCulture = this.devCookie.CurrentCulture;
			SPClientSideComponentQueryResult clientSideComponentQueryResult = this.componentManifestReader.GetClientSideComponentQueryResult(this.appComponentId, this.devCookie);
			SPClientSideApplicationManifest localizedApplicationManifest = LocalizedManifestHelper.GetLocalizedApplicationManifest(clientSideComponentQueryResult.ManifestObject as SPClientSideApplicationManifest, currentCulture, useDebugScripts);
			if (localizedApplicationManifest == null)
			{
				throw new ClientSideComponentException(ClientSideComponentException.ErrorType.ComponentIdNotFound, this.appComponentId.ToString());
			}
			this.htmlGenerator.Render(localizedApplicationManifest, null, writer, noRedirectOnJSError, useDebugScripts, currentCulture, moduleLoaderPath, listItemSerializationOption, false);
		}

		// Token: 0x0600AB98 RID: 43928 RVA: 0x0045014C File Offset: 0x0044E34C
		private void populateCurrentListItem()
		{
			if (this.currentListItem == null && SPContext.Current.ListItem != null && this.currentList != null)
			{
				if (!SPContext.CurrentItemRenderedFromCurrentMetainfo)
				{
					this.currentListItem = SPContext.Current.ListItem;
				}
				if (this.currentListItem == null)
				{
					this.currentListItem = this.currentList.GetItemById(SPContext.Current.ItemId);
				}
			}
		}

		// Token: 0x0600AB99 RID: 43929 RVA: 0x004501B0 File Offset: 0x0044E3B0
		private void initializeContext()
		{
			if (SPContext.Current.List != null)
			{
				this.currentList = SPContext.Current.List;
			}
			if (SPContext.Current.ListItem != null)
			{
				this.populateCurrentListItem();
				if (this.appComponentId == Guid.Empty)
				{
					if (this.currentList.Fields.ContainsFieldWithStaticName(ClientSidePageGenerator.ClientAppIdFieldName))
					{
						object obj = this.currentListItem[ClientSidePageGenerator.ClientAppIdFieldName];
						if (obj != null)
						{
							if (!Guid.TryParse(obj.ToString(), out this.appComponentId))
							{
								if (string.IsNullOrEmpty(obj.ToString()))
								{
									ULS.SendTraceTag(24912709U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Loading a modern page, AppId field exists, but value is empty.");
								}
								else
								{
									ULS.SendTraceTag(24912710U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Loading a modern page, AppId field exists, but value{0} is invalid.", new object[] { obj.ToString() });
								}
							}
						}
						else
						{
							ULS.SendTraceTag(24912711U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Loading a modern page, AppId field exists, but value is null.");
						}
					}
					else
					{
						ULS.SendTraceTag(24912712U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Loading a modern page, but the list {0} item {1} doesn't contain the AppId field.", new object[]
						{
							this.currentList.ID,
							this.currentListItem.ID
						});
					}
				}
			}
			if (this.appComponentId == Guid.Empty && this.currentList != null)
			{
				SPFolder rootFolder = this.currentList.RootFolder;
				string text = (string)rootFolder.Properties[ClientSidePageGenerator.ClientAppIdFieldName];
				if (!string.IsNullOrEmpty(text))
				{
					Guid.TryParse(text, out this.appComponentId);
				}
			}
			if (this.appComponentId == Guid.Empty)
			{
				ULS.SendTraceTag(24912713U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Loading a modern page, but there is no App Component ID present.");
				throw new ClientSideComponentException(ClientSideComponentException.ErrorType.NoComponentId);
			}
		}

		// Token: 0x0600AB9A RID: 43930 RVA: 0x00450378 File Offset: 0x0044E578
		private void GetPageCustomActionIds(HashSet<Guid> ids)
		{
			List<SPClientSideCustomActionElement> pageCustomActions = SPClientSideCustomActions.GetPageCustomActions();
			if (pageCustomActions != null)
			{
				foreach (SPClientSideCustomActionElement spclientSideCustomActionElement in pageCustomActions)
				{
					if (!ids.Contains(spclientSideCustomActionElement.ClientSideComponentId))
					{
						ids.Add(spclientSideCustomActionElement.ClientSideComponentId);
					}
				}
			}
		}

		// Token: 0x0400624D RID: 25165
		private static readonly string ClientAppIdFieldName = "ClientSideApplicationId";

		// Token: 0x0400624E RID: 25166
		private static readonly string LayoutContentFieldName = "LayoutWebpartsContent";

		// Token: 0x0400624F RID: 25167
		private static readonly string CanvasContentFieldName = "CanvasContent1";

		// Token: 0x04006250 RID: 25168
		private static readonly string ComponentDependencyAttributeName = "data-sp-component-dependency";

		// Token: 0x04006251 RID: 25169
		private static readonly string ControlDataAttribute = "data-sp-controldata";

		// Token: 0x04006252 RID: 25170
		private static readonly string AuthoringCanvasContentFieldType = "HTML";

		// Token: 0x04006253 RID: 25171
		private static readonly Regex ComponentIdDivRegex = new Regex("<div\\s+data-sp-componentid[^>]*>\\s*([^<]*)\\s*<\\/div>", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x04006254 RID: 25172
		private HttpResponse response;

		// Token: 0x04006255 RID: 25173
		private IClientSideDevCookie devCookie;

		// Token: 0x04006256 RID: 25174
		private SPClientSideComponentManifestReader componentManifestReader;

		// Token: 0x04006257 RID: 25175
		private SPList currentList;

		// Token: 0x04006258 RID: 25176
		private SPListItem currentListItem;

		// Token: 0x04006259 RID: 25177
		private SPClientSideHtmlGenerator htmlGenerator;

		// Token: 0x0400625A RID: 25178
		private Guid appComponentId = Guid.Empty;

		// Token: 0x0400625B RID: 25179
		private HashSet<Guid> componentIds;

		// Token: 0x0400625C RID: 25180
		private IDictionary<string, SPClientSideComponentManifest> webPartManifests;
	}
}
