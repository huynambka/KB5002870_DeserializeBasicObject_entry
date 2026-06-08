using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023EB RID: 9195
	internal class WorkflowDataSourcePropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x0601697E RID: 92542 RVA: 0x008A2D0E File Offset: 0x008A0F0E
		public WorkflowDataSourcePropertyDescriptor(string name, int idx)
			: base(name, null)
		{
			this._name = name;
			this._index = idx;
		}

		// Token: 0x17006C52 RID: 27730
		// (get) Token: 0x0601697F RID: 92543 RVA: 0x008A2D26 File Offset: 0x008A0F26
		public override Type ComponentType
		{
			get
			{
				return typeof(InitiationParametersDescriptor);
			}
		}

		// Token: 0x17006C53 RID: 27731
		// (get) Token: 0x06016980 RID: 92544 RVA: 0x008A2D32 File Offset: 0x008A0F32
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006C54 RID: 27732
		// (get) Token: 0x06016981 RID: 92545 RVA: 0x008A2D35 File Offset: 0x008A0F35
		public override Type PropertyType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x06016982 RID: 92546 RVA: 0x008A2D41 File Offset: 0x008A0F41
		public override bool CanResetValue(object o)
		{
			return false;
		}

		// Token: 0x06016983 RID: 92547 RVA: 0x008A2D44 File Offset: 0x008A0F44
		public override object GetValue(object o)
		{
			InitiationParametersDescriptor initiationParametersDescriptor = o as InitiationParametersDescriptor;
			if (initiationParametersDescriptor != null)
			{
				return (string)initiationParametersDescriptor.Values[this._index];
			}
			return string.Empty;
		}

		// Token: 0x06016984 RID: 92548 RVA: 0x008A2D77 File Offset: 0x008A0F77
		public override void ResetValue(object o)
		{
		}

		// Token: 0x06016985 RID: 92549 RVA: 0x008A2D79 File Offset: 0x008A0F79
		public override void SetValue(object o, object value)
		{
		}

		// Token: 0x06016986 RID: 92550 RVA: 0x008A2D7B File Offset: 0x008A0F7B
		public override bool ShouldSerializeValue(object o)
		{
			return true;
		}

		// Token: 0x0400E6DF RID: 59103
		private string _name;

		// Token: 0x0400E6E0 RID: 59104
		private int _index;
	}
}
