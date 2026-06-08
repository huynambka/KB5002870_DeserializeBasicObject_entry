using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SmtPostBackHandler : Control, IPostBackEventHandler
{
	private const string RefreshEventPrefix = "Refresh=";

	private const char SmtObjectIdsSeparator = ',';

	internal const string CopyEvent = "CopyEvent";

	internal const string MoveEvent = "MoveEvent";

	internal const string DeleteEvent = "DeleteEvent";

	internal const string LroSource = "LroSource";

	internal const string LroDestination = "LroDestination";

	private string treeViewId;

	public string TreeViewId
	{
		get
		{
			return treeViewId;
		}
		set
		{
			treeViewId = value;
		}
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		checked
		{
			switch (eventArgument)
			{
			case "CopyEvent":
			{
				string text3 = SPHttpUtility.HtmlDecode(Page.Request.Form["LroSource"]);
				string text4 = SPHttpUtility.HtmlDecode(Page.Request.Form["LroDestination"]);
				string[] array2 = text3.Split(',');
				for (int j = 0; j < array2.Length; j++)
				{
					array2[j] = SPHttpUtility.HtmlDecode(array2[j]);
				}
				SMTreeView sMTreeView3 = findTargetTreeView();
				string navigateWhenDoneUrl2 = string.Empty;
				if (sMTreeView3 != null)
				{
					navigateWhenDoneUrl2 = SPHttpUtility.UrlKeyValueDecode(sMTreeView3.SmtContextManager.BuildRelativeUrl(text4, smtContextExpanded: true));
				}
				SmtInvokeCommonOperations.Copy(array2, text4, navigateWhenDoneUrl2);
				break;
			}
			case "MoveEvent":
			{
				string text = SPHttpUtility.HtmlDecode(Page.Request.Form["LroSource"]);
				string text2 = SPHttpUtility.HtmlDecode(Page.Request.Form["LroDestination"]);
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split(',');
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = SPHttpUtility.HtmlDecode(array[i]);
					}
					ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(array[0]);
					SMTreeView sMTreeView2 = findTargetTreeView();
					string navigateWhenDoneUrl = string.Empty;
					if (sMTreeView2 != null)
					{
						navigateWhenDoneUrl = SPHttpUtility.UrlKeyValueDecode(sMTreeView2.SmtContextManager.BuildRelativeUrl(text2, smtContextExpanded: true));
					}
					if (objectSerializer.Type == "Area" || objectSerializer.Type == "SPWeb")
					{
						SmtInvokeCommonOperations.MoveWebs(array, text2, navigateWhenDoneUrl);
					}
					else if (objectSerializer.Type == "SPListItem" || objectSerializer.Type == "SPFile")
					{
						SmtInvokeCommonOperations.MoveItems(array, text2, navigateWhenDoneUrl);
					}
				}
				break;
			}
			case "DeleteEvent":
			{
				string smtObjectid = SPHttpUtility.HtmlDecode(Page.Request.Form["TVEcbDeleteTarget"]);
				findTargetTreeView()?.Delete(smtObjectid);
				break;
			}
			default:
				if (eventArgument.IndexOf("Refresh=", StringComparison.Ordinal) == 0)
				{
					SMTreeView sMTreeView = findTargetTreeView();
					string smtObjectId = eventArgument.Substring("Refresh=".Length);
					sMTreeView.RefreshTreeNode(smtObjectId);
				}
				break;
			}
		}
	}

	private SMTreeView findTargetTreeView()
	{
		Control control = FindControl(TreeViewId);
		if (control == null)
		{
			throw new ArgumentException(Resources.GetString("SmtPostBackHandlerCannotFindTreeView"));
		}
		if (!(control is SMTreeView result))
		{
			throw new ArgumentException(Resources.GetString("SmtPostBackHandlerFoundTypeMismatchedControl"));
		}
		return result;
	}
}
