using System;
using System.Drawing;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridFontInfo : ICloneable, IDiffable, IValidate
{
	private const int UseDefaultFontSize = -1;

	private const float DefaultFontSize = 10f;

	private float sizeInPoints;

	private Trinary bold = Trinary.Undefined;

	private Trinary italic = Trinary.Undefined;

	private Trinary underline = Trinary.Undefined;

	private Trinary strikeout = Trinary.Undefined;

	private string familyName;

	[XmlAttribute]
	public string FamilyName
	{
		get
		{
			return familyName;
		}
		set
		{
			familyName = value;
		}
	}

	[XmlAttribute]
	public float SizeInPoints
	{
		get
		{
			return sizeInPoints;
		}
		set
		{
			sizeInPoints = value;
		}
	}

	[XmlAttribute]
	public Trinary Bold
	{
		get
		{
			return bold;
		}
		set
		{
			bold = value;
		}
	}

	[XmlAttribute]
	public Trinary Italic
	{
		get
		{
			return italic;
		}
		set
		{
			italic = value;
		}
	}

	[XmlAttribute]
	public Trinary Underline
	{
		get
		{
			return underline;
		}
		set
		{
			underline = value;
		}
	}

	[XmlAttribute]
	public Trinary Strikeout
	{
		get
		{
			return strikeout;
		}
		set
		{
			strikeout = value;
		}
	}

	public GridFontInfo()
	{
	}

	public GridFontInfo(GridFontInfo template)
	{
		if (template != null)
		{
			familyName = template.familyName;
			sizeInPoints = template.sizeInPoints;
			bold = template.bold;
			italic = template.italic;
			strikeout = template.strikeout;
			underline = template.underline;
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "FN{0}:S{1}:{2}:{3}:{4}:{5}", FamilyName, SizeInPoints, Bold, Italic, Underline, Strikeout);
	}

	public Font CreateFont()
	{
		string text = ((string.IsNullOrEmpty(familyName) || familyName.Equals(ClientResources.GetString("Scorecard_DefaultFontDisplayName"), StringComparison.OrdinalIgnoreCase)) ? ClientResources.GetString("Scorecard_DefaultFontFamilyName") : familyName);
		float emSize = ((sizeInPoints == 0f || sizeInPoints == -1f) ? 10f : sizeInPoints);
		return new Font(text, emSize, CreateFontStyle());
	}

	private FontStyle CreateFontStyle()
	{
		FontStyle fontStyle = FontStyle.Regular;
		if (bold == Trinary.True)
		{
			fontStyle |= FontStyle.Bold;
		}
		if (italic == Trinary.True)
		{
			fontStyle |= FontStyle.Italic;
		}
		if (strikeout == Trinary.True)
		{
			fontStyle |= FontStyle.Strikeout;
		}
		if (underline == Trinary.True)
		{
			fontStyle |= FontStyle.Underline;
		}
		return fontStyle;
	}

	public virtual object Clone()
	{
		return new GridFontInfo(this);
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is GridFontInfo gridFontInfo))
		{
			throw new ArgumentException(Helper.GetString("ExpectingObject_TypeGridFontInfo", Helper.GetCurrentUICulture()), "oldValue");
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, Helper.GetString("GridFontInfo_FamilyName", Helper.GetCurrentUICulture()), FamilyName, gridFontInfo.FamilyName);
		Helper.CheckDiff(diffCollection, Helper.GetString("GridFontInfo_SizeInPoints", Helper.GetCurrentUICulture()), SizeInPoints, gridFontInfo.SizeInPoints);
		Helper.CheckDiff(diffCollection, Helper.GetString("GridFontInfo_Bold", Helper.GetCurrentUICulture()), Bold, gridFontInfo.Bold);
		Helper.CheckDiff(diffCollection, Helper.GetString("GridFontInfo_Italic", Helper.GetCurrentUICulture()), Italic, gridFontInfo.Italic);
		Helper.CheckDiff(diffCollection, Helper.GetString("GridFontInfo_Strikeout", Helper.GetCurrentUICulture()), Strikeout, gridFontInfo.Strikeout);
		Helper.CheckDiff(diffCollection, Helper.GetString("GridFontInfo_Underline", Helper.GetCurrentUICulture()), Underline, gridFontInfo.Underline);
		return diffCollection;
	}

	public void Validate()
	{
		Helper.ValidateTextFieldLength(GetType().ToString(), "FamilyName", familyName, Constants.TextLength);
	}
}
