using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023F6 RID: 9206
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class VersionDiff : FormComponent
	{
		// Token: 0x17006C59 RID: 27737
		// (get) Token: 0x060169A6 RID: 92582 RVA: 0x008A3D24 File Offset: 0x008A1F24
		// (set) Token: 0x060169A7 RID: 92583 RVA: 0x008A3D2C File Offset: 0x008A1F2C
		public string FieldName
		{
			get
			{
				return this.m_FieldName;
			}
			set
			{
				this.m_FieldName = value;
			}
		}

		// Token: 0x17006C5A RID: 27738
		// (get) Token: 0x060169A8 RID: 92584 RVA: 0x008A3D35 File Offset: 0x008A1F35
		// (set) Token: 0x060169A9 RID: 92585 RVA: 0x008A3D3D File Offset: 0x008A1F3D
		internal string FieldTitle
		{
			get
			{
				return this.m_FieldTitle;
			}
			set
			{
				this.m_FieldTitle = value;
			}
		}

		// Token: 0x17006C5B RID: 27739
		// (get) Token: 0x060169AA RID: 92586 RVA: 0x008A3D46 File Offset: 0x008A1F46
		protected override string DefaultTemplateName
		{
			get
			{
				return "VersionDiffField";
			}
		}

		// Token: 0x17006C5C RID: 27740
		// (get) Token: 0x060169AB RID: 92587 RVA: 0x008A3D4D File Offset: 0x008A1F4D
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060169AC RID: 92588 RVA: 0x008A3D50 File Offset: 0x008A1F50
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			TemplateContainer templateContainer = new TemplateContainer();
			this.Controls.Add(templateContainer);
			templateContainer.ControlMode = SPControlMode.Display;
			this.ControlTemplate.InstantiateIn(templateContainer);
			Label label = (Label)templateContainer.FindControl("VersionDiffFieldTitle");
			if (label == null)
			{
				throw new SPException(SPResource.GetString("CannotFindControlTemplate", new object[] { "VersionDiffFieldTitle" }));
			}
			label.Text = SPHttpUtility.HtmlEncode(this.FieldTitle);
		}

		// Token: 0x060169AD RID: 92589 RVA: 0x008A3DC8 File Offset: 0x008A1FC8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			HttpContext httpRequestContext = base.ItemContext.HttpRequestContext;
			int num = -1;
			int num2 = -1;
			if (base.List == null)
			{
				throw new SPException(SPResource.GetString("ListGone", new object[0]));
			}
			if (this.ListItem.ID == 0)
			{
				throw new SPException(SPResource.GetString("ItemGone", new object[0]));
			}
			if (!base.List.EnableVersioning)
			{
				this.RenderError(output, SPResource.GetString("VersionDiffErrorVersionDisabled", new object[0]));
				return;
			}
			if (SPRequestParameterUtility.HasParameter(httpRequestContext.Request, "VersionNo"))
			{
				int? num3 = SPRequestParameterUtility.TryGetValue<int?>(httpRequestContext.Request, "VersionNo");
				if (num3 == null)
				{
					this.RenderError(output, SPResource.GetString("VersionDiffErrorVersionNotExist", new object[0]));
					return;
				}
				num2 = num3.Value;
			}
			if (num2 < 0 && this.ListItem != null)
			{
				num2 = (int)this.ListItem["_UIVersion"];
			}
			SPListItemVersionCollection versions = this.ListItem.Versions;
			if (SPRequestParameterUtility.HasParameter(httpRequestContext.Request, "ComparedVersionNo"))
			{
				int? num4 = SPRequestParameterUtility.TryGetValue<int?>(httpRequestContext.Request, "ComparedVersionNo");
				if (num4 == null)
				{
					this.RenderError(output, SPResource.GetString("VersionDiffErrorVersionNotExist", new object[0]));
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
				this.RenderError(output, SPResource.GetString("VersionDiffErrorVersionNotExist", new object[0]));
				return;
			}
			SPField field = this.ListItem.Fields.GetField(this.FieldName, false);
			if (field == null)
			{
				return;
			}
			SPListItemVersion splistItemVersion = versions.GetVersionFromID(num);
			object obj = ((splistItemVersion == null) ? null : splistItemVersion[this.FieldName]);
			string text;
			if (obj == null)
			{
				text = string.Empty;
			}
			else
			{
				text = field.GetFieldValueAsHtml(obj);
			}
			if (num == num2)
			{
				base.Render(output);
				output.Write(text);
				return;
			}
			splistItemVersion = versions.GetVersionFromID(num2);
			obj = ((splistItemVersion == null) ? null : splistItemVersion[this.FieldName]);
			string text2;
			if (obj == null)
			{
				text2 = string.Empty;
			}
			else
			{
				text2 = field.GetFieldValueAsHtml(obj);
			}
			if (string.Compare(text, text2, StringComparison.Ordinal) == 0)
			{
				this.Visible = false;
				return;
			}
			base.Render(output);
			if (field is SPFieldMultiLineText || field is SPFieldText || field is SPFieldUser)
			{
				int num5;
				if (field is SPFieldMultiLineText)
				{
					num5 = ((SPFieldMultiLineText)field).DifferencingLimit;
				}
				else if (field is SPFieldMultiLineText)
				{
					num5 = ((SPFieldText)field).DifferencingLimit;
				}
				else
				{
					num5 = 1500;
				}
				bool flag = field is SPFieldMultiLineText && ((SPFieldMultiLineText)field).SupportsEmbedding;
				SPStringCallback spstringCallback = new SPStringCallback();
				this.Web.Request.GetSafeHtml(SPDiffUtility.Diff(text, text2, num5), flag, spstringCallback);
				output.Write(spstringCallback.StringResult);
				return;
			}
			output.Write(SPDiffUtility.DeleteOpenTag);
			output.Write(text);
			output.Write(SPDiffUtility.DeleteCloseTag);
			output.Write(SPDiffUtility.InsertOpenTag);
			output.Write(text2);
			output.Write(SPDiffUtility.InsertCloseTag);
		}

		// Token: 0x060169AE RID: 92590 RVA: 0x008A4122 File Offset: 0x008A2322
		protected void RenderError(TextWriter output, string error)
		{
			if (error == null)
			{
				error = SPResource.GetString("VersionDiffUnknownError", new object[0]);
			}
			output.Write("<p>");
			output.Write(SPHttpUtility.HtmlEncode(error));
			output.Write("</p>");
		}

		// Token: 0x0400E7C6 RID: 59334
		private string m_FieldName;

		// Token: 0x0400E7C7 RID: 59335
		private string m_FieldTitle;
	}
}
