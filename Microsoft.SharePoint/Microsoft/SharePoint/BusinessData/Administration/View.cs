using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035ED RID: 13805
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class View
	{
		// Token: 0x060201C8 RID: 131528 RVA: 0x00B1E6B6 File Offset: 0x00B1C8B6
		public View(MethodInstance methodInstance)
		{
			if (methodInstance == null)
			{
				throw new ArgumentNullException("methodInstance");
			}
			this.methodInstance = methodInstance;
			this.fields = new FieldTypeDescriptorCollection(methodInstance.Name, methodInstance.Method.Entity, methodInstance.MetadataCatalog);
		}

		// Token: 0x1700A4B7 RID: 42167
		// (get) Token: 0x060201C9 RID: 131529 RVA: 0x00B1E6F5 File Offset: 0x00B1C8F5
		public FieldTypeDescriptorCollection Fields
		{
			get
			{
				return this.fields;
			}
		}

		// Token: 0x060201CA RID: 131530 RVA: 0x00B1E700 File Offset: 0x00B1C900
		public string GetXmlSchema()
		{
			MethodInstance methodInstance = this.methodInstance;
			return methodInstance.MetadataCatalog.ServiceApplicationProxy.GetXmlSchemaForView((MethodInstanceStruct)methodInstance.CreateStruct());
		}

		// Token: 0x060201CB RID: 131531 RVA: 0x00B1E730 File Offset: 0x00B1C930
		public View.ViewComparisonResult CompareViews(View viewToCompare, bool ignoreReadOnly)
		{
			if (viewToCompare == null)
			{
				throw new ArgumentNullException("viewToCompare");
			}
			IDictionary<string, bool> dictionary = new Dictionary<string, bool>();
			foreach (TypeDescriptor typeDescriptor in this.Fields)
			{
				dictionary.Add(typeDescriptor.Name, (short)(typeDescriptor.Flags & TypeDescriptorFlags.ReadOnly) == 16);
			}
			bool flag = false;
			foreach (TypeDescriptor typeDescriptor2 in viewToCompare.Fields)
			{
				if (!dictionary.Remove(typeDescriptor2.Name))
				{
					if (ignoreReadOnly)
					{
						if ((short)(typeDescriptor2.Flags & TypeDescriptorFlags.ReadOnly) != 16)
						{
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
				}
			}
			int num;
			if (ignoreReadOnly)
			{
				num = 0;
				using (IEnumerator<KeyValuePair<string, bool>> enumerator3 = dictionary.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						KeyValuePair<string, bool> keyValuePair = enumerator3.Current;
						if (!keyValuePair.Value)
						{
							num++;
						}
					}
					goto IL_00F8;
				}
			}
			num = dictionary.Count;
			IL_00F8:
			if (flag)
			{
				if (num == 0)
				{
					return View.ViewComparisonResult.SubSet;
				}
				return View.ViewComparisonResult.Incompatible;
			}
			else
			{
				if (num == 0)
				{
					return View.ViewComparisonResult.Equal;
				}
				return View.ViewComparisonResult.SuperSet;
			}
		}

		// Token: 0x0401A467 RID: 107623
		private FieldTypeDescriptorCollection fields;

		// Token: 0x0401A468 RID: 107624
		private MethodInstance methodInstance;

		// Token: 0x020035EE RID: 13806
		public enum ViewComparisonResult
		{
			// Token: 0x0401A46A RID: 107626
			SubSet = -1,
			// Token: 0x0401A46B RID: 107627
			Equal,
			// Token: 0x0401A46C RID: 107628
			SuperSet,
			// Token: 0x0401A46D RID: 107629
			Incompatible
		}
	}
}
