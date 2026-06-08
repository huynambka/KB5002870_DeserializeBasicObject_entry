using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class NextPageButton : FormComponent
{
	private Button m_nextPageButton;

	protected override string DefaultTemplateName => "NextPageButton";

	public override bool ComponentRequiresPostback => false;

	internal Button ButtonControl
	{
		get
		{
			if (m_nextPageButton == null)
			{
				Button button = (Button)TemplateContainer.FindControl("diidIONextPage");
				if (button == null)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "InvalidControlTemplate", "NextPageButton"));
				}
				m_nextPageButton = button;
			}
			return m_nextPageButton;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (base.List.BaseTemplate == SPListTemplateType.Survey && base.ItemContext.FormContext.NextFieldName != null)
		{
			Visible = true;
			if (base.IsClientRenderedForm)
			{
				if (base.ClientFormManager != null)
				{
					base.ClientFormManager.FormControlRequiringPostback = true;
				}
				Button buttonControl = ButtonControl;
				if (string.IsNullOrEmpty(buttonControl.OnClientClick) || buttonControl.OnClientClick.IndexOf("SPClientForms", StringComparison.Ordinal) == -1)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("if (SPClientForms.ClientFormManager.SubmitClientForm('");
					stringBuilder.Append(base.ListFormWP.Qualifier);
					stringBuilder.Append("')) return false;");
					buttonControl.OnClientClick += stringBuilder.ToString();
				}
			}
		}
		else
		{
			Visible = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool OnBubbleEvent(object source, EventArgs e)
	{
		bool result = false;
		if (e is CommandEventArgs)
		{
			CommandEventArgs e2 = (CommandEventArgs)e;
			if (e2.CommandName == "NextPage")
			{
				result = true;
				Page.Validate();
				if (Page.IsValid)
				{
					SPItem item = base.ItemContext.Item;
					if (base.ItemContext.FormContext.BranchingFieldName != null)
					{
						foreach (Control item2 in base.ItemContext.FormContext.FieldControlCollection)
						{
							if ((item2 is RadioButtonChoiceField || item2 is DropDownChoiceField || item2 is BooleanField) && ((BaseFieldControl)item2).Field.InternalName == base.ItemContext.FormContext.BranchingFieldName)
							{
								if (item2 is RadioButtonChoiceField)
								{
									((RadioButtonChoiceField)item2).SetFirstFieldForNextPage();
								}
								else if (item2 is DropDownChoiceField)
								{
									((DropDownChoiceField)item2).SetFirstFieldForNextPage();
								}
								else if (item2 is BooleanField)
								{
									((BooleanField)item2).SetFirstFieldForNextPage();
								}
							}
						}
						SPFieldCollection fields = base.ItemContext.List.Fields;
						int i;
						for (i = 0; i < fields.Count && !SPUtility.StsCompareStrings(fields[i].InternalName, base.ItemContext.FormContext.BranchingFieldName); i++)
						{
						}
						for (i++; i < fields.Count; i++)
						{
							SPField sPField = fields[i];
							if (SPUtility.StsCompareStrings(sPField.InternalName, base.ItemContext.FormContext.NextFieldName))
							{
								break;
							}
							if (!sPField.Hidden && sPField.Type != SPFieldType.Attachments && !sPField.ReadOnlyField && !(sPField is SPFieldPageSeparator))
							{
								item[fields[i].InternalName] = null;
							}
						}
					}
					bool flag = false;
					try
					{
						if (base.ControlMode == SPControlMode.New)
						{
							((SPListItem)item).Checkout();
							flag = true;
						}
						else
						{
							((SPListItem)item).Update();
							flag = true;
						}
					}
					catch (SPListDataValidationException ex)
					{
						SaveButton.HandleListDataValidationException(ex, base.ItemContext);
					}
					if (flag)
					{
						string text = Web.Site.MakeFullUrl(base.ItemContext.List.ParentWebUrl);
						text += "/";
						string keyOrValueToEncode = base.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
						string text2 = 6.ToString(CultureInfo.InvariantCulture);
						string text3 = text;
						text = text3 + SPUtility.ContextLayoutsFolder + "/listform.aspx?ListId=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode) + "&PageType=" + text2;
						text += "&ID=";
						text += item.ID;
						text += "&FirstField=";
						text += base.ItemContext.FormContext.NextFieldName;
						SPUtility.Redirect(text, SPRedirectFlags.Default, Context);
					}
				}
			}
		}
		return result;
	}
}
