using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022CE RID: 8910
	[Obsolete("This class is obsolete.", false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DocumentTransformersInfo : FormComponent
	{
		// Token: 0x1700680D RID: 26637
		// (get) Token: 0x06015DBF RID: 89535 RVA: 0x00860158 File Offset: 0x0085E358
		private ArrayList DocumentTransformers
		{
			get
			{
				if (this._aldt == null)
				{
					this._aldt = base.ItemContext.Site.WebApplication.DocumentConverters.SortedList(this.ListItem.File.Name, true);
				}
				return this._aldt;
			}
		}

		// Token: 0x1700680E RID: 26638
		// (get) Token: 0x06015DC0 RID: 89536 RVA: 0x008601A4 File Offset: 0x0085E3A4
		// (set) Token: 0x06015DC1 RID: 89537 RVA: 0x00860201 File Offset: 0x0085E401
		[Obsolete("This property is obsolete.", false)]
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !base.ItemContext.InSavePostBack && base.ControlMode == SPControlMode.Display && base.ItemContext.Site.WebApplication.DocumentConversionsEnabled && this.ListItem != null && this.ListItem.File != null && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x1700680F RID: 26639
		// (get) Token: 0x06015DC2 RID: 89538 RVA: 0x0086020A File Offset: 0x0085E40A
		protected override string DefaultTemplateName
		{
			get
			{
				return "DocumentTransformersInfo";
			}
		}

		// Token: 0x17006810 RID: 26640
		// (get) Token: 0x06015DC3 RID: 89539 RVA: 0x00860211 File Offset: 0x0085E411
		[Obsolete("This property is obsolete.", false)]
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06015DC4 RID: 89540 RVA: 0x00860214 File Offset: 0x0085E414
		private HtmlTableRow GetConvertedDocumentRow(string anchorString)
		{
			HtmlTableRow htmlTableRow = new HtmlTableRow();
			HtmlTableCell htmlTableCell = new HtmlTableCell();
			htmlTableCell.Attributes.Add("class", "ms-formbody");
			htmlTableCell.InnerHtml = SPResource.GetString("DocTransformsConvertedDocumentLink", new object[] { anchorString });
			htmlTableRow.Cells.Add(htmlTableCell);
			return htmlTableRow;
		}

		// Token: 0x06015DC5 RID: 89541 RVA: 0x0086026C File Offset: 0x0085E46C
		private HtmlTableRow GetParentDocumentRow(string anchorString)
		{
			HtmlTableRow htmlTableRow = new HtmlTableRow();
			HtmlTableCell htmlTableCell = new HtmlTableCell();
			htmlTableCell.Attributes.Add("class", "ms-formbody");
			htmlTableCell.InnerHtml = SPResource.GetString("DocTransformsParentDocumentLink", new object[] { anchorString });
			htmlTableRow.Cells.Add(htmlTableCell);
			return htmlTableRow;
		}

		// Token: 0x06015DC6 RID: 89542 RVA: 0x008602C4 File Offset: 0x0085E4C4
		[Obsolete("This member is obsolete.", false)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.Visible)
			{
				return;
			}
			HtmlTable htmlTable = (HtmlTable)this.TemplateContainer.FindControl("doctransforms");
			if (htmlTable == null)
			{
				throw new ArgumentException("Corrupt DocumentTransformersInfo template.");
			}
			foreach (object obj in this.DocumentTransformers)
			{
				SPDocumentConverter spdocumentConverter = obj as SPDocumentConverter;
				spdocumentConverter.LanguageCulture = this.Web.LanguageCulture;
				SPFile convertedFile = this.ListItem.File.GetConvertedFile(spdocumentConverter.ConverterId);
				if (convertedFile != null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{1}</a>", new object[]
					{
						SPHttpUtility.UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(convertedFile.ServerRelativePath), true),
						SPHttpUtility.HtmlEncode(spdocumentConverter.DisplayName)
					});
					htmlTable.Rows.Add(this.GetConvertedDocumentRow(text));
				}
			}
			if (this.ListItem.File.SourceFile != null)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{1}</a>", new object[]
				{
					SPHttpUtility.UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(this.ListItem.File.SourceFile.ServerRelativePath), true),
					SPHttpUtility.HtmlEncode(this.ListItem.File.SourceFile.Name)
				});
				htmlTable.Rows.Add(this.GetParentDocumentRow(text2));
			}
		}

		// Token: 0x0400E0AF RID: 57519
		private ArrayList _aldt;
	}
}
