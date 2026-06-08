using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class CustomEditorPart : EditorPart, ICustomEditorPart
{
	private List<string> validationGroupNames = new List<string>();

	private Dictionary<string, PropertyGrouping> groupings = new Dictionary<string, PropertyGrouping>();

	public WebPart AssociatedWebPart => base.WebPartToEdit;

	public PropertyGrouping EnsureGrouping(string groupingName)
	{
		PropertyGrouping value = null;
		if (!groupings.TryGetValue(groupingName, out value))
		{
			value = new PropertyGrouping();
			value.Title = groupingName;
			groupings.Add(groupingName, value);
			Controls.Add(value);
		}
		return value;
	}

	public void AddValidationGroup(string validationGroupName)
	{
		if (!validationGroupNames.Contains(validationGroupName))
		{
			validationGroupNames.Add(validationGroupName);
		}
	}

	public override bool ApplyChanges()
	{
		bool flag = true;
		foreach (string validationGroupName in validationGroupNames)
		{
			foreach (IValidator validator in Page.GetValidators(validationGroupName))
			{
				validator.Validate();
				flag = flag && validator.IsValid;
			}
		}
		if (flag)
		{
			foreach (PropertyGrouping value in groupings.Values)
			{
				foreach (Control control in value.Controls)
				{
					if (control is CustomPropertyEditorControlBase customPropertyEditorControlBase)
					{
						customPropertyEditorControlBase.ApplyChanges();
					}
				}
			}
		}
		return flag;
	}

	public override void SyncChanges()
	{
		foreach (PropertyGrouping value in groupings.Values)
		{
			foreach (Control control in value.Controls)
			{
				if (control is CustomPropertyEditorControlBase customPropertyEditorControlBase)
				{
					customPropertyEditorControlBase.SyncChanges();
				}
			}
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		foreach (PropertyGrouping value in groupings.Values)
		{
			value.RenderControl(writer);
		}
	}

	ControlCollection ICustomEditorPart.EnsureGrouping(string groupName)
	{
		return EnsureGrouping(groupName).Controls;
	}
}
