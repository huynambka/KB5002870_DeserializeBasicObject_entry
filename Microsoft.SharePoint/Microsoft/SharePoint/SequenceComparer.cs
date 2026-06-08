using System;
using System.Collections;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint
{
	// Token: 0x020010C0 RID: 4288
	internal class SequenceComparer : IComparer
	{
		// Token: 0x0600ACAF RID: 44207 RVA: 0x00457E00 File Offset: 0x00456000
		public int Compare(object xn1, object xn2)
		{
			int effectiveSequence = SequenceComparer.GetEffectiveSequence((DataNode)xn1);
			int effectiveSequence2 = SequenceComparer.GetEffectiveSequence((DataNode)xn2);
			if (effectiveSequence < effectiveSequence2)
			{
				return -1;
			}
			if (effectiveSequence > effectiveSequence2)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x0600ACB0 RID: 44208 RVA: 0x00457E34 File Offset: 0x00456034
		private static int GetEffectiveSequence(DataNode xnChild)
		{
			int num = int.MaxValue;
			string text = null;
			if (xnChild.Attributes != null && xnChild.Attributes["Sequence"] != null)
			{
				text = xnChild.Attributes["Sequence"].Value;
			}
			if (!int.TryParse(text, out num))
			{
				num = int.MaxValue;
			}
			return num;
		}

		// Token: 0x1700342D RID: 13357
		// (get) Token: 0x0600ACB1 RID: 44209 RVA: 0x00457E8A File Offset: 0x0045608A
		public static SequenceComparer Instance
		{
			get
			{
				if (SequenceComparer._instance == null)
				{
					SequenceComparer._instance = new SequenceComparer();
				}
				return SequenceComparer._instance;
			}
		}

		// Token: 0x0400632B RID: 25387
		private static SequenceComparer _instance;
	}
}
