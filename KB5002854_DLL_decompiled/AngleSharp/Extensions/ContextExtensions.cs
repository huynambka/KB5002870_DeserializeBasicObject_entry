using System.Diagnostics;
using AngleSharp.Services;

namespace AngleSharp.Extensions;

[DebuggerStepThrough]
internal static class ContextExtensions
{
	public static TService CreateService<TService>(this IBrowsingContext context)
	{
		return context.Configuration.GetFactory<IServiceFactory>().Create<TService>(context);
	}
}
