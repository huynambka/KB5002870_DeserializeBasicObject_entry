using System;
using System.Collections.Generic;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal static class SPClaimsIdentityContext
{
	internal delegate void CodeToRun();

	private static Stack<IClaimsIdentity> ContextStack
	{
		get
		{
			Stack<IClaimsIdentity> stack = SPThreadContext.Get<Stack<IClaimsIdentity>>();
			if (stack == null)
			{
				throw new InvalidOperationException("SPThreadContext.Get returned a null Stack<IClaimsIdentity>.");
			}
			return stack;
		}
	}

	internal static IClaimsIdentity ClaimsIdentity
	{
		get
		{
			IClaimsIdentity result = null;
			if (ContextStack.Count > 0)
			{
				result = ContextStack.Peek();
			}
			return result;
		}
	}

	internal static void RunWithClaimsIdentityContext(IClaimsIdentity identity, CodeToRun code)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		if (code == null)
		{
			throw new ArgumentNullException("code");
		}
		try
		{
			ContextStack.Push(identity);
			code();
		}
		finally
		{
			ContextStack.Pop();
		}
	}
}
