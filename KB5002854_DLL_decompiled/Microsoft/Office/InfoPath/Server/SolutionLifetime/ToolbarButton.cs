using System;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class ToolbarButton : IBinarySerializable, IComparable<ToolbarButton>
{
	internal interface IRequiresPermission
	{
		SPBasePermissions Permissions { get; }

		PermissionContext PermissionContext { get; }

		bool RequiresListItem { get; }
	}

	internal interface IRibbonEnabled
	{
		RibbonDefinition.CommandIndex RibbonCommand { get; }

		string RibbonControlId { get; }

		string RibbonGroupId { get; }
	}

	protected Toolbar _toolbar;

	private string _caption;

	private string _accessKey;

	internal abstract ToolbarButtonAction Action { get; }

	internal string DefaultCaption => InfoPathResourceManager.GetString(DefaultCaptionId);

	protected abstract InfoPathResourceManager.Ids DefaultCaptionId { get; }

	protected virtual SQMDP SqmId => (SQMDP)0;

	internal string Caption
	{
		get
		{
			if (string.IsNullOrEmpty(_caption))
			{
				return DefaultCaption;
			}
			return _caption;
		}
	}

	internal string AccessKey
	{
		get
		{
			if (_caption != null)
			{
				return _accessKey;
			}
			return null;
		}
	}

	internal ToolbarButton(Toolbar toolbar, string caption, string accessKey)
	{
		_toolbar = toolbar;
		_caption = caption;
		_accessKey = accessKey;
	}

	internal virtual bool CanRender(Document document, XmlFormView xmlFormView)
	{
		if (this is IRequiresPermission rightsSensitiveObject)
		{
			return HasPermissions(document, rightsSensitiveObject);
		}
		return true;
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write((int)Action);
		writer.WriteStringOrNull(_caption);
		writer.WriteStringOrNull(_accessKey);
	}

	internal static ToolbarButton Deserialize(Toolbar toolbar, EnhancedBinaryReader reader)
	{
		ToolbarButtonAction action = (ToolbarButtonAction)reader.ReadUInt32();
		string caption = reader.ReadStringOrNull();
		string accessKey = reader.ReadStringOrNull();
		return Create(action, toolbar, caption, accessKey);
	}

	protected static bool IsListItemSolution(Document document)
	{
		return document.Solution.Information.IsListItemForm;
	}

	internal static bool IsListItemDisplayModeWebPart(Document document)
	{
		if (IsListItemSolution(document) && document.Solution.Information.IsListItemForm)
		{
			return document.HostInformation.ReadOnlyRendering;
		}
		return false;
	}

	internal virtual string Render(Document document, string formID, string verticalPosition, int order, string tabIndexAttribute, string accessKeyAttribute)
	{
		return string.Format(CultureInfo.InvariantCulture, "<span class=\"ToolbarButton\"><a style='display:inline-block;' id='{7}__toolbar_{2}_button{3}' {5} {6} buttonaction='{4}' onkeydown='KeyboardService.OnKeyDown(\"{7}\", event);' onfocus=\"Toolbar.OnFocus('{7}', this);\" onblur=\"Toolbar.OnBlur('{7}', this);\" class=\"ToolbarButtonAnchor\" href=\"#\" onclick=\"return Toolbar.ExecuteAction('{7}', '{1}', event);\"\">{0}</a></span>", GetCaptionHtml(Caption, AccessKey), Toolbar.ToolbarButtonActionNames[(int)Action], verticalPosition, order, Toolbar.ToolbarButtonActionNames[(int)Action], tabIndexAttribute, accessKeyAttribute, formID);
	}

	internal static ToolbarButton Parse(Toolbar toolbar, XPathNavigator toolbarButtonNode, XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager)
	{
		string accessKey = null;
		string attribute = toolbarButtonNode.GetAttribute("action", string.Empty);
		string text = toolbarButtonNode.GetAttribute("caption", string.Empty);
		if (!Toolbar.ToolbarButtonNameLookup.TryGetValue(attribute, out var value))
		{
			return null;
		}
		if ((text == null || text.Length == 0) && value == ToolbarButtonAction.submit)
		{
			XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode("xsf:submit", solutionNamespaceManager);
			if (xPathNavigator != null)
			{
				text = xPathNavigator.GetAttribute("caption", string.Empty);
			}
		}
		if (text != null && text.Length > 0)
		{
			text = GetAccessKeyAndFixupCaption(text, out accessKey);
			if (text.Length > 96)
			{
				text = text.Substring(0, 96);
			}
		}
		ToolbarButton toolbarButton = Create(value, toolbar, text, accessKey);
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCHROMENUMTOTALBUTTONS);
		if (toolbarButton.SqmId != 0)
		{
			InfoPathSqm.IncrementOne(toolbarButton.SqmId);
		}
		return toolbarButton;
	}

	internal static ToolbarButton Create(ToolbarButtonAction action, Toolbar toolbar)
	{
		return Create(action, toolbar, null, null);
	}

	private static ToolbarButton Create(ToolbarButtonAction action, Toolbar toolbar, string caption, string accessKey)
	{
		ToolbarButton result = null;
		switch (action)
		{
		case ToolbarButtonAction.submit:
			result = new ToolbarSubmitButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.save:
			result = new ToolbarSaveButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.saveAs:
			result = new ToolbarSaveAsButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.view:
			result = new ToolbarViewsButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.close:
			result = new ToolbarCloseButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.listDisplayCloseItem:
			result = new ToolbarCloseDisplayListItemButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.print:
			result = new ToolbarPrintButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.refresh:
			result = new ToolbarRefreshButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.alertMe:
			result = new ToolbarAlertMeButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.deleteItem:
			result = new ToolbarDeleteItemButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.listDisplayDeleteItem:
			result = new ToolbarListDisplayDeleteItemButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.editItem:
			result = new ToolbarEditItemButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.newItem:
			result = new ToolbarNewItemButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.closeListItem:
			result = new ToolbarCloseListItemButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.submitListItem:
			result = new ToolbarSubmitListItemButton(toolbar, caption, accessKey);
			break;
		case ToolbarButtonAction.listItemViews:
			result = new ToolbarListItemViewsButton(toolbar, caption, accessKey);
			break;
		}
		return result;
	}

	private static bool HasPermissions(Document document, IRequiresPermission rightsSensitiveObject)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		IListItemDataProvider listItemDataProvider = document.Solution.DataAdapters.MainQueryAdapter as IListItemDataProvider;
		SPContext currentListItemContext = listItemDataProvider.GetCurrentListItemContext(document);
		if (rightsSensitiveObject.RequiresListItem && (currentListItemContext == null || currentListItemContext.ItemId == 0))
		{
			return false;
		}
		return RightsSensitiveVisibilityHelper.UserHasRights(rightsSensitiveObject.PermissionContext, rightsSensitiveObject.Permissions, (PermissionMode)0, currentListItemContext, (currentListItemContext != null) ? currentListItemContext.Web : null, (currentListItemContext != null) ? currentListItemContext.List : null);
	}

	protected static bool IsCurrentItemVersion(Document document)
	{
		SPContext val = null;
		if (document.Solution.DataAdapters.MainQueryAdapter is IListItemDataProvider listItemDataProvider)
		{
			val = listItemDataProvider.GetCurrentListItemContext(document);
		}
		if (val != null)
		{
			if (val.ListItemVersion != null)
			{
				return val.ListItemVersion.IsCurrentVersion;
			}
			return true;
		}
		return false;
	}

	private static string GetAccessKeyAndFixupCaption(string caption, out string accessKey)
	{
		accessKey = null;
		if (caption == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		for (int i = 0; i < caption.Length; i++)
		{
			char c = caption[i];
			if (c != '&' || flag)
			{
				stringBuilder.Append(c);
				if (flag && c != '&' && accessKey == null)
				{
					accessKey = c.ToString();
				}
				flag = false;
			}
			else
			{
				flag = true;
			}
		}
		return stringBuilder.ToString();
	}

	protected static string GetCaptionHtml(string caption, string accessKey)
	{
		if (accessKey == null)
		{
			return SPHttpUtility.HtmlEncode(caption);
		}
		int num = caption.IndexOf(accessKey, StringComparison.Ordinal);
		if (num != -1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPHttpUtility.HtmlEncode(caption.Substring(0, num)));
			stringBuilder.Append("<span style='text-decoration:underline'>");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(accessKey));
			stringBuilder.Append("</span>");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(caption.Substring(num + 1, caption.Length - (num + 1))));
			return stringBuilder.ToString();
		}
		return SPHttpUtility.HtmlEncode(caption);
	}

	public int CompareTo(ToolbarButton button)
	{
		if (Action == button.Action)
		{
			return 0;
		}
		if (Action < button.Action)
		{
			return -1;
		}
		return 1;
	}
}
