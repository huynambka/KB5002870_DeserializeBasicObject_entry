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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FEE RID: 12270
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class XsltListFormWebPart : BaseXsltListWebPart
	{
		// Token: 0x0601DB9D RID: 121757 RVA: 0x00A45C54 File Offset: 0x00A43E54
		public XsltListFormWebPart()
		{
			this.defaultXSLName = "formxml.xsl";
		}

		// Token: 0x170098D6 RID: 39126
		// (get) Token: 0x0601DB9E RID: 121758 RVA: 0x00A45C6F File Offset: 0x00A43E6F
		// (set) Token: 0x0601DB9F RID: 121759 RVA: 0x00A45C72 File Offset: 0x00A43E72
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

		// Token: 0x170098D7 RID: 39127
		// (get) Token: 0x0601DBA0 RID: 121760 RVA: 0x00A45C74 File Offset: 0x00A43E74
		// (set) Token: 0x0601DBA1 RID: 121761 RVA: 0x00A45C77 File Offset: 0x00A43E77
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

		// Token: 0x170098D8 RID: 39128
		// (get) Token: 0x0601DBA2 RID: 121762 RVA: 0x00A45C79 File Offset: 0x00A43E79
		// (set) Token: 0x0601DBA3 RID: 121763 RVA: 0x00A45C7C File Offset: 0x00A43E7C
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

		// Token: 0x170098D9 RID: 39129
		// (get) Token: 0x0601DBA4 RID: 121764 RVA: 0x00A45C7E File Offset: 0x00A43E7E
		// (set) Token: 0x0601DBA5 RID: 121765 RVA: 0x00A45C81 File Offset: 0x00A43E81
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

		// Token: 0x170098DA RID: 39130
		// (get) Token: 0x0601DBA6 RID: 121766 RVA: 0x00A45C83 File Offset: 0x00A43E83
		// (set) Token: 0x0601DBA7 RID: 121767 RVA: 0x00A45C8B File Offset: 0x00A43E8B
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

		// Token: 0x170098DB RID: 39131
		// (get) Token: 0x0601DBA8 RID: 121768 RVA: 0x00A45C94 File Offset: 0x00A43E94
		public override bool CanHaveServerControls
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170098DC RID: 39132
		// (get) Token: 0x0601DBA9 RID: 121769 RVA: 0x00A45C97 File Offset: 0x00A43E97
		public override bool AllowXSLTEditing
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170098DD RID: 39133
		// (get) Token: 0x0601DBAB RID: 121771 RVA: 0x00A45CA3 File Offset: 0x00A43EA3
		// (set) Token: 0x0601DBAA RID: 121770 RVA: 0x00A45C9A File Offset: 0x00A43E9A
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

		// Token: 0x170098DE RID: 39134
		// (get) Token: 0x0601DBAC RID: 121772 RVA: 0x00A45CAB File Offset: 0x00A43EAB
		// (set) Token: 0x0601DBAD RID: 121773 RVA: 0x00A45CB8 File Offset: 0x00A43EB8
		[WebPartStorage(Storage.Shared)]
		[Browsable(false)]
		[Obsolete("Use XSLTListFormWebPart.PageType instead")]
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

		// Token: 0x170098DF RID: 39135
		// (get) Token: 0x0601DBAE RID: 121774 RVA: 0x00A45CC8 File Offset: 0x00A43EC8
		// (set) Token: 0x0601DBAF RID: 121775 RVA: 0x00A45D49 File Offset: 0x00A43F49
		[Resources("DataViewWebPartParameterBindingsLiteral", "Miscellaneous", "DataViewWebPartParameterBindingsDescription")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Personalizable(PersonalizationScope.Shared)]
		[DefaultValue("")]
		[WebBrowsable(false)]
		public override string ParameterBindings
		{
			get
			{
				if (string.IsNullOrEmpty(this._paramBindings))
				{
					this._paramBindings = ((this.view != null && this.view.BaseViewID == "0") ? string.Empty : XsltListFormWebPart.defaultParameterBinding);
					string text = null;
					if (this.view != null)
					{
						text = this.view.ParameterBindings;
					}
					if (!string.IsNullOrEmpty(text))
					{
						this._paramBindings += text;
					}
				}
				return this._paramBindings;
			}
			set
			{
				base.ParameterBindings = value;
			}
		}

		// Token: 0x0601DBB0 RID: 121776 RVA: 0x00A45D54 File Offset: 0x00A43F54
		public override IDataSource GetDataSource()
		{
			if (this._dataSource != null)
			{
				return this._dataSource;
			}
			this._dataSource = base.GetDataSource();
			if (this._dataSource == null && this.SPList != null)
			{
				SPDataSource spdataSource = new SPDataSource(this.SPList)
				{
					DataSourceMode = SPDataSourceMode.ListItem
				};
				DataFormParameter dataFormParameter = new DataFormParameter
				{
					Name = "ListItemId",
					ParameterKey = "ListItemId",
					PropertyName = "ParameterValues",
					DefaultValue = "0"
				};
				spdataSource.SelectParameters.Add(dataFormParameter);
				spdataSource.InsertParameters.Add(dataFormParameter);
				spdataSource.UpdateParameters.Add(dataFormParameter);
				spdataSource.DeleteParameters.Add(dataFormParameter);
				if (base.WebId != Guid.Empty)
				{
					Parameter parameter = new Parameter
					{
						Name = "WebID",
						DefaultValue = base.WebId.ToString()
					};
					spdataSource.SelectParameters.Add(parameter);
					spdataSource.InsertParameters.Add(parameter);
					spdataSource.UpdateParameters.Add(parameter);
					spdataSource.DeleteParameters.Add(parameter);
				}
				this._dataSource = spdataSource;
			}
			SPDataSource spdataSource2 = this._dataSource as SPDataSource;
			if (spdataSource2 != null && this.SPList == null)
			{
				this.SPList = spdataSource2.List;
			}
			return this._dataSource;
		}

		// Token: 0x0601DBB1 RID: 121777 RVA: 0x00A45EC0 File Offset: 0x00A440C0
		protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
		{
			if (this.ListViewXmlDom == null)
			{
				return;
			}
			argList.AddParameter("XmlDefinition", string.Empty, this.ListViewXmlDom);
			if (!string.IsNullOrEmpty((string)base.ParameterValues.Collection["ListItemId"]))
			{
				argList.AddParameter("ItemID", string.Empty, (string)base.ParameterValues.Collection["ListItemId"]);
			}
		}

		// Token: 0x170098E0 RID: 39136
		// (get) Token: 0x0601DBB2 RID: 121778 RVA: 0x00A45F37 File Offset: 0x00A44137
		internal override string ParameterValueSelectId
		{
			get
			{
				return "ListItemId";
			}
		}

		// Token: 0x0601DBB3 RID: 121779 RVA: 0x00A45F40 File Offset: 0x00A44140
		protected override bool PreprocessSinglePostBackEvent(string command)
		{
			string text;
			if (!base.DoesPostbackEqualEvent(command, "__workflowTaskCompleteThis", true, out text))
			{
				return false;
			}
			if (this.SPList == null)
			{
				return false;
			}
			int num = 0;
			if (!int.TryParse(text, out num))
			{
				return false;
			}
			SPList splist = this.SPList;
			DataFormWebPart.FlatIntermediateFormAction flatIntermediateFormAction = null;
			foreach (object obj in base.IntermediateFormActions)
			{
				DataFormWebPart.FlatIntermediateFormAction flatIntermediateFormAction2 = (DataFormWebPart.FlatIntermediateFormAction)obj;
				if (flatIntermediateFormAction2.Keys.Contains("ID") && flatIntermediateFormAction2.Keys["ID"] != null && flatIntermediateFormAction2.Keys["ID"].ToString() == text)
				{
					flatIntermediateFormAction = flatIntermediateFormAction2;
				}
			}
			if (this.SPList.Fields[SPBuiltInFieldId.FormData] != null)
			{
				string internalName = this.SPList.Fields[SPBuiltInFieldId.FormData].InternalName;
				string text2 = "Completed";
				if (flatIntermediateFormAction == null)
				{
					OrderedDictionary orderedDictionary = new OrderedDictionary();
					OrderedDictionary orderedDictionary2 = new OrderedDictionary();
					OrderedDictionary orderedDictionary3 = new OrderedDictionary();
					orderedDictionary["ID"] = text;
					flatIntermediateFormAction = new DataFormWebPart.FlatIntermediateFormAction(DataFormWebPart.OpType._opUpdate, orderedDictionary, orderedDictionary2, orderedDictionary3);
					base.IntermediateFormActions.Add(flatIntermediateFormAction);
				}
				if (flatIntermediateFormAction.NewValues.Contains(internalName))
				{
					flatIntermediateFormAction.NewValues[internalName] = text2;
				}
				else
				{
					string text3 = (string)this.SPList.GetItemById(num)[internalName];
					flatIntermediateFormAction.NewValues[internalName] = text2;
					flatIntermediateFormAction.OldValues[internalName] = text3;
				}
			}
			return true;
		}

		// Token: 0x170098E1 RID: 39137
		// (get) Token: 0x0601DBB4 RID: 121780 RVA: 0x00A460E8 File Offset: 0x00A442E8
		internal override XmlNode ListViewXmlDom
		{
			get
			{
				if (this._modifiedListViewXmlDom == null)
				{
					if (string.IsNullOrEmpty(this.XmlDefinition) && string.IsNullOrEmpty(base.XmlDefinitionLink))
					{
						this.XmlDefinition = XsltListFormWebPart.GenerateFormXml(((IListWebPart)this).PageType, this.SPList);
					}
					this._modifiedListViewXmlDom = base.ListViewXmlDom;
					this.AddContentTypeSpecificFieldsIfNeeded(this._modifiedListViewXmlDom);
				}
				return this._modifiedListViewXmlDom;
			}
		}

		// Token: 0x0601DBB5 RID: 121781 RVA: 0x00A4614C File Offset: 0x00A4434C
		private void AddContentTypeSpecificFieldsIfNeeded(XmlNode startingFormXmlDom)
		{
			if (string.IsNullOrEmpty(base.ViewContentTypeId))
			{
				return;
			}
			SPContentTypeId spcontentTypeId = new SPContentTypeId(base.ViewContentTypeId);
			this._dataSource = base.GetDataSource();
			if (this.SPList == null)
			{
				return;
			}
			if (!this.SPList.ContentTypes.ContainsImmediateChildOf(spcontentTypeId))
			{
				return;
			}
			SPContentTypeId spcontentTypeId2 = this.SPList.ContentTypes.BestMatch(spcontentTypeId);
			SPContentType spcontentType = this.SPList.ContentTypes[spcontentTypeId2];
			XmlDocument ownerDocument = startingFormXmlDom.OwnerDocument;
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(ownerDocument.NameTable);
			xmlNamespaceManager.AddNamespace("x", "http://schemas.microsoft.com/winfx/2006/xaml");
			xmlNamespaceManager.AddNamespace("system", "clr-namespace:System;assembly=mscorlib");
			XmlNode xmlNode = startingFormXmlDom.SelectSingleNode("//UserControl/StackPanel[@x:Name='Form']/StackPanel[@x:Name='MainSections']/Grid", xmlNamespaceManager);
			if (xmlNode == null)
			{
				return;
			}
			uint num = 0U;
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
				XmlElement xmlElement = ownerDocument.CreateElement("Grid.RowDefinitions");
				xmlNode.AppendChild(xmlElement);
			}
			SPControlMode spcontrolMode = ListFormWebPart.PageTypeToControlMode(((IListWebPart)this).PageType);
			bool flag = this.IsWorkflowFormType(startingFormXmlDom, xmlNamespaceManager, out spcontrolMode);
			if (spcontrolMode == SPControlMode.Invalid)
			{
				spcontrolMode = SPControlMode.New;
			}
			foreach (object obj in spcontentType.FieldLinks)
			{
				SPFieldLink spfieldLink = (SPFieldLink)obj;
				SPField fieldById = this.SPList.Fields.GetFieldById(spfieldLink.Id, false);
				if (fieldById != null)
				{
					bool flag2 = flag && spcontrolMode == SPControlMode.Edit && SPBuiltInFieldId.Contains(fieldById.Id);
					if ((!flag2 || !(fieldById.Id != SPBuiltInFieldId.Title)) && XsltListFormWebPart.ShowField(fieldById, spcontrolMode))
					{
						XmlElement xmlElement2 = ownerDocument.CreateElement("RowDefinition");
						xmlNode2.AppendChild(xmlElement2);
						XmlElement xmlElement3 = ownerDocument.CreateElement("SharePoint:FieldLabel", "Microsoft.SharePoint.WebControls");
						xmlElement3.SetAttribute("Grid.Column", "0");
						xmlElement3.SetAttribute("Grid.Row", num.ToString(CultureInfo.InvariantCulture));
						if (flag2)
						{
							xmlElement3.SetAttribute("ControlMode", SPControlMode.Display.ToString());
						}
						else
						{
							xmlElement3.SetAttribute("ControlMode", spcontrolMode.ToString());
						}
						xmlElement3.SetAttribute("FieldName", fieldById.InternalName);
						xmlNode.AppendChild(xmlElement3);
						XmlElement xmlElement4 = ownerDocument.CreateElement("Comment");
						xmlElement4.SetAttribute("FieldName", fieldById.Title);
						xmlElement4.SetAttribute("FieldInternalName", fieldById.InternalName);
						xmlElement4.SetAttribute("FieldType", fieldById.TypeAsString);
						xmlNode.AppendChild(xmlElement4);
						XmlElement xmlElement5 = ownerDocument.CreateElement("SharePoint:FormField", "Microsoft.SharePoint.WebControls");
						xmlElement5.SetAttribute("Grid.Column", "1");
						xmlElement5.SetAttribute("Grid.Row", num.ToString(CultureInfo.InvariantCulture));
						if (flag2)
						{
							xmlElement5.SetAttribute("ControlMode", SPControlMode.Display.ToString());
						}
						else
						{
							xmlElement5.SetAttribute("ControlMode", spcontrolMode.ToString());
						}
						xmlElement5.SetAttribute("FieldName", fieldById.InternalName);
						xmlElement5.SetAttribute("IncludeDescription", "True");
						xmlNode.AppendChild(xmlElement5);
						num += 1U;
					}
				}
			}
		}

		// Token: 0x0601DBB6 RID: 121782 RVA: 0x00A464DC File Offset: 0x00A446DC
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
			bool flag = false;
			SPControlMode spcontrolMode = SPControlMode.Invalid;
			XmlNode xmlNode = formXmlNode.SelectSingleNode("//UserControl/StackPanel[@x:Name='Form']/StackPanel.Resources/system:String[@x:Key='FormType']", names);
			if (xmlNode != null && xmlNode.InnerText.Equals("Workflow"))
			{
				flag = true;
				XmlNode xmlNode2 = formXmlNode.SelectSingleNode("//UserControl/StackPanel[@x:Name='Form']/StackPanel.Resources/system:String[@x:Key='FormMode']", names);
				if (xmlNode2 != null && !string.IsNullOrEmpty(xmlNode2.InnerText))
				{
					if (xmlNode2.InnerText.Equals("Display"))
					{
						spcontrolMode = SPControlMode.Display;
					}
					else if (xmlNode2.InnerText.Equals("Edit"))
					{
						spcontrolMode = SPControlMode.Edit;
					}
					else if (xmlNode2.InnerText.Equals("New"))
					{
						spcontrolMode = SPControlMode.New;
					}
				}
			}
			formMode = spcontrolMode;
			return flag;
		}

		// Token: 0x0601DBB7 RID: 121783 RVA: 0x00A4658E File Offset: 0x00A4478E
		private string GenerateNewID(string basename)
		{
			this.nextId++;
			return basename + this.nextId;
		}

		// Token: 0x0601DBB8 RID: 121784 RVA: 0x00A465B0 File Offset: 0x00A447B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void CreateWebPartMenu()
		{
			MenuItem menuItem = base.WebPartMenu.MenuItems.ItemFromID("MSOMenu_Export");
			if (menuItem != null)
			{
				base.WebPartMenu.MenuItems.Remove(menuItem);
			}
		}

		// Token: 0x0601DBB9 RID: 121785 RVA: 0x00A465E7 File Offset: 0x00A447E7
		public static string GenerateFormXml(PAGETYPE pageType, SPList list)
		{
			return XsltListFormWebPart.GenerateFormXml(ListFormWebPart.PageTypeToControlMode(pageType), list);
		}

		// Token: 0x0601DBBA RID: 121786 RVA: 0x00A465F8 File Offset: 0x00A447F8
		private static bool ShowField(SPField field, SPControlMode formMode)
		{
			bool flag = true;
			if (field.Hidden)
			{
				flag = false;
			}
			else if (formMode == SPControlMode.Display && field.ShowInDisplayForm == false)
			{
				flag = false;
			}
			else if (formMode == SPControlMode.Edit && field.ShowInEditForm == false)
			{
				flag = false;
			}
			else if (formMode == SPControlMode.New && field.ShowInNewForm == false)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601DBBB RID: 121787 RVA: 0x00A46680 File Offset: 0x00A44880
		public static string GenerateFormXml(SPControlMode formMode, SPList list)
		{
			uint num = 0U;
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
			foreach (object obj in list.Fields)
			{
				SPField spfield = (SPField)obj;
				if (XsltListFormWebPart.ShowField(spfield, formMode))
				{
					stringBuilder.Append("\n<RowDefinition />");
				}
			}
			stringBuilder.Append("\n</Grid.RowDefinitions>");
			foreach (object obj2 in list.Fields)
			{
				SPField spfield2 = (SPField)obj2;
				if (XsltListFormWebPart.ShowField(spfield2, formMode))
				{
					stringBuilder.Append("\n<SharePoint:FieldLabel Grid.Column=\"0\" Grid.Row=\"");
					stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append("\" ControlMode=\"");
					stringBuilder.Append(formMode.ToString());
					stringBuilder.Append("\" FieldName=\"");
					stringBuilder.Append(spfield2.InternalName);
					stringBuilder.Append("\" />");
					stringBuilder.Append("\n<Comment FieldName=\"");
					stringBuilder.Append(SPHttpUtility.XmlValueEncode(spfield2.Title));
					stringBuilder.Append("\" FieldInternalName=\"");
					stringBuilder.Append(spfield2.InternalName);
					stringBuilder.Append("\" FieldType=\"");
					stringBuilder.Append(spfield2.TypeAsString);
					stringBuilder.Append("\" />");
					stringBuilder.Append("\n<SharePoint:FormField Grid.Column=\"1\" Grid.Row=\"");
					stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append("\" ControlMode=\"");
					stringBuilder.Append(formMode.ToString());
					stringBuilder.Append("\" FieldName=\"");
					stringBuilder.Append(spfield2.InternalName);
					stringBuilder.Append("\" IncludeDescription=\"True\"/>");
					num += 1U;
				}
			}
			stringBuilder.Append("\n</Grid>\n</StackPanel>\n</StackPanel>\n</UserControl>");
			return stringBuilder.ToString();
		}

		// Token: 0x04018EA8 RID: 102056
		private const string FormXamlPrefix = "x";

		// Token: 0x04018EA9 RID: 102057
		private const string FormXamlNamespace = "http://schemas.microsoft.com/winfx/2006/xaml";

		// Token: 0x04018EAA RID: 102058
		private const string FormSystemPrefix = "system";

		// Token: 0x04018EAB RID: 102059
		private const string FormSystemNamespace = "clr-namespace:System;assembly=mscorlib";

		// Token: 0x04018EAC RID: 102060
		private const string FormSharePointPrefix = "SharePoint";

		// Token: 0x04018EAD RID: 102061
		private const string FormSharePointNamespace = "Microsoft.SharePoint.WebControls";

		// Token: 0x04018EAE RID: 102062
		private const string FormGridQuery = "//UserControl/StackPanel[@x:Name='Form']/StackPanel[@x:Name='MainSections']/Grid";

		// Token: 0x04018EAF RID: 102063
		private const string FormTypeQuery = "//UserControl/StackPanel[@x:Name='Form']/StackPanel.Resources/system:String[@x:Key='FormType']";

		// Token: 0x04018EB0 RID: 102064
		private const string FormModeQuery = "//UserControl/StackPanel[@x:Name='Form']/StackPanel.Resources/system:String[@x:Key='FormMode']";

		// Token: 0x04018EB1 RID: 102065
		private static readonly string defaultParameterBinding = "<ParameterBinding Name=\"dvt_apos\" Location=\"Postback;Connection\"/>\r\n        <ParameterBinding Name=\"UserID\" Location=\"CAMLVariable\" DefaultValue=\"CurrentUserName\"/>\r\n        <ParameterBinding Name=\"Today\" Location=\"CAMLVariable\" DefaultValue=\"CurrentDate\"/>\r\n        <ParameterBinding Name=\"ListItemId\" Location=\"QueryString(ID)\" DefaultValue=\"0\"/>\r\n        ";

		// Token: 0x04018EB2 RID: 102066
		private XmlNode _modifiedListViewXmlDom;

		// Token: 0x04018EB3 RID: 102067
		private int nextId = 100;
	}
}
