using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal static class GroupColorGenerator
{
	private static readonly Color[] RandomColors = new Color[15]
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

	internal static string CalculateGroupColor(string text)
	{
		string result = null;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupColor.CalculateGroupColor", TaggingUtilities.ReserveTag(18621394u), TaggingUtilities.ReserveTag(18621395u), TaggingUtilities.ReserveTag(18621396u)))
		{
			try
			{
				using (SHA256Cng sHA256Cng = new SHA256Cng())
				{
					byte[] value = sHA256Cng.ComputeHash(Encoding.Unicode.GetBytes(text));
					long num = BitConverter.ToUInt32(value, 0) % RandomColors.Length;
					Color c = RandomColors[num];
					result = ThemingColors.GetColorString(c, crunch: false);
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex.ToString());
			}
		}
		return result;
	}
}
