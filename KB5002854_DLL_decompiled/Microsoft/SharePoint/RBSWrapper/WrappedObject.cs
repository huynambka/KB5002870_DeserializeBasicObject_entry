using System;
using System.Reflection;

namespace Microsoft.SharePoint.RBSWrapper;

internal abstract class WrappedObject
{
	private object m_object;

	internal object InnerObject => m_object;

	protected WrappedObject(object o)
	{
		m_object = o;
	}

	protected static bool MatchNameAndParameters(MethodBase mb, string s, params Type[] typeParams)
	{
		if (mb.Name != s)
		{
			return false;
		}
		ParameterInfo[] parameters = mb.GetParameters();
		if (parameters.Length != typeParams.Length)
		{
			return false;
		}
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].ParameterType != typeParams[i])
			{
				return false;
			}
		}
		return true;
	}
}
