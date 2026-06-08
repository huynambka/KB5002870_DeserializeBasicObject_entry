using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SurveyFieldIterator : ListFieldIterator
{
	protected override string DefaultTemplateName => "TwoRowFieldIterator";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		string text = null;
		Controls.Clear();
		text = SPRequestParameterUtility.GetValue<string>(Context.Request, "FirstField");
		if (ControlTemplate == null)
		{
			throw new ArgumentException("Could not find SurveyFieldIterator control template.");
		}
		int i = 0;
		if (!string.IsNullOrEmpty(text))
		{
			for (i = 0; i < base.Fields.Count; i++)
			{
				SPField sPField = base.Fields[i];
				if (string.Compare(sPField.InternalName, text, ignoreCase: false, CultureInfo.InvariantCulture) == 0)
				{
					break;
				}
			}
		}
		for (; i < base.Fields.Count; i++)
		{
			SPField sPField = base.Fields[i];
			if (IsFieldExcluded(sPField))
			{
				continue;
			}
			if (sPField.Type == SPFieldType.PageSeparator)
			{
				if (i < base.Fields.Count - 1)
				{
					base.ItemContext.FormContext.NextFieldName = base.Fields[i + 1].InternalName;
				}
				break;
			}
			TemplateContainer templateContainer = new TemplateContainer();
			Controls.Add(templateContainer);
			templateContainer.ControlMode = base.ControlMode;
			templateContainer.FieldName = sPField.InternalName;
			ControlTemplate.InstantiateIn(templateContainer);
			if (sPField.Type == SPFieldType.Choice)
			{
				SPFieldChoice sPFieldChoice = (SPFieldChoice)sPField;
				bool flag = false;
				for (int j = 0; j < sPFieldChoice.ChoicesJumpTo.Count; j++)
				{
					if (flag)
					{
						break;
					}
					flag = sPFieldChoice.ChoicesJumpTo[j] != null;
				}
				if (!flag && sPFieldChoice.FillInChoice && sPFieldChoice.FillinChoiceJumpTo != null)
				{
					flag = true;
				}
				if (flag)
				{
					base.ItemContext.FormContext.BranchingFieldName = sPField.InternalName;
					if (i < base.Fields.Count - 1)
					{
						base.ItemContext.FormContext.NextFieldName = base.Fields[i + 1].InternalName;
					}
					break;
				}
			}
			else if (sPField.Type == SPFieldType.Boolean)
			{
				SPFieldBoolean sPFieldBoolean = (SPFieldBoolean)sPField;
				if (sPFieldBoolean.JumpToYesField != null || sPFieldBoolean.JumpToNoField != null)
				{
					base.ItemContext.FormContext.BranchingFieldName = sPField.InternalName;
					if (i < base.Fields.Count - 1)
					{
						base.ItemContext.FormContext.NextFieldName = base.Fields[i + 1].InternalName;
					}
					break;
				}
			}
			else if (sPField.JumpToField != null)
			{
				base.ItemContext.FormContext.BranchingFieldName = sPField.InternalName;
				base.ItemContext.FormContext.NextFieldName = sPField.JumpToField;
				break;
			}
		}
	}
}
