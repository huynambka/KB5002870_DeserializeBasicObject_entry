using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Owin;

namespace Microsoft.Owin.Builder;

public static class AppBuilderExtensions
{
	public static Func<IDictionary<string, object>, Task> Build(this IAppBuilder builder)
	{
		return builder.Build<Func<IDictionary<string, object>, Task>>();
	}

	public static TApp Build<TApp>(this IAppBuilder builder)
	{
		if (builder == null)
		{
			throw new ArgumentNullException("builder");
		}
		return (TApp)builder.Build(typeof(TApp));
	}

	public static void AddSignatureConversion(this IAppBuilder builder, Delegate conversion)
	{
		if (builder == null)
		{
			throw new ArgumentNullException("builder");
		}
		if (builder.Properties.TryGetValue("builder.AddSignatureConversion", out var value) && value is Action<Delegate> action)
		{
			action(conversion);
			return;
		}
		throw new MissingMethodException(((object)builder).GetType().FullName, "AddSignatureConversion");
	}

	public static void AddSignatureConversion<T1, T2>(this IAppBuilder builder, Func<T1, T2> conversion)
	{
		builder.AddSignatureConversion((Delegate)conversion);
	}
}
