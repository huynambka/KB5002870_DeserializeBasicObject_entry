using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Network;

namespace AngleSharp.Services.Scripting;

public interface IScriptEngine
{
	string Type { get; }

	Task EvaluateScriptAsync(IResponse response, ScriptOptions options, CancellationToken cancel);
}
