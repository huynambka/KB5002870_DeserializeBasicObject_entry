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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200233A RID: 9018
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SaveButton : FormComponent
	{
		// Token: 0x17006980 RID: 27008
		// (get) Token: 0x060161E9 RID: 90601 RVA: 0x008765C4 File Offset: 0x008747C4
		protected override string DefaultTemplateName
		{
			get
			{
				return "SaveButton";
			}
		}

		// Token: 0x17006981 RID: 27009
		// (get) Token: 0x060161EA RID: 90602 RVA: 0x008765CB File Offset: 0x008747CB
		// (set) Token: 0x060161EB RID: 90603 RVA: 0x008765D3 File Offset: 0x008747D3
		[Category("Behavior")]
		[DefaultValue("")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_command = value;
				this.ViewState["RibbonCommand"] = value;
			}
		}

		// Token: 0x17006982 RID: 27010
		// (get) Token: 0x060161EC RID: 90604 RVA: 0x008765F7 File Offset: 0x008747F7
		// (set) Token: 0x060161ED RID: 90605 RVA: 0x0087660A File Offset: 0x0087480A
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.ControlMode != SPControlMode.Display && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x17006983 RID: 27011
		// (get) Token: 0x060161EE RID: 90606 RVA: 0x00876613 File Offset: 0x00874813
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006984 RID: 27012
		// (get) Token: 0x060161EF RID: 90607 RVA: 0x00876616 File Offset: 0x00874816
		internal bool UploadMode
		{
			get
			{
				return base.ItemContext.FormContext.UploadMode;
			}
		}

		// Token: 0x17006985 RID: 27013
		// (get) Token: 0x060161F0 RID: 90608 RVA: 0x00876628 File Offset: 0x00874828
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

		// Token: 0x17006986 RID: 27014
		// (get) Token: 0x060161F1 RID: 90609 RVA: 0x0087665A File Offset: 0x0087485A
		// (set) Token: 0x060161F2 RID: 90610 RVA: 0x00876662 File Offset: 0x00874862
		public string Text
		{
			get
			{
				return this.m_text;
			}
			set
			{
				this.m_text = value;
			}
		}

		// Token: 0x17006987 RID: 27015
		// (get) Token: 0x060161F3 RID: 90611 RVA: 0x0087666B File Offset: 0x0087486B
		// (set) Token: 0x060161F4 RID: 90612 RVA: 0x00876673 File Offset: 0x00874873
		public string AccessKey
		{
			get
			{
				return this.m_accesskey;
			}
			set
			{
				this.m_accesskey = value;
			}
		}

		// Token: 0x17006988 RID: 27016
		// (get) Token: 0x060161F5 RID: 90613 RVA: 0x0087667C File Offset: 0x0087487C
		// (set) Token: 0x060161F6 RID: 90614 RVA: 0x00876684 File Offset: 0x00874884
		public virtual short TabIndex
		{
			get
			{
				return this.m_tabIndex;
			}
			set
			{
				this.m_tabIndex = value;
			}
		}

		// Token: 0x17006989 RID: 27017
		// (get) Token: 0x060161F7 RID: 90615 RVA: 0x0087668D File Offset: 0x0087488D
		// (set) Token: 0x060161F8 RID: 90616 RVA: 0x00876695 File Offset: 0x00874895
		public string CssClass
		{
			get
			{
				return this.m_cssClass;
			}
			set
			{
				this.m_cssClass = value;
			}
		}

		// Token: 0x1700698A RID: 27018
		// (get) Token: 0x060161F9 RID: 90617 RVA: 0x008766A0 File Offset: 0x008748A0
		internal Button ButtonControl
		{
			get
			{
				if (this.m_oldSaveButton == null)
				{
					Button button = (Button)this.TemplateContainer.FindControl("diidIOSaveItem");
					if (button == null)
					{
						throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "SaveButton" }));
					}
					this.m_oldSaveButton = button;
				}
				return this.m_oldSaveButton;
			}
		}

		// Token: 0x060161FA RID: 90618 RVA: 0x008766FC File Offset: 0x008748FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			Button buttonControl = this.ButtonControl;
			if (base.List.BaseType == SPBaseType.DocumentLibrary && base.ControlMode == SPControlMode.New && base.ItemContext.FormContext.IsFolder)
			{
				buttonControl.UseSubmitBehavior = true;
			}
			if (!string.IsNullOrEmpty(this.Text))
			{
				buttonControl.Text = this.Text;
			}
			if (base.List.BaseTemplate == SPListTemplateType.Survey)
			{
				if (base.ItemContext.FormContext.NextFieldName == null)
				{
					buttonControl.Text = SPResource.GetString("FinishSurvey", new object[0]);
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
					string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "OnlyIncludeOneField");
					string value2 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "ClientFormOverwriteSave");
					if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2))
					{
						stringBuilder.Append("if (window.frameElement.ClientFormOverwriteSave && ");
						stringBuilder.Append("!window.frameElement.ClientFormOverwriteSave()) return false;");
					}
					stringBuilder.Append("if (SPClientForms.ClientFormManager.SubmitClientForm('");
					stringBuilder.Append(base.ListFormWP.Qualifier);
					stringBuilder.Append("')) return false;");
					Button button = buttonControl;
					button.OnClientClick += stringBuilder.ToString();
				}
				base.ClientFormManager.SubmitButtonID = this.ButtonControl.ClientID;
			}
			if (!string.IsNullOrEmpty(this.AccessKey))
			{
				buttonControl.AccessKey = this.AccessKey;
			}
			if (!string.IsNullOrEmpty(this.CssClass))
			{
				buttonControl.CssClass = this.CssClass;
			}
			if (this.Visible && !string.IsNullOrEmpty(this.RibbonCommand) && base.RenderContext.CurrentPageComponent != null && base.RenderContext.CurrentPageComponent is SPToolbarRibbonAdapter)
			{
				((SPListFormWebPartPageComponent)base.RenderContext.CurrentPageComponent).AddFormSubmitButton(this);
				string text = "Ribbon.DocLibListForm.Edit.Commit.CheckIn";
				if (string.Equals(this.RibbonCommand, "Ribbon.ListForm.Edit.Commit.CheckIn", StringComparison.Ordinal))
				{
					text = "Ribbon.DocLibListForm.Edit.Commit.Publish";
				}
				SPRibbon current = SPRibbon.GetCurrent(this.Page);
				if (current != null)
				{
					current.TrimById(text);
				}
			}
		}

		// Token: 0x060161FB RID: 90619 RVA: 0x0087693C File Offset: 0x00874B3C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			base.CreateChildControls();
			Button buttonControl = this.ButtonControl;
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
			if (this.Web.UIVersion > 3)
			{
				buttonControl.Text = SPResource.GetString("SaveButtonTextV4", new object[0]);
			}
			if (this.UploadMode && SPUtility.IsCheckedOut(base.Item))
			{
				buttonControl.Text = SPResource.GetString("SaveAndCheckIn", new object[0]);
				this.RibbonCommand = "Ribbon.ListForm.Edit.Commit.CheckIn";
			}
			buttonControl.TabIndex = this.TabIndex;
		}

		// Token: 0x060161FC RID: 90620 RVA: 0x00876A10 File Offset: 0x00874C10
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			bool flag = false;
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
					this.Page.Validate();
					if (!this.Page.IsValid)
					{
						flag = true;
						this.EnsureAttachmentErrorMessage();
					}
					else
					{
						bool flag2 = false;
						EventHandler onSaveHandler = base.ItemContext.FormContext.OnSaveHandler;
						if (onSaveHandler != null)
						{
							SaveButton.ActionBeforeSaveItem(base.ItemContext);
							onSaveHandler(this, EventArgs.Empty);
							flag2 = base.ItemContext.FormContext.FieldValidationFailures == null && base.ItemContext.FormContext.ItemValidationFailure == null && base.ItemContext.FormContext.UniqueFieldsWithDuplicateValues == null;
						}
						else
						{
							if (base.List.BaseTemplate == SPListTemplateType.Survey)
							{
								try
								{
									if (base.ItemContext.FormContext.NextFieldName == null)
									{
										listItem.Checkin();
										flag2 = true;
									}
									else if (base.ControlMode == SPControlMode.New)
									{
										listItem.Checkout();
										flag2 = true;
									}
									else
									{
										flag2 = this.SaveItem();
									}
									goto IL_018D;
								}
								catch (SPListDataValidationException ex)
								{
									SaveButton.HandleListDataValidationException(ex, base.ItemContext);
									goto IL_018D;
								}
							}
							flag2 = this.SaveItem();
						}
						IL_018D:
						flag = true;
						if (flag2)
						{
							string text = base.RedirectUrl;
							base.ItemContext.InSavePostBack = true;
							if (this.NeedToCreateWorkSpace())
							{
								this.GotoMeetingWorkspaceCreationPage(text);
								return flag;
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
										if (folder != null)
										{
											text = SPResourcePath.GetDecodedUrlOrDefault(folder.ServerRelativePath);
										}
										else
										{
											text = base.ItemContext.List.RootFolderUrl;
										}
									}
								}
								SPUtility.Redirect(text, SPRedirectFlags.UseSource, this.Context);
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
									this.Context.Response.Write(stringBuilder.ToString());
								}
								else if (listItem != null && (listItem.File != null || listItem.Folder != null))
								{
									bool flag3 = listItem.File == null;
									string text2 = (flag3 ? SPResourcePath.GetDecodedUrlOrDefault(listItem.Folder.ServerRelativePath) : SPResourcePath.GetDecodedUrlOrDefault(listItem.File.ServerRelativePath));
									string text3 = ((text2.IndexOf(".", StringComparison.Ordinal) > 0) ? SPUtility.MapToIcon(this.Web, text2, string.Empty, IconSize.Size16) : "icgen.gif");
									this.Context.Response.Write(string.Format(CultureInfo.InvariantCulture, "<script type='text/javascript'>\r\n                                    retVal = {{}};\r\n                                    retVal['newFileUrl'] = \"{0}\";\r\n                                    retVal['isFolder'] = \"{1}\";\r\n                                    retVal['newFileSize'] = {2};\r\n                                    retVal['newFileIcon'] = \"{3}\";\r\n                                    window.frameElement.commitPopup(retVal);\r\n                                    </script>", new object[]
									{
										SPHttpUtility.EcmaScriptStringLiteralEncode(text2),
										flag3 ? "true" : "false",
										flag3 ? 0L : listItem.File.Length,
										SPHttpUtility.EcmaScriptStringLiteralEncode(text3)
									}));
								}
								else
								{
									this.Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
								}
								this.Context.Response.Flush();
								this.Context.Response.End();
							}
						}
						else
						{
							this.EnsureAttachmentErrorMessage();
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x060161FD RID: 90621 RVA: 0x00876E24 File Offset: 0x00875024
		private void EnsureAttachmentErrorMessage()
		{
			if (base.ItemContext.FormContext != null && base.ItemContext.FormContext.AttachmentsModified && base.ItemContext.FormContext.ItemValidationFailure == null)
			{
				base.ItemContext.FormContext.ItemValidationFailure = new SPListDataValidationException.SPFailure(SPListDataValidationException.SPValidationType.RequiredField, SPListDataValidationException.SPReason.DataFailure, "Attachments", "Attachments", SPResource.GetString("AttachmentFieldUpdatesNotAllowed", new object[0]));
			}
		}

		// Token: 0x060161FE RID: 90622 RVA: 0x00876E94 File Offset: 0x00875094
		private bool NeedToCreateWorkSpace()
		{
			return (base.ItemContext.List.BaseTemplate == SPListTemplateType.Events || (base.ItemContext.ContentType != null && base.ItemContext.ContentType.Id.IsChildOf(SPBuiltInContentTypeId.Event))) && base.ItemContext.FormContext.WantRedirectForMWS;
		}

		// Token: 0x060161FF RID: 90623 RVA: 0x00876EF8 File Offset: 0x008750F8
		private void GotoMeetingWorkspaceCreationPage(string strRedirectUrl)
		{
			if (base.ItemContext.FormContext.FormMode == SPControlMode.New && base.ItemContext.FormContext.NeedIDForNewMWS)
			{
				strRedirectUrl = strRedirectUrl + "&Item=" + base.ItemContext.ListItem.ID.ToString(CultureInfo.InvariantCulture);
			}
			if (base.ItemContext.IsPopUI)
			{
				this.Context.Response.Write(string.Format(CultureInfo.InvariantCulture, "<script type='text/javascript'>if (window.parent) window.parent.location.href = '{0}';else window.location.href = '{0}';</script>", new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(strRedirectUrl) }));
				this.Context.Response.Flush();
				this.Context.Response.End();
				return;
			}
			SPUtility.Redirect(strRedirectUrl, SPRedirectFlags.Default, this.Context);
		}

		// Token: 0x06016200 RID: 90624 RVA: 0x00876FC0 File Offset: 0x008751C0
		protected virtual bool SaveItem()
		{
			return SaveButton.SaveItem(base.ItemContext, this.UploadMode, this.CheckInComment);
		}

		// Token: 0x06016201 RID: 90625 RVA: 0x00876FDC File Offset: 0x008751DC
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
			SaveButton.ActionBeforeSaveItem(itemContext);
			if (itemContext.FormContext != null && itemContext.FormContext.FormMode == SPControlMode.New)
			{
				SPFolder spfolder = null;
				if (!SPKillSwitch.IsActivated(SaveButton.usePathlKillSwitch, "3/23/2017", "Use SPResourcePath"))
				{
					SPResourcePath rootFolderPath = itemContext.RootFolderPath;
					if (!SPResourcePath.IsNullOrEmpty(rootFolderPath) && itemContext.List != null && itemContext.List.ParentWeb != null)
					{
						spfolder = itemContext.List.ParentWeb.GetFolder(rootFolderPath);
					}
				}
				else
				{
					string rootFolderUrl = itemContext.RootFolderUrl;
					if (!string.IsNullOrEmpty(rootFolderUrl) && itemContext.List != null && itemContext.List.ParentWeb != null)
					{
						spfolder = itemContext.List.ParentWeb.GetFolder(rootFolderUrl);
					}
				}
				if (spfolder == null)
				{
					spfolder = itemContext.List.RootFolder;
				}
				if (itemContext.FormContext.IsFolder)
				{
					try
					{
						SaveButton.CreateFolder(spfolder, itemContext);
						goto IL_033D;
					}
					catch (SPListDataValidationException ex)
					{
						SaveButton.HandleListDataValidationException(ex, itemContext);
						return false;
					}
				}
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
					string text = SPRequestParameterUtility.GetValue<string>(itemContext.HttpRequestContext.Request, "filename");
					if (string.IsNullOrEmpty(text) || itemContext.ListItem == null || !itemContext.ListItem.IsNew)
					{
						itemContext.Item.Update();
					}
					else
					{
						SPListItem listItem = itemContext.ListItem;
						SPUtility.CreateParentFoldersForFile(itemContext.List, text, true);
						int num = text.IndexOf('?');
						if (num >= 0)
						{
							text = text.Substring(0, num);
						}
						string text2;
						Utility.SplitUrl(text, out text2, out text);
						text2 = '/' + text2;
						listItem.SetParentFolderForNewListItem(text2);
						listItem.UpdateInternal(false, false, Guid.Empty, false, false, false, false, false, false, text, false, false);
					}
					goto IL_033D;
				}
				catch (SPListDataValidationException ex2)
				{
					SaveButton.HandleListDataValidationException(ex2, itemContext);
					return false;
				}
				catch (SPDuplicateValuesFoundException ex3)
				{
					SPFormContext formContext = itemContext.FormContext;
					formContext.UniqueFieldsWithDuplicateValues = ex3.UniqueFieldsWithDuplicateValues;
					return false;
				}
			}
			if (uploadMode)
			{
				SPListItem splistItem = itemContext.Item as SPListItem;
				if (SPUtility.IsCheckedOut(splistItem))
				{
					try
					{
						splistItem.Update();
					}
					catch (SPListDataValidationException ex4)
					{
						SaveButton.HandleListDataValidationException(ex4, itemContext);
						return false;
					}
					try
					{
						splistItem.File.CheckIn(checkInComment);
						goto IL_033D;
					}
					catch (SPDuplicateValuesFoundException ex5)
					{
						SPFormContext formContext2 = itemContext.FormContext;
						formContext2.UniqueFieldsWithDuplicateValues = ex5.UniqueFieldsWithDuplicateValues;
						return false;
					}
				}
				try
				{
					splistItem.UpdateOverwriteVersion();
					goto IL_033D;
				}
				catch (SPDuplicateValuesFoundException ex6)
				{
					SPFormContext formContext3 = itemContext.FormContext;
					formContext3.UniqueFieldsWithDuplicateValues = ex6.UniqueFieldsWithDuplicateValues;
					return false;
				}
				catch (SPListDataValidationException ex7)
				{
					SaveButton.HandleListDataValidationException(ex7, itemContext);
					return false;
				}
			}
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
				SaveButton.HandleListDataValidationException(ex8, itemContext);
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
					throw new SPException(SPResource.GetString("ListVersionMismatch", new object[0]));
				}
				throw;
			}
			IL_033D:
			SaveButton.HandleNonFatalError(itemContext);
			return true;
		}

		// Token: 0x06016202 RID: 90626 RVA: 0x008773AC File Offset: 0x008755AC
		internal static void HandleNonFatalError(SPContext itemContext)
		{
			if (itemContext.FormContext.NonFatalError != null)
			{
				throw new SPException(itemContext.FormContext.NonFatalError);
			}
		}

		// Token: 0x06016203 RID: 90627 RVA: 0x008773F8 File Offset: 0x008755F8
		private static bool CreateFolder(SPFolder folder, SPContext itemContext)
		{
			string text = string.Empty;
			foreach (object obj in itemContext.FormContext.FieldControlCollection)
			{
				Control control = (Control)obj;
				if (control is FileField && control.Visible)
				{
					FileField fileField = (FileField)control;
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
				return SPUtility.AddUniqueFile<bool>(itemContext.ListItem.Title, string.Empty, SPGlobal.MAX_LEAFNAME_LENGTH, !SPUtilityInternal.AllowPoundPercentInPathKillSwitchActivated() && itemContext.Web.IsPoundPercentLegalInStorePath, delegate(string name)
				{
					itemContext.ListItem.Name = name;
					itemContext.ListItem.Update();
					return true;
				});
			}
			itemContext.ListItem.Update();
			return true;
		}

		// Token: 0x06016204 RID: 90628 RVA: 0x008775A0 File Offset: 0x008757A0
		private static void ActionBeforeSaveItem(SPContext itemContext)
		{
			if ((itemContext.List.BaseTemplate == SPListTemplateType.Events || (itemContext.ContentType != null && itemContext.ContentType.Id.IsChildOf(SPBuiltInContentTypeId.Event))) && itemContext.FormContext.FormMode != SPControlMode.Display && itemContext.FormContext.NeedCompleteRecurrence)
			{
				ArrayList fieldControlCollection = itemContext.FormContext.FieldControlCollection;
				int num = 0;
				foreach (object obj in fieldControlCollection)
				{
					Control control = (Control)obj;
					if (num > 1)
					{
						break;
					}
					if (control is RecurrenceField || control is AllDayEventField)
					{
						num++;
						if (control is RecurrenceField)
						{
							RecurrenceField recurrenceField = (RecurrenceField)control;
							recurrenceField.CompleteItemLoad();
						}
						if (control is AllDayEventField)
						{
							AllDayEventField allDayEventField = (AllDayEventField)control;
							allDayEventField.CompleteItemLoad();
						}
					}
				}
			}
		}

		// Token: 0x06016205 RID: 90629 RVA: 0x008776A0 File Offset: 0x008758A0
		internal static void HandleListDataValidationException(SPListDataValidationException ex, SPContext itemContext)
		{
			SPFormContext formContext = itemContext.FormContext;
			formContext.FieldValidationFailures = ex.FieldFailures;
			formContext.ItemValidationFailure = ex.ItemFailure;
		}

		// Token: 0x0400E342 RID: 58178
		private string m_command = "Ribbon.ListForm.Edit.Commit.Publish";

		// Token: 0x0400E343 RID: 58179
		private string m_text;

		// Token: 0x0400E344 RID: 58180
		private string m_accesskey;

		// Token: 0x0400E345 RID: 58181
		private short m_tabIndex;

		// Token: 0x0400E346 RID: 58182
		private string m_cssClass;

		// Token: 0x0400E347 RID: 58183
		private Button m_oldSaveButton;

		// Token: 0x0400E348 RID: 58184
		private static readonly Guid usePathlKillSwitch = new Guid("312D46CB-4127-4A18-9924-19B50077F90D");
	}
}
