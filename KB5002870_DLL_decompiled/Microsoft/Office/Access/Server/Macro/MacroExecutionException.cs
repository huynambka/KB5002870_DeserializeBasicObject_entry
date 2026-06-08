using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Microsoft.Office.Access.Server.Macro;

[Serializable]
internal class MacroExecutionException : MacroException
{
	private const string ArgumentsSeparator = ", ";

	private int m_errorNumber;

	private string m_errorActionArguments;

	private string m_actionName;

	internal int ErrorNumber => m_errorNumber;

	internal string ActionName
	{
		get
		{
			return m_actionName;
		}
		set
		{
			m_actionName = value;
		}
	}

	internal string ActionArguments
	{
		get
		{
			return m_errorActionArguments;
		}
		set
		{
			m_errorActionArguments = value;
		}
	}

	protected MacroExecutionException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	protected MacroExecutionException(int errorNumber, AccessServerMessageId messageId)
		: base(messageId)
	{
		m_errorNumber = errorNumber;
	}

	protected MacroExecutionException(int errorNumber, AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
		m_errorNumber = errorNumber;
	}

	internal static MacroExecutionException CreateMacroExecutionException(int errorNumber, AccessServerMessageId messageId, params object[] args)
	{
		return new MacroExecutionException(errorNumber, messageId, args);
	}

	internal static MacroExecutionException CreateMacroExecutionException(Exception originalException, StringManager.StringId actionNameStringId, List<string> actionArguments, int defaultErrorNumber, AccessServerMessageId defaultMessageId, params object[] defaultArguments)
	{
		return CreateMacroExecutionException(originalException, StringManager.GetString(actionNameStringId), actionArguments, defaultErrorNumber, defaultMessageId, defaultArguments);
	}

	internal static MacroExecutionException CreateMacroExecutionException(Exception originalException, string actionName, List<string> actionArguments, int defaultErrorNumber, AccessServerMessageId defaultMessageId, params object[] defaultArguments)
	{
		MacroExecutionException ex = originalException as MacroExecutionException;
		if (ex == null)
		{
			ex = ((!(originalException is AccessServerMessageIdException ex2)) ? new MacroExecutionException(defaultErrorNumber, defaultMessageId, defaultArguments) : new MacroExecutionException(defaultErrorNumber, AccessServerMessageId.DataException_DataOperationFailed, ex2.Message));
		}
		ex.ActionName = actionName;
		if (actionArguments != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < actionArguments.Count; i++)
			{
				stringBuilder.Append(actionArguments[i]);
				if (i < actionArguments.Count - 1)
				{
					stringBuilder.Append(", ");
				}
			}
			ex.ActionArguments = stringBuilder.ToString();
		}
		return ex;
	}
}
