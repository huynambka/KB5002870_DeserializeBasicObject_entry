using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022C2 RID: 8898
	internal static class GroupColorGenerator
	{
		// Token: 0x06015D7B RID: 89467 RVA: 0x0085E7BC File Offset: 0x0085C9BC
		internal static string CalculateGroupColor(string text)
		{
			string text2 = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GroupColor.CalculateGroupColor", TaggingUtilities.ReserveTag(18621394U), TaggingUtilities.ReserveTag(18621395U), TaggingUtilities.ReserveTag(18621396U), SPLogType.Engagement, null))
			{
				try
				{
					using (SHA256Cng sha256Cng = new SHA256Cng())
					{
						byte[] array = sha256Cng.ComputeHash(Encoding.Unicode.GetBytes(text));
						long num = (long)((ulong)BitConverter.ToUInt32(array, 0) % (ulong)((long)GroupColorGenerator.RandomColors.Length));
						Color color = GroupColorGenerator.RandomColors[(int)(checked((IntPtr)num))];
						text2 = ThemingColors.GetColorString(color, false);
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex.ToString(), null);
				}
			}
			return text2;
		}

		// Token: 0x0400E09E RID: 57502
		private static readonly Color[] RandomColors = new Color[]
		{
			Color.FromArgb(153, 180, 51),
			Color.FromArgb(107, 165, 231),
			Color.FromArgb(231, 115, 189),
			Color.FromArgb(0, 163, 0),
			Color.FromArgb(30, 113, 69),
			Color.FromArgb(255, 0, 151),
			Color.FromArgb(126, 56, 120),
			Color.FromArgb(96, 60, 186),
			Color.FromArgb(29, 29, 29),
			Color.FromArgb(0, 171, 169),
			Color.FromArgb(45, 137, 239),
			Color.FromArgb(43, 87, 151),
			Color.FromArgb(218, 83, 44),
			Color.FromArgb(185, 29, 71),
			Color.FromArgb(238, 17, 17)
		};
	}
}
