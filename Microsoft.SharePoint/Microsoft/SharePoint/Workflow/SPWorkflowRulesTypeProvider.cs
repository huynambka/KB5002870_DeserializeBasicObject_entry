using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002525 RID: 9509
	internal class SPWorkflowRulesTypeProvider : ITypeProvider
	{
		// Token: 0x0601757C RID: 95612 RVA: 0x008EA80F File Offset: 0x008E8A0F
		internal SPWorkflowRulesTypeProvider(Type contextObjectType, SPWeb web)
		{
			this.m_authorizedTypes = SPWorkflowManager.GetAuthorizedTypes(web.Site, "System.Workflow.ComponentModel.WorkflowCompiler/authorizedRuleTypes");
			this.RebaseType(contextObjectType);
		}

		// Token: 0x0601757D RID: 95613 RVA: 0x008EA834 File Offset: 0x008E8A34
		internal void RebaseType(Type contextObjectType)
		{
			this.m_localAssembly = contextObjectType.Assembly;
			this.ValidateType(contextObjectType);
		}

		// Token: 0x0601757E RID: 95614 RVA: 0x008EA84A File Offset: 0x008E8A4A
		public Type GetType(string name)
		{
			return this.GetType(name, true);
		}

		// Token: 0x0601757F RID: 95615 RVA: 0x008EA854 File Offset: 0x008E8A54
		public Type GetType(string name, bool throwOnError)
		{
			Type type = null;
			lock (SPWorkflowRulesTypeProvider._types)
			{
				if (SPWorkflowRulesTypeProvider._types.ContainsKey(name))
				{
					type = SPWorkflowRulesTypeProvider._types[name];
				}
			}
			if (type != null)
			{
				return type;
			}
			type = Type.GetType(name, throwOnError, false);
			if (type != null)
			{
				return this.ValidateType(type);
			}
			throw new SPException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowRulesTypeAuthorizationError", new object[0]), new object[] { name }));
		}

		// Token: 0x06017580 RID: 95616 RVA: 0x008EA8F8 File Offset: 0x008E8AF8
		public Type[] GetTypes()
		{
			Type[] array2;
			lock (SPWorkflowRulesTypeProvider._types)
			{
				Type[] array = new Type[SPWorkflowRulesTypeProvider._types.Values.Count];
				SPWorkflowRulesTypeProvider._types.Values.CopyTo(array, 0);
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06017581 RID: 95617 RVA: 0x008EA95C File Offset: 0x008E8B5C
		private Type ValidateType(Type type)
		{
			string assemblyQualifiedName = type.AssemblyQualifiedName;
			bool flag = false;
			if (this.m_authorizedTypes != null)
			{
				foreach (AuthorizedType authorizedType in this.m_authorizedTypes)
				{
					if (string.Compare(type.Assembly.FullName, authorizedType.Assembly, StringComparison.OrdinalIgnoreCase) == 0 && authorizedType.RegularExpression.IsMatch(assemblyQualifiedName))
					{
						flag = string.Compare(bool.TrueString, authorizedType.Authorized, StringComparison.OrdinalIgnoreCase) == 0;
						if (!flag)
						{
							break;
						}
					}
				}
			}
			if (flag)
			{
				lock (SPWorkflowRulesTypeProvider._types)
				{
					SPWorkflowRulesTypeProvider._types[assemblyQualifiedName] = type;
				}
			}
			if (!flag)
			{
				throw new SPException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowRulesTypeAuthorizationError", new object[0]), new object[] { assemblyQualifiedName }));
			}
			return type;
		}

		// Token: 0x17006F95 RID: 28565
		// (get) Token: 0x06017582 RID: 95618 RVA: 0x008EAA68 File Offset: 0x008E8C68
		public Assembly LocalAssembly
		{
			get
			{
				return this.m_localAssembly;
			}
		}

		// Token: 0x17006F96 RID: 28566
		// (get) Token: 0x06017583 RID: 95619 RVA: 0x008EAA70 File Offset: 0x008E8C70
		public ICollection<Assembly> ReferencedAssemblies
		{
			get
			{
				return SPWorkflowRulesTypeProvider.m_referencedAssemblies;
			}
		}

		// Token: 0x17006F97 RID: 28567
		// (get) Token: 0x06017584 RID: 95620 RVA: 0x008EAA77 File Offset: 0x008E8C77
		public IDictionary<object, Exception> TypeLoadErrors
		{
			get
			{
				this.TypesChanged(this, null);
				this.TypeLoadErrorsChanged(this, null);
				return null;
			}
		}

		// Token: 0x14000083 RID: 131
		// (add) Token: 0x06017585 RID: 95621 RVA: 0x008EAA94 File Offset: 0x008E8C94
		// (remove) Token: 0x06017586 RID: 95622 RVA: 0x008EAACC File Offset: 0x008E8CCC
		public event EventHandler TypesChanged;

		// Token: 0x14000084 RID: 132
		// (add) Token: 0x06017587 RID: 95623 RVA: 0x008EAB04 File Offset: 0x008E8D04
		// (remove) Token: 0x06017588 RID: 95624 RVA: 0x008EAB3C File Offset: 0x008E8D3C
		public event EventHandler TypeLoadErrorsChanged;

		// Token: 0x0400F153 RID: 61779
		private const string AuthorizedRuleTypes = "System.Workflow.ComponentModel.WorkflowCompiler/authorizedRuleTypes";

		// Token: 0x0400F154 RID: 61780
		private static List<Assembly> m_referencedAssemblies = new List<Assembly>(0);

		// Token: 0x0400F155 RID: 61781
		private Assembly m_localAssembly;

		// Token: 0x0400F156 RID: 61782
		private static Dictionary<string, Type> _types = new Dictionary<string, Type>();

		// Token: 0x0400F157 RID: 61783
		private List<AuthorizedType> m_authorizedTypes;
	}
}
