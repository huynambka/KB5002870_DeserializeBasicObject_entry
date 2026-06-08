using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001400 RID: 5120
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldRatingScale", ServerTypeId = "{66D84FDD-BDB2-4e21-BED0-67F3EAB33DE4}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldRatingScale : SPFieldMultiChoice
	{
		// Token: 0x0600CD1D RID: 52509 RVA: 0x00520352 File Offset: 0x0051E552
		internal SPFieldRatingScale(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003E1B RID: 15899
		// (get) Token: 0x0600CD1E RID: 52510 RVA: 0x0052035C File Offset: 0x0051E55C
		// (set) Token: 0x0600CD1F RID: 52511 RVA: 0x0052036E File Offset: 0x0051E56E
		[ClientCallable]
		public int GridStartNumber
		{
			get
			{
				return Convert.ToInt32(base.GetFieldAttributeValue("GridStartNum"));
			}
			set
			{
				base.SetFieldAttributeValue("GridStartNum", value.ToString());
			}
		}

		// Token: 0x17003E1C RID: 15900
		// (get) Token: 0x0600CD20 RID: 52512 RVA: 0x00520383 File Offset: 0x0051E583
		// (set) Token: 0x0600CD21 RID: 52513 RVA: 0x00520395 File Offset: 0x0051E595
		[ClientCallable]
		public int GridEndNumber
		{
			get
			{
				return Convert.ToInt32(base.GetFieldAttributeValue("GridEndNum"));
			}
			set
			{
				base.SetFieldAttributeValue("GridEndNum", value.ToString());
			}
		}

		// Token: 0x17003E1D RID: 15901
		// (get) Token: 0x0600CD22 RID: 52514 RVA: 0x005203AA File Offset: 0x0051E5AA
		[ClientCallable]
		public int RangeCount
		{
			get
			{
				if (!string.IsNullOrEmpty(this.GridNAOptionText))
				{
					return this.GridEndNumber - this.GridStartNumber + 2;
				}
				return this.GridEndNumber - this.GridStartNumber + 1;
			}
		}

		// Token: 0x17003E1E RID: 15902
		// (get) Token: 0x0600CD23 RID: 52515 RVA: 0x005203D8 File Offset: 0x0051E5D8
		// (set) Token: 0x0600CD24 RID: 52516 RVA: 0x005203E5 File Offset: 0x0051E5E5
		[ClientCallable]
		public string GridTextRangeLow
		{
			get
			{
				return base.GetFieldAttributeValue("GridTxtRng1");
			}
			set
			{
				base.SetFieldAttributeValue("GridTxtRng1", value);
			}
		}

		// Token: 0x17003E1F RID: 15903
		// (get) Token: 0x0600CD25 RID: 52517 RVA: 0x005203F4 File Offset: 0x0051E5F4
		// (set) Token: 0x0600CD26 RID: 52518 RVA: 0x00520401 File Offset: 0x0051E601
		[ClientCallable]
		public string GridTextRangeAverage
		{
			get
			{
				return base.GetFieldAttributeValue("GridTxtRng2");
			}
			set
			{
				base.SetFieldAttributeValue("GridTxtRng2", value);
			}
		}

		// Token: 0x17003E20 RID: 15904
		// (get) Token: 0x0600CD27 RID: 52519 RVA: 0x00520410 File Offset: 0x0051E610
		// (set) Token: 0x0600CD28 RID: 52520 RVA: 0x0052041D File Offset: 0x0051E61D
		[ClientCallable]
		public string GridTextRangeHigh
		{
			get
			{
				return base.GetFieldAttributeValue("GridTxtRng3");
			}
			set
			{
				base.SetFieldAttributeValue("GridTxtRng3", value);
			}
		}

		// Token: 0x17003E21 RID: 15905
		// (get) Token: 0x0600CD29 RID: 52521 RVA: 0x0052042C File Offset: 0x0051E62C
		// (set) Token: 0x0600CD2A RID: 52522 RVA: 0x00520439 File Offset: 0x0051E639
		[ClientCallable]
		public string GridNAOptionText
		{
			get
			{
				return base.GetFieldAttributeValue("GridNATxt");
			}
			set
			{
				base.SetFieldAttributeValue("GridNATxt", value);
			}
		}

		// Token: 0x17003E22 RID: 15906
		// (get) Token: 0x0600CD2B RID: 52523 RVA: 0x00520448 File Offset: 0x0051E648
		public override bool Sortable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003E23 RID: 15907
		// (get) Token: 0x0600CD2C RID: 52524 RVA: 0x0052044B File Offset: 0x0051E64B
		public override bool Filterable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003E24 RID: 15908
		// (get) Token: 0x0600CD2D RID: 52525 RVA: 0x0052044E File Offset: 0x0051E64E
		public override Type FieldValueType
		{
			get
			{
				return typeof(SPFieldRatingScaleValue);
			}
		}

		// Token: 0x17003E25 RID: 15909
		// (get) Token: 0x0600CD2E RID: 52526 RVA: 0x0052045C File Offset: 0x0051E65C
		public override object PreviewValueTyped
		{
			get
			{
				if (base.Choices.Count > 0)
				{
					SPFieldRatingScaleValue spfieldRatingScaleValue = new SPFieldRatingScaleValue();
					spfieldRatingScaleValue.Add(base.Choices[0], this.GridStartNumber);
					return spfieldRatingScaleValue;
				}
				return null;
			}
		}

		// Token: 0x17003E26 RID: 15910
		// (get) Token: 0x0600CD2F RID: 52527 RVA: 0x00520498 File Offset: 0x0051E698
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new RatingScaleField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x0600CD30 RID: 52528 RVA: 0x005204B8 File Offset: 0x0051E6B8
		public override object GetFieldValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			return new SPFieldRatingScaleValue(value);
		}

		// Token: 0x0600CD31 RID: 52529 RVA: 0x005204CA File Offset: 0x0051E6CA
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			return value.ToString();
		}
	}
}
