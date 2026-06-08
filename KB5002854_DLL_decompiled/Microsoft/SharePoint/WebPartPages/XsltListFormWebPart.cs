using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class XsltListFormWebPart : BaseXsltListWebPart
{
	private const string FormXamlPrefix = "x";

	private const string FormXamlNamespace = "http://schemas.microsoft.com/winfx/2006/xaml";

	private const string FormSystemPrefix = "system";

	private const string FormSystemNamespace = "clr-namespace:System;assembly=mscorlib";

	private const string FormSharePointPrefix = "SharePoint";

	private const string FormSharePointNamespace = "Microsoft.SharePoint.WebControls";

	private const string FormGridQuery = "//UserControl/StackPanel[@x:Name='Form']/StackPanel[@x:Name='MainSections']/Grid";

	private const string FormTypeQuery = "//UserControl/StackPanel[@x:Name='Form']/StackPanel.Resources/system:String[@x:Key='FormType']";

	private const string FormModeQuery = "//UserControl/StackPanel[@x:Name='Form']/StackPanel.Resources/system:String[@x:Key='FormMode']";

	private static readonly string defaultParameterBinding = "<ParameterBinding Name=\"dvt_apos\" Location=\"Postback;Connection\"/>\r\n        <ParameterBinding Name=\"UserID\" Location=\"CAMLVariable\" DefaultValue=\"CurrentUserName\"/>\r\n        <ParameterBinding Name=\"Today\" Location=\"CAMLVariable\" DefaultValue=\"CurrentDate\"/>\r\n        <ParameterBinding Name=\"ListItemId\" Location=\"QueryString(ID)\" DefaultValue=\"0\"/>\r\n        ";

	private XmlNode _modifiedListViewXmlDom;

	private int nextId = 100;

	[WebBrowsable(false)]
	public override bool AsyncRefresh
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[WebBrowsable(false)]
	public override bool ManualRefresh
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[WebBrowsable(false)]
	public override bool AutoRefresh
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[WebBrowsable(false)]
	public override bool InitialAsyncDataFetch
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[WebBrowsable(false)]
	public override int AutoRefreshInterval
	{
		get
		{
			return base.AutoRefreshInterval;
		}
		set
		{
			base.AutoRefreshInterval = value;
		}
	}

	public override bool CanHaveServerControls => true;

	public override bool AllowXSLTEditing => false;

	[Browsable(false)]
	[Obsolete("Use XSLTListFormWebPart.PageType instead")]
	public int FormType
	{
		get
		{
			return (int)((IListWebPart)this).PageType;
		}
		set
		{
			((IListWebPart)this).PageType = (PAGETYPE)value;
		}
	}

	[Browsable(false)]
	[Obsolete("Use XSLTListFormWebPart.PageType instead")]
	[WebPartStorage(Storage.Shared)]
	public SPControlMode ControlMode
	{
		get
		{
			return ListFormWebPart.PageTypeToControlMode(((IListWebPart)this).PageType);
		}
		set
		{
			((IListWebPart)this).PageType = ListFormWebPart.ControlModeToPageType(value);
		}
	}

	[DefaultValue("")]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataViewWebPartParameterBindingsLiteral", "Miscellaneous", "DataViewWebPartParameterBindingsDescription")]
	[WebBrowsable(false)]
	public override string ParameterBindings
	{
		get
		{
			if (string.IsNullOrEmpty(_paramBindings))
			{
				_paramBindings = ((view != null && view.BaseViewID == "0") ? string.Empty : defaultParameterBinding);
				string text = null;
				if (view != null)
				{
					text = view.ParameterBindings;
				}
				if (!string.IsNullOrEmpty(text))
				{
					_paramBindings += text;
				}
			}
			return _paramBindings;
		}
		set
		{
			base.ParameterBindings = value;
		}
	}

	internal override string ParameterValueSelectId => "ListItemId";

	internal override XmlNode ListViewXmlDom
	{
		get
		{
			if (_modifiedListViewXmlDom == null)
			{
				if (string.IsNullOrEmpty(XmlDefinition) && string.IsNullOrEmpty(base.XmlDefinitionLink))
				{
					XmlDefinition = GenerateFormXml(((IListWebPart)this).PageType, SPList);
				}
				_modifiedListViewXmlDom = base.ListViewXmlDom;
				AddContentTypeSpecificFieldsIfNeeded(_modifiedListViewXmlDom);
			}
			return _modifiedListViewXmlDom;
		}
	}

	public XsltListFormWebPart()
	{
		defaultXSLName = "formxml.xsl";
	}

	public override IDataSource GetDataSource()
	{
		if (_dataSource != null)
		{
			return _dataSource;
		}
		_dataSource = base.GetDataSource();
		if (_dataSource == null && SPList != null)
		{
			SPDataSource sPDataSource = new SPDataSource(SPList);
			sPDataSource.DataSourceMode = SPDataSourceMode.ListItem;
			SPDataSource sPDataSource2 = sPDataSource;
			DataFormParameter dataFormParameter = new DataFormParameter();
			dataFormParameter.Name = "ListItemId";
			dataFormParameter.ParameterKey = "ListItemId";
			dataFormParameter.PropertyName = "ParameterValues";
			dataFormParameter.DefaultValue = "0";
			DataFormParameter parameter = dataFormParameter;
			sPDataSource2.SelectParameters.Add(parameter);
			sPDataSource2.InsertParameters.Add(parameter);
			sPDataSource2.UpdateParameters.Add(parameter);
			sPDataSource2.DeleteParameters.Add(parameter);
			if (base.WebId != Guid.Empty)
			{
				Parameter parameter2 = new Parameter();
				parameter2.Name = "WebID";
				parameter2.DefaultValue = base.WebId.ToString();
				Parameter parameter3 = parameter2;
				sPDataSource2.SelectParameters.Add(parameter3);
				sPDataSource2.InsertParameters.Add(parameter3);
				sPDataSource2.UpdateParameters.Add(parameter3);
				sPDataSource2.DeleteParameters.Add(parameter3);
			}
			_dataSource = sPDataSource2;
		}
		if (_dataSource is SPDataSource sPDataSource3 && SPList == null)
		{
			SPList = sPDataSource3.List;
		}
		return _dataSource;
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		if (ListViewXmlDom != null)
		{
			argList.AddParameter("XmlDefinition", string.Empty, ListViewXmlDom);
			if (!string.IsNullOrEmpty((string)base.ParameterValues.Collection["ListItemId"]))
			{
				argList.AddParameter("ItemID", string.Empty, (string)base.ParameterValues.Collection["ListItemId"]);
			}
		}
	}

	protected override bool PreprocessSinglePostBackEvent(string command)
	{
		if (DoesPostbackEqualEvent(command, "__workflowTaskCompleteThis", checkForEqualsBracket: true, out var modifiedCommandStr))
		{
			if (SPList == null)
			{
				return false;
			}
			int result = 0;
			if (!int.TryParse(modifiedCommandStr, out result))
			{
				return false;
			}
			_ = SPList;
			FlatIntermediateFormAction flatIntermediateFormAction = null;
			foreach (FlatIntermediateFormAction intermediateFormAction in base.IntermediateFormActions)
			{
				if (intermediateFormAction.Keys.Contains("ID") && intermediateFormAction.Keys["ID"] != null && intermediateFormAction.Keys["ID"].ToString() == modifiedCommandStr)
				{
					flatIntermediateFormAction = intermediateFormAction;
				}
			}
			if (SPList.Fields[SPBuiltInFieldId.FormData] != null)
			{
				string internalName = SPList.Fields[SPBuiltInFieldId.FormData].InternalName;
				string value = "Completed";
				if (flatIntermediateFormAction == null)
				{
					OrderedDictionary orderedDictionary = new OrderedDictionary();
					OrderedDictionary newValues = new OrderedDictionary();
					OrderedDictionary oldValues = new OrderedDictionary();
					orderedDictionary["ID"] = modifiedCommandStr;
					flatIntermediateFormAction = new FlatIntermediateFormAction(OpType._opUpdate, orderedDictionary, newValues, oldValues);
					base.IntermediateFormActions.Add(flatIntermediateFormAction);
				}
				if (flatIntermediateFormAction.NewValues.Contains(internalName))
				{
					flatIntermediateFormAction.NewValues[internalName] = value;
				}
				else
				{
					string value2 = (string)SPList.GetItemById(result)[internalName];
					flatIntermediateFormAction.NewValues[internalName] = value;
					flatIntermediateFormAction.OldValues[internalName] = value2;
				}
			}
			return true;
		}
		return false;
	}

	private void AddContentTypeSpecificFieldsIfNeeded(XmlNode startingFormXmlDom)
	{
		if (string.IsNullOrEmpty(base.ViewContentTypeId))
		{
			return;
		}
		SPContentTypeId contentTypeId = new SPContentTypeId(base.ViewContentTypeId);
		_dataSource = base.GetDataSource();
		if (SPList == null || !SPList.ContentTypes.ContainsImmediateChildOf(contentTypeId))
		{
			return;
		}
		SPContentTypeId id = SPList.ContentTypes.BestMatch(contentTypeId);
		SPContentType sPContentType = SPList.ContentTypes[id];
		XmlDocument ownerDocument = startingFormXmlDom.OwnerDocument;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(ownerDocument.NameTable);
		xmlNamespaceManager.AddNamespace("x", "http://schemas.microsoft.com/winfx/2006/xaml");
		xmlNamespaceManager.AddNamespace("system", "clr-namespace:System;assembly=mscorlib");
		XmlNode xmlNode = startingFormXmlDom.SelectSingleNode("//UserControl/StackPanel[@x:Name='Form']/StackPanel[@x:Name='MainSections']/Grid", xmlNamespaceManager);
		if (xmlNode == null)
		{
			return;
		}
		uint num = 0u;
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("Grid.RowDefinitions");
		if (xmlNode2 != null)
		{
			XmlNodeList xmlNodeList = xmlNode2.SelectNodes("RowDefinition");
			if (xmlNodeList != null && xmlNodeList.Count > 0)
			{
				num = (uint)xmlNodeList.Count;
			}
		}
		else
		{
			XmlElement newChild = ownerDocument.CreateElement("Grid.RowDefinitions");
			xmlNode.AppendChild(newChild);
		}
		SPControlMode formMode = ListFormWebPart.PageTypeToControlMode(((IListWebPart)this).PageType);
		bool flag = IsWorkflowFormType(startingFormXmlDom, xmlNamespaceManager, out formMode);
		if (formMode == SPControlMode.Invalid)
		{
			formMode = SPControlMode.New;
		}
		foreach (SPFieldLink fieldLink in sPContentType.FieldLinks)
		{
			SPField fieldById = SPList.Fields.GetFieldById(fieldLink.Id, bThrowException: false);
			if (fieldById == null)
			{
				continue;
			}
			bool flag2 = flag && formMode == SPControlMode.Edit && SPBuiltInFieldId.Contains(fieldById.Id);
			if ((!flag2 || !(fieldById.Id != SPBuiltInFieldId.Title)) && ShowField(fieldById, formMode))
			{
				XmlElement newChild2 = ownerDocument.CreateElement("RowDefinition");
				xmlNode2.AppendChild(newChild2);
				XmlElement xmlElement = ownerDocument.CreateElement("SharePoint:FieldLabel", "Microsoft.SharePoint.WebControls");
				xmlElement.SetAttribute("Grid.Column", "0");
				xmlElement.SetAttribute("Grid.Row", num.ToString(CultureInfo.InvariantCulture));
				if (flag2)
				{
					xmlElement.SetAttribute("ControlMode", SPControlMode.Display.ToString());
				}
				else
				{
					xmlElement.SetAttribute("ControlMode", formMode.ToString());
				}
				xmlElement.SetAttribute("FieldName", fieldById.InternalName);
				xmlNode.AppendChild(xmlElement);
				XmlElement xmlElement2 = ownerDocument.CreateElement("Comment");
				xmlElement2.SetAttribute("FieldName", fieldById.Title);
				xmlElement2.SetAttribute("FieldInternalName", fieldById.InternalName);
				xmlElement2.SetAttribute("FieldType", fieldById.TypeAsString);
				xmlNode.AppendChild(xmlElement2);
				XmlElement xmlElement3 = ownerDocument.CreateElement("SharePoint:FormField", "Microsoft.SharePoint.WebControls");
				xmlElement3.SetAttribute("Grid.Column", "1");
				xmlElement3.SetAttribute("Grid.Row", num.ToString(CultureInfo.InvariantCulture));
				if (flag2)
				{
					xmlElement3.SetAttribute("ControlMode", SPControlMode.Display.ToString());
				}
				else
				{
					xmlElement3.SetAttribute("ControlMode", formMode.ToString());
				}
				xmlElement3.SetAttribute("FieldName", fieldById.InternalName);
				xmlElement3.SetAttribute("IncludeDescription", "True");
				xmlNode.AppendChild(xmlElement3);
				num++;
			}
		}
	}

	private bool IsWorkflowFormType(XmlNode formXmlNode, XmlNamespaceManager names, out SPControlMode formMode)
	{
		if (formXmlNode == null)
		{
			throw new ArgumentNullException("formXmlNode");
		}
		if (names == null)
		{
			throw new ArgumentNullException("names");
		}
		bool result = false;
		SPControlMode sPControlMode = SPControlMode.Invalid;
		XmlNode xmlNode = formXmlNode.SelectSingleNode("//UserControl/StackPanel[@x:Name='Form']/StackPanel.Resources/system:String[@x:Key='FormType']", names);
		if (xmlNode != null && xmlNode.InnerText.Equals("Workflow"))
		{
			result = true;
			XmlNode xmlNode2 = formXmlNode.SelectSingleNode("//UserControl/StackPanel[@x:Name='Form']/StackPanel.Resources/system:String[@x:Key='FormMode']", names);
			if (xmlNode2 != null && !string.IsNullOrEmpty(xmlNode2.InnerText))
			{
				if (xmlNode2.InnerText.Equals("Display"))
				{
					sPControlMode = SPControlMode.Display;
				}
				else if (xmlNode2.InnerText.Equals("Edit"))
				{
					sPControlMode = SPControlMode.Edit;
				}
				else if (xmlNode2.InnerText.Equals("New"))
				{
					sPControlMode = SPControlMode.New;
				}
			}
		}
		formMode = sPControlMode;
		return result;
	}

	private string GenerateNewID(string basename)
	{
		nextId++;
		return basename + nextId;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void CreateWebPartMenu()
	{
		MenuItem menuItem = base.WebPartMenu.MenuItems.ItemFromID("MSOMenu_Export");
		if (menuItem != null)
		{
			base.WebPartMenu.MenuItems.Remove(menuItem);
		}
	}

	public static string GenerateFormXml(PAGETYPE pageType, SPList list)
	{
		return GenerateFormXml(ListFormWebPart.PageTypeToControlMode(pageType), list);
	}

	private static bool ShowField(SPField field, SPControlMode formMode)
	{
		bool result = true;
		if (field.Hidden)
		{
			result = false;
		}
		else if (formMode == SPControlMode.Display && field.ShowInDisplayForm == false)
		{
			result = false;
		}
		else if (formMode == SPControlMode.Edit && field.ShowInEditForm == false)
		{
			result = false;
		}
		else if (formMode == SPControlMode.New && field.ShowInNewForm == false)
		{
			result = false;
		}
		return result;
	}

	public static string GenerateFormXml(SPControlMode formMode, SPList list)
	{
		uint num = 0u;
		StringBuilder stringBuilder = new StringBuilder();
		if (formMode == SPControlMode.Invalid)
		{
			formMode = SPControlMode.New;
		}
		stringBuilder.Append("<UserControl x:Class=\"FormXmlToXaml.UserControl2\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" xmlns:SharePoint=\"Microsoft.SharePoint.WebControls\" xmlns:system=\"clr-namespace:System;assembly=mscorlib\">");
		stringBuilder.Append("<StackPanel x:Name=\"Form\">");
		stringBuilder.Append("\n<StackPanel.Resources>\n<system:String x:Key=\"FormMode\">");
		stringBuilder.Append(formMode.ToString());
		stringBuilder.Append("</system:String>\n<system:String x:Key=\"FormType\">ListForm</system:String>\n</StackPanel.Resources>");
		stringBuilder.Append("\n<StackPanel x:Name=\"MainSections\"><Grid><Grid.ColumnDefinitions>");
		stringBuilder.Append("\n<ColumnDefinition Style=\"{StaticResource ms-formlabel}\"/>");
		stringBuilder.Append("\n<ColumnDefinition Style=\"{StaticResource ms-formbody}\"/>");
		stringBuilder.Append("\n</Grid.ColumnDefinitions><Grid.RowDefinitions>");
		foreach (SPField field in list.Fields)
		{
			if (ShowField(field, formMode))
			{
				stringBuilder.Append("\n<RowDefinition />");
			}
		}
		stringBuilder.Append("\n</Grid.RowDefinitions>");
		foreach (SPField field2 in list.Fields)
		{
			if (ShowField(field2, formMode))
			{
				stringBuilder.Append("\n<SharePoint:FieldLabel Grid.Column=\"0\" Grid.Row=\"");
				stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append("\" ControlMode=\"");
				stringBuilder.Append(formMode.ToString());
				stringBuilder.Append("\" FieldName=\"");
				stringBuilder.Append(field2.InternalName);
				stringBuilder.Append("\" />");
				stringBuilder.Append("\n<Comment FieldName=\"");
				stringBuilder.Append(SPHttpUtility.XmlValueEncode(field2.Title));
				stringBuilder.Append("\" FieldInternalName=\"");
				stringBuilder.Append(field2.InternalName);
				stringBuilder.Append("\" FieldType=\"");
				stringBuilder.Append(field2.TypeAsString);
				stringBuilder.Append("\" />");
				stringBuilder.Append("\n<SharePoint:FormField Grid.Column=\"1\" Grid.Row=\"");
				stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append("\" ControlMode=\"");
				stringBuilder.Append(formMode.ToString());
				stringBuilder.Append("\" FieldName=\"");
				stringBuilder.Append(field2.InternalName);
				stringBuilder.Append("\" IncludeDescription=\"True\"/>");
				num++;
			}
		}
		stringBuilder.Append("\n</Grid>\n</StackPanel>\n</StackPanel>\n</UserControl>");
		return stringBuilder.ToString();
	}
}
