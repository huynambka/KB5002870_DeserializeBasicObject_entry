using System;

namespace Microsoft.Office.Access.Services.Design.DataMacros;

[Serializable]
internal class MacroCompilationException : MacroException
{
	private string m_macroEventOrName;

	internal string MacroEventOrName => m_macroEventOrName;

	internal MacroCompilationException(AccessServerMessageId messageId)
		: base(messageId)
	{
	}

	internal MacroCompilationException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}

	internal MacroCompilationException(AccessServerMessageId messageId, Exception ex, params object[] args)
		: base(messageId, ex, args)
	{
	}

	internal MacroCompilationException(string macroEventOrName, AccessServerMessage message)
		: base(message, null)
	{
		m_macroEventOrName = macroEventOrName;
	}

	internal MacroCompilationException(string macroEventOrName, AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
		m_macroEventOrName = macroEventOrName;
	}

	internal MacroCompilationException(string macroEventOrName, AccessServerMessageId messageId, Exception ex, params object[] args)
		: base(messageId, ex, args)
	{
		m_macroEventOrName = macroEventOrName;
	}
}
