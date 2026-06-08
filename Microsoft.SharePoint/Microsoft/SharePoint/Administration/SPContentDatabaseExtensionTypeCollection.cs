using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000628 RID: 1576
	[Serializable]
	public sealed class SPContentDatabaseExtensionTypeCollection : SPAutoSerializingObject, IEnumerable<Type>, IEnumerable
	{
		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06003E98 RID: 16024 RVA: 0x001FDB00 File Offset: 0x001FBD00
		private List<Type> ExtensionTypes
		{
			get
			{
				if (this.m_extensionTypes == null)
				{
					this.m_extensionTypes = new List<Type>();
				}
				return this.m_extensionTypes;
			}
		}

		// Token: 0x06003E99 RID: 16025 RVA: 0x001FDB1C File Offset: 0x001FBD1C
		IEnumerator<Type> IEnumerable<Type>.GetEnumerator()
		{
			List<Type> nullFilteredList = this.GetNullFilteredList();
			return ((IEnumerable<Type>)nullFilteredList).GetEnumerator();
		}

		// Token: 0x06003E9A RID: 16026 RVA: 0x001FDB38 File Offset: 0x001FBD38
		IEnumerator IEnumerable.GetEnumerator()
		{
			List<Type> nullFilteredList = this.GetNullFilteredList();
			return nullFilteredList.GetEnumerator();
		}

		// Token: 0x06003E9B RID: 16027 RVA: 0x001FDB68 File Offset: 0x001FBD68
		public void EnsureAdded(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			Type typeFromHandle = typeof(SPContentDatabaseExtension);
			if (!type.IsSubclassOf(typeFromHandle))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "TypeIsNotExtensionType", new object[] { type.FullName, typeFromHandle.FullName }));
			}
			if ((from t in this.ExtensionTypes
				where t != null
				select t.AssemblyQualifiedName).Contains(type.AssemblyQualifiedName))
			{
				return;
			}
			this.ExtensionTypes.Add(type);
		}

		// Token: 0x06003E9C RID: 16028 RVA: 0x001FDC5C File Offset: 0x001FBE5C
		public void EnsureRemoved(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.ExtensionTypes.RemoveAll((Type t) => t != null && t.AssemblyQualifiedName == type.AssemblyQualifiedName);
		}

		// Token: 0x06003E9D RID: 16029 RVA: 0x001FDCA7 File Offset: 0x001FBEA7
		internal bool Contains(Type type)
		{
			return this.ExtensionTypes.Contains(type);
		}

		// Token: 0x06003E9E RID: 16030 RVA: 0x001FDCB8 File Offset: 0x001FBEB8
		internal void LoadDefault(SPFarm farm)
		{
			string value = farm.InitializationSettings.GetValue<string>("DefaultDatabaseExtensionTypes");
			string value2 = farm.InitializationSettings.GetValue<string>("Deployment_TargetEnvironment");
			string value3 = farm.InitializationSettings.GetValue<string>("Deployment_TargetEnvironmentSubtype");
			this.LoadDefault(value, value2, value3);
		}

		// Token: 0x06003E9F RID: 16031 RVA: 0x001FDD04 File Offset: 0x001FBF04
		internal void LoadDefault(string defaultExtensionTypes, string targetEnvironment, string targetEnvironmentSubtype)
		{
			if (string.IsNullOrEmpty(defaultExtensionTypes))
			{
				return;
			}
			bool flag = false;
			if (string.Equals(targetEnvironment, "DataCenter", StringComparison.OrdinalIgnoreCase) && !string.Equals(targetEnvironmentSubtype, "O365Test", StringComparison.OrdinalIgnoreCase) && !string.Equals(targetEnvironmentSubtype, "EDog", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			foreach (string text in defaultExtensionTypes.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries))
			{
				string[] array2 = text.Split(new char[] { ';' }, StringSplitOptions.None);
				if (array2.Length != 2)
				{
					throw new InvalidOperationException("Malformed DefaultDatabaseExtensionTypes in unattend.txt");
				}
				string text2 = array2[0].Trim();
				string text3 = array2[1].Trim();
				bool flag2 = false;
				if (string.Equals(text2, "Prod", StringComparison.OrdinalIgnoreCase))
				{
					flag2 = true;
				}
				if (!flag || (flag && flag2))
				{
					this.EnsureAdded(Type.GetType(text3));
				}
			}
		}

		// Token: 0x06003EA0 RID: 16032 RVA: 0x001FDDE4 File Offset: 0x001FBFE4
		private List<Type> GetNullFilteredList()
		{
			List<Type> list = new List<Type>();
			foreach (Type type in this.ExtensionTypes)
			{
				if (type != null)
				{
					list.Add(type);
				}
			}
			return list;
		}

		// Token: 0x04002703 RID: 9987
		[Persisted]
		private List<Type> m_extensionTypes;
	}
}
