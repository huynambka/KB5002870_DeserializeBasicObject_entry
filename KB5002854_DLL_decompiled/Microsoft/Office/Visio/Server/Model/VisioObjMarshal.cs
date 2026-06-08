using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class VisioObjMarshal : ObjectMarshalData
{
	private VisioObjAttrsMarshal attrs;

	private int numShapes;

	private IntPtr shapesPtr;

	private SheetMarshal sheetData;

	internal VisioObjMarshal(PageBase pageBase)
	{
		attrs = new VisioObjAttrsMarshal(pageBase);
		numShapes = ((pageBase.Shapes != null) ? pageBase.Shapes.Count : 0);
		if (numShapes > 0)
		{
			ShapeMarshal[] array = new ShapeMarshal[numShapes];
			for (int i = 0; i < numShapes; i = checked(i + 1))
			{
				array[i] = new ShapeMarshal(pageBase.Shapes[i]);
			}
			InitShapes(array);
		}
		SheetMarshaller sheetMarshaller = new SheetMarshaller();
		SheetMarshalHelper.ProcessEntry(pageBase.ValueEntry, sheetMarshaller);
		sheetData = sheetMarshaller.MarshalData();
	}

	internal VisioObjMarshal(Shape shape)
	{
		attrs = new VisioObjAttrsMarshal(shape);
		numShapes = ((shape.Shapes != null) ? shape.Shapes.Count : 0);
		if (numShapes > 0)
		{
			ShapeMarshal[] array = new ShapeMarshal[numShapes];
			for (int i = 0; i < numShapes; i = checked(i + 1))
			{
				array[i] = new ShapeMarshal(shape.Shapes[i]);
			}
			InitShapes(array);
		}
		SheetMarshaller sheetMarshaller = new SheetMarshaller();
		SheetMarshalHelper.ProcessEntry(shape.ValueEntry, sheetMarshaller);
		sheetData = sheetMarshaller.MarshalData();
	}

	internal void InitShapes(ShapeMarshal[] shapeMarshal)
	{
		checked
		{
			if (numShapes > 0)
			{
				int num = Marshal.SizeOf((object)shapeMarshal[0]);
				shapesPtr = Marshal.AllocHGlobal(num * numShapes);
				for (int i = 0; i < numShapes; i++)
				{
					Marshal.StructureToPtr((object)shapeMarshal[i], new IntPtr(shapesPtr.ToInt64() + i * num), fDeleteOld: false);
				}
			}
		}
	}

	protected override void DisposeObject()
	{
		if (shapesPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(shapesPtr);
			shapesPtr = IntPtr.Zero;
		}
		if (sheetData != null)
		{
			sheetData.Dispose();
		}
	}
}
