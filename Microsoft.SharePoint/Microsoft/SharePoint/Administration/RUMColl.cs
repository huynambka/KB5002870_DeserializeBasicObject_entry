using System;
using System.Data;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BE1 RID: 3041
	internal struct RUMColl
	{
		// Token: 0x060082C9 RID: 33481 RVA: 0x003AAAD2 File Offset: 0x003A8CD2
		internal RUMColl(string aName, SqlDbType adbType, object aDefaultValue, RUMColl.TryParseTypeOrDefaultValue aTryParseTypeOrDefaultValue)
		{
			this.name = aName;
			this.dbType = adbType;
			this.defaultValue = aDefaultValue;
			this.tryParseTypeOrDefaultValue = aTryParseTypeOrDefaultValue;
		}

		// Token: 0x04004997 RID: 18839
		public string name;

		// Token: 0x04004998 RID: 18840
		public SqlDbType dbType;

		// Token: 0x04004999 RID: 18841
		public object defaultValue;

		// Token: 0x0400499A RID: 18842
		public RUMColl.TryParseTypeOrDefaultValue tryParseTypeOrDefaultValue;

		// Token: 0x02000BE2 RID: 3042
		// (Invoke) Token: 0x060082CB RID: 33483
		public delegate object TryParseTypeOrDefaultValue(string value);
	}
}
