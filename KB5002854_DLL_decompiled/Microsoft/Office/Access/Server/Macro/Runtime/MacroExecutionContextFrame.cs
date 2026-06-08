using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

[Serializable]
public class MacroExecutionContextFrame
{
	private Dictionary<string, object> m_locals;

	private NextInstructionBehavior m_nextAction;

	private Exception m_exception;

	private Dictionary<string, object> m_parameters;

	private Dictionary<string, object> m_returnVarsBlock;

	private Dictionary<string, object> m_returnVarsReceived;

	private OnErrorBehavior m_onerrorBehavior;

	private string m_onerrorGoToMacro;

	internal Exception Exception
	{
		get
		{
			return m_exception;
		}
		set
		{
			m_exception = value;
		}
	}

	internal Dictionary<string, object> Locals => m_locals;

	internal Dictionary<string, object> Parameters => m_parameters;

	internal Dictionary<string, object> ReturnVarsBlock
	{
		get
		{
			return m_returnVarsBlock;
		}
		set
		{
			m_returnVarsBlock = value;
		}
	}

	internal Dictionary<string, object> ReturnVarsReceived
	{
		get
		{
			return m_returnVarsReceived;
		}
		set
		{
			m_returnVarsReceived = value;
		}
	}

	internal OnErrorBehavior OnErrorBehavior
	{
		get
		{
			return m_onerrorBehavior;
		}
		set
		{
			m_onerrorBehavior = value;
		}
	}

	internal string OnErrorGoToMacro
	{
		get
		{
			return m_onerrorGoToMacro;
		}
		set
		{
			m_onerrorGoToMacro = value;
		}
	}

	internal NextInstructionBehavior NextInstructionBehavior
	{
		get
		{
			return m_nextAction;
		}
		set
		{
			m_nextAction = value;
		}
	}

	internal MacroExecutionContextFrame(IEqualityComparer<string> comparer)
	{
		m_locals = new Dictionary<string, object>(comparer);
		m_returnVarsBlock = new Dictionary<string, object>(comparer);
		m_returnVarsReceived = new Dictionary<string, object>(comparer);
		m_nextAction = NextInstructionBehavior.NextStatement;
		m_onerrorBehavior = OnErrorBehavior.OnErrorFail;
		m_locals["LastCreateRecordIdentity"] = null;
	}

	internal MacroExecutionContextFrame(Dictionary<string, object> parameters, IEqualityComparer<string> comparer)
		: this(comparer)
	{
		m_parameters = parameters;
	}

	internal MacroExecutionContextFrame(StringComparer comparer, OnErrorBehavior onerrorBehavior, string onerrorGoToMacro)
		: this(comparer)
	{
		m_onerrorBehavior = onerrorBehavior;
		m_onerrorGoToMacro = onerrorGoToMacro;
	}
}
