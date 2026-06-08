using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x0200252A RID: 9514
	public static class TypeAuthorizer
	{
		// Token: 0x17006FAF RID: 28591
		// (get) Token: 0x060175BE RID: 95678 RVA: 0x008EB510 File Offset: 0x008E9710
		public static IList<AuthorizedType> AuthorizedTypes
		{
			get
			{
				if (TypeAuthorizer.authorizedTypes == null)
				{
					lock (TypeAuthorizer.lockObj)
					{
						if (TypeAuthorizer.authorizedTypes == null)
						{
							IDictionary<string, IList<AuthorizedType>> dictionary = ConfigurationManager.GetSection("System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes") as IDictionary<string, IList<AuthorizedType>>;
							IList<AuthorizedType> list;
							if (dictionary.TryGetValue("v4.0", out list))
							{
								TypeAuthorizer.authorizedTypes = new ReadOnlyCollection<AuthorizedType>(list);
							}
						}
					}
				}
				return TypeAuthorizer.authorizedTypes;
			}
		}

		// Token: 0x060175BF RID: 95679 RVA: 0x008EB588 File Offset: 0x008E9788
		public static bool IsTypeAuthorized(Type typeToAuthorize)
		{
			if (typeToAuthorize == null)
			{
				throw new ArgumentNullException("typeToAuthorize");
			}
			bool flag = false;
			if (TypeAuthorizer.AuthorizedTypes != null)
			{
				foreach (AuthorizedType authorizedType in TypeAuthorizer.AuthorizedTypes)
				{
					if (authorizedType.RegularExpression.IsMatch(typeToAuthorize.AssemblyQualifiedName))
					{
						flag = string.Equals(bool.TrueString, authorizedType.Authorized, StringComparison.OrdinalIgnoreCase);
						if (!flag)
						{
							break;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0400F16C RID: 61804
		private const string versionString = "v4.0";

		// Token: 0x0400F16D RID: 61805
		private static IList<AuthorizedType> authorizedTypes = null;

		// Token: 0x0400F16E RID: 61806
		private static readonly object lockObj = new object();
	}
}
