using System;
using System.Collections.Specialized;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ApplicationPages;

public class Checkin : LayoutsPageBase
{
	private string _strFileName;

	private string _strSource;

	private SPFile _spFile;

	private SPList _spList;

	private SPUser _spCheckoutUser;

	private bool _fMustBreakCheckOut;

	private bool _fSetMustBreakCheckOut;

	private bool _fSetList;

	private SPWeb _web;

	protected PlaceHolder CheckinMajorOption;

	protected PlaceHolder CheckinOption;

	protected PlaceHolder CheckinOverWriteOption;

	protected PlaceHolder PublishDescription;

	protected PlaceHolder CheckinOverWriteUnavailableText;

	protected Label CheckinLabel;

	protected Label PageTitleLabel;

	protected Label PageDescriptionLabel;

	protected Label CheckinMinorVersion;

	protected Label CheckinMajorVersion;

	protected Label CheckinOverWriteVersion;

	protected Literal PageTitleLabel1;

	private static readonly Guid SupportPoundPercentKillSwitchId = new Guid("65B4C4E8-DDDB-4C6E-81FD-F38C012C9A5F");

	private SPWeb PrivateWeb
	{
		get
		{
			if (_web != null)
			{
				return _web;
			}
			SPContext val = ((SPContext.Current != null && SPContext.Current.HasRemoteContext) ? SPContext.Current.GetRemoteContext() : null);
			if (val != null && val.Web != null)
			{
				_web = val.Web;
			}
			else
			{
				_web = ((UnsecuredLayoutsPageBase)this).Web;
			}
			return _web;
		}
	}

	protected bool IsBulkOperation => SPRequestParameterUtility.HasParameter(((Control)(object)this).Context.Request, "IsBulk");

	protected SPFile File
	{
		get
		{
			if (IsBulkOperation)
			{
				return null;
			}
			if (_spFile == null)
			{
				if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SupportPoundPercentKillSwitchId, "3/10/2017", "Support PoundPercent for shortcut", (FlightId)0))
				{
					_spFile = PrivateWeb.GetFile(SPResourcePath.FromDecodedUrl(strFileName));
				}
				else
				{
					_spFile = PrivateWeb.GetFile(strFileName);
				}
			}
			return _spFile;
		}
	}

	private SPList List
	{
		get
		{
			if (!_fSetList)
			{
				if (IsBulkOperation)
				{
					_spList = SPContext.Current.List;
				}
				else if (File.InDocumentLibrary)
				{
					Guid containingDocumentLibrary = File.ParentFolder.ContainingDocumentLibrary;
					_spList = PrivateWeb.Lists[containingDocumentLibrary];
				}
				_fSetList = true;
			}
			return _spList;
		}
	}

	protected bool HasCopyDestinations
	{
		get
		{
			if (File == null || File.Item == null)
			{
				return false;
			}
			object obj = ((SPItem)File.Item)["_HasCopyDestinations"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
	}

	private bool EnableMinorVersions
	{
		get
		{
			if (List == null)
			{
				return false;
			}
			return List.EnableMinorVersions;
		}
	}

	private bool Moderate
	{
		get
		{
			if (List == null)
			{
				return false;
			}
			return List.EnableModeration;
		}
	}

	private string strSource
	{
		get
		{
			if (_strSource == null)
			{
				NameValueCollection nameValueCollection = ((Page)this).Request.Params;
				_strSource = SPEncode.UrlDecodeAsUrl(nameValueCollection["Source"]);
				if (_strSource == null)
				{
					_strSource = PrivateWeb.Url;
				}
			}
			return _strSource;
		}
	}

	private string strFileName
	{
		get
		{
			if (_strFileName == null)
			{
				NameValueCollection nameValueCollection = ((Page)this).Request.Params;
				_strFileName = nameValueCollection["FileName"];
				if (_strFileName == null)
				{
					throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "FileName" }));
				}
			}
			return _strFileName;
		}
	}

	private bool fPostBack
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["PostBack"];
			return text == "true";
		}
	}

	private bool fDoCheckout
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["Checkout"];
			return text == "true";
		}
	}

	protected bool fDoPublish
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["Publish"];
			return text == "true";
		}
	}

	private bool fDoUnPublish
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["UnPublish"];
			return text == "true";
		}
	}

	public override string PageToRedirectOnCancel => strSource;

	private bool fKeepCheckout
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["KeepCheckout"];
			return text == "1";
		}
	}

	private bool fDiscardCheckout
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["DiscardCheckout"];
			return text == "true";
		}
	}

	protected bool fMustBreakCheckOut
	{
		get
		{
			if (!_fSetMustBreakCheckOut)
			{
				try
				{
					_spCheckoutUser = File.CheckedOutByUser;
					_fMustBreakCheckOut = !CUtil.FIsSameUser(PrivateWeb.CurrentUser, _spCheckoutUser);
					_fSetMustBreakCheckOut = true;
				}
				catch
				{
					_fMustBreakCheckOut = !IsBulkOperation;
					_fSetMustBreakCheckOut = true;
				}
			}
			return _fMustBreakCheckOut;
		}
	}

	protected bool IsCheckoutToLocal
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			if (File == null)
			{
				return false;
			}
			return (int)File.CheckOutType == 1;
		}
	}

	private string strCheckinDescription
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["CheckinDescription"];
			if (text == null)
			{
				return "";
			}
			return text;
		}
	}

	private string strCheckinAction => ((Page)this).Request.Params["CheckinAction"];

	protected string AbsoluteFileUrl
	{
		get
		{
			if (File != null)
			{
				return File.ParentFolder.ParentWeb.Url + "/" + File.Url;
			}
			return null;
		}
	}

	private bool UpdateCopies
	{
		get
		{
			string text = ((Page)this).Request.Params["UpdateCopies"];
			if (text != null)
			{
				return text == "1";
			}
			return false;
		}
	}

	protected override SPBasePermissions RightsRequired
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (IsBulkOperation)
			{
				return (SPBasePermissions)69632;
			}
			return ((LayoutsPageBase)this).RightsRequired;
		}
	}

	protected override bool RequireDefaultLayoutsRights => !IsBulkOperation;

	private string BulkCheckinScript
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected I4, but got Unknown
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<script type='text/javascript'>var checkinArgs = {{cmt:'{0}', cit:{1}, kco:{2}}};\r\n                    window.frameElement.commitPopup(checkinArgs);</script>", SPHttpUtility.EcmaScriptStringLiteralEncode(strCheckinDescription), (int)CheckinType, fKeepCheckout ? "true" : "false");
			return stringBuilder.ToString();
		}
	}

	private SPCheckinType CheckinType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			SPCheckinType result = (SPCheckinType)0;
			switch (strCheckinAction)
			{
			case "ActionCheckinPublish":
				result = (SPCheckinType)1;
				break;
			case "ActionCheckinOverwrite":
				result = (SPCheckinType)2;
				break;
			}
			return result;
		}
	}

	protected override void OnPreInit(EventArgs e)
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnPreInit(e);
		if (IsBulkOperation || (!fDoCheckout && !fDiscardCheckout && !fDoUnPublish))
		{
			return;
		}
		if (fDoCheckout)
		{
			File.CheckOut((SPCheckOutType)0, (string)null);
		}
		else if (fDiscardCheckout)
		{
			File.UndoCheckOut();
		}
		else if (fDoUnPublish)
		{
			if (List != null && File != null && File.Item != null)
			{
				Guid workflowId = List.DefaultContentApprovalWorkflowId;
				SPListItem item = File.Item;
				if (workflowId != Guid.Empty && item != null && item.DoesUserHavePermissionsForUI((SPBasePermissions)4))
				{
					Guid siteId = PrivateWeb.Site.ID;
					Guid webId = PrivateWeb.ID;
					Guid listId = List.ID;
					int itemId = ((SPItem)File.Item).ID;
					if (!SPUtility.ValidateFormDigest())
					{
						throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
					}
					SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						//IL_000c: Expected O, but got Unknown
						//IL_004e: Unknown result type (might be due to invalid IL or missing references)
						//IL_0055: Expected O, but got Unknown
						SPSite val = new SPSite(siteId);
						try
						{
							SPWeb val2 = val.OpenWeb(webId);
							try
							{
								SPListItem itemById = val2.Lists[listId].GetItemById(itemId);
								SPWorkflowCollection workflows = itemById.Workflows;
								foreach (SPWorkflow item2 in (SPBaseCollection)workflows)
								{
									SPWorkflow val3 = item2;
									if (val3.ParentAssociation.Id == workflowId)
									{
										SPWorkflowManager.CancelWorkflow(val3);
									}
								}
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					});
				}
			}
			File.UnPublish(File.CheckInComment);
		}
		NavigateAway();
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		if (!fPostBack)
		{
			if (!IsBulkOperation && (fDoCheckout || fDiscardCheckout || fDoUnPublish))
			{
				return;
			}
			if (File != null && File.Item != null)
			{
				((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)File.Item;
			}
			else if (List != null)
			{
				((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)List;
			}
			if (fDoPublish)
			{
				if (CheckinOption != null)
				{
					CheckinOption.Visible = false;
				}
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					PageTitleLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("Publish", new object[0]));
				}
				PageTitleLabel1.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("Publish", new object[0]));
				PageDescriptionLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("PublishDesp", new object[0]));
				if (Moderate)
				{
					PublishDescription.Visible = true;
				}
				return;
			}
			if (File != null && File.Item != null && File.Item.MissingRequiredFields)
			{
				throw new SPException(SPResource.GetString("CheckInWithMissingFields", new object[0]));
			}
			bool flag = true;
			object obj = ((File == null) ? null : File.Properties["vti_candeleteversion"]);
			if (obj == null || (string)obj == "false")
			{
				flag = false;
			}
			if (CheckinOption != null)
			{
				CheckinOption.Visible = true;
			}
			if (Moderate)
			{
				PublishDescription.Visible = true;
			}
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				PageTitleLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("Checkin", new object[0]));
			}
			PageTitleLabel1.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("Checkin", new object[0]));
			PageDescriptionLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CheckinDesp", new object[0]));
			if (EnableMinorVersions && !fMustBreakCheckOut)
			{
				if (CheckinMajorOption != null)
				{
					CheckinMajorOption.Visible = true;
				}
				CheckinLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CheckinMinorVersion", new object[0]));
				if (File != null)
				{
					CheckinMajorVersion.Text = SPHttpUtility.NoEncode(File.MajorVersion + 1 + ".0");
					if (File.MinorVersion != 0)
					{
						CheckinMinorVersion.Text = SPHttpUtility.NoEncode(File.MajorVersion.ToString() + '.' + File.MinorVersion.ToString());
					}
					else
					{
						CheckinMinorVersion.Text = SPHttpUtility.NoEncode(File.MajorVersion + ".1");
					}
				}
				if (IsBulkOperation)
				{
					if (CheckinOverWriteOption != null)
					{
						CheckinOverWriteOption.Visible = true;
					}
					if (CheckinOverWriteUnavailableText != null)
					{
						CheckinOverWriteUnavailableText.Visible = true;
					}
					return;
				}
				if (!flag || (File != null && File.MinorVersion <= 1) || (Moderate && File != null && File.Item != null && (int)File.Item.ModerationInformation.Status == 0))
				{
					if (CheckinOverWriteOption != null)
					{
						CheckinOverWriteOption.Visible = false;
					}
					if (CheckinOverWriteUnavailableText != null)
					{
						CheckinOverWriteUnavailableText.Visible = false;
					}
					return;
				}
				if (CheckinOverWriteOption != null)
				{
					CheckinOverWriteOption.Visible = true;
				}
				if (CheckinOverWriteUnavailableText != null)
				{
					CheckinOverWriteUnavailableText.Visible = false;
				}
				if (CheckinOverWriteVersion != null && File != null)
				{
					CheckinOverWriteVersion.Text = SPHttpUtility.NoEncode(File.MajorVersion.ToString() + '.' + (File.MinorVersion - 1).ToString());
				}
			}
			else if (CheckinMajorOption != null)
			{
				CheckinMajorOption.Visible = false;
			}
		}
		else
		{
			ExecuteAction();
		}
	}

	private void ExecuteAction()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		if (IsBulkOperation)
		{
			NavigateAway();
			return;
		}
		SPCheckinType val = (SPCheckinType)0;
		bool flag = true;
		bool flag2 = false;
		bool flag3 = false;
		if (fDoPublish)
		{
			File.Publish(strCheckinDescription);
		}
		else
		{
			switch (strCheckinAction)
			{
			default:
				return;
			case "ActionCheckin":
				val = (SPCheckinType)0;
				break;
			case "ActionCheckinPublish":
				val = (SPCheckinType)1;
				break;
			case "ActionCheckinOverwrite":
				val = (SPCheckinType)2;
				break;
			case "ActionCheckinFromClient":
			case "ActionCheckinFromClientPublish":
				flag = false;
				break;
			case "ActionDiscardCheckin":
				flag = false;
				flag2 = true;
				break;
			}
			if (flag || flag2)
			{
				if (flag2)
				{
					File.UndoCheckOut();
				}
				else
				{
					if (File != null && File.Item != null && File.Item.MissingRequiredFields)
					{
						throw new SPException(SPResource.GetString("CheckInWithMissingFields", new object[0]));
					}
					File.CheckIn(strCheckinDescription, val);
				}
				if (fKeepCheckout)
				{
					File.CheckOut();
				}
			}
		}
		if ((fDoPublish || strCheckinAction == "ActionCheckinPublish" || strCheckinAction == "ActionCheckinFromClientPublish") && List != null && List.EnableMinorVersions && List.EnableModeration && ((SPBaseCollection)List.WorkflowAssociations).Count > 0)
		{
			Guid defaultContentApprovalWorkflowId = List.DefaultContentApprovalWorkflowId;
			if (defaultContentApprovalWorkflowId != Guid.Empty)
			{
				SPWorkflowAssociation val2 = List.WorkflowAssociations[defaultContentApprovalWorkflowId];
				if (val2 != null)
				{
					flag3 = true;
					if (string.IsNullOrEmpty(val2.InstantiationUrl))
					{
						SPGlobal.WorkflowManager.StartWorkflow(File.Item, val2, (string)null);
					}
					else
					{
						string text = ((PrivateWeb.ServerRelativeUrl == "/") ? "" : PrivateWeb.ServerRelativeUrl);
						string text2 = text;
						text = text2 + "/" + val2.InstantiationUrl + "?List=" + List.ID.ToString("B").ToUpper() + "&ID=" + ((SPItem)File.Item).ID.ToString().ToUpper() + "&TemplateId=" + defaultContentApprovalWorkflowId.ToString("B").ToUpper() + "&Source=" + SPHttpUtility.UrlKeyValueEncode(strSource);
						SPUtility.Redirect(text, (SPRedirectFlags)0, ((Control)(object)this).Context);
					}
				}
			}
		}
		if (!flag3 && UpdateCopies)
		{
			string text3 = ((PrivateWeb.ServerRelativeUrl == "/") ? "" : PrivateWeb.ServerRelativeUrl);
			string text4 = text3;
			text3 = text4 + "/" + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site) + "/updatecopies.aspx?SourceUrl=" + SPHttpUtility.UrlKeyValueEncode(PrivateWeb.Url + "/" + File.Url) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(strSource);
			SPUtility.Redirect(text3, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
		else
		{
			NavigateAway();
		}
	}

	private void NavigateAway()
	{
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			if (IsBulkOperation)
			{
				((Control)(object)this).Context.Response.Write(BulkCheckinScript);
			}
			else
			{
				((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
			}
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(strSource, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
	}

	protected string WriteAdminCheckoutBreakPrompt()
	{
		if (fMustBreakCheckOut && _spCheckoutUser != null)
		{
			string text = "true";
			try
			{
				return "confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("CheckinCheckoutBreakCheckoutPrompt", new object[3]
				{
					File.Name,
					((SPPrincipal)_spCheckoutUser).LoginName,
					SPUtility.FormatDate(PrivateWeb, File.CheckedOutDate, (SPDateFormat)0)
				})) + "')";
			}
			catch
			{
				return "true";
			}
		}
		return "true";
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return null;
	}
}
