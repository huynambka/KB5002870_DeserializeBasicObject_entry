using System.Diagnostics;

namespace System.Web.Http.ExceptionHandling;

[DebuggerDisplay("Name: {Name}, IsTopLevel: {IsTopLevel}")]
public class ExceptionContextCatchBlock
{
	private readonly string _name;

	private readonly bool _isTopLevel;

	private readonly bool _callsHandler;

	public string Name => _name;

	public bool IsTopLevel => _isTopLevel;

	public bool CallsHandler => _callsHandler;

	public ExceptionContextCatchBlock(string name, bool isTopLevel, bool callsHandler)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		_name = name;
		_isTopLevel = isTopLevel;
		_callsHandler = callsHandler;
	}

	public override string ToString()
	{
		return _name;
	}
}
