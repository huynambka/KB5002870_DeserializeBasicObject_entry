using System;
using System.Drawing;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021DD RID: 8669
	[Serializable]
	internal struct HslColor
	{
		// Token: 0x17006524 RID: 25892
		// (get) Token: 0x06015476 RID: 87158 RVA: 0x0083285C File Offset: 0x00830A5C
		// (set) Token: 0x06015477 RID: 87159 RVA: 0x00832864 File Offset: 0x00830A64
		public float Hue
		{
			get
			{
				return this.hue;
			}
			set
			{
				this.hue = ((value == -1f) ? (-1f) : Math.Min(1f, Math.Max(0f, value)));
			}
		}

		// Token: 0x17006525 RID: 25893
		// (get) Token: 0x06015478 RID: 87160 RVA: 0x00832890 File Offset: 0x00830A90
		// (set) Token: 0x06015479 RID: 87161 RVA: 0x00832898 File Offset: 0x00830A98
		public float Saturation
		{
			get
			{
				return this.saturation;
			}
			set
			{
				this.saturation = Math.Min(1f, Math.Max(0f, value));
			}
		}

		// Token: 0x17006526 RID: 25894
		// (get) Token: 0x0601547A RID: 87162 RVA: 0x008328B5 File Offset: 0x00830AB5
		// (set) Token: 0x0601547B RID: 87163 RVA: 0x008328BD File Offset: 0x00830ABD
		public float Luminance
		{
			get
			{
				return this.luminance;
			}
			set
			{
				this.luminance = Math.Min(1f, Math.Max(0f, value));
			}
		}

		// Token: 0x0601547C RID: 87164 RVA: 0x008328DA File Offset: 0x00830ADA
		public HslColor(float hue, float saturation, float luminance)
		{
			this = new HslColor(hue, saturation, luminance, byte.MaxValue);
		}

		// Token: 0x0601547D RID: 87165 RVA: 0x008328EA File Offset: 0x00830AEA
		private HslColor(float hue, float saturation, float luminance, byte alpha)
		{
			this.hue = 0f;
			this.saturation = 0f;
			this.luminance = 0f;
			this.alpha = alpha;
			this.Hue = hue;
			this.Saturation = saturation;
			this.Luminance = luminance;
		}

		// Token: 0x0601547E RID: 87166 RVA: 0x0083292C File Offset: 0x00830B2C
		public Color ToRgbColor()
		{
			float num;
			float num2;
			float num3;
			if (HslColor.FloatEquals(this.saturation, 0f))
			{
				num = this.luminance;
				num2 = this.luminance;
				num3 = this.luminance;
			}
			else
			{
				float num4;
				if (this.luminance <= 0.5f)
				{
					num4 = this.luminance * (1f + this.saturation);
				}
				else
				{
					num4 = this.luminance + this.saturation - this.luminance * this.saturation;
				}
				float num5 = 2f * this.luminance - num4;
				num = HslColor.HueToRgb(num5, num4, this.hue + 0.33333334f);
				num2 = HslColor.HueToRgb(num5, num4, this.hue);
				num3 = HslColor.HueToRgb(num5, num4, this.hue - 0.33333334f);
			}
			return Color.FromArgb((int)this.alpha, (int)(num * 255f), (int)(num2 * 255f), (int)(num3 * 255f));
		}

		// Token: 0x0601547F RID: 87167 RVA: 0x00832A14 File Offset: 0x00830C14
		private static float HueToRgb(float m1, float m2, float hue)
		{
			if (hue < 0f)
			{
				hue += 1f;
			}
			if (hue > 1f)
			{
				hue -= 1f;
			}
			if (6f * hue < 1f)
			{
				return m1 + (m2 - m1) * hue * 6f;
			}
			if (2f * hue < 1f)
			{
				return m2;
			}
			if (3f * hue < 2f)
			{
				return m1 + (m2 - m1) * (0.6666667f - hue) * 6f;
			}
			return m1;
		}

		// Token: 0x06015480 RID: 87168 RVA: 0x00832A94 File Offset: 0x00830C94
		public static HslColor FromRgbColor(Color color)
		{
			float num = (float)color.R / 255f;
			float num2 = (float)color.G / 255f;
			float num3 = (float)color.B / 255f;
			float num4 = Math.Max(Math.Max(num, num2), num3);
			float num5 = Math.Min(Math.Min(num, num2), num3);
			float num6 = (num4 + num5) / 2f;
			float num7;
			float num8;
			if (HslColor.FloatEquals(num4, num5))
			{
				num7 = 0f;
				num8 = -1f;
			}
			else
			{
				float num9 = num4 - num5;
				float num10 = num4 + num5;
				if (num6 <= 0.5f)
				{
					num7 = num9 / num10;
				}
				else
				{
					num7 = num9 / (2f - num10);
				}
				float num11 = (num4 - num) * 0.16666667f / num9;
				float num12 = (num4 - num2) * 0.16666667f / num9;
				float num13 = (num4 - num3) * 0.16666667f / num9;
				if (HslColor.FloatEquals(num, num4))
				{
					num8 = num13 - num12;
				}
				else if (HslColor.FloatEquals(num2, num4))
				{
					num8 = 0.33333334f + num11 - num13;
				}
				else
				{
					num8 = 0.6666667f + num12 - num11;
				}
				if (num8 < 0f)
				{
					num8 += 1f;
				}
				if (num8 > 1f)
				{
					num8 -= 1f;
				}
			}
			return new HslColor(num8, num7, num6, color.A);
		}

		// Token: 0x06015481 RID: 87169 RVA: 0x00832BD9 File Offset: 0x00830DD9
		public static bool FloatEquals(float n1, float n2)
		{
			return Math.Abs(n1 - n2) < 3E-45f;
		}

		// Token: 0x06015482 RID: 87170 RVA: 0x00832BEA File Offset: 0x00830DEA
		public static int GetLuminance(Color color)
		{
			return ((int)color.R * 13927 + (int)color.G * 46885 + (int)color.B * 4725) / 65536;
		}

		// Token: 0x06015483 RID: 87171 RVA: 0x00832C1B File Offset: 0x00830E1B
		public void Lighten(float factor)
		{
			this.Luminance = this.Luminance * factor + (1f - factor);
		}

		// Token: 0x06015484 RID: 87172 RVA: 0x00832C33 File Offset: 0x00830E33
		public void Darken(float factor)
		{
			this.Luminance *= factor;
		}

		// Token: 0x0400DD11 RID: 56593
		public const int MaxRgb = 255;

		// Token: 0x0400DD12 RID: 56594
		private float hue;

		// Token: 0x0400DD13 RID: 56595
		private float saturation;

		// Token: 0x0400DD14 RID: 56596
		private float luminance;

		// Token: 0x0400DD15 RID: 56597
		private byte alpha;

		// Token: 0x0400DD16 RID: 56598
		public static readonly HslColor Black = new HslColor(0.6666667f, 0f, 0f);

		// Token: 0x0400DD17 RID: 56599
		public static readonly HslColor White = new HslColor(0.6666667f, 0f, 1f);
	}
}
