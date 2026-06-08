using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ParentInformationField : BaseFieldControl
{
	private const string strBeginQuotedText = "<hr class=\"ms-disc-quotedtext\"/>";

	private const string patternBeginQuotedText = "<hr class=.?ms-disc-quotedtext.?\\s*/?>";

	private int? iParentId;

	private int parentId = -1;

	private bool haveParentItem;

	private SPListItem parentItem;

	private bool haveBodyField;

	private NoteField bodyField;

	private bool haveCategoriesField;

	private LookupField categoriesField;

	private int ParentId
	{
		get
		{
			if (!iParentId.HasValue)
			{
				iParentId = SPRequestParameterUtility.GetValue<int?>(Context.Request, "DiscussionParentID");
				if (!iParentId.HasValue)
				{
					parentId = -1;
				}
				else
				{
					parentId = iParentId.Value;
				}
			}
			return parentId;
		}
	}

	private NoteField BodyField
	{
		get
		{
			if (!haveBodyField)
			{
				foreach (Control item in base.ItemContext.FormContext.FieldControlCollection)
				{
					if (item is NoteField { Field: not null } noteField && noteField.Field.InternalName == "Body")
					{
						bodyField = noteField;
						break;
					}
				}
				haveBodyField = true;
			}
			return bodyField;
		}
	}

	private LookupField CategoriesField
	{
		get
		{
			if (!haveCategoriesField)
			{
				foreach (Control item in base.ItemContext.FormContext.FieldControlCollection)
				{
					if (item is LookupField { Field: not null } lookupField && lookupField.Field.InternalName == "CategoriesLookup")
					{
						categoriesField = lookupField;
						break;
					}
				}
				haveCategoriesField = true;
			}
			return categoriesField;
		}
	}

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ControlMode == SPControlMode.New)
			{
				return base.Visible;
			}
			return false;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	private SPListItem GetParentItem(params string[] fields)
	{
		if (!haveParentItem)
		{
			parentItem = null;
			if (Visible && base.List != null && ParentId > 0)
			{
				parentItem = base.List.GetItemByIdSelectedFields(ParentId, fields);
			}
			haveParentItem = true;
		}
		return parentItem;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.FieldName = "ThreadIndex";
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (CategoriesField != null)
		{
			string value = SPRequestParameterUtility.TryGetValueCheckType<int>(Context.Request, "Category");
			if (!string.IsNullOrEmpty(value))
			{
				CategoriesField.Value = value;
			}
		}
		SPListItem sPListItem = GetParentItem("ThreadIndex", "ParentFolderId", "DiscussionTitleLookup", "Title", "Editor", "Author", "Modified", "Body", "FileRef", "FileDirRef");
		if (sPListItem == null)
		{
			return;
		}
		ViewState["ParentThreadIndex"] = sPListItem["ThreadIndex"];
		if (sPListItem.FileSystemObjectType == SPFileSystemObjectType.Folder)
		{
			ViewState["ParentFolderId"] = sPListItem.ID;
			ViewState["DiscussionFolderUrl"] = sPListItem.GetValue("FileRef", bThrowException: false);
		}
		else
		{
			ViewState["ParentFolderId"] = sPListItem["ParentFolderId"];
			ViewState["DiscussionFolderUrl"] = sPListItem.GetValue("FileDirRef", bThrowException: false);
		}
		ViewState["ParentItemEditor"] = sPListItem["Editor"];
		ViewState["ParentItemID"] = sPListItem.ID;
		if (BodyField != null && string.IsNullOrEmpty(BodyField.Text))
		{
			string value2 = SPRequestParameterUtility.GetValue<string>(Context.Request, "Body");
			if (value2 != null)
			{
				BodyField.Text = Regex.Replace(SPEncode.HtmlEncode(value2), "\\r?\\n", "<br/>");
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<div><br/><br/><hr class=\"ms-disc-quotedtext\"/>");
			WriteHeader(stringBuilder, SPResource.GetString("FromHeader"));
			AppendEncoded(stringBuilder, GetLookupValue((string)sPListItem["Author"]));
			stringBuilder.AppendLine("<br/>");
			WriteHeader(stringBuilder, SPResource.GetString("PostedHeader"));
			AppendEncoded(stringBuilder, SPUtility.FormatDate(base.ItemContext.Web, (DateTime)sPListItem["Modified"], SPDateFormat.DateTime, toWebLocalTime: false));
			stringBuilder.AppendLine("<br/>");
			WriteHeader(stringBuilder, SPResource.GetString("SubjectHeader"));
			AppendEncoded(stringBuilder, sPListItem.DisplayName);
			stringBuilder.AppendLine("<br/><br/>");
			stringBuilder.Append((string)sPListItem["Body"]);
			stringBuilder.AppendLine("</div>");
			BodyField.Text = stringBuilder.ToString();
		}
	}

	private static void WriteHeader(StringBuilder sb, string header)
	{
		sb.Append("<b>");
		AppendEncoded(sb, header);
		sb.Append("</b>");
	}

	private static void AppendEncoded(StringBuilder sb, string value)
	{
		sb.Append(SPHttpUtility.HtmlEncode(value));
	}

	private static string GetLookupValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(value);
		return sPFieldLookupValue.LookupValue;
	}

	internal static string GetLookupId(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(value);
		return sPFieldLookupValue.LookupId.ToString(CultureInfo.InvariantCulture);
	}

	public override void UpdateFieldValueInItem()
	{
		if (!Visible || base.ItemContext.ContentType == null)
		{
			return;
		}
		SPContentTypeId id = base.ItemContext.ContentType.Id;
		if (id.IsChildOf(SPBuiltInContentTypeId.Message))
		{
			base.Item["ParentFolderId"] = ViewState["ParentFolderId"];
			if (base.Item is SPListItem)
			{
				(base.Item as SPListItem).SetAsDiscussionReply();
				string text = (string)ViewState["DiscussionFolderUrl"];
				if (!string.IsNullOrEmpty(text))
				{
					(base.Item as SPListItem).SetParentFolderForNewListItem(text);
				}
				SPListItem sPListItem = base.Item as SPListItem;
				SPField fieldByInternalName = sPListItem.Fields.GetFieldByInternalName("ParentItemEditor", bThrowException: false);
				SPField fieldByInternalName2 = sPListItem.Fields.GetFieldByInternalName("ParentItemID", bThrowException: false);
				if (fieldByInternalName != null)
				{
					sPListItem[fieldByInternalName.Id] = ViewState["ParentItemEditor"];
				}
				if (fieldByInternalName2 != null)
				{
					sPListItem[fieldByInternalName2.Id] = ViewState["ParentItemID"];
				}
			}
			if (BodyField != null)
			{
				Match match = Regex.Match(BodyField.Text, "<hr class=.?ms-disc-quotedtext.?\\s*/?>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
				if (match.Success)
				{
					base.Item["TrimmedBody"] = BodyField.Text.Substring(0, match.Index) + "</div>";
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
		ItemFieldValue = SPUtility.CreateThreadIndex(time: (base.ItemContext.Web == null) ? DateTime.Now : base.ItemContext.Web.ServerNow, parentIndex: (string)ViewState["ParentThreadIndex"]);
	}
}
