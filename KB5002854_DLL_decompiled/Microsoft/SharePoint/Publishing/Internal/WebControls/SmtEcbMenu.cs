using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal abstract class SmtEcbMenu : TreeViewEcbMenu
{
	internal const string SourceParam = "SourceParam";

	private const string CancelSourceParam = "CancelSourceParam";

	private const string SourceParamParent = "SourceParamParent";

	private const string NewWindowUrl = "NewWindowUrl";

	private const string SmtLroPostBackScriptKey = "SmtLroPostBackScriptKey";

	private const string SmtObjectDeleteScript = "SmtObjectDeleteScript";

	private const string SmtLroPostBackScriptBlock = "function SmtLroCopyPostBack()\r\n{{\r\n\t {0:S}; \r\n}}\r\n\r\nfunction SmtLroMovePostBack()\r\n{{\r\n\t {1:S}; \r\n}}\r\n\r\n";

	protected const string DocumentOperations = "OLItemCheckIn,OLItemCheckOut,OLItemUndoCheckOut,OLItemApprove,OLItemPublish,OLItemUnPublish,OLItemSubmitApproval,OLItemDeny";

	protected const string DocumentOperationsOnCheckedInFiles = "OLItemCheckOut";

	protected const string DocumentOperationsOnCheckedOutFiles = "OLItemCheckIn,OLItemUndoCheckOut";

	protected const string DocumentSubmitApprovalOperations = "OLItemSubmitApproval";

	protected const string DocumentApproveOperation = "OLItemApprove";

	protected const string DocumentDenyOperation = "OLItemDeny";

	protected const string DocumentPublishOperation = "OLItemPublish";

	protected const string DocumentUnPublishOperation = "OLItemUnPublish";

	protected const string DocumentModeratedOperations = "OLItemSubmitApproval,OLItemApprove,OLItemDeny";

	protected const string DisabledFolderOperations = "OLFolderCheckIn,OLFolderCheckOut,OLFolderUndoCheckOut,OLFolderPublish,OLFolderUnPublish,OLFolderSubmitApproval";

	protected const string FolderOperations = "OLFolderCheckIn,OLFolderCheckOut,OLFolderUndoCheckOut,OLFolderPublish,OLFolderUnPublish,OLFolderSubmitApproval,OLFolderApprove,OLFolderDeny,OLFolderManagePerms,OLFolderVersionHistory";

	protected const string FolderSubmitApprovalOperations = "OLFolderSubmitApproval";

	protected const string FolderApproveOperation = "OLFolderApprove";

	protected const string FolderDenyOperation = "OLFolderDeny";

	protected const string FolderPublishOperation = "OLFolderPublish";

	protected const string FolderUnPublishOperation = "OLFolderUnPublish";

	protected const string FolderModeratedOperations = "OLFolderSubmitApproval,OLFolderApprove,OLFolderDeny";

	protected const string HideItemDelim = ",";

	protected const string OpenWindowScriptFormat = "javascript:window.open('{0}');";

	protected ISmtPageControl smtPageControl;

	protected ObjectSerializer treeViewObjectParent;

	protected string sourceParam;

	protected string sourceAbsoluteParam;

	protected string cancelsourceparam;

	protected ICacheManager menuCM;

	protected ICacheManager MenuCacheManager
	{
		get
		{
			if (menuCM == null)
			{
				menuCM = CacheManagerFactory.GetManagerForContextSite();
			}
			return menuCM;
		}
	}

	protected SmtEcbMenu(Control ownerControl, ISmtPageControl smtPageControl, ObjectSerializer treeViewObject, ObjectSerializer treeViewObjectParent)
		: base(ownerControl, treeViewObject)
	{
		this.treeViewObjectParent = treeViewObjectParent;
		this.smtPageControl = smtPageControl;
	}

	protected SmtEcbMenu(Control namingContainer, ISmtPageControl smtPageControl, ObjectSerializer treeViewObject)
		: base(namingContainer, treeViewObject)
	{
		this.smtPageControl = smtPageControl;
	}

	protected override void setupTypeSpecificMenu()
	{
		SmtContextManager smtContextManager = smtPageControl.GetSmtContextManager();
		((WebControl)(object)this).ToolTip = SmtUrlGenerator.GetNavLink(treeViewObject);
		if ("OLItemCheckIn,OLItemCheckOut,OLItemUndoCheckOut,OLItemApprove,OLItemPublish,OLItemUnPublish,OLItemSubmitApproval,OLItemDeny".Length <= 0 && "OLItemCheckOut".Length <= 0 && "OLItemDeny".Length <= 0 && "OLItemApprove".Length <= 0 && "OLItemSubmitApproval,OLItemApprove,OLItemDeny".Length <= 0 && "OLItemSubmitApproval".Length <= 0 && "OLItemCheckIn,OLItemUndoCheckOut".Length <= 0 && "OLFolderApprove".Length <= 0 && "OLFolderDeny".Length <= 0 && "OLFolderSubmitApproval,OLFolderApprove,OLFolderDeny".Length <= 0 && "OLFolderPublish".Length <= 0 && "OLFolderPublish".Length <= 0 && "OLFolderSubmitApproval".Length <= 0)
		{
			_ = "OLFolderUnPublish".Length;
			_ = 0;
		}
		if (treeViewObject.ListItem != null)
		{
			sourceParam = smtContextManager.BuildSourceQuery(treeViewObjectParent.Id, smtContextExpanded: true);
			sourceAbsoluteParam = smtContextManager.BuildSourceQuery(treeViewObjectParent.Id, smtContextExpanded: true, useRelativeUrl: false);
			cancelsourceparam = smtContextManager.BuildCancelSourceQuery(treeViewObjectParent.Id, smtContextExpanded: true);
		}
		else
		{
			sourceParam = smtContextManager.BuildSourceQuery(treeViewObject.Id, smtContextExpanded: true);
			sourceAbsoluteParam = smtContextManager.BuildSourceQuery(treeViewObject.Id, smtContextExpanded: true, useRelativeUrl: false);
			cancelsourceparam = smtContextManager.BuildCancelSourceQuery(treeViewObject.Id, smtContextExpanded: true);
		}
		string value = (string.IsNullOrEmpty(treeViewObjectParent.Id) ? sourceParam : smtContextManager.BuildSourceQuery(treeViewObjectParent.Id, smtContextExpanded: true));
		string value2 = ((treeViewObject.Type == "Area" || treeViewObject.Type == "SPWeb") ? smtPageControl.GetDeleteWebScript(treeViewObject.Id) : smtPageControl.GetDeleteScript(treeViewObject.Id));
		((Menu)this).TokenNamesAndValues.Add("SourceParam", sourceParam);
		((Menu)this).TokenNamesAndValues.Add("CancelSourceParam", cancelsourceparam);
		((Menu)this).TokenNamesAndValues.Add("SourceParamParent", value);
		((Menu)this).TokenNamesAndValues.Add("NewWindowUrl", string.Format(CultureInfo.InvariantCulture, "javascript:window.open('{0}');", new object[1] { ((WebControl)(object)this).ToolTip }));
		((Menu)this).TokenNamesAndValues.Add("SmtObjectDeleteScript", value2);
	}

	internal static void SetupLroMenuItem(Control control)
	{
		if (control is ISmtPageControl smtPageControl)
		{
			Control postBackHandler = smtPageControl.GetPostBackHandler();
			if (postBackHandler != null)
			{
				string postBackEventReference = control.Page.ClientScript.GetPostBackEventReference(postBackHandler, "CopyEvent");
				string postBackEventReference2 = control.Page.ClientScript.GetPostBackEventReference(postBackHandler, "MoveEvent");
				string text = string.Format(CultureInfo.InvariantCulture, "function SmtLroCopyPostBack()\r\n{{\r\n\t {0:S}; \r\n}}\r\n\r\nfunction SmtLroMovePostBack()\r\n{{\r\n\t {1:S}; \r\n}}\r\n\r\n", new object[2] { postBackEventReference, postBackEventReference2 });
				SPPageContentManager.RegisterClientScriptBlock(control.Page, typeof(TreeViewEcbMenu), "SmtLroPostBackScriptKey", text);
				SPPageContentManager.RegisterHiddenField(control.Page, "LroSource", "");
				SPPageContentManager.RegisterHiddenField(control.Page, "LroDestination", "");
			}
		}
	}

	internal static string TrimEcbMenuDocumentOperations(SPFile file)
	{
		//IL_02ff: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected I4, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			if (file == null || file.Item == null || !((SPSecurableObject)file.Item).DoesUserHavePermissions((SPBasePermissions)4) || CommonUtilities.IsLocked(file.Item))
			{
				stringBuilder.Append("OLItemCheckIn,OLItemCheckOut,OLItemUndoCheckOut,OLItemApprove,OLItemPublish,OLItemUnPublish,OLItemSubmitApproval,OLItemDeny,");
			}
			else
			{
				SPListItem item = file.Item;
				if ((int)file.CheckOutType != 2)
				{
					stringBuilder.Append("OLItemCheckOut,");
					if (item.ParentList.EnableModeration)
					{
						stringBuilder.Append("OLItemSubmitApproval,OLItemApprove,OLItemDeny,");
						stringBuilder.Append("OLItemUnPublish,");
					}
					else
					{
						stringBuilder.Append("OLItemSubmitApproval,OLItemApprove,OLItemDeny,");
						if (item.ParentList.EnableMinorVersions)
						{
							if (item.File.MinorVersion != 0)
							{
								stringBuilder.Append("OLItemUnPublish");
							}
							else
							{
								stringBuilder.Append("OLItemPublish,");
								stringBuilder.Append("OLItemUnPublish");
							}
						}
						else if (item.ParentList.EnableVersioning)
						{
							stringBuilder.Append("OLItemPublish,");
							stringBuilder.Append("OLItemUnPublish");
						}
						else
						{
							stringBuilder.Append("OLItemUnPublish,");
							stringBuilder.Append("OLItemPublish");
						}
					}
				}
				else
				{
					stringBuilder.Append("OLItemCheckIn,OLItemUndoCheckOut,");
					if (item.ParentList.EnableModeration)
					{
						if (item.ModerationInformation != null)
						{
							SPModerationStatusType status = item.ModerationInformation.Status;
							switch ((int)status)
							{
							case 2:
								if (!((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)16))
								{
									stringBuilder.Append("OLItemApprove,");
								}
								stringBuilder.Append("OLItemSubmitApproval,");
								stringBuilder.Append("OLItemUnPublish,");
								stringBuilder.Append("OLItemPublish,");
								break;
							case 0:
								stringBuilder.Append("OLItemApprove,");
								stringBuilder.Append("OLItemSubmitApproval,");
								stringBuilder.Append("OLItemDeny,");
								stringBuilder.Append("OLItemPublish,");
								break;
							case 1:
								stringBuilder.Append("OLItemApprove,");
								stringBuilder.Append("OLItemSubmitApproval,");
								stringBuilder.Append("OLItemDeny,");
								stringBuilder.Append("OLItemUnPublish,");
								stringBuilder.Append("OLItemPublish,");
								break;
							case 3:
								stringBuilder.Append("OLItemApprove,");
								stringBuilder.Append("OLItemDeny,");
								stringBuilder.Append("OLItemUnPublish,");
								break;
							case 4:
								stringBuilder.Append("OLItemApprove,");
								stringBuilder.Append("OLItemSubmitApproval,");
								stringBuilder.Append("OLItemDeny,");
								stringBuilder.Append("OLItemPublish,");
								break;
							}
						}
					}
					else
					{
						stringBuilder.Append("OLItemSubmitApproval,OLItemApprove,OLItemDeny,");
						if (item.ParentList.EnableMinorVersions)
						{
							if (item.File.MinorVersion != 0)
							{
								stringBuilder.Append("OLItemUnPublish");
							}
							else
							{
								stringBuilder.Append("OLItemPublish");
							}
						}
						else if (item.ParentList.EnableVersioning)
						{
							stringBuilder.Append("OLItemUnPublish");
						}
						else
						{
							stringBuilder.Append("OLItemUnPublish,");
							stringBuilder.Append("OLItemPublish");
						}
					}
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			object[] data = new object[2]
			{
				file.Url,
				((Exception)(object)ex2).Message
			};
			ULS.SendTraceTag(947467113u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtEcbMenu.TrimEcbMenuDocumentOperations - Trimming doc operations for '{0}' encountered exception:\n'{1}'", data);
			return "OLItemCheckIn,OLItemCheckOut,OLItemUndoCheckOut,OLItemApprove,OLItemPublish,OLItemUnPublish,OLItemSubmitApproval,OLItemDeny,";
		}
		return stringBuilder.ToString();
	}
}
