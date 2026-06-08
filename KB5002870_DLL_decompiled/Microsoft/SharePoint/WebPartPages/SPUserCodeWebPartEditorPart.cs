using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPUserCodeWebPartEditorPart : EditorPart, INamingContainer
{
	private SPUserCodeWebPart m_userCodeWebPart;

	internal SPUserCodeWebPartEditorPart(SPUserCodeWebPart spUserCodeWebPart)
	{
		m_userCodeWebPart = spUserCodeWebPart;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool ApplyChanges()
	{
		m_userCodeWebPart.ToolPaneApplyChanges();
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void SyncChanges()
	{
		m_userCodeWebPart.EditorPartSyncChangesCalled = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
	}

	internal SPEditorChromeEditorPartSettings[] GetUserCodeEditorPartsSettings()
	{
		return m_userCodeWebPart.EditorPartsSettings;
	}

	internal SPEditorChromeEditorPartSettings GetUserCodeCustomPropertyGrid()
	{
		return m_userCodeWebPart.CustomPropertyEditorPartsSettings;
	}
}
