using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class VersionDiff : FormComponent
{
	private string m_FieldName;

	private string m_FieldTitle;

	public string FieldName
	{
		get
		{
			return m_FieldName;
		}
		set
		{
			m_FieldName = value;
		}
	}

	internal string FieldTitle
	{
		get
		{
			return m_FieldTitle;
		}
		set
		{
			m_FieldTitle = value;
		}
	}

	protected override string DefaultTemplateName => "VersionDiffField";

	public override bool ComponentRequiresPostback => false;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		TemplateContainer templateContainer = new TemplateContainer();
		Controls.Add(templateContainer);
		templateContainer.ControlMode = SPControlMode.Display;
		ControlTemplate.InstantiateIn(templateContainer);
		Label label = (Label)templateContainer.FindControl("VersionDiffFieldTitle");
		if (label == null)
		{
			throw new SPException(SPResource.GetString("CannotFindControlTemplate", "VersionDiffFieldTitle"));
		}
		label.Text = SPHttpUtility.HtmlEncode(FieldTitle);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		HttpContext httpRequestContext = base.ItemContext.HttpRequestContext;
		int num = -1;
		int num2 = -1;
		if (base.List == null)
		{
			throw new SPException(SPResource.GetString("ListGone"));
		}
		if (ListItem.ID == 0)
		{
			throw new SPException(SPResource.GetString("ItemGone"));
		}
		if (!base.List.EnableVersioning)
		{
			RenderError(output, SPResource.GetString("VersionDiffErrorVersionDisabled"));
			return;
		}
		if (SPRequestParameterUtility.HasParameter(httpRequestContext.Request, "VersionNo"))
		{
			int? num3 = SPRequestParameterUtility.TryGetValue<int?>(httpRequestContext.Request, "VersionNo");
			if (!num3.HasValue)
			{
				RenderError(output, SPResource.GetString("VersionDiffErrorVersionNotExist"));
				return;
			}
			num2 = num3.Value;
		}
		if (num2 < 0 && ListItem != null)
		{
			num2 = (int)ListItem["_UIVersion"];
		}
		SPListItemVersionCollection versions = ListItem.Versions;
		if (SPRequestParameterUtility.HasParameter(httpRequestContext.Request, "ComparedVersionNo"))
		{
			int? num4 = SPRequestParameterUtility.TryGetValue<int?>(httpRequestContext.Request, "ComparedVersionNo");
			if (!num4.HasValue)
			{
				RenderError(output, SPResource.GetString("VersionDiffErrorVersionNotExist"));
				return;
			}
			num = num4.Value;
		}
		if (num < 0)
		{
			if (versions.Count == 1 && num2 == versions[0].VersionId)
			{
				num = num2;
			}
			else
			{
				for (int i = 1; i < versions.Count; i++)
				{
					if (versions[i].VersionId < num2)
					{
						num = versions[i].VersionId;
						break;
					}
				}
			}
		}
		if (num < 0)
		{
			RenderError(output, SPResource.GetString("VersionDiffErrorVersionNotExist"));
			return;
		}
		SPField field = ListItem.Fields.GetField(FieldName, bThrowException: false);
		if (field == null)
		{
			return;
		}
		object obj = versions.GetVersionFromID(num)?[FieldName];
		string text = ((obj != null) ? field.GetFieldValueAsHtml(obj) : string.Empty);
		if (num == num2)
		{
			base.Render(output);
			output.Write(text);
			return;
		}
		obj = versions.GetVersionFromID(num2)?[FieldName];
		string text2 = ((obj != null) ? field.GetFieldValueAsHtml(obj) : string.Empty);
		if (string.Compare(text, text2, StringComparison.Ordinal) == 0)
		{
			Visible = false;
			return;
		}
		base.Render(output);
		if (field is SPFieldMultiLineText || field is SPFieldText || field is SPFieldUser)
		{
			int maxDifferences = ((field is SPFieldMultiLineText) ? ((SPFieldMultiLineText)field).DifferencingLimit : ((!(field is SPFieldMultiLineText)) ? 1500 : ((SPFieldText)field).DifferencingLimit));
			bool fAllowEmbedding = field is SPFieldMultiLineText && ((SPFieldMultiLineText)field).SupportsEmbedding;
			SPStringCallback sPStringCallback = new SPStringCallback();
			Web.Request.GetSafeHtml(SPDiffUtility.Diff(text, text2, maxDifferences), fAllowEmbedding, (ISPDataCallback)(object)sPStringCallback);
			output.Write(sPStringCallback.StringResult);
		}
		else
		{
			output.Write(SPDiffUtility.DeleteOpenTag);
			output.Write(text);
			output.Write(SPDiffUtility.DeleteCloseTag);
			output.Write(SPDiffUtility.InsertOpenTag);
			output.Write(text2);
			output.Write(SPDiffUtility.InsertCloseTag);
		}
	}

	protected void RenderError(TextWriter output, string error)
	{
		if (error == null)
		{
			error = SPResource.GetString("VersionDiffUnknownError");
		}
		output.Write("<p>");
		output.Write(SPHttpUtility.HtmlEncode(error));
		output.Write("</p>");
	}
}
