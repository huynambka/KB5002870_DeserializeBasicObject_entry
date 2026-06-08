using System;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.SharePoint.Administration.Usage
{
	// Token: 0x02000C4A RID: 3146
	public class SPCustomPropertyName
	{
		// Token: 0x17002871 RID: 10353
		// (get) Token: 0x06008788 RID: 34696 RVA: 0x003C1301 File Offset: 0x003BF501
		// (set) Token: 0x06008789 RID: 34697 RVA: 0x003C1309 File Offset: 0x003BF509
		[JsonIgnore]
		public bool Scrub { get; set; }

		// Token: 0x17002872 RID: 10354
		// (get) Token: 0x0600878A RID: 34698 RVA: 0x003C1312 File Offset: 0x003BF512
		// (set) Token: 0x0600878B RID: 34699 RVA: 0x003C131A File Offset: 0x003BF51A
		public object Value { get; set; }

		// Token: 0x0600878C RID: 34700 RVA: 0x003C1324 File Offset: 0x003BF524
		public override string ToString()
		{
			if (this.Value == null)
			{
				return string.Empty;
			}
			Serializer serializer = new Serializer();
			string text = serializer.SerializeToJson(this.Scrub ? string.Format("<{0}>", this.Value) : this.Value);
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x04004C15 RID: 19477
		public static readonly JsonEncoder CustomJsonEncoder = delegate(Serializer s, object obj)
		{
			SPCustomPropertyName spcustomPropertyName = obj as SPCustomPropertyName;
			return spcustomPropertyName.ToString();
		};
	}
}
