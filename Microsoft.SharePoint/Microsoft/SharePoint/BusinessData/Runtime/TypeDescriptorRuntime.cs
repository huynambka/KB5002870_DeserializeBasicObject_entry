using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003728 RID: 14120
	internal class TypeDescriptorRuntime
	{
		// Token: 0x06020A9F RID: 133791 RVA: 0x00B58128 File Offset: 0x00B56328
		protected TypeDescriptorRuntime()
		{
		}

		// Token: 0x1700A662 RID: 42594
		// (get) Token: 0x06020AA0 RID: 133792 RVA: 0x00B58130 File Offset: 0x00B56330
		public static TypeDescriptorRuntime Instance
		{
			get
			{
				if (TypeDescriptorRuntime.instance == null)
				{
					lock (TypeDescriptorRuntime.sync)
					{
						if (TypeDescriptorRuntime.instance == null)
						{
							TypeDescriptorRuntime.instance = new TypeDescriptorRuntime();
						}
					}
				}
				return TypeDescriptorRuntime.instance;
			}
		}

		// Token: 0x06020AA1 RID: 133793 RVA: 0x00B58188 File Offset: 0x00B56388
		public TypeDescriptorCollection GetTypeDescriptorsWithIdentifiers(ITypeDescriptor thisTypeDescriptor)
		{
			TypeDescriptorCollection typeDescriptorCollection = new TypeDescriptorCollection();
			if (thisTypeDescriptor.ContainsIdentifier)
			{
				this.GetTypeDescriptorsWithIdentifiers(thisTypeDescriptor, typeDescriptorCollection, 0U);
			}
			return typeDescriptorCollection;
		}

		// Token: 0x06020AA2 RID: 133794 RVA: 0x00B581B0 File Offset: 0x00B563B0
		protected void GetTypeDescriptorsWithIdentifiers(ITypeDescriptor root, TypeDescriptorCollection collector, uint recursionLevel)
		{
			if (recursionLevel > 20U)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MaxTypeDescriptorNestingLevel_Exceeded"), new object[] { root.Id, 20U }), root, "ParentTypeDescriptorId", ExceptionHelper.Instance);
			}
			if (!root.ContainsIdentifier)
			{
				return;
			}
			if (root.IsIdentifierSet)
			{
				collector.Add(root);
			}
			foreach (ITypeDescriptor typeDescriptor in root.GetChildTypeDescriptors())
			{
				if (typeDescriptor.ContainsIdentifier)
				{
					this.GetTypeDescriptorsWithIdentifiers(typeDescriptor, collector, recursionLevel + 1U);
				}
			}
		}

		// Token: 0x06020AA3 RID: 133795 RVA: 0x00B58270 File Offset: 0x00B56470
		public TypeDescriptorCollection GetTypeDescriptorsRecursive(ITypeDescriptor thisTypeDescriptor)
		{
			TypeDescriptorCollection typeDescriptorCollection = new TypeDescriptorCollection();
			this.GetTypeDescriptorsRecursive(null, thisTypeDescriptor, typeDescriptorCollection, 0U);
			return typeDescriptorCollection;
		}

		// Token: 0x06020AA4 RID: 133796 RVA: 0x00B58290 File Offset: 0x00B56490
		public TypeDescriptorCollection GetTypeDescriptorsRecursive(ITypeDescriptor thisTypeDescriptor, Microsoft.SharePoint.BusinessData.MetadataModel.Filter constraint)
		{
			TypeDescriptorCollection typeDescriptorCollection = new TypeDescriptorCollection();
			this.GetTypeDescriptorsRecursive(constraint, thisTypeDescriptor, typeDescriptorCollection, 0U);
			return typeDescriptorCollection;
		}

		// Token: 0x06020AA5 RID: 133797 RVA: 0x00B582B0 File Offset: 0x00B564B0
		protected void GetTypeDescriptorsRecursive(Microsoft.SharePoint.BusinessData.MetadataModel.Filter constraint, ITypeDescriptor root, TypeDescriptorCollection collector, uint recursionLevel)
		{
			if (recursionLevel > 20U)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MaxTypeDescriptorNestingLevel_Exceeded"), new object[] { root.Id, 20U }), root, "ParentTypeDescriptorId", ExceptionHelper.Instance);
			}
			if (constraint != null)
			{
				if (constraint(root))
				{
					collector.Add(root);
				}
			}
			else
			{
				collector.Add(root);
			}
			foreach (ITypeDescriptor typeDescriptor in root.GetChildTypeDescriptors())
			{
				this.GetTypeDescriptorsRecursive(constraint, typeDescriptor, collector, recursionLevel + 1U);
			}
		}

		// Token: 0x0401AA0F RID: 109071
		private static TypeDescriptorRuntime instance;

		// Token: 0x0401AA10 RID: 109072
		private static object sync = new object();
	}
}
