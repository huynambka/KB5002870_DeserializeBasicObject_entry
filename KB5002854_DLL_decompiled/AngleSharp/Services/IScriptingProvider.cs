using AngleSharp.Services.Scripting;

namespace AngleSharp.Services;

public interface IScriptingProvider
{
	IScriptEngine GetEngine(string mimeType);
}
