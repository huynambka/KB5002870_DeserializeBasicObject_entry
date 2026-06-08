using System;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class RenderingEffects
{
	internal struct ThreeDRotationObliqueGalleryData
	{
		internal RotationType rotationType;

		internal float obliqueMagnitude;

		internal float obliqueAngle;

		internal ThreeDRotationObliqueGalleryData(RotationType rotType, float obliqueMagnitude, float obliqueAngle)
		{
			rotationType = rotType;
			this.obliqueMagnitude = obliqueMagnitude;
			this.obliqueAngle = obliqueAngle;
		}
	}

	internal struct OffsetShadowMapEntry
	{
		internal double offsetX;

		internal double offsetY;

		internal Alignment align;

		internal OffsetShadowMapEntry(double x, double y, Alignment alignValue)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			offsetX = x;
			offsetY = y;
			align = alignValue;
		}
	}

	private const float MaximumAllowedShadowSize = 2f;

	private const float MaximumAllowedShadowDistance = 2.7777777f;

	private const float MaximumAllowedShadowBlur = 1.3888888f;

	private static BevelStyle[] bevelMap = (BevelStyle[])(object)new BevelStyle[13]
	{
		default(BevelStyle),
		(BevelStyle)2,
		(BevelStyle)1,
		(BevelStyle)4,
		(BevelStyle)8,
		(BevelStyle)5,
		(BevelStyle)6,
		(BevelStyle)7,
		(BevelStyle)3,
		(BevelStyle)9,
		(BevelStyle)10,
		(BevelStyle)11,
		(BevelStyle)12
	};

	private static LightRigType[] lightingMap = (LightRigType[])(object)new LightRigType[16]
	{
		default(LightRigType),
		(LightRigType)13,
		(LightRigType)14,
		(LightRigType)15,
		(LightRigType)16,
		(LightRigType)17,
		(LightRigType)18,
		(LightRigType)19,
		(LightRigType)20,
		(LightRigType)21,
		(LightRigType)22,
		(LightRigType)23,
		(LightRigType)24,
		(LightRigType)25,
		(LightRigType)26,
		(LightRigType)27
	};

	private static MaterialPreset[] materialMap = (MaterialPreset[])(object)new MaterialPreset[12]
	{
		default(MaterialPreset),
		(MaterialPreset)5,
		(MaterialPreset)8,
		(MaterialPreset)6,
		(MaterialPreset)7,
		(MaterialPreset)11,
		(MaterialPreset)12,
		(MaterialPreset)14,
		(MaterialPreset)4,
		(MaterialPreset)10,
		(MaterialPreset)9,
		(MaterialPreset)13
	};

	internal static ThreeDRotationObliqueGalleryData[] threeDRotaionObliqueGalleryData = new ThreeDRotationObliqueGalleryData[4]
	{
		new ThreeDRotationObliqueGalleryData(RotationType.ObliqueFirst, 0.3f, 135f),
		new ThreeDRotationObliqueGalleryData(RotationType.ObliqueTopRight, 0.3f, 45f),
		new ThreeDRotationObliqueGalleryData(RotationType.ObliqueBottomLeft, 0.3f, 225f),
		new ThreeDRotationObliqueGalleryData(RotationType.ObliqueBottomRight, 0.3f, 315f)
	};

	internal static OffsetShadowMapEntry[] offsetShadowMapTable = new OffsetShadowMapEntry[9]
	{
		new OffsetShadowMapEntry(0.029462782549439, -0.029462782549439, (Alignment)1),
		new OffsetShadowMapEntry(0.0, -0.041666666666666, (Alignment)2),
		new OffsetShadowMapEntry(-0.029462782549439, -0.029462782549439, (Alignment)3),
		new OffsetShadowMapEntry(0.041666666666666, 0.0, (Alignment)4),
		new OffsetShadowMapEntry(0.0, 0.0, (Alignment)5),
		new OffsetShadowMapEntry(-0.041666666666666, 0.0, (Alignment)6),
		new OffsetShadowMapEntry(0.029462782549439, 0.029462782549439, (Alignment)7),
		new OffsetShadowMapEntry(0.0, 0.041666666666666, (Alignment)8),
		new OffsetShadowMapEntry(-0.029462782549439, 0.029462782549439, (Alignment)9)
	};

	private Shape shape;

	private EffectParams effectParams;

	private RenderingContext context;

	private Effects effects;

	private float distanceFromGround;

	internal EffectParams EffectParams => effectParams;

	internal float DistanceFromGround => distanceFromGround;

	internal RenderingEffects(Shape shape, RenderingContext context)
	{
		this.shape = shape;
		this.context = context;
		if (!this.context.SketchEffectEnabled)
		{
			effects = shape.Effects;
		}
	}

	internal void InitEffectParams()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		if (effectParams == null)
		{
			effectParams = new EffectParams();
		}
	}

	internal static Alignment GetGELOffsetShadowAlignment(double offsetX, double offsetY)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			for (int num = offsetShadowMapTable.Length - 1; num >= 0; num--)
			{
				OffsetShadowMapEntry offsetShadowMapEntry = offsetShadowMapTable[num];
				if (GeometryUtility.FEqual(offsetX, offsetShadowMapEntry.offsetX, 9.999999974752427E-07) && GeometryUtility.FEqual(offsetY, offsetShadowMapEntry.offsetY, 9.999999974752427E-07))
				{
					return offsetShadowMapEntry.align;
				}
			}
			return (Alignment)0;
		}
	}

	internal void SetReflection(EffectParams theEffectParams)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		if (!context.SketchEffectEnabled && !GeometryUtility.FZero(effects.ReflectionSize, 9.999999974752427E-07) && !GeometryUtility.FEqual(effects.ReflectionTransparency, 1.0, 9.999999974752427E-07))
		{
			float num = (float)effects.ReflectionBlur / context.DrawingScale;
			float num2 = (float)effects.ReflectionDistance / context.DrawingScale;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			float num3 = (float)effects.ReflectionSize;
			float num4 = 1f - (float)effects.ReflectionTransparency;
			Point2D val = default(Point2D);
			((Point2D)(ref val))._002Ector(1f, -1f);
			Point2D val2 = default(Point2D);
			((Point2D)(ref val2))._002Ector(0f, 0f);
			if (theEffectParams == null)
			{
				effectParams = new EffectParams();
			}
			else
			{
				effectParams = theEffectParams;
			}
			effectParams.Reflection = new ParamReflection(num, 90f, num2, val, val2, (Alignment)7, 0f, num4, num3, 0f, 90f);
		}
	}

	internal void SetShadow()
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Expected O, but got Unknown
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected O, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected O, but got Unknown
		if (context.SketchEffectEnabled)
		{
			return;
		}
		FillFormat fillFormat = shape.FillFormat;
		if (fillFormat.ShadowPattern == 0)
		{
			return;
		}
		ShowShadowType shadowShow = (ShowShadowType)fillFormat.ShadowShow;
		if ((shadowShow != ShowShadowType.ShadowCompatability || RenderingShape.HasAnyPath(shape) || RenderingShape.HasForeignObject(shape)) && (shadowShow != ShowShadowType.ShadowRenderOnlyTop || shape.Parent.GetTypeCode() != VObject.TypeCode.Shape))
		{
			ShadowType shadowType = (ShadowType)fillFormat.ShadowType;
			double shadowOffsetX;
			double shadowOffsetY;
			float skewAngle;
			float shadowSize;
			if (shadowType == ShadowType.UsePage)
			{
				GetPageShadowProperties(out shadowOffsetX, out shadowOffsetY, out shadowSize, out skewAngle, out shadowType);
			}
			else
			{
				shadowOffsetX = fillFormat.ShadowOffsetX;
				shadowOffsetY = fillFormat.ShadowOffsetY;
				shadowSize = (float)fillFormat.ShadowScale;
				skewAngle = (float)fillFormat.ShadowObliqueAngle;
			}
			Color val;
			if (context.IsHighContrast)
			{
				Color colorFromString = Color.GetColorFromString(context.ForegroundColor);
				val = RenderUtility.Translate(colorFromString, (float)fillFormat.ShadowColorTransparency);
			}
			else
			{
				val = RenderUtility.Translate(fillFormat.ShadowColor, (float)fillFormat.ShadowColorTransparency);
			}
			float num = Math.Max(0f, Math.Min((float)fillFormat.ShadowBlur, 1.3888888f));
			shadowSize = Math.Max(0f, Math.Min(shadowSize, 2f));
			float num2 = RenderUtility.RadianToDegree((float)Math.Atan2(0.0 - shadowOffsetY, shadowOffsetX));
			float val2 = (float)Math.Sqrt(shadowOffsetX * shadowOffsetX + shadowOffsetY * shadowOffsetY);
			val2 = Math.Min(val2, 2.7777777f);
			if (!GeometryUtility.FZero(context.DrawingScale, 1E-09f))
			{
				val2 /= context.DrawingScale;
				num /= context.DrawingScale;
			}
			ShadowType val3 = (ShadowType)0;
			switch (shadowType)
			{
			case ShadowType.Oblique:
			{
				float num3 = shadowSize * (float)Math.Cos(skewAngle);
				Point2D val6 = default(Point2D);
				((Point2D)(ref val6))._002Ector(1f, num3);
				float num4 = (0f - shadowSize) * (float)Math.Sin(skewAngle);
				Point2D val7 = default(Point2D);
				((Point2D)(ref val7))._002Ector(num4, 0f);
				InitEffectParams();
				effectParams.Shadow = new ParamShadow(val, num, num2, val2, val6, val7, (Alignment)8, val3);
				break;
			}
			case ShadowType.Inner:
				InitEffectParams();
				effectParams.InnerShadow = new ParamInnerShadow(val, num, num2, val2);
				break;
			default:
			{
				Point2D val4 = default(Point2D);
				((Point2D)(ref val4))._002Ector(shadowSize, shadowSize);
				Point2D val5 = default(Point2D);
				((Point2D)(ref val5))._002Ector(0f, 0f);
				InitEffectParams();
				Alignment gELOffsetShadowAlignment = GetGELOffsetShadowAlignment(shadowOffsetX, shadowOffsetY);
				effectParams.Shadow = new ParamShadow(val, num, num2, val2, val4, val5, gELOffsetShadowAlignment, val3);
				break;
			}
			}
		}
	}

	internal void SetGlow()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		if (!context.SketchEffectEnabled && !GeometryUtility.FZero(effects.GlowSize, 9.999999974752427E-07))
		{
			float num = (float)effects.GlowSize / context.DrawingScale;
			InitEffectParams();
			if (context.IsHighContrast)
			{
				Color colorFromString = Color.GetColorFromString(context.ForegroundColor);
				effectParams.Glow = new ParamGlow(RenderUtility.Translate(colorFromString, (float)effects.GlowColorTransparency), num);
			}
			else
			{
				effectParams.Glow = new ParamGlow(RenderUtility.Translate(effects.GlowColor, (float)effects.GlowColorTransparency), num);
			}
		}
	}

	internal void SetSoftEdges()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		if (!context.SketchEffectEnabled && !GeometryUtility.FZero(effects.SoftEdgesSize, 9.999999974752427E-07))
		{
			float num = (float)effects.SoftEdgesSize / context.DrawingScale;
			InitEffectParams();
			effectParams.SoftEdges = new ParamSoftEdges(num);
		}
	}

	internal void Apply3DRotation(GroupShapeBuilder gsb)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		if (context.SketchEffectEnabled)
		{
			return;
		}
		Rotation3D rotation3D = shape.Rotation3D;
		if (rotation3D == null || RenderUtility.IsRotation3DDefault(rotation3D))
		{
			return;
		}
		distanceFromGround = (float)rotation3D.DistanceFromGround;
		float num = (float)rotation3D.RotationXAngle;
		float num2 = (float)rotation3D.RotationYAngle;
		float num3 = (float)rotation3D.RotationZAngle;
		float num4 = (float)rotation3D.Perspective;
		RotationType rotationType = (RotationType)rotation3D.RotationType;
		float obliqueMagnitude = 0f;
		float obliqueAngle = 0f;
		GetObliqueData(rotationType, ref obliqueMagnitude, ref obliqueAngle);
		SphereCoords val = new SphereCoords(num2, num, num3);
		float num5 = num4 * 180f / (float)Math.PI;
		CameraParams cameraParams = new CameraParams(val, num5, obliqueMagnitude, obliqueAngle);
		((ShapeBuilder)gsb).SetCameraParams(cameraParams);
		Bevel bevel = shape.Bevel;
		if (bevel != null)
		{
			LightRigType val2 = TranslateLightingType(bevel.LightingType);
			if ((int)val2 != 0)
			{
				float num6 = (float)bevel.LightingAngle;
				LightParams val3 = new LightParams();
				val3.LightType = val2;
				val3.HasRotation = true;
				val3.LightRotation = new SphereCoords(0f, 0f, num6);
				((ShapeBuilder)gsb).SetLightParams(val3);
			}
		}
	}

	internal void Apply3DFormat(GroupShapeBuilder gsb)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected O, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		if (context.SketchEffectEnabled)
		{
			return;
		}
		Bevel bevel = shape.Bevel;
		if (bevel == null)
		{
			return;
		}
		BevelStyle val = TranslateBevelType(bevel.TopType);
		BevelStyle val2 = TranslateBevelType(bevel.BottomType);
		if ((int)val == 0 && (int)val2 == 0)
		{
			return;
		}
		float num = (float)bevel.TopWidth / context.DrawingScale;
		float num2 = (float)bevel.TopHeight / context.DrawingScale;
		float num3 = (float)bevel.BottomWidth / context.DrawingScale;
		float num4 = (float)bevel.BottomHeight / context.DrawingScale;
		float num5 = (float)bevel.DepthSize / context.DrawingScale;
		Color val3;
		if (context.IsHighContrast)
		{
			Color colorFromString = Color.GetColorFromString(context.ForegroundColor);
			val3 = RenderUtility.Translate(colorFromString, 0f);
		}
		else
		{
			val3 = RenderUtility.Translate(bevel.DepthColor, 0f);
		}
		MaterialPreset val4 = TranslateMaterialType(bevel.MaterialType);
		float num6 = (float)bevel.ContourSize / context.DrawingScale;
		Color val5;
		if (context.IsHighContrast)
		{
			Color colorFromString2 = Color.GetColorFromString(context.ForegroundColor);
			val5 = RenderUtility.Translate(colorFromString2, 0f);
		}
		else
		{
			val5 = RenderUtility.Translate(bevel.ContourColor, 0f);
		}
		LightRigType val6 = TranslateLightingType(bevel.LightingType);
		float num7 = (float)bevel.LightingAngle;
		FigureBevelCap val7 = default(FigureBevelCap);
		((FigureBevelCap)(ref val7))._002Ector(val, num, num2);
		FigureBevelCap val8 = default(FigureBevelCap);
		((FigureBevelCap)(ref val8))._002Ector(val2, num3, num4);
		FigureBevel bevel2 = new FigureBevel(val7, val8, num5);
		FigureMaterial material = default(FigureMaterial);
		((FigureMaterial)(ref material))._002Ector(val4, RenderUtility.GetSBWhite(), val3, false);
		FigureContour contour = new FigureContour(num6, val5);
		LightParams val9 = new LightParams();
		if ((int)val6 != 0)
		{
			val9.LightType = val6;
			val9.HasRotation = true;
			val9.LightRotation = new SphereCoords(0f, 0f, num7);
		}
		for (int i = 0; i < gsb.ShapeCount; i = checked(i + 1))
		{
			ShapeBuilder val10 = gsb.GetShape(i);
			FigureShapeBuilder val11 = (FigureShapeBuilder)(object)((val10 is FigureShapeBuilder) ? val10 : null);
			if (val11 != null)
			{
				val11.Bevel = bevel2;
				val11.Material = material;
				val11.Contour = contour;
				((ShapeBuilder)val11).SetLightParams(val9);
				((ShapeBuilder)val11).DocumentTransform = Matrix16.Translation(0f, 0f, 0f - num2 - num5);
			}
		}
	}

	internal static BevelStyle TranslateBevelType(byte bevelType)
	{
		if (bevelType < bevelMap.Length)
		{
			return bevelMap[bevelType];
		}
		return bevelMap[0];
	}

	internal static MaterialPreset TranslateMaterialType(byte materialType)
	{
		if (materialType < materialMap.Length)
		{
			return materialMap[materialType];
		}
		return materialMap[0];
	}

	internal static LightRigType TranslateLightingType(byte lightingType)
	{
		if (lightingType < lightingMap.Length)
		{
			return lightingMap[lightingType];
		}
		return lightingMap[0];
	}

	internal static void GetObliqueData(RotationType rotationType, ref float obliqueMagnitude, ref float obliqueAngle)
	{
		if (rotationType < RotationType.ObliqueFirst || rotationType > RotationType.ObliqueBottomRight)
		{
			return;
		}
		checked
		{
			for (int num = threeDRotaionObliqueGalleryData.Length - 1; num >= 0; num--)
			{
				if (threeDRotaionObliqueGalleryData[num].rotationType == rotationType)
				{
					obliqueMagnitude = threeDRotaionObliqueGalleryData[num].obliqueMagnitude;
					obliqueAngle = threeDRotaionObliqueGalleryData[num].obliqueAngle;
					break;
				}
			}
		}
	}

	private void GetPageShadowProperties(out double shadowOffsetX, out double shadowOffsetY, out float shadowSize, out float skewAngle, out ShadowType shadowType)
	{
		VObject vObject = null;
		for (VObject parent = shape.Parent; parent != null; parent = parent.Parent)
		{
			VObject.TypeCode typeCode = parent.GetTypeCode();
			if (typeCode == VObject.TypeCode.Page || typeCode == VObject.TypeCode.Master)
			{
				vObject = parent;
				break;
			}
		}
		if (vObject == null)
		{
			Logger.Current.LogMessageTag(1446721u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered null page or master object. Is throwing an exception now.");
			throw new InvalidOperationException(null);
		}
		if (vObject.GetTypeCode() == VObject.TypeCode.Page)
		{
			Page page = (Page)vObject;
			shadowOffsetX = page.Properties.ShadowOffsetX;
			shadowOffsetY = page.Properties.ShadowOffsetY;
			shadowSize = (float)page.Properties.ShadowScale;
			skewAngle = (float)page.Properties.ShadowObliqueAngle;
			shadowType = (ShadowType)page.Properties.ShadowType;
		}
		else
		{
			Master master = (Master)vObject;
			shadowOffsetX = master.Properties.ShadowOffsetX;
			shadowOffsetY = master.Properties.ShadowOffsetY;
			shadowSize = (float)master.Properties.ShadowScale;
			skewAngle = (float)master.Properties.ShadowObliqueAngle;
			shadowType = (ShadowType)master.Properties.ShadowType;
		}
	}
}
