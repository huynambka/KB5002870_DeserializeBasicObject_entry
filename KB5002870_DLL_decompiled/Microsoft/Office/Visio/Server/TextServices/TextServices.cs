using System;
using System.Collections.Generic;
using Microsoft.Office.Visio.Server.Model;
using Microsoft.Office.Visio.Utility;

namespace Microsoft.Office.Visio.Server.TextServices;

internal sealed class TextServices : IDisposable
{
	private static MTextShared textShared;

	private Shape shape;

	private float frameHeight;

	private float frameWidth;

	private ManagedTextServices textServices;

	private bool isDisposed;

	private List<string> fieldStrings;

	private List<int> fieldObjectKinds;

	private long renderingPageID;

	private float textWidth;

	private float textHeight;

	private List<RenderingTextRun> textRuns;

	private bool isHighContrast;

	private string ForegroundColor;

	internal float TextHeight => textHeight;

	internal float TextWidth => textWidth;

	internal List<RenderingTextRun> TextRuns => textRuns;

	internal TextServices(Shape shape, bool isHc = false, string fgColor = "")
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		this.shape = shape;
		textServices = new ManagedTextServices();
		isHighContrast = isHc;
		ForegroundColor = fgColor;
	}

	internal static void InitVUtils()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		VUtilsInitializer.Init();
		if (textShared == null)
		{
			textShared = new MTextShared();
		}
	}

	internal static void UninitVUtils()
	{
		VUtilsInitializer.Uninit();
		if (textShared != null)
		{
			textShared.Shutdown();
			textShared.Dispose();
			textShared = null;
		}
	}

	internal void SetTextFrameHeight(float textFrameHeight)
	{
		frameHeight = textFrameHeight;
	}

	internal void SetTextFrameWidth(float textFrameWidth)
	{
		frameWidth = textFrameWidth;
	}

	internal void ComposeText(bool collectTextRuns, long pageID)
	{
		renderingPageID = pageID;
		textServices.SetTextFrameHeight(frameHeight);
		textServices.SetTextFrameWidth(frameWidth);
		CreateModelShape();
		SetAllProperties();
		Compose();
		if (collectTextRuns)
		{
			CollectTextRuns();
			int textRunCount = textServices.GetTextRunCount();
			if (textRunCount <= 0)
			{
				return;
			}
			textRuns = new List<RenderingTextRun>(textRunCount);
			for (int i = 0; i < textRunCount; i = checked(i + 1))
			{
				RenderingTextRun textRun = textServices.GetTextRun(i);
				if (textRun != null)
				{
					textRuns.Add(textRun);
				}
			}
		}
		else
		{
			CollectTextWidthHeight();
			textWidth = textServices.GetTextWidth();
			textHeight = textServices.GetTextHeight();
		}
	}

	private void Compose()
	{
		textServices.Compose();
	}

	private void CollectTextRuns()
	{
		textServices.CollectTextRuns();
	}

	private void CollectTextWidthHeight()
	{
		textServices.CollectTextWidthHeight();
	}

	private void CreateModelShape()
	{
		SetFonts();
		textServices.CreateModelShape();
	}

	private void SetAllProperties()
	{
		SetText();
		SetFormatForCharacters();
		SetFormatForParagraphs();
		SetTextBlockFormat();
		SetTabs();
		SetFields();
	}

	private void SetText()
	{
		RichTextStream richText = shape.RichText;
		List<int> digCharCounts;
		List<int> paraCharCounts;
		List<int> tabRowCharCounts;
		string collapsedText = richText.GetCollapsedText(shape, renderingPageID, out digCharCounts, out paraCharCounts, out tabRowCharCounts, out fieldStrings, out fieldObjectKinds);
		textServices.SetText(collapsedText);
		textServices.SetCounts((IList<int>)digCharCounts, (IList<int>)paraCharCounts, (IList<int>)tabRowCharCounts);
	}

	private void SetFields()
	{
		int count = fieldStrings.Count;
		textServices.PrepareFields(count);
		for (int i = 0; i < count; i = checked(i + 1))
		{
			textServices.SetField(fieldStrings[i], fieldObjectKinds[i]);
		}
		textServices.SetFieldTrailing();
	}

	private void SetFormatForCharacters()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		CharacterFormatList characters = shape.Characters;
		ManagedRColor val = default(ManagedRColor);
		foreach (CharacterFormat item in characters)
		{
			Color color = ((!isHighContrast) ? item.Color : Color.GetColorFromString(ForegroundColor));
			((ManagedRColor)(ref val))._002Ector(color.R, color.G, color.B);
			string text = ((item.AsianFont != null) ? item.AsianFont : "0");
			string text2 = ((item.ComplexScriptFont != null) ? item.ComplexScriptFont : "0");
			textServices.SetCharacterFormat(item.Font, item.Style, item.Case, item.Position, item.Size, item.Scale, item.Spacing, val, item.DoubleUnderline, item.Overline, item.StrikeThrough, item.Highlight, item.DoubleStrikeThrough, item.RtlText, item.Vertical, item.Transparency, text, text2, item.LocalizeFont, item.ComplexScriptSize, item.LangID);
		}
	}

	private void SetFormatForParagraphs()
	{
		ParagraphFormatList paragraphs = shape.Paragraphs;
		foreach (ParagraphFormat item in paragraphs)
		{
			textServices.SetParagraphFormat(item.IndentFirst, item.IndentLeft, item.IndentRight, item.LineSpacing, item.AfterSpacing, item.BeforeSpacing, item.HorizontalAlign, item.Bullet, item.BulletString, item.BulletFont, item.LocalizeBulletFont, item.BulletFontSize, item.TextPositionAfterBullet, item.Flags);
		}
	}

	internal void SetFonts()
	{
		if (textServices.DocumentFontsLoaded())
		{
			return;
		}
		FontTable fonts = shape.OwnerDocument.Fonts;
		uint num = 1u;
		foreach (Font item in fonts)
		{
			textServices.SetFont(num, item.Name, item.UnicodeRanges[0], item.UnicodeRanges[1], item.UnicodeRanges[2], item.UnicodeRanges[3], item.CharSets[0], item.CharSets[1], item.Panose[0], item.Panose[1], item.Panose[2], item.Panose[3], item.Panose[4], item.Panose[5], item.Panose[6], item.Panose[7], item.Panose[8], item.Panose[9], item.Flags);
			num = checked(num + 1);
		}
		textServices.SetDocumentFontsLoaded();
	}

	private void SetTextBlockFormat()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		TextBlockFormat textBlockFormat = shape.TextBlockFormat;
		ManagedRColor val = default(ManagedRColor);
		val.R = textBlockFormat.TextBackground.R;
		val.G = textBlockFormat.TextBackground.G;
		val.B = textBlockFormat.TextBackground.B;
		textServices.SetTextBlockFormat(textBlockFormat.LeftMargin, textBlockFormat.RightMargin, textBlockFormat.TopMargin, textBlockFormat.BottomMargin, textBlockFormat.VerticalAlign, val, textBlockFormat.DefaultTabStop, textBlockFormat.TextDirection, textBlockFormat.TextBackgroundTransparency);
	}

	private void SetTabs()
	{
		TabFormatList tabs = shape.Tabs;
		if (tabs == null)
		{
			return;
		}
		checked
		{
			uint num = (uint)tabs.Count;
			if (num == 0)
			{
				return;
			}
			textServices.PrepareTabRows(num);
			foreach (TabFormat item in tabs)
			{
				for (int i = 0; i < item.TabCount; i++)
				{
					textServices.SetTabStop(item.GetPosition(i), item.GetAlignment(i), item.GetLeader(i));
				}
				textServices.AppendOrExtendTabStops();
			}
		}
	}

	public void Dispose()
	{
		try
		{
			if (!isDisposed && textServices != null)
			{
				textServices.Dispose();
				textServices = null;
			}
		}
		finally
		{
			isDisposed = true;
			GC.SuppressFinalize(this);
		}
	}
}
