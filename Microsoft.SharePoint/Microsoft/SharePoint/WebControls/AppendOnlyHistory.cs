using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002268 RID: 8808
	[ToolboxData("<{0}:AppendOnlyHistory runat=\"server\" />")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class AppendOnlyHistory : FieldMetadata
	{
		// Token: 0x1700668A RID: 26250
		// (get) Token: 0x0601595B RID: 88411 RVA: 0x00848348 File Offset: 0x00846548
		// (set) Token: 0x0601595C RID: 88412 RVA: 0x008483A5 File Offset: 0x008465A5
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.Field == null || base.List == null)
				{
					return false;
				}
				if (this.Field is SPFieldMultiLineText)
				{
					SPFieldMultiLineText spfieldMultiLineText = this.Field as SPFieldMultiLineText;
					return base.List.EnableVersioning && spfieldMultiLineText.AppendOnly && base.ControlMode != SPControlMode.New;
				}
				return false;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0601595D RID: 88413 RVA: 0x008483B0 File Offset: 0x008465B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			SPFieldMultiLineText spfieldMultiLineText = this.Field as SPFieldMultiLineText;
			int num = int.MaxValue;
			if (!base.ItemContext.IsCurrentItemVersion)
			{
				num = base.ItemContext.ItemVersion;
			}
			SPFieldCollection spfieldCollection = this.Field.Fields;
			if (base.ItemContext.List != null)
			{
				spfieldCollection = base.ItemContext.List.Fields;
			}
			SPFieldUser spfieldUser = spfieldCollection.GetFieldByInternalName("Author") as SPFieldUser;
			SPFieldDateTime spfieldDateTime = spfieldCollection.GetFieldByInternalName("Modified") as SPFieldDateTime;
			StringBuilder stringBuilder = new StringBuilder(1000);
			if (this.ListItem == null || this.ListItem.IsNew)
			{
				return;
			}
			SPListItemVersionCollection versions = this.ListItem.Versions;
			if (versions != null)
			{
				string text = base.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				string text2 = 4.ToString(CultureInfo.InvariantCulture);
				string text3 = this.Web.Url + "/";
				string text4 = text3;
				text3 = string.Concat(new string[]
				{
					text4,
					SPUtility.ContextLayoutsFolder,
					"/listform.aspx?ListId=",
					SPHttpUtility.UrlKeyValueEncode(text),
					"&PageType=",
					text2,
					"&ID=",
					this.ListItem.ID.ToString(CultureInfo.InvariantCulture),
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(SPRequestParameterUtility.GetValue<string>(base.ItemContext.HttpRequestContext.Request, "Source"))
				});
				foreach (object obj in versions)
				{
					SPListItemVersion splistItemVersion = (SPListItemVersion)obj;
					if (splistItemVersion.VersionId <= num)
					{
						string text5 = spfieldMultiLineText.GetFieldValueAsHtml(splistItemVersion[spfieldMultiLineText.InternalName]);
						if (!string.IsNullOrEmpty(text5))
						{
							int num2 = -1;
							if (spfieldMultiLineText.RichText)
							{
								text5 = text5.Trim();
								if (string.IsNullOrEmpty(text5))
								{
									continue;
								}
								if (text5.IndexOf("<div") == 0)
								{
									num2 = text5.IndexOf('>');
								}
							}
							if (num2 > 0)
							{
								stringBuilder.Append(text5.Substring(0, num2 + 1));
							}
							stringBuilder.Append(spfieldUser.GetFieldValueAsHtml(splistItemVersion.CreatedBy, splistItemVersion.VersionId));
							stringBuilder.Append(string.Concat(new string[]
							{
								" (<a href=\"",
								text3,
								"&amp;VersionNo=",
								splistItemVersion.VersionId.ToString(CultureInfo.InvariantCulture),
								"\">"
							}));
							stringBuilder.Append(spfieldDateTime.GetFieldValueAsHtml(splistItemVersion.Created) + "</a>): ");
							if (num2 > 0)
							{
								stringBuilder.Append(text5.Substring(num2 + 1, text5.Length - (num2 + 1)));
							}
							else
							{
								stringBuilder.Append(text5);
								stringBuilder.Append("<br></br>\r\n");
							}
						}
					}
				}
			}
			if (stringBuilder.Length != 0)
			{
				output.Write("<div>");
				output.Write(stringBuilder.ToString());
				output.Write("</div>");
				return;
			}
			if (string.IsNullOrEmpty(spfieldMultiLineText.Description))
			{
				output.Write("<div>");
				output.Write(SPResource.GetString("AppendOnlyNoEntries", new object[0]));
				output.Write("</div>");
			}
		}
	}
}
