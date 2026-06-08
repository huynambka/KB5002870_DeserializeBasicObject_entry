using System;
using System.Reflection;

namespace Microsoft.SharePoint.RBSWrapper
{
	// Token: 0x02003546 RID: 13638
	internal abstract class WrappedObject
	{
		// Token: 0x0601FBF6 RID: 130038 RVA: 0x00AFF546 File Offset: 0x00AFD746
		protected WrappedObject(object o)
		{
			this.m_object = o;
		}

		// Token: 0x1700A328 RID: 41768
		// (get) Token: 0x0601FBF7 RID: 130039 RVA: 0x00AFF555 File Offset: 0x00AFD755
		internal object InnerObject
		{
			get
			{
				return this.m_object;
			}
		}

		// Token: 0x0601FBF8 RID: 130040 RVA: 0x00AFF560 File Offset: 0x00AFD760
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

		// Token: 0x04019F16 RID: 106262
		private object m_object;
	}
}
