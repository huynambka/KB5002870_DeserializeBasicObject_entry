using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200229D RID: 8861
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ParentInformationField : BaseFieldControl
	{
		// Token: 0x1700676E RID: 26478
		// (get) Token: 0x06015C13 RID: 89107 RVA: 0x008549AC File Offset: 0x00852BAC
		private int ParentId
		{
			get
			{
				if (this.iParentId == null)
				{
					this.iParentId = SPRequestParameterUtility.GetValue<int?>(this.Context.Request, "DiscussionParentID");
					if (this.iParentId == null)
					{
						this.parentId = -1;
					}
					else
					{
						this.parentId = this.iParentId.Value;
					}
				}
				return this.parentId;
			}
		}

		// Token: 0x06015C14 RID: 89108 RVA: 0x00854A10 File Offset: 0x00852C10
		private SPListItem GetParentItem(params string[] fields)
		{
			if (!this.haveParentItem)
			{
				this.parentItem = null;
				if (this.Visible && base.List != null && this.ParentId > 0)
				{
					this.parentItem = base.List.GetItemByIdSelectedFields(this.ParentId, fields);
				}
				this.haveParentItem = true;
			}
			return this.parentItem;
		}

		// Token: 0x1700676F RID: 26479
		// (get) Token: 0x06015C15 RID: 89109 RVA: 0x00854A6C File Offset: 0x00852C6C
		private NoteField BodyField
		{
			get
			{
				if (!this.haveBodyField)
				{
					foreach (object obj in base.ItemContext.FormContext.FieldControlCollection)
					{
						Control control = (Control)obj;
						NoteField noteField = control as NoteField;
						if (noteField != null && noteField.Field != null && noteField.Field.InternalName == "Body")
						{
							this.bodyField = noteField;
							break;
						}
					}
					this.haveBodyField = true;
				}
				return this.bodyField;
			}
		}

		// Token: 0x17006770 RID: 26480
		// (get) Token: 0x06015C16 RID: 89110 RVA: 0x00854B10 File Offset: 0x00852D10
		private LookupField CategoriesField
		{
			get
			{
				if (!this.haveCategoriesField)
				{
					foreach (object obj in base.ItemContext.FormContext.FieldControlCollection)
					{
						Control control = (Control)obj;
						LookupField lookupField = control as LookupField;
						if (lookupField != null && lookupField.Field != null && lookupField.Field.InternalName == "CategoriesLookup")
						{
							this.categoriesField = lookupField;
							break;
						}
					}
					this.haveCategoriesField = true;
				}
				return this.categoriesField;
			}
		}

		// Token: 0x06015C17 RID: 89111 RVA: 0x00854BB4 File Offset: 0x00852DB4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.FieldName = "ThreadIndex";
			base.OnInit(e);
		}

		// Token: 0x06015C18 RID: 89112 RVA: 0x00854BC8 File Offset: 0x00852DC8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.CategoriesField != null)
			{
				string text = SPRequestParameterUtility.TryGetValueCheckType<int>(this.Context.Request, "Category");
				if (!string.IsNullOrEmpty(text))
				{
					this.CategoriesField.Value = text;
				}
			}
			SPListItem splistItem = this.GetParentItem(new string[] { "ThreadIndex", "ParentFolderId", "DiscussionTitleLookup", "Title", "Editor", "Author", "Modified", "Body", "FileRef", "FileDirRef" });
			if (splistItem == null)
			{
				return;
			}
			this.ViewState["ParentThreadIndex"] = splistItem["ThreadIndex"];
			if (splistItem.FileSystemObjectType == SPFileSystemObjectType.Folder)
			{
				this.ViewState["ParentFolderId"] = splistItem.ID;
				this.ViewState["DiscussionFolderUrl"] = splistItem.GetValue("FileRef", false);
			}
			else
			{
				this.ViewState["ParentFolderId"] = splistItem["ParentFolderId"];
				this.ViewState["DiscussionFolderUrl"] = splistItem.GetValue("FileDirRef", false);
			}
			this.ViewState["ParentItemEditor"] = splistItem["Editor"];
			this.ViewState["ParentItemID"] = splistItem.ID;
			if (this.BodyField != null && string.IsNullOrEmpty(this.BodyField.Text))
			{
				string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "Body");
				if (value != null)
				{
					this.BodyField.Text = Regex.Replace(SPEncode.HtmlEncode(value), "\\r?\\n", "<br/>");
					return;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("<div><br/><br/><hr class=\"ms-disc-quotedtext\"/>");
				ParentInformationField.WriteHeader(stringBuilder, SPResource.GetString("FromHeader", new object[0]));
				ParentInformationField.AppendEncoded(stringBuilder, ParentInformationField.GetLookupValue((string)splistItem["Author"]));
				stringBuilder.AppendLine("<br/>");
				ParentInformationField.WriteHeader(stringBuilder, SPResource.GetString("PostedHeader", new object[0]));
				ParentInformationField.AppendEncoded(stringBuilder, SPUtility.FormatDate(base.ItemContext.Web, (DateTime)splistItem["Modified"], SPDateFormat.DateTime, false));
				stringBuilder.AppendLine("<br/>");
				ParentInformationField.WriteHeader(stringBuilder, SPResource.GetString("SubjectHeader", new object[0]));
				ParentInformationField.AppendEncoded(stringBuilder, splistItem.DisplayName);
				stringBuilder.AppendLine("<br/><br/>");
				stringBuilder.Append((string)splistItem["Body"]);
				stringBuilder.AppendLine("</div>");
				this.BodyField.Text = stringBuilder.ToString();
			}
		}

		// Token: 0x06015C19 RID: 89113 RVA: 0x00854E9E File Offset: 0x0085309E
		private static void WriteHeader(StringBuilder sb, string header)
		{
			sb.Append("<b>");
			ParentInformationField.AppendEncoded(sb, header);
			sb.Append("</b>");
		}

		// Token: 0x06015C1A RID: 89114 RVA: 0x00854EBF File Offset: 0x008530BF
		private static void AppendEncoded(StringBuilder sb, string value)
		{
			sb.Append(SPHttpUtility.HtmlEncode(value));
		}

		// Token: 0x06015C1B RID: 89115 RVA: 0x00854ED0 File Offset: 0x008530D0
		private static string GetLookupValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return string.Empty;
			}
			SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(value);
			return spfieldLookupValue.LookupValue;
		}

		// Token: 0x06015C1C RID: 89116 RVA: 0x00854EF8 File Offset: 0x008530F8
		internal static string GetLookupId(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return string.Empty;
			}
			SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(value);
			return spfieldLookupValue.LookupId.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x17006771 RID: 26481
		// (get) Token: 0x06015C1D RID: 89117 RVA: 0x00854F2D File Offset: 0x0085312D
		// (set) Token: 0x06015C1E RID: 89118 RVA: 0x00854F40 File Offset: 0x00853140
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.ControlMode == SPControlMode.New && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06015C1F RID: 89119 RVA: 0x00854F4C File Offset: 0x0085314C
		public override void UpdateFieldValueInItem()
		{
			if (!this.Visible)
			{
				return;
			}
			if (base.ItemContext.ContentType == null)
			{
				return;
			}
			SPContentTypeId id = base.ItemContext.ContentType.Id;
			if (id.IsChildOf(SPBuiltInContentTypeId.Message))
			{
				base.Item["ParentFolderId"] = this.ViewState["ParentFolderId"];
				if (base.Item is SPListItem)
				{
					(base.Item as SPListItem).SetAsDiscussionReply();
					string text = (string)this.ViewState["DiscussionFolderUrl"];
					if (!string.IsNullOrEmpty(text))
					{
						(base.Item as SPListItem).SetParentFolderForNewListItem(text);
					}
					SPListItem splistItem = base.Item as SPListItem;
					SPField fieldByInternalName = splistItem.Fields.GetFieldByInternalName("ParentItemEditor", false);
					SPField fieldByInternalName2 = splistItem.Fields.GetFieldByInternalName("ParentItemID", false);
					if (fieldByInternalName != null)
					{
						splistItem[fieldByInternalName.Id] = this.ViewState["ParentItemEditor"];
					}
					if (fieldByInternalName2 != null)
					{
						splistItem[fieldByInternalName2.Id] = this.ViewState["ParentItemID"];
					}
				}
				if (this.BodyField != null)
				{
					Match match = Regex.Match(this.BodyField.Text, "<hr class=.?ms-disc-quotedtext.?\\s*/?>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
					if (match.Success)
					{
						base.Item["TrimmedBody"] = this.BodyField.Text.Substring(0, match.Index) + "</div>";
					}
				}
			}
			else
			{
				if (!id.IsChildOf(SPBuiltInContentTypeId.Discussion))
				{
					return;
				}
				if (base.Item is SPListItem)
				{
					(base.Item as SPListItem).SetAsDiscussionRoot();
				}
			}
			try
			{
				base.Item["MessageId"] = SPUtility.GenerateMessageId();
			}
			catch (ArgumentException)
			{
			}
			DateTime dateTime;
			if (base.ItemContext.Web != null)
			{
				dateTime = base.ItemContext.Web.ServerNow;
			}
			else
			{
				dateTime = DateTime.Now;
			}
			this.ItemFieldValue = SPUtility.CreateThreadIndex((string)this.ViewState["ParentThreadIndex"], dateTime);
		}

		// Token: 0x0400E00E RID: 57358
		private const string strBeginQuotedText = "<hr class=\"ms-disc-quotedtext\"/>";

		// Token: 0x0400E00F RID: 57359
		private const string patternBeginQuotedText = "<hr class=.?ms-disc-quotedtext.?\\s*/?>";

		// Token: 0x0400E010 RID: 57360
		private int? iParentId;

		// Token: 0x0400E011 RID: 57361
		private int parentId = -1;

		// Token: 0x0400E012 RID: 57362
		private bool haveParentItem;

		// Token: 0x0400E013 RID: 57363
		private SPListItem parentItem;

		// Token: 0x0400E014 RID: 57364
		private bool haveBodyField;

		// Token: 0x0400E015 RID: 57365
		private NoteField bodyField;

		// Token: 0x0400E016 RID: 57366
		private bool haveCategoriesField;

		// Token: 0x0400E017 RID: 57367
		private LookupField categoriesField;
	}
}
