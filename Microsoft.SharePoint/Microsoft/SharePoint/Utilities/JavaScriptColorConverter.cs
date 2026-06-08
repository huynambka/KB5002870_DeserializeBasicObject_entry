using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Web.Script.Serialization;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002C49 RID: 11337
	internal class JavaScriptColorConverter : JavaScriptConverter
	{
		// Token: 0x0601B4B4 RID: 111796 RVA: 0x0096157D File Offset: 0x0095F77D
		public JavaScriptColorConverter(bool rgbaOnly = false)
		{
			this.rgbaOnly = rgbaOnly;
		}

		// Token: 0x17008A8C RID: 35468
		// (get) Token: 0x0601B4B5 RID: 111797 RVA: 0x0096158C File Offset: 0x0095F78C
		public override IEnumerable<Type> SupportedTypes
		{
			get
			{
				return new Type[] { typeof(Color) };
			}
		}

		// Token: 0x0601B4B6 RID: 111798 RVA: 0x009615B0 File Offset: 0x0095F7B0
		public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
		{
			Color color = ((obj == null) ? Color.Empty : ((Color)obj));
			Dictionary<string, object> dictionary = new Dictionary<string, object>(5);
			if (color != Color.Empty)
			{
				dictionary["A"] = color.A;
				dictionary["R"] = color.R;
				dictionary["G"] = color.G;
				dictionary["B"] = color.B;
				if (!this.rgbaOnly)
				{
					dictionary["HtmlColor"] = ColorTranslator.ToHtml(color);
					dictionary["ScreenName"] = ThemeColor.GetScreenNameForColor(color, CultureInfo.CurrentUICulture);
				}
			}
			return dictionary;
		}

		// Token: 0x0601B4B7 RID: 111799 RVA: 0x00961674 File Offset: 0x0095F874
		public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
		{
			object obj = null;
			if (type == typeof(Color))
			{
				obj = Color.FromArgb((int)dictionary["A"], (int)dictionary["R"], (int)dictionary["G"], (int)dictionary["B"]);
			}
			return obj;
		}

		// Token: 0x04011FAC RID: 73644
		private bool rgbaOnly;
	}
}
