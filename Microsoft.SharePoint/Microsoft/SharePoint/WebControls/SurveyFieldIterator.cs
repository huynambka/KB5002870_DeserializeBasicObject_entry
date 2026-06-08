using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022C8 RID: 8904
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SurveyFieldIterator : ListFieldIterator
	{
		// Token: 0x170067FB RID: 26619
		// (get) Token: 0x06015D98 RID: 89496 RVA: 0x0085F521 File Offset: 0x0085D721
		protected override string DefaultTemplateName
		{
			get
			{
				return "TwoRowFieldIterator";
			}
		}

		// Token: 0x06015D99 RID: 89497 RVA: 0x0085F528 File Offset: 0x0085D728
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "FirstField");
			if (this.ControlTemplate == null)
			{
				throw new ArgumentException("Could not find SurveyFieldIterator control template.");
			}
			int i = 0;
			if (!string.IsNullOrEmpty(value))
			{
				for (i = 0; i < base.Fields.Count; i++)
				{
					SPField spfield = base.Fields[i];
					if (string.Compare(spfield.InternalName, value, false, CultureInfo.InvariantCulture) == 0)
					{
						break;
					}
				}
			}
			while (i < base.Fields.Count)
			{
				SPField spfield = base.Fields[i];
				if (!this.IsFieldExcluded(spfield))
				{
					if (spfield.Type == SPFieldType.PageSeparator)
					{
						if (i < base.Fields.Count - 1)
						{
							base.ItemContext.FormContext.NextFieldName = base.Fields[i + 1].InternalName;
							return;
						}
						break;
					}
					else
					{
						TemplateContainer templateContainer = new TemplateContainer();
						this.Controls.Add(templateContainer);
						templateContainer.ControlMode = base.ControlMode;
						templateContainer.FieldName = spfield.InternalName;
						this.ControlTemplate.InstantiateIn(templateContainer);
						if (spfield.Type == SPFieldType.Choice)
						{
							SPFieldChoice spfieldChoice = (SPFieldChoice)spfield;
							bool flag = false;
							int num = 0;
							while (num < spfieldChoice.ChoicesJumpTo.Count && !flag)
							{
								flag = spfieldChoice.ChoicesJumpTo[num] != null;
								num++;
							}
							if (!flag && spfieldChoice.FillInChoice && spfieldChoice.FillinChoiceJumpTo != null)
							{
								flag = true;
							}
							if (flag)
							{
								base.ItemContext.FormContext.BranchingFieldName = spfield.InternalName;
								if (i < base.Fields.Count - 1)
								{
									base.ItemContext.FormContext.NextFieldName = base.Fields[i + 1].InternalName;
									return;
								}
								break;
							}
						}
						else if (spfield.Type == SPFieldType.Boolean)
						{
							SPFieldBoolean spfieldBoolean = (SPFieldBoolean)spfield;
							if (spfieldBoolean.JumpToYesField != null || spfieldBoolean.JumpToNoField != null)
							{
								base.ItemContext.FormContext.BranchingFieldName = spfield.InternalName;
								if (i < base.Fields.Count - 1)
								{
									base.ItemContext.FormContext.NextFieldName = base.Fields[i + 1].InternalName;
									return;
								}
								break;
							}
						}
						else if (spfield.JumpToField != null)
						{
							base.ItemContext.FormContext.BranchingFieldName = spfield.InternalName;
							base.ItemContext.FormContext.NextFieldName = spfield.JumpToField;
							return;
						}
					}
				}
				i++;
			}
		}
	}
}
