using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public abstract class BdcFinderConfigurator : UserControl
{
	private IEntity m_entity;

	private bool m_fShowMethodPicker;

	private XmlDocument m_xdViewMethodXml;

	private string m_sCurrentFinderName;

	protected DropDownList DdlMethodPicker;

	public HiddenField HdnMethodName;

	public HiddenField HdnFilterNameControlIDs;

	public HiddenField HdnFilterTypeControlIDs;

	public HiddenField HdnFilterValControlIDs;

	protected Repeater RptrFilterList;

	protected Literal LtrlNoFiltersToConfigure;

	public bool ShowMethodPicker
	{
		get
		{
			return m_fShowMethodPicker;
		}
		set
		{
			m_fShowMethodPicker = value;
		}
	}

	private IEntity Entity
	{
		get
		{
			if (m_entity == null)
			{
				SPList list = SPContext.Current.List;
				SPListDataSource dataSource = list.DataSource;
				m_entity = dataSource.GetEntity(list.ParentWeb);
			}
			return m_entity;
		}
	}

	private string CurrentFinderName
	{
		get
		{
			return m_sCurrentFinderName;
		}
		set
		{
			m_sCurrentFinderName = value;
		}
	}

	private IMethodInstance CurrentFinderMethodInstance
	{
		get
		{
			INamedMethodInstanceDictionary methodInstances = ((IDataClass)Entity).GetMethodInstances((MethodInstanceType)1);
			IMethodInstance result = null;
			if (!((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances).TryGetValue(CurrentFinderName, ref result))
			{
				return null;
			}
			return result;
		}
	}

	private string DefaultFinderName
	{
		get
		{
			IMethodInstance defaultFinderForViewGroup = SPListDataSource.GetDefaultFinderForViewGroup(Entity, SpecificFinderName);
			return ((IMetadataStruct)defaultFinderForViewGroup).Name;
		}
	}

	private string ViewXmlFinderName
	{
		get
		{
			string result = null;
			if (ViewMethodXml != null)
			{
				XmlNode documentElement = ViewMethodXml.DocumentElement;
				result = documentElement.Attributes["Name"].Value;
			}
			return result;
		}
	}

	private static string SpecificFinderName
	{
		get
		{
			SPList list = SPContext.Current.List;
			SPListDataSource dataSource = list.DataSource;
			return dataSource.GetProperty("SpecificFinder");
		}
	}

	private XmlDocument ViewMethodXml
	{
		get
		{
			if (m_xdViewMethodXml == null && CurrentView != null)
			{
				string method = CurrentView.Method;
				if (!string.IsNullOrEmpty(method))
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(method)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					m_xdViewMethodXml = xmlDocument;
				}
			}
			return m_xdViewMethodXml;
		}
	}

	private static SPView CurrentView
	{
		get
		{
			SPViewContext viewContext = SPContext.Current.ViewContext;
			return viewContext.View;
		}
	}

	protected override void OnLoad(EventArgs evtargs)
	{
		base.OnLoad(evtargs);
		SPList list = SPContext.Current.List;
		if (list == null || !list.HasExternalDataSource)
		{
			Visible = false;
		}
		if (Visible && !Page.IsPostBack)
		{
			CurrentFinderName = ViewXmlFinderName;
			if (string.IsNullOrEmpty(CurrentFinderName))
			{
				CurrentFinderName = DefaultFinderName;
			}
			InitializeMethodPicker();
			if (!ShowMethodPicker)
			{
				DdlMethodPicker.Visible = false;
			}
			HdnMethodName.Value = CurrentFinderName;
			PopulateFilterConfig();
		}
	}

	protected void MethodPicker_OnSelectionChanged(object sender, EventArgs e)
	{
		if (DdlMethodPicker.SelectedIndex >= 0)
		{
			CurrentFinderName = DdlMethodPicker.SelectedItem.Value;
			HdnMethodName.Value = CurrentFinderName;
			PopulateFilterConfig();
		}
	}

	private void InitializeMethodPicker()
	{
		DdlMethodPicker.Items.Clear();
		ICollection<IMethodInstance> values = ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)Entity).GetMethodInstances((MethodInstanceType)1)).Values;
		IView specificFinderView = Entity.GetSpecificFinderView(SpecificFinderName);
		ListItem listItem = null;
		bool flag = false;
		foreach (IMethodInstance item in values)
		{
			IView finderView = Entity.GetFinderView(((IMetadataStruct)item).Name);
			if (SPExternalList.MethodInViewGroup(Entity, item, finderView, specificFinderView))
			{
				ListItem listItem2 = new ListItem(((IMetadataStruct)item).Name);
				DdlMethodPicker.Items.Add(listItem2);
				if (listItem == null && item.IsDefault)
				{
					listItem = listItem2;
				}
				if (((IMetadataStruct)item).Name == CurrentFinderName)
				{
					flag = true;
					listItem2.Selected = true;
				}
			}
		}
		if (!flag)
		{
			listItem.Selected = true;
		}
	}

	private void PopulateFilterConfig()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		XmlDocument viewMethodXml = ViewMethodXml;
		IFilterCollection filters = CurrentFinderMethodInstance.GetFilters();
		if (((IReadOnlyCollection<IFilter>)(object)filters).Count == 0)
		{
			RptrFilterList.Visible = false;
			LtrlNoFiltersToConfigure.Visible = true;
		}
		else
		{
			ArrayList arrayList = new ArrayList();
			foreach (IFilter item in (IEnumerable<IFilter>)filters)
			{
				IUserInputFilter val = (IUserInputFilter)(object)((item is IUserInputFilter) ? item : null);
				if (val == null)
				{
					continue;
				}
				Type valueType = val.GetValueType();
				IFilterDescriptor filterDescriptor = item.FilterDescriptor;
				if ((int)filterDescriptor.Type == 21)
				{
					continue;
				}
				BdcFilterInfo bdcFilterInfo = new BdcFilterInfo();
				bdcFilterInfo.Name = ((IMetadataStruct)filterDescriptor).Name;
				bdcFilterInfo.DisplayName = BdcClientUtil.GetLocalizedName((IMetadataObject)(object)filterDescriptor);
				bdcFilterInfo.FilterType = valueType.FullName;
				bdcFilterInfo.Value = null;
				if (ViewMethodXml != null)
				{
					string xpath = "Method/Filter[@Name='" + ((IMetadataStruct)filterDescriptor).Name + "']";
					XmlNode xmlNode = viewMethodXml.SelectSingleNode(xpath);
					if (xmlNode != null)
					{
						bdcFilterInfo.Value = xmlNode.Attributes["Value"].Value;
					}
				}
				arrayList.Add(bdcFilterInfo);
			}
			RptrFilterList.DataSource = arrayList;
			RptrFilterList.DataBind();
		}
		StringBuilder stringBuilder = new StringBuilder(512);
		StringBuilder stringBuilder2 = new StringBuilder(512);
		StringBuilder stringBuilder3 = new StringBuilder(512);
		foreach (Control control3 in RptrFilterList.Controls)
		{
			if (!(control3.GetType() == typeof(RepeaterItem)))
			{
				continue;
			}
			foreach (Control control4 in control3.Controls)
			{
				if (control4.GetType() == typeof(HiddenField))
				{
					if (control4.ID == "hdnFilterName")
					{
						stringBuilder.Append(control4.UniqueID);
						stringBuilder.Append(";");
					}
					else if (control4.ID == "hdnFilterType")
					{
						stringBuilder2.Append(control4.UniqueID);
						stringBuilder2.Append(";");
					}
				}
				else if (control4.GetType() == typeof(TextBox) && control4.ID == "txtboxValue")
				{
					stringBuilder3.Append(control4.UniqueID);
					stringBuilder3.Append(";");
				}
			}
		}
		HdnFilterNameControlIDs.Value = stringBuilder.ToString();
		HdnFilterTypeControlIDs.Value = stringBuilder2.ToString();
		HdnFilterValControlIDs.Value = stringBuilder3.ToString();
	}
}
