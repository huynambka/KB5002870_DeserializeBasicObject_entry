using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SaveButton : FormComponent
{
	private string m_command = "Ribbon.ListForm.Edit.Commit.Publish";

	private string m_text;

	private string m_accesskey;

	private short m_tabIndex;

	private string m_cssClass;

	private Button m_oldSaveButton;

	private static readonly Guid usePathlKillSwitch = new Guid("312D46CB-4127-4A18-9924-19B50077F90D");

	protected override string DefaultTemplateName => "SaveButton";

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand
	{
		get
		{
			return m_command;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			m_command = value;
			ViewState["RibbonCommand"] = value;
		}
	}

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ControlMode == SPControlMode.Display)
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	public override bool ComponentRequiresPostback => false;

	internal bool UploadMode => base.ItemContext.FormContext.UploadMode;

	internal string CheckInComment
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(base.ItemContext.HttpRequestContext.Request, "CheckInComment");
			if (value == null)
			{
				return string.Empty;
			}
			return value;
		}
	}

	public string Text
	{
		get
		{
			return m_text;
		}
		set
		{
			m_text = value;
		}
	}

	public string AccessKey
	{
		get
		{
			return m_accesskey;
		}
		set
		{
			m_accesskey = value;
		}
	}

	public virtual short TabIndex
	{
		get
		{
			return m_tabIndex;
		}
		set
		{
			m_tabIndex = value;
		}
	}

	public string CssClass
	{
		get
		{
			return m_cssClass;
		}
		set
		{
			m_cssClass = value;
		}
	}

	internal Button ButtonControl
	{
		get
		{
			if (m_oldSaveButton == null)
			{
				Button button = (Button)TemplateContainer.FindControl("diidIOSaveItem");
				if (button == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "SaveButton"));
				}
				m_oldSaveButton = button;
			}
			return m_oldSaveButton;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Button buttonControl = ButtonControl;
		if (base.List.BaseType == SPBaseType.DocumentLibrary && base.ControlMode == SPControlMode.New && base.ItemContext.FormContext.IsFolder)
		{
			buttonControl.UseSubmitBehavior = true;
		}
		if (!string.IsNullOrEmpty(Text))
		{
			buttonControl.Text = Text;
		}
		if (base.List.BaseTemplate == SPListTemplateType.Survey)
		{
			if (base.ItemContext.FormContext.NextFieldName == null)
			{
				buttonControl.Text = SPResource.GetString("FinishSurvey");
			}
			else
			{
				buttonControl.OnClientClick = "if (!SurveyPrompt()) return false;";
			}
		}
		if (base.IsClientRenderedForm)
		{
			if (string.IsNullOrEmpty(buttonControl.OnClientClick) || buttonControl.OnClientClick.IndexOf("SPClientForms", StringComparison.Ordinal) == -1)
			{
				StringBuilder stringBuilder = new StringBuilder();
				string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "OnlyIncludeOneField");
				string value2 = SPRequestParameterUtility.GetValue<string>(Context.Request, "ClientFormOverwriteSave");
				if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2))
				{
					stringBuilder.Append("if (window.frameElement.ClientFormOverwriteSave && ");
					stringBuilder.Append("!window.frameElement.ClientFormOverwriteSave()) return false;");
				}
				stringBuilder.Append("if (SPClientForms.ClientFormManager.SubmitClientForm('");
				stringBuilder.Append(base.ListFormWP.Qualifier);
				stringBuilder.Append("')) return false;");
				buttonControl.OnClientClick += stringBuilder.ToString();
			}
			base.ClientFormManager.SubmitButtonID = ButtonControl.ClientID;
		}
		if (!string.IsNullOrEmpty(AccessKey))
		{
			buttonControl.AccessKey = AccessKey;
		}
		if (!string.IsNullOrEmpty(CssClass))
		{
			buttonControl.CssClass = CssClass;
		}
		if (Visible && !string.IsNullOrEmpty(RibbonCommand) && base.RenderContext.CurrentPageComponent != null && base.RenderContext.CurrentPageComponent is SPToolbarRibbonAdapter)
		{
			((SPListFormWebPartPageComponent)base.RenderContext.CurrentPageComponent).AddFormSubmitButton(this);
			string trimmedId = "Ribbon.DocLibListForm.Edit.Commit.CheckIn";
			if (string.Equals(RibbonCommand, "Ribbon.ListForm.Edit.Commit.CheckIn", StringComparison.Ordinal))
			{
				trimmedId = "Ribbon.DocLibListForm.Edit.Commit.Publish";
			}
			SPRibbon.GetCurrent(Page)?.TrimById(trimmedId);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.ControlMode == SPControlMode.Display)
		{
			return;
		}
		base.CreateChildControls();
		Button buttonControl = ButtonControl;
		if (base.ShouldDisableFormButton)
		{
			buttonControl.Enabled = false;
			return;
		}
		if (base.List != null && base.List.BaseType == SPBaseType.DocumentLibrary && base.ControlMode == SPControlMode.New)
		{
			buttonControl.OnClientClick = "if (!UploadDocuments()) return false;";
		}
		else
		{
			buttonControl.OnClientClick = "if (!PreSaveItem()) return false;";
		}
		if (Web.UIVersion > 3)
		{
			buttonControl.Text = SPResource.GetString("SaveButtonTextV4");
		}
		if (UploadMode && SPUtility.IsCheckedOut(base.Item))
		{
			buttonControl.Text = SPResource.GetString("SaveAndCheckIn");
			RibbonCommand = "Ribbon.ListForm.Edit.Commit.CheckIn";
		}
		buttonControl.TabIndex = TabIndex;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool OnBubbleEvent(object source, EventArgs e)
	{
		bool result = false;
		if (e is CommandEventArgs)
		{
			CommandEventArgs e2 = (CommandEventArgs)e;
			if (e2.CommandName == "SaveItem")
			{
				SPListItem listItem = base.ItemContext.ListItem;
				if (listItem != null && base.ItemContext.ContentType != null && !listItem.HasExternalDataSource)
				{
					try
					{
						listItem["ContentType"] = base.ItemContext.ContentType.Name;
						listItem.SetExtraInfo("ContentTypeId", base.ItemContext.ContentType.Id.ToString(), "");
					}
					catch (ArgumentException)
					{
					}
				}
				Page.Validate();
				if (!Page.IsValid)
				{
					result = true;
					EnsureAttachmentErrorMessage();
				}
				else
				{
					bool flag = false;
					EventHandler onSaveHandler = base.ItemContext.FormContext.OnSaveHandler;
					if (onSaveHandler != null)
					{
						ActionBeforeSaveItem(base.ItemContext);
						onSaveHandler(this, EventArgs.Empty);
						flag = base.ItemContext.FormContext.FieldValidationFailures == null && base.ItemContext.FormContext.ItemValidationFailure == null && base.ItemContext.FormContext.UniqueFieldsWithDuplicateValues == null;
					}
					else if (base.List.BaseTemplate == SPListTemplateType.Survey)
					{
						try
						{
							if (base.ItemContext.FormContext.NextFieldName == null)
							{
								listItem.Checkin();
								flag = true;
							}
							else if (base.ControlMode == SPControlMode.New)
							{
								listItem.Checkout();
								flag = true;
							}
							else
							{
								flag = SaveItem();
							}
						}
						catch (SPListDataValidationException ex2)
						{
							HandleListDataValidationException(ex2, base.ItemContext);
						}
					}
					else
					{
						flag = SaveItem();
					}
					result = true;
					if (flag)
					{
						string text = base.RedirectUrl;
						base.ItemContext.InSavePostBack = true;
						if (NeedToCreateWorkSpace())
						{
							GotoMeetingWorkspaceCreationPage(text);
							return result;
						}
						if (!base.ItemContext.IsPopUI)
						{
							if (base.ItemContext.List.BaseType == SPBaseType.DocumentLibrary)
							{
								SPFile file = ((SPListItem)base.Item).File;
								if (file != null)
								{
									text = SPResourcePath.GetDecodedUrlOrDefault(file.ServerRelativePath);
								}
								else
								{
									SPFolder folder = ((SPListItem)base.Item).Folder;
									text = ((folder == null) ? base.ItemContext.List.RootFolderUrl : SPResourcePath.GetDecodedUrlOrDefault(folder.ServerRelativePath));
								}
							}
							SPUtility.Redirect(text, SPRedirectFlags.UseSource, Context);
						}
						else
						{
							string value = SPRequestParameterUtility.GetValue<string>(base.ItemContext.HttpRequestContext.Request, "DialogRedirectUrl");
							if (!string.IsNullOrEmpty(value))
							{
								StringBuilder stringBuilder = new StringBuilder();
								stringBuilder.Append("<script type='text/javascript'>window.frameElement.commitPopup('");
								stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(value));
								stringBuilder.Append("');</script>");
								Context.Response.Write(stringBuilder.ToString());
							}
							else if (listItem != null && (listItem.File != null || listItem.Folder != null))
							{
								bool flag2 = listItem.File == null;
								string text2 = (flag2 ? SPResourcePath.GetDecodedUrlOrDefault(listItem.Folder.ServerRelativePath) : SPResourcePath.GetDecodedUrlOrDefault(listItem.File.ServerRelativePath));
								string scriptLiteralToEncode = ((text2.IndexOf(".", StringComparison.Ordinal) > 0) ? SPUtility.MapToIcon(Web, text2, string.Empty, IconSize.Size16) : "icgen.gif");
								Context.Response.Write(string.Format(CultureInfo.InvariantCulture, "<script type='text/javascript'>\r\n                                    retVal = {{}};\r\n                                    retVal['newFileUrl'] = \"{0}\";\r\n                                    retVal['isFolder'] = \"{1}\";\r\n                                    retVal['newFileSize'] = {2};\r\n                                    retVal['newFileIcon'] = \"{3}\";\r\n                                    window.frameElement.commitPopup(retVal);\r\n                                    </script>", SPHttpUtility.EcmaScriptStringLiteralEncode(text2), flag2 ? "true" : "false", flag2 ? 0 : listItem.File.Length, SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode)));
							}
							else
							{
								Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
							}
							Context.Response.Flush();
							Context.Response.End();
						}
					}
					else
					{
						EnsureAttachmentErrorMessage();
					}
				}
			}
		}
		return result;
	}

	private void EnsureAttachmentErrorMessage()
	{
		if (base.ItemContext.FormContext != null && base.ItemContext.FormContext.AttachmentsModified && base.ItemContext.FormContext.ItemValidationFailure == null)
		{
			base.ItemContext.FormContext.ItemValidationFailure = new SPListDataValidationException.SPFailure(SPListDataValidationException.SPValidationType.RequiredField, SPListDataValidationException.SPReason.DataFailure, "Attachments", "Attachments", SPResource.GetString("AttachmentFieldUpdatesNotAllowed"));
		}
	}

	private bool NeedToCreateWorkSpace()
	{
		return (base.ItemContext.List.BaseTemplate == SPListTemplateType.Events || (base.ItemContext.ContentType != null && base.ItemContext.ContentType.Id.IsChildOf(SPBuiltInContentTypeId.Event))) && base.ItemContext.FormContext.WantRedirectForMWS;
	}

	private void GotoMeetingWorkspaceCreationPage(string strRedirectUrl)
	{
		if (base.ItemContext.FormContext.FormMode == SPControlMode.New && base.ItemContext.FormContext.NeedIDForNewMWS)
		{
			strRedirectUrl = strRedirectUrl + "&Item=" + base.ItemContext.ListItem.ID.ToString(CultureInfo.InvariantCulture);
		}
		if (base.ItemContext.IsPopUI)
		{
			Context.Response.Write(string.Format(CultureInfo.InvariantCulture, "<script type='text/javascript'>if (window.parent) window.parent.location.href = '{0}';else window.location.href = '{0}';</script>", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(strRedirectUrl) }));
			Context.Response.Flush();
			Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(strRedirectUrl, SPRedirectFlags.Default, Context);
		}
	}

	protected virtual bool SaveItem()
	{
		return SaveItem(base.ItemContext, UploadMode, CheckInComment);
	}

	public static bool SaveItem(SPContext itemContext, bool uploadMode, string checkInComment)
	{
		if (itemContext == null)
		{
			throw new ArgumentNullException("itemContext");
		}
		if (checkInComment == null)
		{
			throw new ArgumentNullException("checkInComment");
		}
		ActionBeforeSaveItem(itemContext);
		if (itemContext.FormContext != null && itemContext.FormContext.FormMode == SPControlMode.New)
		{
			SPFolder sPFolder = null;
			if (!SPKillSwitch.IsActivated(usePathlKillSwitch, "3/23/2017", "Use SPResourcePath"))
			{
				SPResourcePath rootFolderPath = itemContext.RootFolderPath;
				if (!SPResourcePath.IsNullOrEmpty(rootFolderPath) && itemContext.List != null && itemContext.List.ParentWeb != null)
				{
					sPFolder = itemContext.List.ParentWeb.GetFolder(rootFolderPath);
				}
			}
			else
			{
				string rootFolderUrl = itemContext.RootFolderUrl;
				if (!string.IsNullOrEmpty(rootFolderUrl) && itemContext.List != null && itemContext.List.ParentWeb != null)
				{
					sPFolder = itemContext.List.ParentWeb.GetFolder(rootFolderUrl);
				}
			}
			if (sPFolder == null)
			{
				sPFolder = itemContext.List.RootFolder;
			}
			if (itemContext.FormContext.IsFolder)
			{
				try
				{
					CreateFolder(sPFolder, itemContext);
				}
				catch (SPListDataValidationException ex)
				{
					HandleListDataValidationException(ex, itemContext);
					return false;
				}
			}
			else
			{
				if (itemContext.List.BaseType == SPBaseType.DocumentLibrary)
				{
					throw new InvalidOperationException();
				}
				if (itemContext.Item == null)
				{
					throw new InvalidOperationException();
				}
				try
				{
					string leafName = SPRequestParameterUtility.GetValue<string>(itemContext.HttpRequestContext.Request, "filename");
					if (string.IsNullOrEmpty(leafName) || itemContext.ListItem == null || !itemContext.ListItem.IsNew)
					{
						itemContext.Item.Update();
					}
					else
					{
						SPListItem listItem = itemContext.ListItem;
						SPUtility.CreateParentFoldersForFile(itemContext.List, leafName, createAsListItem: true);
						int num = leafName.IndexOf('?');
						if (num >= 0)
						{
							leafName = leafName.Substring(0, num);
						}
						Utility.SplitUrl(leafName, out var dirName, out leafName);
						dirName = '/' + dirName;
						listItem.SetParentFolderForNewListItem(dirName);
						listItem.UpdateInternal(bSystem: false, bPreserveItemVersion: false, Guid.Empty, bMigration: false, bPublish: false, bNoVersion: false, bCheckOut: false, bCheckin: false, suppressAfterEvents: false, leafName, bPreserveItemUIVersion: false, bNoDemote: false);
					}
				}
				catch (SPListDataValidationException ex2)
				{
					HandleListDataValidationException(ex2, itemContext);
					return false;
				}
				catch (SPDuplicateValuesFoundException ex3)
				{
					SPFormContext formContext = itemContext.FormContext;
					formContext.UniqueFieldsWithDuplicateValues = ex3.UniqueFieldsWithDuplicateValues;
					return false;
				}
			}
		}
		else if (uploadMode)
		{
			SPListItem sPListItem = itemContext.Item as SPListItem;
			if (SPUtility.IsCheckedOut(sPListItem))
			{
				try
				{
					sPListItem.Update();
				}
				catch (SPListDataValidationException ex4)
				{
					HandleListDataValidationException(ex4, itemContext);
					return false;
				}
				try
				{
					sPListItem.File.CheckIn(checkInComment);
				}
				catch (SPDuplicateValuesFoundException ex5)
				{
					SPFormContext formContext2 = itemContext.FormContext;
					formContext2.UniqueFieldsWithDuplicateValues = ex5.UniqueFieldsWithDuplicateValues;
					return false;
				}
			}
			else
			{
				try
				{
					sPListItem.UpdateOverwriteVersion();
				}
				catch (SPDuplicateValuesFoundException ex6)
				{
					SPFormContext formContext3 = itemContext.FormContext;
					formContext3.UniqueFieldsWithDuplicateValues = ex6.UniqueFieldsWithDuplicateValues;
					return false;
				}
				catch (SPListDataValidationException ex7)
				{
					HandleListDataValidationException(ex7, itemContext);
					return false;
				}
			}
		}
		else
		{
			if (itemContext.Item == null)
			{
				throw new InvalidOperationException();
			}
			try
			{
				itemContext.Item.Update();
			}
			catch (SPListDataValidationException ex8)
			{
				HandleListDataValidationException(ex8, itemContext);
				return false;
			}
			catch (SPDuplicateValuesFoundException ex9)
			{
				SPFormContext formContext4 = itemContext.FormContext;
				formContext4.UniqueFieldsWithDuplicateValues = ex9.UniqueFieldsWithDuplicateValues;
				return false;
			}
			catch (SPException ex10)
			{
				SPList list = itemContext.List;
				if (ex10.ErrorCode == -2130575305 && list != null && (list.BaseTemplate == SPListTemplateType.WebPageLibrary || list.BaseType != SPBaseType.DocumentLibrary))
				{
					throw new SPException(SPResource.GetString("ListVersionMismatch"));
				}
				throw;
			}
		}
		HandleNonFatalError(itemContext);
		return true;
	}

	internal static void HandleNonFatalError(SPContext itemContext)
	{
		if (itemContext.FormContext.NonFatalError != null)
		{
			throw new SPException(itemContext.FormContext.NonFatalError);
		}
	}

	private static bool CreateFolder(SPFolder folder, SPContext itemContext)
	{
		FileField fileField = null;
		string text = string.Empty;
		foreach (Control item in itemContext.FormContext.FieldControlCollection)
		{
			if (item is FileField && item.Visible)
			{
				fileField = (FileField)item;
				text = (string)fileField.Value;
				break;
			}
		}
		if (string.IsNullOrEmpty(text) && itemContext.FormContext != null)
		{
			text = itemContext.FormContext.NewFolderName;
		}
		if (string.IsNullOrEmpty(text) && itemContext.List.BaseType == SPBaseType.DocumentLibrary)
		{
			throw new ArgumentException("Could not find FileField control.");
		}
		itemContext.ListItem.Name = text;
		itemContext.ListItem.FileSystemObjectType = SPFileSystemObjectType.Folder;
		if (string.IsNullOrEmpty(itemContext.ListItem.Name) && !string.IsNullOrEmpty(itemContext.ListItem.Title))
		{
			return SPUtility.AddUniqueFile(itemContext.ListItem.Title, string.Empty, SPGlobal.MAX_LEAFNAME_LENGTH, !SPUtilityInternal.AllowPoundPercentInPathKillSwitchActivated() && itemContext.Web.IsPoundPercentLegalInStorePath, delegate(string name)
			{
				itemContext.ListItem.Name = name;
				itemContext.ListItem.Update();
				return true;
			});
		}
		itemContext.ListItem.Update();
		return true;
	}

	private static void ActionBeforeSaveItem(SPContext itemContext)
	{
		if ((itemContext.List.BaseTemplate != SPListTemplateType.Events && (itemContext.ContentType == null || !itemContext.ContentType.Id.IsChildOf(SPBuiltInContentTypeId.Event))) || itemContext.FormContext.FormMode == SPControlMode.Display || !itemContext.FormContext.NeedCompleteRecurrence)
		{
			return;
		}
		ArrayList fieldControlCollection = itemContext.FormContext.FieldControlCollection;
		int num = 0;
		foreach (Control item in fieldControlCollection)
		{
			if (num > 1)
			{
				break;
			}
			if (item is RecurrenceField || item is AllDayEventField)
			{
				num++;
				if (item is RecurrenceField)
				{
					RecurrenceField recurrenceField = (RecurrenceField)item;
					recurrenceField.CompleteItemLoad();
				}
				if (item is AllDayEventField)
				{
					AllDayEventField allDayEventField = (AllDayEventField)item;
					allDayEventField.CompleteItemLoad();
				}
			}
		}
	}

	internal static void HandleListDataValidationException(SPListDataValidationException ex, SPContext itemContext)
	{
		SPFormContext formContext = itemContext.FormContext;
		formContext.FieldValidationFailures = ex.FieldFailures;
		formContext.ItemValidationFailure = ex.ItemFailure;
	}
}
