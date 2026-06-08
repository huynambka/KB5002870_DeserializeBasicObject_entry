using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class XsltListViewToolPart : BaseListViewToolPart
{
	private const string DefaultValue = "DefaultValue";

	private const string Location = "Location";

	private const string NAME = "Name";

	private XsltListViewWebPart listWebPart;

	private CheckBox _showTimelineCheckbox;

	private DropDownList _timelineViewName;

	private Label _timelineViewNameLabel;

	private XsltListViewWebPart ListWebPart
	{
		get
		{
			if (listWebPart == null)
			{
				listWebPart = (XsltListViewWebPart)base.ParentToolPane.SelectedAspWebPart;
			}
			return listWebPart;
		}
	}

	public override Guid WebId => ListWebPart.WebId;

	public override string ListName => ListWebPart.ListName;

	public override string ViewGuid
	{
		get
		{
			return ListWebPart.ViewGuid;
		}
		set
		{
			ListWebPart.ViewGuid = value;
		}
	}

	public override string ToolbarType => ListWebPart.ToolbarType;

	public override SPList List => ListWebPart.SPList;

	public override uint Flags
	{
		set
		{
		}
	}

	private bool ShouldShowCheckboxForShowTimeline
	{
		get
		{
			if (listWebPart.SPList != null)
			{
				return listWebPart.SPList.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy;
			}
			return false;
		}
	}

	private bool ShouldEnableCheckboxForShowTimeline
	{
		get
		{
			if (ShouldShowCheckboxForShowTimeline && listWebPart.View != null)
			{
				return listWebPart.View.ViewSupportsTimeline;
			}
			return false;
		}
	}

	private void CreateAttribute(XmlDocument paramXmlDoc, XmlNode newParam, string attributeName, string attributeValue)
	{
		XmlAttribute xmlAttribute = paramXmlDoc.CreateAttribute(attributeName);
		xmlAttribute.Value = attributeValue;
		newParam.Attributes.SetNamedItem(xmlAttribute);
	}

	public override void ReloadWebPartView()
	{
		listWebPart.InvalidateViewInfo();
		listWebPart.EnsureView();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(DataFormWebPart.STARTPARAMBINDINGS + listWebPart.view.ParameterBindings + DataFormWebPart.ENDPARAMBINDINGS);
		XmlDocument xmlDocument2 = new XmlDocument();
		xmlDocument2.LoadXml(DataFormWebPart.STARTPARAMBINDINGS + listWebPart.ParameterBindings + DataFormWebPart.ENDPARAMBINDINGS);
		XmlNodeList childNodes = xmlDocument.FirstChild.ChildNodes;
		foreach (XmlNode item in childNodes)
		{
			if (item.Attributes["Name"] == null)
			{
				continue;
			}
			string value = item.Attributes["Name"].Value;
			if (string.IsNullOrEmpty(value))
			{
				continue;
			}
			XmlNode xmlNode2 = xmlDocument2.FirstChild.SelectSingleNode("*[@Name='" + value + "']");
			if (xmlNode2 != null)
			{
				if (item.Attributes["Location"] != null)
				{
					if (xmlNode2.Attributes["Location"] != null)
					{
						xmlNode2.Attributes["Location"].Value = item.Attributes["Location"].Value;
					}
					else
					{
						CreateAttribute(xmlDocument2, xmlNode2, "Location", item.Attributes["Location"].Value);
					}
				}
				if (item.Attributes["DefaultValue"] != null)
				{
					if (xmlNode2.Attributes["DefaultValue"].Value != null)
					{
						xmlNode2.Attributes["DefaultValue"].Value = item.Attributes["DefaultValue"].Value;
					}
					else
					{
						CreateAttribute(xmlDocument2, xmlNode2, "DefaultValue", item.Attributes["DefaultValue"].Value);
					}
				}
				continue;
			}
			XmlNode xmlNode3 = xmlDocument2.CreateElement("ParameterBinding");
			XmlAttribute xmlAttribute = xmlDocument2.CreateAttribute("Location");
			xmlAttribute.Value = item.Attributes["Location"].Value;
			xmlNode3.Attributes.SetNamedItem(xmlAttribute);
			if (item.Attributes["DefaultValue"] != null)
			{
				CreateAttribute(xmlDocument2, xmlNode3, "DefaultValue", item.Attributes["DefaultValue"].Value);
			}
			if (item.Attributes["Location"] != null)
			{
				CreateAttribute(xmlDocument2, xmlNode3, "Location", item.Attributes["Location"].Value);
			}
			CreateAttribute(xmlDocument2, xmlNode3, "Name", item.Attributes["Name"].Value);
			xmlDocument2.FirstChild.AppendChild(xmlNode3);
		}
		listWebPart.ParameterBindings = xmlDocument2.FirstChild.InnerXml;
		if (listWebPart.view != null)
		{
			if (listWebPart.xmlDefinitionUpdated)
			{
				listWebPart.view.ListViewXml = listWebPart.XmlDefinition;
				listWebPart.view.Update();
			}
			else
			{
				listWebPart.XmlDefinition = listWebPart.view.ListViewXml;
			}
		}
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (ShouldShowCheckboxForShowTimeline)
		{
			_showTimelineCheckbox = new CheckBox();
			_showTimelineCheckbox.Text = WebPartPageResource.GetString("ListViewProps_ShowTimeline");
			_showTimelineCheckbox.Visible = true;
			_showTimelineCheckbox.Enabled = ShouldEnableCheckboxForShowTimeline;
			_showTimelineCheckbox.Checked = ShouldEnableCheckboxForShowTimeline && listWebPart.ShowTimelineIfAvailable;
			Controls.Add(_showTimelineCheckbox);
			_timelineViewNameLabel = new Label();
			_timelineViewNameLabel.Text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Timeline_DataSource_ToolPart_ViewName_Label"));
			_timelineViewNameLabel.ToolTip = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Timeline_DataSource_ToolPart_ViewName_Desc"));
			Controls.Add(_timelineViewNameLabel);
			_timelineViewName = new DropDownList();
			TimelineDataSourceToolPart.RefreshViewDropDown(_timelineViewName, listWebPart.GetTimelineViewName(), TimelineDataSourceToolPart.GetViewNames(listWebPart.SPList));
			Controls.Add(_timelineViewName);
		}
		base.ChildControlsCreated = true;
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		base.RenderToolPart(output);
		if (ShouldShowCheckboxForShowTimeline)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			_showTimelineCheckbox.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
			_timelineViewNameLabel.RenderControl(output);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			_timelineViewName.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
		}
	}

	public override void ApplyChanges()
	{
		base.ApplyChanges();
		if (!base.ChildControlsCreated)
		{
			CreateChildControls();
		}
		if (ShouldShowCheckboxForShowTimeline && ShouldEnableCheckboxForShowTimeline)
		{
			listWebPart.ShowTimelineIfAvailable = _showTimelineCheckbox.Checked;
			listWebPart.SaveTimelineViewName(_timelineViewName.SelectedValue);
		}
	}
}
