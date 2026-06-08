using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001403 RID: 5123
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPFieldMultiColumn : SPField
	{
		// Token: 0x0600CD4B RID: 52555 RVA: 0x00520B1C File Offset: 0x0051ED1C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
		protected SPFieldMultiColumn(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CD4C RID: 52556 RVA: 0x00520B26 File Offset: 0x0051ED26
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
		protected SPFieldMultiColumn(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x17003E32 RID: 15922
		// (get) Token: 0x0600CD4D RID: 52557 RVA: 0x00520B31 File Offset: 0x0051ED31
		public override Type FieldValueType
		{
			get
			{
				return typeof(SPFieldMultiColumnValue);
			}
		}

		// Token: 0x17003E33 RID: 15923
		// (get) Token: 0x0600CD4E RID: 52558 RVA: 0x00520B40 File Offset: 0x0051ED40
		public override object PreviewValueTyped
		{
			get
			{
				SPFieldMultiColumnValue spfieldMultiColumnValue = new SPFieldMultiColumnValue();
				spfieldMultiColumnValue.Add(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("FieldPreviewValue", new object[0]), new object[] { base.Title }));
				return spfieldMultiColumnValue;
			}
		}

		// Token: 0x17003E34 RID: 15924
		// (get) Token: 0x0600CD4F RID: 52559 RVA: 0x00520B85 File Offset: 0x0051ED85
		internal override bool IsMultiValued
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600CD50 RID: 52560 RVA: 0x00520B88 File Offset: 0x0051ED88
		public override object GetFieldValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			return new SPFieldMultiColumnValue(value);
		}

		// Token: 0x0600CD51 RID: 52561 RVA: 0x00520B9C File Offset: 0x0051ED9C
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			SPFieldMultiColumnValue spfieldMultiColumnValue;
			if (value is SPFieldMultiColumnValue)
			{
				spfieldMultiColumnValue = (SPFieldMultiColumnValue)value;
			}
			else
			{
				if (!(value is string))
				{
					throw new ArgumentException();
				}
				spfieldMultiColumnValue = new SPFieldMultiColumnValue((string)value);
			}
			string text = ", ";
			StringBuilder stringBuilder = new StringBuilder(255);
			for (int i = 0; i < spfieldMultiColumnValue.Count; i++)
			{
				string text2 = spfieldMultiColumnValue[i];
				if (!string.IsNullOrEmpty(text2))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(text);
					}
					stringBuilder.Append(text2);
				}
			}
			return stringBuilder.ToString();
		}
	}
}
