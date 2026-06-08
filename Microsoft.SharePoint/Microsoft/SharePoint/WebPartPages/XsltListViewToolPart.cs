using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E73 RID: 11891
	internal class XsltListViewToolPart : BaseListViewToolPart
	{
		// Token: 0x17009552 RID: 38226
		// (get) Token: 0x0601CC7F RID: 117887 RVA: 0x009D35B7 File Offset: 0x009D17B7
		private XsltListViewWebPart ListWebPart
		{
			get
			{
				if (this.listWebPart == null)
				{
					this.listWebPart = (XsltListViewWebPart)base.ParentToolPane.SelectedAspWebPart;
				}
				return this.listWebPart;
			}
		}

		// Token: 0x17009553 RID: 38227
		// (get) Token: 0x0601CC80 RID: 117888 RVA: 0x009D35DD File Offset: 0x009D17DD
		public override Guid WebId
		{
			get
			{
				return this.ListWebPart.WebId;
			}
		}

		// Token: 0x17009554 RID: 38228
		// (get) Token: 0x0601CC81 RID: 117889 RVA: 0x009D35EA File Offset: 0x009D17EA
		public override string ListName
		{
			get
			{
				return this.ListWebPart.ListName;
			}
		}

		// Token: 0x17009555 RID: 38229
		// (get) Token: 0x0601CC82 RID: 117890 RVA: 0x009D35F7 File Offset: 0x009D17F7
		// (set) Token: 0x0601CC83 RID: 117891 RVA: 0x009D3604 File Offset: 0x009D1804
		public override string ViewGuid
		{
			get
			{
				return this.ListWebPart.ViewGuid;
			}
			set
			{
				this.ListWebPart.ViewGuid = value;
			}
		}

		// Token: 0x17009556 RID: 38230
		// (get) Token: 0x0601CC84 RID: 117892 RVA: 0x009D3612 File Offset: 0x009D1812
		public override string ToolbarType
		{
			get
			{
				return this.ListWebPart.ToolbarType;
			}
		}

		// Token: 0x17009557 RID: 38231
		// (get) Token: 0x0601CC85 RID: 117893 RVA: 0x009D361F File Offset: 0x009D181F
		public override SPList List
		{
			get
			{
				return this.ListWebPart.SPList;
			}
		}

		// Token: 0x17009558 RID: 38232
		// (set) Token: 0x0601CC86 RID: 117894 RVA: 0x009D362C File Offset: 0x009D182C
		public override uint Flags
		{
			set
			{
			}
		}

		// Token: 0x0601CC87 RID: 117895 RVA: 0x009D3630 File Offset: 0x009D1830
		private void CreateAttribute(XmlDocument paramXmlDoc, XmlNode newParam, string attributeName, string attributeValue)
		{
			XmlAttribute xmlAttribute = paramXmlDoc.CreateAttribute(attributeName);
			xmlAttribute.Value = attributeValue;
			newParam.Attributes.SetNamedItem(xmlAttribute);
		}

		// Token: 0x0601CC88 RID: 117896 RVA: 0x009D365C File Offset: 0x009D185C
		public override void ReloadWebPartView()
		{
			this.listWebPart.InvalidateViewInfo();
			this.listWebPart.EnsureView();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(DataFormWebPart.STARTPARAMBINDINGS + this.listWebPart.view.ParameterBindings + DataFormWebPart.ENDPARAMBINDINGS);
			XmlDocument xmlDocument2 = new XmlDocument();
			xmlDocument2.LoadXml(DataFormWebPart.STARTPARAMBINDINGS + this.listWebPart.ParameterBindings + DataFormWebPart.ENDPARAMBINDINGS);
			XmlNodeList childNodes = xmlDocument.FirstChild.ChildNodes;
			foreach (object obj in childNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Attributes["Name"] != null)
				{
					string value = xmlNode.Attributes["Name"].Value;
					if (!string.IsNullOrEmpty(value))
					{
						XmlNode xmlNode2 = xmlDocument2.FirstChild.SelectSingleNode("*[@Name='" + value + "']");
						if (xmlNode2 != null)
						{
							if (xmlNode.Attributes["Location"] != null)
							{
								if (xmlNode2.Attributes["Location"] != null)
								{
									xmlNode2.Attributes["Location"].Value = xmlNode.Attributes["Location"].Value;
								}
								else
								{
									this.CreateAttribute(xmlDocument2, xmlNode2, "Location", xmlNode.Attributes["Location"].Value);
								}
							}
							if (xmlNode.Attributes["DefaultValue"] != null)
							{
								if (xmlNode2.Attributes["DefaultValue"].Value != null)
								{
									xmlNode2.Attributes["DefaultValue"].Value = xmlNode.Attributes["DefaultValue"].Value;
								}
								else
								{
									this.CreateAttribute(xmlDocument2, xmlNode2, "DefaultValue", xmlNode.Attributes["DefaultValue"].Value);
								}
							}
						}
						else
						{
							XmlNode xmlNode3 = xmlDocument2.CreateElement("ParameterBinding");
							XmlAttribute xmlAttribute = xmlDocument2.CreateAttribute("Location");
							xmlAttribute.Value = xmlNode.Attributes["Location"].Value;
							xmlNode3.Attributes.SetNamedItem(xmlAttribute);
							if (xmlNode.Attributes["DefaultValue"] != null)
							{
								this.CreateAttribute(xmlDocument2, xmlNode3, "DefaultValue", xmlNode.Attributes["DefaultValue"].Value);
							}
							if (xmlNode.Attributes["Location"] != null)
							{
								this.CreateAttribute(xmlDocument2, xmlNode3, "Location", xmlNode.Attributes["Location"].Value);
							}
							this.CreateAttribute(xmlDocument2, xmlNode3, "Name", xmlNode.Attributes["Name"].Value);
							xmlDocument2.FirstChild.AppendChild(xmlNode3);
						}
					}
				}
			}
			this.listWebPart.ParameterBindings = xmlDocument2.FirstChild.InnerXml;
			if (this.listWebPart.view != null)
			{
				if (this.listWebPart.xmlDefinitionUpdated)
				{
					this.listWebPart.view.ListViewXml = this.listWebPart.XmlDefinition;
					this.listWebPart.view.Update();
					return;
				}
				this.listWebPart.XmlDefinition = this.listWebPart.view.ListViewXml;
			}
		}

		// Token: 0x17009559 RID: 38233
		// (get) Token: 0x0601CC89 RID: 117897 RVA: 0x009D39E4 File Offset: 0x009D1BE4
		private bool ShouldShowCheckboxForShowTimeline
		{
			get
			{
				return this.listWebPart.SPList != null && this.listWebPart.SPList.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy;
			}
		}

		// Token: 0x1700955A RID: 38234
		// (get) Token: 0x0601CC8A RID: 117898 RVA: 0x009D3A0C File Offset: 0x009D1C0C
		private bool ShouldEnableCheckboxForShowTimeline
		{
			get
			{
				return this.ShouldShowCheckboxForShowTimeline && this.listWebPart.View != null && this.listWebPart.View.ViewSupportsTimeline;
			}
		}

		// Token: 0x0601CC8B RID: 117899 RVA: 0x009D3A38 File Offset: 0x009D1C38
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			if (this.ShouldShowCheckboxForShowTimeline)
			{
				this._showTimelineCheckbox = new CheckBox();
				this._showTimelineCheckbox.Text = WebPartPageResource.GetString("ListViewProps_ShowTimeline");
				this._showTimelineCheckbox.Visible = true;
				this._showTimelineCheckbox.Enabled = this.ShouldEnableCheckboxForShowTimeline;
				this._showTimelineCheckbox.Checked = this.ShouldEnableCheckboxForShowTimeline && this.listWebPart.ShowTimelineIfAvailable;
				this.Controls.Add(this._showTimelineCheckbox);
				this._timelineViewNameLabel = new Label();
				this._timelineViewNameLabel.Text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Timeline_DataSource_ToolPart_ViewName_Label"));
				this._timelineViewNameLabel.ToolTip = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Timeline_DataSource_ToolPart_ViewName_Desc"));
				this.Controls.Add(this._timelineViewNameLabel);
				this._timelineViewName = new DropDownList();
				TimelineDataSourceToolPart.RefreshViewDropDown(this._timelineViewName, this.listWebPart.GetTimelineViewName(), TimelineDataSourceToolPart.GetViewNames(this.listWebPart.SPList));
				this.Controls.Add(this._timelineViewName);
			}
			base.ChildControlsCreated = true;
		}

		// Token: 0x0601CC8C RID: 117900 RVA: 0x009D3B60 File Offset: 0x009D1D60
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			base.RenderToolPart(output);
			if (this.ShouldShowCheckboxForShowTimeline)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				this._showTimelineCheckbox.RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
				this._timelineViewNameLabel.RenderControl(output);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				this._timelineViewName.RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
			}
		}

		// Token: 0x0601CC8D RID: 117901 RVA: 0x009D3BF4 File Offset: 0x009D1DF4
		public override void ApplyChanges()
		{
			base.ApplyChanges();
			if (!base.ChildControlsCreated)
			{
				this.CreateChildControls();
			}
			if (this.ShouldShowCheckboxForShowTimeline && this.ShouldEnableCheckboxForShowTimeline)
			{
				this.listWebPart.ShowTimelineIfAvailable = this._showTimelineCheckbox.Checked;
				this.listWebPart.SaveTimelineViewName(this._timelineViewName.SelectedValue);
			}
		}

		// Token: 0x04017FDE RID: 98270
		private const string DefaultValue = "DefaultValue";

		// Token: 0x04017FDF RID: 98271
		private const string Location = "Location";

		// Token: 0x04017FE0 RID: 98272
		private const string NAME = "Name";

		// Token: 0x04017FE1 RID: 98273
		private XsltListViewWebPart listWebPart;

		// Token: 0x04017FE2 RID: 98274
		private CheckBox _showTimelineCheckbox;

		// Token: 0x04017FE3 RID: 98275
		private DropDownList _timelineViewName;

		// Token: 0x04017FE4 RID: 98276
		private Label _timelineViewNameLabel;
	}
}
