using System;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B35 RID: 6965
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPClaimProviderDefinition : SPAutoSerializingObject
	{
		// Token: 0x060114DE RID: 70878 RVA: 0x006BB22E File Offset: 0x006B942E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPClaimProviderDefinition()
		{
			this.m_IsVisible = true;
		}

		// Token: 0x060114DF RID: 70879 RVA: 0x006BB240 File Offset: 0x006B9440
		public SPClaimProviderDefinition(string displayName, string description, string assemblyName, string typeName)
		{
			if (displayName == null)
			{
				throw new ArgumentNullException("displayName");
			}
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "displayName");
			}
			if (description == null)
			{
				throw new ArgumentNullException("description");
			}
			if (string.IsNullOrEmpty(description))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "description");
			}
			this.CheckAssemblyAndTypeName(assemblyName, typeName);
			this.m_DisplayName = displayName;
			this.m_Description = description;
			this.m_IsVisible = true;
			this.m_AssemblyName = assemblyName;
			this.m_TypeName = typeName;
		}

		// Token: 0x060114E0 RID: 70880 RVA: 0x006BB2E4 File Offset: 0x006B94E4
		public SPClaimProviderDefinition(SPClaimProviderDefinitionArguments arguments)
		{
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			this.CheckAssemblyAndTypeName(arguments.AssemblyName, arguments.TypeName);
			this.m_DisplayName = arguments.DisplayName;
			this.m_Description = arguments.Description;
			this.m_IsVisible = true;
			this.m_AssemblyName = arguments.AssemblyName;
			this.m_TypeName = arguments.TypeName;
		}

		// Token: 0x060114E1 RID: 70881 RVA: 0x006BB350 File Offset: 0x006B9550
		protected internal virtual void CheckTypeForClaimProviderInheritance(Type type)
		{
			if (!type.IsSubclassOf(typeof(SPClaimProvider)))
			{
				ULS.SendTraceTag(22595611U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Item is not subsclass of SPClaimProvider. Type: '{0}'.", new object[] { type.ToString() });
				throw new SPClaimProviderException(SPResource.GetString("ClaimProviderExceptionNotAClaimProvider", new object[0]));
			}
			ConstructorInfo constructor = type.GetConstructor(new Type[] { typeof(string) });
			if (constructor == null)
			{
				ULS.SendTraceTag(22595612U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No construction with single string parameter. Type: '{0}'.", new object[] { type.ToString() });
				throw new MissingMethodException(SPResource.GetString("ClaimProviderExceptionNoValidContructor", new object[] { type.ToString() }));
			}
		}

		// Token: 0x060114E2 RID: 70882 RVA: 0x006BB41C File Offset: 0x006B961C
		private static Type GetClaimProviderTypeFromCurrentAssembly(string assemblyName, string typeName)
		{
			Type type = null;
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			AssemblyName assemblyName2 = new AssemblyName(assemblyName);
			if (string.Equals(executingAssembly.FullName, assemblyName2.FullName, StringComparison.Ordinal))
			{
				type = executingAssembly.GetType(typeName, true, true);
			}
			return type;
		}

		// Token: 0x060114E3 RID: 70883 RVA: 0x006BB458 File Offset: 0x006B9658
		private static Type GetClaimProviderType(string assemblyName, string typeName)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22595613U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "assemblyName", assemblyName);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22595614U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "typeName", typeName);
			Type type = null;
			try
			{
				Assembly assembly = Assembly.Load(assemblyName);
				type = assembly.GetType(typeName, true, true);
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(1647458352U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error loading the claim provider assembly '{0}' with type '{1}'.", new object[] { assemblyName, typeName });
				if (null == (type = SPClaimProviderDefinition.GetClaimProviderTypeFromCurrentAssembly(assemblyName, typeName)))
				{
					throw;
				}
			}
			catch (FileLoadException)
			{
				ULS.SendTraceTag(1647458353U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error loading the claim provider assembly '{0}' with type '{1}'.", new object[] { assemblyName, typeName });
				if (null == (type = SPClaimProviderDefinition.GetClaimProviderTypeFromCurrentAssembly(assemblyName, typeName)))
				{
					throw;
				}
			}
			return type;
		}

		// Token: 0x060114E4 RID: 70884 RVA: 0x006BB544 File Offset: 0x006B9744
		protected virtual SPClaimProvider CreateClaimProvider()
		{
			SPClaimProvider spclaimProvider = null;
			Type type = null;
			try
			{
				type = this.ClaimProviderType;
			}
			catch (SPClaimProviderException)
			{
			}
			if (null != type)
			{
				spclaimProvider = (SPClaimProvider)Activator.CreateInstance(type, new object[] { this.DisplayName });
			}
			if (spclaimProvider != null)
			{
				spclaimProvider.DisplayName = this.DisplayName;
			}
			return spclaimProvider;
		}

		// Token: 0x060114E5 RID: 70885 RVA: 0x006BB5A8 File Offset: 0x006B97A8
		private void CheckAssemblyAndTypeName(string assemblyName, string typeName)
		{
			if (assemblyName == null)
			{
				throw new ArgumentNullException("assemblyName");
			}
			if (string.IsNullOrEmpty(assemblyName))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "assemblyName");
			}
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "typeName");
			}
			Type claimProviderType = SPClaimProviderDefinition.GetClaimProviderType(assemblyName, typeName);
			this.CheckTypeForClaimProviderInheritance(claimProviderType);
		}

		// Token: 0x17005484 RID: 21636
		// (get) Token: 0x060114E6 RID: 70886 RVA: 0x006BB626 File Offset: 0x006B9826
		// (set) Token: 0x060114E7 RID: 70887 RVA: 0x006BB62E File Offset: 0x006B982E
		public string DisplayName
		{
			get
			{
				return this.m_DisplayName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
				}
				this.m_DisplayName = value;
			}
		}

		// Token: 0x17005485 RID: 21637
		// (get) Token: 0x060114E8 RID: 70888 RVA: 0x006BB668 File Offset: 0x006B9868
		// (set) Token: 0x060114E9 RID: 70889 RVA: 0x006BB670 File Offset: 0x006B9870
		public string Description
		{
			get
			{
				return this.m_Description;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
				}
				this.m_Description = value;
			}
		}

		// Token: 0x17005486 RID: 21638
		// (get) Token: 0x060114EA RID: 70890 RVA: 0x006BB6AA File Offset: 0x006B98AA
		// (set) Token: 0x060114EB RID: 70891 RVA: 0x006BB6B2 File Offset: 0x006B98B2
		public bool IsEnabled
		{
			get
			{
				return this.m_IsEnabled;
			}
			set
			{
				this.m_IsEnabled = value;
			}
		}

		// Token: 0x17005487 RID: 21639
		// (get) Token: 0x060114EC RID: 70892 RVA: 0x006BB6BB File Offset: 0x006B98BB
		// (set) Token: 0x060114ED RID: 70893 RVA: 0x006BB6C3 File Offset: 0x006B98C3
		public bool IsUsedByDefault
		{
			get
			{
				return this.m_IsUsedByDefault;
			}
			set
			{
				this.m_IsUsedByDefault = value;
			}
		}

		// Token: 0x17005488 RID: 21640
		// (get) Token: 0x060114EE RID: 70894 RVA: 0x006BB6CC File Offset: 0x006B98CC
		// (set) Token: 0x060114EF RID: 70895 RVA: 0x006BB6D4 File Offset: 0x006B98D4
		public bool IsVisible
		{
			get
			{
				return this.m_IsVisible;
			}
			set
			{
				this.m_IsVisible = value;
			}
		}

		// Token: 0x17005489 RID: 21641
		// (get) Token: 0x060114F0 RID: 70896 RVA: 0x006BB6DD File Offset: 0x006B98DD
		public string AssemblyName
		{
			get
			{
				return this.m_AssemblyName;
			}
		}

		// Token: 0x1700548A RID: 21642
		// (get) Token: 0x060114F1 RID: 70897 RVA: 0x006BB6E5 File Offset: 0x006B98E5
		public string TypeName
		{
			get
			{
				return this.m_TypeName;
			}
		}

		// Token: 0x1700548B RID: 21643
		// (get) Token: 0x060114F2 RID: 70898 RVA: 0x006BB6ED File Offset: 0x006B98ED
		public SPClaimProvider ClaimProvider
		{
			get
			{
				if (this.m_ClaimProvider == null)
				{
					this.m_ClaimProvider = this.CreateClaimProvider();
				}
				return this.m_ClaimProvider;
			}
		}

		// Token: 0x1700548C RID: 21644
		// (get) Token: 0x060114F3 RID: 70899 RVA: 0x006BB70C File Offset: 0x006B990C
		public Type ClaimProviderType
		{
			get
			{
				if (this.m_AssemblyName == null)
				{
					throw new SPClaimProviderException(SPResource.GetString("ClaimProviderExceptionUndefinedAssembly", new object[0]));
				}
				if (this.m_TypeName == null)
				{
					throw new SPClaimProviderException(SPResource.GetString("ClaimProviderExceptionUndefinedType", new object[0]));
				}
				Type claimProviderType = SPClaimProviderDefinition.GetClaimProviderType(this.m_AssemblyName, this.m_TypeName);
				this.CheckTypeForClaimProviderInheritance(claimProviderType);
				return claimProviderType;
			}
		}

		// Token: 0x1700548D RID: 21645
		// (get) Token: 0x060114F4 RID: 70900 RVA: 0x006BB774 File Offset: 0x006B9974
		public bool IsValid
		{
			get
			{
				bool flag = true;
				try
				{
					Type claimProviderType = this.ClaimProviderType;
					if (null == claimProviderType)
					{
						flag = false;
					}
				}
				catch (SPClaimProviderException)
				{
					flag = false;
				}
				catch (MissingMethodException)
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x0400B71E RID: 46878
		[Persisted]
		private string m_DisplayName;

		// Token: 0x0400B71F RID: 46879
		[Persisted]
		private string m_Description;

		// Token: 0x0400B720 RID: 46880
		[Persisted]
		private bool m_IsEnabled;

		// Token: 0x0400B721 RID: 46881
		[Persisted]
		private bool m_IsUsedByDefault;

		// Token: 0x0400B722 RID: 46882
		[Persisted]
		private bool m_IsVisible;

		// Token: 0x0400B723 RID: 46883
		[Persisted]
		private string m_AssemblyName;

		// Token: 0x0400B724 RID: 46884
		[Persisted]
		private string m_TypeName;

		// Token: 0x0400B725 RID: 46885
		private SPClaimProvider m_ClaimProvider;
	}
}
