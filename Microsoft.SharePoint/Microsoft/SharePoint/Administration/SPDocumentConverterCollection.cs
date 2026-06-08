using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000875 RID: 2165
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDocumentConverterCollection : SPPersistedChildCollection<SPDocumentConverter>
	{
		// Token: 0x060058E6 RID: 22758 RVA: 0x002AC6F8 File Offset: 0x002AA8F8
		public ArrayList SortedList(bool fForUI)
		{
			ArrayList arrayList = new ArrayList(base.Count);
			foreach (SPDocumentConverter spdocumentConverter in this)
			{
				if (!fForUI || spdocumentConverter.DisplayInUI)
				{
					arrayList.Add(spdocumentConverter);
				}
			}
			arrayList.Sort(new SPDocumentTransformerSorter());
			return arrayList;
		}

		// Token: 0x060058E7 RID: 22759 RVA: 0x002AC764 File Offset: 0x002AA964
		public ArrayList SortedList(string fileName, bool fForUI)
		{
			ArrayList arrayList = new ArrayList(base.Count);
			foreach (SPDocumentConverter spdocumentConverter in this)
			{
				if (spdocumentConverter.SupportsFile(fileName) && (!fForUI || spdocumentConverter.DisplayInUI))
				{
					arrayList.Add(spdocumentConverter);
				}
			}
			arrayList.Sort(new SPDocumentTransformerSorter());
			return arrayList;
		}

		// Token: 0x060058E8 RID: 22760 RVA: 0x002AC7DC File Offset: 0x002AA9DC
		public SPDocumentConverter GetConverter(Guid ConverterId)
		{
			foreach (SPDocumentConverter spdocumentConverter in this)
			{
				if (spdocumentConverter.ConverterId == ConverterId)
				{
					return spdocumentConverter;
				}
			}
			return null;
		}

		// Token: 0x060058E9 RID: 22761 RVA: 0x002AC834 File Offset: 0x002AAA34
		public void RemoveConverter(Guid ConverterId)
		{
			foreach (SPDocumentConverter spdocumentConverter in this)
			{
				if (spdocumentConverter.ConverterId == ConverterId)
				{
					this.Remove(spdocumentConverter.Id);
					break;
				}
			}
		}

		// Token: 0x060058EA RID: 22762 RVA: 0x002AC894 File Offset: 0x002AAA94
		public bool SystemSupportsFile(string fileName)
		{
			foreach (SPDocumentConverter spdocumentConverter in this)
			{
				if (spdocumentConverter.SupportsFile(fileName))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060058EB RID: 22763 RVA: 0x002AC8E8 File Offset: 0x002AAAE8
		internal SPDocumentConverterCollection(SPPersistedObject parent)
			: base(parent)
		{
		}
	}
}
