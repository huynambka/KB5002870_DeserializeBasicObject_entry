using System;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal class LineEnd
{
	internal struct MarkerSegment
	{
		internal DrawCmd.TypeCode CmdType;

		internal float X;

		internal float Y;

		internal float Argument;

		internal MarkerSegment(DrawCmd.TypeCode cmdType, float x, float y, float argument)
		{
			CmdType = cmdType;
			X = x;
			Y = y;
			Argument = argument;
		}
	}

	internal struct MarkerTransform
	{
		internal bool NoFlip;

		internal bool UprightOnPage;

		internal float Scale;

		internal float Width;

		internal float Height;

		internal float PinXLoc;

		internal float PinYLoc;

		internal int NumberSegments;

		internal float Setback;

		internal MarkerTransform(bool noFlip, bool uprightOnPage, float scale, float width, float height, float pinXLoc, float pinYLoc, int numberSegments, float setback)
		{
			NoFlip = noFlip;
			UprightOnPage = uprightOnPage;
			Scale = scale;
			Width = width;
			Height = height;
			PinXLoc = pinXLoc;
			PinYLoc = pinYLoc;
			NumberSegments = numberSegments;
			Setback = setback;
		}
	}

	internal const int NumberOfMarker = 45;

	internal const int NumberOfMarkerSize = 7;

	internal const float IndentBow = 0.2361f;

	internal const float ReducedFletchTanBow = 0.23f;

	internal const float OutdentBow = 0.2361f;

	internal const float DefaultMarkerScale = 1f;

	internal const float NoPenFudge = 0.05f;

	internal const float FletchTanBow = 0.263932f;

	internal const float FletchBow = 0.2f;

	internal static float[] markerSizeTable = new float[7] { 0.04f, 0.05f, 0.07f, 0.09f, 0.11f, 0.25f, 0.5f };

	internal static MarkerSegment[] Open90Arrow = new MarkerSegment[3]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 2f, 0f)
	};

	internal static MarkerSegment[] Filled90Arrow = new MarkerSegment[4]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 2f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 2f, 0f)
	};

	internal static MarkerSegment[] OpenSharpArrow = new MarkerSegment[3]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 2f, 0f)
	};

	internal static MarkerSegment[] FilledSharpArrow = new MarkerSegment[4]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 2f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 2f, 0f)
	};

	internal static MarkerSegment[] IndentedFilledArrow = new MarkerSegment[4]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 2f, 1f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0f, 2f, 0.2361f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 1f, 0f)
	};

	internal static MarkerSegment[] OutdentedFilledArrow = new MarkerSegment[4]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0.2361f, 2f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2.2361f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0.2361f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0.2361f, 2f, -0.2361f)
	};

	internal static MarkerSegment[] OpenFletch = new MarkerSegment[3]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 2f, 1f, -0.263932f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0f, 2f, -0.263932f)
	};

	internal static MarkerSegment[] FilledFletch = new MarkerSegment[4]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 2f, 1f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0f, 0f, 0.23f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0f, 2f, 0.2361f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 2f, 1f, 0.23f)
	};

	internal static MarkerSegment[] DimensionLine = new MarkerSegment[2]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 1f, 0f)
	};

	internal static MarkerSegment[] FilledDot = new MarkerSegment[3]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0.5f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 1f, 0.5f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0f, 0.5f, 0.5f)
	};

	internal static MarkerSegment[] FilledSquare = new MarkerSegment[5]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f)
	};

	internal static MarkerSegment[] OpenASMEArrow = new MarkerSegment[3]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 3f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 2f, 0f)
	};

	internal static MarkerSegment[] FilledASMEArrow = new MarkerSegment[4]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 2f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 3f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 2f, 0f)
	};

	internal static MarkerSegment[] ClosedASMEArrow = new MarkerSegment[4]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 3f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 2f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f)
	};

	internal static MarkerSegment[] Closed90Arrow = new MarkerSegment[4]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 2f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f)
	};

	internal static MarkerSegment[] ClosedSharpArrow = new MarkerSegment[4]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 2f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f)
	};

	internal static MarkerSegment[] IndentedClosedArrow = new MarkerSegment[4]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 2f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0f, 0f, -0.2361f)
	};

	internal static MarkerSegment[] OutdentedClosedArrow = new MarkerSegment[4]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0.2361f, 0f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2.2361f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0.2361f, 2f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0.2361f, 0f, 0.2361f)
	};

	internal static MarkerSegment[] ClosedFletch = new MarkerSegment[4]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 2f, 1f, -0.263932f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0f, 2f, -0.263932f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0f, 0f, -0.2361f)
	};

	internal static MarkerSegment[] ClosedDot = new MarkerSegment[3]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0.5f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 1f, 0.5f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0f, 0.5f, 0.5f)
	};

	internal static MarkerSegment[] ClosedSquare = new MarkerSegment[5]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f)
	};

	internal static MarkerSegment[] Diamond = new MarkerSegment[5]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0.75f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1.5f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 3f, 0.75f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1.5f, 1.5f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0.75f, 0f)
	};

	internal static MarkerSegment[] BackSlash = new MarkerSegment[2]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 0f, 0f)
	};

	internal static MarkerSegment[] OpenOneDash = new MarkerSegment[2]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f)
	};

	internal static MarkerSegment[] OpenTwoDash = new MarkerSegment[4]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 0.5f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0.5f, 0f, 0f)
	};

	internal static MarkerSegment[] OpenThreeDash = new MarkerSegment[6]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 0.5f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0.5f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 1f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 0f, 0f)
	};

	internal static MarkerSegment[] Fork = new MarkerSegment[6]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0.5f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 0.5f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0.5f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0.5f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 0f, 0f)
	};

	internal static MarkerSegment[] DashFork = new MarkerSegment[8]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 0.5f, 0.5f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1.5f, 0.5f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 0.5f, 0.5f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1.5f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 0.5f, 0.5f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1.5f, 0f, 0f)
	};

	internal static MarkerSegment[] ClosedFork = new MarkerSegment[9]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 1f, 0.5f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0f, 0.5f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 1f, 0.5f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 1f, 0.5f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 0.5f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 1f, 0.5f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 1f, 0.5f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 0f, 0f)
	};

	internal static MarkerSegment[] ClosedPlus = new MarkerSegment[6]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 1f, 0.5f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0f, 0.5f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 1f, 0.5f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 0.5f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 1.5f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1.5f, 0f, 0f)
	};

	internal static MarkerSegment[] ClosedOneDash = new MarkerSegment[5]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 1.5f, 0.5f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0.5f, 0.5f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 1.5f, 0.5f, 0.5f)
	};

	internal static MarkerSegment[] ClosedTwoDash = new MarkerSegment[7]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 0.5f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0.5f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 2f, 0.5f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 1f, 0.5f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 2f, 0.5f, 0.5f)
	};

	internal static MarkerSegment[] ClosedThreeDash = new MarkerSegment[9]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 0.5f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0.5f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 1f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 2.5f, 0.5f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 1.5f, 0.5f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 2.5f, 0.5f, 0.5f)
	};

	internal static MarkerSegment[] ClosedDiamond = new MarkerSegment[8]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0.75f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1.5f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 3f, 0.75f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1.5f, 1.5f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0.75f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 4f, 0.75f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 3f, 0.75f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 4f, 0.75f, 0.5f)
	};

	internal static MarkerSegment[] FilledOneDash = new MarkerSegment[5]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 1.55f, 0.5f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0.45f, 0.5f, 0.55f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 1.55f, 0.5f, 0.55f)
	};

	internal static MarkerSegment[] FilledTwoDash = new MarkerSegment[7]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 0.5f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0.5f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 2.05f, 0.5f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0.95f, 0.5f, 0.55f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 2.05f, 0.5f, 0.55f)
	};

	internal static MarkerSegment[] FilledThreeDash = new MarkerSegment[9]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 0.5f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0.5f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 1f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 2.55f, 0.5f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 1.45f, 0.5f, 0.55f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 2.55f, 0.5f, 0.55f)
	};

	internal static MarkerSegment[] FilledDiamond = new MarkerSegment[8]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0.75f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1.5f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 3f, 0.75f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1.5f, 1.5f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0.75f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 4f, 0.75f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 3f, 0.75f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 4f, 0.75f, 0.5f)
	};

	internal static MarkerSegment[] FilledDoubleArrow = new MarkerSegment[8]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 2f, 1f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 2f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 4f, 1f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 2f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 4f, 1f, 0f)
	};

	internal static MarkerSegment[] ClosedDoubleArrow = new MarkerSegment[8]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 2f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 2f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 4f, 1f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 2f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 4f, 1f, 0f)
	};

	internal static MarkerSegment[] ClosedNoDash = new MarkerSegment[3]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0.5f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 1f, 0.5f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0f, 0.5f, 0.5f)
	};

	internal static MarkerSegment[] FilledNoDash = new MarkerSegment[3]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0.5f, 1f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 1f, 0.5f, 0.5f),
		new MarkerSegment(DrawCmd.TypeCode.Arc, 0f, 0.5f, 0.5f)
	};

	internal static MarkerSegment[] OpenDoubleArrow = new MarkerSegment[6]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 2f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 2f, 2f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 4f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 2f, 0f, 0f)
	};

	internal static MarkerSegment[] OpenArrowSingleDash = new MarkerSegment[5]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 1f, 2f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 3f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0.25f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 1.75f, 0f)
	};

	internal static MarkerSegment[] OpenDoubleArrowSingleDash = new MarkerSegment[8]
	{
		new MarkerSegment(DrawCmd.TypeCode.Move, 3f, 2f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 5f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 3f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 1f, 2f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 3f, 1f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 1f, 0f, 0f),
		new MarkerSegment(DrawCmd.TypeCode.Move, 0f, 0.25f, -1f),
		new MarkerSegment(DrawCmd.TypeCode.Line, 0f, 1.75f, 0f)
	};

	internal static MarkerSegment[][] markerTable = new MarkerSegment[46][]
	{
		null, Open90Arrow, Filled90Arrow, OpenSharpArrow, FilledSharpArrow, IndentedFilledArrow, OutdentedFilledArrow, OpenFletch, FilledFletch, DimensionLine,
		FilledDot, FilledSquare, OpenASMEArrow, FilledASMEArrow, ClosedASMEArrow, Closed90Arrow, ClosedSharpArrow, IndentedClosedArrow, OutdentedClosedArrow, ClosedFletch,
		ClosedDot, ClosedSquare, Diamond, BackSlash, OpenOneDash, OpenTwoDash, OpenThreeDash, Fork, DashFork, ClosedFork,
		ClosedPlus, ClosedOneDash, ClosedTwoDash, ClosedThreeDash, ClosedDiamond, FilledOneDash, FilledTwoDash, FilledThreeDash, FilledDiamond, FilledDoubleArrow,
		ClosedDoubleArrow, ClosedNoDash, FilledNoDash, OpenDoubleArrow, OpenArrowSingleDash, OpenDoubleArrowSingleDash
	};

	internal static MarkerTransform[] markerTransformTable = new MarkerTransform[46]
	{
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 1f, 1f, 1f, 1f, 1, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 1f, 2f, 1f, 1f, 3, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 1f, 2f, 1f, 1f, 4, 1f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 2f, 2f, 2f, 1f, 3, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 2f, 2f, 2f, 1f, 4, 1.75f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 2f, 2f, 2f, 1f, 4, 1.5139f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 2.2361f, 2f, 2.2361f, 1f, 4, 1.9861f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 2f, 2f, 2f, 1f, 3, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 2f, 2f, 2f, 1f, 4, 1.55f),
		new MarkerTransform(noFlip: true, uprightOnPage: false, 1f, 1f, 1f, 0.5f, 0.5f, 2, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 1f, 1f, 0.5f, 0.5f, 3, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: true, 1f, 1f, 1f, 0.5f, 0.5f, 5, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 3f, 2f, 3f, 1f, 3, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 3f, 2f, 3f, 1f, 4, 2.75f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 3f, 2f, 3f, 1f, 4, 3f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 1f, 2f, 1f, 1f, 4, 1f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 2f, 2f, 2f, 1f, 4, 2f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 2f, 2f, 2f, 1f, 4, 1.7639f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 2f, 2f, 2f, 1f, 4, 2.2361f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 2f, 2f, 2f, 1f, 4, 1.8f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 1f, 1f, 0.5f, 0.5f, 3, 0.5f),
		new MarkerTransform(noFlip: false, uprightOnPage: true, 1.5f, 1f, 1f, 0.5f, 0.5f, 5, 0.5f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 3f, 1.5f, 3f, 0.75f, 5, 2.9f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 2f, 1.5f, 1f, 1.5f, 0.5f, 2, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 1f, 1f, 1f, 0.5f, 2, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 1.5f, 1f, 1.5f, 0.5f, 4, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 2f, 1f, 2f, 0.5f, 6, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 1f, 1f, 1f, 0.5f, 6, 1f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 1.5f, 1f, 1.5f, 0.5f, 8, 1f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 2f, 1f, 2f, 0.5f, 9, 2f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 2f, 1f, 2f, 0.5f, 6, 2f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 1.5f, 1f, 1.5f, 0.5f, 5, 1f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 2f, 1f, 2f, 0.5f, 7, 1f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 2.5f, 1f, 2.5f, 0.5f, 9, 1f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 4f, 1.5f, 4f, 0.75f, 8, 3.9f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 1.5f, 1f, 1.5f, 0.5f, 5, 1f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 2f, 1f, 2f, 0.5f, 7, 1f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 2.5f, 1f, 2.5f, 0.5f, 9, 1f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 4f, 1.5f, 4f, 0.75f, 8, 3.9f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 4f, 2f, 4f, 1f, 8, 3.75f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 4f, 2f, 4f, 1f, 8, 4f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1.5f, 1f, 1f, 1f, 0.5f, 3, 1f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 1f, 1f, 1f, 0.5f, 3, 0.5f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 4f, 2f, 4f, 1f, 6, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 3f, 2f, 3f, 1f, 5, 0f),
		new MarkerTransform(noFlip: false, uprightOnPage: false, 1f, 5f, 2f, 5f, 1f, 8, 0f)
	};

	internal static void Translate(int index, int markerSizeIndex, PathUsageType lineEndType, float lineWeight, Point2D controllingPoint, float controllingAngle, Color lineColor, FigureStyle outlineFigureStyle, FigureStyle fillFigureStyle, RenderingContext context, ref DrawCmdList cmdsFromLineEnd, ref Matrix transformFromLineEnd, ref GroupShapeBuilder lineEndOutlineGSB, ref GroupShapeBuilder lineEndFillGSB)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected O, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		if (index <= 0 || index > 45 || markerSizeIndex < 0)
		{
			Logger.Current.LogMessageTag(1446666u, LogCategory.RDM, LogTraceLevel.Medium, "Invalid marker variables. index {0}. markerSizeIndex {1}. Is throwing an exception now.", index, markerSizeIndex);
			throw new ArgumentException(null, "index");
		}
		if (markerSizeIndex >= 7)
		{
			markerSizeIndex = 6;
		}
		int currentPosition = -1;
		bool isFill = false;
		MarkerSegment[] segments = markerTable[index];
		RenderingPath renderingPath = new RenderingPath(lineEndType, context, cmdsFromLineEnd);
		int nextStartPosition;
		int endPosition;
		while (GetNextGeometry(segments, currentPosition, out nextStartPosition, out endPosition, out isFill))
		{
			DrawCmdList drawCmdList = Convert(markerTable[index], nextStartPosition, endPosition);
			if (drawCmdList != null)
			{
				renderingPath.TranslateBuiltinSegment(drawCmdList, isFill);
			}
			currentPosition = endPosition;
		}
		Matrix builtinArrowTransform = GetBuiltinArrowTransform(markerTransformTable[index], markerSizeTable[markerSizeIndex], lineWeight, controllingPoint, controllingAngle, context);
		transformFromLineEnd.SetMatrixInternal(builtinArrowTransform.M11, builtinArrowTransform.M12, builtinArrowTransform.M21, builtinArrowTransform.M22, builtinArrowTransform.OffsetX, builtinArrowTransform.OffsetY);
		Matrix9A builtinArrowLayoutTransform = RenderingPath.GetBuiltinArrowLayoutTransform(builtinArrowTransform);
		if (!renderingPath.FillPath.IsEmpty)
		{
			FigureStyle val = fillFigureStyle;
			if (val == null)
			{
				val = new FigureStyle();
				val.SetSolidFill(lineColor);
			}
			if (lineEndFillGSB == null)
			{
				lineEndFillGSB = new GroupShapeBuilder();
			}
			lineEndFillGSB.Add((ShapeBuilder)(object)RenderingPath.CreateFigureShapeBuilder(renderingPath.FillPath, val, builtinArrowLayoutTransform));
		}
		if (!renderingPath.OutlinePath.IsEmpty)
		{
			FigureStyle val2 = outlineFigureStyle;
			if (val2 == null)
			{
				val2 = new FigureStyle();
				LineStyle val3 = new LineStyle();
				try
				{
					val3.Weight = lineWeight;
					val3.LineCap = (PenLineCap)0;
					val3.LineJoin = (PenLineJoin)2;
					val2.SetSolidOutline(val3, lineColor);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			if (lineEndOutlineGSB == null)
			{
				lineEndOutlineGSB = new GroupShapeBuilder();
			}
			lineEndOutlineGSB.Add((ShapeBuilder)(object)RenderingPath.CreateFigureShapeBuilder(renderingPath.OutlinePath, val2, builtinArrowLayoutTransform));
		}
		renderingPath?.CleanupGeo();
	}

	internal static bool GetNextGeometry(MarkerSegment[] segments, int currentPosition, out int nextStartPosition, out int endPosition, out bool isFill)
	{
		isFill = false;
		checked
		{
			nextStartPosition = currentPosition + 1;
			endPosition = nextStartPosition;
			if (nextStartPosition < segments.Length && segments[nextStartPosition].CmdType == DrawCmd.TypeCode.Move)
			{
				endPosition = nextStartPosition + 1;
				while (endPosition < segments.Length && segments[endPosition].CmdType != DrawCmd.TypeCode.Move)
				{
					endPosition++;
				}
				endPosition--;
				if (endPosition > nextStartPosition)
				{
					if (segments[nextStartPosition].Argument == 1f)
					{
						isFill = true;
					}
					return true;
				}
			}
			return false;
		}
	}

	internal static DrawCmdList Convert(MarkerSegment[] segments, int startPosition, int endPosition)
	{
		DrawCmdList drawCmdList = new DrawCmdList();
		for (int i = startPosition; i <= endPosition; i = checked(i + 1))
		{
			MarkerSegment markerSegment = segments[i];
			DrawCmd drawCmd;
			switch (markerSegment.CmdType)
			{
			case DrawCmd.TypeCode.Move:
				drawCmd = new MoveCmd();
				drawCmd.X = markerSegment.X;
				drawCmd.Y = markerSegment.Y;
				break;
			case DrawCmd.TypeCode.Line:
				drawCmd = new LineCmd();
				drawCmd.X = markerSegment.X;
				drawCmd.Y = markerSegment.Y;
				break;
			case DrawCmd.TypeCode.Arc:
				drawCmd = new ArcCmd();
				drawCmd.X = markerSegment.X;
				drawCmd.Y = markerSegment.Y;
				((ArcCmd)drawCmd).Bow = markerSegment.Argument;
				break;
			default:
				Logger.Current.LogMessageTag(1450830u, LogCategory.RDM, LogTraceLevel.Medium, "Line end conversion failed due to invalid DrawCmd type. {0}. Is throwing an exception now.", markerSegment.CmdType);
				throw new InvalidOperationException();
			}
			drawCmdList.Add(drawCmd);
		}
		if (drawCmdList.Count == 0)
		{
			drawCmdList = null;
		}
		return drawCmdList;
	}

	internal static Matrix GetBuiltinArrowTransform(MarkerTransform transform, float markerSize, float lineWeight, Point2D controllingPoint, float controllingAngle, RenderingContext context)
	{
		float num = (markerSize + 2f * lineWeight) * transform.Scale;
		if (GeometryUtility.FZero(num, 1E-06f))
		{
			num = 1f;
		}
		else
		{
			float val = (float)Math.Ceiling(lineWeight / (2f * num));
			val = Math.Max(val, 1f);
			num = val * num / 2f;
		}
		float num2 = num / context.DrawingScale;
		Matrix matrix = Helper.CreateShapeTransformMatrix(controllingPoint.X / num2, controllingPoint.Y / num2, transform.PinXLoc, transform.PinYLoc, controllingAngle, flipX: false, flipY: false);
		matrix.Scaling(num2);
		return matrix;
	}

	internal static FigureStyle CreateFillFigureStyleFromLineGradient(Gradient gradient, LineGradientStopList gradientStops, RenderingContext context)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		FigureStyle val = null;
		bool flag = gradient?.LineGradientEnabled ?? false;
		bool flag2 = flag && (gradientStops.Count == 0 || context.FormatLayer != null);
		if (flag && !flag2 && RenderUtility.TranslateStopList(gradientStops, out var colors, out var positions))
		{
			val = new FigureStyle();
			if (colors.Count == 1)
			{
				val.SetSolidFill(colors[0]);
			}
			else
			{
				FillPattern.Translate((GradientDirection)gradient.LineGradientDirection, RenderUtility.RadianToDegree((float)gradient.LineGradientAngle), colors, positions, val);
			}
		}
		return val;
	}
}
