using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class ProxySelectionSection : UserControl
{
	private const string alternateClass = "ms-alternatingstrong";

	private ITemplate m_TemplateTitle;

	private ITemplate m_TemplateDescription;

	private List<SPServiceApplicationProxy> m_SelectedProxies;

	private bool m_Editable;

	protected PlaceHolder PlaceHolderProxySelectionSectionTitle;

	protected PlaceHolder PlaceHolderProxySelectionSectionDescription;

	protected AdministrationDataSourceControl proxySelectionDataSource;

	protected SPGridView proxySelectionGridView;

	protected DropDownList proxyGroupSelect;

	protected Literal ProxyGroupName;

	protected HiddenField ApplicationId;

	protected HiddenField DefaultProxies;

	protected HiddenField HiddenProxies;

	protected List<SPServiceApplicationProxy> SelectedProxies => m_SelectedProxies;

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate TemplateTitle
	{
		get
		{
			return m_TemplateTitle;
		}
		set
		{
			m_TemplateTitle = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate TemplateDescription
	{
		get
		{
			return m_TemplateDescription;
		}
		set
		{
			m_TemplateDescription = value;
		}
	}

	public bool Editable
	{
		get
		{
			return m_Editable;
		}
		set
		{
			m_Editable = value;
		}
	}

	public Guid CurrentApplicationId
	{
		get
		{
			return new Guid(ApplicationId.Value);
		}
		set
		{
			ApplicationId.Value = value.ToString("N");
		}
	}

	private SPServiceApplicationProxyGroup GetGroupFromControl(Guid applicationId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		SPServiceApplicationProxyGroup result = SPServiceApplicationProxyGroup.Default;
		if (proxyGroupSelect.SelectedItem.Value.Equals("default", StringComparison.OrdinalIgnoreCase))
		{
			return result;
		}
		if (proxyGroupSelect.SelectedItem.Value.Equals("custom", StringComparison.OrdinalIgnoreCase))
		{
			Editable = true;
			return SPServiceApplicationProxyGroup.GetOrCreate(local, applicationId.ToString("N"), true);
		}
		return (SPServiceApplicationProxyGroup)local.GetObject(new Guid(proxyGroupSelect.SelectedItem.Value));
	}

	private List<SPServiceApplicationProxy> GetSelectedProxies()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		List<SPServiceApplicationProxy> list = new List<SPServiceApplicationProxy>();
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		GridViewRowCollection rows = ((GridView)(object)proxySelectionGridView).Rows;
		for (int i = 0; i < rows.Count; i++)
		{
			CheckBox checkBox = rows[i].FindControl("ProxySelection_Selected") as CheckBox;
			if (checkBox.Checked)
			{
				LinkButton linkButton = rows[i].FindControl("SetDefaultLink") as LinkButton;
				SPServiceApplicationProxy item = (SPServiceApplicationProxy)local.GetObject(new Guid(linkButton.CommandArgument));
				list.Add(item);
			}
		}
		string[] array = HiddenProxies.Value.Split(',');
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!string.IsNullOrEmpty(text.Trim()))
			{
				try
				{
					SPServiceApplicationProxy item2 = (SPServiceApplicationProxy)local.GetObject(new Guid(text));
					list.Add(item2);
				}
				catch (FormatException)
				{
				}
			}
		}
		return list;
	}

	protected void CustomNonEmpty_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		List<SPServiceApplicationProxy> selectedProxies = GetSelectedProxies();
		bool flag = Editable || proxyGroupSelect.Items.Count - 1 == proxyGroupSelect.SelectedIndex;
		e.IsValid = (flag && selectedProxies.Count > 0) || !flag;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (TemplateTitle != null)
		{
			PlaceHolderProxySelectionSectionTitle.Controls.Clear();
			TemplateTitle.InstantiateIn(PlaceHolderProxySelectionSectionTitle);
		}
		if (TemplateDescription != null)
		{
			PlaceHolderProxySelectionSectionDescription.Controls.Clear();
			TemplateDescription.InstantiateIn(PlaceHolderProxySelectionSectionDescription);
		}
		((Control)(object)proxySelectionGridView).PreRender += FixRowStyles;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		m_SelectedProxies = GetSelectedProxies();
	}

	protected void SetDefault_Click(object sender, CommandEventArgs e)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (string.IsNullOrEmpty(ApplicationId.Value))
		{
			throw new InvalidOperationException();
		}
		string text = (string)e.CommandArgument;
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentNullException("proxyId");
		}
		SPServiceApplicationProxy val = (SPServiceApplicationProxy)SPFarm.Local.GetObject(new Guid(text));
		if ((SPPersistedObject)null == (SPPersistedObject)(object)val)
		{
			throw new ArgumentNullException("proxy");
		}
		Editable = true;
		ServiceApplicationProxiesDataSourceView serviceApplicationProxiesDataSourceView = proxySelectionDataSource.View as ServiceApplicationProxiesDataSourceView;
		serviceApplicationProxiesDataSourceView.ProxyGroup = GetGroupFromControl(new Guid(ApplicationId.Value));
		serviceApplicationProxiesDataSourceView.ProxyGroup.SetDefaultProxy(val);
		((SPPersistedObject)serviceApplicationProxiesDataSourceView.ProxyGroup).Update();
	}

	public void BuildControls(bool useProxy)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		SPServiceApplicationProxyGroup val = null;
		ServiceApplicationProxiesDataSourceView serviceApplicationProxiesDataSourceView = proxySelectionDataSource.View as ServiceApplicationProxiesDataSourceView;
		if (useProxy)
		{
			val = serviceApplicationProxiesDataSourceView.ProxyGroup;
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = Type.GetType("System.String");
		dataColumn.ColumnName = "Text";
		dataTable.Columns.Add(dataColumn);
		DataColumn dataColumn2 = new DataColumn();
		dataColumn2.DataType = Type.GetType("System.String");
		dataColumn2.ColumnName = "Value";
		dataTable.Columns.Add(dataColumn2);
		bool flag = false;
		bool flag2 = false;
		int index = 0;
		int num = 0;
		DataRow dataRow = dataTable.NewRow();
		dataRow["Text"] = SPHttpUtility.NoEncode(AdminUtil.GetResource("multipages_ProxySelection_default"));
		dataRow["Value"] = "default";
		dataTable.Rows.Add(dataRow);
		SPServiceApplicationProxyGroupCollection val2 = new SPServiceApplicationProxyGroupCollection(local);
		foreach (SPServiceApplicationProxyGroup item in (SPPersistedObjectCollection<SPServiceApplicationProxyGroup>)(object)val2)
		{
			DataRow dataRow2 = dataTable.NewRow();
			bool flag3 = (SPPersistedObject)(object)item == (SPPersistedObject)(object)val;
			bool flag4 = (SPPersistedObject)(object)item == (SPPersistedObject)(object)SPServiceApplicationProxyGroup.Default;
			if (!flag4)
			{
				if (item.IsCustom)
				{
					flag = flag || flag3;
				}
				else
				{
					dataRow2["Text"] = SPHttpUtility.NoEncode(((SPPersistedObject)item).Name);
					dataRow2["Value"] = ((SPPersistedObject)item).Id.ToString("N");
					dataTable.Rows.Add(dataRow2);
					num++;
				}
			}
			if (flag3)
			{
				index = ((!flag4) ? num : 0);
				flag2 = true;
			}
		}
		if (!flag2 && useProxy)
		{
			flag = true;
		}
		if (flag)
		{
			index = dataTable.Rows.Count;
		}
		DataRow dataRow3 = dataTable.NewRow();
		dataRow3["Text"] = SPHttpUtility.NoEncode(AdminUtil.GetResource("multipages_ProxySelection_custom_select"));
		dataRow3["Value"] = "custom";
		dataTable.Rows.Add(dataRow3);
		proxyGroupSelect.DataTextField = "Text";
		proxyGroupSelect.DataValueField = "Value";
		proxyGroupSelect.DataSource = dataTable;
		Editable |= flag;
		serviceApplicationProxiesDataSourceView.Editable = Editable;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPServiceApplicationProxy proxy in serviceApplicationProxiesDataSourceView.ProxyGroup.Proxies)
		{
			if (serviceApplicationProxiesDataSourceView.BlockList.Contains(((object)proxy).GetType().FullName))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0},", new object[1] { ((SPPersistedObject)proxy).Id.ToString("N") });
			}
		}
		HiddenProxies.Value = stringBuilder.ToString();
		proxyGroupSelect.DataBind();
		proxyGroupSelect.Items[index].Selected = true;
	}

	public void SelectApplication(SPServiceApplicationProxyGroupAssociationElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		SPServiceApplicationProxyGroup proxyGroup = (Page.IsPostBack ? GetGroupFromControl(element.Id) : element.ServiceApplicationProxyGroup);
		if (!(proxySelectionDataSource.View is ServiceApplicationProxiesDataSourceView serviceApplicationProxiesDataSourceView))
		{
			throw new InvalidOperationException();
		}
		serviceApplicationProxiesDataSourceView.ProxyGroup = proxyGroup;
		ApplicationId.Value = element.Id.ToString("N");
		bool editable = Editable;
		BuildControls(useProxy: true);
		if (Editable && editable)
		{
			proxyGroupSelect.Attributes.Add("style", "display: none");
			ProxyGroupName.Visible = true;
			if ((SPPersistedObject)(object)serviceApplicationProxiesDataSourceView.ProxyGroup == (SPPersistedObject)(object)SPServiceApplicationProxyGroup.Default || (SPPersistedObject)null == (SPPersistedObject)(object)serviceApplicationProxiesDataSourceView.ProxyGroup)
			{
				ProxyGroupName.Text = SPHttpUtility.HtmlEncode(AdminUtil.GetResource("multipages_ProxySelection_default"));
			}
			else
			{
				ProxyGroupName.Text = (serviceApplicationProxiesDataSourceView.ProxyGroup.IsCustom ? SPHttpUtility.HtmlEncode(AdminUtil.GetResource("multipages_ProxySelection_custom")) : SPHttpUtility.HtmlEncode(((SPPersistedObject)serviceApplicationProxiesDataSourceView.ProxyGroup).Name));
			}
		}
	}

	public void ApplySelection(SPServiceApplicationProxyGroupAssociationElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		element.ServiceApplicationProxyGroup = GetGroupFromControl(element.Id);
		if (!Editable)
		{
			return;
		}
		element.ServiceApplicationProxyGroup.Proxies = GetSelectedProxies();
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		string[] array = DefaultProxies.Value.Split(',');
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!string.IsNullOrEmpty(text.Trim()))
			{
				SPPersistedObject obj = localOrThrow.GetObject(new Guid(text));
				SPServiceApplicationProxy val = (SPServiceApplicationProxy)(object)((obj is SPServiceApplicationProxy) ? obj : null);
				if ((SPPersistedObject)null != (SPPersistedObject)(object)val && element.ServiceApplicationProxyGroup.Contains(val))
				{
					element.ServiceApplicationProxyGroup.SetDefaultProxy(val);
				}
			}
		}
		((SPPersistedObject)element.ServiceApplicationProxyGroup).Update();
	}

	public void FixRowStyles(object sender, EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		string value = "<br />";
		bool flag = false;
		SPServiceApplicationProxyGroup groupFromControl = GetGroupFromControl(new Guid(ApplicationId.Value));
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (SPServiceProxy item in (SPPersistedObjectCollection<SPServiceProxy>)(object)local.ServiceProxies)
		{
			foreach (SPServiceApplicationProxy item2 in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)item.ApplicationProxies)
			{
				string key = ((object)item2).GetType().ToString();
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = 1;
				}
				else
				{
					dictionary[key]++;
				}
			}
		}
		int value2 = 1;
		GridViewRowCollection rows = ((GridView)(object)proxySelectionGridView).Rows;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < rows.Count; i++)
		{
			string text = ((Literal)rows[i].FindControl("ProxyType")).Text;
			LinkButton linkButton = rows[i].FindControl("SetDefaultLink") as LinkButton;
			Literal literal = rows[i].FindControl("IsDefaultText") as Literal;
			Literal literal2 = rows[i].FindControl("DisabledLinkLiteral") as Literal;
			SPServiceApplicationProxy val = (SPServiceApplicationProxy)SPFarm.Local.GetObject(new Guid(linkButton.CommandArgument));
			if (dictionary.ContainsKey(text) && dictionary[text].CompareTo(value2) > 0)
			{
				HtmlGenericControl htmlGenericControl = rows[i].FindControl("DisabledLink") as HtmlGenericControl;
				CheckBox checkBox = rows[i].FindControl("ProxySelection_Selected") as CheckBox;
				if (Editable)
				{
					linkButton.Visible = true;
					literal2.Visible = true;
				}
				if (groupFromControl.IsDefault(val))
				{
					htmlGenericControl.Attributes.Add("style", "display: none");
					linkButton.Attributes.Add("style", "display: none");
					checkBox.Attributes.Remove("onclick");
					literal.Visible = true;
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0},", new object[1] { ((SPPersistedObject)val).Id.ToString("N") });
				}
				else
				{
					literal.Visible = false;
					if (Editable)
					{
						if (!checkBox.Checked)
						{
							linkButton.Attributes.Add("style", "display: none");
							htmlGenericControl.Attributes.Remove("style");
						}
						else
						{
							htmlGenericControl.Attributes.Add("style", "display: none");
							linkButton.Attributes.Remove("style");
						}
						checkBox.Attributes.Add("onclick", "SetLink('" + checkBox.ClientID + "', '" + linkButton.ClientID + "', '" + htmlGenericControl.ClientID + "');");
					}
				}
			}
			if (!text.Equals(value))
			{
				flag = !flag;
			}
			if (flag)
			{
				rows[i].Attributes.Add("style", "background-color: #ECF4FE");
			}
			value = text;
		}
		DefaultProxies.Value = stringBuilder.ToString();
	}
}
