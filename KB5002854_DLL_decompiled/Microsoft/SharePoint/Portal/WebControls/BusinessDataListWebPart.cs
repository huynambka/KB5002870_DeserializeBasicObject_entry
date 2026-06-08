using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:BusinessDataListWebPart")]
public class BusinessDataListWebPart : BusinessDataWebPart, ICallbackEventHandler, IEntityInstanceProvider, ITrackingPersonalizable
{
	private class ActionBarTemplate : ITemplate
	{
		private BusinessDataListWebPart owner;

		private IEntity entity;

		public ActionBarTemplate(BusinessDataListWebPart owner, IEntity entity)
		{
			this.owner = owner;
			this.entity = entity;
		}

		public void InstantiateIn(Control container)
		{
			if (container != null)
			{
				INamedActionDictionary actions = ((IDataClass)entity).GetActions();
				ActionsMenu actionsMenu = new ActionsMenu(owner, actions);
				((ToolBarMenuButton)actionsMenu).Text = StringResourceManager.GetString((LocStringId)6135);
				container.Controls.Add((Control)(object)actionsMenu);
			}
		}
	}

	private class ActionsMenu : ToolBarMenuButton
	{
		private BusinessDataListWebPart owner;

		private INamedActionDictionary actions;

		public ActionsMenu(BusinessDataListWebPart owner, INamedActionDictionary actions)
		{
			this.owner = owner;
			this.actions = actions;
		}

		protected override void AddMenuItems()
		{
			List<string> list = new List<string>(((IReadOnlyDictionary<string, IAction>)(object)actions).Keys);
			list.Sort();
			bool flag = false;
			foreach (string item in list)
			{
				IAction val = ((IReadOnlyDictionary<string, IAction>)(object)actions)[item];
				INamedActionParameterDictionary actionParameters = val.GetActionParameters();
				if (((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)actionParameters).Count == 0)
				{
					string actionRedirectUrl = BdcUtility.GetActionRedirectUrl(owner, item, null);
					MenuItemTemplate val2 = ((ToolBarMenuButton)this).AddMenuItem(((IMetadataStruct)val).Id.ToString(CultureInfo.InvariantCulture), BdcUtility.GetLocalizedName((IMetadataObject)(object)val), BdcUtility.GetMappedUrl(val.ImageUrl), (string)null, val.IsOpenedInNewWindow ? null : actionRedirectUrl, val.IsOpenedInNewWindow ? ("window.open('" + WCUtil.EcmaText(actionRedirectUrl) + "'); return false;") : null);
					val2.UseShortId = false;
					flag = true;
				}
			}
			if (!flag)
			{
				MenuItemTemplate val3 = ((ToolBarMenuButton)this).AddMenuItem("NoActions", WCUtil.Text(htmlEncode: false, (LocStringId)6120), (string)null, (string)null, (string)null, "return false;");
				val3.UseShortId = false;
			}
		}
	}

	private class ActionBarRightTemplate : ITemplate
	{
		private BusinessDataListWebPart webpart;

		public ActionBarRightTemplate(BusinessDataListWebPart webpart)
		{
			this.webpart = webpart;
		}

		public void InstantiateIn(Control container)
		{
			if (container != null)
			{
				Literal literal = (Literal)((Control)(object)webpart).FindControl("PagerControl");
				if (literal != null)
				{
					literal.Parent.Controls.Remove(literal);
					container.Controls.Add(literal);
				}
			}
		}
	}

	private const int LatestVersion = 1;

	private const string FILTERNAMECONTROLID = "BdwpFilterName";

	private const string OPERATORCONTROLID = "BdwpOperatorName";

	private const string FILTERVALUECONTROLID = "BdwpFilterValue";

	private const string FILTERFINDCONTROLID = "BdwpFilterFind";

	private const string FILTERDELETECONTROLID = "BdwpDeleteFind";

	private const string FILTERADDLINKID = "BdwpFilterAddLink";

	private const string FILTERFINDLINKID = "BdwpFilterFindLink";

	private const string ItemProviderConnectionPointID = "BDWP Row";

	private const string HideByDefaultProperty = "HideInListWebPartByDefault";

	private const string CLICKTHROUGHURL = "ClickThroughUrl";

	private const string FIELDLABEL = "FilterField";

	private const string VALUELABEL = "FilterValue";

	internal const string DefaultParameterBindingsString = "<ParameterBinding Name=\"dvt_fieldsort\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_sortfield\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_sortdir\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_sorttype\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_filterfield\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_filterval\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_filtertype\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_firstrow\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_nextpagedata\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_apos\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"filterParam\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_1_form_selectkey\" Location=\"Postback;Connection\"/>";

	private bool hasConsumers;

	private UserProfile currentUserProfile;

	private View view;

	private string finderName;

	private IList<IFilter> currentFilterCollection;

	private Dictionary<string, string> filterData = new Dictionary<string, string>();

	private Dictionary<string, string> queryData = new Dictionary<string, string>();

	private IEntityInstance selectedSpecificFinderItem;

	private static string[] CTLPREFIXES = new string[3] { "BdwpFilterName", "BdwpOperatorName", "BdwpFilterValue" };

	private Table filterTable;

	private Table buttonTable;

	private PostbackLink filterFindLink;

	private MenuTemplate actionsMenuTemplate;

	private IList<LiteralControl> filterRowButtons = new List<LiteralControl>();

	private IList<DropDownList> filterDropDowns = new List<DropDownList>();

	private IList<DropDownList> operatorDropDowns = new List<DropDownList>();

	private IList<TextBox> filterValues = new List<TextBox>();

	protected bool hasConnectedQueryProviders;

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string FinderName
	{
		get
		{
			return finderName;
		}
		set
		{
			finderName = value;
		}
	}

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	[TypeConverter(typeof(ViewConverter))]
	[WebBrowsable(false)]
	public View View
	{
		get
		{
			return view;
		}
		set
		{
			view = value;
		}
	}

	protected bool FindHasBeenClicked
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["FindHasBeenClicked"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			((Control)(object)this).ViewState["FindHasBeenClicked"] = value;
		}
	}

	internal static string UserProfileQueryPrefix => StringResourceManager.GetString((LocStringId)6612);

	private IList<Filter> UserFilters
	{
		get
		{
			IList<Filter> list = (IList<Filter>)((Control)(object)this).ViewState["UserFilters"];
			if (list == null)
			{
				list = new List<Filter>();
				((Control)(object)this).ViewState["UserFilters"] = list;
			}
			return list;
		}
	}

	private UserProfile CurrentUserProfile
	{
		get
		{
			if (currentUserProfile == null)
			{
				ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
				currentUserProfile = profileLoader.GetUserProfile();
			}
			return currentUserProfile;
		}
	}

	public bool TracksChanges
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	protected virtual string ReasonForDisablingDataSource => StringResourceManager.GetString((LocStringId)6171);

	private string OnKeyDownForText => ((Control)(object)this).ClientID + "_onKeyDownForText";

	private IList<IFilter> CurrentFilterCollection
	{
		get
		{
			if (currentFilterCollection == null)
			{
				currentFilterCollection = new List<IFilter>();
				IMethodInstance methodInstanceToExecute = GetMethodInstanceToExecute();
				if (methodInstanceToExecute != null)
				{
					foreach (IFilter item in (IEnumerable<IFilter>)methodInstanceToExecute.GetFilters())
					{
						if (BdcUtility.CheckPropertyValue((IMetadataObject)(object)item.FilterDescriptor, "IsDefault", typeof(bool), true))
						{
							currentFilterCollection.Insert(0, item);
						}
						else
						{
							currentFilterCollection.Add(item);
						}
					}
				}
			}
			return currentFilterCollection;
		}
	}

	public IEntity SelectedConsumerEntity => base.BdcEntity;

	public BusinessDataListWebPart()
	{
		((DataFormWebPart)this).XslLink = null;
		base.SerializedVersion = 1;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void EnsureInterfaces()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void BeginLoad()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void BeginSave()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void EndLoad()
	{
		PerformUpgrades();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void EndSave()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		List<ToolPart> list = new List<ToolPart>(((DataFormWebPart)this).GetToolParts());
		list.Insert(0, (ToolPart)(object)new BusinessDataListToolPart());
		return list.ToArray();
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		argList.AddParameter("PreviousLinkText", string.Empty, (object)StringResourceManager.GetString((LocStringId)6162));
		argList.AddParameter("NextLinkText", string.Empty, (object)StringResourceManager.GetString((LocStringId)6163));
		argList.AddParameter("EditViewText", string.Empty, (object)StringResourceManager.GetString((LocStringId)6164));
		argList.AddParameter("AscendingText", string.Empty, (object)StringResourceManager.GetString((LocStringId)6165));
		argList.AddParameter("DescendingText", string.Empty, (object)StringResourceManager.GetString((LocStringId)6166));
		argList.AddParameter("OpenMenuToolTip", string.Empty, (object)StringResourceManager.GetString((LocStringId)6136));
		argList.AddParameter("SelectionRadioButtonToolTip", string.Empty, (object)StringResourceManager.GetString((LocStringId)6137));
		if (base.BdcEntity != null)
		{
			argList.AddParameter("DataTableSummary", string.Empty, (object)string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)6140), new object[2]
			{
				((IDataClass)base.BdcEntity).Namespace,
				((IMetadataStruct)base.BdcEntity).Name
			}));
		}
		bool flag = false;
		if (((Control)(object)this).DesignMode)
		{
			flag = true;
		}
		else if (((WebPart)(object)this).Zone == null)
		{
			flag = false;
		}
		else
		{
			WebPartManager webPartManager = ((WebPart)(object)this).WebPartManager;
			if (webPartManager == null)
			{
				webPartManager = WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
			}
			flag = webPartManager.DisplayMode.AllowPageDesign;
		}
		if (flag)
		{
			argList.AddParameter("IsEditViewVisible", string.Empty, (object)"true");
		}
		else
		{
			argList.AddParameter("IsEditViewVisible", string.Empty, (object)string.Empty);
		}
		base.ModifyXsltArgumentList(argList);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		if (string.IsNullOrEmpty(((DataFormWebPart)this).ParameterBindings))
		{
			((DataFormWebPart)this).ParameterBindings = "<ParameterBinding Name=\"dvt_fieldsort\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_sortfield\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_sortdir\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_sorttype\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_filterfield\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_filterval\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_filtertype\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_firstrow\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_nextpagedata\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_apos\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"filterParam\" Location=\"Postback;Connection\"/><ParameterBinding Name=\"dvt_1_form_selectkey\" Location=\"Postback;Connection\"/>";
		}
		base.OnInit(e);
		PerformUpgrades();
	}

	protected override bool ShouldEnableDataSource()
	{
		bool result = false;
		if (View != null && (!FindHasBeenClicked || (!HasDuplicateFilters() && !HasEmptyFilters())))
		{
			if (UserFilters.Count != 0 && FindHasBeenClicked)
			{
				result = true;
			}
			else if (View.QueryValues.Count != 0 || View.RetrieveAllItems || hasConnectedQueryProviders)
			{
				result = true;
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			if (!FindHasBeenClicked && ShouldShowFilterTable())
			{
				SetUserFiltersFromView();
			}
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "QueryTableScripts", GetQueryTableScripts());
			SPPageContentManager.RegisterClientScriptInclude((Control)((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "ActionsMenuScripts", "/" + SPUtility.ContextLayoutsFolder + "/wssactionmenu.js");
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "BDC_ActionsMenuProxyPageWebUrl", SPContext.Current.Web.Url);
			if (renderLongRunningUI && base.ShouldDisplayAnimationInRuntime)
			{
				base.OnPreRender(e);
				return;
			}
			if (!AllPropertiesSet())
			{
				base.OnPreRender(e);
				return;
			}
			if (hasConsumers)
			{
				((DataFormWebPart)this).ParameterValues.Collection["dvt_1_automode"] = "1";
			}
			else
			{
				((DataFormWebPart)this).ParameterValues.Collection["dvt_1_automode"] = "0";
			}
			if (!((Control)(object)this).DesignMode)
			{
				((DataFormWebPart)this).ParameterValues.Collection["dvt_url"] = string.Format(CultureInfo.InvariantCulture, "{0}?WebPartId={1}&PageUrl={2}", new object[3]
				{
					ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "EditView.aspx"),
					((WebPart)this).StorageKey.ToString(string.Empty, CultureInfo.InvariantCulture),
					SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Path)
				});
			}
			base.OnPreRender(e);
			if (ShouldShowFilterTable() && filterTable != null)
			{
				AddFilterTableRows();
			}
			if (!bdcDataControl.Enabled)
			{
				SetMessageWithoutOverriding(ReasonForDisablingDataSource, IsError: false, encode: false);
			}
			else if (!bdcDataControl.ReturnedAnyData)
			{
				SetMessageWithoutOverriding(StringResourceManager.GetString((LocStringId)6101), IsError: false, encode: false);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947206196u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
			OverrideMessage(ConstructErrorMessage(ex, execution: true), isError: true, encode: false);
		}
	}

	private void SetUserFiltersFromView()
	{
		UserFilters.Clear();
		foreach (Filter queryValue in View.QueryValues)
		{
			UserFilters.Add(queryValue);
		}
	}

	internal static void PopulateFilterOperators(ListControl operators, Filter filter)
	{
		operators.Items.Clear();
		if (filter == null || filter.Type == FilterType.Wildcard)
		{
			operators.Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6150), Filter.EncodeOperator((FilterOperator)2)));
			operators.Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6146), Filter.EncodeOperator((FilterOperator)0)));
			operators.Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6148), Filter.EncodeOperator((FilterOperator)1)));
			operators.Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6149), Filter.EncodeOperator((FilterOperator)3)));
		}
		else if (filter.Type == FilterType.Equals)
		{
			operators.Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6146), Filter.EncodeOperator((FilterOperator)0)));
		}
		else if (filter.Type == FilterType.NotEquals)
		{
			operators.Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6147), Filter.EncodeOperator((FilterOperator)4)));
		}
		else if (filter.Type == FilterType.Less)
		{
			operators.Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6151), Filter.EncodeOperator((FilterOperator)5)));
		}
		else if (filter.Type == FilterType.LessEq)
		{
			operators.Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6153), Filter.EncodeOperator((FilterOperator)6)));
		}
		else if (filter.Type == FilterType.Greater)
		{
			operators.Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6152), Filter.EncodeOperator((FilterOperator)7)));
		}
		else if (filter.Type == FilterType.GreaterEq)
		{
			operators.Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6154), Filter.EncodeOperator((FilterOperator)8)));
		}
	}

	internal static FilterType GetComparisonFilterType(ComparisonFilter filter)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		FilterType filterType = FilterType.Equals;
		Comparator val = filter.Operator;
		return (int)val switch
		{
			2 => FilterType.Greater, 
			4 => FilterType.GreaterEq, 
			3 => FilterType.Less, 
			5 => FilterType.LessEq, 
			1 => FilterType.NotEquals, 
			_ => FilterType.Equals, 
		};
	}

	private static void PopulateFilterOperators(DropDownList operators, string encodedFilterName)
	{
		PopulateFilterOperators(operators, Filter.FromEncoded(encodedFilterName));
	}

	private static string GetQueryTableScripts()
	{
		return "\r\n    function BDList_FindAncestor(node, ancestorName)\r\n    {\r\n        ancestorName = ancestorName.toUpperCase();\r\n        do\r\n        {\r\n            node = node.parentNode;\r\n        } while(node != null && node.tagName.toUpperCase() != ancestorName);\r\n        return node;\r\n    }\r\n\r\n    function BDList_AddQueryRow(event)\r\n    {\r\n        var link  = event.srcElement || event.target;\r\n        var table = BDList_FindAncestor(link, 'TABLE');\r\n\r\n        var newRow = table.insertRow(-1);            // insert at the end\r\n        var firstRowCells = table.rows[0].cells;     // get the first row (to use as a template)\r\n        for(var i=0; i<firstRowCells.length; i++)    // copy cells from the first row\r\n            newRow.appendChild(firstRowCells[i].cloneNode(true));\r\n\r\n        var textBox = newRow.cells[2].firstChild;    // clear out the text box in the new row\r\n        textBox.value = '';\r\n\r\n        BDList_Fixup(newRow, table.rows.length - 1); // fix up the numbering of the new cells\r\n\r\n        var filterNames = newRow.cells[0].firstChild;\r\n        filterNames.selectedIndex = 0;\r\n\r\n        BDList_UpdateOperators(newRow);\r\n\r\n        filterNames.focus();\r\n    }\r\n\r\n    function BDList_RemoveQueryRow(event)\r\n    {\r\n        var link  = event.srcElement || event.target;\r\n        var row   = BDList_FindAncestor(link, 'TR');\r\n        var table = BDList_FindAncestor(row,  'TABLE');\r\n        row.parentNode.removeChild(row);\r\n        BDList_Fixup(table);\r\n        // this is necessary to cancel the <a href='#'> that wraps \r\n        // the remove image and would navigate to the top of the page\r\n        // unless we return false here. Otherwise browser will\r\n        // try to navigate to the href link since onClick didn't return anything.\r\n        return false;\r\n    }\r\n\r\n    function BDList_FilterChanged(event)\r\n    {\r\n        var filterDropDown = event.srcElement || event.target;\r\n        var row = BDList_FindAncestor(filterDropDown, 'TR');\r\n        BDList_UpdateOperators(row);\r\n    }\r\n\r\n    function BDList_UpdateOperators(row)\r\n    {\r\n        var operatorDropDown = row.cells[1].firstChild;\r\n\r\n        // remove existing operators. we can't use DOM methods because of an IE 6 bug\r\n        for(var i=operatorDropDown.options.length-1; i>=0; i--)\r\n        {\r\n            operatorDropDown.options[i] = null;\r\n        }\r\n\r\n        var filterNameDropDown = row.cells[0].firstChild;\r\n        var filterName = filterNameDropDown.value;\r\n\r\n        var option;\r\n        if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.Wildcard)) + "') == 0)\r\n        {\r\n            option = new Option('" + WCUtil.EcmaText((LocStringId)6150) + "',\r\n                                '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)2)) + "');\r\n            operatorDropDown.options.add(option);\r\n\r\n            option = new Option('" + WCUtil.EcmaText((LocStringId)6146) + "',\r\n                                '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)0)) + "');\r\n            operatorDropDown.options.add(option);\r\n\r\n            option = new Option('" + WCUtil.EcmaText((LocStringId)6148) + "',\r\n                                '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)1)) + "');\r\n            operatorDropDown.options.add(option);\r\n\r\n            option = new Option('" + WCUtil.EcmaText((LocStringId)6149) + "',\r\n                                '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)3)) + "');\r\n            operatorDropDown.options.add(option);\r\n        }\r\n        else if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.Equals)) + "') == 0)\r\n        {\r\n            option = new Option('" + WCUtil.EcmaText((LocStringId)6146) + "',\r\n                                '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)0)) + "');\r\n            operatorDropDown.options.add(option);\r\n        }\r\n        else if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.NotEquals)) + "') == 0)\r\n        {\r\n            option = new Option('" + WCUtil.EcmaText((LocStringId)6147) + "',\r\n                                '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)4)) + "');\r\n            operatorDropDown.options.add(option);\r\n        }\r\n        else if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.Less)) + "') == 0)\r\n        {\r\n            option = new Option('" + WCUtil.EcmaText((LocStringId)6151) + "',\r\n                                '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)5)) + "');\r\n            operatorDropDown.options.add(option);\r\n        }\r\n        else if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.LessEq)) + "') == 0)\r\n        {\r\n            option = new Option('" + WCUtil.EcmaText((LocStringId)6153) + "',\r\n                                '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)6)) + "');\r\n            operatorDropDown.options.add(option);\r\n        }\r\n        else if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.Greater)) + "') == 0)\r\n        {\r\n            option = new Option('" + WCUtil.EcmaText((LocStringId)6152) + "',\r\n                                '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)7)) + "');\r\n            operatorDropDown.options.add(option);\r\n        }\r\n        else if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.GreaterEq)) + "') == 0)\r\n        {\r\n            option = new Option('" + WCUtil.EcmaText((LocStringId)6154) + "',\r\n                                '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)8)) + "');\r\n            operatorDropDown.options.add(option);\r\n        }\r\n\r\n        operatorDropDown.selectedIndex = 0;\r\n    }\r\n\r\n    function BDList_Fixup(node, index)\r\n    {\r\n        var table;\r\n        \r\n        if(index > 0) // if a valid index was specified\r\n        {\r\n            // renumber the input controls in the given row to use the index\r\n            var row = node;\r\n\r\n            var filterNameDropDown = row.cells[0].firstChild;\r\n            var operatorDropDown   = row.cells[1].firstChild;\r\n            var filterValueTextBox = row.cells[2].firstChild;\r\n            \r\n            BDList_Renumber(filterNameDropDown, index, 'BdwpFilterName');\r\n            BDList_Renumber(operatorDropDown,   index, 'BdwpOperatorName');\r\n            BDList_Renumber(filterValueTextBox, index, 'BdwpFilterValue');\r\n\r\n            table = BDList_FindAncestor(row, 'TABLE');\r\n        }\r\n        else\r\n        {\r\n            table = node;\r\n        }\r\n\r\n        // show/hide the add/remove links in each table row\r\n        var rowCount  = table.rows.length;\r\n        var hasRemove = rowCount > 1;\r\n        for(var i=0; i<rowCount; i++)\r\n        {\r\n            var hasAdd = (i == rowCount-1);\r\n            var cell   = table.rows[i].cells[3];\r\n            var links  = cell.getElementsByTagName('span');\r\n\r\n            links[0].style.display = hasRemove ? '' : 'none';\r\n            links[1].style.display = hasAdd    ? '' : 'none';\r\n        }\r\n    }\r\n    \r\n    // fixup the name and ID of an element to have the given index appended\r\n    function BDList_Renumber(node, index, id)\r\n    {\r\n        var pos;\r\n        if(node.id > '')\r\n        {\r\n            pos = node.id.lastIndexOf(id);\r\n            if(pos != -1)\r\n                node.id = node.id.substr(0, pos+id.length) + index;\r\n        }\r\n\r\n        if(node.name > '')\r\n        {\r\n            pos = node.name.lastIndexOf(id);\r\n            if(pos != -1)\r\n                node.name = node.name.substr(0, pos+id.length) + index;\r\n        }\r\n    }\r\n";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected O, but got Unknown
		checked
		{
			try
			{
				if (!AllPropertiesSet())
				{
					base.CreateChildControls();
					ClearPreviewHtml();
					return;
				}
				if (string.IsNullOrEmpty(((DataFormWebPart)this).Xsl))
				{
					View = GetDefaultView();
					((DataFormWebPart)this).Xsl = GetDefaultXsl();
					if (((WebPart)(object)this).WebPartManager != null)
					{
						((WebPart)(object)this).SetPersonalizationDirty();
					}
				}
				((Control)(object)this).Controls.Add((Control)(object)new BusinessDataConnectionInfoBar());
				if (((IDataClass)base.BdcEntity).ContainsDefaultAction())
				{
					string actionRedirectUrl = BdcUtility.GetActionRedirectUrl(this, null, null);
					actionRedirectUrl += "&ItemId=";
					((DataFormWebPart)this).ParameterValues.Collection["ClickThroughUrl"] = BdcUtility.GetMappedUrl(actionRedirectUrl);
				}
				((DataFormWebPart)this).ParameterValues.Collection["jsMenuApplication"] = WCUtil.EcmaText(((IMetadataStruct)base.LobSystemInstance).Name);
				((DataFormWebPart)this).ParameterValues.Collection["jsMenuEntityNamespace"] = WCUtil.EcmaText(((IDataClass)base.BdcEntity).Namespace);
				((DataFormWebPart)this).ParameterValues.Collection["jsMenuEntityName"] = WCUtil.EcmaText(((IMetadataStruct)base.BdcEntity).Name);
				((DataFormWebPart)this).ParameterValues.Collection["jsMenuLoadingMessage"] = WCUtil.EcmaText(htmlEncode: true, (LocStringId)2184);
				IDictionary<string, IField> dictionary = new Dictionary<string, IField>();
				IFieldCollection fields = GetBdcView().Fields;
				foreach (IField item in (IEnumerable<IField>)fields)
				{
					dictionary[item.Name] = item;
					if (item.TypeDescriptor.ContainsIdentifier)
					{
						((DataFormWebPart)this).ParameterValues.Collection["ColumnKey"] = "BdcIdentity";
					}
				}
				int num = 0;
				for (num = 0; num < view.Fields.Count; num++)
				{
					IField val = null;
					if (dictionary.ContainsKey(view.Fields[num]))
					{
						val = dictionary[view.Fields[num]];
					}
					if (val != null)
					{
						((DataFormWebPart)this).ParameterValues.Collection["ColName_" + num.ToString(CultureInfo.CurrentCulture)] = BdcUtility.GetLocalizedName(val);
					}
				}
				if (base.ShouldDisplayStreamData)
				{
					bool flag = false;
					foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)base.BdcEntity).GetMethodInstances((MethodInstanceType)16)).Values)
					{
						flag = true;
						((DataFormWebPart)this).ParameterValues.Collection["ColName_" + num.ToString(CultureInfo.CurrentCulture)] = BdcUtility.GetLocalizedName((IMetadataObject)(object)value);
						num++;
					}
					if (flag)
					{
						string url = string.Format(CultureInfo.InvariantCulture, SPUtility.GetWebLayoutsFolder(SPContext.Current.Web) + "DownloadExternalData.aspx?{0}={1}&{2}={3}&{4}={5}&{6}=", "EntityNamespace", HttpUtility.UrlEncode(((IDataClass)base.BdcEntity).Namespace), "EntityName", HttpUtility.UrlEncode(((IMetadataStruct)base.BdcEntity).Name), "LobSystemInstanceName", HttpUtility.UrlEncode(base.LobSystemInstanceName), "StreamAccessorName");
						((DataFormWebPart)this).ParameterValues.Collection["DownloadExternalDataUrl"] = BdcUtility.GetMappedUrl(url);
					}
				}
				ConfigureActionMenu();
				base.CreateChildControls();
				ClearPreviewHtml();
				Control control = ((Control)(object)this).FindControl("SearchTable");
				if (control != null && !((Control)(object)this).DesignMode && ShouldShowFilterTable())
				{
					CreateFilterTable();
					CreateFindButton();
					control.Controls.Add(filterTable);
					control.Controls.Add(buttonTable);
					SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), bddwpDiv + OnKeyDownForText, GetScriptForEnter());
				}
				actionBar = (ToolBar)((Control)(object)this).Page.LoadControl("/" + SPUtility.GetControlTemplatesFolder(SPContext.Current.Site) + "/ToolBar.ascx");
				actionBar.CssClass = "ms-menutoolbar";
				((Control)(object)actionBar).ID = "BdwpActionBar";
				((Control)(object)actionBar).EnableViewState = false;
				actionBar.Template_Buttons = new ActionBarTemplate(this, base.BdcEntity);
				actionBar.Template_RightButtons = new ActionBarRightTemplate(this);
				((Control)(object)actionBar).Visible = ShouldDisplayToolBar;
				((Control)(object)this).Controls.AddAt(0, (Control)(object)actionBar);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947206197u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
				OverrideMessage(ConstructErrorMessage(ex, execution: true), isError: true, encode: false);
			}
			finally
			{
				AddMessageControl();
			}
		}
	}

	protected override string GetDefaultXsl()
	{
		string result = null;
		if (AllPropertiesSet())
		{
			IView bdcView = GetBdcView();
			if (bdcView != null)
			{
				result = BusinessDataWebPartXsl.GetListXsl(null, null, View, bdcView);
			}
		}
		return result;
	}

	protected override void OnEntityChanged()
	{
		base.OnEntityChanged();
		((DataFormWebPart)this).ParameterValues.Collection["dvt_sortfield"] = "";
		((DataFormWebPart)this).ParameterValues.Collection["dvt_sortdir"] = "";
		View = GetDefaultView();
		((Control)(object)this).ViewState["UserFilters"] = null;
		hasConnectedQueryProviders = false;
		if (bdcDataControl != null)
		{
			bdcDataControl.SelectParameters.Clear();
			bdcDataControl.FilterParameters.Clear();
			bdcDataControl.Enabled = false;
		}
		filterRowButtons.Clear();
		filterDropDowns.Clear();
		operatorDropDowns.Clear();
		filterValues.Clear();
		if (filterTable != null)
		{
			filterTable.Rows.Clear();
		}
		FindHasBeenClicked = false;
		currentFilterCollection = null;
		((Control)(object)this).ChildControlsCreated = false;
		((Control)(object)this).Controls.Clear();
	}

	protected bool ShouldShowFilterTable()
	{
		bool result = false;
		if (View != null)
		{
			result = (!View.RetrieveAllItems && View.QueryValues.Count == 0) || View.AllowUserQueries;
		}
		return result;
	}

	private void ConfigureActionMenu()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		bool flag = false;
		actionsMenuTemplate = new MenuTemplate();
		((Control)(object)actionsMenuTemplate).ID = "ActionsMenuTemplate";
		INamedActionDictionary actions = ((IDataClass)base.BdcEntity).GetActions();
		foreach (IAction value in ((IReadOnlyDictionary<string, IAction>)(object)actions).Values)
		{
			INamedActionParameterDictionary actionParameters = value.GetActionParameters();
			if (((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)actionParameters).Count <= 0)
			{
				continue;
			}
			flag = true;
			MenuItemTemplate val = new MenuItemTemplate();
			val.Text = BdcUtility.GetLocalizedName((IMetadataObject)(object)value);
			string[] array = new string[((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)actionParameters).Count];
			int num = 0;
			foreach (IActionParameter value2 in ((IReadOnlyDictionary<string, IActionParameter>)(object)actionParameters).Values)
			{
				array[checked(num++)] = "%" + ((IMetadataStruct)value2).Name + "%";
			}
			string url = string.Format(CultureInfo.CurrentCulture, value.Url, array);
			url = BdcUtility.GetMappedUrl(url);
			if (value.IsOpenedInNewWindow)
			{
				val.ClientOnClickScript = "window.open('" + WCUtil.EcmaText(url) + "'); return false;";
			}
			else
			{
				val.ClientOnClickNavigateUrl = url;
			}
			val.ImageUrl = BdcUtility.GetMappedUrl(value.ImageUrl);
			((Control)(object)actionsMenuTemplate).Controls.Add((Control)(object)val);
		}
		if (flag)
		{
			((DataFormWebPart)this).ParameterValues.Collection["IsMenuVisible"] = "true";
		}
		else
		{
			((DataFormWebPart)this).ParameterValues.Collection["IsMenuVisible"] = "";
		}
		((Control)(object)this).Controls.Add((Control)(object)actionsMenuTemplate);
	}

	private void SetQueryValues(ICollection<Filter> filters)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		foreach (Filter filter in filters)
		{
			string bindFilterValue = PreprocessUserQueryValue(filter.Value);
			BindQueryValue(filter.Name, bindFilterValue, filter.Type, filter.Operator);
		}
	}

	private string PreprocessUserQueryValue(string userValue)
	{
		string text = userValue;
		if (!string.IsNullOrEmpty(text))
		{
			if (text.StartsWith("\"", StringComparison.CurrentCultureIgnoreCase) && text.EndsWith("\"", StringComparison.CurrentCultureIgnoreCase) && text.Length >= 2)
			{
				text = text.Substring(1, checked(text.Length - 2));
			}
			if (text.StartsWith(UserProfileQueryPrefix, StringComparison.CurrentCultureIgnoreCase))
			{
				text = GetUserProfileValue(userValue);
			}
		}
		return text;
	}

	private string GetUserProfileValue(string userValue)
	{
		string result = null;
		string strPropName = userValue.Substring(UserProfileQueryPrefix.Length).TrimStart();
		UserProfile userProfile = CurrentUserProfile;
		if (userProfile != null && userProfile[strPropName] != null && userProfile[strPropName].Value != null)
		{
			result = userProfile[strPropName].Value.ToString();
		}
		return result;
	}

	private void SetConnectionQueryValues()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		foreach (KeyValuePair<string, string> queryDatum in queryData)
		{
			IFilter val = FindQueryFilter(queryDatum.Key);
			FilterType type = ((val is WildcardFilter) ? FilterType.Wildcard : ((val is ComparisonFilter) ? GetComparisonFilterType((ComparisonFilter)val) : FilterType.Equals));
			BindQueryValue(queryDatum.Key, queryDatum.Value, type, (FilterOperator)0);
		}
	}

	private void SetConnectionFilterValues()
	{
		foreach (KeyValuePair<string, string> filterDatum in filterData)
		{
			BindFilterValue(filterDatum.Key, filterDatum.Value, (FilterOperator)0);
		}
	}

	private void SetViewFilterValues()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (View == null)
		{
			return;
		}
		foreach (Filter filterValue in View.FilterValues)
		{
			BindFilterValue(filterValue.Name, filterValue.Value, filterValue.Operator);
		}
	}

	private void SetSortValues()
	{
		string text = ((DataFormWebPart)this).ParameterValues.GetAt("dvt_sortfield");
		if (!string.IsNullOrEmpty(text))
		{
			text = XmlConvert.DecodeName(text);
			if (((DataFormWebPart)this).ParameterValues.GetAt("dvt_sortdir") == "descending")
			{
				text += " DESC";
			}
		}
		if (!string.IsNullOrEmpty(View.SortExpression))
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += ", ";
			}
			text += View.SortExpression;
		}
		bdcDataControl.Sort = text;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void SetDataSourceProperties()
	{
		IView val = null;
		base.SetDataSourceProperties();
		bdcDataControl.Mode = (BdcDataSourceMode)0;
		if (!ShouldEnableDataSource())
		{
			if (((Control)(object)this).DesignMode)
			{
				val = GetBdcView();
				if (val != null)
				{
					bdcDataControl.FinderName = val.Name;
				}
			}
			return;
		}
		if (View.QueryValues.Count != 0 && !View.AllowUserQueries)
		{
			SetQueryValues(View.QueryValues);
		}
		else if (UserFilters.Count != 0 && (FindHasBeenClicked || View.AllowUserQueries))
		{
			SetQueryValues(UserFilters);
		}
		SetViewFilterValues();
		SetConnectionQueryValues();
		SetConnectionFilterValues();
		SetSortValues();
		bdcDataControl.MaxRows = checked((int)View.MaxItems);
		val = GetBdcView();
		if (val != null)
		{
			bdcDataControl.FinderName = val.Name;
		}
	}

	protected void PopulateFilters(ListControl filterDropDown)
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		filterDropDown.Items.Clear();
		foreach (IFilter item in CurrentFilterCollection)
		{
			bool flag = BdcUtility.CheckPropertyValue((IMetadataObject)(object)item.FilterDescriptor, "CaseSensitive", typeof(bool), true);
			string text = BdcUtility.GetLocalizedName(item);
			if (item is WildcardFilter)
			{
				if (flag)
				{
					string text2 = WCUtil.Text(htmlEncode: false, (LocStringId)6133);
					text = string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)6132), new object[2] { text, text2 });
				}
				filterDropDown.Items.Add(new ListItem(text, Filter.EncodeName(((IMetadataStruct)item.FilterDescriptor).Name, FilterType.Wildcard)));
			}
			else if (item is ComparisonFilter)
			{
				if (flag)
				{
					string text3 = WCUtil.Text(htmlEncode: false, (LocStringId)6133);
					text = string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)6132), new object[2] { text, text3 });
				}
				filterDropDown.Items.Add(new ListItem(text, Filter.EncodeName(((IMetadataStruct)item.FilterDescriptor).Name, GetComparisonFilterType((ComparisonFilter)item))));
			}
		}
	}

	protected override bool UpgradeOrphanedProperties(IDictionary unknownProperties)
	{
		bool flag = false;
		bool flag2 = false;
		if (BusinessDataWebPartXsl.UpgradeO12ListXsl(((DataFormWebPart)this).Xsl, out var newXsl))
		{
			((DataFormWebPart)this).Xsl = newXsl;
			flag = true;
		}
		else
		{
			ULS.SendTraceTag(1702063408u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not upgrade the Xsl for the BusinessDataListWebPartXsl with Title:'" + ((Part)(object)this).Title + "'. This might be because webPart had custom Xsl, but it might also be because of an error. Please check exception message in the logs for more information.");
		}
		flag2 = base.UpgradeOrphanedProperties(unknownProperties);
		if (!flag)
		{
			return flag2;
		}
		return true;
	}

	internal override IMethodInstance GetMethodInstanceToExecute()
	{
		IMethodInstance result = null;
		try
		{
			result = ((IDataClass)base.BdcEntity).GetMethodInstance(GetBdcView().Name, (MethodInstanceType)1);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947206198u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
			OverrideMessage(ConstructErrorMessage(ex, execution: false), isError: true, encode: false);
		}
		return result;
	}

	internal override IView GetBdcView()
	{
		IView result = null;
		if (base.BdcEntity != null)
		{
			if (string.IsNullOrEmpty(FinderName))
			{
				IMethodInstance defaultMethod = BdcUtility.GetDefaultMethod(base.BdcEntity, (MethodInstanceType)1);
				result = base.BdcEntity.GetFinderView(((IMetadataStruct)defaultMethod).Name);
			}
			else
			{
				result = base.BdcEntity.GetFinderView(FinderName);
			}
		}
		return result;
	}

	private string[] GetListOfParameters()
	{
		string[] array = null;
		if (CurrentFilterCollection.Count != 0)
		{
			array = new string[CurrentFilterCollection.Count];
			for (int i = 0; i < CurrentFilterCollection.Count; i = checked(i + 1))
			{
				array[i] = ((IMetadataStruct)CurrentFilterCollection[i].FilterDescriptor).Name;
			}
		}
		return array;
	}

	private void FilterFindButton_Click(object objSender, EventArgs ea)
	{
		((Control)(object)this).ViewState["FindHasBeenClicked"] = true;
		((DataFormWebPart)this).ParameterValues.Collection["dvt_firstrow"] = "1";
		UserFilters.Clear();
		SortedList sortedList = new SortedList();
		string text = ((Control)(object)this).UniqueID + ((Control)(object)this).IdSeparator;
		string[] allKeys = ((Control)(object)this).Context.Request.Form.AllKeys;
		foreach (string text2 in allKeys)
		{
			if (!text2.StartsWith(text, StringComparison.Ordinal))
			{
				continue;
			}
			string text3 = text2.Substring(text.Length);
			for (int j = 0; j < CTLPREFIXES.Length; j = checked(j + 1))
			{
				string text4 = CTLPREFIXES[j];
				if (!text3.StartsWith(text4, StringComparison.Ordinal))
				{
					continue;
				}
				if (int.TryParse(text3.Substring(text4.Length), out var result))
				{
					string[] array = (string[])sortedList[result];
					if (array == null)
					{
						array = (string[])(sortedList[result] = new string[CTLPREFIXES.Length]);
					}
					array[j] = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, text2, (SPRequestParameterSource)1);
				}
				break;
			}
		}
		foreach (string[] value in sortedList.Values)
		{
			if (!string.IsNullOrEmpty(value[0]) && !string.IsNullOrEmpty(value[1]))
			{
				UserFilters.Add(Filter.FromEncoded(value[0], value[1], value[2]));
			}
		}
	}

	private void CreateFilterTable()
	{
		filterTable = new Table();
		filterTable.ID = "BDWPFilterTable";
		filterTable.Width = Unit.Percentage(100.0);
		filterTable.EnableViewState = false;
		filterTable.BackColor = Color.FromArgb(239, 239, 214);
	}

	private void CreateFindButton()
	{
		PostbackLink postbackLink = new PostbackLink();
		postbackLink.ID = "BdwpFilterFind";
		postbackLink.Click += FilterFindButton_Click;
		postbackLink.Content = SPHttpUtility.NoEncode("<img border=\"0\" alt=\"" + WCUtil.Text((LocStringId)6130) + "\" src=\"" + ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, CultureInfo.CurrentCulture.TextInfo.IsRightToLeft ? "icongo01RTL.gif" : "icongo01.gif") + "\" />");
		filterFindLink = new PostbackLink();
		filterFindLink.ID = "BdwpFilterFindLink";
		filterFindLink.Click += FilterFindButton_Click;
		filterFindLink.CssClass = "ms-vb";
		filterFindLink.Content = SPHttpUtility.NoEncode("&nbsp;" + WCUtil.Text((LocStringId)6130));
		TableBuilder tableBuilder = new TableBuilder();
		tableBuilder.VerticalAlign = VerticalAlign.Middle;
		tableBuilder.Table.Width = Unit.Percentage(100.0);
		tableBuilder.Table.BackColor = Color.FromArgb(239, 239, 214);
		tableBuilder.AddRow(postbackLink, filterFindLink).Cells[0].Width = Unit.Point(16);
		buttonTable = tableBuilder.Table;
	}

	private void AddFilterTableRows()
	{
		int num = Math.Max(UserFilters.Count, 1);
		bool hasRemove = num > 1;
		checked
		{
			for (int i = 0; i < num; i++)
			{
				Filter filter = ((i != 0 || UserFilters.Count != 0) ? UserFilters[i] : null);
				bool hasAdd = ((i == num - 1) ? true : false);
				TableRow tableRow = new TableRow();
				tableRow.CssClass = "ms-vb";
				DropDownList dropDownList = new DropDownList();
				dropDownList.ID = "BdwpFilterName" + i;
				dropDownList.Attributes["onchange"] = "BDList_FilterChanged(event);";
				dropDownList.ToolTip = WCUtil.Text((LocStringId)6138);
				PopulateFilters(dropDownList);
				if (filter != null)
				{
					ListItem listItem = dropDownList.Items.FindByValue(filter.EncodedName);
					if (listItem != null)
					{
						dropDownList.SelectedValue = listItem.Value;
					}
				}
				filterDropDowns.Add(dropDownList);
				TableCell tableCell = new TableCell();
				tableCell.Controls.Add(dropDownList);
				tableCell.VerticalAlign = VerticalAlign.Middle;
				tableRow.Cells.Add(tableCell);
				DropDownList dropDownList2 = new DropDownList();
				dropDownList2.ID = "BdwpOperatorName" + i;
				dropDownList2.ToolTip = WCUtil.Text((LocStringId)6139);
				if (filter != null)
				{
					PopulateFilterOperators(dropDownList2, filter);
					ListItem listItem2 = dropDownList2.Items.FindByValue(filter.EncodedOperator);
					if (listItem2 != null)
					{
						dropDownList2.SelectedValue = listItem2.Value;
					}
				}
				else
				{
					PopulateFilterOperators(dropDownList2, dropDownList.Items[0].Value);
				}
				operatorDropDowns.Add(dropDownList2);
				TableCell tableCell2 = new TableCell();
				tableCell2.Controls.Add(dropDownList2);
				tableCell2.VerticalAlign = VerticalAlign.Middle;
				tableRow.Cells.Add(tableCell2);
				TextBox textBox = new TextBox();
				textBox.CssClass = "ms-input";
				textBox.ID = "BdwpFilterValue" + i;
				textBox.ToolTip = StringResourceManager.GetString((LocStringId)6103);
				textBox.Attributes["style"] = "width:100%";
				textBox.Attributes.Add("onkeydown", "return " + OnKeyDownForText + "(event);");
				if (filter != null)
				{
					textBox.Text = filter.Value;
				}
				filterValues.Add(textBox);
				TableCell tableCell3 = new TableCell();
				tableCell3.Attributes["style"] = "width:100%";
				tableCell3.Controls.Add(textBox);
				tableCell3.VerticalAlign = VerticalAlign.Middle;
				tableRow.Cells.Add(tableCell3);
				LiteralControl literalControl = new LiteralControl();
				literalControl.Text = GetFilterRowButtonsHtml(i, hasRemove, hasAdd);
				filterRowButtons.Add(literalControl);
				TableCell tableCell4 = new TableCell();
				tableCell4.Controls.Add(literalControl);
				tableCell4.VerticalAlign = VerticalAlign.Middle;
				tableCell4.Attributes["NOWRAP"] = "true";
				tableRow.Cells.Add(tableCell4);
				filterTable.Rows.Add(tableRow);
			}
		}
	}

	private static string GetFilterRowButtonsHtml(int index, bool hasRemove, bool hasAdd)
	{
		string text = string.Format(CultureInfo.CurrentCulture, "<span{0}>{1}<a href=\"#\" onclick=\"BDList_RemoveQueryRow(event);\"><img name=\"RemoveButton\" id=\"{2}\" src=\"{3}images/delete.gif\" alt=\"{4}\" border=\"0\" /></a></span>", hasRemove ? "" : " style=\"display:none\"", SPUtility.IsCompatibilityLevel15Up ? "&nbsp;&nbsp;" : "", "BdwpDeleteFind" + index, "/" + SPUtility.ContextLayoutsFolder + "/", WCUtil.Text((LocStringId)6131));
		string text2 = string.Format(CultureInfo.CurrentCulture, "<span class=\"ms-vb\"{0}>{1}<a name=\"AddButton\" id=\"{2}\" href=\"#\" onclick=\"BDList_AddQueryRow(event); return false;\">{3}</a></span>", hasAdd ? "" : " style=\"display:none\"", (SPUtility.IsCompatibilityLevel15Up && !hasRemove) ? "&nbsp;&nbsp;" : "", "BdwpFilterAddLink" + index, WCUtil.Text((LocStringId)6129));
		return text + "&nbsp;" + text2;
	}

	private string GetScriptForEnter()
	{
		return "\r\n            function " + OnKeyDownForText + "(event)\r\n            {\r\n                if(!event) event = window.event;\r\n                if(!event || GetEventKeyCode(event) != 13) return true;\r\n\r\n                var link = document.getElementById('" + filterFindLink.ClientID + "');\r\n                if(link != null) ClkElmt(link);\r\n                return false;\r\n            }\r\n            ";
	}

	private void BindQueryValue(string bindFilterName, string bindFilterValue, FilterType type, FilterOperator op)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(bindFilterName))
		{
			ULS.SendTraceTag(930362746u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BindQueryValue is called with null or empty filtername");
			return;
		}
		BusinessDataParameter val = new BusinessDataParameter();
		((Parameter)(object)val).Name = bindFilterName;
		((Parameter)(object)val).DefaultValue = bindFilterValue;
		val.Operator = op;
		RemoveParameter(bdcDataControl.SelectParameters, ((Parameter)(object)val).Name);
		bdcDataControl.SelectParameters.Add((Parameter)(object)val);
	}

	private void BindFilterValue(string bindFilterName, string bindFilterValue, FilterOperator op)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(bindFilterName))
		{
			ULS.SendTraceTag(930362928u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BindFilterValue is called with null or empty filtername");
			return;
		}
		BusinessDataParameter val = new BusinessDataParameter();
		((Parameter)(object)val).Name = bindFilterName;
		((Parameter)(object)val).DefaultValue = bindFilterValue;
		val.Operator = op;
		RemoveParameter(bdcDataControl.FilterParameters, bindFilterName);
		bdcDataControl.FilterParameters.Add((Parameter)(object)val);
	}

	private void ClearPreviewHtml()
	{
		if (!((Control)(object)this).DesignMode)
		{
			((Control)(object)this).FindControl("SearchTable")?.Controls.Clear();
			Control control = ((Control)(object)this).FindControl("ActionBarTable");
			if (control != null)
			{
				control.Controls.Clear();
				control.Visible = false;
			}
		}
	}

	private IFilter FindQueryFilter(string name)
	{
		IFilter result = null;
		foreach (IFilter item in CurrentFilterCollection)
		{
			if (((IMetadataStruct)item.FilterDescriptor).Name == name && item is ComparisonFilter)
			{
				result = item;
			}
		}
		return result;
	}

	private bool HasQueryFilter(string name)
	{
		return FindQueryFilter(name) != null;
	}

	private bool HasDuplicateFilters()
	{
		IDictionary<string, Filter> dictionary = new Dictionary<string, Filter>();
		bool result = false;
		foreach (Filter userFilter in UserFilters)
		{
			if (!string.IsNullOrEmpty(userFilter.Name) && !string.IsNullOrEmpty(userFilter.Value))
			{
				if (dictionary.ContainsKey(userFilter.Name))
				{
					OverrideMessage(StringResourceManager.GetString((LocStringId)6122), isError: false, encode: false);
					result = true;
					break;
				}
				dictionary[userFilter.Name] = userFilter;
			}
		}
		return result;
	}

	private bool HasEmptyFilters()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		foreach (Filter userFilter in UserFilters)
		{
			if ((int)userFilter.Operator != 0 && string.IsNullOrEmpty(userFilter.Value))
			{
				OverrideMessage(StringResourceManager.GetString((LocStringId)6125), isError: false, encode: false);
				result = true;
			}
		}
		return result;
	}

	private static void RemoveParameter(ParameterCollection parameters, string parameterName)
	{
		Parameter parameter = null;
		foreach (Parameter parameter2 in parameters)
		{
			if (parameter2.Name == parameterName)
			{
				parameter = parameter2;
				break;
			}
		}
		if (parameter != null)
		{
			parameters.Remove(parameter);
		}
	}

	internal virtual View GetDefaultView()
	{
		View view = null;
		if (base.BdcEntity != null)
		{
			view = new View();
			view.AllowPaging = true;
			view.MaxItemsInPage = 20u;
			view.MaxItems = 100u;
			int num = 0;
			if (GetMethodInstanceToExecute() != null)
			{
				foreach (IFilter item in (IEnumerable<IFilter>)GetMethodInstanceToExecute().GetFilters())
				{
					if (item is ComparisonFilter)
					{
						num = checked(num + 1);
					}
				}
			}
			view.AllowUserQueries = num != 0;
			view.RetrieveAllItems = num == 0;
			try
			{
				IView bdcView = GetBdcView();
				foreach (IField item2 in (IEnumerable<IField>)bdcView.Fields)
				{
					if (BdcUtility.ShouldDisplayFieldByDefault(item2, "HideInListWebPartByDefault", bdcView))
					{
						view.Fields.Add(item2.Name);
					}
				}
				if (base.TitleField != null)
				{
					view.TitleField = base.TitleField;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947206199u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
				OverrideMessage(ConstructErrorMessage(ex, execution: false), isError: true, encode: false);
			}
			view.SortExpression = view.TitleField;
			view.DisplayStreamableFields = base.ShouldDisplayStreamData;
		}
		return view;
	}

	private void PerformUpgrades()
	{
		if (base.SerializedVersion >= 1)
		{
			return;
		}
		if (base.SerializedVersion <= 0)
		{
			if (View != null)
			{
				foreach (Filter filterValue in View.FilterValues)
				{
					UpgradeFilter0to1(filterValue, stripTokens: false);
				}
				foreach (Filter queryValue in View.QueryValues)
				{
					UpgradeFilter0to1(queryValue, stripTokens: true);
				}
			}
			base.SerializedVersion = 1;
		}
		if (((WebPart)(object)this).WebPartManager != null)
		{
			try
			{
				((WebPart)(object)this).SetPersonalizationDirty();
			}
			catch
			{
			}
		}
	}

	private static void UpgradeFilter0to1(Filter filter, bool stripTokens)
	{
		switch (filter.Type)
		{
		case FilterType.Contains:
			filter.Operator = (FilterOperator)2;
			filter.Type = FilterType.Wildcard;
			break;
		case FilterType.StartsWith:
			filter.Operator = (FilterOperator)1;
			filter.Type = FilterType.Wildcard;
			break;
		default:
			filter.Operator = (FilterOperator)0;
			filter.Type = FilterType.Equals;
			break;
		}
		checked
		{
			if (stripTokens)
			{
				if (filter.Name.EndsWith("WildcardFilter", StringComparison.Ordinal))
				{
					filter.Type = FilterType.Wildcard;
					filter.Name = filter.Name.Remove(filter.Name.Length - "WildcardFilter".Length);
				}
				else if (filter.Name.EndsWith("EqualsFilter", StringComparison.Ordinal))
				{
					filter.Type = FilterType.Equals;
					filter.Name = filter.Name.Remove(filter.Name.Length - "EqualsFilter".Length);
				}
			}
		}
	}

	[LocalizableConnectionConsumer("Filters_FilterValuesConnectionLabel", "BDWP Filter Values", typeof(BusinessDataConsumerConnectionPoint), AllowsMultipleConnections = true)]
	public void SetFilterConnectionInterface(IWebPartParameters provider)
	{
		try
		{
			if (provider != null)
			{
				provider.SetConsumerSchema(GetPropertyDescriptorCollection(GetBdcView().Fields));
				provider.GetParametersData(GetBdcFilterData);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947206200u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
			OverrideMessage(ConstructErrorMessage(ex, execution: true), isError: true, encode: false);
		}
	}

	private void GetBdcFilterData(IDictionary dataFromFilter)
	{
		foreach (DictionaryEntry item in dataFromFilter)
		{
			string value = null;
			if (item.Value != null)
			{
				value = item.Value.ToString();
			}
			filterData[(string)item.Key] = value;
		}
	}

	[LocalizableConnectionConsumer("BusinessDataWebPart_QueryValuesConnection_Text", "BDWP Query Values", typeof(BusinessDataConsumerConnectionPoint), AllowsMultipleConnections = true)]
	public void SetQueryConnectionInterface(IWebPartParameters provider)
	{
		if (provider != null)
		{
			provider.SetConsumerSchema(GetPropertyDescriptorCollection(GetListOfParameters()));
			provider.GetParametersData(GetQueryData);
		}
	}

	private void GetQueryData(IDictionary dataFromFilter)
	{
		if (dataFromFilter == null)
		{
			return;
		}
		foreach (DictionaryEntry item in dataFromFilter)
		{
			string text = (string)item.Key;
			if (item.Value != null)
			{
				string value = item.Value.ToString();
				if (!string.IsNullOrEmpty(value) && HasQueryFilter(text))
				{
					queryData[text] = value;
					hasConnectedQueryProviders = true;
				}
			}
		}
	}

	private string[] GetFieldNames(IFieldCollection fields)
	{
		string[] array = new string[((IReadOnlyCollection<IField>)(object)fields).Count];
		for (int i = 0; i < ((IReadOnlyCollection<IField>)(object)fields).Count; i = checked(i + 1))
		{
			array[i] = ((IReadOnlyCollection<IField>)(object)fields)[i].Name;
		}
		return array;
	}

	internal PropertyDescriptorCollection GetPropertyDescriptorCollection(IFieldCollection fields)
	{
		return GetPropertyDescriptorCollection(GetFieldNames(fields));
	}

	internal PropertyDescriptorCollection GetPropertyDescriptorCollection(string[] names)
	{
		try
		{
			return TypeDescriptor.GetProperties(GetDataTable(names).DefaultView[0]);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(930115434u, ULSCat.msoulscat_SPS_BusinessData, ex);
			return new PropertyDescriptorCollection(null);
		}
	}

	private DataTable GetDataTable(string[] names)
	{
		DataTable dataTable = new DataTable();
		if (names != null && names.Length > 0)
		{
			for (int i = 0; i < names.Length; i = checked(i + 1))
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.ColumnName = names[i];
				dataTable.Columns.Add(dataColumn);
			}
		}
		DataRow row = dataTable.NewRow();
		dataTable.Rows.Add(row);
		return dataTable;
	}

	[LocalizableConnectionProvider("BusinessDataWebPart_SelectedItemConnection_Text", "BDWP Row", typeof(BusinessDataProviderConnectionPoint), AllowsMultipleConnections = true)]
	public IEntityInstanceProvider GetProvider()
	{
		hasConsumers = true;
		return this;
	}

	public IEntityInstance GetEntityInstance(IView desiredView)
	{
		IEntityInstance result = null;
		if (base.BdcEntity != null)
		{
			if (desiredView != null && (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)base.BdcEntity).GetMethodInstances((MethodInstanceType)2)).Count <= 0 || !string.Equals(base.BdcEntity.GetDefaultSpecificFinderView().Name, desiredView.Name, StringComparison.Ordinal)))
			{
				throw new NotSupportedException();
			}
			string entityInstanceId = GetEntityInstanceId();
			if (entityInstanceId != null)
			{
				if (selectedSpecificFinderItem == null)
				{
					object[] userValues = EntityInstanceIdEncoder.DecodeEntityInstanceId(entityInstanceId);
					selectedSpecificFinderItem = BdcUtility.FindEntity(base.BdcEntity, base.BdcEntity.GetDefaultSpecificFinderView().Name, userValues, base.LobSystemInstance);
				}
				result = selectedSpecificFinderItem;
			}
		}
		return result;
	}

	public string GetEntityInstanceId()
	{
		((Control)(object)this).EnsureChildControls();
		return ((DataFormWebPart)this).ParameterValues.Collection["dvt_1_form_selectkey"]?.ToString();
	}

	public void SetConsumerEntities(IList<IEntity> entities)
	{
	}

	public void SetConsumerSystemInstance(ILobSystemInstance systemInstance)
	{
	}
}
