using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class ShapeMarshal : ObjectMarshalData
{
	private VisioObjMarshal baseObj;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string displayName;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string shapeType;

	[MarshalAs(UnmanagedType.I4)]
	private int masterId;

	[MarshalAs(UnmanagedType.I4)]
	private int masterShapeId;

	[MarshalAs(UnmanagedType.I1)]
	private bool ignoredByServer;

	[MarshalAs(UnmanagedType.I1)]
	private bool shouldHideText;

	private RichTextStreamMarshal textObj;

	internal ShapeMarshal(Shape shape)
	{
		baseObj = new VisioObjMarshal(shape);
		masterId = (masterShapeId = -1);
		checked
		{
			if (shape.Prototype != null && shape.Prototype.GetTypeCode() == VObject.TypeCode.Master)
			{
				masterId = (int)shape.Prototype.ID;
			}
			else if (shape.Prototype != null && shape.Prototype.GetTypeCode() == VObject.TypeCode.Shape)
			{
				if (shape.Prototype.Parent is Master)
				{
					masterId = (int)shape.Prototype.Parent.ID;
				}
				else
				{
					masterShapeId = (int)shape.Prototype.ID;
					if (masterShapeId >= 0 && shape.Parent != null && shape.Parent.Prototype != null)
					{
						Master masterBy = Helper.GetMasterBy(shape.Parent.Prototype);
						if (masterBy != null)
						{
							masterId = (int)masterBy.ID;
						}
					}
				}
			}
			shapeType = shape.ShapeType.ToString();
			displayName = shape.DisplayName;
			ignoredByServer = shape.IgnoredByServer;
			shouldHideText = shape.ShouldHideText;
			if (shape.RichText != null)
			{
				textObj = new RichTextStreamMarshal(shape);
			}
			else
			{
				textObj = new RichTextStreamMarshal();
			}
		}
	}

	protected override void DisposeObject()
	{
		baseObj.Dispose();
	}
}
