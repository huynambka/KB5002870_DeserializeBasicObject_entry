using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls.SharePointJsApiUtils.Timeline;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002317 RID: 8983
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class TimelineControl : WebControl
	{
		// Token: 0x060160BA RID: 90298 RVA: 0x0086CE16 File Offset: 0x0086B016
		public TimelineControl()
		{
			this.EnableViewState = false;
			this._pinnacleRequiredFile = "SP.UI.Timeline.js";
			this._pinnacleRequiredType = "SP.UI.Timeline";
			this._timelineControlType = "SP.UI.Timeline.TimelineControl";
		}

		// Token: 0x1700692D RID: 26925
		// (get) Token: 0x060160BB RID: 90299 RVA: 0x0086CE46 File Offset: 0x0086B046
		public static string DefaultFormatting
		{
			get
			{
				return "\r\n<TLViewData>\r\n  <fltSet>\r\n    <ft id=\"{00000000-0000-0000-0000-000000000000}\" uid=\"4294967295\" uidSrc=\"1\" onTL=\"0\" fmt=\"1\" \r\n        x=\"0\" \r\n        y=\"4294967282\" \r\n        h=\"20\" \r\n        top=\"1\" /> \r\n  </fltSet>\r\n  <fmtSet>\r\n    <fmt id=\"0\" type=\"0\" clr=\"FFEE2222\" thm=\"0001\" t1=\"0\" t2=\"1\" /> \r\n    <fmt id=\"1\" type=\"1\" clr=\"FFEE2222\" thm=\"0001\" t1=\"2\" t2=\"3\" /> \r\n    <fmt id=\"2\" type=\"2\" clr=\"FFEE2222\" thm=\"0001\" t1=\"4\" t2=\"5\" /> \r\n    <fmt id=\"3\" type=\"3\" clr=\"FFEE2222\" thm=\"0001\" t1=\"6\" t2=\"7\" />\r\n  </fmtSet>\r\n  <mlSet>\r\n    <m id=\"{00000000-0000-0000-0000-000000000000}\" uid=\"4294967295\" \r\n        uidSrc=\"1\" onTL=\"0\" fmt=\"2\"\r\n        x=\"0\" \r\n        y=\"35\" \r\n        top=\"0\" /> \r\n  </mlSet>\r\n  <options dateFormat=\"255\" \r\n           minMode=\"0\" \r\n           numTextLines=\"1\" \r\n           panZoomT=\"9\" \r\n           ProjSummFmt=\"3\" \r\n           round=\"1\"\r\n           showDates=\"1\" \r\n           showOverlaps=\"1\" \r\n           showPanZoom=\"0\"\r\n           showProjSummDates=\"0\" \r\n           showToday=\"1\"\r\n           showTS=\"1\" \r\n           timelineWidth=\"-1\"\r\n           timescaleT=\"8\" \r\n           todayT=\"10\" \r\n           zoom2Screen=\"1\"/> \r\n  <tskSet>\r\n    <t id=\"{00000000-0000-0000-0000-000000000000}\" uid=\"4294967295\" \r\n    uidSrc=\"1\" onTL=\"0\" fmt=\"0\" ch=\"4294967295\" /> \r\n  </tskSet>\r\n  <txtSet>\r\n    <style id=\"0\" shared=\"0\" type=\"0\" \r\n        clr=\"FFEE2222\"\r\n        thm=\"0001\" \r\n        sz=\"8\" \r\n        font=\"Segoe UI\" \r\n        bold=\"0\" \r\n        ital=\"0\" \r\n        und=\"0\" \r\n        strk=\"0\" /> \r\n    <style id=\"1\" shared=\"0\" type=\"1\" \r\n        clr=\"FFEE2222\"\r\n        thm=\"0001\" \r\n        sz=\"8\" \r\n        font=\"Segoe UI\" \r\n        bold=\"0\" \r\n        ital=\"0\" \r\n        und=\"0\" \r\n        strk=\"0\" /> \r\n    <style id=\"2\" shared=\"0\" type=\"2\" clr=\"FF999999\" thm=\"0001\" sz=\"8\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" /> \r\n    <style id=\"3\" shared=\"0\" type=\"3\" clr=\"FFB3B3B3\" thm=\"0001\" sz=\"8\" font=\"Segoe UI Light\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"4\" shared=\"0\" type=\"4\" clr=\"FF525051\" thm=\"0001\" sz=\"10\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" /> \r\n    <style id=\"5\" shared=\"0\" type=\"5\" clr=\"FFB3B3B3\" thm=\"0001\" sz=\"8\" font=\"Segoe UI Light\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"6\" shared=\"0\" type=\"6\" clr=\"FF999999\" thm=\"0001\" sz=\"9\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" /> \r\n    <style id=\"7\" shared=\"0\" type=\"7\" clr=\"FF999999\" thm=\"0001\" sz=\"8\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"8\" shared=\"0\" type=\"8\" clr=\"FF999999\" thm=\"0001\" sz=\"8\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"9\" shared=\"0\" type=\"9\" clr=\"FFFFA614\" thm=\"0001\" sz=\"8\" font=\"Segoe UI Semibold\" bold=\"1\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"10\" shared=\"0\" type=\"10\" clr=\"FFFFA72B\" thm=\"0001\" sz=\"10\" font=\"Segoe UI Semibold\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n  </txtSet>\r\n</TLViewData>\r\n";
			}
		}

		// Token: 0x1700692E RID: 26926
		// (get) Token: 0x060160BC RID: 90300 RVA: 0x0086CE50 File Offset: 0x0086B050
		private bool ShouldShowTimeline
		{
			get
			{
				if (HttpContext.Current != null)
				{
					string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "HideAllTimelines");
					if (string.IsNullOrEmpty(value))
					{
						return true;
					}
					if (string.Equals("true", value, StringComparison.Ordinal))
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x060160BD RID: 90301 RVA: 0x0086CE94 File Offset: 0x0086B094
		private void RegisterScript(string ScriptToRegister)
		{
			ScriptLink.RegisterScriptAfterUI(this, this.Page, ScriptToRegister, false);
		}

		// Token: 0x060160BE RID: 90302 RVA: 0x0086CEA4 File Offset: 0x0086B0A4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (!this.ShouldShowTimeline)
			{
				return;
			}
			CssRegistration.Register(this, "Timeline.css", true, null);
			this.RegisterScript(this.PinnacleRequiredFile);
			ScriptLink.RegisterOnDemand(this, this.Page, "SP.UI.Rte.js", false);
			ScriptLink.RegisterOnDemand(this, this.Page, "SP.js", false);
		}

		// Token: 0x060160BF RID: 90303 RVA: 0x0086CEF8 File Offset: 0x0086B0F8
		protected override void OnPreRender(EventArgs e)
		{
			JsApiManager.RegisterJsApiScript(this.Page, this.Context);
			JsApiManager.RegisterApiOfType(ClientApi.Timeline, this.Page);
			base.OnPreRender(e);
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ProjectServer_MultiTimelineBars))
			{
				SPRibbon current = SPRibbon.GetCurrent(this.Page);
				if (current != null)
				{
					current.TrimById("Ribbon.Timeline.CurrentSel.MoveUpTimelineBar");
					current.TrimById("Ribbon.Timeline.CurrentSel.MoveDownTimelineBar");
					current.TrimById("Ribbon.Timeline.TimelineBar");
				}
			}
		}

		// Token: 0x060160C0 RID: 90304 RVA: 0x0086CF74 File Offset: 0x0086B174
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			if (this.ShouldShowTimeline && !string.IsNullOrEmpty(this._startupScript))
			{
				SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), "TimelinePageComponentStartupScript" + this.ClientID, this._startupScript);
			}
		}

		// Token: 0x060160C1 RID: 90305 RVA: 0x0086CFC4 File Offset: 0x0086B1C4
		public void AddRequiredJsFile(string fileName, string topLevelObject)
		{
			this.RequiredJSFiles.Add(fileName);
			this.RequiredJSTopLevelObjects.Add(topLevelObject);
		}

		// Token: 0x1700692F RID: 26927
		// (get) Token: 0x060160C2 RID: 90306 RVA: 0x0086CFDE File Offset: 0x0086B1DE
		private List<string> RequiredJSFiles
		{
			get
			{
				if (this._requiredJsFiles == null)
				{
					this._requiredJsFiles = new List<string>();
				}
				return this._requiredJsFiles;
			}
		}

		// Token: 0x17006930 RID: 26928
		// (get) Token: 0x060160C3 RID: 90307 RVA: 0x0086CFF9 File Offset: 0x0086B1F9
		private List<string> RequiredJSTopLevelObjects
		{
			get
			{
				if (this._requiredjsTopLevelObjects == null)
				{
					this._requiredjsTopLevelObjects = new List<string>();
				}
				return this._requiredjsTopLevelObjects;
			}
		}

		// Token: 0x17006931 RID: 26929
		// (get) Token: 0x060160C4 RID: 90308 RVA: 0x0086D014 File Offset: 0x0086B214
		// (set) Token: 0x060160C5 RID: 90309 RVA: 0x0086D01C File Offset: 0x0086B21C
		public string PinnacleRequiredFile
		{
			get
			{
				return this._pinnacleRequiredFile;
			}
			set
			{
				this._pinnacleRequiredFile = value;
			}
		}

		// Token: 0x17006932 RID: 26930
		// (get) Token: 0x060160C6 RID: 90310 RVA: 0x0086D025 File Offset: 0x0086B225
		// (set) Token: 0x060160C7 RID: 90311 RVA: 0x0086D02D File Offset: 0x0086B22D
		public string PinnacleRequiredType
		{
			get
			{
				return this._pinnacleRequiredType;
			}
			set
			{
				this._pinnacleRequiredType = value;
			}
		}

		// Token: 0x17006933 RID: 26931
		// (get) Token: 0x060160C8 RID: 90312 RVA: 0x0086D036 File Offset: 0x0086B236
		// (set) Token: 0x060160C9 RID: 90313 RVA: 0x0086D05C File Offset: 0x0086B25C
		public string DataSourceVariableName
		{
			get
			{
				if (string.IsNullOrEmpty(this._dataSourceVariableName))
				{
					return "tlds_" + this.ClientID;
				}
				return this._dataSourceVariableName;
			}
			set
			{
				this._dataSourceVariableName = value;
			}
		}

		// Token: 0x17006934 RID: 26932
		// (get) Token: 0x060160CA RID: 90314 RVA: 0x0086D065 File Offset: 0x0086B265
		public string TimelineVariableName
		{
			get
			{
				return "tl_" + this.ClientID;
			}
		}

		// Token: 0x17006935 RID: 26933
		// (get) Token: 0x060160CB RID: 90315 RVA: 0x0086D077 File Offset: 0x0086B277
		// (set) Token: 0x060160CC RID: 90316 RVA: 0x0086D07F File Offset: 0x0086B27F
		public string TimelineControlType
		{
			get
			{
				return this._timelineControlType;
			}
			set
			{
				this._timelineControlType = value;
			}
		}

		// Token: 0x17006936 RID: 26934
		// (get) Token: 0x060160CD RID: 90317 RVA: 0x0086D088 File Offset: 0x0086B288
		public string StartupScript
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "var {0} = new {1}();\r\n{0}.SetMinHeight({5});\r\n{0}.Init('{2}', {3});\r\n{4}\r\n{0}.Render();", new object[]
				{
					this.TimelineVariableName,
					this.TimelineControlType,
					this.ClientID,
					this.DataSourceVariableName,
					string.IsNullOrEmpty(this.PostInitJavaScript) ? string.Empty : this.PostInitJavaScript,
					this.MinHeight
				});
			}
		}

		// Token: 0x17006937 RID: 26935
		// (get) Token: 0x060160CE RID: 90318 RVA: 0x0086D0FB File Offset: 0x0086B2FB
		// (set) Token: 0x060160CF RID: 90319 RVA: 0x0086D103 File Offset: 0x0086B303
		public string PostInitJavaScript { get; set; }

		// Token: 0x17006938 RID: 26936
		// (get) Token: 0x060160D0 RID: 90320 RVA: 0x0086D10C File Offset: 0x0086B30C
		// (set) Token: 0x060160D1 RID: 90321 RVA: 0x0086D114 File Offset: 0x0086B314
		public int MinHeight { get; set; }

		// Token: 0x060160D2 RID: 90322 RVA: 0x0086D11D File Offset: 0x0086B31D
		public void AddScriptBlockToPage(string datasourceStartupScript)
		{
			if (!this.ShouldShowTimeline)
			{
				return;
			}
			if (!string.IsNullOrEmpty(datasourceStartupScript))
			{
				this._startupScript = this.BuildLoadJSForTimeline(datasourceStartupScript);
			}
		}

		// Token: 0x060160D3 RID: 90323 RVA: 0x0086D13D File Offset: 0x0086B33D
		public void SetExternalListItems(IEnumerable<SPListItem> externalListItems, SPFolder folder)
		{
			this._externalListItems = externalListItems;
			this._folder = folder;
		}

		// Token: 0x17006939 RID: 26937
		// (get) Token: 0x060160D4 RID: 90324 RVA: 0x0086D14D File Offset: 0x0086B34D
		public IEnumerable<SPListItem> TimelineItems
		{
			get
			{
				return this._timelineListItems;
			}
		}

		// Token: 0x060160D5 RID: 90325 RVA: 0x0086D158 File Offset: 0x0086B358
		private static SPList GetList(string listId)
		{
			if (string.IsNullOrEmpty(listId) || SPContext.Current == null || SPContext.Current.Web == null)
			{
				return null;
			}
			return SPContext.Current.Web.Lists.GetById(new Guid(listId));
		}

		// Token: 0x060160D6 RID: 90326 RVA: 0x0086D19E File Offset: 0x0086B39E
		private SPFolder GetFolder(SPList list)
		{
			if (this._folder == null || this._folder.ParentList.ID != list.ID)
			{
				this._folder = list.RootFolder;
			}
			return this._folder;
		}

		// Token: 0x060160D7 RID: 90327 RVA: 0x0086D1D7 File Offset: 0x0086B3D7
		private static string PropertyNameFromViewName(string viewName)
		{
			return "Timeline_" + viewName;
		}

		// Token: 0x060160D8 RID: 90328 RVA: 0x0086D1E4 File Offset: 0x0086B3E4
		private static HashSet<string> GetTLIdsAndTLHeight(string formattingXML, ref int initialHeight)
		{
			HashSet<string> hashSet = new HashSet<string>();
			if (!string.IsNullOrEmpty(formattingXML))
			{
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(formattingXML));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.Name == "options")
					{
						string attribute = xmlTextReader.GetAttribute("timelineHeight");
						int num = 0;
						if (!string.IsNullOrEmpty(attribute) && int.TryParse(attribute, out num) && num > initialHeight)
						{
							initialHeight = num;
						}
					}
					else if (xmlTextReader.Name == "t" || xmlTextReader.Name == "ft" || xmlTextReader.Name == "m")
					{
						string attribute2 = xmlTextReader.GetAttribute("uid");
						string attribute3 = xmlTextReader.GetAttribute("onTL");
						if (!string.IsNullOrEmpty(attribute2) && attribute2 != "0")
						{
							bool flag = !string.IsNullOrEmpty(attribute3) && attribute3 == "1";
							if (flag && !hashSet.Contains(attribute2))
							{
								hashSet.Add(attribute2);
							}
						}
					}
				}
			}
			return hashSet;
		}

		// Token: 0x1700693A RID: 26938
		// (get) Token: 0x060160D9 RID: 90329 RVA: 0x0086D306 File Offset: 0x0086B506
		public IEnumerable<string> QueryFields
		{
			get
			{
				return TimelineControl._queryFields;
			}
		}

		// Token: 0x060160DA RID: 90330 RVA: 0x0086D364 File Offset: 0x0086B564
		private void QueryForIds(SPList list, HashSet<string> ids)
		{
			this._timelineListItems = new List<SPListItem>();
			if (ids.Count > 0)
			{
				if (this._externalListItems != null)
				{
					using (HashSet<string>.Enumerator enumerator = ids.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							TimelineControl.<>c__DisplayClass2 CS$<>8__locals1 = new TimelineControl.<>c__DisplayClass2();
							CS$<>8__locals1.itemId = enumerator.Current;
							int parsedId;
							SPListItem splistItem = this._externalListItems.FirstOrDefault<SPListItem>((SPListItem item) => int.TryParse(CS$<>8__locals1.itemId, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedId) && item.ID == parsedId);
							if (splistItem != null)
							{
								this._timelineListItems.Add(splistItem);
							}
						}
						return;
					}
				}
				string text = string.Empty;
				foreach (string text2 in TimelineControl._queryFields)
				{
					text = text + "<FieldRef Name=\"" + text2 + "\"/>";
				}
				while (ids.Count != 0)
				{
					HashSet<string> idsToQuery = new HashSet<string>();
					foreach (string text3 in ids)
					{
						idsToQuery.Add(text3);
						if (idsToQuery.Count == 500)
						{
							break;
						}
					}
					ids.RemoveWhere((string item) => idsToQuery.Contains(item));
					string text4 = string.Empty;
					foreach (string text5 in idsToQuery)
					{
						text4 = text4 + "<Value Type=\"Number\">" + text5 + "</Value>";
					}
					SPQuery spquery = new SPQuery();
					spquery.ViewXml = string.Concat(new string[] { "\r\n                            <View>\r\n                                <ViewFields>", text, "\r\n                                </ViewFields>\r\n                                <Query>\r\n                                 <Where>\r\n                                       <In>\r\n                                          <FieldRef Name=\"ID\"/>\r\n                                          <Values>", text4, "\r\n                                            </Values>\r\n                                     </In>\r\n                                    </Where>\r\n                                </Query>\r\n                            </View>" });
					this._timelineListItems.AddRange(list.GetItems(spquery).OfType<SPListItem>());
				}
			}
		}

		// Token: 0x060160DB RID: 90331 RVA: 0x0086D590 File Offset: 0x0086B790
		private static bool TLDataLightVerificationAndCanonicalization(ref string candidateTLData)
		{
			if (string.IsNullOrEmpty(candidateTLData))
			{
				return false;
			}
			if (candidateTLData.IndexOf(TimelineControl.TLFirstNode, StringComparison.Ordinal) != 0)
			{
				ULS.SendTraceTag(2430878U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Apparently not a timeline view [{0}]", new object[] { candidateTLData });
				return false;
			}
			int num = candidateTLData.LastIndexOf(">", StringComparison.Ordinal);
			if (num >= 0)
			{
				candidateTLData = candidateTLData.Substring(0, num + 1);
			}
			return true;
		}

		// Token: 0x060160DC RID: 90332 RVA: 0x0086D5FC File Offset: 0x0086B7FC
		private string QueryAndJSONifyResult(string formattingXML, SPList list, ref int initialHeight)
		{
			HashSet<string> hashSet;
			try
			{
				if (TimelineControl.TLDataLightVerificationAndCanonicalization(ref formattingXML))
				{
					hashSet = TimelineControl.GetTLIdsAndTLHeight(formattingXML, ref initialHeight);
				}
				else
				{
					hashSet = new HashSet<string>();
					formattingXML = null;
				}
			}
			catch (XmlException)
			{
				ULS.SendTraceTag(2430879U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "QueryAndJSONifyResult: Timeline format is not a valid xml. Content = '{0}'", new object[] { formattingXML });
				hashSet = new HashSet<string>();
				formattingXML = null;
			}
			this.QueryForIds(list, hashSet);
			List<Dictionary<string, string>> list2 = new List<Dictionary<string, string>>();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary["Formatting"] = formattingXML;
			dictionary["ListRO"] = ((!list.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems | SPBasePermissions.ManageLists)) ? "1" : "0");
			dictionary["ItemsRO"] = ((!list.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems)) ? "1" : "0");
			list2.Add(dictionary);
			if (this._timelineListItems.Count > 0)
			{
				foreach (SPListItem splistItem in this._timelineListItems)
				{
					dictionary = new Dictionary<string, string>();
					foreach (string text in TimelineControl._queryFields)
					{
						if (splistItem.Fields.ContainsField(text) && splistItem[text] != null)
						{
							if (splistItem.Fields.GetField(text).Type == SPFieldType.DateTime)
							{
								dictionary[text] = ((DateTime)splistItem[text]).ToString("u", CultureInfo.InvariantCulture);
							}
							else
							{
								dictionary[text] = splistItem[text].ToString();
							}
						}
					}
					list2.Add(dictionary);
				}
			}
			return Serializer.Shared.SerializeToJson(list2);
		}

		// Token: 0x060160DD RID: 90333 RVA: 0x0086D7E4 File Offset: 0x0086B9E4
		internal string FetchTimelineData(SPList targetList, string viewName, ref int initialHeight)
		{
			if (targetList == null)
			{
				return string.Empty;
			}
			SPFolder folder = this.GetFolder(targetList);
			if (string.IsNullOrEmpty(viewName) || viewName == "null")
			{
				viewName = (string)folder.Properties["TimelineDefaultView"];
				if (string.IsNullOrEmpty(viewName))
				{
					viewName = WebPartPageResource.GetString("Timeline_List_DefaultViewName");
				}
			}
			string text = TimelineControl.PropertyNameFromViewName(viewName);
			if (!folder.Properties.Keys.OfType<string>().Contains(text))
			{
				string text2 = folder.Properties.Keys.OfType<string>().FirstOrDefault<string>((string propertyName) => propertyName.StartsWith("Timeline_", StringComparison.Ordinal));
				if (!string.IsNullOrEmpty(text2))
				{
					text = text2;
					ULS.SendTraceTag(16876550U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: Cannot Find Default Timeline view for '{0}', Extracting View from first Timeline Instead. First Timeline View: '{1}'", new object[] { viewName, text2 });
				}
				else
				{
					ULS.SendTraceTag(16876551U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "TimelineViewName: Could not find any Timeline property in the targetFolder starting with '{0}'", new object[] { "Timeline_" });
				}
			}
			string text3 = (string)folder.Properties[text];
			return this.QueryAndJSONifyResult(text3, targetList, ref initialHeight);
		}

		// Token: 0x060160DE RID: 90334 RVA: 0x0086D914 File Offset: 0x0086BB14
		public string GenerateStandardListDatasource(string listId, string viewName, ref int initialHeight)
		{
			SPList list = TimelineControl.GetList(listId);
			return this.GenerateStandardListDatasource(list, viewName, ref initialHeight);
		}

		// Token: 0x060160DF RID: 90335 RVA: 0x0086D934 File Offset: 0x0086BB34
		public string GenerateStandardListDatasource(SPList targetList, string viewName, ref int initialHeight)
		{
			string text = ((targetList == null) ? string.Empty : this.FetchTimelineData(targetList, viewName, ref initialHeight));
			return this.GenerateListDataSource(targetList.ID.ToString(), viewName, null, text);
		}

		// Token: 0x060160E0 RID: 90336 RVA: 0x0086D974 File Offset: 0x0086BB74
		internal string GenerateListDataSource(string listId, string viewName, string webAddress, string initialTimelineData)
		{
			ScriptLink.RegisterOnDemand(this, this.Page, "hierarchytaskslist.js", false);
			ScriptLink.RegisterOnDemand(this, this.Page, "SP.js", false);
			if (webAddress != null && Uri.IsWellFormedUriString(webAddress, UriKind.Relative))
			{
				Uri contextUri = SPAlternateUrl.ContextUri;
				string leftPart = contextUri.GetLeftPart(UriPartial.Authority);
				webAddress = leftPart + webAddress;
			}
			string text = (string.IsNullOrEmpty(viewName) ? "null" : ('"' + viewName + '"'));
			string text2 = (string.IsNullOrEmpty(webAddress) ? "null" : ('"' + webAddress + '"'));
			string text3 = (string.IsNullOrEmpty(initialTimelineData) ? "null" : initialTimelineData);
			return string.Format(CultureInfo.InvariantCulture, "var {0} = new SP.UI.Timeline.ListTimelineDatasource(); {0}.Init(\"{1}\", {2}, {3}, {4});", new object[] { this.DataSourceVariableName, listId, text3, text2, text });
		}

		// Token: 0x060160E1 RID: 90337 RVA: 0x0086DA5C File Offset: 0x0086BC5C
		public static WebPartContextualInfo GetWebPartContextualInfo(global::System.Web.UI.WebControls.WebParts.WebPart webPart)
		{
			WebPartContextualInfo webPartContextualInfo = new WebPartContextualInfo();
			WebPartRibbonContextualGroup webPartRibbonContextualGroup = new WebPartRibbonContextualGroup();
			WebPartRibbonTab webPartRibbonTab = new WebPartRibbonTab();
			webPartRibbonContextualGroup.Id = "Ribbon.ContextualTabs.Timeline";
			webPartRibbonContextualGroup.Command = "cxtTL";
			webPartRibbonContextualGroup.VisibilityContext = "WSSGeneral";
			webPartRibbonTab.Id = "Ribbon.Timeline";
			webPartRibbonTab.VisibilityContext = "WSSGeneral";
			webPartContextualInfo.ContextualGroups.Add(webPartRibbonContextualGroup);
			webPartContextualInfo.Tabs.Add(webPartRibbonTab);
			webPartContextualInfo.ConvertableToNormalTab = true;
			webPartContextualInfo.PageComponentId = SPRibbon.GetWebPartPageComponentId(webPart);
			return webPartContextualInfo;
		}

		// Token: 0x060160E2 RID: 90338 RVA: 0x0086DAE0 File Offset: 0x0086BCE0
		internal string BuildLoadJSForTimeline(string datasourceStartupScript)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "ExecuteOrDelayUntilScriptLoaded(\r\n    function()\r\n    {{\r\n        {0}\r\n        {1}\r\n        var ctxRibbon = SP.UI.Timeline.TimelinePageComponent.initialize({2}, \"{3}\");\r\n    }}\r\n    , \"{4}\");\r\nSP.SOD.executeFunc(\"{4}\", \"{5}\", null);", new object[] { datasourceStartupScript, this.StartupScript, this.TimelineVariableName, this.ClientID, this.PinnacleRequiredFile, this.PinnacleRequiredType });
			return this.BuildLoadJS(text);
		}

		// Token: 0x060160E3 RID: 90339 RVA: 0x0086DB40 File Offset: 0x0086BD40
		internal string BuildLoadJS(string innerMostContent)
		{
			if (this.RequiredJSFiles.Count != this.RequiredJSTopLevelObjects.Count)
			{
				throw new InvalidOperationException();
			}
			string text = "\r\nExecuteOrDelayUntilScriptLoaded(\r\n    function()\r\n        {{\r\n            {0}\r\n        }},\r\n    \"{1}\");\r\nSP.SOD.executeFunc(\"{1}\", \"{2}\", null);\r\n";
			string text2 = innerMostContent;
			for (int i = this.RequiredJSFiles.Count - 1; i >= 0; i--)
			{
				string text3 = this.RequiredJSFiles[i];
				string text4 = this.RequiredJSTopLevelObjects[i];
				text2 = string.Format(CultureInfo.InvariantCulture, text, new object[] { text2, text3, text4 });
			}
			return text2;
		}

		// Token: 0x060160E4 RID: 90340 RVA: 0x0086DBD0 File Offset: 0x0086BDD0
		internal static string GetTimelineViewName(SPList list)
		{
			if (list == null)
			{
				ULS.SendTraceTag(2364379U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: List is null");
				return null;
			}
			SPFolder rootFolder = list.RootFolder;
			if (rootFolder == null || !rootFolder.Exists)
			{
				ULS.SendTraceTag(2364380U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: Root folder not found");
				return null;
			}
			string text = (string)rootFolder.GetProperty(SPTimelineWebPart.PropertyNameForSelectedView);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(2364381U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: name of selected view is empty");
				string text2 = (string)rootFolder.GetProperty("TimelineDefaultView");
				if (string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(2364382U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: name of default view is empty");
					text2 = WebPartPageResource.GetString("Timeline_List_DefaultViewName");
				}
				else
				{
					ULS.SendTraceTag(2364383U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: Found default view name'{0}'", new object[] { text2 });
				}
				return text2;
			}
			ULS.SendTraceTag(2364384U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: Found selected view name '{0}'", new object[] { text });
			return text;
		}

		// Token: 0x060160E5 RID: 90341 RVA: 0x0086DCD8 File Offset: 0x0086BED8
		internal static void SaveTimelineViewName(SPList list, string value)
		{
			if (list != null)
			{
				if (HttpContext.Current.Request.HttpMethod.ToUpperInvariant() == "POST" && list.ParentWeb.DoesUserHavePermissions(SPBasePermissions.UpdatePersonalWebParts))
				{
					SPFolder rootFolder = list.RootFolder;
					if (rootFolder != null && rootFolder.Exists)
					{
						ULS.SendTraceTag(2364385U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: Updating selected view name to '{0}'", new object[] { value });
						rootFolder.SetProperty(SPTimelineWebPart.PropertyNameForSelectedView, value);
						rootFolder.Update();
						return;
					}
					ULS.SendTraceTag(2364386U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: Root folder not found");
					return;
				}
			}
			else
			{
				ULS.SendTraceTag(2364387U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "TimelineViewName: List is null");
			}
		}

		// Token: 0x0400E20B RID: 57867
		private const string TimelineViewNamePrefix = "Timeline_";

		// Token: 0x0400E20C RID: 57868
		private const int MaxQueryCountAllowed = 500;

		// Token: 0x0400E20D RID: 57869
		private const string _startUpScriptName = "TimelinePageComponentStartupScript";

		// Token: 0x0400E20E RID: 57870
		private List<string> _requiredJsFiles;

		// Token: 0x0400E20F RID: 57871
		private List<string> _requiredjsTopLevelObjects;

		// Token: 0x0400E210 RID: 57872
		private string _pinnacleRequiredFile;

		// Token: 0x0400E211 RID: 57873
		private string _pinnacleRequiredType;

		// Token: 0x0400E212 RID: 57874
		private string _startupScript;

		// Token: 0x0400E213 RID: 57875
		private string _dataSourceVariableName;

		// Token: 0x0400E214 RID: 57876
		private string _timelineControlType;

		// Token: 0x0400E215 RID: 57877
		private IEnumerable<SPListItem> _externalListItems;

		// Token: 0x0400E216 RID: 57878
		private List<SPListItem> _timelineListItems;

		// Token: 0x0400E217 RID: 57879
		private SPFolder _folder;

		// Token: 0x0400E218 RID: 57880
		private static readonly string[] _queryFields = new string[] { "ID", "GUID", "Title", "StartDate", "DueDate", "ContentTypeId" };

		// Token: 0x0400E219 RID: 57881
		private static string TLFirstNode = "<TLViewData";
	}
}
