using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPRibbonCommand : IRibbonCommand
{
	private string m_Id;

	private string m_HandlerStatement;

	private string m_EnabledStatement;

	public virtual string Id => m_Id;

	public virtual string HandlerStatement
	{
		get
		{
			return m_HandlerStatement;
		}
		set
		{
			m_HandlerStatement = value;
		}
	}

	public virtual string EnabledStatement
	{
		get
		{
			return m_EnabledStatement;
		}
		set
		{
			m_EnabledStatement = value;
		}
	}

	public SPRibbonCommand(string commandId)
		: this(commandId, null, null)
	{
	}

	public SPRibbonCommand(string commandId, string handlerStatement)
		: this(commandId, handlerStatement, null)
	{
	}

	public SPRibbonCommand(string commandId, string handlerStatement, string enabledStatement)
	{
		if (commandId == null)
		{
			throw new ArgumentNullException("commandId");
		}
		m_Id = commandId;
		m_HandlerStatement = handlerStatement;
		m_EnabledStatement = enabledStatement;
	}
}
