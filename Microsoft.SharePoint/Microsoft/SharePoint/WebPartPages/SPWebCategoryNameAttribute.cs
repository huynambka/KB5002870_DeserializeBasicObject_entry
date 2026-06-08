using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E77 RID: 11895
	[AttributeUsage(AttributeTargets.Property)]
	public class SPWebCategoryNameAttribute : Attribute
	{
		// Token: 0x1700955E RID: 38238
		// (get) Token: 0x0601CC9A RID: 117914 RVA: 0x009D3CFD File Offset: 0x009D1EFD
		public static SPWebCategoryNameAttribute Default
		{
			get
			{
				return SPWebCategoryNameAttribute._default;
			}
		}

		// Token: 0x0601CC9B RID: 117915 RVA: 0x009D3D04 File Offset: 0x009D1F04
		public SPWebCategoryNameAttribute()
			: this(string.Empty)
		{
		}

		// Token: 0x0601CC9C RID: 117916 RVA: 0x009D3D11 File Offset: 0x009D1F11
		public SPWebCategoryNameAttribute(string categoryName)
		{
			this._categoryName = categoryName;
		}

		// Token: 0x1700955F RID: 38239
		// (get) Token: 0x0601CC9D RID: 117917 RVA: 0x009D3D20 File Offset: 0x009D1F20
		public virtual string CategoryName
		{
			get
			{
				return this.CategoryNameValue;
			}
		}

		// Token: 0x17009560 RID: 38240
		// (get) Token: 0x0601CC9E RID: 117918 RVA: 0x009D3D28 File Offset: 0x009D1F28
		// (set) Token: 0x0601CC9F RID: 117919 RVA: 0x009D3D30 File Offset: 0x009D1F30
		protected string CategoryNameValue
		{
			get
			{
				return this._categoryName;
			}
			set
			{
				this._categoryName = value;
			}
		}

		// Token: 0x0601CCA0 RID: 117920 RVA: 0x009D3D3C File Offset: 0x009D1F3C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			SPWebCategoryNameAttribute spwebCategoryNameAttribute = obj as SPWebCategoryNameAttribute;
			return spwebCategoryNameAttribute != null && spwebCategoryNameAttribute.CategoryName == this.CategoryName;
		}

		// Token: 0x0601CCA1 RID: 117921 RVA: 0x009D3D6C File Offset: 0x009D1F6C
		public override int GetHashCode()
		{
			return this.CategoryName.GetHashCode();
		}

		// Token: 0x0601CCA2 RID: 117922 RVA: 0x009D3D79 File Offset: 0x009D1F79
		public override bool IsDefaultAttribute()
		{
			return this.Equals(SPWebCategoryNameAttribute.Default);
		}

		// Token: 0x04017FE6 RID: 98278
		private static SPWebCategoryNameAttribute _default = new SPWebCategoryNameAttribute();

		// Token: 0x04017FE7 RID: 98279
		private string _categoryName;
	}
}
