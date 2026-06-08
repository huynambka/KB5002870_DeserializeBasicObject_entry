using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.ApplicationPages.HierarchyTasks;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls.SharePointJsApiUtils.SPGantt;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023CA RID: 9162
	internal class GanttV4 : Control, IGantt
	{
		// Token: 0x17006BE6 RID: 27622
		// (get) Token: 0x0601683A RID: 92218 RVA: 0x0089C976 File Offset: 0x0089AB76
		// (set) Token: 0x0601683B RID: 92219 RVA: 0x0089C97E File Offset: 0x0089AB7E
		public SPListItemCollection DataSourceItemCollection { private get; set; }

		// Token: 0x17006BE7 RID: 27623
		// (get) Token: 0x0601683C RID: 92220 RVA: 0x0089C987 File Offset: 0x0089AB87
		// (set) Token: 0x0601683D RID: 92221 RVA: 0x0089C98F File Offset: 0x0089AB8F
		public DataTable DataSource { get; set; }

		// Token: 0x17006BE8 RID: 27624
		// (get) Token: 0x0601683E RID: 92222 RVA: 0x0089C998 File Offset: 0x0089AB98
		public SPList DataSourceList
		{
			get
			{
				return this.m_list;
			}
		}

		// Token: 0x17006BE9 RID: 27625
		// (get) Token: 0x0601683F RID: 92223 RVA: 0x0089C9A0 File Offset: 0x0089ABA0
		public bool RequiresData
		{
			get
			{
				return !this._supportsHierarchy;
			}
		}

		// Token: 0x06016840 RID: 92224 RVA: 0x0089C9AC File Offset: 0x0089ABAC
		public GanttV4(string ID, SPList dataSourceList, SPView dataSourceView, GanttIntrinsicFields fields)
		{
			base.ID = ID;
			try
			{
				this._spContext = SPContext.GetContext(this.Context);
				this.m_list = dataSourceList;
				this.m_view = dataSourceView;
				this._web = SPControl.GetContextWeb(this.Context);
				this._ganttFields = fields;
				this._hierarchyFields = HierarchyIntrinsicFields.GetIntrinsicFieldsFromView(this.m_view);
				this._supportsHierarchy = SPUtility.ContextCompatibilityLevel >= 15 && !string.IsNullOrEmpty(this._hierarchyFields.ParentID) && !string.IsNullOrEmpty(this._hierarchyFields.Order);
				if (dataSourceList == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "GanttNoList", new object[0]));
				}
				if (!this.ValidateMinimumGanttColumns(dataSourceList))
				{
					throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "GanttMissingFields", new object[0]));
				}
				if (SPUtility.ContextCompatibilityLevel >= 15)
				{
					this._viewSelectorCtl = new Panel();
					this.Controls.Add(this._viewSelectorCtl);
					this._viewPivotCtl = new CSRViewSelectorMenuPivotControl
					{
						List = this.m_list
					};
					if (this._viewPivotCtl.RenderContext.List != this.m_list)
					{
						this._spContext.ForceUpdateViews = true;
					}
					this.Controls.Add(this._viewPivotCtl);
				}
				this.m_grid = new JSGrid();
				this.m_grid.ID = "ListViewWebPartJSGrid";
				this.m_grid.IncludeGanttJavaScript = true;
				this.Controls.Add(this.m_grid);
				this._initGen = new SPGridInitGenerator(this.m_list, this.m_view, this._web)
				{
					HierarchyFields = (this._supportsHierarchy ? this._hierarchyFields : null)
				};
				this.Controls.Add(this._initGen.Control);
			}
			catch (SPException ex)
			{
				this.SetErrorState(ex.Message);
			}
		}

		// Token: 0x06016841 RID: 92225 RVA: 0x0089CBAC File Offset: 0x0089ADAC
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.m_list != null && this.m_view != null && this.CouldSupportTimeline)
			{
				this.m_timelineView = TimelineControl.GetTimelineViewName(this.m_list);
				if (this.m_view.ViewSupportsTimeline)
				{
					int num = 0;
					TimelineControl timelineControl = new TimelineControl();
					this.Controls.AddAt(0, timelineControl);
					timelineControl.AddScriptBlockToPage(timelineControl.GenerateStandardListDatasource(this.m_list.ID.ToString(null, CultureInfo.InvariantCulture), this.m_timelineView, ref num));
				}
			}
		}

		// Token: 0x06016842 RID: 92226 RVA: 0x0089CC38 File Offset: 0x0089AE38
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			try
			{
				if (!this._inErrorState)
				{
					SPGridSerializerGenerator spgridSerializerGenerator = new SPGridSerializerGenerator(this.m_list, this.m_view, this._web);
					if (!this._supportsHierarchy)
					{
						if (this.DataSourceItemCollection == null)
						{
							this.DataSourceItemCollection = this.m_list.GetItems(this.m_view);
						}
						spgridSerializerGenerator.DataSourceItemCollection = this.DataSourceItemCollection;
						spgridSerializerGenerator.DataSource = this.DataSource;
						this._initGen.FilterLink = this.DataSourceItemCollection.FilterLink;
					}
					spgridSerializerGenerator.EnableGanttPane(this._ganttFields);
					string text = ((this.WebPart != null) ? this.WebPart.Qualifier : null);
					if (this.WebPart != null)
					{
						this.RenderClientContextScript(this._web, this.m_list, this.m_view, this.WebPart);
						if (!this._supportsHierarchy)
						{
							string text2 = spgridSerializerGenerator.BuildPagingString(text);
							if (!string.IsNullOrEmpty(text2))
							{
								HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
								this.Controls.Add(htmlGenericControl);
								htmlGenericControl.InnerHtml = text2;
							}
						}
					}
					this._initGen.AdditionalInitProperties = this.GetAdditionalInitProperties();
					this.m_grid.JsInitObject = this._initGen.GetInitObject(text);
					this.m_grid.JSControllerClassName = "SP.GanttControl";
					if (SPUtility.ContextCompatibilityLevel >= 15)
					{
						this.m_grid.JSFileToDelayFor = "SPGantt.js";
					}
					if (text != null)
					{
						this.m_grid.JSControllerInstanceName = this._initGen.GetInstanceName(text);
					}
					this.m_grid.GridDataSerializer = (this._supportsHierarchy ? null : spgridSerializerGenerator.CreateGridSerializer());
					JsApiManager.RegisterJsApiScript(this.Page, this.Context);
					JsApiManager.RegisterApiOfType(ClientApi.SPGantt, this.Page);
					this.RegisterScript("JSGrid.js", false);
					this.RegisterScript("SPGantt.js", false);
					this.RegisterScript("datepicker.js", false);
					this.RegisterScript("SP.js", false);
					this.RegisterScript("SP.Runtime.js", false);
					this.RegisterScript("core.js", SPUtility.ContextCompatibilityLevel < 15);
					if (this._viewSelectorCtl != null)
					{
						this.RegisterScript("clienttemplates.js", false);
					}
					this.m_grid.Height = ((this.WebPart != null && string.IsNullOrEmpty(this.WebPart.Height)) ? Unit.Pixel(500) : Unit.Percentage(100.0));
					if (!this._supportsHierarchy)
					{
						SPRibbon current = SPRibbon.GetCurrent(this.Page);
						if (current != null)
						{
							current.TrimHierarchyControls();
						}
					}
				}
			}
			catch (SPException ex)
			{
				this.SetErrorState(ex.Message);
			}
		}

		// Token: 0x06016843 RID: 92227 RVA: 0x0089CEDC File Offset: 0x0089B0DC
		private void RegisterScript(string fileName, bool localizable)
		{
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				ScriptLink.RegisterOnDemand(this.Page, fileName, localizable);
				return;
			}
			ScriptLink.RegisterScriptAfterUI(this.Page, fileName, localizable);
		}

		// Token: 0x06016844 RID: 92228 RVA: 0x0089CF04 File Offset: 0x0089B104
		private IEnumerable<KeyValuePair<string, object>> GetAdditionalInitProperties()
		{
			IEnumerable<KeyValuePair<string, object>> enumerable = new Dictionary<string, object>
			{
				{
					"startColumnName",
					this._ganttFields.StartDate
				},
				{
					"finishColumnName",
					this._ganttFields.EndDate
				},
				{
					"pctCompleteColumnName",
					this._ganttFields.PercentComplete
				},
				{ "selectedTimelineView", this.m_timelineView },
				{ "showAddColumn", true }
			};
			if (this._supportsHierarchy)
			{
				enumerable = enumerable.Concat<KeyValuePair<string, object>>(new Dictionary<string, object> { 
				{
					"hierarchyTasksDataServiceUrl",
					HierarchyTasksService.GetServiceUrlFromWeb(this._web)
				} });
			}
			else
			{
				enumerable = enumerable.Concat<KeyValuePair<string, object>>(new Dictionary<string, object>
				{
					{
						"folderContentTypeId",
						this._spContext.ViewContext.FolderContentTypeId.ToString()
					},
					{
						"viewRootFolder",
						this._spContext.ViewContext.RootFolder
					}
				});
			}
			if (this._viewSelectorCtl != null)
			{
				enumerable = enumerable.Concat<KeyValuePair<string, object>>(new Dictionary<string, object>
				{
					{
						"viewSelectorId",
						this._viewSelectorCtl.ClientID
					},
					{
						"viewTitle",
						this.m_view.Title
					},
					{
						"ViewSelectorPivotMenuOptions",
						new JavaScriptSerializer().Serialize(this._viewPivotCtl.ViewPivotOptions)
					}
				});
			}
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				string text;
				try
				{
					text = this.m_list.EditFormUrl;
				}
				catch (NullReferenceException)
				{
					text = this.m_list.RootFolder.ToString() + "/EditForm.aspx";
				}
				enumerable = enumerable.Concat<KeyValuePair<string, object>>(new Dictionary<string, object> { { "editFormUrl", text } });
			}
			return enumerable;
		}

		// Token: 0x17006BEA RID: 27626
		// (get) Token: 0x06016845 RID: 92229 RVA: 0x0089D0D0 File Offset: 0x0089B2D0
		private bool CouldSupportTimeline
		{
			get
			{
				return this.m_list != null && this.m_list.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy;
			}
		}

		// Token: 0x06016846 RID: 92230 RVA: 0x0089D0F0 File Offset: 0x0089B2F0
		private void SetErrorState(string errorMessage)
		{
			if (!this._inErrorState)
			{
				this.Controls.Clear();
				HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
				htmlGenericControl.Attributes.Add("class", "ms-descriptiontext");
				htmlGenericControl.Style.Add("padding", "5px");
				htmlGenericControl.InnerText = errorMessage;
				this.Controls.Add(htmlGenericControl);
				this._inErrorState = true;
			}
		}

		// Token: 0x06016847 RID: 92231 RVA: 0x0089D160 File Offset: 0x0089B360
		internal void RenderClientContextScript(SPWeb web, SPList list, SPView view, WebPart webPart)
		{
			string qualifier = webPart.Qualifier;
			string text = list.ID.ToString("B").ToUpperInvariant();
			string text2 = view.ID.ToString("B").ToUpperInvariant();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("var ctx=new ContextInfo();");
			stringBuilder.AppendFormat("ctx.listBaseType='{0}';", list.BaseType);
			stringBuilder.AppendFormat("ctx.listTemplate='{0}';", list.BaseTemplate);
			stringBuilder.AppendFormat("ctx.listName='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(text));
			stringBuilder.AppendFormat("ctx.view='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(text2));
			stringBuilder.AppendFormat("ctx.listUrlDir='{0}';", SPEncode.UrlEncodeAsUrl(web.ServerRelativeUrl.TrimEnd(new char[] { '/' }) + "/" + SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.Path)));
			stringBuilder.AppendFormat("ctx.HttpPath='{0}';", SPHttpUtility.UrlPathEncodeEx(web.Url + "/_vti_bin/owssvr.dll?CS=65001", true));
			stringBuilder.AppendFormat("ctx.HttpRoot='{0}';", SPHttpUtility.UrlPathEncodeEx(web.Url, true));
			stringBuilder.AppendFormat("ctx.imagesPath='/" + SPUtility.ContextLayoutsFolder + "/images/';", new object[0]);
			stringBuilder.AppendFormat("ctx.PortalUrl='{0}';", SPHttpUtility.UrlPathEncodeEx(web.PortalUrl, true));
			stringBuilder.AppendFormat("ctx.SendToLocationName='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(list.SendToLocationName));
			stringBuilder.AppendFormat("ctx.SendToLocationUrl='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(list.SendToLocationName));
			stringBuilder.AppendFormat("ctx.RecycleBinEnabled='{0}';", web.Site.WebApplication.RecycleBinEnabled ? "1" : "0");
			string text3;
			OfficialFile.GetOfficialFileNames(web.Site.WebApplication, out text3);
			stringBuilder.AppendFormat("ctx.OfficialFileName='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(web.Site.WebApplication.OfficialFileName));
			stringBuilder.AppendFormat("ctx.OfficialFileNames='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(text3));
			stringBuilder.AppendFormat("ctx.WriteSecurity='{0}';", list.WriteSecurity.ToString(CultureInfo.InvariantCulture));
			stringBuilder.AppendFormat("ctx.SiteTitle='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(web.Title));
			stringBuilder.AppendFormat("ctx.ListTitle='{0}';", SPHttpUtility.EcmaScriptStringLiteralEncode(list.Title));
			stringBuilder.Append("if (ctx.PortalUrl=='') {{ ctx.PortalUrl=null; }}");
			string listItemDisplayFormPrefix = SPUtility.GetListItemDisplayFormPrefix(web);
			string text4 = "&RootFolder=" + list.RootFolder;
			string text5 = listItemDisplayFormPrefix + "4&ListId=" + text;
			string text6 = listItemDisplayFormPrefix + "6&ListId=" + text;
			string text7 = listItemDisplayFormPrefix + "8&ListId=" + text + text4;
			stringBuilder.AppendFormat("ctx.displayFormUrl='{0}';", SPHttpUtility.UrlPathEncodeEx(text5, true));
			stringBuilder.AppendFormat("ctx.editFormUrl='{0}';", SPHttpUtility.UrlPathEncodeEx(text6, true));
			stringBuilder.AppendFormat("ctx.newFormUrl='{0}';", SPHttpUtility.UrlPathEncodeEx(text7, true));
			stringBuilder.Append("ctx.isWebEditorPreview=0;");
			if (view.IsXslView)
			{
				stringBuilder.Append("ctx.isXslView=true;");
			}
			stringBuilder.AppendFormat("ctx.ctxId='{0}';", qualifier);
			stringBuilder.AppendFormat("if (g_ViewIdToViewCounterMap['{0}']==null) {{ g_ViewIdToViewCounterMap['{0}']='{1}'; }};", text2, qualifier);
			if (web.CurrentUser != null)
			{
				stringBuilder.AppendFormat("ctx.CurrentUserId={0};", web.CurrentUser.ID);
			}
			if (list.EnableModeration)
			{
				stringBuilder.Append("ctx.isModerated=true;");
			}
			if (list.ForceCheckout)
			{
				stringBuilder.Append("ctx.isForceCheckout=true;");
			}
			if (list.EnableMinorVersions)
			{
				stringBuilder.Append("ctx.EnableMinorVersions=true;");
			}
			if (list.EnableVersioning)
			{
				stringBuilder.Append("ctx.verEnabled=1;");
			}
			if ((view.Flags & 4096U) != 0U)
			{
				stringBuilder.Append("ctx.recursiveView=true;");
			}
			if (list.WorkflowsAssociated)
			{
				stringBuilder.Append("ctx.WorkflowsAssociated=true;");
			}
			if (list.HasExternalDataSource)
			{
				stringBuilder.Append("ctx.ExternalDataList=true;");
			}
			if (list.ContentTypesEnabled)
			{
				stringBuilder.Append("ctx.ContentTypesEnabled=true;");
			}
			stringBuilder.AppendFormat("ctx{0}=g_ctxDict['ctx{0}']=ctx;", qualifier);
			if (SPContext.GetContext(this.Context).Web.UIVersion >= 15)
			{
				stringBuilder.Append("SP.SOD.executeFunc(\"SPGantt.js\", \"undefined\", null);");
			}
			SPPageContentManager.RegisterStartupScript(webPart, typeof(GanttV4), "ContextInfo" + qualifier, stringBuilder.ToString());
		}

		// Token: 0x17006BEB RID: 27627
		// (get) Token: 0x06016848 RID: 92232 RVA: 0x0089D59C File Offset: 0x0089B79C
		private WebPart WebPart
		{
			get
			{
				return (WebPart)SPUtility.GetParentControl(this, Type.GetType("Microsoft.SharePoint.WebPartPages.ListViewWebPart"));
			}
		}

		// Token: 0x06016849 RID: 92233 RVA: 0x0089D5B4 File Offset: 0x0089B7B4
		protected virtual bool ValidateMinimumGanttColumns(SPList list)
		{
			if (list.Fields.GetField(this._ganttFields.StartDate, false) == null || !list.Fields.GetField(this._ganttFields.StartDate).IsDateTimeField || list.Fields.GetField(this._ganttFields.EndDate, false) == null || !list.Fields.GetField(this._ganttFields.EndDate).IsDateTimeField || list.Fields.GetField(this._ganttFields.Title, false) == null || list.Fields.GetField(this._ganttFields.Title).Type != SPFieldType.Text)
			{
				return false;
			}
			if (!string.IsNullOrEmpty(this._ganttFields.PercentComplete) && (list.Fields.GetField(this._ganttFields.PercentComplete, false) == null || (list.Fields.GetField(this._ganttFields.PercentComplete).Type != SPFieldType.Number && list.Fields.GetField(this._ganttFields.PercentComplete).Type != SPFieldType.Integer)))
			{
				return false;
			}
			if (!string.IsNullOrEmpty(this._ganttFields.Predecessors))
			{
				SPFieldLookup spfieldLookup = list.Fields.GetField(this._ganttFields.Predecessors, false) as SPFieldLookup;
				Guid guid;
				if (spfieldLookup == null || !spfieldLookup.AllowMultipleValues || !SPUtility.TryParseGuid(spfieldLookup.LookupList, out guid) || guid != list.ID)
				{
					return false;
				}
			}
			if (this._supportsHierarchy)
			{
				if (!string.IsNullOrEmpty(this._hierarchyFields.ParentID))
				{
					SPFieldLookup spfieldLookup2 = list.Fields.GetField(this._hierarchyFields.ParentID, false) as SPFieldLookup;
					Guid guid2;
					if (spfieldLookup2 == null || spfieldLookup2.AllowMultipleValues || !SPUtility.TryParseGuid(spfieldLookup2.LookupList, out guid2) || guid2 != list.ID)
					{
						return false;
					}
				}
				if (!string.IsNullOrEmpty(this._hierarchyFields.Order) && (list.Fields.GetField(this._hierarchyFields.Order, false) == null || list.Fields.GetField(this._hierarchyFields.Order).Type != SPFieldType.Number))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0601684A RID: 92234 RVA: 0x0089D7E0 File Offset: 0x0089B9E0
		private string GetPredecessorsColumnName()
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<ViewData>" + this.m_view.ViewData + "</ViewData>"));
			string text = null;
			while (xmlTextReader.Read())
			{
				if (string.Compare(xmlTextReader.LocalName, "FieldRef", StringComparison.OrdinalIgnoreCase) == 0)
				{
					string attribute = xmlTextReader.GetAttribute("Type");
					if (!string.IsNullOrEmpty(attribute) && string.Compare(attribute, "GanttPredecessors", StringComparison.OrdinalIgnoreCase) == 0)
					{
						text = xmlTextReader.GetAttribute("Name");
					}
				}
			}
			return text;
		}

		// Token: 0x0400E654 RID: 58964
		private JSGrid m_grid;

		// Token: 0x0400E655 RID: 58965
		private string m_timelineView;

		// Token: 0x0400E656 RID: 58966
		private Panel _viewSelectorCtl;

		// Token: 0x0400E657 RID: 58967
		private CSRViewSelectorMenuPivotControl _viewPivotCtl;

		// Token: 0x0400E658 RID: 58968
		private GanttIntrinsicFields _ganttFields;

		// Token: 0x0400E659 RID: 58969
		private HierarchyIntrinsicFields _hierarchyFields;

		// Token: 0x0400E65A RID: 58970
		private SPList m_list;

		// Token: 0x0400E65B RID: 58971
		private SPView m_view;

		// Token: 0x0400E65C RID: 58972
		private SPWeb _web;

		// Token: 0x0400E65D RID: 58973
		private SPContext _spContext;

		// Token: 0x0400E65E RID: 58974
		private bool _inErrorState;

		// Token: 0x0400E65F RID: 58975
		private bool _supportsHierarchy;

		// Token: 0x0400E660 RID: 58976
		private SPGridInitGenerator _initGen;
	}
}
