using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Windows.Forms;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class LabelImage : LayoutsPageBase
{
	private const int dxpInch = 96;

	private const int dypInch = 96;

	private const int dxpBorder = 12;

	public static string ParamPolicy => "policy";

	public static string ParamListID => "ListID";

	public static string ParamContentTypeID => "CTID";

	protected override void OnLoad(EventArgs e)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		Image image = null;
		SPWeb contextWeb = SPControl.GetContextWeb(((System.Web.UI.Control)(object)this).Context);
		SPFieldCollection fields = null;
		string strPolicy = ((System.Web.UI.Control)(object)this).Page.Request.Params.Get(ParamPolicy);
		string text = ((System.Web.UI.Control)(object)this).Page.Request.Params.Get(ParamListID);
		string text2 = ((System.Web.UI.Control)(object)this).Page.Request.Params.Get(ParamContentTypeID);
		if (!string.IsNullOrEmpty(text2))
		{
			SPContentTypeId val = default(SPContentTypeId);
			((SPContentTypeId)(ref val))._002Ector(text2);
			SPContentType val2 = null;
			if (!string.IsNullOrEmpty(text))
			{
				Guid guid = new Guid(text);
				SPList val3 = contextWeb.Lists[guid];
				if (val3 != null)
				{
					val2 = val3.ContentTypes[val];
				}
			}
			else
			{
				val2 = contextWeb.ContentTypes[val];
			}
			fields = ((val2 != null) ? val2.Fields : null);
		}
		image = GetLabelImage(strPolicy, fields);
		if (image == null)
		{
			((Page)this).Response.StatusCode = 400;
			return;
		}
		((Page)this).Response.ContentType = "image/gif";
		image.Save(((Page)this).Response.OutputStream, ImageFormat.Gif);
	}

	private Image GetLabelImage(string strPolicy, SPFieldCollection fields)
	{
		Image result = null;
		if (!string.IsNullOrEmpty(strPolicy))
		{
			PolicyLabel.Configuration configuration = PolicyLabel.ConfigurationFromPolicy(strPolicy);
			int num = (int)(configuration.width * 96.0);
			int num2 = (int)(configuration.height * 96.0);
			Bitmap bitmap = new Bitmap(num, num2);
			Graphics graphics = Graphics.FromImage(bitmap);
			SolidBrush solidBrush = new SolidBrush(Color.Black);
			Font font = null;
			RectangleF rectangleF = new RectangleF(-num, -num2, 3 * num, 3 * num2);
			StringFormat stringFormat = new StringFormat();
			stringFormat.FormatFlags = StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap;
			stringFormat.LineAlignment = StringAlignment.Center;
			if (SPControl.GetContextWeb(((System.Web.UI.Control)(object)this).Context).RegionalSettings.IsUIRightToLeft)
			{
				stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
			}
			if (configuration.justification == PolicyLabel.Justification.Left)
			{
				stringFormat.Alignment = StringAlignment.Near;
				rectangleF = new RectangleF(12f, -num2, num - 24, 3 * num2);
			}
			else if (configuration.justification == PolicyLabel.Justification.Right)
			{
				stringFormat.Alignment = StringAlignment.Far;
				rectangleF = new RectangleF(-num, -num2, 2 * num - 12, 3 * num2);
			}
			else
			{
				stringFormat.Alignment = StringAlignment.Center;
			}
			try
			{
				if (configuration.fontName != null)
				{
					font = new Font(configuration.fontName, configuration.fontSize, (FontStyle)configuration.fontStyle, GraphicsUnit.Point);
				}
			}
			catch
			{
			}
			if (font == null)
			{
				font = new Font(SystemInformation.MenuFont.Name, configuration.fontSize, (FontStyle)configuration.fontStyle, GraphicsUnit.Point);
			}
			graphics.FillRectangle(Brushes.White, 0, 0, num, num2);
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			if (configuration.segments != null)
			{
				int num3 = 0;
				for (int i = 0; i < configuration.segments.Length; i++)
				{
					if (configuration.segments[i].type == PolicyLabel.ConfigurationSegmentType.Metadata)
					{
						string value = null;
						try
						{
							value = ((fields == null) ? null : fields.GetField(HttpUtility.HtmlDecode(configuration.segments[i].content)).Title);
						}
						catch
						{
						}
						if (string.IsNullOrEmpty(value))
						{
							value = HttpUtility.HtmlDecode(configuration.segments[i].content);
						}
						num3 = stringBuilder.Length;
						stringBuilder.Append("{");
						stringBuilder.Append(value);
						stringBuilder.Append("}");
						arrayList.Add(new CharacterRange(num3, stringBuilder.Length - num3));
					}
					else
					{
						num3 = stringBuilder.Length;
						stringBuilder.Append(HttpUtility.HtmlDecode(configuration.segments[i].content));
						stringBuilder.Replace("\\n", "\n", num3, stringBuilder.Length - num3);
						stringBuilder.Replace("\\t", "    ", num3, stringBuilder.Length - num3);
					}
				}
			}
			if (stringBuilder.Length > 0)
			{
				string text = stringBuilder.ToString();
				string[] array = text.Split('\n');
				rectangleF.Y -= (float)font.Height * (float)(array.Length - 1) / 2f;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].Length > 0)
					{
						for (num5 = num4; num5 < arrayList.Count && ((CharacterRange)arrayList[num5]).First <= num6 + array[j].Length; num5++)
						{
						}
						num5 -= num4;
						CharacterRange[] array2 = new CharacterRange[num5];
						for (int k = 0; k < num5; k++)
						{
							ref CharacterRange reference = ref array2[k];
							reference = (CharacterRange)arrayList[num4 + k];
							array2[k].First -= num6;
						}
						num4 += num5;
						stringFormat.SetMeasurableCharacterRanges(array2);
						graphics.DrawString(array[j], font, solidBrush, rectangleF, stringFormat);
						Region[] array3 = graphics.MeasureCharacterRanges(array[j], font, rectangleF, stringFormat);
						Pen pen = new Pen(Color.FromArgb(0, 192, 0), 1f);
						int num7 = 2;
						Region[] array4 = array3;
						foreach (Region region in array4)
						{
							RectangleF bounds = region.GetBounds(graphics);
							int num8 = (int)bounds.Left;
							int num9 = (int)(bounds.Bottom - (float)(num7 / 2));
							int num10 = 1;
							int num11 = (int)(bounds.Width + 1f) / num7;
							Point[] array5 = new Point[num11];
							if (num11 > 0)
							{
								int num12 = 0;
								while (num12 < num11)
								{
									ref Point reference2 = ref array5[num12];
									reference2 = new Point(num8, num9);
									num12++;
									num8 += num7;
									num9 += num10 * num7;
									num10 *= -1;
								}
								graphics.DrawLines(pen, array5);
							}
						}
						pen.Dispose();
					}
					num6 += array[j].Length + 1;
					rectangleF.Y += font.Height;
				}
			}
			Pen pen2 = new Pen(Brushes.White, 12f);
			graphics.DrawRectangle(pen2, 0, 0, num, num2);
			graphics.Flush();
			result = bitmap;
			pen2.Dispose();
			solidBrush.Dispose();
			stringFormat.Dispose();
			font.Dispose();
		}
		return result;
	}
}
