using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E6F RID: 11887
	[SupportsAttributeMarkup(false)]
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ListView")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ListViewWebPart : WebPart, IDesignTimeHtmlProvider, ICallbackEventHandler, IListWebPart, IWebPartPageComponentProvider
	{
		// Token: 0x0601CBD5 RID: 117717 RVA: 0x009CD8A7 File Offset: 0x009CBAA7
		private void EnsureListControlName()
		{
			this.listControlName = "STSListControl" + base.Qualifier;
		}

		// Token: 0x0601CBD6 RID: 117718 RVA: 0x009CD8C0 File Offset: 0x009CBAC0
		private void EnsureWeb()
		{
			if (this.web != null)
			{
				return;
			}
			this.web = base.Web;
			if (this.web == null)
			{
				this.web = SPControl.GetContextWeb(this.Context);
			}
			if (this.web == null)
			{
				return;
			}
			this.listWeb = this.web.Url;
		}

		// Token: 0x1700951A RID: 38170
		// (get) Token: 0x0601CBD7 RID: 117719 RVA: 0x009CD915 File Offset: 0x009CBB15
		// (set) Token: 0x0601CBD8 RID: 117720 RVA: 0x009CD923 File Offset: 0x009CBB23
		internal SPList List
		{
			get
			{
				this.EnsureList();
				return this.list;
			}
			set
			{
				this.list = value;
			}
		}

		// Token: 0x1700951B RID: 38171
		// (get) Token: 0x0601CBD9 RID: 117721 RVA: 0x009CD92C File Offset: 0x009CBB2C
		internal SPView View
		{
			get
			{
				this.EnsureListAndView(true);
				return this.view;
			}
		}

		// Token: 0x1700951C RID: 38172
		// (get) Token: 0x0601CBDA RID: 117722 RVA: 0x009CD93C File Offset: 0x009CBB3C
		private bool AmOnListViewPage
		{
			get
			{
				if (this._amOnListViewPage == null)
				{
					this._amOnListViewPage = new bool?(base.WebPartZone != null && base.WebPartZone.ID == "Main");
				}
				return this._amOnListViewPage.Value;
			}
		}

		// Token: 0x1700951D RID: 38173
		// (get) Token: 0x0601CBDB RID: 117723 RVA: 0x009CD98C File Offset: 0x009CBB8C
		private bool AmOnFormPage
		{
			get
			{
				if (this._amOnFormPage == null)
				{
					SPContext spcontext = SPContext.Current;
					if (spcontext.FormContext != null && spcontext.FormContext.FormMode != SPControlMode.Invalid)
					{
						this._amOnFormPage = new bool?(true);
					}
					else
					{
						this._amOnFormPage = new bool?(false);
					}
				}
				return this._amOnFormPage.Value;
			}
		}

		// Token: 0x0601CBDC RID: 117724 RVA: 0x009CD9E8 File Offset: 0x009CBBE8
		private void EnsureList()
		{
			this.EnsureWeb();
			if (this.list != null)
			{
				return;
			}
			if (this.web == null || string.IsNullOrEmpty(this.ListName))
			{
				return;
			}
			if (this.m_listMissingException != null)
			{
				return;
			}
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					this.list = this.web.Lists.ItemByInternalName(this.WebId, this.ListName);
				}
				catch (UnauthorizedAccessException)
				{
				}
				catch (ArgumentException)
				{
					try
					{
						SPListCollection splistCollection = new SPListCollection(this.web);
						this.list = splistCollection.ItemByInternalName(this.ListName);
					}
					catch (UnauthorizedAccessException)
					{
					}
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode != -2130575322)
					{
						throw;
					}
					this.m_listMissingException = ex;
				}
			}
		}

		// Token: 0x0601CBDD RID: 117725 RVA: 0x009CDAE0 File Offset: 0x009CBCE0
		internal void InvalidateView()
		{
			this.m_toolbar = null;
			this.ViewGuid = string.Empty;
		}

		// Token: 0x0601CBDE RID: 117726 RVA: 0x009CDAF4 File Offset: 0x009CBCF4
		private void EnsureListAndView(bool requireFullBlownViewSchema)
		{
			if ((this.view != null && !this.view.IsListView) || (this.view != null && (this.bFullBlownView || !requireFullBlownViewSchema)))
			{
				return;
			}
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					this.EnsureList();
					if (string.IsNullOrEmpty(this.ViewGuid))
					{
						if (this.HtmlSchemaXmlNoFetch != null)
						{
							this.SetViewFromSchemaXml(this.HtmlSchemaXmlNoFetch);
						}
					}
					else if (this.list != null)
					{
						this.list.FullBlownView = requireFullBlownViewSchema;
						this.view = this.list.LightweightViews[new Guid(this.ViewGuid)];
						if (this.view == null)
						{
							this.view = this.list.GetView(this.ViewGuid);
						}
						this.bFullBlownView = requireFullBlownViewSchema;
					}
				}
				catch (UnauthorizedAccessException)
				{
					this.ViewType = ViewType.Html;
				}
			}
		}

		// Token: 0x0601CBDF RID: 117727 RVA: 0x009CDBE8 File Offset: 0x009CBDE8
		private static void PrepareContentTypeFilter(SPList list, Hashtable[] excludedTransformers)
		{
			int num = 0;
			try
			{
				foreach (object obj in list.ContentTypes)
				{
					SPContentType spcontentType = (SPContentType)obj;
					SPContentType parent = spcontentType.Parent;
					string text = parent.XmlDocuments["http://schemas.microsoft.com/sharepoint/v3/contenttype/transformers"];
					if (!string.IsNullOrEmpty(text))
					{
						XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						if (xmlTextReader.Read() && string.Compare(xmlTextReader.LocalName, "ExcludedTransformers", true, CultureInfo.InvariantCulture) == 0)
						{
							while (xmlTextReader.Read())
							{
								if (string.Compare(xmlTextReader.LocalName, "Transformer", true, CultureInfo.InvariantCulture) == 0)
								{
									string attribute = xmlTextReader.GetAttribute("Guid");
									if (!string.IsNullOrEmpty(attribute))
									{
										try
										{
											Guid guid = new Guid(attribute);
											excludedTransformers[num].Add(guid, spcontentType.Id.ToString());
										}
										catch (FormatException)
										{
										}
									}
								}
							}
						}
					}
					num++;
				}
			}
			catch (XmlException)
			{
			}
		}

		// Token: 0x0601CBE0 RID: 117728 RVA: 0x009CDD5C File Offset: 0x009CBF5C
		private static string GetExcludedContentTypes(Guid tid, Hashtable[] excludedTransformers)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (excludedTransformers != null)
			{
				foreach (Hashtable hashtable in excludedTransformers)
				{
					if (hashtable != null && hashtable.ContainsKey(tid))
					{
						stringBuilder.Append('|');
						stringBuilder.Append(hashtable[tid]);
					}
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('|');
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601CBE1 RID: 117729 RVA: 0x009CDDCC File Offset: 0x009CBFCC
		internal static string GenerateDocConvScriptBlock(SPWeb web, SPList list)
		{
			if (web == null || list == null || !web.Site.WebApplication.DocumentConversionsEnabled)
			{
				return string.Empty;
			}
			ArrayList arrayList = web.Site.WebApplication.DocumentConverters.SortedList(true);
			int count = arrayList.Count;
			if (count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("function DocTransInfo() {");
				stringBuilder.Append("this.Name = null;");
				stringBuilder.Append("this.Id = null;");
				stringBuilder.Append("this.ConvertFrom = null;");
				stringBuilder.Append("this.TransformUIPage = null;");
				stringBuilder.Append("this.ExcludedContentTypes = null;");
				stringBuilder.Append("}");
				stringBuilder.Append("var rgDocTransformers = new Array(" + SPHttpUtility.NoEncode(count) + ");");
				Hashtable[] array = new Hashtable[list.ContentTypes.Count];
				ListViewWebPart.PrepareContentTypeFilter(list, array);
				for (int i = 0; i < count; i++)
				{
					SPDocumentConverter spdocumentConverter = arrayList[i] as SPDocumentConverter;
					spdocumentConverter.LanguageCulture = web.LanguageCulture;
					stringBuilder.Append("rgDocTransformers[" + SPHttpUtility.NoEncode(i) + "] = new DocTransInfo();");
					stringBuilder.Append(string.Concat(new string[]
					{
						"rgDocTransformers[",
						SPHttpUtility.NoEncode(i),
						"].Name = \"",
						SPHttpUtility.EcmaScriptStringLiteralEncode(spdocumentConverter.DisplayName),
						"\";"
					}));
					stringBuilder.Append(string.Concat(new string[]
					{
						"rgDocTransformers[",
						SPHttpUtility.NoEncode(i),
						"].Id = \"",
						SPHttpUtility.EcmaScriptStringLiteralEncode(spdocumentConverter.ConverterId.ToString()),
						"\";"
					}));
					stringBuilder.Append(string.Concat(new string[]
					{
						"rgDocTransformers[",
						SPHttpUtility.NoEncode(i),
						"].ConvertFrom = \"",
						SPHttpUtility.EcmaScriptStringLiteralEncode(spdocumentConverter.ConvertFrom),
						"\";"
					}));
					stringBuilder.Append(string.Concat(new string[]
					{
						"rgDocTransformers[",
						SPHttpUtility.NoEncode(i),
						"].TransformUIPage = \"",
						SPHttpUtility.EcmaScriptStringLiteralEncode(spdocumentConverter.ConverterUIPage),
						"\";"
					}));
					stringBuilder.Append(string.Concat(new string[]
					{
						"rgDocTransformers[",
						SPHttpUtility.NoEncode(i),
						"].ExcludedContentTypes = \"",
						SPHttpUtility.EcmaScriptStringLiteralEncode(ListViewWebPart.GetExcludedContentTypes(spdocumentConverter.ConverterId, array)),
						"\";"
					}));
				}
				return stringBuilder.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0601CBE2 RID: 117730 RVA: 0x009CE0BC File Offset: 0x009CC2BC
		private bool FRegisterScriptBlock()
		{
			this.EnsureList();
			this.EnsureWeb();
			return this.list != null && this.web != null && this.list.BaseType == SPBaseType.DocumentLibrary && this.web.Site.WebApplication.DocumentConversionsEnabled;
		}

		// Token: 0x0601CBE3 RID: 117731 RVA: 0x009CE10C File Offset: 0x009CC30C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			SPContext spcontext = null;
			if (!string.IsNullOrEmpty(this.ViewGuid) && !string.IsNullOrEmpty(this.ListName))
			{
				try
				{
					spcontext = SPContext.GetContext(this.Context, new Guid(this.ViewGuid), new Guid(this.ListName), this.ViewListWeb);
				}
				catch (Exception)
				{
				}
			}
			if (spcontext == null)
			{
				spcontext = SPContext.Current;
			}
			spcontext.ViewContext.ViewState = this.ViewState;
		}

		// Token: 0x0601CBE4 RID: 117732 RVA: 0x009CE194 File Offset: 0x009CC394
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && !this.Page.IsCallback)
			{
				string callbackEventReference = this.Page.ClientScript.GetCallbackEventReference(this, "globalArg_" + this.ID, "ExpGroupReceiveData", "globalContext_" + this.ID, "ExpGroupOnError", true);
				string text = string.Concat(new string[]
				{
					"\r\nvar globalArg_",
					this.ID,
					";\r\nvar globalContext_",
					this.ID,
					";\r\nfunction ExpGroupCallServer",
					this.ID,
					"(arg, context)\r\n{\r\n    globalArg_",
					this.ID,
					" = \"GroupString=\" + arg + \"&ConnectionFilterString=",
					SPHttpUtility.UrlKeyValueEncode(this.ConnectionFilterString),
					"\";\r\n    globalContext_",
					this.ID,
					" = context;\r\n    setTimeout(\"",
					callbackEventReference,
					"\", 0);\r\n}"
				});
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ListViewWebPart), "ExpGroupCallServer" + this.ID, text);
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ListViewWebPart), "ExpGroupOnError", this.GetScriptForOnError());
				this.InitGroupByStatePreservation();
			}
			if (this.NeedBackwardsCompatJscriptForView())
			{
				ScriptLink.Register(this, this.Page, "bform.js", SPUtility.IsCompatibilityLevel15Up);
			}
			if (!this.viewTypeDetermined)
			{
				this.DetermineViewType();
			}
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			if (current != null && this.ViewType != ViewType.Gantt)
			{
				current.TrimById("Ribbon.List.GanttView");
			}
			if (current != null && this.ViewType == ViewType.Gantt)
			{
				current.TrimById("Ribbon.List.Datasheet");
			}
			switch (this.ViewType)
			{
			case ViewType.Html:
				if (this.List != null && this.List.BaseTemplate == SPListTemplateType.SolutionCatalog && current != null)
				{
					current.MakeTabAvailable("Ribbon.Library");
					current.MakeTabAvailable("Ribbon.Solution");
					if (string.IsNullOrEmpty(current.ActiveTabId))
					{
						current.Minimized = false;
						current.InitialTabId = "Ribbon.Solution";
					}
					if (base.Web.UIVersion > 4)
					{
						current.TrimById("Ribbon.Library.Settings.LibraryPermissions");
					}
				}
				ScriptLink.RegisterOnDemand(this.Page, "SP.js", false);
				ScriptLink.RegisterOnDemand(this, this.Page, "inplview", "inplview.js", false);
				break;
			case ViewType.Calendar:
				if (this.calendarControl != null)
				{
					this.calendarControl.ChromeWidth = base.Width;
					this.calendarControl.ChromeHeight = base.Height;
				}
				break;
			case ViewType.Gantt:
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					ScriptLink.RegisterOnDemand(this.Page, "clientforms.js", false);
					ScriptLink.RegisterOnDemand(this.Page, "clienttemplates.js", false);
					ScriptLink.RegisterOnDemand(this.Page, "clientpeoplepicker.js", false);
					ScriptLink.RegisterOnDemand(this.Page, "autofill.js", false);
				}
				break;
			}
			if (this.FRegisterScriptBlock() && !SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(ListViewWebPart), ListViewWebPart.strDocConvScriptBlockName))
			{
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ListViewWebPart), ListViewWebPart.strDocConvScriptBlockName, ListViewWebPart.GenerateDocConvScriptBlock(this.web, this.list));
			}
			if (this.needData)
			{
				this.EnsureData(0);
			}
			if (base.PageComponent != null && current != null)
			{
				current.MakeListViewTabsAvailable(this.List);
			}
		}

		// Token: 0x0601CBE5 RID: 117733 RVA: 0x009CE4F0 File Offset: 0x009CC6F0
		private bool NeedBackwardsCompatJscriptForView()
		{
			this.EnsureList();
			return this.list != null && this.list.BaseType == SPBaseType.DiscussionBoard;
		}

		// Token: 0x0601CBE6 RID: 117734 RVA: 0x009CE514 File Offset: 0x009CC714
		internal void SetViewFromSchemaXml(string htmlSchema)
		{
			if (this.list != null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(htmlSchema)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				this.view = new SPView(this.list.Views, xmlDocument);
				this.viewguid = this.view.InternalName;
				this.ViewSchemaXml = null;
				this.view.IsListView = false;
			}
		}

		// Token: 0x0601CBE7 RID: 117735 RVA: 0x009CE5A0 File Offset: 0x009CC7A0
		private void EnsureConnectionInterfaces()
		{
			if (this.interfacesRegistered != 0)
			{
				return;
			}
			ConnectionRunAt connectionRunAt = ConnectionRunAt.Server;
			switch (this.ViewType)
			{
			case ViewType.Grid:
				connectionRunAt = ConnectionRunAt.Client;
				break;
			case ViewType.Chart:
				connectionRunAt = ConnectionRunAt.None;
				return;
			}
			try
			{
				this.EnsureListControlName();
				this.EnsureListAndView(true);
			}
			catch (ArgumentException)
			{
			}
			if (this.list == null || ListViewWebPart.RestrictedTemplateType(this.list))
			{
				return;
			}
			if (this.ViewType == ViewType.Calendar || this.ViewType == ViewType.Gantt)
			{
				return;
			}
			if (this.view == null || string.Compare(this.view.Type, "calendar", true) == 0 || string.Compare(this.view.Type, "gantt", true) == 0 || this.view.RecurrenceRowset)
			{
				return;
			}
			string text = "document." + this.ListControlName + ".object";
			if (this.view != null)
			{
				try
				{
					this.rowProvider = new ListViewRowProviderInterface(this);
					this.interfaces.Add(this.rowProvider);
					base.RegisterInterface(this.rowProvider.InterfaceName, this.rowProvider.InterfaceType, this.rowProvider.MaxConnections, connectionRunAt, this.rowProvider, text, this.rowProvider.MenuName, this.rowProvider.Description, true);
					this.rowProvider.ViewFields = this.view.ViewFields;
					this.rowProvider.List = this.list;
					this.interfacesRegistered++;
					this.listProvider = new ListViewListProviderInterface(this);
					this.interfaces.Add(this.listProvider);
					base.RegisterInterface(this.listProvider.InterfaceName, this.listProvider.InterfaceType, this.listProvider.MaxConnections, connectionRunAt, this.listProvider, text, this.listProvider.MenuName, this.listProvider.Description);
					this.listProvider.ViewFields = this.view.ViewFields;
					this.listProvider.List = this.list;
					this.interfacesRegistered++;
					this.filterConsumer = new ListViewFilterConsumerInterface(this);
					this.interfaces.Add(this.filterConsumer);
					base.RegisterInterface(this.filterConsumer.InterfaceName, this.filterConsumer.InterfaceType, this.filterConsumer.MaxConnections, connectionRunAt, this.filterConsumer, text, this.filterConsumer.MenuName, this.filterConsumer.Description, true);
					this.filterConsumer.ViewFields = this.view.ViewFields;
					this.filterConsumer.List = this.list;
					this.interfacesRegistered++;
				}
				catch (SecurityException)
				{
				}
			}
		}

		// Token: 0x0601CBE8 RID: 117736 RVA: 0x009CE88C File Offset: 0x009CCA8C
		private void DetermineViewType()
		{
			if (this.viewTypeDetermined)
			{
				return;
			}
			if (!base.IsIncluded)
			{
				return;
			}
			this.originalviewType = this.ViewType;
			if (this.AmOnListViewPage && !this.AmOnFormPage)
			{
				this.ChromeType = PartChromeType.None;
			}
			this.amStaticWebPart = base.WebPartZone == null;
			if (this.amStaticWebPart && this.originalviewType == ViewType.Grid && !this.renderingForDesign)
			{
				this.ViewType = ViewType.Html;
				this.originalviewType = this.ViewType;
				if (!SPWebPartManager.GetCurrent().ForWebPartRender)
				{
					this.message = WebPartPageResource.GetString("NoDatasheetOutsideZone");
				}
				else
				{
					this.message = WebPartPageResource.GetString("DatasheetOnWikiPage");
				}
			}
			if (this.Page != null && this.Page.Request != null)
			{
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				string text = SPRequestParameterUtility.TryGetValueCheckType<Guid>(this.Context.Request, "View", SPRequestParameterSource.QueryStringValues);
				string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "ShowInGrid", SPRequestParameterSource.QueryStringValues);
				if (value != null)
				{
					flag2 = value == "False" || value == "false" || value == "FALSE";
					flag4 = value == "Error" || value == "error" || value == "ERROR";
					flag3 = this.ViewType != ViewType.Gantt && (value == "Html" || value == "html" || value == "HTML");
					if (text == this.ViewGuid && this.AmOnListViewPage && !this.amStaticWebPart)
					{
						flag = value == "True" || value == "true" || value == "TRUE";
					}
				}
				SPSecurableObject viewListWeb = this.ViewListWeb;
				if (flag || this.ViewType == ViewType.Grid)
				{
					this.ViewType = ViewType.Grid;
					this.EnsureListAndView(true);
					if (this.list != null)
					{
						bool flag5 = ListViewWebPart.RestrictedTemplateType(this.list);
						if (flag5)
						{
							this.ViewType = ViewType.Html;
						}
						else
						{
							viewListWeb = this.list;
						}
					}
				}
				if (flag2 || flag3)
				{
					if (flag2)
					{
						this.message = WebPartPageResource.GetString("ErrorMsgBelowObjectTag");
					}
					this.ViewType = ViewType.Html;
				}
				if (this.ViewType == ViewType.Grid)
				{
					if (!viewListWeb.DoesUserHavePermissions(SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs))
					{
						this.message = WebPartPageResource.GetString("NoDatasheetWithoutClientIntegration");
						this.ViewType = ViewType.Html;
					}
					else
					{
						if (flag4)
						{
							this.ViewType = ViewType.Html;
							throw new WebPartPageUserException(WebPartPageResource.GetString("GridErrorMsg"));
						}
						if (!this.Page.Request.Browser.ActiveXControls)
						{
							this.message = WebPartPageResource.GetString("NoActiveX");
							this.ViewType = ViewType.Html;
						}
					}
				}
			}
			this.viewTypeDetermined = true;
		}

		// Token: 0x0601CBE9 RID: 117737 RVA: 0x009CEB5C File Offset: 0x009CCD5C
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public ListViewWebPart()
		{
			base.UseDefaultStyles = false;
			this.ChromeType = PartChromeType.Default;
			this.ExportMode = WebPartExportMode.None;
		}

		// Token: 0x0601CBEA RID: 117738 RVA: 0x009CEBC9 File Offset: 0x009CCDC9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override bool RequiresWebPartClientScript()
		{
			return this.ViewType == ViewType.Grid;
		}

		// Token: 0x0601CBEB RID: 117739 RVA: 0x009CEBD8 File Offset: 0x009CCDD8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool ShouldSerializeTitle()
		{
			try
			{
				this.EnsureListAndView(true);
			}
			catch
			{
				return false;
			}
			return base.SerializeAll || (this.list != null && this.Title != this.list.Title);
		}

		// Token: 0x0601CBEC RID: 117740 RVA: 0x009CEC30 File Offset: 0x009CCE30
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool ShouldSerializeDescription()
		{
			try
			{
				this.EnsureListAndView(true);
			}
			catch
			{
				return false;
			}
			return base.SerializeAll || (this.list != null && this.Description != this.list.Description);
		}

		// Token: 0x0601CBED RID: 117741 RVA: 0x009CEC88 File Offset: 0x009CCE88
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool ShouldSerializeDetailLink()
		{
			if (base.SerializeAll)
			{
				return true;
			}
			try
			{
				this.EnsureListAndView(true);
			}
			catch
			{
				return false;
			}
			return this.list != null && !SPUtility.StsCompareStrings(this.TitleUrl, this.list.DefaultViewUrl);
		}

		// Token: 0x1700951E RID: 38174
		// (get) Token: 0x0601CBEE RID: 117742 RVA: 0x009CECE4 File Offset: 0x009CCEE4
		internal SPWeb ViewListWeb
		{
			get
			{
				if (this.list != null && this.list.ParentWeb != null)
				{
					return this.list.ParentWeb;
				}
				return base.Web;
			}
		}

		// Token: 0x0601CBEF RID: 117743 RVA: 0x009CED0D File Offset: 0x009CCF0D
		public bool ShouldSerializeListName()
		{
			return base.SerializeAll;
		}

		// Token: 0x1700951F RID: 38175
		// (get) Token: 0x0601CBF0 RID: 117744 RVA: 0x009CED15 File Offset: 0x009CCF15
		// (set) Token: 0x0601CBF1 RID: 117745 RVA: 0x009CED1D File Offset: 0x009CCF1D
		[Browsable(false)]
		[WebPartStorage(Storage.Shared)]
		public Guid WebId
		{
			get
			{
				return this.webId;
			}
			set
			{
				this.webId = value;
			}
		}

		// Token: 0x0601CBF2 RID: 117746 RVA: 0x009CED26 File Offset: 0x009CCF26
		public bool ShouldSerializeWebId()
		{
			return base.SerializeAll || this.WebId != Guid.Empty;
		}

		// Token: 0x17009520 RID: 38176
		// (get) Token: 0x0601CBF4 RID: 117748 RVA: 0x009CED4B File Offset: 0x009CCF4B
		// (set) Token: 0x0601CBF3 RID: 117747 RVA: 0x009CED42 File Offset: 0x009CCF42
		[DefaultValue("")]
		[WebPartStorage(Storage.Shared)]
		[Browsable(false)]
		[RequiresDesignerPermission]
		public string ListViewXml
		{
			get
			{
				return this.SchemaXml;
			}
			set
			{
				this.SchemaXml = value;
			}
		}

		// Token: 0x0601CBF5 RID: 117749 RVA: 0x009CED53 File Offset: 0x009CCF53
		public bool ShouldSerializeListViewXml()
		{
			return base.SerializeAll;
		}

		// Token: 0x17009521 RID: 38177
		// (get) Token: 0x0601CBF6 RID: 117750 RVA: 0x009CED5B File Offset: 0x009CCF5B
		protected override bool OverflowAuto
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x17009522 RID: 38178
		// (get) Token: 0x0601CBF7 RID: 117751 RVA: 0x009CED5E File Offset: 0x009CCF5E
		[WebPartStorage(Storage.None)]
		[DefaultValue("")]
		public string ListControlName
		{
			get
			{
				return Utility.GetMemberString(this.listControlName);
			}
		}

		// Token: 0x17009523 RID: 38179
		// (get) Token: 0x0601CBF9 RID: 117753 RVA: 0x009CED80 File Offset: 0x009CCF80
		// (set) Token: 0x0601CBF8 RID: 117752 RVA: 0x009CED6B File Offset: 0x009CCF6B
		[WebPartStorage(Storage.None)]
		[DefaultValue("")]
		[RequiresDesignerPermission]
		public string ViewGuid
		{
			get
			{
				return Utility.GetMemberString(this.viewguid);
			}
			set
			{
				Utility.SetMemberString(ref this.viewguid, value);
				this.view = null;
			}
		}

		// Token: 0x0601CBFA RID: 117754 RVA: 0x009CED8D File Offset: 0x009CCF8D
		public bool ShouldSerializeViewGuid()
		{
			return false;
		}

		// Token: 0x0601CBFB RID: 117755 RVA: 0x009CED90 File Offset: 0x009CCF90
		public bool ShouldSerializeViewType()
		{
			return false;
		}

		// Token: 0x17009524 RID: 38180
		// (get) Token: 0x0601CBFD RID: 117757 RVA: 0x009CEDA1 File Offset: 0x009CCFA1
		// (set) Token: 0x0601CBFC RID: 117756 RVA: 0x009CED93 File Offset: 0x009CCF93
		[DefaultValue("")]
		internal string ConnectionFilterString
		{
			get
			{
				return Utility.GetMemberString(this.connectionFilter);
			}
			set
			{
				Utility.SetMemberString(ref this.connectionFilter, value);
			}
		}

		// Token: 0x17009525 RID: 38181
		// (get) Token: 0x0601CBFF RID: 117759 RVA: 0x009CEE14 File Offset: 0x009CD014
		// (set) Token: 0x0601CBFE RID: 117758 RVA: 0x009CEDB0 File Offset: 0x009CCFB0
		[WebPartStorage(Storage.None)]
		[RequiresDesignerPermission]
		[DefaultValue("")]
		public string FilterString
		{
			get
			{
				return Utility.GetMemberString(this.filterstring);
			}
			set
			{
				string text = Convert.ToString(this.ViewState["oldfilterstring"]);
				if (text == null || (text.Length == 0 && value != null && value.Length > 0) || value != text)
				{
					this.ViewState["selectedid"] = "";
				}
				Utility.SetMemberString(ref this.filterstring, value);
			}
		}

		// Token: 0x0601CC00 RID: 117760 RVA: 0x009CEE21 File Offset: 0x009CD021
		public bool ShouldSerializeFilterString()
		{
			return false;
		}

		// Token: 0x17009526 RID: 38182
		// (get) Token: 0x0601CC02 RID: 117762 RVA: 0x009CEE99 File Offset: 0x009CD099
		// (set) Token: 0x0601CC01 RID: 117761 RVA: 0x009CEE24 File Offset: 0x009CD024
		[Browsable(false)]
		[DefaultValue("")]
		[WebPartStorage(Storage.Shared)]
		public string ListName
		{
			get
			{
				return Utility.GetMemberString(this.listName);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.listName = string.Empty;
					this.listId = Guid.Empty;
					return;
				}
				Guid empty = Guid.Empty;
				if (!SPUtility.TryParseGuid(value, out empty))
				{
					throw new SPException(SPResource.GetString("ListIdMustBeValidGuidFormat", new object[0]));
				}
				this.listId = empty;
				this.listName = empty.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x17009527 RID: 38183
		// (get) Token: 0x0601CC04 RID: 117764 RVA: 0x009CEEFC File Offset: 0x009CD0FC
		// (set) Token: 0x0601CC03 RID: 117763 RVA: 0x009CEEA8 File Offset: 0x009CD0A8
		[WebPartStorage(Storage.Shared)]
		[Browsable(false)]
		public Guid ListId
		{
			get
			{
				return this.listId;
			}
			set
			{
				if (value == Guid.Empty)
				{
					this.listId = Guid.Empty;
					this.listName = string.Empty;
					return;
				}
				this.listId = value;
				this.listName = value.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x17009528 RID: 38184
		// (get) Token: 0x0601CC05 RID: 117765 RVA: 0x009CEF04 File Offset: 0x009CD104
		// (set) Token: 0x0601CC06 RID: 117766 RVA: 0x009CEF0C File Offset: 0x009CD10C
		[WebBrowsable(false)]
		[DefaultValue(0)]
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		public int ViewId
		{
			get
			{
				return this.baseViewId;
			}
			set
			{
				this.baseViewId = value;
			}
		}

		// Token: 0x17009529 RID: 38185
		// (get) Token: 0x0601CC07 RID: 117767 RVA: 0x009CEF15 File Offset: 0x009CD115
		// (set) Token: 0x0601CC08 RID: 117768 RVA: 0x009CEF1D File Offset: 0x009CD11D
		[DefaultValue(PAGETYPE.PAGE_NORMALVIEW)]
		[Browsable(false)]
		[WebBrowsable(false)]
		[WebPartStorage(Storage.Shared)]
		public PAGETYPE PageType
		{
			get
			{
				return this.pageType;
			}
			set
			{
				this.pageType = value;
			}
		}

		// Token: 0x1700952A RID: 38186
		// (get) Token: 0x0601CC0A RID: 117770 RVA: 0x009CEF2F File Offset: 0x009CD12F
		// (set) Token: 0x0601CC09 RID: 117769 RVA: 0x009CEF26 File Offset: 0x009CD126
		[WebPartStorage(Storage.None)]
		[DefaultValue(ViewType.Html)]
		public ViewType ViewType
		{
			get
			{
				return this.viewtype;
			}
			set
			{
				this.viewtype = value;
			}
		}

		// Token: 0x1700952B RID: 38187
		// (get) Token: 0x0601CC0C RID: 117772 RVA: 0x009CEF41 File Offset: 0x009CD141
		// (set) Token: 0x0601CC0B RID: 117771 RVA: 0x009CEF37 File Offset: 0x009CD137
		[Obsolete("Use IListWebPart.ViewFlags instead")]
		[RequiresDesignerPermission]
		[WebPartStorage(Storage.None)]
		public uint Flags
		{
			get
			{
				return (uint)((IListWebPart)this).ViewFlags;
			}
			set
			{
				((IListWebPart)this).ViewFlags = (SPViewFlags)((ulong)value);
			}
		}

		// Token: 0x1700952C RID: 38188
		// (get) Token: 0x0601CC0E RID: 117774 RVA: 0x009CEF4C File Offset: 0x009CD14C
		// (set) Token: 0x0601CC0D RID: 117773 RVA: 0x009CEF4A File Offset: 0x009CD14A
		[RequiresDesignerPermission]
		[Obsolete("Use IListWebPart.ViewFlags instead")]
		[XmlElement("ViewFlag")]
		[WebPartStorage(Storage.Shared)]
		[Browsable(false)]
		public uint ViewFlag
		{
			get
			{
				return (uint)((IListWebPart)this).ViewFlags;
			}
			set
			{
			}
		}

		// Token: 0x1700952D RID: 38189
		// (get) Token: 0x0601CC10 RID: 117776 RVA: 0x009CEF70 File Offset: 0x009CD170
		// (set) Token: 0x0601CC0F RID: 117775 RVA: 0x009CEF55 File Offset: 0x009CD155
		[RequiresDesignerPermission]
		[Browsable(false)]
		[WebBrowsable(false)]
		[WebPartStorage(Storage.Shared)]
		[DefaultValue(SPViewFlags.Html)]
		public SPViewFlags ViewFlags
		{
			get
			{
				return this.viewFlags;
			}
			set
			{
				this.viewFlags = value;
				this.ViewType = this.ViewFlagsToViewType(this.viewFlags);
			}
		}

		// Token: 0x1700952E RID: 38190
		// (get) Token: 0x0601CC11 RID: 117777 RVA: 0x009CEF78 File Offset: 0x009CD178
		public override string CssStyleSheet
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureListAndView(false);
				if (this.view == null)
				{
					return string.Empty;
				}
				return this.view.CssStyleSheet;
			}
		}

		// Token: 0x0601CC12 RID: 117778 RVA: 0x009CEF9C File Offset: 0x009CD19C
		private ViewType ViewFlagsToViewType(SPViewFlags flags)
		{
			ViewType viewType = ViewType.Html;
			if ((flags & SPViewFlags.Grid) != SPViewFlags.None)
			{
				viewType = ViewType.Grid;
			}
			else if ((flags & SPViewFlags.Chart) != SPViewFlags.None)
			{
				viewType = ViewType.Chart;
			}
			else if ((flags & SPViewFlags.Calendar) != SPViewFlags.None)
			{
				viewType = ViewType.Calendar;
			}
			else if ((flags & SPViewFlags.Gantt) != SPViewFlags.None)
			{
				viewType = ViewType.Gantt;
			}
			return viewType;
		}

		// Token: 0x0601CC13 RID: 117779 RVA: 0x009CEFEA File Offset: 0x009CD1EA
		public bool ShouldSerializeFlags()
		{
			return false;
		}

		// Token: 0x0601CC14 RID: 117780 RVA: 0x009CEFED File Offset: 0x009CD1ED
		public bool ShouldSerializeViewFlag()
		{
			return base.SerializeAll;
		}

		// Token: 0x1700952F RID: 38191
		// (get) Token: 0x0601CC15 RID: 117781 RVA: 0x009CEFF8 File Offset: 0x009CD1F8
		// (set) Token: 0x0601CC16 RID: 117782 RVA: 0x009CF03C File Offset: 0x009CD23C
		internal SPContentTypeId ContentTypeId
		{
			get
			{
				try
				{
					this.EnsureListAndView(false);
				}
				catch
				{
				}
				if (this.view != null)
				{
					return this.view.ContentTypeId;
				}
				return SPBuiltInContentTypeId.System;
			}
			set
			{
				try
				{
					this.EnsureListAndView(false);
					if (this.view != null)
					{
						this.view.ContentTypeId = value;
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x17009530 RID: 38192
		// (get) Token: 0x0601CC17 RID: 117783 RVA: 0x009CF07C File Offset: 0x009CD27C
		// (set) Token: 0x0601CC18 RID: 117784 RVA: 0x009CF09D File Offset: 0x009CD29D
		[WebPartStorage(Storage.Shared)]
		[XmlElement("ViewContentTypeId")]
		[Browsable(false)]
		public string ViewContentTypeId
		{
			get
			{
				return this.ContentTypeId.ToString();
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.ContentTypeId = SPBuiltInContentTypeId.System;
					return;
				}
				this.ContentTypeId = new SPContentTypeId(value);
			}
		}

		// Token: 0x0601CC19 RID: 117785 RVA: 0x009CF0BF File Offset: 0x009CD2BF
		public bool ShouldSerializeViewContentTypeId()
		{
			return base.SerializeAll;
		}

		// Token: 0x0601CC1A RID: 117786 RVA: 0x009CF0C7 File Offset: 0x009CD2C7
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ConnectionRunAt CanRunAt()
		{
			this.DetermineViewType();
			if (this.ViewType != this.originalviewType)
			{
				return ConnectionRunAt.None;
			}
			if (this.ViewType == ViewType.Grid)
			{
				return ConnectionRunAt.Client;
			}
			if (this.ViewType == ViewType.Html)
			{
				return ConnectionRunAt.Server;
			}
			return ConnectionRunAt.None;
		}

		// Token: 0x17009531 RID: 38193
		// (get) Token: 0x0601CC1B RID: 117787 RVA: 0x009CF0F8 File Offset: 0x009CD2F8
		// (set) Token: 0x0601CC1C RID: 117788 RVA: 0x009CF15D File Offset: 0x009CD35D
		private string ViewSchemaXml
		{
			get
			{
				if (this.viewSchemaXML == null)
				{
					if (this.view != null)
					{
						this.EnsureListAndView(true);
						this.viewSchemaXML = this.view.SchemaXml;
					}
					else if (this.HtmlSchemaXmlNoFetch != null)
					{
						this.EnsureListAndView(true);
						if (this.view != null)
						{
							this.viewSchemaXML = this.view.SchemaXml;
						}
					}
				}
				return this.viewSchemaXML;
			}
			set
			{
				this.viewSchemaXML = value;
			}
		}

		// Token: 0x17009532 RID: 38194
		// (get) Token: 0x0601CC1D RID: 117789 RVA: 0x009CF166 File Offset: 0x009CD366
		private string HtmlSchemaXmlNoFetch
		{
			get
			{
				return this.htmlSchemaXML;
			}
		}

		// Token: 0x17009533 RID: 38195
		// (get) Token: 0x0601CC1E RID: 117790 RVA: 0x009CF170 File Offset: 0x009CD370
		// (set) Token: 0x0601CC1F RID: 117791 RVA: 0x009CF1C8 File Offset: 0x009CD3C8
		private string HtmlSchemaXml
		{
			get
			{
				if (this.htmlSchemaXML == null)
				{
					try
					{
						this.EnsureListAndView(true);
					}
					catch
					{
						return null;
					}
					if (this.view == null)
					{
						return null;
					}
					this.htmlSchemaXML = this.view.HtmlSchemaXml;
				}
				IL_0031:
				return this.htmlSchemaXML;
			}
			set
			{
				this.htmlSchemaXML = SPHttpUtility.HtmlDecode(value);
				if (this.htmlSchemaXML == null)
				{
					return;
				}
				StringReader stringReader = new StringReader(this.htmlSchemaXML);
				XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.IsStartElement() && xmlTextReader.Name == "View")
					{
						if (xmlTextReader.HasAttributes)
						{
							while (xmlTextReader.MoveToNextAttribute())
							{
								if (xmlTextReader.Name == "Type")
								{
									((IListWebPart)this).ViewFlags = ListViewWebPart.ViewTypeFlagsFromViewType(xmlTextReader.Value) | SPViewFlags.Hidden;
									return;
								}
							}
							return;
						}
						break;
					}
				}
			}
		}

		// Token: 0x17009534 RID: 38196
		// (get) Token: 0x0601CC20 RID: 117792 RVA: 0x009CF272 File Offset: 0x009CD472
		// (set) Token: 0x0601CC21 RID: 117793 RVA: 0x009CF27A File Offset: 0x009CD47A
		internal string SchemaXml
		{
			get
			{
				return this.HtmlSchemaXml;
			}
			set
			{
				this.HtmlSchemaXml = value;
			}
		}

		// Token: 0x17009535 RID: 38197
		// (get) Token: 0x0601CC22 RID: 117794 RVA: 0x009CF284 File Offset: 0x009CD484
		internal int AppropriateBaseViewId
		{
			get
			{
				this.EnsureListAndView(true);
				if (this.view != null && this.view.IsListView && this.list != null)
				{
					return Convert.ToInt32(this.view.BaseViewID);
				}
				if (this.list != null)
				{
					SPListTemplateType baseTemplate = this.list.BaseTemplate;
					SPView defaultView = this.list.DefaultView;
					if (defaultView != null && (baseTemplate == SPListTemplateType.GenericList || baseTemplate == SPListTemplateType.CustomGrid || SPViewCollection.StringToSPViewType(defaultView.Type) == SPViewCollection.SPViewType.Calendar))
					{
						return Convert.ToInt32(defaultView.BaseViewID);
					}
				}
				return 0;
			}
		}

		// Token: 0x17009536 RID: 38198
		// (get) Token: 0x0601CC23 RID: 117795 RVA: 0x009CF314 File Offset: 0x009CD514
		internal string AppropriateBaseViewGuid
		{
			get
			{
				this.EnsureListAndView(true);
				if (this.view != null && this.view.IsListView && this.list != null)
				{
					return this.view.InternalName;
				}
				if (this.list != null)
				{
					SPListTemplateType baseTemplate = this.list.BaseTemplate;
					if (baseTemplate == SPListTemplateType.GenericList || baseTemplate == SPListTemplateType.CustomGrid)
					{
						SPView defaultView = this.list.DefaultView;
						if (defaultView != null)
						{
							return defaultView.InternalName;
						}
					}
				}
				return null;
			}
		}

		// Token: 0x17009537 RID: 38199
		// (get) Token: 0x0601CC24 RID: 117796 RVA: 0x009CF386 File Offset: 0x009CD586
		internal string ToolbarType
		{
			get
			{
				this.EnsureListAndView(false);
				if (this.view != null)
				{
					return this.view.ToolbarType;
				}
				return null;
			}
		}

		// Token: 0x17009538 RID: 38200
		// (get) Token: 0x0601CC25 RID: 117797 RVA: 0x009CF3A4 File Offset: 0x009CD5A4
		internal ViewToolBar ToolbarControl
		{
			get
			{
				try
				{
					if (this.m_toolbar == null && !this.UseSchemaXmlToolbar())
					{
						this.EnsureListAndView(false);
						if (this.list != null && this.view != null)
						{
							this.m_toolbar = ListViewWebPart.CreateViewToolBar(this.ViewListWeb, this.list, this.view, base.PageComponent, this.ViewType, base.Qualifier);
						}
					}
				}
				catch (ArgumentException)
				{
				}
				return this.m_toolbar;
			}
		}

		// Token: 0x0601CC26 RID: 117798 RVA: 0x009CF424 File Offset: 0x009CD624
		internal static ViewToolBar CreateViewToolBar(SPWeb web, SPList list, SPView view, SPWebPartPageComponent pageComponent, ViewType viewType, string qualifier)
		{
			SPContext context = SPContext.GetContext(HttpContext.Current, view.ID, list.ID, web);
			context.ViewContext.View = view;
			context.ViewContext.ViewType = viewType;
			context.ViewContext.Qualifier = qualifier;
			ViewToolBar viewToolBar = new ViewToolBar();
			if (pageComponent != null)
			{
				context.CurrentPageComponent = pageComponent;
			}
			viewToolBar.RenderContext = context;
			if (!string.IsNullOrEmpty(view.ToolbarTemplateName))
			{
				viewToolBar.TemplateName = view.ToolbarTemplateName;
			}
			return viewToolBar;
		}

		// Token: 0x17009539 RID: 38201
		// (get) Token: 0x0601CC27 RID: 117799 RVA: 0x009CF4A0 File Offset: 0x009CD6A0
		WebPartContextualInfo IWebPartPageComponentProvider.WebPartContextualInfo
		{
			get
			{
				bool flag = this.ToolbarControl == null;
				return ListViewWebPart.GetListViewWebPartContextualInfo(this, this.List, this.View, flag);
			}
		}

		// Token: 0x0601CC28 RID: 117800 RVA: 0x009CF4CC File Offset: 0x009CD6CC
		internal static WebPartContextualInfo GetListViewWebPartContextualInfo(WebPart webpart, SPList list, SPView view, bool needFetchPageComponent)
		{
			if (list == null || view == null)
			{
				return null;
			}
			if ((list.BaseTemplate == SPListTemplateType.PictureLibrary && list.ParentWeb.UIVersion < 15) || list.BaseTemplate == SPListTemplateType.Survey || list.BaseTemplate == SPListTemplateType.Meetings)
			{
				return null;
			}
			WebPartContextualInfo webPartContextualInfo = new WebPartContextualInfo();
			ListViewRibbonTabInfo listViewRibbonTabs = SPRibbon.GetListViewRibbonTabs(list, view);
			for (int i = 0; i < listViewRibbonTabs.ContextualGroupIds.Count; i++)
			{
				webPartContextualInfo.ContextualGroups.Add(new WebPartRibbonContextualGroup
				{
					Id = listViewRibbonTabs.ContextualGroupIds[i],
					VisibilityContext = "WSSListAndLibrary",
					Command = listViewRibbonTabs.ContextualGroupCommands[i]
				});
			}
			for (int j = 0; j < listViewRibbonTabs.TabIds.Count; j++)
			{
				webPartContextualInfo.Tabs.Add(new WebPartRibbonTab
				{
					Id = listViewRibbonTabs.TabIds[j],
					VisibilityContext = "WSSListAndLibrary"
				});
			}
			if (needFetchPageComponent)
			{
				string text = "SP.Ribbon.WebPartComponent.fetchListViewWebPartPageComponent('{0}', '{1}', '{2}', '{3}');";
				webPartContextualInfo.InitPageComponentScript = string.Format(CultureInfo.InvariantCulture, text, new object[]
				{
					webpart.ID,
					SPRibbon.GetWebPartPageComponentId(webpart),
					list.ID.ToString(),
					view.ID.ToString()
				});
			}
			webPartContextualInfo.PageComponentId = SPRibbon.GetWebPartPageComponentId(webpart);
			webPartContextualInfo.StorageId = view.ID.ToString("D");
			return webPartContextualInfo;
		}

		// Token: 0x0601CC29 RID: 117801 RVA: 0x009CF659 File Offset: 0x009CD859
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void EnsureInterfaces()
		{
			this.EnsureConnectionInterfaces();
		}

		// Token: 0x0601CC2A RID: 117802 RVA: 0x009CF664 File Offset: 0x009CD864
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
			foreach (object obj in this.interfaces)
			{
				ListPartInterfaceBase listPartInterfaceBase = (ListPartInterfaceBase)obj;
				if (listPartInterfaceBase.InterfaceName == interfaceName)
				{
					if (runAt == this.CanRunAt())
					{
						listPartInterfaceBase.ConnectionCount++;
						listPartInterfaceBase.RunAt = runAt;
						listPartInterfaceBase.EnsureNecessaryFields();
						this.totalConnections++;
						if (runAt == ConnectionRunAt.Server)
						{
							this.serverConnections++;
						}
						else if (runAt == ConnectionRunAt.Client)
						{
							this.clientConnections++;
						}
						return;
					}
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCannotRunAt"));
				}
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInterfaceNotFoundError", new object[]
			{
				WebPart.GetEffectiveTitleUnencoded(this),
				interfaceName
			}));
		}

		// Token: 0x0601CC2B RID: 117803 RVA: 0x009CF760 File Offset: 0x009CD960
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationInit()
		{
			foreach (object obj in this.interfaces)
			{
				ListPartInterfaceBase listPartInterfaceBase = (ListPartInterfaceBase)obj;
				listPartInterfaceBase.FireInitIfAppropriate();
			}
		}

		// Token: 0x0601CC2C RID: 117804 RVA: 0x009CF7B8 File Offset: 0x009CD9B8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationMain()
		{
			if (this.needData)
			{
				return;
			}
			foreach (object obj in this.interfaces)
			{
				ListPartInterfaceBase listPartInterfaceBase = (ListPartInterfaceBase)obj;
				listPartInterfaceBase.FireMainIfAppropriate();
			}
		}

		// Token: 0x0601CC2D RID: 117805 RVA: 0x009CF81C File Offset: 0x009CDA1C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override InitEventArgs GetInitEventArgs(string interfaceName)
		{
			foreach (object obj in this.interfaces)
			{
				ListPartInterfaceBase listPartInterfaceBase = (ListPartInterfaceBase)obj;
				if (listPartInterfaceBase.InterfaceName == interfaceName)
				{
					return listPartInterfaceBase.GetInitEventArgs();
				}
			}
			return null;
		}

		// Token: 0x0601CC2E RID: 117806 RVA: 0x009CF888 File Offset: 0x009CDA88
		private void EnsureConnectionData(bool fForceSetTables)
		{
			if (fForceSetTables || this.serverConnections > 0)
			{
				bool flag = true;
				this.EnsureListAndView(true);
				if (this.filterConsumer != null && this.filterConsumer.ConnectionCount > 0 && this.filterConsumer.RunAt == ConnectionRunAt.Server && !this.filterConsumer.GotFilter)
				{
					flag = false;
				}
				if (!this.fetchedDataTable)
				{
					this.dataTable = this.GetDataTableFromListView();
					this.fetchedDataTable = flag;
				}
				if (this.listProvider != null && (fForceSetTables || (this.listProvider.ConnectionCount > 0 && this.listProvider.RunAt == ConnectionRunAt.Server)))
				{
					this.listProvider.SetDataTable(this.dataTable);
				}
				if (this.rowProvider != null && (fForceSetTables || (this.rowProvider.ConnectionCount > 0 && this.rowProvider.RunAt == ConnectionRunAt.Server)))
				{
					this.rowProvider.SetDataTable(this.dataTable);
				}
			}
		}

		// Token: 0x0601CC2F RID: 117807 RVA: 0x009CF96B File Offset: 0x009CDB6B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool GetRequiresData()
		{
			return this.needData;
		}

		// Token: 0x0601CC30 RID: 117808 RVA: 0x009CF974 File Offset: 0x009CDB74
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void GetData()
		{
			if (base.WebPartManager != null)
			{
				if (this.filterConsumer != null && this.filterConsumer.ConnectionCount > 0 && this.filterConsumer.RunAt == ConnectionRunAt.Server && !this.filterConsumer.GotFilter)
				{
					return;
				}
				if (this.ListName == string.Empty || ((this.ViewGuid == null || this.ViewGuid.Length == 0) && this.HtmlSchemaXmlNoFetch == null))
				{
					return;
				}
				base.WebPartManager.SharePointDataProvider.RegisterForListData(this, this.ListName, this.ViewGuid, this.ConnectionFilterString, "");
			}
		}

		// Token: 0x0601CC31 RID: 117809 RVA: 0x009CFA18 File Offset: 0x009CDC18
		private DataTable GetDataTableFromListView()
		{
			if (this.list == null)
			{
				return null;
			}
			SPQuery spquery = new SPQuery();
			spquery.IncludeMandatoryColumns = false;
			if (this.Context != null && this.Context.Request != null)
			{
				string originalString = SPAlternateUrl.ContextUri.OriginalString;
				NameValueCollection queryString = this.Context.Request.QueryString;
				if (queryString != null)
				{
					string[] allKeys = queryString.AllKeys;
					for (int i = 0; i < allKeys.Length; i++)
					{
						if (!string.IsNullOrEmpty(allKeys[i]))
						{
							string[] values = queryString.GetValues(allKeys[i]);
							if (values != null && (allKeys[i].StartsWith("Filter") || allKeys[i].StartsWith("Sort")))
							{
								this.web.Request.SetVar(originalString, allKeys[i], values[0]);
							}
						}
					}
				}
				bool flag = false;
				if (this.paged != null && this.paged.Length != 0)
				{
					this.web.Request.SetVar(originalString, "Paged", this.paged);
					flag = true;
				}
				if (this.pagedPrev != null && this.pagedPrev.Length != 0)
				{
					this.web.Request.SetVar(originalString, "PagedPrev", this.pagedPrev);
					flag = true;
				}
				if (flag && this.pagingTokens != null)
				{
					this.SetServerVariables(originalString, this.pagingTokens.ToString());
				}
				string connectionFilterString = this.ConnectionFilterString;
				if (connectionFilterString != null && connectionFilterString.Length != 0)
				{
					this.SetServerVariables(originalString, connectionFilterString);
				}
			}
			if (this.rootFolder != null)
			{
				string originalString2 = SPAlternateUrl.ContextUri.OriginalString;
				this.web.Request.SetVar(originalString2, "RootFolder", this.rootFolder);
			}
			SPListItemCollection splistItemCollection;
			if (this.amStaticWebPart)
			{
				this.EnsureListAndView(true);
				spquery.ViewXml = this.view.SchemaXml;
				splistItemCollection = this.list.GetItems(spquery, null);
			}
			else
			{
				splistItemCollection = this.list.GetItems(spquery, this.ViewGuid);
			}
			return splistItemCollection.GetDataTable();
		}

		// Token: 0x0601CC32 RID: 117810 RVA: 0x009CFC10 File Offset: 0x009CDE10
		private string GetListItemsAsXml()
		{
			if (this.list == null)
			{
				return null;
			}
			SPQuery spquery = new SPQuery();
			StringReader stringReader = new StringReader(this.ViewSchemaXml);
			XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
			this.EnsureListAndView(true);
			spquery.Query = this.view.Query;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.IsStartElement() && xmlTextReader.Name == "View" && xmlTextReader.HasAttributes)
				{
					while (xmlTextReader.MoveToNextAttribute())
					{
						xmlTextWriter.WriteAttributeString(xmlTextReader.Name, xmlTextReader.Value);
					}
				}
			}
			spquery.IncludeMandatoryColumns = true;
			SPViewFieldCollection viewFields = this.view.ViewFields;
			if (!viewFields.Exists("ContentTypeId"))
			{
				viewFields.Add("ContentTypeId");
			}
			spquery.ViewFields = this.view.ViewFields.SchemaXml;
			spquery.ViewAttributes = stringBuilder.ToString();
			if (this.list != null)
			{
				SPFolder spfolder = null;
				if (this.rootFolder != null && this.rootFolder.Length != 0)
				{
					if (!SPKillSwitch.IsActivated(XsltListViewWebPart.DecodedUrlKillSwitch, "8/28/2016", "Use decoded Url"))
					{
						spfolder = this.web.GetFolder(SPResourcePath.FromDecodedUrlUnsafe(this.rootFolder, false));
					}
					else
					{
						spfolder = this.web.GetFolder(this.rootFolder);
					}
					if (spfolder != null && !this.list.SubsumedByListRootFolder(this.rootFolder))
					{
						spfolder = null;
						this.rootFolder = null;
					}
				}
				spquery.Folder = spfolder;
			}
			if (this.view == null || this.view.Paged)
			{
				spquery.RowLimit = 100U;
			}
			else
			{
				spquery.RowLimit = this.view.RowLimit;
			}
			if (xmlTextReader != null)
			{
				xmlTextReader.Close();
			}
			return this.list.GetItems(spquery).Xml;
		}

		// Token: 0x0601CC33 RID: 117811 RVA: 0x009CFDF8 File Offset: 0x009CDFF8
		internal bool IsValidInternalColumnName(string strInternalColumnName)
		{
			bool flag = false;
			if (strInternalColumnName == null)
			{
				return flag;
			}
			try
			{
				if (this.list.Fields.GetFieldByInternalName(strInternalColumnName) != null)
				{
					flag = true;
				}
			}
			catch (ArgumentException)
			{
			}
			return flag;
		}

		// Token: 0x0601CC34 RID: 117812 RVA: 0x009CFE38 File Offset: 0x009CE038
		internal void EnsureData(int token)
		{
			if (this.Page == null || !this.Page.IsCallback)
			{
				if (this.ListName == string.Empty)
				{
					this.htmlView = new SPChunkedStringBuffer(CoreResource.GetString(ResourceGroup.SharePoint, "ListGone", new object[0]));
					return;
				}
				if (this.ViewGuid == string.Empty && this.ViewSchemaXml == null)
				{
					string @string = CoreResource.GetString(ResourceGroup.SharePoint, (this.List == null) ? "RequestAccessMessage1" : "ViewGone", new object[0]);
					this.htmlView = new SPChunkedStringBuffer(@string);
					return;
				}
				this.EnsureListControlName();
				this.DetermineViewType();
				if (this._inDesign && this.list != null && this.List.BaseType == SPBaseType.DocumentLibrary && this.View != null && this.View.BaseViewID == "3")
				{
					this.htmlView = null;
				}
				else
				{
					try
					{
						this.htmlView = this.RenderView();
					}
					catch (SPException ex)
					{
						string text = ex.Message;
						this.htmlView = new SPChunkedStringBuffer(text);
						this.needData = false;
						return;
					}
				}
				if (this.ViewType == ViewType.Grid)
				{
					this.EnsureListAndView(true);
					if (this.list != null)
					{
						this.listDataXML = this.GetListItemsAsXml();
						this.listSchemaXML = this.list.SchemaXmlInCurrentUICulture;
					}
				}
				this.EnsureConnectionData(false);
			}
			this.needData = false;
		}

		// Token: 0x0601CC35 RID: 117813 RVA: 0x009CFFA4 File Offset: 0x009CE1A4
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.calendarControl = null;
			this.ganttControl = null;
			if (!this.viewTypeDetermined)
			{
				this.DetermineViewType();
			}
			if (this.ToolbarControl != null)
			{
				this.Controls.Add(this.ToolbarControl);
			}
			if (this.list != null && this.list.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
			{
				ScriptLink.RegisterOnDemand(this.Page, "SP.UI.Timeline.js", false);
				ScriptLink.RegisterOnDemand(this.Page, "hierarchytaskslist.js", false);
			}
			switch (this.ViewType)
			{
			case ViewType.Calendar:
			{
				HttpContext.Current.Items["CalendarViewPresentOnPage"] = 1;
				SPCalendarDataSource spcalendarDataSource = new SPCalendarDataSource();
				this.EnsureListAndView(true);
				if (this.list != null)
				{
					if (this.view == null)
					{
						return;
					}
					spcalendarDataSource.List = this.list;
					spcalendarDataSource.View = this.view;
					SPCalendarViewStyleCollection spcalendarViewStyleCollection = new SPCalendarViewStyleCollection(base.Web, this.view, this.list.EnablePeopleSelector || this.list.EnableResourceSelector);
					this.calendarControl = new SPCalendarView();
					this.calendarControl.EnableV4Rendering = base.Web.UIVersion >= 4;
					if (!this.calendarControl.EnableV4Rendering && (this.list.EnablePeopleSelector || this.list.EnableResourceSelector))
					{
						if (SPKillSwitch.IsActivated(new Guid("656D365D-BD65-48D6-8A1F-E710D92EECA3"), "11/07/2015", "Remove reference to an unnecessary and non-existent old css file") || !SPUtility.IsCompatibilityLevel15Up)
						{
							CssRegistration.Register(this, "calendar.css");
						}
						this.calendarControl.EnableV4Rendering = true;
					}
					string text = SPUtility.GetViewType(this.Context.Request);
					if (string.IsNullOrEmpty(text) && spcalendarViewStyleCollection.DefaultViewStyle != null)
					{
						text = spcalendarViewStyleCollection.DefaultViewStyle.Type;
					}
					HttpContext.Current.Items["CalendarViewStyleType"] = text;
					string selectedDate = SPUtility.GetSelectedDate(this.Context.Request, base.Web);
					if (this.list.Forms[PAGETYPE.PAGE_NEWFORM] != null)
					{
						this.calendarControl.NewItemFormUrl = this.list.Forms[PAGETYPE.PAGE_NEWFORM].ServerRelativeUrl;
					}
					if (this.list.Forms[PAGETYPE.PAGE_EDITFORM] != null)
					{
						this.calendarControl.EditItemFormUrl = this.list.Forms[PAGETYPE.PAGE_EDITFORM].ServerRelativeUrl;
					}
					if (this.list.Forms[PAGETYPE.PAGE_DISPLAYFORM] != null)
					{
						this.calendarControl.DisplayItemFormUrl = this.list.Forms[PAGETYPE.PAGE_DISPLAYFORM].ServerRelativeUrl;
					}
					this.calendarControl.ViewType = text;
					this.calendarControl.SelectedDate = selectedDate;
					if (this.view.IsListView)
					{
						this.calendarControl.ViewGuid = this.ViewGuid;
					}
					this.calendarControl.ListName = this.ListName;
					spcalendarDataSource.ViewType = text;
					spcalendarDataSource.SelectedDate = selectedDate;
					if (!this._inDesign)
					{
						this.calendarControl.DownLevelRendering = Utility.GetBrowserType(this.Context) == BrowserType.Type3;
					}
					this.calendarControl.DataSource = spcalendarDataSource;
					this.Controls.Add(this.calendarControl);
					return;
				}
				break;
			}
			case ViewType.Gantt:
				this.EnsureListAndView(true);
				if (this.list != null && this.view != null)
				{
					if (this._inDesign)
					{
						return;
					}
					GanttIntrinsicFields intrinsicFieldsFromView = GanttIntrinsicFields.GetIntrinsicFieldsFromView(this.view);
					if (!string.IsNullOrEmpty(intrinsicFieldsFromView.Title) && !string.IsNullOrEmpty(intrinsicFieldsFromView.StartDate) && !string.IsNullOrEmpty(intrinsicFieldsFromView.EndDate))
					{
						this.ganttControl = new Gantt("hello", this.list, this.view, intrinsicFieldsFromView);
						this.Controls.Add(this.ganttControl);
					}
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x0601CC36 RID: 117814 RVA: 0x009D035D File Offset: 0x009CE55D
		private void RegisterStartupScriptForUpdatePanel()
		{
			if (!this._inDesign && this.Page.IsPostBack)
			{
				ScriptManager.GetCurrent(this.Page);
			}
		}

		// Token: 0x0601CC37 RID: 117815 RVA: 0x009D0380 File Offset: 0x009CE580
		internal override SPWebPartPageComponent CreateWebPartPageComponent()
		{
			return new SPListViewWebPartPageComponent(SPRibbon.GetWebPartPageComponentId(this), this);
		}

		// Token: 0x0601CC38 RID: 117816 RVA: 0x009D0390 File Offset: 0x009CE590
		private void RegisterV4Flag()
		{
			string text = "var _fV4UI = true;";
			if (this.web.UIVersion > 3 && this.Page != null)
			{
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(ListViewWebPart), "v4flag", text);
			}
		}

		// Token: 0x0601CC39 RID: 117817 RVA: 0x009D03D4 File Offset: 0x009CE5D4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			if (this.m_listMissingException != null)
			{
				output.Write("<span class=\"ms-descriptiontext\">");
				output.Write(SPHttpUtility.HtmlEncode(this.m_listMissingException.Message));
				output.Write("</span>");
				this.m_listMissingException = null;
				return;
			}
			if (!this.viewTypeDetermined)
			{
				this.DetermineViewType();
			}
			if (this.ToolbarControl != null)
			{
				if (this._inDesign)
				{
					output.Write(SPHttpUtility.NoEncode(this.ToolbarControl.GetDesignTimeHtml()));
				}
				else
				{
					this.RenderChildren(output);
				}
			}
			switch (this.ViewType)
			{
			case ViewType.Grid:
				this.messageObjectFailure = "<p class=\"ms-descriptiontext\">" + string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorMsgInsideObjectTag")), new object[] { "<a onclick=\"javascript:CoreInvoke('GCNavigateToNonGridPage'); javascript:return false;\" href=\"?ShowInGrid=False\" target=\"_self\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorMsgInsideObjectTagLink")) + "</a>" }) + "</p>";
				this.messageInEditMode = "<p class=\"ms-descriptiontext\">" + string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgErrCantDisplayWebPart")), new object[] { "<a onclick=\"javascript:CoreInvoke('GCNavigateToNonGridPage'); javascript:return false;\" href=\"?ShowInGrid=False\" target=\"_self\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorMsgInsideObjectTagLink")) + "</a>" }) + "</p>";
				if (this.htmlView != null)
				{
					this.htmlView.WriteTo(output);
					if (this.bNeedToRenderECBItems)
					{
						string text = SPCustomActionElement.RenderECBItemsAsHtml(this.web, this.list);
						output.Write(text);
					}
				}
				if (this.list != null)
				{
					output.Write(SPHttpUtility.NoEncode(ListViewWebPart.layoutTop));
					StringBuilder stringBuilder = new StringBuilder();
					bool flag = WikiEditPage.IsWikiEditMode(this.Page);
					if (flag)
					{
						stringBuilder.Append(SPHttpUtility.NoEncode(this.messageInEditMode));
						SPHttpUtility.NoEncode(stringBuilder.ToString(), output);
					}
					else
					{
						stringBuilder.Append("<object id=\"");
						stringBuilder.Append(SPHttpUtility.NoEncode(this.ListControlName));
						stringBuilder.Append("\" name=\"");
						stringBuilder.Append(SPHttpUtility.NoEncode(this.ListControlName));
						stringBuilder.Append("\" classid=\"CLSID:");
						stringBuilder.Append(SPHttpUtility.NoEncode(Utility.ConfigSettings.DatasheetControlGuid));
						stringBuilder.Append("\"");
						stringBuilder.Append(" class=\"ms-dlgDisable\"");
						if (base.Height.Length != 0)
						{
							stringBuilder.Append(" style=\"HEIGHT: " + SPHttpUtility.HtmlEncode(base.Height) + "\"");
						}
						stringBuilder.Append(" width=\"99%\" tabindex=\"1\">");
						stringBuilder.Append("<param name=\"ListName\" value=\"");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(this.ListName));
						stringBuilder.Append("\">");
						if (this.rootFolder != null && this.rootFolder.Length != 0)
						{
							stringBuilder.Append("<param name=\"RootFolder\" value=\"");
							stringBuilder.Append(SPHttpUtility.HtmlEncode(this.rootFolder));
							stringBuilder.Append("\">");
						}
						stringBuilder.Append("<param name=\"ViewGuid\" value=\"");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(this.ViewGuid));
						stringBuilder.Append("\">");
						stringBuilder.Append("<param name=\"ListWeb\" value=\"");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(this.listWeb));
						stringBuilder.Append("/_vti_bin");
						stringBuilder.Append("\">");
						stringBuilder.Append("<param name=\"ListData\" value=\"");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(this.listDataXML));
						stringBuilder.Append("\">");
						stringBuilder.Append("<param name=\"ViewSchema\" value=\"");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(this.ViewSchemaXml));
						stringBuilder.Append("\">");
						stringBuilder.Append("<param name=\"ListSchema\" value=\"");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(this.listSchemaXML));
						stringBuilder.Append("\">");
						stringBuilder.Append("<param name=\"ControlName\" value=\"");
						stringBuilder.Append(SPHttpUtility.NoEncode(this.ListControlName));
						stringBuilder.Append("\">");
						if (this.clientConnections > 0)
						{
							foreach (object obj in this.interfaces)
							{
								ListPartInterfaceBase listPartInterfaceBase = (ListPartInterfaceBase)obj;
								if (listPartInterfaceBase.ConnectionCount > 0 && listPartInterfaceBase.RunAt == ConnectionRunAt.Client)
								{
									StringBuilder stringBuilder2 = new StringBuilder(listPartInterfaceBase.InterfaceName);
									stringBuilder2.Replace("_WPQ_", base.Qualifier);
									stringBuilder.Append("<param name=\"");
									stringBuilder.Append(SPHttpUtility.HtmlEncode(listPartInterfaceBase.InterfaceParameter));
									stringBuilder.Append("\" value=\"");
									stringBuilder.Append(SPHttpUtility.NoEncode(stringBuilder2));
									stringBuilder.Append("\">");
								}
							}
						}
						if (!this.renderingForDesign)
						{
							stringBuilder.Append(SPHttpUtility.NoEncode(this.messageObjectFailure));
						}
						stringBuilder.Append("</object>");
						if (!this.renderingForDesign)
						{
							if (SPUtility.IsCompatibilityLevel15Up)
							{
								SPHttpUtility.WriteNoEncode("<object id=\"" + SPHttpUtility.NoEncode(this.ListControlName) + "PlaceHolder\"></object>", this.Page);
								SPPageContentManager.RegisterStartupScript(this.Page, typeof(ListViewWebPart), "RenderActiveX", string.Concat(new string[]
								{
									"\nRenderActiveX2(\"",
									SPHttpUtility.EcmaScriptStringLiteralEncode(stringBuilder.ToString()),
									"\",\"",
									SPHttpUtility.NoEncode(this.ListControlName),
									"PlaceHolder\");\n"
								}));
							}
							else
							{
								output.Write("<script type=\"text/javascript\">\nRenderActiveX(\"");
								SPHttpUtility.EcmaScriptStringLiteralEncode(stringBuilder.ToString(), output);
								output.Write("\");\n</script>\n");
							}
						}
						else
						{
							SPHttpUtility.WriteNoEncode(stringBuilder.ToString(), this.Page);
						}
					}
					output.Write(SPHttpUtility.NoEncode(ListViewWebPart.layoutBottom));
					StringBuilder stringBuilder3 = new StringBuilder(ListViewWebPart.toolbarMethods);
					if (this.AmOnListViewPage)
					{
						stringBuilder3.Append(ListViewWebPart.resizeMethods);
					}
					stringBuilder3.Replace("|1", this.ListControlName);
					stringBuilder3.Replace("|2", this.listWeb);
					stringBuilder3.Replace("_WPQ_", base.Qualifier);
					SPPageContentManager.RegisterStartupScript(this.Page, typeof(ListViewWebPart), "toolbarHtml", stringBuilder3.ToString());
					if (this.Page != null && !SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(ListViewWebPart), ListViewWebPart.gridSentinelKey))
					{
						SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ListViewWebPart), ListViewWebPart.gridSentinelKey, ListViewWebPart.gridSentinelScript);
					}
				}
				break;
			case ViewType.Html:
				if (this.htmlView != null)
				{
					this.htmlView.WriteTo(output);
					this.RegisterStartupScriptForUpdatePanel();
					if (this.bNeedToRenderECBItems)
					{
						string text2 = SPCustomActionElement.RenderECBItemsAsHtml(this.web, this.list);
						output.Write(text2);
					}
				}
				break;
			case ViewType.Chart:
				if (this.ToolbarControl == null)
				{
					this.htmlView.WriteTo(output);
					if (this.bNeedToRenderECBItems)
					{
						string text3 = SPCustomActionElement.RenderECBItemsAsHtml(this.web, this.list);
						output.Write(text3);
					}
				}
				if (this.chartviewwebpart == null)
				{
					this.chartviewwebpart = new ChartViewWebPart();
				}
				if (this.list != null)
				{
					this.chartviewwebpart.List = this.list;
				}
				else
				{
					this.chartviewwebpart.ListID = this.ListName;
				}
				this.chartviewwebpart.ViewGuid = this.ViewGuid;
				output.Write("<table cellpadding=\"6\"><tr><td>");
				output.Write(SPHttpUtility.NoEncode(this.chartviewwebpart.RenderViewAsHtml()));
				output.Write("</td></tr></table>");
				break;
			case ViewType.Calendar:
				if (this.ToolbarControl == null)
				{
					this.htmlView.WriteTo(output);
					if (this.bNeedToRenderECBItems)
					{
						string text4 = SPCustomActionElement.RenderECBItemsAsHtml(this.web, this.list);
						output.Write(text4);
					}
					this.RenderChildren(output);
				}
				else if (this._inDesign)
				{
					HttpContext.Current.Items["CalendarViewPresentOnPage"] = 1;
					if (this.calendarControl == null)
					{
						this.calendarControl = new SPCalendarView();
					}
					if (this.list != null)
					{
						SPCalendarDataSource spcalendarDataSource = new SPCalendarDataSource();
						if (this.list == null || this.view == null)
						{
							break;
						}
						spcalendarDataSource.List = this.list;
						spcalendarDataSource.View = this.view;
						this.calendarControl.ListName = this.list.InternalName;
						this.calendarControl.ViewGuid = this.view.InternalName;
						SPCalendarViewStyleCollection spcalendarViewStyleCollection = new SPCalendarViewStyleCollection(base.Web, this.view, this.list.EnablePeopleSelector || this.list.EnableResourceSelector);
						if (spcalendarViewStyleCollection.DefaultViewStyle != null)
						{
							HttpContext.Current.Items["CalendarViewStyleType"] = spcalendarViewStyleCollection.DefaultViewStyle.Type;
							this.calendarControl.ViewType = spcalendarViewStyleCollection.DefaultViewStyle.Type;
							spcalendarDataSource.ViewType = spcalendarViewStyleCollection.DefaultViewStyle.Type;
						}
						this.calendarControl.DownLevelRendering = false;
						this.calendarControl.DataSource = spcalendarDataSource;
					}
					output.Write(SPHttpUtility.NoEncode(this.calendarControl.GetDesignTimeHtml()));
				}
				break;
			case ViewType.Gantt:
				if (this._inDesign)
				{
					this.message = WebPartPageResource.GetString("DesignTimeRenderingNotSupported");
				}
				else
				{
					if (this.ToolbarControl == null)
					{
						this.RenderChildren(output);
					}
					this.htmlView.WriteTo(output);
					if (this.bNeedToRenderECBItems)
					{
						string text5 = SPCustomActionElement.RenderECBItemsAsHtml(this.web, this.list);
						output.Write(text5);
					}
				}
				this.ViewType = ViewType.Html;
				break;
			default:
				throw new WebPartPageUserException(WebPartPageResource.GetString("PoorlyFormedListViewPart"));
			}
			if (!string.IsNullOrEmpty(this.message))
			{
				output.Write("<p class=\"ms-descriptiontext\" style='padding: 3px;");
				if (this.list != null && this.list.Direction == "rtl")
				{
					output.Write("text-align:right;' dir='rtl");
				}
				output.Write("'>" + SPHttpUtility.HtmlEncode(this.message) + "</p>");
			}
			if (this.htmlView != null)
			{
				this.htmlView.Dispose();
				this.htmlView = null;
			}
		}

		// Token: 0x1700953A RID: 38202
		// (get) Token: 0x0601CC3A RID: 117818 RVA: 0x009D0E10 File Offset: 0x009CF010
		// (set) Token: 0x0601CC3B RID: 117819 RVA: 0x009D0E18 File Offset: 0x009CF018
		[RequiresDesignerPermission]
		[DefaultValue(null)]
		[WebPartStorage(Storage.None)]
		public string SelectedID
		{
			get
			{
				return this.selectedID;
			}
			set
			{
				if (value != null)
				{
					this.selectedID = value;
					this.EnsureWeb();
					this.web.Request.SetVar(this.web.Url, "SelectedID", this.selectedID);
				}
			}
		}

		// Token: 0x0601CC3C RID: 117820 RVA: 0x009D0E50 File Offset: 0x009CF050
		public bool ShouldSerializeSelectedID()
		{
			return false;
		}

		// Token: 0x0601CC3D RID: 117821 RVA: 0x009D0E53 File Offset: 0x009CF053
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			this.renderingForDesign = true;
			if (this.needData)
			{
				this.EnsureData(0);
			}
			return base.RenderWebPartForDesign();
		}

		// Token: 0x0601CC3E RID: 117822 RVA: 0x009D0E74 File Offset: 0x009CF074
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			WebPartToolPart webPartToolPart = new WebPartToolPart();
			webPartToolPart.Hide(WebPartToolPart.Properties.ExportControlledProperties);
			SPWebPartManager spwebPartManager = null;
			if (base.WebPartManager != null)
			{
				spwebPartManager = base.WebPartManager;
			}
			ToolPart[] array;
			if (spwebPartManager != null && spwebPartManager.toolPane != null && (spwebPartManager.toolPane.InCustomToolPane || (spwebPartManager != null && spwebPartManager.PersonalizationMode && SPWebPartManager.GetSPWebPartType(this) != WebPartType.OnlyForMe) || base.Web.Lists.ItemByInternalName(this.WebId, this.ListName).BaseTemplate == SPListTemplateType.TextBox))
			{
				if (spwebPartManager.toolPane.InCustomToolPane)
				{
					array = new ToolPart[] { webPartToolPart };
				}
				else
				{
					array = new ToolPart[]
					{
						new MessageToolPart(WebPartPageResource.GetString("ListViewToolPartTitle"), WebPartPageResource.GetString("NoPersonalListViewToolPart")),
						webPartToolPart
					};
				}
				webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
			}
			else if (spwebPartManager == null || (spwebPartManager != null && spwebPartManager.IsAllowedToScript(this)))
			{
				array = new ToolPart[]
				{
					new ListViewToolPart(),
					webPartToolPart
				};
			}
			else
			{
				array = new ToolPart[] { webPartToolPart };
			}
			return array;
		}

		// Token: 0x0601CC3F RID: 117823 RVA: 0x009D0F74 File Offset: 0x009CF174
		private bool IsAllitemsViewofModeratedList()
		{
			this.EnsureListAndView(true);
			if (this.list != null && this.view != null)
			{
				bool enableModeration = this.list.EnableModeration;
				string moderationType = this.view.ModerationType;
				return enableModeration && (moderationType == null || moderationType.Length == 0);
			}
			return false;
		}

		// Token: 0x0601CC40 RID: 117824 RVA: 0x009D0FCC File Offset: 0x009CF1CC
		private string RenderUsageBar(string usageLabel, int percentage)
		{
			percentage = ((percentage < 0) ? 0 : ((percentage > 100) ? 100 : percentage));
			return string.Concat(new string[]
			{
				"<td width='40%' valign='center' align='right'>",
				usageLabel,
				"&nbsp;&nbsp;</td><td valign='center'><table width='100%' cellspacing='0' cellpadding='0' style='border: 1px solid black;'><tr><td width='",
				percentage.ToString(),
				"%' height='4px' bgcolor='#FFD000'></td><td width='",
				(100 - percentage).ToString(),
				"%'></td></tr><tr><td width='",
				percentage.ToString(),
				"%' height='4px' bgcolor='#E86060'></td><td width='",
				(100 - percentage).ToString(),
				"%'></td></tr></table></td>"
			});
		}

		// Token: 0x0601CC41 RID: 117825 RVA: 0x009D1064 File Offset: 0x009CF264
		private string RenderSolutionResourceStatus()
		{
			double maximumAllowedResourceUsage = this.web.Site.MaximumAllowedResourceUsage;
			double currentResourceUsage = this.web.Site.CurrentResourceUsage;
			double averageResourceUsage = this.web.Site.AverageResourceUsage;
			int num = (int)(currentResourceUsage * 100.0 / maximumAllowedResourceUsage + 0.5);
			int num2 = (int)(averageResourceUsage * 100.0 / maximumAllowedResourceUsage + 0.5);
			string @string = WebPartPageResource.GetString("CurrentResourceUsage");
			string string2 = WebPartPageResource.GetString("AverageResourceUsage", new object[] { SPUserCodeService.Local.ResourceUsageRetentionDays });
			return string.Concat(new string[]
			{
				"<table width='100%' style='border: 1px solid black; margin-top: 2px;'><tr><td><div>",
				WebPartPageResource.GetString("MaximumSolutionResourceUsage", new object[] { ((int)(maximumAllowedResourceUsage + 0.5)).ToString() }),
				"</div><br/><table width='80%'><tr>",
				this.RenderUsageBar(@string, num),
				"</tr><tr>",
				this.RenderUsageBar(string2, num2),
				"</tr></table><br/></td></tr></table>"
			});
		}

		// Token: 0x0601CC42 RID: 117826 RVA: 0x009D118C File Offset: 0x009CF38C
		private SPChunkedStringBuffer RenderView()
		{
			SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer();
			bool flag = this.ViewType == ViewType.Grid;
			string text = null;
			this.EnsureWeb();
			this.EnsureList();
			if (this.List != null && this.List.BaseTemplate == SPListTemplateType.SolutionCatalog)
			{
				if (this.List.ParentWeb != null && this.List.ParentWeb.CurrentUser != null && SPUserSolution.CurrentUserCanActivateSolution(this.list.ParentWeb.Site, false))
				{
					SPPageContentManager.RegisterStartupScript(this.Page, typeof(ListViewWebPart), "SPUserCanManageSolutions", "\n window.SPUserCanManageSolutions=true; \n");
				}
				spchunkedStringBuffer.Append(this.RenderSolutionResourceStatus());
			}
			Utility.SetAcceptHeaderVars(this.web, this.Context, new Utility.EnsureWebDelegate(this.EnsureWeb));
			string originalString = SPAlternateUrl.ContextUri.OriginalString;
			if (this.Page != null && this.Page.IsPostBack && !SPTreeView.TreeNodeWasClicked)
			{
				if (this.FilterString == null || (this.FilterString.Length == 0 && this.ViewState["filterstring"] != null))
				{
					this.FilterString = (string)this.ViewState["filterstring"];
				}
				if (this.ViewState["selectedid"] != null)
				{
					this.SelectedID = (string)this.ViewState["selectedid"];
				}
				if (this.ViewState["InstanceID"] != null)
				{
					text = (string)this.ViewState["InstanceID"];
					this.web.Request.SetVar(originalString, "InstanceID", text);
				}
				if (this.ViewState["RootFolder"] != null)
				{
					this.rootFolder = (string)this.ViewState["RootFolder"];
				}
				if (this.ViewState["FolderCTID"] != null)
				{
					this.folderCtId = (string)this.ViewState["FolderCTID"];
				}
			}
			if (flag)
			{
				this.EnsureListAndView(true);
			}
			if (!this.AmOnListViewPage && !this.renderingForDesign)
			{
				this.web.Request.SetVar(originalString, "GridSwitch", "Unavailable");
			}
			if (this.view != null && this.view.TabularView && this.view.ViewStyleSupportsCbx && this.web.UIVersion > 3)
			{
				this.web.Request.SetVar(originalString, "TabularView", "1");
			}
			else
			{
				this.web.Request.SetVar(originalString, "TabularView", "0");
			}
			this.web.Request.SetVar(originalString, "MasterVersion", this.web.UIVersion.ToString(CultureInfo.InvariantCulture));
			if (this.groupString != null)
			{
				this.web.Request.SetVar(originalString, "GroupString", this.groupString);
				this.web.Request.SetVar(originalString, "ClientCallback", "1");
			}
			this.web.Request.SetVar(originalString, "WebPartID", this.ID);
			string text2 = text;
			string text3 = this.SelectedID;
			string filterString = this.FilterString;
			string text4 = this.paged;
			string text5 = this.pagedPrev;
			string text6 = this.rootFolder;
			string text7 = this.folderCtId;
			StringBuilder stringBuilder = null;
			int num = 0;
			if (this.list != null)
			{
				this.list.SetViewRenderQueryParameters(this.Context, originalString, this.web, this.ListName, this.ViewGuid, this.view, flag, ref text2, ref text3, ref filterString, ref text6, ref text7, ref text4, ref text5, ref stringBuilder, ref num);
			}
			if (this.groupString != null && this.Context != null && SPRequestParameterUtility.IsNotNull(this.Context.Request) && SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "Filter", "1", StringComparison.Ordinal))
			{
				this.web.Request.SetVar(originalString, "Filter", null);
			}
			SPContext spcontext = null;
			if (!string.IsNullOrEmpty(text6))
			{
				this.EnsureListAndView(false);
				if (this.list != null && this.view != null)
				{
					spcontext = SPContext.GetContext(this.Context, this.view.ID, this.list.ID, base.Web);
					spcontext.ViewContext.RootFolder = text6;
				}
			}
			if (this.list != null && this.list.ContentTypesEnabled && !string.IsNullOrEmpty(text7))
			{
				this.EnsureListAndView(false);
				SPContentTypeId contentTypeId = this.view.ContentTypeId;
				SPContentTypeId spcontentTypeId = new SPContentTypeId(text7);
				if (spcontext != null)
				{
					spcontext.ViewContext.FolderContentTypeId = spcontentTypeId;
				}
				if (contentTypeId != SPBuiltInContentTypeId.System && contentTypeId != spcontentTypeId)
				{
					SPView defaultViewForContentType = this.list.GetDefaultViewForContentType(spcontentTypeId);
					if (this.view.ID != defaultViewForContentType.ID)
					{
						if (base.RenderMode == RenderMode.Design || base.RenderMode == RenderMode.Preview)
						{
							return new SPChunkedStringBuffer(string.Empty);
						}
						string text8 = null;
						if (!string.IsNullOrEmpty(text6))
						{
							StringBuilder stringBuilder2 = new StringBuilder();
							stringBuilder2.Append("RootFolder=");
							stringBuilder2.Append(SPEncode.UrlEncode(text6));
							stringBuilder2.Append("&FolderCTID=");
							stringBuilder2.Append(SPEncode.UrlEncode(text7));
							text8 = stringBuilder2.ToString();
						}
						string text9 = defaultViewForContentType.ParentList.Lists.Web.Url + "/" + defaultViewForContentType.Url;
						SPUtility.Redirect(text9, SPRedirectFlags.Default, this.Context, text8);
					}
				}
			}
			if (text2 != null)
			{
				this.ViewState["InstanceID"] = text2;
			}
			if (text3 != null)
			{
				this.selectedID = text3;
				this.ViewState["selectedid"] = this.selectedID;
			}
			if (text4 != null)
			{
				this.paged = text4;
			}
			if (text5 != null)
			{
				this.pagedPrev = text5;
			}
			if (text6 != null)
			{
				this.rootFolder = text6;
				this.ViewState["RootFolder"] = this.rootFolder;
			}
			if (text7 != null)
			{
				this.folderCtId = text7;
				this.ViewState["FolderCTID"] = this.folderCtId;
			}
			if (stringBuilder != null)
			{
				if (this.pagingTokens == null)
				{
					this.pagingTokens = new StringBuilder();
				}
				this.pagingTokens.Append(stringBuilder.ToString());
			}
			if (filterString.Length > 0)
			{
				this.FilterString = filterString;
			}
			if (!string.IsNullOrEmpty(this.ConnectionFilterString))
			{
				SPList.SetServerVariables(this.web, originalString, this.ConnectionFilterString, num);
			}
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.ListName);
			bool flag2 = false;
			bool flag3 = false;
			if (this.ViewType == ViewType.Gantt)
			{
				try
				{
					this.EnsureChildControls();
					if (this.ganttControl != null && this.ganttControl.RequiresData)
					{
						this.EnsureListAndView(true);
						bool flag4 = SPContext.GetContext(this.Context).Web.UIVersion >= 4;
						SPQuery spquery = new SPQuery();
						spquery.DatesInUtc = flag4;
						if (!string.IsNullOrEmpty(this.rootFolder))
						{
							if (!SPKillSwitch.IsActivated(XsltListViewWebPart.DecodedUrlKillSwitch, "8/28/2016", "Use decoded Url"))
							{
								spquery.Folder = new SPFolder(this.web, SPResourcePath.FromDecodedUrlUnsafe(this.rootFolder, false), true, Guid.Empty);
							}
							else
							{
								spquery.Folder = new SPFolder(this.web, this.rootFolder, true);
							}
						}
						bool flag5 = !string.IsNullOrEmpty(this.HtmlSchemaXmlNoFetch);
						if (flag5)
						{
							spquery.ViewXml = this.HtmlSchemaXmlNoFetch;
							flag5 = true;
						}
						HttpContext httpContext = HttpContext.Current;
						if (httpContext != null && SPRequestParameterUtility.IsNotNull(httpContext.Request))
						{
							string value = SPRequestParameterUtility.GetValue<string>(httpContext.Request, "InstanceID", SPRequestParameterSource.QueryStringValues);
							string text10 = SPRequestParameterUtility.TryGetValueCheckType<Guid>(httpContext.Request, "View", SPRequestParameterSource.QueryStringValues);
							if (value != null && text10 == this.ViewGuid && value.Length == 1 && !string.IsNullOrEmpty(value) && SPUtility.StsCompareStrings(value, "ALL"))
							{
								spquery.MeetingInstanceId = -1;
							}
						}
						string text11 = (flag5 ? null : this.ViewGuid);
						SPListItemCollection splistItemCollection;
						if (flag4)
						{
							splistItemCollection = new SPListItemCollection(this.list, spquery, text11);
						}
						else
						{
							splistItemCollection = new SPListItemCollection(this.list, spquery, text11, base.Qualifier);
						}
						this.dataTable = splistItemCollection.GetDataTableCore(flag4 ? DataTableFetchOptions.ForGridSerializer : DataTableFetchOptions.None);
						this.fetchedDataTable = true;
						spchunkedStringBuffer = (flag4 ? new SPChunkedStringBuffer(string.Empty) : splistItemCollection.GetRenderedView());
						this.ganttControl.DataSourceItemCollection = splistItemCollection;
						this.ganttControl.DataSource = this.dataTable;
					}
					this.bNeedToRenderECBItems = true;
					goto IL_0939;
				}
				catch (SPQueryThrottledException ex)
				{
					string text12 = SPUtility.ThrottleErrorMessage(this.web, this.list, ex);
					return new SPChunkedStringBuffer(text12);
				}
				catch (NullReferenceException)
				{
					if (this.list == null)
					{
						return new SPChunkedStringBuffer(SPResource.GetString("RequestAccessMessage1", new object[0]));
					}
					goto IL_0939;
				}
			}
			this.web.Request.SetVar(originalString, "HtmlViewFieldsOnly", "1");
			SPChunkedStringCallback spchunkedStringCallback = new SPChunkedStringCallback(spchunkedStringBuffer);
			this.web.Request.RenderViewAsHtml(originalString, this.ListName, this.ViewGuid, this.HtmlSchemaXmlNoFetch, base.Qualifier, spchunkedStringCallback, out flag2, out flag3);
			this.bNeedToRenderECBItems = true;
			IL_0939:
			if (flag2)
			{
				base.Caption = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SharedListCaption"));
			}
			this.ViewState["filterstring"] = this.FilterString;
			this.ViewState["oldfilterstring"] = this.FilterString;
			return spchunkedStringBuffer;
		}

		// Token: 0x0601CC43 RID: 117827 RVA: 0x009D1B50 File Offset: 0x009CFD50
		private void SetServerVariables(string url, string QueryString)
		{
			SPList.SetServerVariables(this.web, url, QueryString);
		}

		// Token: 0x0601CC44 RID: 117828 RVA: 0x009D1B60 File Offset: 0x009CFD60
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public static bool RestrictedTemplateType(SPListTemplateType template)
		{
			return template == SPListTemplateType.Survey || template == SPListTemplateType.PictureLibrary || template == SPListTemplateType.ListTemplateCatalog || template == SPListTemplateType.SolutionCatalog || template == SPListTemplateType.WebTemplateCatalog || template == SPListTemplateType.WebPartCatalog || template == SPListTemplateType.DataSources || template == SPListTemplateType.MeetingUser || template == SPListTemplateType.TextBox || template == SPListTemplateType.Meetings || template == SPListTemplateType.UserInformation;
		}

		// Token: 0x0601CC45 RID: 117829 RVA: 0x009D1BAF File Offset: 0x009CFDAF
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public static bool RestrictedTemplateType(SPList list)
		{
			return list != null && (list.RestrictedTemplateList || ListViewWebPart.RestrictedTemplateType(list.BaseTemplate));
		}

		// Token: 0x0601CC46 RID: 117830 RVA: 0x009D1BCC File Offset: 0x009CFDCC
		internal static SPViewFlags ViewTypeFlagsFromViewType(string viewType)
		{
			SPViewFlags spviewFlags = SPViewFlags.Html;
			if (viewType != null && viewType.Length > 0)
			{
				if (string.Compare(viewType, "GRID", false, CultureInfo.InvariantCulture) == 0)
				{
					spviewFlags |= SPViewFlags.Grid;
				}
				else if (string.Compare(viewType, "CHART", false, CultureInfo.InvariantCulture) == 0)
				{
					spviewFlags |= SPViewFlags.Chart;
				}
				else if (string.Compare(viewType, "CALENDAR", false, CultureInfo.InvariantCulture) == 0)
				{
					spviewFlags |= SPViewFlags.Calendar;
				}
				else if (string.Compare(viewType, "GANTT", false, CultureInfo.InvariantCulture) == 0)
				{
					spviewFlags |= SPViewFlags.Gantt;
				}
				else if (string.Compare(viewType, "RECURRENCE", false, CultureInfo.InvariantCulture) == 0)
				{
					spviewFlags |= SPViewFlags.Html;
				}
			}
			return spviewFlags;
		}

		// Token: 0x0601CC47 RID: 117831 RVA: 0x009D1C80 File Offset: 0x009CFE80
		internal void ShowSelectFieldInView()
		{
			this.EnsureListAndView(true);
			if (this.view != null)
			{
				try
				{
					this.view.ViewFields.Add("SelectTitle", true);
					this.SchemaXml = this.view.HtmlSchemaXml;
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x0601CC48 RID: 117832 RVA: 0x009D1CD8 File Offset: 0x009CFED8
		private bool UseSchemaXmlToolbar()
		{
			if (this.useSchemaXmlToolbarInitialized)
			{
				return this.useSchemaXmlToolbar;
			}
			this.EnsureListAndView(false);
			if (this.list != null && this.view != null && (this.view.UseSchemaXmlToolbar || (this.view.ToolbarType != "Standard" && this.view.ToolbarType != "ShowToolbar")))
			{
				this.useSchemaXmlToolbar = true;
			}
			this.useSchemaXmlToolbarInitialized = true;
			return this.useSchemaXmlToolbar;
		}

		// Token: 0x0601CC49 RID: 117833 RVA: 0x009D1D5C File Offset: 0x009CFF5C
		private string GetScriptForOnError()
		{
			return "\r\nfunction ExpGroupOnError(message, context) {\r\nalert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(WebPartPageResource.GetString("ExpGroupCallbackError")) + "');\r\n}";
		}

		// Token: 0x0601CC4A RID: 117834 RVA: 0x009D1D89 File Offset: 0x009CFF89
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaiseCallbackEvent(string eventArgument)
		{
			this._eventArgument = eventArgument;
		}

		// Token: 0x0601CC4B RID: 117835 RVA: 0x009D1D92 File Offset: 0x009CFF92
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetCallbackResult()
		{
			return this.InvokeCallbackEvent(this._eventArgument);
		}

		// Token: 0x0601CC4C RID: 117836 RVA: 0x009D1DA0 File Offset: 0x009CFFA0
		private string InvokeCallbackEvent(string eventArgument)
		{
			if (!string.IsNullOrEmpty(eventArgument))
			{
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(eventArgument);
				if (nameValueCollection != null)
				{
					string text = nameValueCollection["GroupString"];
					if (!string.IsNullOrEmpty(text))
					{
						string text2 = SPHttpUtility.UrlKeyValueEncode(text);
						string[] array = text2.Split(new char[] { '|' });
						this.groupString = array[0];
						if (array.Length > 1)
						{
							this.FilterString = array[1];
						}
					}
					this.ConnectionFilterString = nameValueCollection["ConnectionFilterString"];
				}
			}
			return this.RenderView().ToString();
		}

		// Token: 0x0601CC4D RID: 117837 RVA: 0x009D1E34 File Offset: 0x009D0034
		private void InitGroupByStatePreservation()
		{
			this.AddScriptToBodyOnLoad("ExpGroupOnPageLoad");
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				string text = "expGroupSeparateQueues";
				if (this.Page.ClientScript.IsClientScriptBlockRegistered(typeof(ListViewWebPart), text))
				{
					return;
				}
				string text2 = "\r\ng_ExpGroupSeparateQueuesGlobal = true;\r\n";
				this.Page.ClientScript.RegisterClientScriptBlock(typeof(ListViewWebPart), text, text2, true);
			}
		}

		// Token: 0x0601CC4E RID: 117838 RVA: 0x009D1E9C File Offset: 0x009D009C
		private void AddScriptToBodyOnLoad(string functionName)
		{
			string text = "onLoadCall" + functionName;
			if (SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(ListViewWebPart), text))
			{
				return;
			}
			string text2 = string.Concat(new object[] { "\r\nif (typeof(_spBodyOnLoadFunctionNames) != \"undefined\") {\r\nif (_spBodyOnLoadFunctionNames != null) {\r\n_spBodyOnLoadFunctionNames.push(", '"', functionName, '"', ");\r\n}\r\n}" });
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ListViewWebPart), text, text2);
		}

		// Token: 0x0601CC4F RID: 117839 RVA: 0x009D1F1C File Offset: 0x009D011C
		internal void SetupViewSchema(bool useSummary)
		{
			string text = null;
			string text2 = null;
			SPList splist = base.WebPartManager.Web.Lists.ItemByInternalName(this.ListName);
			if (this.AppropriateBaseViewId == 0)
			{
				if (useSummary)
				{
					SPView spview = splist.GetUncustomizedViewByBaseViewId(0);
					text = spview.HtmlSchemaXml;
					text2 = spview.Url;
				}
				else
				{
					for (int i = 0; i < splist.Views.Count; i++)
					{
						SPView spview = splist.Views[i];
						if (!spview.Hidden && spview.BaseViewID == "0")
						{
							text = spview.HtmlSchemaXml;
							text2 = spview.Url;
							break;
						}
					}
				}
			}
			if (text == null)
			{
				SPView defaultView = splist.DefaultView;
				if (defaultView != null)
				{
					defaultView.DefaultView = false;
				}
				if (defaultView == null || defaultView.EditorModified)
				{
					base.WebPartManager.Web.Request.GetUncustomizedDefaultView(base.WebPartManager.Web.Url, splist.InternalName, out text);
				}
				else
				{
					text = defaultView.HtmlSchemaXml;
					text2 = defaultView.Url;
				}
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			this.SchemaXml = new SPView(splist.Views, xmlDocument)
			{
				InternalName = Guid.NewGuid().ToString(),
				Hidden = true,
				Title = "",
				DefaultView = false
			}.HtmlSchemaXml;
			if (text2 != null && text2.Length > 0)
			{
				this.TitleUrl = base.WebPartManager.Web.GetFullUrlFromUrl(text2, false, false).ToString();
			}
		}

		// Token: 0x04017F89 RID: 98185
		internal const string ContentTypeConverterEnableNamespaceUri = "http://schemas.microsoft.com/sharepoint/v3/contenttype/transformers";

		// Token: 0x04017F8A RID: 98186
		internal const string TransformerDisabledNodeName = "ExcludedTransformers";

		// Token: 0x04017F8B RID: 98187
		internal const string TransformerGuidNodeName = "Transformer";

		// Token: 0x04017F8C RID: 98188
		internal const string TransformerGuidAttributeName = "Guid";

		// Token: 0x04017F8D RID: 98189
		private const char CtNameSeparator = '|';

		// Token: 0x04017F8E RID: 98190
		public const string ViewFieldsOnlyParameter = "HtmlViewFieldsOnly";

		// Token: 0x04017F8F RID: 98191
		private const int ListDoesNotExistExceptionErrorCode = -2130575322;

		// Token: 0x04017F90 RID: 98192
		public const string DatasheetViewParameter = "ShowInGrid";

		// Token: 0x04017F91 RID: 98193
		public const string RootFolderParameter = "RootFolder";

		// Token: 0x04017F92 RID: 98194
		public const string FolderCTIDParameter = "FolderCTID";

		// Token: 0x04017F93 RID: 98195
		public const string TopicsViewParameter = "TopicsView";

		// Token: 0x04017F94 RID: 98196
		public const string PagedParameter = "Paged";

		// Token: 0x04017F95 RID: 98197
		public const string PagedIDParameter = "p_ID";

		// Token: 0x04017F96 RID: 98198
		public const string ListViewPageUrlParameter = "ListViewPageUrl";

		// Token: 0x04017F97 RID: 98199
		private string message;

		// Token: 0x04017F98 RID: 98200
		private SPChunkedStringBuffer htmlView;

		// Token: 0x04017F99 RID: 98201
		private bool viewTypeDetermined;

		// Token: 0x04017F9A RID: 98202
		private bool needData = true;

		// Token: 0x04017F9B RID: 98203
		private bool fetchedDataTable;

		// Token: 0x04017F9C RID: 98204
		private bool? _amOnListViewPage;

		// Token: 0x04017F9D RID: 98205
		private bool? _amOnFormPage;

		// Token: 0x04017F9E RID: 98206
		private bool amStaticWebPart;

		// Token: 0x04017F9F RID: 98207
		private bool renderingForDesign;

		// Token: 0x04017FA0 RID: 98208
		private int interfacesRegistered;

		// Token: 0x04017FA1 RID: 98209
		private int totalConnections;

		// Token: 0x04017FA2 RID: 98210
		private int serverConnections;

		// Token: 0x04017FA3 RID: 98211
		private int clientConnections;

		// Token: 0x04017FA4 RID: 98212
		private ArrayList interfaces = new ArrayList();

		// Token: 0x04017FA5 RID: 98213
		private ListViewRowProviderInterface rowProvider;

		// Token: 0x04017FA6 RID: 98214
		private ListViewListProviderInterface listProvider;

		// Token: 0x04017FA7 RID: 98215
		private ListViewFilterConsumerInterface filterConsumer;

		// Token: 0x04017FA8 RID: 98216
		private string listDataXML;

		// Token: 0x04017FA9 RID: 98217
		private string listSchemaXML;

		// Token: 0x04017FAA RID: 98218
		private string htmlSchemaXML;

		// Token: 0x04017FAB RID: 98219
		private string viewSchemaXML;

		// Token: 0x04017FAC RID: 98220
		private string rootFolder;

		// Token: 0x04017FAD RID: 98221
		private string folderCtId;

		// Token: 0x04017FAE RID: 98222
		private string paged;

		// Token: 0x04017FAF RID: 98223
		private string pagedPrev;

		// Token: 0x04017FB0 RID: 98224
		private StringBuilder pagingTokens;

		// Token: 0x04017FB1 RID: 98225
		private string listWeb;

		// Token: 0x04017FB2 RID: 98226
		private SPList list;

		// Token: 0x04017FB3 RID: 98227
		private SPView view;

		// Token: 0x04017FB4 RID: 98228
		private SPWeb web;

		// Token: 0x04017FB5 RID: 98229
		private string messageObjectFailure;

		// Token: 0x04017FB6 RID: 98230
		private string messageInEditMode;

		// Token: 0x04017FB7 RID: 98231
		private DataTable dataTable;

		// Token: 0x04017FB8 RID: 98232
		private string selectedID;

		// Token: 0x04017FB9 RID: 98233
		private ChartViewWebPart chartviewwebpart;

		// Token: 0x04017FBA RID: 98234
		private Gantt ganttControl;

		// Token: 0x04017FBB RID: 98235
		private SPCalendarView calendarControl;

		// Token: 0x04017FBC RID: 98236
		private bool bFullBlownView;

		// Token: 0x04017FBD RID: 98237
		private bool bNeedToRenderECBItems;

		// Token: 0x04017FBE RID: 98238
		internal static readonly string layoutBottom = "</dIV>";

		// Token: 0x04017FBF RID: 98239
		internal static readonly string layoutTop = "<dIV width=\"100%\">";

		// Token: 0x04017FC0 RID: 98240
		internal static readonly string toolbarMethods = "\nfunction _WPQ_ShowHideTaskPane() \n{ \n  CoreInvoke('GCShowHideTaskPane', document.|1 );\n} \n\nfunction _WPQ_ShowHideTotalsRow() \n{ \n  CoreInvoke('GCShowHideTotalsRow', document.|1 );\n} \n\nfunction _WPQ_Refresh() \n{ \n  CoreInvoke('GCRefresh', document.|1 );\n} \n\nfunction _WPQ_GridNewRow() \n{ \n  CoreInvoke('GCGridNewRow', document.|1 );\n  CoreInvoke('GCActivateAndFocus',document.|1);\n} \n\nfunction _WPQ_AddColumn() \n{ \n  CoreInvoke('GCAddNewColumn', document.|1 , \"|2\" );\n} \n\nfunction _WPQ_ChangeColumn() \n{ \n  CoreInvoke('GCEditDeleteColumn', document.|1 , \"|2\" );\n} \nfunction _WPQ_GridNewFolder() \n{ \n  CoreInvoke('GCNewFolder', document.|1 );\n} \n\n";

		// Token: 0x04017FC1 RID: 98241
		internal static readonly string resizeMethods = "if (document.|1) \nAttachEvent('resize', function(){\nCoreInvoke('GCOnResizeGridControl',document.|1);\n}, document.|1);\nAttachEvent('resize', function() {\nCoreInvoke('GCWindowResize',document.|1);\n}, window);\n\n function _spBodyOnLoad()\n {\n     CoreInvoke('GCWindowResize',document.|1);\n     CoreInvoke('GCActivateAndFocus',document.|1);\n }\n\nAttachEvent('readystatechange', function() {\n if (document.readyState == \"complete\") \n {\n     if (TestGCObject(document.|1)) \n     { \n         CoreInvoke('GCActivateAndFocus',document.|1);\n     } \n     else \n      { \n         CoreInvoke('GCNavigateToNonGridPage'); \n     } \n }\n}, document);\n";

		// Token: 0x04017FC2 RID: 98242
		internal static readonly string gridSentinelKey = "GridViewSentinel";

		// Token: 0x04017FC3 RID: 98243
		internal static readonly string gridSentinelScript = "\n var bGridViewPresent = true;\n";

		// Token: 0x04017FC4 RID: 98244
		internal static string strDocConvScriptBlockName = "DocConvScriptBlock";

		// Token: 0x04017FC5 RID: 98245
		private string groupString;

		// Token: 0x04017FC6 RID: 98246
		private Exception m_listMissingException;

		// Token: 0x04017FC7 RID: 98247
		private Guid webId = Guid.Empty;

		// Token: 0x04017FC8 RID: 98248
		private string listControlName;

		// Token: 0x04017FC9 RID: 98249
		private string viewguid;

		// Token: 0x04017FCA RID: 98250
		private string connectionFilter;

		// Token: 0x04017FCB RID: 98251
		private string filterstring;

		// Token: 0x04017FCC RID: 98252
		private string listName;

		// Token: 0x04017FCD RID: 98253
		private Guid listId = Guid.Empty;

		// Token: 0x04017FCE RID: 98254
		private int baseViewId;

		// Token: 0x04017FCF RID: 98255
		private PAGETYPE pageType = PAGETYPE.PAGE_NORMALVIEW;

		// Token: 0x04017FD0 RID: 98256
		private ViewType originalviewType = ViewType.Html;

		// Token: 0x04017FD1 RID: 98257
		private ViewType viewtype = ViewType.Html;

		// Token: 0x04017FD2 RID: 98258
		private SPViewFlags viewFlags = SPViewFlags.Html;

		// Token: 0x04017FD3 RID: 98259
		private ViewToolBar m_toolbar;

		// Token: 0x04017FD4 RID: 98260
		private bool useSchemaXmlToolbar;

		// Token: 0x04017FD5 RID: 98261
		private bool useSchemaXmlToolbarInitialized;

		// Token: 0x04017FD6 RID: 98262
		private string _eventArgument;
	}
}
