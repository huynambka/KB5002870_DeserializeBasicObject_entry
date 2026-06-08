using System.Globalization;

namespace Microsoft.Office.Server.OperationScopes;

public sealed class UserOperationContext
{
	private bool m_IgnoreCache;

	public static UserOperationContext Current
	{
		get
		{
			UserOperationContext result = null;
			UserOperationContextScope current = UserOperationContextScope.Current;
			if (current != null)
			{
				result = current.Context;
			}
			return result;
		}
	}

	public bool IgnoreCache => m_IgnoreCache;

	private UserOperationContext()
	{
	}

	internal static UserOperationContext Create(bool ignoreCache)
	{
		UserOperationContext userOperationContext = new UserOperationContext();
		userOperationContext.m_IgnoreCache = ignoreCache;
		return userOperationContext;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "IgnoreCache: {0}", new object[1] { m_IgnoreCache });
	}
}
