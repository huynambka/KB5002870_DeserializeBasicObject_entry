using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal class WorkflowThreadInitiationData
{
	private string m_webUrl;

	private string m_listName;

	private SPUserToken m_userToken;

	private string m_macroId;

	private string m_workflowInitData;

	private bool m_trackMacro;

	private string m_sessionId;

	private string m_macroName;

	internal string ListName => m_listName;

	internal string WorkflowInitData => m_workflowInitData;

	internal string WebUrl => m_webUrl;

	internal string MacroId => m_macroId;

	internal SPUserToken UserToken => m_userToken;

	internal bool TrackMacro => m_trackMacro;

	internal string SessionId => m_sessionId;

	internal string MacroName => m_macroName;

	internal WorkflowThreadInitiationData(string webUrl, string listName, SPUserToken userToken, string macroId, string workflowInitData, bool trackMacro, string sessionId, string macroName)
	{
		m_webUrl = webUrl;
		m_listName = listName;
		m_macroId = macroId;
		m_userToken = userToken;
		m_workflowInitData = workflowInitData;
		m_trackMacro = trackMacro;
		m_sessionId = sessionId;
		m_macroName = macroName;
	}
}
