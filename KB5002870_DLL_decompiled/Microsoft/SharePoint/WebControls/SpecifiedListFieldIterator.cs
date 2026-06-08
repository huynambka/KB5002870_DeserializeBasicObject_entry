using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SpecifiedListFieldIterator : ListFieldIterator
{
	private string m_shownFields = "";

	protected override string DefaultTemplateName => "SpecifiedListFieldIterator";

	public string ShownFields
	{
		get
		{
			return m_shownFields;
		}
		set
		{
			m_shownFields = value;
		}
	}

	protected bool IsShownField(SPField field)
	{
		string text = ";#" + ShownFields + ";#";
		string value = ";#" + field.InternalName + ";#";
		if (text.IndexOf(value) != -1)
		{
			return true;
		}
		value = ";#" + field.Title + ";#";
		if (text.IndexOf(value) != -1)
		{
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (ControlTemplate == null)
		{
			throw new ArgumentException("Could not find SpecifiedListFieldIterator control template.");
		}
		for (int i = 0; i < base.Fields.Count; i++)
		{
			SPField sPField = base.Fields[i];
			if (IsShownField(sPField))
			{
				TemplateContainer templateContainer = new TemplateContainer();
				Controls.Add(templateContainer);
				templateContainer.ControlMode = base.ControlMode;
				templateContainer.FieldName = sPField.InternalName;
				ControlTemplate.InstantiateIn(templateContainer);
			}
		}
	}
}
