using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C27 RID: 7207
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class GanttBarStyle : IJsonSerializable
	{
		// Token: 0x17005712 RID: 22290
		// (get) Token: 0x06011DA8 RID: 73128 RVA: 0x006E508B File Offset: 0x006E328B
		// (set) Token: 0x06011DA9 RID: 73129 RVA: 0x006E5093 File Offset: 0x006E3293
		internal object ID { get; private set; }

		// Token: 0x06011DAA RID: 73130 RVA: 0x006E509C File Offset: 0x006E329C
		public GanttBarStyle(object id, BarShape shape, Color color, BarPattern pattern, BarEndShape barStartShape, Color barStartShapeColor, BarShapePattern barStartPattern, BarEndShape barEndShape, Color barEndShapeColor, BarShapePattern barEndPattern, string startFieldName, string endFieldName, int linkPriority)
		{
			this.ID = id;
			this._shape = shape;
			this._color = color;
			this._pattern = pattern;
			this._barStartShape = barStartShape;
			this._barStartShapeColor = barStartShapeColor;
			this._barStartPattern = barStartPattern;
			this._barEndShape = barEndShape;
			this._barEndShapeColor = barEndShapeColor;
			this._barEndPattern = barEndPattern;
			this._startFieldName = startFieldName;
			this._endFieldName = endFieldName;
			this._linkPriority = linkPriority;
		}

		// Token: 0x06011DAB RID: 73131 RVA: 0x006E5114 File Offset: 0x006E3314
		private string SerializeColor(Color c)
		{
			return "#" + (c.ToArgb() & 16777215).ToString("X6", CultureInfo.InvariantCulture);
		}

		// Token: 0x06011DAC RID: 73132 RVA: 0x006E514C File Offset: 0x006E334C
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public string ToJson(Serializer s)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "startField", this._startFieldName },
				{ "endField", this._endFieldName },
				{ "linkPriority", this._linkPriority },
				{ "shape", this._shape },
				{
					"color",
					this.SerializeColor(this._color)
				},
				{ "pattern", this._pattern },
				{
					"start",
					new Dictionary<string, object>
					{
						{ "shape", this._barStartShape },
						{
							"color",
							this.SerializeColor(this._barStartShapeColor)
						},
						{ "pattern", this._barStartPattern }
					}
				},
				{
					"end",
					new Dictionary<string, object>
					{
						{ "shape", this._barEndShape },
						{
							"color",
							this.SerializeColor(this._barEndShapeColor)
						},
						{ "pattern", this._barEndPattern }
					}
				}
			};
			return ((s != null) ? s : Serializer.Shared).SerializeToJson(dictionary);
		}

		// Token: 0x0400BAED RID: 47853
		private BarShape _shape;

		// Token: 0x0400BAEE RID: 47854
		private Color _color;

		// Token: 0x0400BAEF RID: 47855
		private BarPattern _pattern;

		// Token: 0x0400BAF0 RID: 47856
		private BarEndShape _barStartShape;

		// Token: 0x0400BAF1 RID: 47857
		private Color _barStartShapeColor;

		// Token: 0x0400BAF2 RID: 47858
		private BarShapePattern _barStartPattern;

		// Token: 0x0400BAF3 RID: 47859
		private BarEndShape _barEndShape;

		// Token: 0x0400BAF4 RID: 47860
		private Color _barEndShapeColor;

		// Token: 0x0400BAF5 RID: 47861
		private BarShapePattern _barEndPattern;

		// Token: 0x0400BAF6 RID: 47862
		private string _startFieldName;

		// Token: 0x0400BAF7 RID: 47863
		private string _endFieldName;

		// Token: 0x0400BAF8 RID: 47864
		private int _linkPriority;
	}
}
