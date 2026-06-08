using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal static class Helper
{
	internal const string NoFormulaString = "No Formula";

	public const double FuzzGen = 1E-09;

	private static readonly Dictionary<string, SpecialStringId> SpecialStringTable = CreateSpecialStringTable();

	public static Master GetMasterBy(VObject shapeOrMaster)
	{
		if (shapeOrMaster is Master result)
		{
			return result;
		}
		VObject parent = shapeOrMaster.Parent;
		while (parent != null)
		{
			if (parent is Shape shape)
			{
				parent = shape.Parent;
				continue;
			}
			return parent as Master;
		}
		return null;
	}

	public static Matrix CreateShapeTransformMatrix(double pinX, double pinY, double locPinX, double locPinY, double angle, bool flipX, bool flipY)
	{
		double num = ((!flipX) ? 1 : (-1));
		double num2 = ((!flipY) ? 1 : (-1));
		double num3 = Math.Sin(angle);
		double num4 = Math.Cos(angle);
		double num5 = num4 * num;
		double num6 = num3 * num;
		double num7 = (0.0 - num3) * num2;
		double num8 = num4 * num2;
		double dx = pinX - (num5 * locPinX + num7 * locPinY);
		double dy = pinY - (num6 * locPinX + num8 * locPinY);
		return new Matrix(num5, num7, num6, num8, dx, dy);
	}

	public static Matrix CreateShapeTransformMatrix(Shape shape)
	{
		XForm xForm = shape.XForm;
		return CreateShapeTransformMatrix(xForm.PinX, xForm.PinY, xForm.LocPinX, xForm.LocPinY, xForm.Angle, xForm.FlipX, xForm.FlipY);
	}

	public static Matrix CalcTransformLocToPage(VObject obj)
	{
		switch (obj.GetTypeCode())
		{
		case VObject.TypeCode.Document:
		case VObject.TypeCode.Page:
			return Matrix.Identity;
		default:
			return null;
		case VObject.TypeCode.Shape:
		{
			Matrix matrix = Matrix.Identity;
			VObject vObject = obj;
			while (vObject.GetTypeCode() == VObject.TypeCode.Shape)
			{
				Matrix matrix2 = CreateShapeTransformMatrix((Shape)vObject);
				matrix = Matrix.Append(matrix, matrix2);
				vObject = vObject.Parent;
			}
			return matrix;
		}
		}
	}

	public static bool Is1D(VObject vobject)
	{
		if (vobject is Shape shape)
		{
			Entry entry = shape.Sheet.RetrieveLocalEntry(new TreePath(Shape.CoreProperty, ShapeCore.XForm1DProperty));
			if (entry != null && !Entry.IsDeletedValue(entry))
			{
				return true;
			}
			if (shape.Prototype != null)
			{
				Entry entry2 = shape.Prototype.Sheet.RetrieveLocalEntry(new TreePath(Shape.CoreProperty, ShapeCore.XForm1DProperty));
				if (entry2 != null && !Entry.IsDeletedValue(entry2))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsConnector(VObject vobject)
	{
		if (!(vobject is Shape shape))
		{
			return false;
		}
		switch (shape.ShapeType)
		{
		default:
			return false;
		case ShapeType.Group:
		case ShapeType.Shape:
		{
			ITreePath treePath = new TreePath(Shape.CoreProperty.Position, ShapeCore.MiscelaneousProperty.Position, Miscelaneous.ObjectTypeProperty.Position);
			object obj = shape.RetrieveValue(treePath);
			if (Entry.IsEmptyValue(obj))
			{
				return false;
			}
			return HasFlag((byte)obj, 2) && Is1D(vobject);
		}
		}
	}

	public static bool IsVisible(VObject vobject, SortedSet<int> layerIndexSetForShape = null, Page pageToUse = null)
	{
		if (!(vobject is Shape shape))
		{
			return false;
		}
		if (shape.ShapeType == ShapeType.Guide)
		{
			return false;
		}
		if (shape.IgnoredByServer)
		{
			return false;
		}
		if (pageToUse == null)
		{
			pageToUse = shape.Page as Page;
		}
		if (pageToUse != null)
		{
			Layer layer = null;
			if (layerIndexSetForShape != null)
			{
				layer = LayerHelper.GetLayerForFilter(pageToUse, layerIndexSetForShape, LayerHelper.LayerFilters.Visible);
			}
			if (layer != null && !layer.Visible)
			{
				return false;
			}
		}
		return true;
	}

	public static bool SelectionDisabled(VObject vobject)
	{
		if (!(vobject is Shape shape))
		{
			return true;
		}
		SortedSet<int> layerIndicesForShape = LayerHelper.GetLayerIndicesForShape(shape);
		if (layerIndicesForShape != null && shape.Page is Page page)
		{
			if (!IsVisible(shape, layerIndicesForShape, page))
			{
				return true;
			}
			Layer layerForFilter = LayerHelper.GetLayerForFilter(page, layerIndicesForShape, LayerHelper.LayerFilters.Lock);
			if (layerForFilter != null && layerForFilter.Lock)
			{
				return true;
			}
		}
		if (shape.OwnerDocument.Settings.ProtectShapes && shape.LockSettings != null && shape.LockSettings.LockSelect)
		{
			return true;
		}
		return false;
	}

	public static Master GetMasterFromUseFunction(VObject vobject, PositionTreePath treePath)
	{
		FormulaBase formulaBase = vobject.RetrieveFormula(treePath);
		if (formulaBase == null)
		{
			return null;
		}
		EntryContext context = new EntryContext(vobject, treePath, ContextFlag.RenderContext);
		FormulaToken formulaToken = formulaBase.Evaluate(context);
		return formulaToken as Master;
	}

	internal static double GetDrawToPageScale(VObject context)
	{
		return GetPageDrawScaleRatio(context, pageScaleIsNumerator: false);
	}

	internal static double GetPageToDrawScale(VObject context)
	{
		return GetPageDrawScaleRatio(context, pageScaleIsNumerator: true);
	}

	private static bool HasFlag(int value, int flag)
	{
		return (value & flag) == flag;
	}

	internal static Page GetPage(VObject context)
	{
		switch (context.GetTypeCode())
		{
		case VObject.TypeCode.Document:
		case VObject.TypeCode.Master:
		case VObject.TypeCode.Style:
			return null;
		case VObject.TypeCode.Page:
			return (Page)context;
		case VObject.TypeCode.Shape:
			return ((Shape)context).Page as Page;
		default:
			return null;
		}
	}

	internal static PageBase GetPageBase(VObject context)
	{
		switch (context.GetTypeCode())
		{
		case VObject.TypeCode.Document:
		case VObject.TypeCode.Style:
			return null;
		case VObject.TypeCode.Master:
		case VObject.TypeCode.Page:
			return (PageBase)context;
		case VObject.TypeCode.Shape:
			return ((Shape)context).Page;
		default:
			return null;
		}
	}

	internal static bool HasGeometry(Shape shape)
	{
		int num = shape.CountEntries(PositionTreePath.Empty, Shape.GeometryProperty.Position.Group);
		return num > 0;
	}

	internal static GroupDisplayModes GetGroupDisplayMode(Shape shape)
	{
		if (shape.ShapeType == ShapeType.Group)
		{
			return (GroupDisplayModes)(byte)shape.RetrieveValue(GroupProperties.DisplayModeProperty.ValuePath);
		}
		return GroupDisplayModes.BehindSubshapes;
	}

	internal static GroupSelectModes GetGroupSelectMode(Shape shape)
	{
		if (shape.ShapeType == ShapeType.Group)
		{
			return (GroupSelectModes)(byte)shape.RetrieveValue(GroupProperties.SelectModeProperty.ValuePath);
		}
		return GroupSelectModes.MembersSelectFirst;
	}

	internal static Page GetFirstRenderablePage(PageContainer pages)
	{
		for (int i = 0; i < pages.Count; i = checked(i + 1))
		{
			Page page = pages[i];
			if (page.IsRenderable)
			{
				return page;
			}
		}
		return null;
	}

	internal static int GetLangIDForDocument(EntryContext context)
	{
		int num = 0;
		if (!context.IsEmpty)
		{
			num = context.VObject.OwnerDocument.Properties.LanguageID;
		}
		if (num == 0)
		{
			num = CultureInfo.CurrentCulture.LCID;
		}
		return num;
	}

	internal static CultureInfo GetCultureInfoForDocument(EntryContext context)
	{
		return GetCultureInfoForDocument(context.IsEmpty ? null : context.VObject.OwnerDocument);
	}

	internal static CultureInfo GetCultureInfoForDocument(Document document)
	{
		CultureInfo cultureInfo = null;
		if (document != null)
		{
			int languageID = document.Properties.LanguageID;
			if (languageID != CultureInfo.CurrentCulture.LCID && languageID != 0)
			{
				TryGetCultureInfoFromLCID(languageID, out cultureInfo);
			}
		}
		if (cultureInfo == null)
		{
			cultureInfo = CultureInfo.CurrentCulture;
		}
		return cultureInfo;
	}

	internal static bool IsGeometrySection(PositionTreePath treePath)
	{
		if (treePath.Length > 0 && VObject.GeometryProperty.Position.Group == treePath[0].Group)
		{
			return true;
		}
		return false;
	}

	internal static bool TryGetCultureInfoFromLCID(int lcid, out CultureInfo cultureInfo)
	{
		try
		{
			cultureInfo = new CultureInfo(lcid);
			return true;
		}
		catch (CultureNotFoundException)
		{
			cultureInfo = null;
			return false;
		}
		catch (ArgumentOutOfRangeException)
		{
			cultureInfo = null;
			return false;
		}
	}

	internal static bool IsFuzzyEqual(double num1, double num2)
	{
		if (num1 > num2)
		{
			return num1 - num2 <= 1E-09;
		}
		return num1 - num2 >= -1E-09;
	}

	internal static SpecialStringId GetSpecialStringId(string theString)
	{
		if (string.IsNullOrEmpty(theString))
		{
			return SpecialStringId.Unknown;
		}
		if (!SpecialStringTable.TryGetValue(theString, out var value))
		{
			return SpecialStringId.Unknown;
		}
		return value;
	}

	private static Dictionary<string, SpecialStringId> CreateSpecialStringTable()
	{
		Dictionary<string, SpecialStringId> dictionary = new Dictionary<string, SpecialStringId>();
		dictionary.Add("$", SpecialStringId.DollarSymbol);
		dictionary.Add("Inh", SpecialStringId.InheritedFormula);
		dictionary.Add("No Formula", SpecialStringId.NoFormulaFormula);
		dictionary.Add("Themed", SpecialStringId.ThemedValue);
		dictionary.Add("x-none", SpecialStringId.XNoneLangId);
		dictionary.Add("EMBELLISHMENT", SpecialStringId.EmbellishmentUppercase);
		dictionary.Add("FALSE", SpecialStringId.FalseUppercase);
		dictionary.Add("MASTERS", SpecialStringId.MastersUppercase);
		dictionary.Add("MULTIFORMAT", SpecialStringId.MultiformatUppercase);
		dictionary.Add("PAGES", SpecialStringId.PagesUppercase);
		dictionary.Add("PATH", SpecialStringId.PathUppercase);
		dictionary.Add("STYLES", SpecialStringId.StylesUppercase);
		dictionary.Add("SHEET", SpecialStringId.SheetUppercase);
		dictionary.Add("THEDOC", SpecialStringId.TheDocUppercase);
		dictionary.Add("THEPAGE", SpecialStringId.ThePageUppercase);
		dictionary.Add("TRUE", SpecialStringId.TrueUppercase);
		dictionary.Add("_EQ_", SpecialStringId.RelationEqualUppercase);
		dictionary.Add("_NE_", SpecialStringId.RelationNotEqualUppercase);
		dictionary.Add("_LT_", SpecialStringId.RelationLessThanUppercase);
		dictionary.Add("_LE_", SpecialStringId.RelationLessThanEqualUppercase);
		dictionary.Add("_GT_", SpecialStringId.RelationGreatThanUppercase);
		dictionary.Add("_GE_", SpecialStringId.RelationGreatThanEqualUppercase);
		return dictionary;
	}

	private static double GetPageDrawScaleRatio(VObject context, bool pageScaleIsNumerator)
	{
		if (context == null)
		{
			return 1.0;
		}
		PageBase pageBase = null;
		switch (context.GetTypeCode())
		{
		case VObject.TypeCode.Shape:
			pageBase = ((Shape)context).Page;
			break;
		case VObject.TypeCode.Master:
		case VObject.TypeCode.Page:
			pageBase = (Page)context;
			break;
		}
		double num = 1.0;
		if (pageBase != null)
		{
			TreePath treePath = new TreePath(Page.CoreProperty, PageCore.PagePropsProperty, PageProperties.DrawingScaleProperty);
			TreePath treePath2 = new TreePath(Page.CoreProperty, PageCore.PagePropsProperty, PageProperties.PageScaleProperty);
			double num2 = (double)context.GetVirtualTree(pageBase.TreeRef).RetrieveValue(treePath);
			double num3 = (double)context.GetVirtualTree(pageBase.TreeRef).RetrieveValue(treePath2);
			if (num2 > 1E-09 && num3 > 1E-09)
			{
				num = ((!pageScaleIsNumerator) ? (num2 / num3) : (num3 / num2));
			}
			if (num < 1E-09)
			{
				num = 1.0;
			}
		}
		return num;
	}
}
