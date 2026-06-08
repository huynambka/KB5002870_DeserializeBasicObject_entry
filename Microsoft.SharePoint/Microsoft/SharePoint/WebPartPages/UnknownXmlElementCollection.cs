using System;
using System.Collections;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F8E RID: 12174
	public class UnknownXmlElementCollection : CollectionBase
	{
		// Token: 0x170097CB RID: 38859
		public XmlElement this[int index]
		{
			get
			{
				return (XmlElement)base.List[index];
			}
		}

		// Token: 0x170097CC RID: 38860
		// (get) Token: 0x0601D7E9 RID: 120809 RVA: 0x00A27B54 File Offset: 0x00A25D54
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170097CD RID: 38861
		// (get) Token: 0x0601D7EA RID: 120810 RVA: 0x00A27B57 File Offset: 0x00A25D57
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601D7EB RID: 120811 RVA: 0x00A27B5A File Offset: 0x00A25D5A
		public void Add(XmlElement e)
		{
			base.List.Add(e);
		}

		// Token: 0x0601D7EC RID: 120812 RVA: 0x00A27B69 File Offset: 0x00A25D69
		public void Remove(XmlElement e)
		{
			base.List.Remove(e);
		}

		// Token: 0x0601D7ED RID: 120813 RVA: 0x00A27B78 File Offset: 0x00A25D78
		public void CopyTo(XmlElement[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException();
			}
			for (int i = 0; i < base.Count; i++)
			{
				array.SetValue(this[i], index + i);
			}
		}

		// Token: 0x0601D7EE RID: 120814 RVA: 0x00A27BAF File Offset: 0x00A25DAF
		public void Insert(int index, XmlElement value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x0601D7EF RID: 120815 RVA: 0x00A27BBE File Offset: 0x00A25DBE
		public new IEnumerator GetEnumerator()
		{
			return base.GetEnumerator();
		}
	}
}
